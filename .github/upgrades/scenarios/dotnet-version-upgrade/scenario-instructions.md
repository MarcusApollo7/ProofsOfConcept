# .NET Version Upgrade

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: .NET 10 (net10.0)

## Source Control
- **Source Branch**: main
- **Working Branch**: upgrade/dotnet-10
- **Pending Changes Action**: Commit before initialization
- **Commit Strategy**: Single Commit at End
- **Branch Sync**: Manual

## Decisions
- **Upgrade Strategy**: All-at-Once
- **Package Management**: Central Package Management (CPM)

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Package Management: Central Package Management (CPM)

## Strategy
**Selected**: All-At-Once
**Rationale**: The assessment covers two SDK-style modern .NET projects in a shallow dependency graph, with no package incompatibilities or API-breaking changes; the mechanical upgrade is low complexity and does not benefit from incremental tier ordering.

### Execution Constraints
- Apply the target-framework, package-management, and source changes across both projects in one atomic upgrade pass.
- Use the Windows-targeted TFM for UnbornQueen and the library TFM for POCLibrary.
- Centralize package versions under CPM during the upgrade rather than retaining per-project package versions.
- Restore, build the full solution, and run applicable existing tests after the atomic changes build successfully.
