#!/usr/bin/env python3
"""Optional browser verification. Requires Playwright/Chromium in the test environment only."""
import importlib.util
import json
from pathlib import Path
import shutil
import subprocess
import sys
from datetime import datetime, timezone
from urllib.parse import urlsplit

from playwright.sync_api import sync_playwright

sys.dont_write_bytecode = True
PACKAGE = Path(__file__).resolve().parent
spec = importlib.util.spec_from_file_location("viewer_checks", PACKAGE / "check.py")
checks = importlib.util.module_from_spec(spec)
spec.loader.exec_module(checks)


def main():
    fixture = checks.PortableViewerChecks
    fixture.setUpClass()
    server = None
    try:
        copied = fixture.root / "web-viewer"
        shutil.copytree(PACKAGE, copied, ignore=shutil.ignore_patterns("__pycache__", "*.pyc"))
        (fixture.root / "other-project-docs/reference/sources.md").write_text(
            "# Sources\n\n| File | Use |\n|---|---|\n| Source | Reference |\n", encoding="utf-8")
        server = subprocess.Popen([sys.executable, "-I", str(copied / "serve.py"), "--docs", str(fixture.root), "--start", "other-project-docs/00_README.md", "--port", "0"],
                                  cwd=fixture.root.parent, stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True)
        url = server.stdout.readline().strip()
        assert url.startswith("http://127.0.0.1:") and url.endswith("/"), server.stderr.read() if not url else url
        errors, requests = [], []
        with sync_playwright() as playwright:
            browser = playwright.chromium.launch(headless=True)
            context = browser.new_context()

            def local_only(route):
                if route.request.url.startswith(url):
                    requests.append(route.request.url)
                    route.continue_()
                else:
                    errors.append("unexpected external request")
                    route.abort()

            context.route("**/*", local_only)
            page = context.new_page()
            page.on("pageerror", lambda error: errors.append(str(error)))
            assert page.goto(url, wait_until="networkidle").status == 200
            assert page.locator("h1").inner_text() == "Collection"
            page.get_by_role("link", name="Chapter 1", exact=True).click()
            page.wait_for_load_state("networkidle")
            assert page.locator("h1").inner_text() == "Chapter 1"
            assert page.locator("h1").get_attribute("id") == "chapter-1"
            assert page.locator("table tbody tr").count() == 1
            assert page.locator("table").get_attribute("aria-hidden") == "true"
            assert page.locator("#g span").count() > 3
            assert page.locator('a[href="/versions/demo/src/example.cs"]').count() == 1
            for chapter in range(1, 6):
                page.locator(".pn .nx").click()
                page.wait_for_load_state("networkidle")
                assert page.locator("h1").inner_text() == f"Chapter {chapter + 1}"
            assert page.locator(".pn .nx").count() == 0
            page.locator(".pn .pv").click()
            page.wait_for_load_state("networkidle")
            assert page.locator("h1").inner_text() == "Chapter 5"
            page.locator(".pn .ct").click()
            page.wait_for_load_state("networkidle")
            assert page.locator("h1").inner_text() == "Collection"
            page.goto(url + "other-project-docs/reference/sources.md", wait_until="networkidle")
            assert page.locator("table").get_attribute("aria-hidden") is None
            page.goto(url + "other-project-docs/story/01_chapter.md", wait_until="networkidle")
            with page.expect_response(lambda response: response.url.endswith("/manuals/manual.pdf")) as pdf:
                page.get_by_role("link", name="Manual", exact=True).click()
            assert pdf.value.headers["content-type"] == "application/pdf"
            # Chromium's PDF navigation can consume its protocol response body.
            # Check the transferred bytes independently through the same server.
            assert context.request.get(url + "manuals/manual.pdf").body() == fixture.pdf
            page.goto(url + "other-project-docs/story/01_chapter.md", wait_until="networkidle")
            page.locator('a[href="/versions/demo/src/example.cs"]').click()
            page.wait_for_load_state("networkidle")
            assert "class Example {}" in page.locator("body").inner_text()
            page.set_viewport_size({"width": 390, "height": 844})
            page.goto(url + "other-project-docs/story/01_chapter.md", wait_until="networkidle")
            assert page.locator("table").is_visible()
            assert not errors, errors
            version = browser.version
            context.close()
            browser.close()
        result = {
            "checked_at_utc": datetime.now(timezone.utc).isoformat(),
            "stdlib_checks": 6, "browser": "Chromium " + version,
            "browser_python": sys.version.split()[0],
            "copied_to_path_with_spaces": True, "launched_from_unrelated_cwd": True,
            "alternate_port": urlsplit(url).port, "external_requests": 0, "javascript_errors": errors,
            "browser_checks": ["README links and six chapters", "Previous / Contents / Next",
                               "GFM table cells", "heading anchors", "source-line gutter",
                               "reference read-aloud tables preserved", "back-ticked source link and plain source response",
                               "linked PDF MIME and bytes (HTTP fixture)", "390px viewport rendering"],
            "windows_launcher_execution": "not run; native Windows launcher unverified",
            "fixture_only": True, "real_collection_check": "pending other-project-docs population"}
        report = PACKAGE / "docs" / "verification" / "verification.json"
        report.parent.mkdir(parents=True, exist_ok=True)
        previous = json.loads(report.read_text(encoding="utf-8")) if report.exists() else {}
        result["windows_launcher_execution"] = previous.get("windows_launcher_execution", result["windows_launcher_execution"])
        for field in ("original_viewer_source", "bundled_asset_hashes", "real_collection_check"):
            if field in previous:
                result[field] = previous[field]
        if isinstance(result.get("real_collection_check"), dict):
            result["fixture_only"] = False
        report.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
        print(json.dumps(result, indent=2))
    finally:
        if server is not None:
            server.terminate()
            try:
                server.communicate(timeout=5)
            except subprocess.TimeoutExpired:
                server.kill()
                server.communicate()
        fixture.tearDownClass()


if __name__ == "__main__":
    main()
