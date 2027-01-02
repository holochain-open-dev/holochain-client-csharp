#!/usr/bin/env python3
"""Everything about HoloNET's NuGet packages, driven by packages.json (the single list of packages and variants).

  python scripts/holonet_packages.py list                    every package id that a release produces
  python scripts/holonet_packages.py check [--partial]       fast, no build: manifest vs the repo's projects (run by CI on every push; --partial skips projects in private submodules that are not checked out)
  python scripts/holonet_packages.py pack <out> [--only ID]  build + pack every package (all variants) at the family version
  python scripts/holonet_packages.py verify-packed <out>     exactly the expected .nupkg files, right version, variants consistent
  python scripts/holonet_packages.py compat <folder>...      every target framework of each library still has everything the last published version had
  python scripts/holonet_packages.py smoke <out> [folder]... install each package into a fresh app (these folders + nuget.org), build it and run it
  python scripts/holonet_packages.py verify-nuget            every package is on nuget.org at the family version
  python scripts/holonet_packages.py set-version X.Y.Z       one new version for the whole family (manifest, csproj files, release notes from its CHANGELOG.md section)
  python scripts/holonet_packages.py release-notes           write the CHANGELOG.md section of the family version into every package's release notes

Variants: none = no conductor; both = .Embedded (Holochain 0.7.1 and 0.7.0); 0.7.1 = .Embedded.Holochain071; 0.7.0 = .Embedded.Holochain070.
Those are for Windows. The libraries that list "platforms" in packages.json also have the same three for Linux and macOS, written "<version>@<platform>":
.Embedded.LinuxX64 / .LinuxArm64 / .MacX64 / .MacArm64, then .Holochain071 / .Holochain070 (both versions = nothing after the platform).
"""
import glob, hashlib, io, json, os, re, shutil, subprocess, sys, tempfile, time, urllib.request, xml.etree.ElementTree as ET, zipfile

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SUFFIX = {'none': '', 'both': '.Embedded', '0.7.1': '.Embedded.Holochain071', '0.7.0': '.Embedded.Holochain070'}
PLATFORM_SUFFIX = {'linux-x64': '.LinuxX64', 'linux-arm64': '.LinuxArm64', 'osx-x64': '.MacX64', 'osx-arm64': '.MacArm64'}
PLATFORM_NAME = {'linux-x64': 'Linux x64', 'linux-arm64': 'Linux arm64', 'osx-x64': 'macOS Intel', 'osx-arm64': 'macOS Apple Silicon'}
VERSION_SUFFIX = {'both': '', '0.7.1': '.Holochain071', '0.7.0': '.Holochain070'}
# Matches a package id's Embedded part, whichever platform and version it is for.
EMBEDDED_RE = r'\.Embedded(?:\.(?:LinuxX64|LinuxArm64|MacX64|MacArm64))?(?:\.Holochain07[01])?$'
NUGET_LIMIT_MB = 250   # nuget.org rejects bigger packages
CLIENT = 'NextGenSoftware.Holochain.HoloNET.Client'
API = 'NextGenSoftware.Holochain.HoloNET.API'
# SHA-256 of the OASIS hApp built for each Holochain version (release holochain-0.7.1-hypernet of NextGenSoftwareUK/OASIS-Holochain-hApp).
OASIS_HAPP = {'0.7.1': 'ca33056f0cfa14d4a23f6f04a43fcc7d01c05c0b1d343099663894dd17ca22d2', '0.7.0': '48ca03262315dfdfaf3ab85cc541ce728c3b6c4be32b88c0565f428903cf68db'}
FAMILY_PREFIX = 'NextGenSoftware.Holochain.HoloNET.'


def manifest():
    return json.load(io.open(os.path.join(REPO, 'packages.json'), encoding='utf-8'))


def split_variant(variant):
    """'0.7.1@linux-x64' -> ('0.7.1', 'linux-x64'); a Windows variant such as '0.7.1' -> ('0.7.1', None)."""
    version, _, platform = variant.partition('@')
    return version, platform or None


def suffix(variant):
    version, platform = split_variant(variant)
    if platform:
        return '.Embedded' + PLATFORM_SUFFIX[platform] + VERSION_SUFFIX[version]
    return SUFFIX[variant]


def variants(lib):
    """Every variant of a library: the Windows ones it lists, then each listed platform x (both, 0.7.1, 0.7.0)."""
    extra = [f'{v}@{p}' for p in lib.get('platforms', []) for v in ('both', '0.7.1', '0.7.0')]
    return list(lib['variants']) + extra


def packages(m=None):
    """(library, variant, package id) for everything a release produces."""
    m = m or manifest()
    return [(lib, v, lib['id'] + suffix(v)) for lib in m['libraries'] for v in variants(lib)]


