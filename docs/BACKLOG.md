# Backlog

Found by reading the code.

## Behavior

- [ ] `Words` and `Camelize` don't check `str`, so a null string is reported by `Regex` as `input` instead of `str` (`StringExtensions.cs:47,64`). `Words` doesn't check `pattern` with `ThrowIfNull` either, although the name `Regex` reports for it is correct.
- [ ] `MemberInfo.GetDisplayName(null)` reports the parameter as `source`, not `memberInfo`, because the check happens in `GetAttribute` (`MemberInfoExtensions.cs:11`).
- [ ] Culture handling is mixed: `IsEquivalentOf` compares with the invariant culture and `Kebabize`/`Snakeize` lowercase with it, but `UpperFirst`, `Capitalize` and `Camelize` use the current culture. Under `tr-TR`, `"TITLE".Capitalize()` gives `"Tıtle"` (`StringExtensions.cs:36,43,51`).
- [ ] Display names for undefined values differ: `Enum.GetDisplayName` returns null, while the `MemberInfo` version always falls back to a name (`EnumExtensions.cs:16`). A test expects the null (`EnumExtensions.test.cs:87`).
- [ ] `Age` counts time of day: a birth date with a time later than the end date's time gives one year less on the birthday (`DateTimeExtensions.cs:24`).
- [ ] `EnumHelper.GetNames` throws `NotSupportedException` for non-enum types, where bad arguments elsewhere raise `ArgumentException` (`EnumHelper.cs:13`). A test expects the current type (`EnumHelper.test.cs:45`).
- [ ] `ExpressionExtensions` hardcodes `"propertyExpression"` twice instead of using `nameof` (`ExpressionExtensions.cs:20,26`).
- [ ] `HasProperty` only finds instance properties, not static ones (`TypeExtensions.cs:14`).
- [ ] The `IEnumerable<>` check in `IsEnumerable` is dead code: it is always false for a constructed type, and the `IEnumerable` check already covers the open `IEnumerable<>` itself (`TypeExtensions.cs:27`).
- [ ] `[DisplayName]` isn't allowed on enums or enum members, yet `Enum.GetDisplayName` and `EnumHelper.GetNames` read it from the members. Package users need a subclass of `DisplayNameAttribute`, like the `TestDisplayNameAttribute` mock.
- [ ] `Camelize` doesn't split at case changes, so `"fooBar".Camelize()` gives `"foobar"` (`StringExtensions.cs:49`). Tests expect this (`StringExtensions.test.cs:428,432`).
- [ ] `IsEquivalentOf` uses a linguistic comparison, not an ordinal one, so strings that differ only by ignorable characters such as U+200B compare equal (`StringExtensions.cs:28`). It may be intended.
- [ ] `Camelize` drops non-ASCII letters: `"café au lait"` gives `"cafAuLait"`, and Cyrillic or CJK input gives `""` (`StringExtensions.cs:49`). `Kebabize` and `Snakeize` handle Unicode.
- [ ] `dict.Merge(dict)` writes to the dictionary while looping over its keys. It throws `InvalidOperationException` for `SortedDictionary` and `SortedList`, but works for `Dictionary` (`DictionaryExtensions.cs:18-19`).
- [ ] `Join` enumerates the source twice (`Any()` then `Aggregate`) and concatenates with `+`, which is quadratic (`EnumerableExtensions.cs:11-12`). `string.Join` would avoid both.
- [ ] `AddRange` of a list into itself throws `InvalidOperationException` for `Collection<T>` and other types that don't allow changes while enumerating, but works for `List<T>` (`ListExtensions.cs:34-35`).
- [ ] `RaiseInvalidPropertyExpressionError()` returns `void`, so the compiler can't see that it always throws (`ExpressionExtensions.cs:25`). Throwing at the call site would make the control flow clear.
- [ ] `GetPropertyName` rejects expressions with a conversion around the property, such as `Expression<Func<object>> e = () => customer.Age` (`ExpressionExtensions.cs:13`). It may be intended.
- [ ] The `""` fallback is repeated in both `ToShortDateString` overloads (`DateTimeExtensions.cs:6,12`).
- [ ] `EnumHelper.GetNames<Enum>()` compiles, because `where T : Enum` accepts `System.Enum` itself, then throws `NotSupportedException` at runtime (`EnumHelper.cs:18`).
- [ ] `inherit` is ignored for properties and events, because `ICustomAttributeProvider.GetCustomAttributes(Type, bool)` ignores it for `PropertyInfo` and `EventInfo` (`CustomAttributeProviderExtensions.cs:38`). Tests cover `inherit` only on types.
- [ ] `HasProperty` throws `AmbiguousMatchException` for overloaded indexers, or when a derived class hides a property with `new` and a different type (`TypeExtensions.cs:17`).
- [ ] `HasProperty` misses private properties of a base class and properties of base interfaces, so `typeof(IList).HasProperty("Count")` is false (`TypeExtensions.cs:17`). It may be intended.
- [ ] `GetAttribute` checks `source` for null, then calls `GetAttributes`, which makes the same check (`CustomAttributeProviderExtensions.cs:16,37`).
- [ ] `Guard.NotBlank` ignores `exceptionMessage` for null values, so `NotBlank(null, "x", "custom")` throws with the default message (`Guard.cs:8`). No test covers this, so the intent is unclear.

