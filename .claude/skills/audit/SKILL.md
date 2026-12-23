---
name: audit
description: Audit the library and spec files in parallel with the auditor subagent, merge the findings and add the ones the user picks to docs/BACKLOG.md
disable-model-invocation: true
---

# Audit the codebase

Follow `CLAUDE.md` throughout. Change no files until the user has picked items in step 4, and then change only `docs/BACKLOG.md`.

## 1. Group the files

Read `CLAUDE.md` and `docs/BACKLOG.md` in full.

List the files with Glob:

- `src/EloquentExtensions/**/*.cs`
- `tests/EloquentExtensions.Tests/**/*.cs`
- `src/EloquentExtensions/*.csproj` and `tests/EloquentExtensions.Tests/*.csproj`

Leave out anything under `bin/` or `obj/`.

Split them into 3 or 4 groups of roughly equal size, by area, keeping each library file in the same group as its mirrored spec. For example: BaseTypes; Collections and Linq; Reflection and the mocks; Helpers and the project files. Show the groups in one short list before going on.

## 2. Audit in parallel

Launch one `auditor` subagent per group, all in the same message so they run in parallel. Give each one only its own file paths.

Wait until every auditor has finished. If one fails or returns no usable report, say which group it was. Don't present partial results as complete.

## 3. Merge and present

From all the reports:

1. **Drop duplicates:** the same problem at the same place reported by more than one auditor. Keep the best-worded one.
2. **Drop anything already in `docs/BACKLOG.md`,** ticked or not. Count it as a match only when the item describes the same problem in the same code. If a finding is broader than an item, keep it and name the related item.
3. **Group the rest by category,** in this order: correctness, public API, docs, specs, formatting.

Number the findings in one sequence across all categories, so the user can pick them by number. For each finding give the number, `file:line`, the rule or problem, and the evidence, as the auditor reported them. Don't add findings of your own, and don't drop findings because you disagree with them; mark your doubts on the finding instead.

After the list, say how many findings were dropped as duplicates and how many as already in `docs/BACKLOG.md`, and name the matching items. If nothing is left, say "No new findings." Then ask which numbers to add, and stop.

## 4. Add the picked items

Once the user names the items, add only those to `docs/BACKLOG.md`, as unticked `- [ ]` items written in the style of the existing ones: one or two sentences, the file in backticks.

Put each item in the section that fits: correctness and public API under **Behavior**, docs under **Documentation**, specs and spec formatting under **Tests**. If no section fits, for example formatting in library files, ask where it goes and propose a new section heading; don't create one without an answer. Change nothing else in the file.

Show the `git diff` of `docs/BACKLOG.md`. Don't commit: the user reviews and commits.
