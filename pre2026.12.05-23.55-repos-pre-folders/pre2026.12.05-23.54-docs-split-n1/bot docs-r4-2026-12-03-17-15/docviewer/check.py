#!/usr/bin/env python3
"""Dependency-free checks of the portable viewer against an isolated collection."""
import importlib.util
from pathlib import Path
import tempfile
import sys
import threading
import unittest
import urllib.error
import urllib.request

sys.dont_write_bytecode = True
spec = importlib.util.spec_from_file_location("portable_viewer", Path(__file__).with_name("serve.py"))
module = importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)


class PortableViewerChecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.temp = tempfile.TemporaryDirectory(prefix="documentation viewer checks ")
        cls.root = Path(cls.temp.name)
        docs = cls.root / "example-docs"
        story = docs / "story"
        story.mkdir(parents=True)
        (docs / "reference").mkdir()
        (cls.root / "versions" / "demo" / "src").mkdir(parents=True)
        (cls.root / "manuals").mkdir()
        (cls.root / ".git").mkdir()
        (cls.root / ".super").mkdir()
        (cls.root / ".super" / "results.jsonl").write_text("{}\n", encoding="utf-8")
        (cls.root / ".git" / "config").write_text("not served", encoding="utf-8")
        chapters = [f"{i:02}_chapter.md" for i in range(1, 7)]
        readme = "# Collection\n\n## Story\n\n" + "\n".join(f"{i}. [Chapter {i}](story/{name}). Chapter description." for i, name in enumerate(chapters, 1))
        readme += "\n\n## Reference\n\n1. [Sources](reference/sources.md)\n"
        (docs / "00_README.md").write_text(readme, encoding="utf-8")
        for index, name in enumerate(chapters, 1):
            (story / name).write_text(f"# Chapter {index}\n\n| Need | Result |\n|---|---|\n| Table | Renders |\n\n`versions/demo/src/example.cs`\n\n[Manual](../../manuals/manual.pdf)\n", encoding="utf-8")
        (docs / "reference" / "sources.md").write_text("# Sources\n\nSource list.\n", encoding="utf-8")
        (cls.root / "versions" / "demo" / "src" / "example.cs").write_text("class Example {}\n", encoding="utf-8")
        cls.pdf = b"%PDF-1.4\nfixture bytes for HTTP transfer checks\n%%EOF\n"
        (cls.root / "manuals" / "manual.pdf").write_bytes(cls.pdf)
        viewer = module.Viewer(cls.root, "example-docs/00_README.md")
        cls.server = module.http.server.ThreadingHTTPServer(("127.0.0.1", 0), module.handler_for(viewer))
        cls.thread = threading.Thread(target=cls.server.serve_forever, daemon=True)
        cls.thread.start()
        cls.base = f"http://127.0.0.1:{cls.server.server_port}"

    @classmethod
    def tearDownClass(cls):
        cls.server.shutdown()
        cls.server.server_close()
        cls.thread.join()
        cls.temp.cleanup()

    def get(self, path, **kwargs):
        return urllib.request.urlopen(urllib.request.Request(self.base + path, **kwargs), timeout=5)

    def test_home_redirect_and_bundled_assets(self):
        with self.get("/") as result:
            self.assertTrue(result.url.endswith("/example-docs/00_README.md"))
            page = result.read().decode()
            self.assertIn('/_viewer/assets/marked-12.0.2.min.js', page)
            self.assertNotIn('https://cdn.', page)
        for asset in ("viewer.css", "viewer.js", "marked-12.0.2.min.js"):
            with self.get("/_viewer/assets/" + asset) as result:
                self.assertEqual(result.read(), (module.ASSETS / asset).read_bytes())

    def test_six_chapter_navigation_and_separate_reference_list(self):
        for chapter in range(1, 7):
            with self.get(f"/example-docs/story/{chapter:02}_chapter.md") as result:
                page = result.read().decode()
                self.assertIn('class="ct"', page)
                self.assertEqual('class="pv"' in page, chapter > 1)
                self.assertEqual('class="nx"' in page, chapter < 6)
                if chapter < 6:
                    self.assertIn(f'/example-docs/story/{chapter + 1:02}_chapter.md', page)
                if chapter > 1:
                    self.assertIn(f'/example-docs/story/{chapter - 1:02}_chapter.md', page)
                self.assertNotIn('/example-docs/reference/sources.md', page)

    def test_source_link_and_plain_source_serving(self):
        with self.get("/example-docs/story/01_chapter.md") as result:
            self.assertIn('](/versions/demo/src/example.cs)', result.read().decode())
        with self.get("/versions/demo/src/example.cs") as result:
            self.assertEqual(result.headers.get_content_type(), "text/plain")
            self.assertEqual(result.read(), b"class Example {}\n")

    def test_contents_can_also_be_the_first_chapter(self):
        docs = self.root / "first-chapter-index"
        docs.mkdir(exist_ok=True)
        first = docs / "D01_00_README.md"
        second = docs / "D02_interfaces.md"
        first.write_text("# First chapter\n\n## Reading order\n\n"
                         "1. [First chapter](D01_00_README.md)\n"
                         "2. [Interfaces](D02_interfaces.md)\n", encoding="utf-8")
        second.write_text("# Interfaces\n", encoding="utf-8")
        viewer = module.Viewer(docs, first.name)
        first_navigation = viewer.prev_next(first)
        self.assertIn('class="nx" href="/D02_interfaces.md"', first_navigation)
        self.assertNotIn('class="nx" href="/D01_00_README.md"', first_navigation)
        second_navigation = viewer.prev_next(second)
        self.assertIn('class="pv" href="/D01_00_README.md"', second_navigation)
        self.assertNotIn('class="nx"', second_navigation)

    def test_pdf_full_head_and_range(self):
        with self.get("/manuals/manual.pdf") as result:
            self.assertEqual(result.headers.get_content_type(), "application/pdf")
            self.assertEqual(result.read(), self.pdf)
        with self.get("/manuals/manual.pdf", method="HEAD") as result:
            self.assertEqual(int(result.headers["Content-Length"]), len(self.pdf))
            self.assertEqual(result.read(), b"")
        for header, expected in [("bytes=0-7", self.pdf[:8]), ("bytes=-6", self.pdf[-6:])]:
            with self.get("/manuals/manual.pdf", headers={"Range": header}) as result:
                self.assertEqual(result.status, 206)
                self.assertEqual(result.read(), expected)
        with self.assertRaises(urllib.error.HTTPError) as error:
            self.get("/manuals/manual.pdf", headers={"Range": "bytes=9999-"})
        self.assertEqual(error.exception.code, 416)
        error.exception.close()

    def test_hidden_and_outside_paths_are_not_served(self):
        for path in ("/.git/config", "/%2e%2e/outside", "/_viewer/assets/../serve.py"):
            with self.assertRaises(urllib.error.HTTPError) as error:
                self.get(path)
            self.assertEqual(error.exception.code, 404)
            error.exception.close()
        with self.get("/.super/results.jsonl") as result:
            self.assertEqual(result.read(), b"{}\n")
        outside = self.root.parent / "not-in-collection"
        self.assertIsNone(module.Viewer(self.root, "unused").inside(outside))

    def test_directory_urls_and_script_data_escaping(self):
        with self.get("/versions") as result:
            self.assertTrue(result.url.endswith("/versions/"))
        viewer = module.Viewer(self.root, "unused")
        page = viewer.render(self.root / "page.md", "</script><script>window.bad=1</script>")
        self.assertNotIn("<script>window.bad", page)
        self.assertIn("\\u003c/script\\u003e", page)


if __name__ == "__main__":
    unittest.main(verbosity=2)
