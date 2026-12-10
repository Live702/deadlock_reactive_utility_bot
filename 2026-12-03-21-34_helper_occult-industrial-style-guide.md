**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.03-21.34
**Updated:** 2026.12.03-21.34
**Purpose:** Define the Occult Industrial visual design system for the project’s technical documentation, diagrams and engineering interfaces.
**Audience:** Implementing LLMs, designers and the attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), transcribing the attending developer’s supplied design system
RM.prov.grounding: USER’s Occult Industrial version 1.0 design-system guide and supplied technical architecture screenshot
```

# Occult Industrial: visual style guide

**Version:** 1.0  
**Category:** Technical dashboard, engineering interface, data visualization and system architecture.  
**Direction:** Deadlock-inspired gothic industrial × technical engineering dashboard.

Use the supplied technical architecture screenshot as the structural reference. Use Deadlock’s gothic industrial atmosphere, vintage New York architecture, occult visual language and muted historical palette for color and material character. The result should feel like an advanced engineering system built inside that visual world.

This is an implementation guide: it defines reusable tokens, component rules, diagram relationships and verification requirements.

## 1. Design philosophy

Combine three identities:

1. **Technical engineering software:** structured information, precise relationships, architecture diagrams and diagnostics.
2. **Gothic industrial atmosphere:** charcoal surfaces, aged-metal tones, weathered stone, restrained vintage influences and subtle supernatural undertones.
3. **Modern data visualization:** distinct categories, accessible contrast, clear legends and disciplined hierarchy.

The interface is a sophisticated technical instrument. Its atmosphere comes from the palette, typography and layout.

Use dark atmospheric backgrounds; muted color combinations; high information density with clear organization; distinct functional sections; thin borders; restrained saturation; consistent alignment and spacing; precise connectors; varied chart colors; and readable technical typography.

**Do not make the interface predominantly green or blue.** The palette spans burgundy, oxide red, gold, brass, copper, dusty blue, teal, olive, sage, violet, parchment, charcoal and graphite.

## 2. Master color system

Define all colors as reusable tokens. Assign roles consistently rather than inventing component colors.

### Base backgrounds

| Token | HEX | Use |
|---|---|---|
| background-primary | #171716 | Main background |
| background-secondary | #191716 | Alternate dark surface |
| background-tertiary | #202322 | Secondary application surface |
| background-panel | #303431 | Primary content panels |
| background-elevated | #34332B | Elevated cards |
| background-hover | #41413A | Hovered elements |
| background-inset | #111817 | Deep inset panels |

Avoid pure black and excessive gradients. Surface differences should establish depth.

### Borders

| Token | HEX | Use |
|---|---|---|
| border-subtle | #343B35 | Internal dividers |
| border-default | #55564E | Standard card borders |
| border-emphasis | #806047 | Selected or emphasized panels |
| border-blue | #485D75 | Information panels |
| border-green | #687D58 | Active or successful sections |

Use 1px borders normally and 2px for important selected states. Avoid bright white borders.

### Typography colors

| Token | HEX | Use |
|---|---|---|
| text-primary | #E9E0CA | Main headings and important text |
| text-secondary | #C9BEA5 | Descriptions |
| text-muted | #A89A78 | Secondary labels |
| text-subtle | #85847A | Metadata and timestamps |
| text-disabled | #62635C | Disabled controls |
| text-inverted | #171716 | Text on bright accents |

Prefer warm ivory to pure white. Small essential text still needs sufficient contrast; use a brighter text token when a muted token is inadequate on its surface.

### Accent palette

| Family | Name | HEX | Use |
|---|---|---|---|
| Red | Deep Burgundy | #713D48 | Negative trends, secondary series |
| Red | Oxide Red | #A34F45 | Errors, losses, critical events |
| Red | Dusty Rose | #BD827A | Secondary red series |
| Gold | Antique Gold | #B49759 | Important metrics and highlights |
| Gold | Mustard | #C3A65C | Secondary gold series |
| Orange | Burnt Orange | #C17B45 | Warnings and notable activity |
| Orange | Copper | #A66E51 | Historical and industrial accents |
| Green | Dark Olive | #777A4B | Secondary categorical series |
| Green | Muted Moss | #687D58 | Successful operations |
| Green | Sage | #91A17A | Positive indicators |
| Green | Weathered Olive | #9AAB79 | Additional series |
| Teal | Deep Teal | #416C69 | Primary teal category |
| Teal | Dusty Teal | #69918A | Activity and secondary teal |
| Blue | Steel Blue | #617E94 | Technical data and information |
| Blue | Slate Blue | #485D75 | Secondary blue |
| Blue | Deep Blue Gray | #354B59 | Chart surfaces and technical series |
| Violet | Muted Violet | #75627F | Special categories |
| Violet | Lavender Gray | #89839A | Alternate series and diagnostics |
| Violet | Dark Violet | #82768B | Additional differentiation |
| Neutral | Tobacco | #806047 | Warm neutral |
| Neutral | Weathered Stone | #85847A | Metadata |
| Neutral | Ash Gray | #9C9788 | Secondary labels |
| Neutral | Bone | #C9BEA5 | Secondary light text |
| Neutral | Parchment | #E9E0CA | Main light text |

## 3. Color usage and distribution

| Family | Approximate visual share |
|---|---:|
| Charcoal and graphite | 55% |
| Neutral gray and parchment | 15% |
| Blue and teal | 8% |
| Red and burgundy | 7% |
| Gold and orange | 7% |
| Green and olive | 5% |
| Violet and other | 3% |

These are balance guidelines, not quotas. Keep neutral surfaces dominant and use accents for meaning.

- **Gold:** notable values, selection and highlights.
- **Blue:** technical information and informational states.
- **Teal:** activity and active connections.
- **Red:** errors, losses and negative values.
- **Orange:** warnings, pending actions and noteworthy events.
- **Green:** healthy states and positive outcomes.
- **Violet:** diagnostics, alternate categories and special operations.

Keep category-to-color mappings consistent across related diagrams and charts.

## 4. Layout and containers

Follow the reference screenshot’s technical structure and information density. Use an application header, page title and description, primary content, supporting diagnostics and footer metadata. Preserve working layouts where they already serve comprehension.

| Spacing token | Value |
|---|---:|
| xs | 4px |
| sm | 8px |
| md | 12px |
| lg | 16px |
| xl | 24px |
| 2xl | 32px |
| 3xl | 48px |

| Container | Surface | Border | Radius | Padding |
|---|---|---|---|---|
| Main panel | Primary or secondary background | Subtle | 14–18px | 20–32px |
| Standard card | Panel background | Default, 1px | 10–12px | 16–22px |
| Secondary card | Elevated background | Default, 1px | 10–12px | 16–22px |
| Inset | Inset background | Subtle, 1px | Consistent with hierarchy | Match content |

Use subtle contrast rather than heavy shadows. Distinguish hierarchy with surfaces and accent borders while keeping components related.

## 5. Typography

Use Inter, IBM Plex Sans, Geist or Manrope for the interface, with a readable sans-serif fallback. Use IBM Plex Mono, JetBrains Mono or Geist Mono, with a monospace fallback, for identifiers, event IDs, code-like metadata, coordinates, timestamps, system states and numeric diagnostics. Do not require a font download to read a portable document.

| Element | Size | Weight |
|---|---|---|
| Page title | 24–30px | 700 |
| Section heading | 19–22px | 650 |
| Card heading | 16–18px | 600 |
| Body | 14–16px | 400 |
| Secondary text | 13–14px | 400 |
| Metadata | 11–12px | 500 |
| Technical label | 10–11px | 600 |

For an exported diagram, scale the SVG coordinate typography so the displayed result remains readable. Use uppercase sparingly for small section labels and identifiers. Avoid excessive letter spacing and oversized headings.

## 6. Architecture diagrams and flowcharts

Use enclosing panels, distinct nodes, optional numbered stages, short descriptions, supporting technical identifiers, labeled directional arrows and separate diagnostic sections.

A process node contains an optional badge, a heading, one or two descriptive lines and optional monospace technical detail. Use the panel background, default border and about a 10px radius. Accent badges, thin side rules, icons or connectors; avoid saturated node fills.

| Function | Accent |
|---|---|
| Input and observation | #69918A |
| Perception | #687D58 |
| Decision making | #617E94 |
| Calculation | #B49759 |
| Execution | #A66E51 |
| Diagnostics | #89839A |
| Error handling | #A34F45 |

| Relationship | Line | Color |
|---|---|---|
| Primary flow | Solid, 2px, arrowhead | #69918A or #B49759 |
| Secondary relationship | Dashed, 1.5px | #617E94 |
| Diagnostic capture | Dashed, 1.5px | #C17B45 |
| Feedback | Dashed or curved | #89839A |

Every connector must have a clear meaning. Use vertical process flow or left-to-right data flow, aligned nodes and consistent connector spacing. Preserve exact relationship direction and the distinction between control, observation and feedback.

Prevent label/connector collisions. Avoid arbitrary colors, decorative connections, inconsistent widths and unnecessary curves. Use a readable legend where styles encode different relationships. A diagram must explain the system at a glance.

## 7. Charting and data visualization

Charts can carry more categorical variety than the surrounding interface. Use stable category mappings and genuine source data.

### Default categorical palette

| Series | HEX |
|---|---|
| 1 | #A34F45 |
| 2 | #C17B45 |
| 3 | #B49759 |
| 4 | #777A4B |
| 5 | #69918A |
| 6 | #617E94 |
| 7 | #89839A |
| 8 | #BD827A |

Use it for grouped comparisons, distributions, bars, donuts, pies and multi-series charts. Keep the same category’s color across related charts.

### Alternative palettes

- **Vintage Noir:** #713D48 #806047 #9C785E #A89A78 #879078 #52716D #566D82 #82768B
- **Supernatural Teal:** #667B54 #9AAB79 #416C69 #709B91 #617E94 #89839A #A34F45 #B49759
- **Warm Industrial:** #713D48 #A34F45 #A66E51 #C17B45 #B49759 #C3A65C #806047 #85847A
- **Faded Metropolitan:** #354B59 #485D75 #617E94 #69918A #416C69 #89839A #777A4B #85847A

### Chart furniture

Use a secondary background or transparent card surface, subtle gridlines, muted axis labels, bone axis titles and parchment chart titles. Tooltips use the tertiary background, default border and primary text.

### Chart forms

- **Bars:** moderate corner rounding, consistent widths, clear category labels and muted distinct colors. Group for comparisons; stack for composition.
- **Lines:** 2–3px strokes, distinct series, optional small markers and restrained hover highlighting. Important series may be brighter; supporting series stay muted.
- **Areas:** low-opacity fills; keep overlapping series distinguishable.
- **Donuts and pies:** readable legends and few enough categories to follow. Group small categories as Other when appropriate. Use a central value only when informative.
- **Heatmaps:** use #354B59 → #617E94 → #B49759 → #C17B45 → #A34F45, or an olive-to-brass ramp. Do not rely on red versus green alone.

Hover details, where supported, show exact value, category, series, timestamp and relevant context. Selected points need a visible distinction. Avoid prominent grids, generic neon palettes, bright white chart surfaces and heavy gradients.

## 8. Metric cards

Use a compact label, value, optional unit and optional comparison or trend. Keep values ivory, positive changes sage, negative changes oxide red and warnings gold. Labels can be small uppercase. Avoid turning every metric into a brightly colored block.

## 9. Tables and data grids

| Part | Token / color |
|---|---|
| Header surface | #202322 |
| Row surface | #303431 |
| Alternate row | #34332B |
| Border | #55564E |
| Header text | #C9BEA5 |
| Body text | #E9E0CA |
| Metadata | #85847A |

Use restrained dividers and subtle hover states. Prefer small status markers to full-cell fills. IDs, timestamps and numeric diagnostics use monospace. Dense lookup detail should remain easy to locate and skip.

## 10. Status indicators

| State | Color |
|---|---|
| Healthy | #91A17A |
| Active | #69918A |
| Informational | #617E94 |
| Pending | #B49759 |
| Warning | #C17B45 |
| Error | #A34F45 |
| Disabled | #85847A |
| Special | #89839A |

Use compact dots, badges, line icons or thin borders alongside readable labels. Reserve large banners for genuinely critical information.

## 11. Interaction states

- **Default:** muted surfaces and subtle borders.
- **Hover:** slightly brighter surface.
- **Active:** clearer accent border or indicator.
- **Selected:** an accent with adequate contrast.
- **Disabled:** reduced contrast with readable labels.
- **Focus:** a visible ring, preferably a lighter accent.

Hover transitions should take about 120–160ms, panel transitions 160–220ms and larger transitions 200–260ms. Avoid excessive glow and decorative animation.

## 12. Iconography

Choose one consistent line-icon family, such as Lucide, Tabler or Phosphor. Use about 16px for compact controls, 18px for standard controls and 20–24px for prominent actions. Use accents sparingly; do not mix icon styles.

## 13. Atmospheric details

Use warm surfaces, fine borders, subtle inner shadows, thin dividers, technical labels, muted brass and occasional vintage details. Restrained ambient accent glow is allowed where it supports hierarchy.

Avoid heavy grunge, distressed effects, decorative illustrations, neon, oversaturated gradients, elaborate gothic ornaments and skeuomorphic metal buttons. Atmosphere must not compete with information.

## 14. Responsive design

- **Desktop:** multiple columns, side-by-side diagnostics and larger diagram or chart areas.
- **Tablet:** fewer columns and reorganized diagnostics with readable labels.
- **Mobile:** a single-column interface, stacked cards, horizontally scrollable tables, compact type and a simplified diagram presentation where needed.

Never overlap labels or connectors. Allow a full-size diagram to be opened for inspection when its relationships require more width; do not shrink essential text beyond legibility.

## 15. Accessibility and readability

Maintain readable text contrast and visible focus. Use labels or symbols with color. Give charts readable legends and distinguish overlapping series by line style as well as color. Do not rely solely on red-versus-green distinctions. Avoid tiny text, and use a brighter text token if a muted accent cannot carry a label accessibly.

## 16. Implementation rules for coding LLMs

1. Treat this helper as the authoritative visual design guide for the requested work.
2. Inspect the existing component structure, styling, chart library and layouts first.
3. Preserve functioning layouts, data bindings and interactions.
4. Introduce reusable tokens before individual component styling.
5. Use the established palette and consistent semantic/category mappings.
6. Prioritize clear engineering relationships and readable data.
7. Use real data where available; never invent production chart data.
8. Keep spacing, border, type and interaction conventions consistent.
9. Update global surfaces and reusable styles before charts and diagrams.
10. Review major views for consistency, balance, responsiveness and legibility.

### CSS architecture

Keep backgrounds, borders, typography, accents, semantic states, chart colors, spacing, radii and shadows in reusable variables. For example:

```css
:root {
  --bg-primary: #171716;
  --bg-secondary: #191716;
  --bg-tertiary: #202322;
  --bg-panel: #303431;
  --bg-elevated: #34332B;
  --bg-hover: #41413A;
  --bg-inset: #111817;
  --border-subtle: #343B35;
  --border-default: #55564E;
  --border-emphasis: #806047;
  --text-primary: #E9E0CA;
  --text-secondary: #C9BEA5;
  --text-muted: #A89A78;
  --text-subtle: #85847A;
  --accent-red: #A34F45;
  --accent-orange: #C17B45;
  --accent-gold: #B49759;
  --accent-olive: #777A4B;
  --accent-green: #687D58;
  --accent-sage: #91A17A;
  --accent-teal: #69918A;
  --accent-blue: #617E94;
  --accent-violet: #89839A;
  --chart-series-1: #A34F45;
  --chart-series-2: #C17B45;
  --chart-series-3: #B49759;
  --chart-series-4: #777A4B;
  --chart-series-5: #69918A;
  --chart-series-6: #617E94;
  --chart-series-7: #89839A;
  --chart-series-8: #BD827A;
  --space-xs: 4px;
  --space-sm: 8px;
  --space-md: 12px;
  --space-lg: 16px;
  --space-xl: 24px;
  --space-2xl: 32px;
  --space-3xl: 48px;
  --radius-card: 12px;
  --radius-panel: 16px;
}
```

SVG assets should carry their reusable tokens internally so standalone images remain portable. Use code-native SVG for engineering diagrams. Preserve text alternatives and meaningful descriptions.

### Charts

Use the designated palettes, muted grids, ivory labels and consistent dark tooltips. Provide responsive dimensions, appropriate forms and non-overlapping labels.

### Diagrams

Use clear hierarchy, consistent node sizing, directional connectors and labeled relationships. Distinguish primary, secondary, diagnostic and feedback paths. Verify that the visual update preserves the technical meaning.

## 17. Explicit anti-patterns

Do not make the system predominantly green or blue; use neon cyan/purple as its primary aesthetic; use pure black or pure white everywhere; give each card a bright unrelated fill; decorate with gradients; use thick bright borders; make every card oversized and heavily rounded; use generic SaaS chart defaults; assign random series colors; overload a small component with competing accents; sacrifice readability; or replace technical layouts with decorative dashboards.

## 18. Final design target

A sophisticated engineering and diagnostics platform with Deadlock’s gothic industrial atmosphere: professional information hierarchy, precise architecture diagrams, clear analytical views and a varied vintage palette.

**The structure is technical, the atmosphere is gothic industrial, and the colors are varied vintage accents.**

Give an implementing LLM both the reference screenshot and this helper. The screenshot communicates structure and density; the guide defines the reusable design system. Review the finished result for both.
