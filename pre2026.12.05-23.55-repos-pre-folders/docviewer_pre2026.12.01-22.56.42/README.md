# docviewer

A small viewer for a folder of Markdown documents. It reads the Alphalisk header block and the `RM.` tags at the top of each file, builds an index grouped by document kind, searches names, header fields, tags and text, and renders each page.

It is one static page (`index.html`, `viewer.css`, `viewer.js`). There is no build step, no dependency and no network access. Files are read inside your browser tab and are not uploaded.

## Use it

Open `index.html` in a current Chrome or Edge and press **Open folder**. Other browsers fall back to the "or pick files" control, which also takes a whole folder. To try it without a folder of your own, serve this directory (`python3 -m http.server`, then open `http://localhost:8000/`) and press **Load sample**, or open the `sample/` folder with **Open folder**.

## Open a folder by URL

Serve the docviewer and the documents from one web server, then open `index.html?src=<folder>`. The folder is relative to the page or an absolute path on the same server, for example `index.html?src=../bot%20docs/`. Spaces may be written as `%20` or as a plain space. No picker appears: the viewer loads the folder, shows the table of contents grouped by kind, and opens `00_README.md` (otherwise `README.md` in the root, otherwise the first file by name) in the page. Hash links to single pages keep working.

The folder list comes from `manifest.json` in that folder when it exists: a JSON array of relative `.md` paths. `make-manifest.py <folder>` writes one (standard library only, dot-folders included). Without a manifest the viewer reads the server's directory listing in the style of `python3 -m http.server`, recurses into subfolders (including dot-folders) to depth 8, and keeps only `.md` files. A server that offers neither cannot be opened this way; use the picker.

Only same-origin folders are accepted. A `src` with a scheme, a host (`//host`) or a backslash is refused with a message, and nothing is fetched from another origin.

Tested: `?src` parsing and rejection, the listing parser, and a full load against a real `python3 -m http.server` folder with a space in its name, a dot-folder and a subfolder, by manifest and by listing, under Node (`node test/srctest.js <port> "?src=..%2Ffolder"`; it needs the server running). Not tested: a real browser.

## What it understands

A document may begin with lines of the form `**Key:** value`, followed by an optional fenced block tagged `tags` holding `Key: value` lines. Those become the header panel and the tag chips above the page. Files without a header open as plain Markdown. When a file name follows `YYYY.MM.DD-HH.MM_type_theme.md`, the date, kind and theme are read from the name and used to group and label the index.

Search is case-insensitive and matches every term you type. A file-name hit ranks above a text hit. The prefixes `kind:spec`, `tag:lifecycle` and `name:plan` narrow a term to one field. Clicking a tag chip filters the index by that tag key.

Links to other `.md` files in the opened folder, and `[[wiki links]]` by file name, open inside the viewer. A link whose target is not in the folder is drawn dotted red. Web links open in a new tab. Links with any other scheme are shown as plain text.

## Limits

The Markdown renderer is small and written for these documents. It handles headings, paragraphs, emphasis, inline and fenced code, links, one level of lists, block quotes, tables and rules. It does not render images, nested lists (their lines are folded into the parent item), footnotes or raw HTML; raw HTML is shown as text.

Tested: header, tag, search and render logic against the sample folder under Node with a stubbed page, and escaping of script text in a document. Not tested: the page in a real browser, the folder picker, and very large folders.

## Licence

MIT. See `LICENSE`; the copyright holder is left as the placeholder `{copyright holder}` to be filled in by the publisher.
