**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.03-11.57
**Updated:** 2026.12.03-16.48
**Purpose:** Guide reader-centered technical explanations, preserving accessible optional detail under the hot sauce rule of dense information.
**Audience:** Authors and reviewers of technical documentation.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root path)

```tags
RM.doc.kind: spec
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), recording USER's editorial direction
RM.prov.grounding: USER's 2026.12.02 corrections and 2026.12.03 hot sauce rule; prior guide D143 and its retained source D150.
RM.prov.supersedes: D143_documentation-tone-guide.md for ongoing documentation authoring; previous version retained unchanged.
```

# Technical documentation: comprehension, substance and evidence

## 1. The purpose

The reader must be able to understand the system, reason about its behavior and engage with the work confidently. Each explanation owes the reader the concepts, relationships and evidence needed for that purpose. The author supplies those connections; the reader should not need the author standing beside them.

Write plainly, thoughtfully and precisely. Give each paragraph a useful point, explain its mechanism or consequence, and let the next paragraph advance the explanation. Depth follows the subject: an important mechanism deserves explanation, while an incidental detail can be omitted.

Use the intended reader's understanding as the test. Accurate sentences can still form an unusable document if terms are unexplained, dependencies are scattered, the main idea is buried or the presentation demands too much simultaneous recall.

## 2. Teach concepts in the order they are needed

Establish the context, explain the concept, show how it works, then connect it to the implementation or result. Introduce an unfamiliar notation before asking the reader to interpret a substantial example of it.

For the bot introduction, this means teaching how to read FAB, showing the meta flow and its rationale, and then explaining reactive utility and the implementation. FAB is the project's readable flow notation; reactive utility compares available actions according to their desirability in the current situation. The meta is the project's written model of intended play.

This sequence is specific to that explanation. Choose the appropriate sequence for another subject rather than imposing one outline everywhere.

Each page must stand on its own well enough to be read directly. Define the jargon and acronyms it needs before using them, even when another page defines them. Repeat a short definition economically and link fuller explanations. Prefer the actual behavior to vague slang: for example, explain that a bot jumps in place or repeatedly changes direction before referring to those symptoms collectively as erratic behavior.

### Recap serves two reading paths

Place a clearly labeled Recap before the main document title. It supplies context, terminology and evidence conventions already introduced in the main reading sequence. A reader arriving directly at the page can read from the top without needing another page to understand it. A reader proceeding in order can skip Recap and begin at the title.

Recap is not a preview of new chapter findings. Keep new concepts, findings and necessary result-specific conditions in the main explanation, introducing each where it is first needed in the sequence. Repeat prerequisite definitions in later pages’ Recap sections rather than interrupting their new material. Put recurring evidence-label definitions and general provenance notes there too. A compact page header still records its authorship and source grounding.

## 3. Diagrams where they materially improve understanding

For each concept, ask whether a reasonable intended reader would benefit from and expect a diagram. Include one when it materially clarifies the explanation and fits the surrounding flow. Diagrams are particularly useful for containment, interfaces, ownership, data movement, decisions and execution paths.

There is no diagram quota or universal diagram-first order. A decorative diagram, a repeated diagram or a diagram that interrupts a complete explanation may add no value. Its purpose is comprehension.

A useful diagram has a defined subject and a scope the reader can recognize. Its boxes and boundaries must mean something specific. Name the mechanism crossing an interface, show the direction of the call or data, and distinguish a software boundary from an operating-system or process boundary. Explain any notation or color that carries meaning.

Identify the configuration, build or development stage where it matters. A diagram of an older implementation must be labeled historical. Keep desired architecture, implemented architecture and observed execution distinct. Avoid making a historical picture look like a claim about the current result.

Place diagrams beside the explanation they support and make them discoverable from Contents through a diagrams page. Captions should explain the material relationship the picture helps the reader see. Ensure the diagram is readable at normal viewing size; provide the original image for zooming and a text explanation of its substance.

## 4. Convey learnings, mechanisms and consequences

Explain what was learned, why it matters and how it shaped the design. Include when a capability appeared if that timing helps explain the progression. State what worked, what remained weak and what a attending developer can use next. A handover status page must make its main limitations visible at the start, so partial experiments cannot be mistaken for finished capabilities. On a concept page, establish the concept and attach the material limits to the results where they are introduced.

Routine production history that adds no material understanding is called **sausage** in editorial review: correction counts, approval waits, internal task exchanges, ordinary retries and bookkeeping. It usually belongs outside the finished explanation.

A sentence such as "the record lists seven places where the code broke the rule" makes the reader reconstruct the finding. Explain the finding instead: for example, scoring depended on the movement backend, so switching movement also changed decisions; separating scoring from execution made those changes independently testable. Use that example only where the underlying evidence establishes it.

Do not replace the finding with a generic claim that the system was improved. Explain the particular dependency, behavior or limitation that changed. Technical detail belongs when it supplies that understanding.

## 5. Separate the main explanation from reference detail

