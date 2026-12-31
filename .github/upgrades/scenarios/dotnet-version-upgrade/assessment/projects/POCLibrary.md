# POCLibrary\POCLibrary.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 1
- **Number of Files**: 77
- **Number of Files with Incidents**: 1
- **Lines of Code**: 4761
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depended on by (1)** — projects that reference this one:

- [C:\Users\ccwar\OneDrive\Documents\unborn_queen_rpg\ProofsOfConcept\UnbornQueen\UnbornQueen.csproj](../projects/UnbornQueen.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P2["<b>📦&nbsp;UnbornQueen.csproj</b><br/><small>net8.0</small>"]
        click P2 "../projects/UnbornQueen.md"
    end
    subgraph current["POCLibrary.csproj"]
        MAIN["<b>📦&nbsp;POCLibrary.csproj</b><br/><small>net8.0</small>"]
        click MAIN "../projects/POCLibrary.md"
    end
    P2 --> MAIN

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 4344 |  |
| ***Total APIs Analyzed*** | ***4344*** |  |

