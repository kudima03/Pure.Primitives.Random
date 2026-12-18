# Pure.Primitives.Random

Random value generators for **Pure** primitive types.

[![.NET build & test](https://github.com/kudima03/Pure.Primitives.Random/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Primitives.Random/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.Primitives.Random/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Primitives.Random/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.Primitives.Random)](https://www.nuget.org/packages/Pure.Primitives.Random)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE.txt)

## Overview

`Pure.Primitives.Random` provides types that generate random values conforming to the `Pure.Primitives.Abstractions` interfaces. These generators are intended for use in tests, property-based testing, and fuzz testing scenarios where you need arbitrarily-valued but interface-conforming primitives.

## Types

### Single values

| Type | Implements | Generates |
|------|-----------|-----------|
| `RandomBool` | `IBool` | A random boolean |
| `RandomChar` | `IChar` | A random Unicode character |
| `RandomString` | `IString` | A random string |
| `RandomDate` | `IDate` | A random date from 0001-01-01 to 9999-12-31 |
| `RandomTime` | `ITime` | A random time |
| `RandomDateTime` | `IDateTime` | A random date-time |
| `RandomDayOfWeek` | `IDayOfWeek` | A random day of the week, from 1 (Monday) to 7 (Sunday) |
| `RandomInt` | `INumber<int>` | A random `int` |
| `RandomUInt` | `INumber<uint>` | A random `uint` |
| `RandomUShort` | `INumber<ushort>` | A random `ushort` |
| `RandomFloat` | `INumber<float>` | A random `float` |
| `RandomDouble` | `INumber<double>` | A random `double` |
| `RandomDecimal` | `INumber<decimal>` | A random `decimal` |

### Bounds

Maximums are exclusive, as in `System.Random.Next`: a generated value is greater than or equal to the minimum and less than the maximum. This applies to every constructor that accepts bounds, and to the default bounds too, so `RandomInt` never generates `int.MaxValue` and `RandomChar` never generates `char.MaxValue`. If both bounds are equal, that value is always generated.

### Collections

Each collection type implements `IEnumerable<T>` and yields a random number of random elements by default; an `INumber<ushort>` count can be supplied.

| Type | Generates |
|------|-----------|
| `RandomBoolCollection` | Random sequence of `IBool` values |
| `RandomCharCollection` | Random sequence of `IChar` values |
| `RandomStringCollection` | Random sequence of `IString` values |
| `RandomDateCollection` | Random sequence of `IDate` values |
| `RandomTimeCollection` | Random sequence of `ITime` values |
| `RandomDateTimeCollection` | Random sequence of `IDateTime` values |
| `RandomDayOfWeekCollection` | Random sequence of `IDayOfWeek` values |
| `RandomIntCollection` | Random sequence of `INumber<int>` values |
| `RandomUIntCollection` | Random sequence of `INumber<uint>` values |
| `RandomUShortCollection` | Random sequence of `INumber<ushort>` values |
| `RandomFloatCollection` | Random sequence of `INumber<float>` values |
| `RandomDoubleCollection` | Random sequence of `INumber<double>` values |
| `RandomDecimalCollection` | Random sequence of `INumber<decimal>` values |

## Design Principles

- **Interface-conforming** — all types implement `Pure.Primitives.Abstractions` interfaces.
- **No structural equality** — `Equals`, `GetHashCode` and `ToString` throw `NotSupportedException`; compare the underlying values instead.
- **AOT-compatible** — no reflection; fully compatible with Native AOT.

## Dependencies

- [`Pure.Primitives.Abstractions`](https://github.com/kudima03/Pure.Primitives.Abstractions) — Pure primitive interfaces
- [`Pure.Primitives`](https://github.com/kudima03/Pure.Primitives) — concrete implementations used internally