The main narrative carries the concepts, useful findings, consequential choices and their implications. Reference material carries detailed lookup information: runs, versions, settings, commit identifiers, exact measurements and reproduction steps.

Use a consolidated runs-and-learnings page when development history is useful. Show significant runs, the relevant code or configuration, what each established, the limitation and the best supported starting point to inspect or try. A sequence of paragraphs repeating "this run did this" is usually a lookup table in disguise.

A table may appear directly in a page when the reader needs the comparison there. Explain the consequential finding around it without restating every cell. Split unrelated or overly wide tables. Use columns that answer a real question, such as intended behavior, observed result and practical implication.

### The hot sauce rule of dense information

Keep useful dense information identifiable and within reach, while allowing the reader to choose how much of it to consume. The main explanation is the meal; precise measurements, provenance, source identifiers and detailed comparisons are the hot sauce in its bottle. The reader can recognize it, reach for it and use as much as the question requires. Mixing those details into every sentence forces the whole audience to consume the same concentration.

Density alone is not the problem. Placement, visual size and the attention demanded determine whether detail obstructs comprehension. A compact header can contain exact dates and provenance without asking the reader to study them before beginning the document. A table can contain many precise values while the following paragraph explains the material finding. The reader may pass over the table or inspect the relevant cells at their own pace.

Make the intended reading path obvious. Use a clear document title, an identifiable opening paragraph, descriptive table headings and plainly labeled references. The reader should be able to continue through the explanation without deciphering optional metadata or retaining a long sequence of identifiers.

Keep the detail discoverable. A person seeking the exact measurement, configuration or evidence should know where to find it and be able to get there easily. Hiding, removing or burying useful precision can frustrate that person just as much as forcing it into the narrative frustrates someone seeking an overview.

| Material | Useful presentation | Reader's choice |
|---|---|---|
| Document provenance | A compact, recognizable header preceding the title or opening | Inspect the dates and source information, or move directly to the explanation. |
| Measurements and configurations | A focused table with clear units, labels and scope, beside the relevant discussion | Inspect selected values without reconstructing them from a paragraph. |
| Larger evidence collections | A clearly named reference page linked where the question arises | Follow the evidence when needed while retaining a coherent main reading path. |

Dense material may appear before the explanation, alongside it or on a reference page. Choose its position according to the reader's task and the document's flow. A paragraph can refer to a table immediately above it and explain what the comparison establishes without repeating each number.

Optional attention does not require a collapsed panel or a separate page. A visible header or table can already be easy to recognize and skip. Use a disclosure or a link when it improves access and flow; do not hide information merely because it is dense. Equally, retaining a large block that makes the main explanation difficult to find defeats the purpose.

Supply the concepts and facts required to understand the main argument in that argument. Supplement them with accessible detail. Optional detail must still be useful, accurate and well organized; the bottle is not a reason to retain irrelevant material.

An equations walkthrough is a distinct deliverable from the general writing standard. It should show the formulas actually implemented, define variables and weights, work through meaningful decisions, and distinguish recorded examples from illustrative calculations. Explain why tuning improved or damaged a decision and identify the version to which the explanation applies.

## 6. Numerical load and resolution waste

Consider the combined numerical detail the reader must hold to understand one discussion item. Choose readable units, a manageable number of comparisons and only the precision that serves the point.

**Resolution waste** is numerical precision that consumes attention without improving the intended understanding. "About 54,000 decisions" often communicates the relevant scale better than an exact five-digit count. A duration expressed as roughly 120 milliseconds may communicate the relevant speed without several decimal places. These are editorial examples, not measurements of the bot.

The attention budget applies to the numbers the reader must hold together to understand the discussion item, not every digit that happens to be visible on the page. Optional lookup values in a clearly separate header or table do not impose the same reading demand as figures woven into the argument.

The budget applies across the discussion item, not separately to each number. Several precise counts, timings and percentages in one paragraph can overload it even when each number is valid. Round, restructure, use a comparison table or link the detailed record as appropriate.

Choose precision qualitatively by its contribution to comprehension. Do not turn the discussion of a reader's limited attention into a supposed universal scientific limit of seven or twelve digits. There is no fixed digit quota in this guide.

Preserve the underlying measurements and calculate from them. Retain enough precision where a threshold, classification, technical conclusion or reproduction depends on it. Keep comparable units and workloads consistent. Counts of decisions, game time, wall-clock time and agent-hours measure different things and must be identified when used.

In prose, do not announce ordinary rounding or editorial simplification. Present the meaningful result. Explain measurement uncertainty where it changes the interpretation.

## 7. Claims, evidence and chronology

A requirement states what should happen. A design states the proposed mechanism. An implementation states what the code does. An observation states what a test recorded. Preserve these distinctions in the sentence that carries the claim.

