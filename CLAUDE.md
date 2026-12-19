# CLAUDE.md

Eloquent Extensions: a .NET library of extension methods for base types, collections, LINQ expressions and reflection. The library targets `netstandard2.0`; the specs target `netcoreapp2.2`.

## Commands

Run from the repository root.

```sh
dotnet build eloquent_extensions.sln
dotnet test eloquent_extensions.sln
```

CI (Travis, `.travis.yml`) runs restore, build and test with SDK 2.2.300 on Linux and macOS. The README also shows an AppVeyor badge for Windows. There is no configured linter.

### Testing on Apple Silicon without the 2.2 runtime (temporary)

Remove this section, and the `DOTNET_ROLL_FORWARD` and `/Platform` settings below, once the specs are retargeted to a supported framework.

Plain `dotnet test` aborts with "Could not find 'dotnet' host for the 'X64' architecture". Roll forward to an installed runtime instead:

```sh
DOTNET_ROLL_FORWARD=Major dotnet test eloquent_extensions.sln -- RunConfiguration.TargetPlatform=arm64
```

Under a newer runtime, 5 `GuardSpec` tests fail because they expect the old `ArgumentNullException` message format (`Parameter name: x` rather than `(Parameter 'x')`). These failures come from the runtime, not from your change.

### Running a subset of tests

`dotnet test --filter` is silently ignored by this Machine.Specifications adapter and runs everything. Build, then use `dotnet vstest` with `/Tests:`, which matches on substrings of the test name:

```sh
dotnet build eloquent_extensions.sln
DOTNET_ROLL_FORWARD=Major dotnet vstest EloquentExtensions.Specs/bin/Debug/netcoreapp2.2/EloquentExtensions.Specs.dll \
  /Platform:arm64 /Tests:ListExtensionsSpec
```

`/Tests:` also accepts a context (`ListExtensionsSpec+AddIf`) or a spec name (`adds_one_item_to_a_list`). Drop `/Platform:arm64` and `DOTNET_ROLL_FORWARD` where the 2.2 runtime is installed.

## Architecture

All library types live in the single flat `EloquentExtensions` namespace, regardless of folder (`src/Extensions/{BaseTypes,Collections,Linq,Reflection}`, `src/Helpers`). Specs mirror that layout in `EloquentExtensions.Specs/src` under the `EloquentExtensions.Specs` namespace.

The pieces build on each other:

- `Guard` (`NotNull`, `NotBlank`) does argument validation across the library, and itself relies on `StringExtensions.IsBlank`.
- `CustomAttributeProviderExtensions` is the base for attribute access on anything implementing `ICustomAttributeProvider`.
- `MemberInfoExtensions.GetDisplayName` reads `[DisplayName]`, falling back to the member name. `EnumExtensions` and `EnumHelper` use it, so enum display names come from that attribute. Both enumerate members through `EnumHelper.GetEnumFields`.

## Conventions

Follow these rules in new code. Some existing code does not.

- Start each source file with a header comment: `// Eithery: Eloquent Extensions`, the type name, and a one-line description.
- Put two blank lines between members, except within groups of one-line expression-bodied members.
- Write default parameter values with no spaces around `=` (`bool inherit=false`).
- Write generic arguments with no space after commas (`<TKey,TValue>`).
- Validate arguments with `Guard` and `nameof`.
- Add XML doc comments to every new public member.
- Write specs with Machine.Specifications: an outer `[Subject(typeof(X))]` class named `XSpec`, a nested class per method, and `It snake_case_name = () => ...` fields. Capture exceptions with `Catch.Exception`. Put shared test types in `EloquentExtensions.Specs/src/Mocks`.
- Don't repeat literals or expressions: use named constants and small helpers, in specs as well as library code. Never replace an existing named constant with a literal.
- When a spec breaks, change only the assertion that is actually wrong. Never drop a still-valid assertion to make specs pass.

## Rules

- This is a published NuGet package. Never change or remove existing public signatures without asking.
- Keep the library on `netstandard2.0`.
- Give every new or changed public method specs in the mirrored spec file.
- Run the specs after every change and report failures.
- Never commit or push. When a change is ready, run the specs, stop, summarize what changed and propose a commit message. The user reviews and commits.
- Work directly on master in small, focused changes. Every commit must leave the specs green; never commit with failing specs.
- Prefer the smallest change that fixes the problem. Propose improvements beyond that separately instead of making them.
- Don't touch CI files unless asked.
- Known issues are tracked in BACKLOG.md; tick an item off in the same commit that fixes it.