def props(variant):
    if variant == 'none':
        return []
    version, platform = split_variant(variant)
    p = ['-p:Embedded=true', '-p:EmbeddedHolochain=' + version]
    if platform:
        p += ['-p:EmbeddedPlatform=' + platform, '-p:EmbeddedPackageSuffix=' + suffix(variant)[len('.Embedded'):]]
    return p


def run(cmd, cwd=REPO, check=True):
    print('>', ' '.join(cmd), flush=True)
    r = subprocess.run(cmd, cwd=cwd)
    if check and r.returncode != 0:
        sys.exit(f'FAILED ({r.returncode}): {" ".join(cmd)}')
    return r.returncode


def fail(errors, what):
    for e in errors:
        print('ERROR:', e)
    sys.exit(f'{what}: {len(errors)} problem(s).')


# ---- check: manifest vs the repository (no build) --------------------------------------------------------------------
# The HoloNET version a template's new project references (its HoloNETVersion parameter).
TEMPLATE_VERSION = re.compile(r'("HoloNETVersion"\s*:\s*\{[^{}]*?"defaultValue"\s*:\s*")[^"]*(")', re.S)


def template_files():
    return sorted(glob.glob(os.path.join(REPO, 'templates', 'content', '*', '.template.config', 'template.json')))


def template_versions():
    """{template folder: the HoloNET version its new projects reference, or None when it has no HoloNETVersion parameter}"""
    found = {}
    for tj in template_files():
        v = TEMPLATE_VERSION.search(io.open(tj, encoding='utf-8').read())
        found[os.path.basename(os.path.dirname(os.path.dirname(tj)))] = v.group(0).rsplit('"', 2)[1] if v else None
    return found


def check(partial=False):
    """partial: skip libraries whose project is missing (private submodules a public CI run cannot clone); a release always runs the full check."""
    m = manifest()
    errors = []
    skipped = []
    for name, v in template_versions().items():
        if v != m['version']:
            errors.append(f'template {name} creates projects on HoloNET {v}, not {m["version"]} (run: python scripts/holonet_packages.py set-version {m["version"]})')
    ids = [p[2] for p in packages(m)]
    for dup in {i for i in ids if ids.count(i) > 1}:
        errors.append(f'package id listed twice: {dup}')

    notes = changelog_notes(m['version']).strip()
    listed_projects = {os.path.normpath(lib['project']) for lib in m['libraries']}
    for lib in m['libraries']:
        path = os.path.join(REPO, lib['project'])
        if not os.path.exists(path):
            if partial:
                skipped.append(lib['id'])
            else:
                errors.append(f'{lib["id"]}: project not found: {lib["project"]}')
            continue
        text = io.open(path, encoding='utf-8-sig').read()
        base = re.findall(r'<PackageId[^>]*>' + re.escape(lib['id']) + r'(\.Embedded(?:\.Holochain07[01])?)?</PackageId>', text)
        if not base:
            errors.append(f'{lib["project"]}: no <PackageId> for {lib["id"]}')
        for v in lib['variants']:
            if v != 'none' and (lib['id'] + SUFFIX[v]) not in re.findall(r'<PackageId[^>]*>([^<]+)</PackageId>', text):
                errors.append(f'{lib["project"]}: manifest says variant "{v}" but the project has no PackageId {lib["id"]}{SUFFIX[v]}')
        if lib.get('platforms') and (lib['id'] + '.Embedded$(EmbeddedPackageSuffix)') not in re.findall(r'<PackageId[^>]*>([^<]+)</PackageId>', text):
            errors.append(f'{lib["project"]}: the manifest lists platforms but the project has no PackageId {lib["id"]}.Embedded$(EmbeddedPackageSuffix)')
        for pl in lib.get('platforms', []):
            if pl not in PLATFORM_SUFFIX:
                errors.append(f'{lib["id"]}: unknown platform {pl}')
        csproj_version = re.search(r'<Version>([^<]+)</Version>', text)
        if not csproj_version or csproj_version.group(1) != m['version']:
            errors.append(f'{lib["project"]}: <Version> is {csproj_version.group(1) if csproj_version else "missing"}, but the family version is {m["version"]} (run set-version)')
        if project_release_notes(text) != notes:
            errors.append(f'{lib["project"]}: its release notes are not the CHANGELOG.md section for v{m["version"]} (run: python scripts/holonet_packages.py release-notes)')
        # Variants are build properties on one project, never copies.
        if text.count('<PackageId') > (5 if lib.get('platforms') else 4):
            errors.append(f'{lib["project"]}: too many PackageId lines (variants must be build properties, not copies)')

    # Every packable project in the repo must be listed, or excluded on purpose.
    excluded = [os.path.normpath(p) for p in m.get('exclude_projects', [])]
    for path in glob.glob(os.path.join(REPO, '**', '*.csproj'), recursive=True):
        rel = os.path.normpath(os.path.relpath(path, REPO))
        if any(seg in rel.split(os.sep) for seg in ('bin', 'obj', 'node_modules', '.holochain-test')):
            continue
        text = io.open(path, encoding='utf-8-sig', errors='ignore').read()
        pid = re.search(r'<PackageId[^>]*>([^<]+)</PackageId>', text)
        if not pid or rel in listed_projects:
            continue
        if any(re.fullmatch(re.escape(e).replace(r'\*', '.*'), rel) for e in excluded) or any(rel.startswith(e.rstrip('*')) for e in excluded if e.endswith('*')):
            continue
        errors.append(f'{rel} declares a package ("{pid.group(1)}") but is not in packages.json (add it, or add it to "exclude_projects")')

    # Embedded libraries must reference the Client as a project reference (so the property flows), not copy it.
    for lib in m['libraries']:
        if lib['id'] != CLIENT and len(variants(lib)) > 1 and os.path.exists(os.path.join(REPO, lib['project'])):
            text = io.open(os.path.join(REPO, lib['project']), encoding='utf-8-sig').read()
            if 'NextGenSoftware.Holochain.HoloNET.Client.csproj' not in text:
                errors.append(f'{lib["project"]}: has Embedded variants but no ProjectReference to the HoloNET Client')

    if not docs(check_only=True):
        errors.append('docs/packages.md is out of date: run python scripts/holonet_packages.py docs')
    if errors:
        fail(errors, 'check failed')
    print(f'OK: {len(ids)} packages from {len(m["libraries"])} projects at version {m["version"]}.')
    if skipped:
        print(f'NOTE: not checked against the repository (private submodule not available here): {", ".join(skipped)}. The release workflow runs the full check.')