For this package, use the [Contents evidence scheme](../../D00_00_README.md): **TESTED** for results counted by a team-run script on a named game run; **SUPPORTED** for code, offline checks or retained reports not recomputed in the chapter; **UNKNOWN** where the records do not establish the claim. Attribute human observations as **USER judged**. Apply these distinctions to claims about results, using a scoped paragraph or table when repeating labels would obscure the explanation.

Give measurements the scope that makes them useful: the version, configuration and observation that materially govern the result. A change in workload can invalidate a comparison even when both numbers were measured correctly. Describe the specific missing observation when it limits a conclusion.

Keep evidence traceable through links or compact source tables. Put exact record identifiers where the reader needs to inspect or reproduce the result, rather than forcing every identifier into the narrative. References support an explanation; they do not replace it.

When recounting development, preserve what existed at each stage, which requirement applied then, what was learned and what followed. Do not assign later requirements to earlier tests. Attribute user requirements and judgments separately from implementing agents' choices, interpretations and findings.

Time-based behavior needs explicit semantics. Distinguish elapsed match time from clock time. Identify whether a particular version used a timing to unlock actions, change weights, change scoring thresholds or apply a fixed rule. Describe the intention separately from its implementation.

## 8. Sound reasoning and useful qualifications

The **rigor threshold** asks whether the claim and explanation are sound enough to rely on. The **threshold of consideration** asks whether a detail has enough relevance and consequence to belong. A true fact can be immaterial, and a relevant claim can be unsupported.

Use established terms accurately and explain project-specific meanings. Preserve separate mechanisms and the actual dependencies between them. Sharing a name, process or development stage does not establish an interface or a causal relationship.

A qualification earns its place when it explains a real condition, dependency or uncertainty that affects use of the claim. Attach it to that claim. Avoid general disclaimers that leave the actual limitation unexplained.

A **false skeptic** is an invented objector whose supposed misunderstanding supplies an excuse for a rebuttal. Address a misconception when the context gives a reasonable reader a material reason to hold it. Otherwise state the supported finding directly.

A **bow statement** is a compressed closing sentence that attempts unnecessary logical closure through dense implication. Remove it when it adds no useful understanding. If it contains a necessary distinction, explain that distinction in ordinary language where it belongs.

A **hanging operator** is a qualifier whose distinction is never defined: for example, "known performance" without saying what knowledge boundary matters. Words such as current, verified, final and proven must establish a useful distinction when included.

## 9. Voice and structure

Use complete connected prose, familiar words and concrete mechanisms. Avoid inflated language, promotional adjectives, clipped label sequences and self-important commentary. Let the subject carry the interest.

A heading promises substance. Develop the explanation it names or merge an artificial subdivision. Do not add filler to make sections visually equal, and do not compress a substantial idea merely to make every paragraph short.

Warmth comes from helping the reader understand. An analogy or occasional humor can help when it preserves the mechanism and fits naturally. There is no joke quota, fixed persona or obligation to imitate the emotional register of a working conversation.

Introduce the subject and its purpose, develop its substance, and leave the reader with the useful understanding established. Where a closing synthesis helps, make it substantive rather than a ceremonial summary or an unsupported claim of completeness.

Avoid unnecessary commentary about writing the page. Sentences such as "the following table makes the comparison easier" spend attention on the authoring process instead of the comparison.

## 10. Apply corrections at their intended scope

Keep a specific feature request separate from a general editorial principle. A requested equations page is one page to create; the demand for clear explanations applies to the whole set. A useful diagram in one case does not create a requirement to start every page with a diagram.

After revising a passage, reread the affected section and its neighbors. A synonym substitution does not repair a missing explanation. A locally correct edit can still leave the document incoherent.

Preserve original sources and previous revisions. Rework the reader-facing synthesis; do not silently rewrite quoted user records or historical evidence to make the narrative tidier.

## 11. Review before delivery

Read as the intended developer. Can you explain the system's major responsibilities and interfaces? Can you tell which behavior is intended, implemented or observed? Can you find the relevant code, evidence and next step? Does the opening prepare you for what follows?

Inspect each paragraph for its contribution to understanding. Check that unfamiliar terms are defined on that page, useful diagrams are present and readable, and dense evidence is recognizable, easy to reach and easy to pass over when it is not needed. Check that a reader seeking precision can find it. Review numerical load across the information that must be held together for each complete discussion item.

Check the temporal and design relationships, fair comparisons, consequential limitations and attribution. Then verify links, navigation, image rendering and the handover's instructions against the actual files.

A checklist and mechanical tests support this review. Completion requires personally examining whether the whole work serves the reader's purpose.

## Basis and retained guidance

This revision incorporates USER's corrections of 2026-12-02 and the hot sauce rule of dense information stated on 2026-12-03 and carries forward the applicable principles of the [earlier technical tone guide](D150_prior-tone-guide.md): reader purpose, generality, material learnings, rigor and relevance, false skeptics, bow statements, scoped qualifications, connected prose, chronology, design relationships, precision, tables, terminology, evidence, warmth and substantive review.

The [previous revision](D143_documentation-tone-guide.md) remains available for comparison.
