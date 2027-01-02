#!/usr/bin/env python3
"""The GitHub release title and description for a HoloNET version, built from CHANGELOG.md.

  python scripts/release_notes.py check [vX.Y.Z]                       fails when the version (default: packages.json) has no real changelog section
  python scripts/release_notes.py write vX.Y.Z <nupkg dir> <out dir>   writes title.txt and notes.md: the changelog section, NuGet links and a compare link
  python scripts/release_notes.py package vX.Y.Z                       prints the NuGet release notes every package of that version carries

Every workflow that creates a HoloNET release uses this, and runs "check" before anything is published, so a release can't go out without its description.
"""
import json
import os
import re
import sys

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
URL = 'https://github.com/holochain-open-dev/holochain-client-csharp'
HEADING = re.compile(r'^## (v\d+\.\d+\.\d+)(?=\s|$)([^\n]*)\n', re.M)
PACKAGE = re.compile(r'(NextGenSoftware\.Holochain\.HoloNET\..+?)\.(\d+\.\d+\.\d+)\.nupkg$')
MIN_LENGTH = 60   # characters: a title or a lone link is not a description


def sections(changelog):
    """[(tag, rest of the heading, text)], newest first."""
    changelog = changelog.replace('\r\n', '\n')
    found = list(HEADING.finditer(changelog))
    ends = [m.start() for m in found[1:]] + [len(changelog)]
    return [(m.group(1), m.group(2).strip(), changelog[m.end():end].strip()) for m, end in zip(found, ends)]


def section(changelog, tag):
    """(rest of the heading, text, previous tag or None). Raises ValueError when there is no usable section."""
    every = sections(changelog)
    for i, (name, rest, text) in enumerate(every):
        if name == tag:
            if len(text) < MIN_LENGTH:
                raise ValueError(f'The CHANGELOG.md section for {tag} is empty or too short to be a release description.')
            return rest, text, every[i + 1][0] if i + 1 < len(every) else None
    raise ValueError(f'CHANGELOG.md has no "## {tag} - <date>" section. Write it before releasing.')


def unwrap(text):
    """Joins hard-wrapped lines: GitHub shows every newline in a release description as a line break."""
    out, code = [], False
    for line in text.split('\n'):
        fence = line.strip().startswith('```')
        new_block = code or fence or not line.strip() or re.match(r'\s*([-*+] |\d+\. |#|\||>)', line)
        if out and not new_block and out[-1].strip() and not re.match(r'\s*(#|\||```)', out[-1]):
            out[-1] = out[-1].rstrip() + ' ' + line.strip()
        else:
            out.append(line.rstrip())
        if fence:
            code = not code
    return '\n'.join(out)


def absolute_links(text, tag):
    """Relative links work in the repository but not on the releases page."""
    def fix(m):
        target = m.group(2)
        if re.match(r'(https?:|mailto:|#)', target):
            return m.group(0)
        return f'[{m.group(1)}]({URL}/{"tree" if target.endswith("/") else "blob"}/{tag}/{target})'
    return re.sub(r'\[([^\]]+)\]\(([^)\s]+)\)', fix, text)


def title(tag, rest):
    note = re.search(r'\((.+)\)\s*$', rest)
    return f'HoloNET {tag[1:]}' + (f' - {note.group(1)}' if note else '')


def notes(changelog, tag, files):
    _, text, previous = section(changelog, tag)
    found = sorted(m.groups() for m in map(PACKAGE.match, files) if m)
    if not found:
        raise ValueError('No HoloNET packages to list in the release description.')
    main = [p for p in found if '.Embedded' not in p[0]]
    body = absolute_links(unwrap(text), tag) + '\n\n### NuGet packages\n\n'
    body += '\n'.join(f'- [{name} {version}](https://www.nuget.org/packages/{name}/{version})' for name, version in main)
    if len(found) > len(main):
        body += (f'\n\nPlus {len(found) - len(main)} `.Embedded` packages with the Holochain conductor included for offline use '
                 f'([full package list]({URL}/blob/{tag}/docs/packages.md)).')
    body += '\n\n'
    if previous:
        body += f'**Full changelog:** {URL}/compare/{previous}...{tag} · '
    return body + f'[CHANGELOG.md]({URL}/blob/main/CHANGELOG.md) · [Docs]({URL}/tree/main/docs)\n'


def package_notes(changelog, tag):
    """What every package of the version shows as its NuGet release notes: a line naming the release, then the changelog section.
    holonet_packages.py writes it into each project, and verify-packed fails when a packed package carries anything else."""
    rest, text, _ = section(changelog, tag)
    heading = f'HoloNET {tag[1:]}' + (f' {rest}' if rest else '')
    return f'{heading}\n\nEvery HoloNET package is released together at this version. Release: {URL}/releases/tag/{tag}\n\n{absolute_links(unwrap(text), tag)}\n'


def read(*path):
    with open(os.path.join(REPO, *path), encoding='utf-8-sig') as f:
        return f.read()


def main(a):
    try:
        if a and a[0] == 'check' and len(a) <= 2:
            tag = a[1] if len(a) == 2 else 'v' + json.loads(read('packages.json'))['version']
            section(read('CHANGELOG.md'), tag)
            print(f'{tag} has its release description in CHANGELOG.md.')
            return 0
        if len(a) == 2 and a[0] == 'package':
            sys.stdout.write(package_notes(read('CHANGELOG.md'), a[1]))
            return 0
        if len(a) == 4 and a[0] == 'write':
            changelog = read('CHANGELOG.md')
            body = notes(changelog, a[1], os.listdir(a[2]))
            os.makedirs(a[3], exist_ok=True)
            for name, value in (('title.txt', title(a[1], section(changelog, a[1])[0])), ('notes.md', body)):
                with open(os.path.join(a[3], name), 'w', encoding='utf-8', newline='\n') as f:
                    f.write(value)
            print(f'Wrote the release title and description for {a[1]} ({len(body)} characters).')
            return 0
    except ValueError as e:
        print(f'ERROR: {e}', file=sys.stderr)
        return 1
    print(__doc__)
    return 2


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
