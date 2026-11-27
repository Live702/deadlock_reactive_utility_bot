import importlib.util
from pathlib import Path
import tempfile
import unittest

spec = importlib.util.spec_from_file_location("corpus", Path(__file__).resolve().parents[2] / "scripts/replay_corpus.py")
corpus = importlib.util.module_from_spec(spec)
spec.loader.exec_module(corpus)


class FreezeTests(unittest.TestCase):
    def test_real_copy_verified_readonly_original_unchanged(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            source = root / "original"
            source.write_bytes(b"exact bytes\x00\xff")
            before = source.stat()
            meta = corpus.verified_copy(source, root / "frozen/copy")
            self.assertEqual(source.read_bytes(), (root / "frozen/copy").read_bytes())
            self.assertEqual(source.stat().st_mtime_ns, before.st_mtime_ns)
            self.assertNotEqual(source.stat().st_ino, (root / "frozen/copy").stat().st_ino)
            corpus.verify_files(root / "frozen", {"copy": meta}, True)
            with self.assertRaises(FileExistsError):
                corpus.verified_copy(source, root / "frozen/copy")

    def test_symlinks_and_escaping_paths_rejected(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            (root / "real").write_bytes(b"unchanged")
            (root / "link").symlink_to(root / "real")
            with self.assertRaises(ValueError):
                corpus.verified_copy(root / "link", root / "copy")
            for relative in ("../escape", "/absolute", "link"):
                with self.subTest(relative=relative), self.assertRaises(ValueError):
                    corpus.inside(root, relative)

    def test_corruption_or_writable_frozen_file_rejected(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            path = root / "file"
            path.write_bytes(b"data")
            meta = {"bytes": 4, "sha256": corpus.sha(path)}
            with self.assertRaises(ValueError):
                corpus.verify_files(root, {"file": meta}, True)
            path.write_bytes(b"evil")
            with self.assertRaises(ValueError):
                corpus.verify_files(root, {"file": meta}, False)


if __name__ == "__main__":
    unittest.main()