# ---- docs: docs/packages.md is generated from the manifest, so the list can never go stale --------------------------------
def packages_markdown(m):
    version = m['version']
    libs = [l for l in m['libraries'] if l.get('kind') != 'templates']
    tpl = next((l for l in m['libraries'] if l.get('kind') == 'templates'), None)
    n_total = len(packages(m))
    lines = [
        '# Packages',
        '',
        '<!-- Generated from packages.json by `python scripts/holonet_packages.py docs`. Do not edit by hand. -->',
        '',
        f'HoloNET is {len(libs)} libraries, each published as {len(SUFFIX)} NuGet packages (more for the ones with Linux and macOS conductors), plus a template pack: **{n_total} packages**, all released together at **version {version}**.',
        'Every package has the same version, so you never have to work out which versions go together.',
        '',
        '## The libraries',
        '',
        '| Library | What it is |',
        '|---|---|',
    ]
    for l in libs:
        lines.append(f"| `{l['id']}` | {l['description']} |")
    lines += [
        '',
        '## The four packages for each library',
        '',
        'Holochain needs a conductor (the program that runs your hApp). Each library comes in four packages, which differ only in the conductor they bundle:',
        '',
        '| Package suffix | Bundles | Use it when |',
        '|---|---|---|',
        '| *(none)* | no conductor | You run a conductor yourself (`hc sandbox`, a launcher, a server), or the app is a browser app, or an Android app using the [Holochain runtime on the phone](templates.md#running-on-mobile-and-in-the-browser). |',
        '| `.Embedded` | Holochain 0.7.1 **and** 0.7.0 | You want HoloNET to start and stop the conductor for you (Windows x64; for Linux and macOS use `.Embedded.LinuxX64`, `.LinuxArm64`, `.MacX64` or `.MacArm64`, below). Choose the version at run time with `HoloNETDNA.EmbeddedHolochainVersion`. |',
        '| `.Embedded.Holochain071` | Holochain 0.7.1 only | The same, with a smaller download. |',
        '| `.Embedded.Holochain070` | Holochain 0.7.0 only | The same, for hApps built against 0.7.0. |',
        '',
        'Those are the Windows conductors. For Linux and macOS see the next section; for browser apps use the package with no suffix and run your own conductor; Android apps use the package with no suffix and the Holochain runtime on the phone (see [Templates](templates.md#running-on-mobile-and-in-the-browser)). Use one variant per app: they have the same API and namespaces.',
        'ORM, HyperNET, HDK, Manager, API and TestHarness depend on the Client variant that matches their own, so an `.Embedded.Holochain071` package always pulls in the Client with 0.7.1 and nothing else.',
        '',
    ]
    plat_libs = [l for l in libs if l.get('platforms')]
    if plat_libs:
        names = ', '.join(f"`{l['name']}`" for l in plat_libs)
        lines += [
            '## Offline packages for Windows, Linux and macOS',
            '',
            f'{names} also come with the conductor bundled for Windows (the plain `.Embedded` packages above) and for Linux and macOS (the packages below), so an app works with no internet and nothing to install on all three. Each package holds one operating system and processor (so none is bigger than the Windows ones), and the same three Holochain choices:',
            '',
            '| Package suffix | For |',
            '|---|---|',
        ]
        for pl in PLATFORM_SUFFIX:
            lines.append(f'| `.Embedded{PLATFORM_SUFFIX[pl]}` | {PLATFORM_NAME[pl]} |')
        lines += [
            '',
            'Add `.Holochain071` or `.Holochain070` after the platform for a single Holochain version, for example `NextGenSoftware.Holochain.HoloNET.Client.Embedded.LinuxArm64.Holochain071`. With no version suffix the package holds 0.7.1 and 0.7.0 and you choose with `HoloNETDNA.EmbeddedHolochainVersion`.',
            'You do not have to use these: with the plain package HoloNET downloads the right conductor the first time ([where the conductor comes from](conductor.md)). Use them when the machine is offline or you want a fixed, tested conductor inside the package.',
            'A package built for another system is noticed at run time and HoloNET falls back to the conductor on the PATH or the download.',
            '',
        ]
    lines += [
        '## Which OASIS hApp each package contains',
        '',
        'The HoloNET API and HoloNET Manager packages include the OASIS hApp (`oasis.happ`), which the API uses to store data. A hApp is built for one Holochain version:',
        '',
        '| Packages | OASIS hApp built for |',
        '|---|---|',
        '| API and Manager packages ending in `.Holochain070` | Holochain 0.7.0 |',
        '| Every other API and Manager package | Holochain 0.7.1 |',
        '',
        'To run a package with the 0.7.1 build on a 0.7.0 conductor, use `oasis-holochain-0.7.0.happ` from the [OASIS hApp release](https://github.com/NextGenSoftwareUK/OASIS-Holochain-hApp/releases/tag/holochain-0.7.1-hypernet): with the 0.7.1 build, signals between agents do not arrive on 0.7.0. The other libraries contain no hApp. `verify-packed` checks the SHA-256 of the hApp in every package.',
        '',
        '## All packages',
        '',
        '| Package | Version |',
        '|---|---|',
    ]
    for _, _, pid in packages(m):
        lines.append(f'| [`{pid}`](https://www.nuget.org/packages/{pid}) | {version} |')
    lines += ['']
    if tpl:
        lines += [
            '## Project templates',
            '',
            f"`{tpl['id']}` is not a library: it adds `dotnet new` templates that create a ready-to-run project with HoloNET already wired in, for the popular .NET app types. See [Templates](templates).",
            '',
            '```bash',
            f"dotnet new install {tpl['id']}",
            'dotnet new holonet-blazor -n MyApp --HoloNET orm',
            '```',
            '',
        ]
    lines += [
        '## Which one do I want?',
        '',
        '| You want | Package |',
        '|---|---|',
        '| To save and load data in one line | `NextGenSoftware.Holochain.HoloNET.API` (add `.Embedded` on Windows, or `.Embedded.LinuxX64`, `.LinuxArm64`, `.MacX64` or `.MacArm64` on Linux and macOS, to bundle the conductor) |',
        "| To call your own hApp's zome functions | `NextGenSoftware.Holochain.HoloNET.Client` |",
        '| To work with your own C# classes | `NextGenSoftware.Holochain.HoloNET.ORM` |',
        '| Multiplayer networking | `NextGenSoftware.Holochain.HoloNET.HyperNET` |',
        '| Everything in one reference | `NextGenSoftware.Holochain.HoloNET.HDK` |',
        '| To start a new app | `dotnet new install NextGenSoftware.Holochain.HoloNET.Templates`, then `dotnet new holonet-<app type>` |',
        '',
        '## For maintainers: keeping this list complete',
        '',
        'The list lives in one file, [`packages.json`](https://github.com/holochain-open-dev/holochain-client-csharp/blob/main/packages.json), and one script,',
        '[`scripts/holonet_packages.py`](https://github.com/holochain-open-dev/holochain-client-csharp/blob/main/scripts/holonet_packages.py), checks, packs and verifies it. A public workflow runs the check on every push,',
        'so a package cannot be forgotten.',
        '',
        '| Command | What it does |',
        '|---|---|',
        '| `check` | The manifest and the repository agree: every project that makes a package is listed, every variant exists, every version matches, and this page is current. |',
        '| `pack <folder>` | Builds and packs every package. |',
        '| `verify-packed <folder>` | Every expected package exists, depends only on its own variant, and holds the OASIS hApp built for its Holochain version. |',
        '| `smoke <folder>` | Installs every library into a fresh app, builds it and runs it. Installs the template pack, creates an app, builds it and uninstalls the pack. |',
        '| `compat <folder>` | Every target framework of each library still has everything the last published version had. |',
        '| `verify-nuget` | After publishing: every package is on nuget.org at this version. |',
        '| `set-version X.Y.Z` | Moves the whole family to a new version. |',
        '| `docs` | Regenerates this page. |',
        '',
    ]
    return chr(10).join(lines)


