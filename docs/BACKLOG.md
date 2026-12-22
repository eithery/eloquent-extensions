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
- [ ] `IsEquivalentOf` uses a linguistic (`InvariantCulture`) comparison, not an ordinal one, so strings that differ only by ignorable characters such as U+200B compare equal (`Extensions/BaseTypes/StringExtensions.cs`). It may be intended.
- [ ] `Words` doesn't validate `pattern` either, so a null pattern also reaches `Regex` (`Extensions/BaseTypes/StringExtensions.cs`).
- [ ] `Camelize` splits on `[A-Za-z\d]+` and drops non-ASCII letters: `"café au lait"` gives `"cafAuLait"`, Cyrillic or CJK input gives `""` (`Extensions/BaseTypes/StringExtensions.cs`). `Kebabize` and `Snakeize` handle Unicode.
- [ ] `Kebabize` and `Snakeize` check one UTF-16 `char` at a time, so letters outside the BMP count as separators and are dropped: `"a\U00020000b".Kebabize()` gives `"a-b"` (`Extensions/BaseTypes/StringExtensions.cs`).
- [ ] `dict.Merge(dict)` writes to the dictionary while looping over its keys, which probably throws `InvalidOperationException` on .NET Framework (`Extensions/Collections/DictionaryExtensions.cs`). Not reproduced.
- [ ] `Join` enumerates the source twice (`Any()` then `Aggregate`) and concatenates with `+`, which is quadratic (`Extensions/Collections/EnumerableExtensions.cs`). `string.Join` would avoid both.
- [ ] `AddRange` of a list into itself throws `InvalidOperationException` for `Collection<T>` and other non-`List<T>` types, but works for `List<T>` (`Extensions/Collections/ListExtensions.cs`).
- [ ] `RaiseInvalidPropertyExpressionError()` returns `void`, so the compiler can't see that it always throws (`Extensions/Linq/ExpressionExtensions.cs`). Throwing at the call site would make the control flow clear.
- [ ] `GetPropertyName` rejects expressions with a conversion around the property, such as `Expression<Func<object>> e = () => customer.Age` (`Extensions/Linq/ExpressionExtensions.cs`). It may be intended; the docs don't say.
- [ ] The `""` fallback is repeated in both `ToString` overloads (`Extensions/BaseTypes/DateTimeExtensions.cs`).
- [ ] `EnumHelper.GetNames<Enum>()` compiles, because `where T : Enum` accepts `System.Enum` itself, then throws at runtime (`Helpers/EnumHelper.cs`).
- [ ] `Guard.NotNull` has a redundant `else` after `throw` (`Helpers/Guard.cs`).
- [ ] `inherit` is ignored for properties and events, because `GetCustomAttributes(Type, bool)` ignores it for `PropertyInfo` and `EventInfo` (`Extensions/Reflection/CustomAttributeProviderExtensions.cs`). The docs promise otherwise, and specs test `inherit` only on types.
- [ ] `HasProperty` throws `AmbiguousMatchException` when a derived class hides a property with `new`, or with overloaded indexers (`Extensions/Reflection/TypeExtensions.cs`).
- [ ] The `ActivationMode` mock has an unused `using System.ComponentModel;` (`EloquentExtensions.Specs/src/Mocks/ActivationMode.cs`).

## Documentation

