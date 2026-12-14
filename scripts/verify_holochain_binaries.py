#!/usr/bin/env python3
"""Verify every native binary committed to this repository against holochain-binaries.manifest.json.

A tracked file counts as a native binary when its extension is .exe, .dll, .so or .dylib, or when its first bytes are a
Windows (MZ), Linux (ELF) or macOS (Mach-O) executable header, so a renamed or extension-less binary cannot slip past.

Fails (exit 1) when:
- a native binary is tracked that the manifest does not list;
- a listed file is missing, or its SHA-256 differs from the manifest;
- a manifest entry is malformed (missing fields, bad SHA-256, duplicate path);
- NextGenSoftware.Holochain.HoloNET.Client/Resources/ConductorHashes.json exists and gives the upstream asset a different
  SHA-256 from the manifest.

Run from anywhere: paths are resolved from the repository root. Any unexpected error also exits non-zero.
"""
import hashlib
import json
import re
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
MANIFEST = ROOT / "holochain-binaries.manifest.json"
CONDUCTOR_HASHES = ROOT / "NextGenSoftware.Holochain.HoloNET.Client" / "Resources" / "ConductorHashes.json"
BINARY_EXT = re.compile(r"\.(exe|dll|so|dylib)$", re.IGNORECASE)
MAGIC = (b"MZ", b"\x7fELF", b"\xfe\xed\xfa\xce", b"\xfe\xed\xfa\xcf", b"\xce\xfa\xed\xfe", b"\xcf\xfa\xed\xfe",
         b"\xca\xfe\xba\xbe")
SHA256 = re.compile(r"^[0-9a-f]{64}$")
CONDUCTOR_TOOLS = ("hc", "holochain")
CONDUCTOR_KEYS = ("version", "upstreamTag", "upstreamCommit", "upstreamAsset", "upstreamUrl")


def sha256(path: Path) -> str:
    h = hashlib.sha256()
    with path.open("rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def is_native_binary(rel: str) -> bool:
    if BINARY_EXT.search(rel):
        return True
    p = ROOT / rel
    if not p.is_file():
        return False
    with p.open("rb") as f:
        head = f.read(4)
    return any(head.startswith(m) for m in MAGIC)


def main() -> int:
    manifest = json.loads(MANIFEST.read_text(encoding="utf-8"))
    conductor_hashes = (json.loads(CONDUCTOR_HASHES.read_text(encoding="utf-8"))
                        if CONDUCTOR_HASHES.is_file() else None)
    errors = []
    listed = set()
    for entry in manifest["binaries"]:
        path = entry.get("path")
        if not path:
            errors.append(f"manifest entry without a path: {entry!r}")
            continue
        if path in listed:
            errors.append(f"DUPLICATE manifest entry: {path}")
        listed.add(path)
        want = str(entry.get("sha256", "")).lower()
        if not SHA256.match(want):
            errors.append(f"manifest entry {path!r} has no valid sha256")
        required = ("tool",) + (CONDUCTOR_KEYS if entry.get("tool") in CONDUCTOR_TOOLS else ("note",))
        for key in required:
            if not entry.get(key):
                errors.append(f"manifest entry {path!r} has no {key}")
        if conductor_hashes is not None and entry.get("tool") in CONDUCTOR_TOOLS:
            upstream = conductor_hashes.get(entry.get("version"), {}).get(entry.get("upstreamAsset"))
            if upstream != want:
                errors.append(f"CONDUCTOR TABLE MISMATCH: {path} is {want} in the manifest, "
                              f"{upstream} in {CONDUCTOR_HASHES.relative_to(ROOT).as_posix()}")
        p = ROOT / path
        if not p.is_file():
            errors.append(f"MISSING: {path}")
            continue
        got = sha256(p)
        if got != want:
            errors.append(f"HASH MISMATCH: {path} is {got}, manifest says {want}")

    out = subprocess.run(["git", "-C", str(ROOT), "ls-files", "-z"], capture_output=True, check=True).stdout
    tracked = [f for f in out.decode("utf-8").split("\0") if f]
    if not tracked:
        errors.append("git ls-files returned no files")
    for f in tracked:
        if f not in listed and is_native_binary(f):
            errors.append(f"NOT IN MANIFEST: {f}")

    if errors:
        print("Native binary verification FAILED:")
        for e in errors:
            print("  " + e)
        return 1
    print(f"PASS: {len(listed)} committed native binaries match holochain-binaries.manifest.json.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