def docs(check_only=False):
    m = manifest()
    path = os.path.join(REPO, 'docs', 'packages.md')
    text = packages_markdown(m)
    current = io.open(path, encoding='utf-8-sig', newline='').read().replace(chr(13) + chr(10), chr(10)) if os.path.exists(path) else None
    if check_only:
        return current == text
    io.open(path, 'w', encoding='utf-8', newline=chr(10)).write(text)
    print('Wrote docs/packages.md')


# ---- pack ------------------------------------------------------------------------------------------------------------
def pack(out, only=None):
    only = set(only or [])
    failures = []
    m = manifest()
    version = m['version']
    out = os.path.abspath(out)
    os.makedirs(out, exist_ok=True)
    for lib, variant, pid in packages(m):
        if only and pid not in only and lib['id'] not in only:
            continue
        _, platform = split_variant(variant)
        if platform:
            run([sys.executable, os.path.join(REPO, 'scripts', 'fetch_conductors.py'), platform])   # downloads + SHA-256 checks; a no-op once present
        # The version comes from each csproj (set-version writes it; check enforces it equals the manifest). It must NOT be a
        # global -p:Version: that flows into referenced projects too (e.g. Chaos.NaCl), giving them a different assembly
        # version from the copy that other packages bring, which breaks the HDK build (CS1704).
        common = ['-c', 'Release'] + props(variant)
        # --no-incremental: each variant must really get its own conductors / dependency names, not the last build's.
        # Keep going after a failure so one run reports every broken package, not just the first.
        if run(['dotnet', 'build', lib['project'], '--no-incremental'] + common, check=False) != 0 or            run(['dotnet', 'pack', lib['project'], '--no-build', '-o', out] + common, check=False) != 0:
            failures.append(pid)
    if failures:
        fail([f'could not build/pack {p}' for p in failures], 'pack failed')
    print('Packed into', out)


