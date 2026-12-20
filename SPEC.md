# Spec: Kebabize and Snakeize

Two string extension methods in `StringExtensions`, next to `Camelize`.

## Public signatures

```csharp
/// Converts a string to kebab case
public static string Kebabize(this string str)

/// Converts a string to snake case
public static string Snakeize(this string str)
```

These are the only public additions. Any shared splitting logic stays private. `Camelize` is unchanged.

## Rules

Both methods split the string into words in the same way. They differ only in the separator: `-` for `Kebabize`, `_` for `Snakeize`.

1. **Null.** Throws `ArgumentNullException` with `ParamName` `"str"`, using `Guard.NotNull`.
2. **Word characters.** Unicode letters (general category L: `Lu`, `Ll`, `Lt`, `Lm`, `Lo`), decimal digits (`Nd`) and combining marks (`Mn`, `Mc`, `Me`) form words. Apostrophes are handled by rule 3. Every other character separates words, including spaces, `-`, `_`, `"`, punctuation and symbols. Runs of separators collapse, and leading or trailing separators are dropped. Letters outside the Basic Multilingual Plane, stored as surrogate pairs, are out of scope: their behavior is not specified or tested.
3. **Apostrophes.** The ASCII apostrophe `'` (U+0027) and the right single quote `’` (U+2019) are removed wherever they appear. They never separate words: the letters on both sides of an apostrophe join into one word. Case rules (rule 4) apply only within the letters between apostrophes and never place a boundary at or across one.
4. **Case boundaries.** Uppercase means Unicode category `Lu`, and lowercase means `Ll`. Letters in other categories (for example `Lo`, such as CJK characters) are neither, so they never start a word by case and don't count as lowercase. Within a run of word characters, a new word starts at an uppercase letter that:
   - follows a lowercase letter or a digit (`fooBar` → `foo|Bar`, `Item2Name` → `Item2|Name`, `ÉcoleNormale` → `École|Normale`), or
   - follows an uppercase letter and is followed by a lowercase letter, so a run of capitals stays one word and its last capital starts the next word (`XMLHttp` → `XML|Http`).

   No other boundaries exist. Digits join the letters around them (`version2`, `foo2bar`, `123abc`), and a run of capitals is one word (`FOO`).

   A combining mark belongs to the character before it and is never a boundary. The case rules skip marks when looking at the previous or next character, so `"Cafe\u0301Noir"` splits before `N`.
5. **Case.** Every word is lowercased with `ToLowerInvariant()`, so the result doesn't depend on the current culture. Under `tr-TR`, `TITLE` still gives `title`, not `tıtle`.
6. **Joining.** Words are joined with the separator.
7. **No words.** If there are no words (empty, blank, or only separators and apostrophes), the result is `""`.

Accepted consequences of these rules: mixed-case terms split by the rules as stated (`IPv6Address` → `i-pv6-address`, `iOS` → `i-os`), and so do plural acronyms (`URLs` → `ur-ls`). Unlike `Camelize`, which splits only at non-alphanumeric characters (`"fooBar".Camelize()` gives `"foobar"`), these methods split at case changes. `Camelize` also treats only ASCII letters as word characters and lowercases with the current culture.

## Examples

