# .NET Version Upgrade Plan

## Overview

**Target**: Upgrade POCLibrary and UnbornQueen from net8.0 to the proposed .NET 10 target frameworks: net10.0 and net10.0-windows.
**Scope**: Small solution of two SDK-style projects with a shallow dependency relationship, 27 compatible packages, and no binary, source, or behavioral API incompatibilities identified.

### Selected Strategy
**All-At-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: The solution has two modern .NET projects, no package incompatibilities, no API-breaking changes, and a straightforward dependency structure, making one atomic pass simpler than incremental tier ordering.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | The small, low-risk, modern-to-modern upgrade is most efficient as one atomic pass. |
| Package Management | Central Package Management (CPM) | Both projects are SDK-style and the modern .NET ecosystem has no expected coexistence period, so central package versions improve consistency. |

## Tasks

### 01-upgrade-dotnet-projects

Prepare the .NET 10 toolchain and convert the solution to the confirmed package-management and framework targets. Scope includes POCLibrary\POCLibrary.csproj and UnbornQueen\UnbornQueen.csproj, with the library targeting net10.0 and the WinForms application targeting net10.0-windows. The assessment found both projects already SDK-style, all 27 NuGet packages compatible, and no binary or source API incompatibilities.

Apply Central Package Management by introducing centralized package-version control and removing redundant per-project version declarations. Retarget both projects, update package references only as required for .NET 10 compatibility, and address any compilation issues that result from the all-project pass. Preserve the existing project relationship between the WinForms application and POCLibrary.

**Done when**: The solution uses net10.0 for POCLibrary and net10.0-windows for UnbornQueen; package versions are centralized in CPM; dependency restore succeeds; the full solution builds with zero errors; and all applicable existing test suites pass.
