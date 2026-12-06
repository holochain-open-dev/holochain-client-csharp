"""python -m unittest discover -s scripts -p "test_release_notes.py" """
import os
import sys
import tempfile
import unittest

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import release_notes as r

LOG = '''# Changelog

## v1.2.10 - 2026-02-02

''' + 'Ten. ' * 20 + '''

## v1.2.1 - 2026-01-02 (Holochain 0.7.1)

- **First.** A line that is hard-wrapped
  onto a second line, with a [guide](docs/a.md) and a [site](https://example.org).
- Second.

## v1.2.0 - 2026-01-01

Short.
'''
FILES = ['NextGenSoftware.Holochain.HoloNET.API.1.2.1.nupkg', 'NextGenSoftware.Holochain.HoloNET.API.Embedded.1.2.1.nupkg', 'x.zip']


class ReleaseNotes(unittest.TestCase):
    def test_full_description(self):
        body = r.notes(LOG, 'v1.2.1', FILES)
        self.assertIn('hard-wrapped onto a second line', body)
        self.assertIn('\n- Second.', body)
        self.assertIn(r.URL + '/blob/v1.2.1/docs/a.md', body)
        self.assertIn('(https://example.org)', body)
        self.assertIn('https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API/1.2.1', body)
        self.assertIn('Plus 1 `.Embedded`', body)
        self.assertIn('/compare/v1.2.0...v1.2.1', body)
        self.assertNotIn('Ten.', body)

    def test_title(self):
        self.assertEqual(r.title('v1.2.1', r.section(LOG, 'v1.2.1')[0]), 'HoloNET 1.2.1 - Holochain 0.7.1')
        self.assertEqual(r.title('v1.2.10', r.section(LOG, 'v1.2.10')[0]), 'HoloNET 1.2.10')

    def test_missing_or_thin_section_fails(self):
        for tag in ('v1.2.0', 'v9.9.9', 'v1.2'):
            with self.assertRaises(ValueError):
                r.section(LOG, tag)
            self.assertEqual(r.main(['check', 'v9.9.9']), 1)

    def test_no_packages_fails(self):
        with self.assertRaises(ValueError):
            r.notes(LOG, 'v1.2.1', ['x.zip'])

    def test_windows_line_endings(self):
        self.assertEqual(r.notes(LOG.replace('\n', '\r\n'), 'v1.2.1', FILES), r.notes(LOG, 'v1.2.1', FILES))

    def test_this_repository(self):
        self.assertEqual(r.main(['check']), 0)

    def test_write(self):
        with tempfile.TemporaryDirectory() as d:
            packages = os.path.join(d, 'p')
            os.mkdir(packages)
            open(os.path.join(packages, 'NextGenSoftware.Holochain.HoloNET.API.4.6.2.nupkg'), 'w').close()
            self.assertEqual(r.main(['write', 'v4.6.2', packages, os.path.join(d, 'o')]), 0)
            with open(os.path.join(d, 'o', 'notes.md'), encoding='utf-8') as f:
                self.assertIn('holonet-signalr', f.read())


if __name__ == '__main__':
    unittest.main()