- [ ] `PropertyInfo.IsStatic` is the only public method without XML docs.
- [ ] XML doc generation isn't enabled, so package users see no docs in IntelliSense.
- [ ] `ToOneZero(bool?)` docs put the return description under `nullValue` and leave `<returns>` empty.
- [ ] `Words` docs name the parameter `text` (it's `str`) and say it returns an array (it returns `IEnumerable<string>`).
- [ ] Typos: "equivaleng", "enumetation", "multi-palform" (the last one is in the package description).
- [ ] Headers call structs classes: `Nullable<bool> class` in `Extensions/BaseTypes/BooleanExtensions.cs`, `Nullable<DateTime> class` in `Extensions/BaseTypes/DateTimeExtensions.cs`.
- [ ] The `TypeExtensions` header says `System.Reflection.Type`; the type is `System.Type` (`Extensions/Reflection/TypeExtensions.cs`).
- [ ] `EnumHelper.GetNames` docs say "Gets all enum names", but it returns `[DisplayName]` values when present (`Helpers/EnumHelper.cs`).
- [ ] `Guard.NotNull<T>` has no `<typeparam>` doc (`Helpers/Guard.cs`).
- [ ] `GetAttribute` docs don't say it returns null when the attribute is missing, or the first one when there are several (`Extensions/Reflection/CustomAttributeProviderExtensions.cs`).
- [ ] `GetDisplayName` docs don't mention the fallback to the member name (`Extensions/Reflection/MemberInfoExtensions.cs`).

## Code style

- [ ] Single blank lines between members (lines 15, 25, 32, and possibly between the constants at line 45) break the two-blank-lines rule (`Extensions/BaseTypes/BooleanExtensions.cs`).

## Tests

- [ ] The `Age` spec treats 3652 days as 10 years (`EloquentExtensions.Specs/src/Extensions/BaseTypes/DateTimeExtensions.spec.cs`). The failure is **periodic, not one-off**: it fails whenever the 10-year window holds three leap days, which is about two years out of every four. Next: 29 February 2028 to 28 February 2030, then again from 29 February 2032.
- [ ] Three specs use `[Subject(nameof(...))]`; the rest use `typeof`.
- [ ] Headers say `XSpecs`, but the classes are named `XSpec`.
- [ ] `Guard.spec.cs` shares a static `exception` field; other specs use locals.
- [ ] `CustomAttributeProviderExtensions.spec.cs` has an unused `NameProperty` helper, and a `GetAttribute` case that calls `HasAttribute`.
- [ ] The culture test doesn't restore the culture if its assertion fails.
- [x] The `Customer` mock declares a member named `field`. In C# 14 that word means the property's own backing field inside accessors, so retargeting would change what the mock does.
- [ ] Blank lines around `raises_an_exception_for_null_dictionary_to_merge` in `DictionaryExtensions.spec.cs` don't follow the spec spacing rule in CLAUDE.md (two blank lines between It fields).
- [ ] Null-argument specs for `Words`, `UpperFirst`, `Capitalize` and `Camelize` check only the exception type, not `ParamName`, although `ShouldBeNullArgumentError` exists (`StringExtensions.spec.cs`). The `Camelize` one passes despite the wrong parameter name.
- [ ] `UpperFirst`, `Capitalize` and `Camelize` have no Turkish-culture specs like `Kebabize` and `Snakeize` do (`StringExtensions.spec.cs`).
- [ ] The `Kebabize` and `Snakeize` contexts repeat the same inputs; a shared helper could take the separator (`StringExtensions.spec.cs`).
- [ ] `10, 20, 30, 40` is written in both the call and the assertion in two specs (`ListExtensions.spec.cs`). Another spec there already uses a local `items`.
- [ ] Typo in a spec name: `raises_en_exception_for_null_list` (`ListExtensions.spec.cs`).
- [ ] The message `"The expression is not a property access expression"` is repeated instead of being a constant (`ExpressionExtensions.spec.cs`).
- [ ] The `ArgumentException` specs never check `ParamName` (`ExpressionExtensions.spec.cs`).
- [ ] `"yes"`, `"no"` and `"undefined"` each appear 3 times with no constants (`BooleanExtensions.spec.cs`).
- [ ] `ShouldBeEmpty()` followed by `ShouldEqual("")` asserts the same thing twice (`BooleanExtensions.spec.cs`).
- [ ] `DateTime` literals are repeated: 1953-03-24 twice, 1937-04-12 four times, 2050-01-12 twice (`DateTimeExtensions.spec.cs`).
- [ ] Typo in a spec name: `date_sting_representation` (`DateTimeExtensions.spec.cs`).
- [ ] An `Age` spec expects `new DateTime(2050, 1, 12).Age()` to be 0, which fails from 12 January 2051 (`DateTimeExtensions.spec.cs`).
- [ ] `ShouldNotBeEmpty()` is implied by the `Count()` check after it (`EnumExtensions.spec.cs`).
- [ ] The local consts `(DayOfWeek)224` and `(ActivationMode)(-123)` are each declared twice, in lowercase (`EnumExtensions.spec.cs`).
- [ ] The expected name arrays are each written out twice (`EnumHelper.spec.cs`).
- [ ] `PARAMETER_NAME` is defined, but the literal `"parameterName"` is passed 9 times instead (`Guard.spec.cs`).
- [ ] The local const `expectedMessage` is declared twice with the same value, in lowercase (`Guard.spec.cs`).
- [ ] The `uses_a_passed_exception_message` specs don't check the exception type (`Guard.spec.cs`).
- [ ] A spec expects attributes in a fixed order, which reflection doesn't guarantee (`CustomAttributeProviderExtensions.spec.cs`).
- [ ] `typeof(Individual).IsBrowsable().ShouldBeTrue()` would pass even if the attribute were ignored, since the default is `true` (`CustomAttributeProviderExtensions.spec.cs`).
- [ ] The null-argument spec doesn't check `ParamName`, so the wrong name `source` goes unnoticed (`MemberInfoExtensions.spec.cs`).
- [ ] No spec covers `HasProperty`'s `Trim()`, and no `IsEnumerable` assertion depends on the `IEnumerable<>` clause (`TypeExtensions.spec.cs`).
- [ ] Single blank lines between It fields, against the spec spacing rule: `StringExtensions.spec.cs` (29, plus mis-indented line 217), `EnumerableExtensions.spec.cs` (7), `ListExtensions.spec.cs` (15, plus one between members and one before a nested class), `ExpressionExtensions.spec.cs` (3), `BooleanExtensions.spec.cs` (8), `DateTimeExtensions.spec.cs` (6), `EnumExtensions.spec.cs` (7), `EnumHelper.spec.cs` (4), `Guard.spec.cs` (5, plus one before a nested class), `CustomAttributeProviderExtensions.spec.cs` (11, plus 3 between members), `MemberInfoExtensions.spec.cs` (3), `PropertyInfoExtensions.spec.cs` (4), `TypeExtensions.spec.cs` (6).
- [ ] The `Address` and `Customer` mocks have single blank lines between members (5 and 13), and `Customer` has a stray space in `set ;` (`EloquentExtensions.Specs/src/Mocks`).

## Project setup

- [x] The specs target `netcoreapp2.2`, which is out of support. Five `Guard` specs fail on newer runtimes.
- [ ] The library is version 1.0.1, the specs project 1.0.0.
- [ ] `coverlet` is referenced, but CI never collects coverage.
- [x] The README shows an AppVeyor badge, but the repo has no AppVeyor config. It may be set up on their website.
- [x] `.travis.yml` pins SDK 2.2.300 and cannot build the net11.0 specs.
- [ ] The Stop hook `specs-gate.sh` needs bash, so it does not run on Windows without Git Bash. Rewrite it as a C# file-based app (`.claude/hooks/SpecsGate.cs`) invoked in exec form (`"command": "dotnet"` with `args`), then drop the bash note from CLAUDE.md.
- [ ] Add a versioned git pre-push hook (`.githooks/pre-push`, enabled with `git config core.hooksPath .githooks`) that runs the `reviewer` subagent headlessly (`claude -p`, read-only tools) on the commits being pushed and blocks the push on must-fix findings; `git push --no-verify` stays the escape hatch.
- [ ] Make the agent setup reusable across projects: move the generic working rules from CLAUDE.md to `~/.claude/CLAUDE.md`, generalize `auditor`, `/audit` and the Stop hook to read layout, spec location and test command from the project's CLAUDE.md instead of hardcoding them, and package `reviewer`, `auditor`, `/fix` and `/audit` as a plugin (or move them to `~/.claude`).