# ---- verify-packed ---------------------------------------------------------------------------------------------------
def nuspec_deps(path):
    with zipfile.ZipFile(path) as z:
        name = next(n for n in z.namelist() if n.endswith('.nuspec'))
        root = ET.fromstring(z.read(name))
    ns = {'n': root.tag.split('}')[0].strip('{')}
    return {d.get('id'): d.get('version') for d in root.iterfind('.//n:dependency', ns)}


def nuspec_release_notes(nupkg):
    with zipfile.ZipFile(nupkg) as z:
        name = next(n for n in z.namelist() if n.endswith('.nuspec') and '/' not in n)
        root = ET.fromstring(z.read(name))
    found = root.find('.//{*}releaseNotes')
    return (found.text or '') if found is not None else ''


def verify_packed(out):
    m = manifest()
    version = m['version']
    notes = changelog_notes(version).replace('\r\n', '\n').strip()
    errors = []
    expected = {pid: f'{pid}.{version}.nupkg' for _, _, pid in packages(m)}
    for pid, fname in expected.items():
        if not os.path.exists(os.path.join(out, fname)):
            errors.append(f'missing package: {fname}')
    for f in glob.glob(os.path.join(out, '*.nupkg')):
        if os.path.basename(f) not in expected.values():
            errors.append(f'unexpected package (not in packages.json at {version}): {os.path.basename(f)}')

    for lib, variant, pid in packages(m):
        path = os.path.join(out, expected[pid])
        if not os.path.exists(path):
            continue
        if nuspec_release_notes(path).replace('\r\n', '\n').strip() != notes:
            errors.append(f'{pid}: its release notes are not the CHANGELOG.md section for v{version} (run: python scripts/holonet_packages.py release-notes)')
        if lib.get('kind') == 'templates':
            continue   # a template pack depends on nothing; the template tests check what it generates
        size_mb = os.path.getsize(path) / 1048576
        if size_mb > NUGET_LIMIT_MB:
            errors.append(f'{pid}: {size_mb:.0f} MB is over the {NUGET_LIMIT_MB} MB nuget.org limit')
        # Packages for both versions, or with no conductor, hold the 0.7.1 build.
        holochain = '0.7.0' if split_variant(variant)[0] == '0.7.0' else '0.7.1'
        with zipfile.ZipFile(path) as z:
            happs = {n: hashlib.sha256(z.read(n)).hexdigest() for n in z.namelist() if n.endswith('/oasis.happ')}
        if lib['id'] == API and len(happs) != 3:
            errors.append(f'{pid}: expected oasis.happ in content and for both target frameworks, found {sorted(happs)}')
        errors += [f'{pid}: {n} is not the OASIS hApp built for Holochain {holochain}' for n, digest in happs.items() if digest != OASIS_HAPP[holochain]]
        deps = nuspec_deps(path)
        family = {d: v for d, v in deps.items() if d.startswith(FAMILY_PREFIX)}
        for d, v in family.items():
            if v and not v.startswith(version) and not v.startswith('[' + version):
                errors.append(f'{pid}: depends on {d} {v}, not the family version {version}')
            want = suffix(variant)
            base = re.sub(EMBEDDED_RE, '', d)
            if d != base + want:
                errors.append(f'{pid}: depends on {d}, but a "{variant}" package must depend on {base}{want} (variants must not mix)')
        if lib['id'] != CLIENT and not any(d.startswith(CLIENT) for d in family) and not any(d.startswith(FAMILY_PREFIX) for d in family):
            errors.append(f'{pid}: has no HoloNET dependency')
    if errors:
        fail(errors, 'verify-packed failed')
    print(f'OK: all {len(expected)} packages present at {version}, variants consistent, each OASIS hApp built for its Holochain version, release notes from CHANGELOG.md.')


