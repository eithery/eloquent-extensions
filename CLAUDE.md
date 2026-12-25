# CLAUDE.md

Eloquent Extensions: a .NET library of extension methods for base types, collections, LINQ expressions and reflection. The library and the specs target `net11.0`.

## Commands

Run from the repository root.

```sh
dotnet build eloquent_extensions.slnx
dotnet test --solution eloquent_extensions.slnx
```

`dotnet test` runs on Microsoft Testing Platform (set in `global.json`).

CI (GitHub Actions, `.github/workflows/ci.yml`) runs the two commands above with the .NET 11 SDK on Linux and Windows, on pushes and pull requests to master. There is no configured linter.

A Claude Code Stop hook (`.claude/hooks/specs-gate.sh`) runs the specs automatically when `.cs` or `.csproj` files or `global.json` have changed; it needs `bash`, so it does not work on Windows without Git Bash.

### Running a subset of tests

Filter by class or by test method. Names are matched in full, so start with `*`:

```sh
dotnet test --solution eloquent_extensions.slnx --filter-class "*ListExtensionsSpec*"
dotnet test --solution eloquent_extensions.slnx --filter-class "*ListExtensionsSpec+AddIf"
dotnet test --solution eloquent_extensions.slnx --filter-method "*It_adds_one_item_to_a_list"
```

A filter that matches nothing fails with exit code 8.

## Architecture

All library types live in the single flat `EloquentExtensions` namespace, regardless of folder (`src/EloquentExtensions/Extensions/{BaseTypes,Collections,Linq,Reflection}`, `src/EloquentExtensions/Helpers`). Specs mirror that layout in `tests/EloquentExtensions.Tests` under the `EloquentExtensions.Tests` namespace: `src/EloquentExtensions/X/Y.cs` is covered by `tests/EloquentExtensions.Tests/X/Y.test.cs`.

The pieces build on each other:

- `Guard.NotBlank` validates string arguments that must not be blank, and itself relies on `StringExtensions.IsBlank`.
- `CustomAttributeProviderExtensions` is the base for attribute access on anything implementing `ICustomAttributeProvider`.
- `MemberInfoExtensions.GetDisplayName` reads `[DisplayName]`, falling back to the member name. `EnumExtensions` and `EnumHelper` use it, so enum display names come from that attribute. Both enumerate members through `EnumHelper.GetEnumFields`.

Feature specs live in `docs/specs/` and record intended behavior.

## Conventions

Follow these conventions in new code. Some existing code does not.

- Put two blank lines between members, except within groups of one-line expression-bodied members.
- Write default parameter values with spaces around `=` (`bool inherit = false`).
- Put a space after commas in generic type arguments and parameters (`<TKey, TValue>`).
- Check arguments for null with `ArgumentNullException.ThrowIfNull`; use `Guard.NotBlank` for strings that must not be blank.
- Don't write XML doc comments.
- Use file-scoped namespaces.
- Put two blank lines between the namespace declaration and the first type, and one blank line between the usings and the namespace.
- Global usings live in GlobalUsings.cs in each project. Don't add a using that implicit or global usings already cover.
- Write specs with xUnit: an outer public class named `XSpec`, a nested `public` class per method, and `[Fact]` methods named in snake_case with an `It_` prefix (`public void It_snake_case_name()`). Capture exceptions with `Record.Exception`. Don't keep mutable static state: test classes run in parallel. Assert with AwesomeAssertions: `Equal` for ordered collections, `BeOfType` for exact types. Put shared test types in `tests/EloquentExtensions.Tests/Mocks`.
- Name constant fields in UPPER_SNAKE_CASE and mark them private. Name local constants in camelCase.
- Don't repeat literals or expressions: extract a named constant or a small helper when a value is used more than once or when a name explains it better. A literal used once stays inline. Never replace an existing named constant with a literal.
- In specs, separate test methods and nested classes with two blank lines.
- Extend an existing spec when the new assertion checks the same behavior; add a new spec for a new case.

## Rules

- This is a published NuGet package. Never change or remove existing public signatures without asking.
- Keep the library on `net11.0`.
- Give every new or changed public method specs in the mirrored spec file.
- Run the specs after every change and report failures.
- Never commit or push. When a change is ready, run the specs and stop. Include the full `git diff` in your final message as a fenced ```diff code block, plus the content of any new untracked files. Then summarize what changed and propose a commit message.

- Work directly on master in small, focused changes. Every commit must leave the specs green; never commit with failing specs.
- Prefer the smallest change that fixes the problem. Propose improvements beyond that separately instead of making them.
- Don't touch CI files unless asked.
- Known issues are tracked in docs/BACKLOG.md. Tick an item off in the same commit that fixes it. /audit checks ticked items: fixed ones are deleted, the rest are reopened.
- When fixing a bug, write the specs first and show their failing output before making the fix.
- When a spec breaks, change only the assertion that is actually wrong. Never drop a still-valid assertion to make specs pass.
- Edit the solution file directly for small changes; don't regenerate it with dotnet sln.
