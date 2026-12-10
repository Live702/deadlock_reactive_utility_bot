**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.03-21.49
**Updated:** 2026.12.03-21.49
**Purpose:** Regenerate and inspect the documentation’s Occult Industrial SVG diagrams.
**Audience:** The attending developer’s LLM.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: program
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex)
RM.prov.grounding: The supplied visual style guide, preserved vector sources and the checked portable SVG renderer
```

# Diagram maintenance

The diagrams use the Occult Industrial helper under `.super/reference/` and the shared palette in `diagrams/design-tokens.json`.

From the documentation repository root, regenerate the code-native SVG assets with Python 3:

```sh
python3 .super/diagram-tools/render_diagrams.py
```

The renderer uses only Python’s standard library and the preserved vector sources beside it. It performs no downloads, game operations or external writes. It overwrites the diagram assets and updates the D02 team-map image link. Commit any intentional manual diagram changes before regeneration.

The `source` folder preserves the pre-refresh artwork and original team-map vector for provenance and repeatable layout work. Those are historical sources, not the current reader-facing diagrams. The original supplied PNG is also retained in `diagrams/`.

After a change, open the affected diagrams and chapters in the viewer. Check text inside cards, arrow direction and visibility, labels, image links, full-size reading and page navigation. Preserve the distinction between demonstrated behavior, intended responsibilities and partial comparison evidence.
