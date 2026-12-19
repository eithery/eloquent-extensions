---
name: fix
description: Bug-fix workflow for one BACKLOG.md item
argument-hint: <BACKLOG item title or distinctive words from it>
disable-model-invocation: true
---

# Fix a BACKLOG item

Item to fix: $ARGUMENTS

Follow `CLAUDE.md` throughout: commands, conventions and rules are defined there.

## 1. Understand

Find the item in `BACKLOG.md`. If the argument is empty, matches no open item or matches more than one, list the candidates and ask which one.

Read the relevant code and specs, then explain the current behavior. Backlog items may not have been reproduced, so say what you confirmed and what you only inferred. If the problem doesn't exist, report that and stop.

## 2. Propose

State:

- the expected behavior,
- the specs to add or extend,
- the smallest fix.

Ask about every behavior choice instead of deciding it, including any change callers could observe, such as an exception type or parameter name. Then stop and wait for approval. Answering a question is not approval of the plan unless the answer says so. Change no files before it.

## 3. Red

Add or extend the approved specs and run them. Quote the failing output. If a spec meant to reproduce the bug passes, stop and explain why before going on.

## 4. Green

Make the fix and run all specs.

## 5. Review

Check the diff against every convention and rule in `CLAUDE.md`. Correct what doesn't comply, run the specs again if anything changed, and list the corrections (or say there were none).

## 6. Wrap up

Tick the item in `BACKLOG.md`, summarize the changes and propose a commit message.