# ---- smoke: install each package into a fresh app and build it -------------------------------------------------------
def smoke_templates(nupkg, pid, work, cfg):
    """Install the template pack, create a console app from it, build it and uninstall the pack. templates/test_templates.py tests every template."""
    d = os.path.join(work, 'smoke-templates')
    os.makedirs(d)
    io.open(os.path.join(d, 'nuget.config'), 'w').write(cfg)
    env = dict(os.environ, DOTNET_CLI_HOME=os.path.join(work, 'home'))   # leaves the templates installed on this computer alone
    for cmd in (['new', 'install', nupkg], ['new', 'holonet-console', '-n', 'App'], ['build', 'App', '-nologo', '-v', 'q'], ['new', 'uninstall', pid]):
        r = subprocess.run(['dotnet'] + cmd, cwd=d, env=env, capture_output=True, text=True)
        if r.returncode != 0:
            return f'dotnet {" ".join(cmd)}: ' + (r.stdout + r.stderr)[-600:]
    r = subprocess.run(['dotnet', 'new', 'holonet-console', '-n', 'Gone'], cwd=d, env=env, capture_output=True, text=True)
    return 'still installed after uninstall' if r.returncode == 0 else None


def smoke(out, *more):
    """more: folders with packages that are not on nuget.org yet, such as new NextGenSoftware libraries."""
    m = manifest()
    version = m['version']
    out = os.path.abspath(out)
    work = tempfile.mkdtemp(prefix='holonet-smoke-')
    # A private packages folder: the global cache would serve stale copies of packages with the same version from an earlier run.
    os.environ['NUGET_PACKAGES'] = os.path.join(work, '.packages')
    cfg = (f'<configuration><packageSources><clear/><add key="local" value="{out}"/>'
           + ''.join(f'<add key="local{i}" value="{os.path.abspath(x)}"/>' for i, x in enumerate(more)) +
           '<add key="nuget" value="https://api.nuget.org/v3/index.json"/></packageSources></configuration>')
    failures = []
    try:
        for lib, variant, pid in packages(m):
            if lib.get('kind') == 'templates':
                problem = smoke_templates(os.path.join(out, f'{pid}.{version}.nupkg'), pid, work, cfg)
                print(('FAIL  ' if problem else 'ok    ') + pid, flush=True)
                if problem:
                    failures.append((pid, problem))
                continue
            name = 'smoke-' + re.sub(r'[^A-Za-z0-9]', '-', pid[len(FAMILY_PREFIX):])
            d = os.path.join(work, name)
            os.makedirs(d)
            io.open(os.path.join(d, 'nuget.config'), 'w').write(cfg)
            # Windows-only packages (the Manager is WPF) need a windows target; everything else is a plain net10.0 console app.
            tfm = 'net10.0-windows7.0' if 'Manager' in pid else 'net10.0'
            io.open(os.path.join(d, name + '.csproj'), 'w').write(
                f'<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>{tfm}</TargetFramework>'
                f'<NoWarn>$(NoWarn);NU1902;NU1903;NU1904</NoWarn></PropertyGroup>'
                f'<ItemGroup><PackageReference Include="{pid}" Version="{version}" /></ItemGroup></Project>')
            io.open(os.path.join(d, 'Program.cs'), 'w').write(
                # Loading every public type needs every dependency of the package to be there.
                f'System.Console.WriteLine(System.Reflection.Assembly.Load("{lib["id"]}").GetExportedTypes().Length + " types");\n')
            r = subprocess.run(['dotnet', 'build', d, '-nologo', '-v', 'q'], capture_output=True, text=True)
            if r.returncode == 0:
                r = subprocess.run(['dotnet', 'run', '--no-build', '--project', d], capture_output=True, text=True)
            print(('ok    ' if r.returncode == 0 else 'FAIL  ') + pid, flush=True)
            if r.returncode != 0:
                failures.append((pid, '\n'.join(l for l in (r.stdout + r.stderr).splitlines() if 'error' in l.lower() or 'exception' in l.lower())[:600]))
    finally:
        shutil.rmtree(work, ignore_errors=True)
    if failures:
        fail([f'{p}: {e}' for p, e in failures], 'smoke failed')
    print(f'OK: all {len(packages(m))} packages pass: each library installs, builds and runs in a fresh app, and the template pack installs, makes an app that builds, and uninstalls.')


