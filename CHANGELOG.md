# Changelog

All notable changes to Pure.Diagram.RichRelationalModel.EFCore.Models are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.4.0.0] — 2026-12-18

### Changed

- **Breaking:** `Equals`, `GetHashCode` and `ToString` now throw
  `NotSupportedException` on every model, whatever primitives it holds. Previously the
  generated versions threw as soon as they reached a `Pure.Primitives` 4.0.0
  primitive; with earlier versions, two models holding equal values could
  silently compare as different. This also affects:
  - `==` and `!=` between two different instances: compare the `Id` values
    instead, e.g. `a.Id.GuidValue == b.Id.GuidValue`.
  - `x == null` on a non-null model: use `x is null` instead.
  - APIs that call `Equals` or `GetHashCode` internally, such as
    `List<T>.Contains`, `HashSet<T>` and dictionaries keyed by a model.

## [0.1.0-preview.3.0.0] — 2026-12-17

### Added

- `DiagramSeriesEFCoreModel` now exposes a `Color` property, the series color
  as a hex string (`#RRGGBB`).

### Changed

- **Breaking:** the `DiagramSeriesEFCoreModel` constructor takes a new last
  `color` parameter; the previous four-parameter constructor is removed.
- **Breaking:** updated the `Pure.Diagram.RichRelationalModel.Abstractions`
  dependency to `0.1.0-preview.2.0.0`, whose series interfaces now require a
  `Color` member.

## [0.1.0-preview.2.1.0] — 2026-11-11

### Added

- Added `net11.0` as a target framework (all existing target frameworks are
  kept).

### Changed

- Updated the `Pure.Diagram.RichRelationalModel.Abstractions` dependency to
  `0.1.0-preview.1.1.0`.
- Packed `README.md` into the NuGet package.
- Publishing now uses NuGet trusted publishing, and assembly versions are
  derived from the release tag.

## [0.1.0-preview.2.0.0] — 2026-04-20

### Changed

- **Breaking:** `SeriesEFCoreModel` renamed to `DiagramSeriesEFCoreModel`, now
  implementing `IDiagramSeriesRichRelationalModel` (was
  `ISeriesRichRelationalModel`).
- **Breaking:** `DiagramEFCoreModel.SeriesNavigation` changed from
  `ICollection<SeriesEFCoreModel>` to `ICollection<DiagramSeriesEFCoreModel>`,
  and the constructor parameter changed accordingly.
- **Breaking:** `DiagramEFCoreModel.Series` now returns
  `IEnumerable<IDiagramSeries>` (was `IEnumerable<ISeries>`).
- Updated the `Pure.Diagram.RichRelationalModel.Abstractions` dependency to
  `0.1.0-preview.1.0.0`.

## [0.1.0-preview.1.0.0] — 2026-02-18

### Changed

- **`DiagramEFCoreModel.SeriesNavigation`** changed from
  `IEnumerable<SeriesEFCoreModel>` to `ICollection<SeriesEFCoreModel>`, and the
  constructor parameter changed accordingly, enabling EF Core change tracking
  on the collection navigation property.

## [0.1.0-preview.0.2.0] — 2026-02-18

### Added

- **`DiagramEFCoreModel`** — added a secondary constructor
  `(id, title, description, typeId)` for materializing instances without
  navigation properties.

## [0.1.0-preview.0.1.0] — 2026-02-12

Initial release: EF Core-compatible model implementations for
`Pure.Diagram.RichRelationalModel.Abstractions`.

### Added

- **`DiagramTypeEFCoreModel`** — implementation of
  `IDiagramTypeRichRelationalModel` with `Id` and `Name`.
- **`SeriesEFCoreModel`** — implementation of `ISeriesRichRelationalModel`
  with `Id`, `Label`, `Source`, and `DiagramId`.
- **`DiagramEFCoreModel`** — implementation of `IDiagramRichRelationalModel`
  with `Id`, `Title`, `Description`, `TypeId`, exposing `TypeNavigation` and
  `SeriesNavigation` navigation properties backing the `Type` and `Series`
  interface members.
