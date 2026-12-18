# Changelog

All notable changes to Pure.Primitives.Random are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [1.0.0] — 2026-12-18

### Changed

- **Breaking:** `Equals` now throws `NotSupportedException` on every type, as
  `GetHashCode` and `ToString` already did. This also affects `==` and `!=`
  between two different instances of the same concrete type, `x == null` on a
  non-null variable of a concrete type (use `x is null` instead), and APIs
  that call `Equals` internally, such as `List<T>.Contains`. Compare the
  underlying values instead.
- Values produced by a given seed change for the types fixed below. Update
  any test that expects specific values from a seeded `Random`:
  - `RandomDayOfWeek` and `RandomDayOfWeekCollection`: most days differ.
  - `RandomString(Random)`: the characters now depend on the seed. The length
    for a given seed is unchanged.
  - `RandomStringCollection(Random)` and
    `RandomStringCollection(INumber<ushort>, Random)`: the string lengths can
    differ too, because the characters now come from the same `Random`.
  - `RandomDate`, `RandomDateTime` and their collections: a date can be one
    day later than before.
- Updated the `Pure.Primitives` dependency from 3.8.0 to 4.1.0.

### Fixed

- `RandomDayOfWeek` and `RandomDayOfWeekCollection` no longer generate `0`,
  which is not a day of the week. They generate only 1 (Monday) to 7 (Sunday).
- `RandomString(Random)` now uses the given `Random` for the characters, not
  only for the length, so equal seeds give equal strings.
- `RandomStringCollection(Random)` and
  `RandomStringCollection(INumber<ushort>, Random)` now use the given `Random`
  for the characters, not only for the lengths. Equal seeds therefore give
  equal strings when the strings are read in the same order.
- `RandomDate`, `RandomDateTime` and their collections can now generate
  9999-12-31, so they cover the whole range from 0001-01-01 to 9999-12-31.

## [0.10.0] — 2026-11-11

### Added

- Added the `net11.0` target framework.

### Changed

- Updated the `Pure.Primitives` dependency from 3.7.0 to 3.8.0.

## [0.9.0] — 2026-10-22

### Changed

- Updated the `Pure.Primitives` dependency from 3.6.5 to 3.7.0.
- The NuGet package now includes the project `README.md`.
- Assembly versions are now derived from the release tag.

## [0.8.3] — 2026-06-25

- Maintenance release: dependency and build updates.

## [0.8.2] — 2026-05-20

- Maintenance release: dependency and build updates.

## [0.8.1] — 2026-05-07

- Maintenance release: dependency and build updates.

## [0.8.0] — 2025-12-01

### Changed

- Target frameworks expanded from `net9.0` to `net7.0`, `net8.0`, `net9.0`,
  and `net10.0`.

## [0.7.0] — 2025-11-02

### Added

- Members that were previously accessible only through their interface are
  now public properties on the concrete type: `RandomBool.BoolValue`,
  `RandomChar.CharValue`, `RandomDayOfWeek.DayNumberValue`,
  `RandomDecimal.NumberValue`, `RandomDouble.NumberValue`,
  `RandomFloat.NumberValue`, `RandomInt.NumberValue`,
  `RandomUInt.NumberValue`, `RandomUShort.NumberValue`, and
  `RandomString.TextValue`.

## [0.6.0] — 2025-11-01

### Changed

- Declared the package as AOT/trim-compatible (`IsAotCompatible`).
- `Pure.Primitives` is no longer a transitive dependency of consumers
  (referenced with `PrivateAssets="All"`); `Pure.Primitives.Abstractions`
  is now referenced directly.

## [0.5.0] — 2025-09-08

### Added

- `RandomString` gained constructors accepting an `IChar` minimum and
  maximum character bound (`RandomString(IChar minValue, IChar maxValue)`,
  `RandomString(INumber<ushort> length, IChar minValue, IChar maxValue)`,
  and `Random`-accepting overloads), restricting generated characters to
  the given range.

## [0.4.0] — 2025-08-29

### Added

- `RandomStringCollection` gained constructors accepting a per-item
  `IEnumerable<INumber<ushort>>` of lengths, so each generated string in
  the collection can have a different length. A count-only constructor
  (`RandomStringCollection(INumber<ushort> count)`) was also added.

### Changed

- `RandomStringCollection` now throws `ArgumentException` if the supplied
  lengths sequence is shorter than `count`.

## [0.3.0] — 2025-08-26

### Added

- Collection types (`RandomBoolCollection`, `RandomCharCollection`,
  `RandomDateCollection`, `RandomDateTimeCollection`,
  `RandomDayOfWeekCollection`, `RandomDecimalCollection`,
  `RandomDoubleCollection`, `RandomFloatCollection`,
  `RandomIntCollection`, `RandomStringCollection`, `RandomTimeCollection`,
  `RandomUIntCollection`, `RandomUShortCollection`) gained parameterless
  and `Random`-only constructors, in addition to their existing
  count-based constructors.

## [0.2.0] — 2025-08-24

### Added

- `RandomInt`, `RandomIntCollection`, `RandomUInt`, `RandomUIntCollection`,
  `RandomUShort`, and `RandomUShortCollection` gained constructors
  accepting explicit `min`/`max` bounds, constraining generated values to
  the given range.

## [0.1.1] — 2025-06-06

- Maintenance release: NuGet package metadata and license file added.

## [0.1.0] — 2025-06-06

### Added

- Initial release. Provides random-value generators for the `Pure.Primitives`
  abstractions: `RandomBool`, `RandomChar`, `RandomDate`, `RandomDateTime`,
  `RandomDayOfWeek`, `RandomDecimal`, `RandomDouble`, `RandomFloat`,
  `RandomInt`, `RandomString`, `RandomTime`, `RandomUInt`, and
  `RandomUShort`, each with a matching `*Collection` type for generating
  sequences of random values.