# ---- compat: nothing public or protected went missing since the last published version ---------------------------------
def compat(*folders):
    work = tempfile.mkdtemp(prefix='holonet-compat-')
    failures, checked = [], 0
    try:
        run(['dotnet', 'tool', 'install', 'Microsoft.DotNet.ApiCompat.Tool', '--tool-path', work])
        for path in sorted(p for folder in folders for p in glob.glob(os.path.join(folder, '*.nupkg'))):
            pid, version = re.fullmatch(r'(.+?)\.(\d+\.\d+\.\d+)\.nupkg', os.path.basename(path)).groups()
            if re.search(EMBEDDED_RE, pid) or pid.endswith('.Templates'):
                continue   # the Embedded packages are the same library with a conductor added; templates have no library
            feed = f'https://api.nuget.org/v3-flatcontainer/{pid.lower()}/'
            key = lambda v: [int(n) for n in v.split('.')]
            old = max((v for v in json.load(urllib.request.urlopen(feed + 'index.json'))['versions'] if re.fullmatch(r'\d+\.\d+\.\d+', v) and key(v) < key(version)), key=key)
            baseline = os.path.join(work, f'{pid}.{old}.nupkg')
            urllib.request.urlretrieve(f'{feed}{old}/{pid.lower()}.{old}.nupkg', baseline)
            frameworks = [sorted({n.split('/')[1] for n in zipfile.ZipFile(p).namelist() if n.startswith('lib/') and n.endswith('.dll')}) for p in (baseline, path)]
            r = subprocess.run([os.path.join(work, 'apicompat'), 'package', os.path.abspath(path), '--baseline-package', baseline], capture_output=True, text=True)
            ok = r.returncode == 0 and frameworks[1] and set(frameworks[0]) <= set(frameworks[1])
            print(('ok    ' if ok else 'FAIL  ') + f'{pid} {old} -> {version}: {", ".join(frameworks[1])}', flush=True)
            checked += 1
            if not ok:
                failures.append(f'{pid} (was {frameworks[0]}): {(r.stdout + r.stderr)[:3000]}')
    finally:
        shutil.rmtree(work, ignore_errors=True)
    if failures or not checked:
        fail(failures or ['no packages found'], 'compat failed')
    print(f'OK: {checked} libraries keep everything their last published version had.')


# ---- verify-nuget ----------------------------------------------------------------------------------------------------
def verify_nuget(wait_minutes=0):
    m = manifest()
    version = m['version']
    deadline = time.time() + wait_minutes * 60
    missing = []
    while True:
        missing = []
        for _, _, pid in packages(m):
            try:
                versions = json.load(urllib.request.urlopen(f'https://api.nuget.org/v3-flatcontainer/{pid.lower()}/index.json'))['versions']
            except Exception:
                versions = []
            if version not in versions:
                missing.append(pid)
        if not missing or time.time() > deadline:
            break
        time.sleep(30)
    if missing:
        fail([f'{p} {version} is not on nuget.org' for p in missing], 'verify-nuget failed')
    print(f'OK: all {len(packages(m))} packages are on nuget.org at {version}.')


# ---- set-version -----------------------------------------------------------------------------------------------------
def changelog_notes(version):
    """The NuGet release notes every package of the version carries (release_notes.package_notes). Exits when CHANGELOG.md has no section for it."""
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
    import release_notes
    try:
        return release_notes.package_notes(release_notes.read('CHANGELOG.md'), 'v' + version)
    except ValueError as e:
        sys.exit(f"{e} Every package's release notes are that section.")


