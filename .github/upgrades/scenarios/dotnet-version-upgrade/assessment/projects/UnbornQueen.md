# UnbornQueen\UnbornQueen.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0-windows
- **SDK-style**: True
- **Project Kind:** WinForms
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 22
- **Number of Files with Incidents**: 1
- **Lines of Code**: 854
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depends on (1)** — projects this one references:

- [C:\Users\ccwar\OneDrive\Documents\unborn_queen_rpg\ProofsOfConcept\POCLibrary\POCLibrary.csproj](../projects/POCLibrary.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["UnbornQueen.csproj"]
        MAIN["<b>📦&nbsp;UnbornQueen.csproj</b><br/><small>net8.0</small>"]
        click MAIN "../projects/UnbornQueen.md"
    end
    subgraph downstream["Dependencies (1)"]
        P1["<b>📦&nbsp;POCLibrary.csproj</b><br/><small>net8.0</small>"]
        click P1 "../projects/POCLibrary.md"
    end
    MAIN --> P1

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 891 |  |
| ***Total APIs Analyzed*** | ***891*** |  |