## Documentation

## Code style

- [ ] Single blank lines between members break the two-blank-lines rule (`BooleanExtensions.cs:7,10,12`, next to the two-line overloads, and line 18 between the constants).

## Tests

- [ ] The `Age` test treats 3652 days as 10 years (`DateTimeExtensions.test.cs:51`). It fails whenever the 10-year window holds three leap days: from 29 February 2028 to 28 February 2030, again from 29 February 2032, and so on every four years.
- [ ] A `GetAttribute` test calls `HasAttribute` (`CustomAttributeProviderExtensions.test.cs:86`).
- [ ] The current-culture test doesn't restore the culture if its assertion fails (`DateTimeExtensions.test.cs:37-41`).
- [ ] The null-string tests for `Words`, `UpperFirst`, `Capitalize` and `Camelize` check only the exception type, not `ParamName`, although `ShouldBeNullArgumentError` exists (`StringExtensions.test.cs:322,369,409,449`). The `Words` and `Camelize` ones pass despite the wrong name.
- [ ] `UpperFirst`, `Capitalize` and `Camelize` have no Turkish-culture tests like `Kebabize` and `Snakeize` do (`StringExtensions.test.cs`).
- [ ] The `Kebabize` and `Snakeize` test classes repeat the same inputs; a shared helper could take the separator (`StringExtensions.test.cs:458-667`).
- [ ] `10, 20, 30, 40` is written in both the call and the assertion in two tests (`ListExtensions.test.cs:25-26,95-96`). Another test there already uses a local `items`.
- [ ] The `AddRange` and `AddIf` tests check membership and count instead of the exact contents with `Equal`, so items added in the wrong order would pass (`ListExtensions.test.cs:26-27,96-97,106-107,175-176,181-182,192-193,198-199`). `Contain(2)` on line 192 always holds, because the list starts with 2.
- [ ] Typos and grammar in tests: `It_raises_en_exception_for_null_list` (`ListExtensions.test.cs:204`), `date_sting` (`DateTimeExtensions.test.cs:35`), `remained_to_lowercase` and the input `apon` (`StringExtensions.test.cs:381,429`), `It_do_nothing_when_no_arguments_specified` (`DictionaryExtensions.test.cs:106`), `for_when_the_type_is_not_a_enum` (`EnumHelper.test.cs:45`).
- [ ] The message `"The expression is not a property access expression"` is repeated instead of being a constant (`ExpressionExtensions.test.cs:43,53`).
- [ ] The `ArgumentException` tests never check `ParamName` (`ExpressionExtensions.test.cs:42,52,62`).
- [ ] `"yes"` and `"no"` each appear 3 times and `"undefined"` 4 times, with no constants (`BooleanExtensions.test.cs`).
- [ ] `BeEmpty()` paired with `Be("")` asserts the same thing twice (`BooleanExtensions.test.cs:41-42,51-52`).
- [ ] `DateTime` values are repeated: 1953-03-24 twice, 1937-04-12 four times, 2050-01-12 twice (`DateTimeExtensions.test.cs`).
- [ ] An `Age` test expects `new DateTime(2050, 1, 12).Age()` to be 0, which fails from 12 January 2051 (`DateTimeExtensions.test.cs:70`).
- [ ] Redundant assertions: `NotBeEmpty()` is implied by the `Count()` or `First()` after it (`EnumExtensions.test.cs:15,25`, `CustomAttributeProviderExtensions.test.cs:106,111,120`), `Count()` by `Equal` (`EnumExtensions.test.cs:26`), and `NotBeNull()` by `BeOfType` (`CustomAttributeProviderExtensions.test.cs:58,72`). `string.Empty` repeats the `""` case (`StringExtensions.test.cs:94,131`), and `dict["one"]` repeats the check on `result`, which is the same instance (`DictionaryExtensions.test.cs:73`).
- [ ] The local constants `(DayOfWeek)224` and `(ActivationMode)(-123)` are each declared twice (`EnumExtensions.test.cs:46-47,89-90`).
- [ ] The expected name arrays are each written out twice (`EnumHelper.test.cs:11-16,24-31,58-63,71-78`).
- [ ] `PARAMETER_NAME` is defined, but the literal `"parameterName"` is passed 4 times instead (`Guard.test.cs:16,24,34,45`).
- [ ] `It_uses_a_passed_exception_message` doesn't check the exception type (`Guard.test.cs:42`).
- [ ] Three tests expect attributes in a fixed order, which reflection doesn't guarantee (`CustomAttributeProviderExtensions.test.cs:74,108`, `EnumExtensions.test.cs:27`).
- [ ] `typeof(Individual).IsBrowsable().Should().BeTrue()` would pass even if the attribute were ignored, since the default is `true` (`CustomAttributeProviderExtensions.test.cs:152`).
- [ ] The null-argument test doesn't check `ParamName`, so the wrong name `source` goes unnoticed (`MemberInfoExtensions.test.cs:36`).
- [ ] No test covers `HasProperty`'s `Trim()`, and no `IsEnumerable` assertion depends on the `IEnumerable<>` clause (`TypeExtensions.test.cs`).
- [ ] The `Address` and `Customer` mocks have single blank lines between members (5 and 13) (`tests/EloquentExtensions.Tests/Mocks`).

## Project setup

- [ ] The Stop hook `specs-gate.sh` needs bash, so it does not run on Windows without Git Bash. Rewrite it as a C# file-based app (`.claude/hooks/SpecsGate.cs`) invoked in exec form (`"command": "dotnet"` with `args`), then drop the bash note from CLAUDE.md.
- [ ] Add a versioned git pre-push hook (`.githooks/pre-push`, enabled with `git config core.hooksPath .githooks`) that runs the `reviewer` subagent headlessly (`claude -p`, read-only tools) on the commits being pushed and blocks the push on must-fix findings; `git push --no-verify` stays the escape hatch.
- [ ] Make the agent setup reusable across projects: move the generic working rules from CLAUDE.md to `~/.claude/CLAUDE.md`, generalize `auditor`, `/audit` and the Stop hook to read layout, spec location and test command from the project's CLAUDE.md instead of hardcoding them, and package `reviewer`, `auditor`, `/fix` and `/audit` as a plugin (or move them to `~/.claude`).
