# Backlog

Found by reading the code. The behavior items have not been reproduced with tests.

## Behavior

- [x] `AddRange(null)` depends on the list type (`Extensions/Collections/ListExtensions.cs`): `List<T>` throws `ArgumentNullException`, other `IList<T>` types throw `NullReferenceException`. Specs only cover `List<T>`.
- [x] `Merge` checks the array but not its elements: a null dictionary inside it throws `NullReferenceException`.
- [ ] Null checks are uneven in `StringExtensions`: `UpperFirst` and `Capitalize` use `Guard`; `Words` and `Camelize` rely on `Regex` to throw, so the parameter name in the error is wrong.
- [ ] `MemberInfo.GetDisplayName(null)` reports the parameter as `source`, not `memberInfo`, because the check happens further down.
- [ ] `Guard` treats an empty custom message differently: `NotNull` replaces it with the default (`IsBlank`), `NotBlank` keeps it (`??`).
- [ ] Culture handling is mixed: `IsEquivalentOf` compares with the invariant culture; `UpperFirst`, `Capitalize` and `Camelize` change case using the current culture.
- [ ] Display names for undefined values differ: `Enum.GetDisplayName` returns null, the `MemberInfo` version always falls back to a name. The XML doc doesn't mention the null.
- [ ] `Age` counts time of day: a birth date with a time later than the end date's time gives one year less on the birthday.
- [ ] `EnumHelper.GetNames` throws `NotSupportedException` for non-enum types, where bad arguments elsewhere raise `ArgumentException`.
- [ ] `ExpressionExtensions` hardcodes `"propertyExpression"` instead of using `nameof`.
- [ ] `HasProperty` only finds instance properties, which its docs don't say.
- [ ] `IsEnumerable` has a redundant check: the `IEnumerable<>` test adds little or nothing to the `IEnumerable` one.
- [ ] Modern .NET doesn't allow `[DisplayName]` on enums or enum members, yet `Enum.GetDisplayName` and `EnumHelper.GetNames` read it from them. Package users need a subclass of `DisplayNameAttribute`, as the specs' `TestDisplayNameAttribute` does.
- [ ] `Camelize` doesn't split at case changes, so `"fooBar".Camelize()` gives `"foobar"` and loses the word boundaries of camelCase or PascalCase input.
- [ ] `Kebabize` and `Snakeize` can't tell acronyms from words (`IPv6Address` → `i-pv6-address`, `URLs` → `ur-ls`). A possible future feature is a set of known terms treated as one word.

## Documentation

- [ ] `PropertyInfo.IsStatic` is the only public method without XML docs.
- [ ] XML doc generation isn't enabled, so package users see no docs in IntelliSense.
- [ ] `ToOneZero(bool?)` docs put the return description under `nullValue` and leave `<returns>` empty.
- [ ] `Words` docs name the parameter `text` (it's `str`) and say it returns an array (it returns `IEnumerable<string>`).
- [ ] Typos: "equivaleng", "enumetation", "multi-palform" (the last one is in the package description).

## Tests

- [ ] The `Age` spec treats 3652 days as 10 years (`EloquentExtensions.Specs/src/Extensions/BaseTypes/DateTimeExtensions.spec.cs`). The failure is **periodic, not one-off**: it fails whenever the 10-year window holds three leap days, which is about two years out of every four. Next: 29 February 2028 to 28 February 2030, then again from 29 February 2032.
- [ ] Three specs use `[Subject(nameof(...))]`; the rest use `typeof`.
- [ ] Headers say `XSpecs`, but the classes are named `XSpec`.
- [ ] `Guard.spec.cs` shares a static `exception` field; other specs use locals.
- [ ] `CustomAttributeProviderExtensions.spec.cs` has an unused `NameProperty` helper, and a `GetAttribute` case that calls `HasAttribute`.
- [ ] The culture test doesn't restore the culture if its assertion fails.
- [x] The `Customer` mock declares a member named `field`. In C# 14 that word means the property's own backing field inside accessors, so retargeting would change what the mock does.
- [ ] Blank lines around `raises_an_exception_for_null_dictionary_to_merge` in `DictionaryExtensions.spec.cs` don't follow the spec spacing rule in CLAUDE.md (two blank lines between It fields).

## Project setup

- [x] The specs target `netcoreapp2.2`, which is out of support. Five `Guard` specs fail on newer runtimes.
- [ ] The library is version 1.0.1, the specs project 1.0.0.
- [ ] `coverlet` is referenced, but CI never collects coverage.
- [ ] The README shows an AppVeyor badge, but the repo has no AppVeyor config. It may be set up on their website.
- [ ] `.travis.yml` pins SDK 2.2.300 and cannot build the net11.0 specs.
- [ ] The Stop hook `specs-gate.sh` needs bash, so it does not run on Windows without Git Bash. Rewrite it as a C# file-based app (`.claude/hooks/SpecsGate.cs`) invoked in exec form (`"command": "dotnet"` with `args`), then drop the bash note from CLAUDE.md.