| Input | `Kebabize` | `Snakeize` |
|---|---|---|
| **Words and separators** | | |
| `Foo Bar` | `foo-bar` | `foo_bar` |
| `foo bar` | `foo-bar` | `foo_bar` |
| `FOO BAR` | `foo-bar` | `foo_bar` |
| `--foo--bar--` | `foo-bar` | `foo_bar` |
| `__FOO__BAR__` | `foo-bar` | `foo_bar` |
| `foo_bar-baz` | `foo-bar-baz` | `foo_bar_baz` |
| `once upon a time` | `once-upon-a-time` | `once_upon_a_time` |
| `created_at` | `created-at` | `created_at` |
| `A` | `a` | `a` |
| `s` | `s` | `s` |
| `abba` | `abba` | `abba` |
| `Barnes & Noble` | `barnes-noble` | `barnes_noble` |
| `acuna"matata` | `acuna-matata` | `acuna_matata` |
| **Case boundaries** | | |
| `fooBar` | `foo-bar` | `foo_bar` |
| `FooBar` | `foo-bar` | `foo_bar` |
| `XMLHttpRequest` | `xml-http-request` | `xml_http_request` |
| `HTMLParser` | `html-parser` | `html_parser` |
| `getHTTPResponse` | `get-http-response` | `get_http_response` |
| `IPv6Address` | `i-pv6-address` | `i_pv6_address` |
| `iOS` | `i-os` | `i_os` |
| `URLs` | `ur-ls` | `ur_ls` |
| **Digits** | | |
| `version2` | `version2` | `version2` |
| `foo2bar` | `foo2bar` | `foo2bar` |
| `123abc` | `123abc` | `123abc` |
| `Item2Name` | `item2-name` | `item2_name` |
| `ABC123Def` | `abc123-def` | `abc123_def` |
| `A1B2` | `a1-b2` | `a1_b2` |
| `a1 b2` | `a1-b2` | `a1_b2` |
| **Apostrophes** | | |
| `can't stop` | `cant-stop` | `cant_stop` |
| `can’t stop` (U+2019) | `cant-stop` | `cant_stop` |
| `DON'T` | `dont` | `dont` |
| `I'm` | `im` | `im` |
| `O'Henry` | `ohenry` | `ohenry` |
| `O'HenryJames` | `ohenry-james` | `ohenry_james` |
| `McDonald's` | `mc-donalds` | `mc_donalds` |
| `AB'c` | `abc` | `abc` |
| `'hello' world` | `hello-world` | `hello_world` |
| `rock 'n' roll` | `rock-n-roll` | `rock_n_roll` |
| **Unicode** | | |
| `café au lait` | `café-au-lait` | `café_au_lait` |
| `ÉcoleNormale` | `école-normale` | `école_normale` |
| `ÜBERGröße` | `über-größe` | `über_größe` |
| `Straße Nummer5` | `straße-nummer5` | `straße_nummer5` |
| `ПриветМир` | `привет-мир` | `привет_мир` |
| `日本語テキスト` | `日本語テキスト` | `日本語テキスト` |
| `Item٣Name` (U+0663, Arabic-Indic digit three) | `item٣-name` | `item٣_name` |
| `"Cafe\u0301Noir"` (decomposed é) | `"cafe\u0301-noir"` | `"cafe\u0301_noir"` |
| `"ABE\u0301c"` (mark skipped when looking at the next character) | `"ab-e\u0301c"` | `"ab_e\u0301c"` |
| `नमस्ते दुनिया` (Devanagari vowel signs and virama are marks) | `नमस्ते-दुनिया` | `नमस्ते_दुनिया` |
| **No words** | | |
| `""` | `""` | `""` |
| `"   "` | `""` | `""` |
| `" \t\r\n "` | `""` | `""` |
| `--__ .` | `""` | `""` |
| `'` | `""` | `""` |
| **Culture (under `tr-TR`)** | | |
| `TITLE` | `title` | `title` |
| **Null** | | |
| `null` | `ArgumentNullException`, `ParamName` `"str"` | same |

Entries in double quotes are C# string literals; all others are the raw input.

## Specs

The examples become specs in `EloquentExtensions.Specs/src/Extensions/BaseTypes/StringExtensions.spec.cs`, with one nested class per method (`Kebabize`, `Snakeize`). Each class has one `It` per table group, and that `It` asserts every row of the group.

The culture `It` saves `CultureInfo.CurrentCulture`, sets it to `tr-TR`, and asserts inside a `try` block. A `finally` block restores the original culture, so it is restored even if the assertion fails.