def project_release_notes(text):
    """The release notes written in a project file, as plain text."""
    found = re.search(r'<PackageReleaseNotes>(.*?)</PackageReleaseNotes>', text, flags=re.S)
    return found.group(1).replace('\r\n', '\n').replace('&lt;', '<').replace('&gt;', '>').replace('&amp;', '&').strip() if found else ''


def write_release_notes(version=None):
    """Replaces the release notes of every listed project with the CHANGELOG.md section of the version, so no package repeats an older release's notes."""
    m = manifest()
    version = version or m['version']
    notes = changelog_notes(version)
    escaped = notes.replace('&', '&amp;').replace('<', '&lt;').replace('>', '&gt;')
    for lib in m['libraries']:
        path = os.path.join(REPO, lib['project'])
        if not os.path.exists(path):
            sys.exit(f'{lib["project"]} is missing: check out the private submodules first.')
        raw = io.open(path, encoding='utf-8-sig', newline='').read()
        bom = io.open(path, 'rb').read(3) == b'\xef\xbb\xbf'
        eol = '\r\n' if '\r\n' in raw else '\n'
        body = escaped.rstrip('\n').replace('\n', eol)
        if '<PackageReleaseNotes>' in raw:
            s = re.sub(r'<PackageReleaseNotes>.*?</PackageReleaseNotes>', lambda _: f'<PackageReleaseNotes>{body}</PackageReleaseNotes>', raw, count=1, flags=re.S)
        else:
            s = raw.replace('</PropertyGroup>', f'  <PackageReleaseNotes>{body}</PackageReleaseNotes>{eol}  </PropertyGroup>', 1)
        io.open(path, 'w', encoding='utf-8-sig' if bom else 'utf-8', newline='').write(s)
    print(f'Release notes of all {len(m["libraries"])} projects are the CHANGELOG.md section for v{version}.')


def set_version(new):
    if not re.fullmatch(r'\d+\.\d+\.\d+', new):
        sys.exit('version must look like 4.6.0')
    changelog_notes(new)    # before anything changes: a version without its changelog section can't be released
    m = manifest()
    old = m['version']
    text = io.open(os.path.join(REPO, 'packages.json'), encoding='utf-8').read()
    io.open(os.path.join(REPO, 'packages.json'), 'w', encoding='utf-8', newline='').write(re.sub(r'("version":\s*")[^"]+(")', r'\g<1>' + new + r'\2', text, count=1))
    for lib in m['libraries']:
        path = os.path.join(REPO, lib['project'])
        raw = io.open(path, encoding='utf-8-sig', newline='').read()
        bom = io.open(path, 'rb').read(3) == b'\xef\xbb\xbf'
        s = re.sub(r'<Version>[^<]*</Version>', f'<Version>{new}</Version>', raw, count=1)
        io.open(path, 'w', encoding='utf-8-sig' if bom else 'utf-8', newline='').write(s)
    hn = os.path.join(REPO, 'NextGenSoftware.Holochain.HoloNET.HyperNET', 'HyperNET.cs')
    if os.path.exists(hn):
        raw = io.open(hn, encoding='utf-8-sig', newline='').read()
        io.open(hn, 'w', encoding='utf-8', newline='').write(re.sub(r'(public const string Version = ")[^"]+(")', r'\g<1>' + new + r'\2', raw))
    # Every template, whatever version it was left at: replacing only the previous version left templates of 4.6.2 creating apps on 4.6.0 or 4.6.1.
    for tj in template_files():
        t = io.open(tj, encoding='utf-8', newline='').read()
        io.open(tj, 'w', encoding='utf-8', newline='').write(TEMPLATE_VERSION.sub(lambda v: v.group(1) + new + v.group(2), t))
    write_release_notes(new)
    docs()
    print(f'Family version {old} -> {new}, with the release notes from CHANGELOG.md. Commit, push and run the publish job.')


def main():
    a = sys.argv[1:]
    if not a or a[0] in ('-h', '--help'):
        print(__doc__)
    elif a[0] == 'list':
        for _, _, pid in packages():
            print(pid)
    elif a[0] == 'check':
        check(partial='--partial' in a)
    elif a[0] == 'pack':
        pack(a[1], [a[i + 1] for i, x in enumerate(a) if x == '--only'])
    elif a[0] == 'verify-packed':
        verify_packed(a[1])
    elif a[0] == 'smoke':
        smoke(*a[1:])
    elif a[0] == 'compat':
        compat(*a[1:])
    elif a[0] == 'verify-nuget':
        verify_nuget(int(a[a.index('--wait') + 1]) if '--wait' in a else 0)
    elif a[0] == 'docs':
        docs()
    elif a[0] == 'release-notes':
        write_release_notes()
    elif a[0] == 'set-version':
        set_version(a[1])
    else:
        sys.exit('unknown command: ' + a[0])


if __name__ == '__main__':
    main()
