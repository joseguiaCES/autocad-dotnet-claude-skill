<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/ces-logo-light.png" width="320" />
  <source media="(prefers-color-scheme: light)" srcset="assets/ces-logo-dark.png" width="320" />
  <img src="assets/ces-logo-dark.png" alt="Childress Engineering Services" width="320" />
</picture>

<br /><br />

# AutoCAD .NET Claude Skill

**Comprehensive API reference, patterns, and gotchas for Claude Code plugin development**

[![AutoCAD 2025](https://img.shields.io/badge/AutoCAD-2025-0696D7?style=for-the-badge&logo=autodesk&logoColor=white)](https://www.autodesk.com/products/autocad)
[![AutoCAD 2026](https://img.shields.io/badge/AutoCAD-2026-0696D7?style=for-the-badge&logo=autodesk&logoColor=white)](https://www.autodesk.com/products/autocad)
[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Claude Code](https://img.shields.io/badge/Claude_Code-Plugin-D97706?style=for-the-badge&logo=data:image/svg+xml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI+PHBhdGggZD0iTTEyIDJDNi40OCAyIDIgNi40OCAyIDEyczQuNDggMTAgMTAgMTAgMTAtNC40OCAxMC0xMFMxNy41MiAyIDEyIDJ6IiBmaWxsPSIjRkZGIi8+PC9zdmc+)](https://code.claude.com)
[![License: MIT](https://img.shields.io/badge/License-MIT-C6A35F?style=for-the-badge)](LICENSE)

---

<sub>Built by <a href="https://cesglobal.com">Childress Engineering Services</a> · Dallas-Fort Worth, Texas</sub>

</div>

<br />

## What This Is

Two-tier knowledge base for AutoCAD .NET plugin development:

- **Patterns** — Human-curated guides with production-tested code examples for every major API domain (transactions, entities, blocks, selection sets, palettes, CUI, and more)
- **API Index** — Auto-generated from official Autodesk NuGet SDK documentation. Every class, method, property, and event with exact signatures and parameter descriptions
- **Gotchas** — Hard-won knowledge about crashes, thread safety, document locking, and version quirks that you won't find in official docs

## Version Coverage

| AutoCAD | .NET Target | NuGet Package | Status |
|:--------|:------------|:--------------|:------:|
| 2025    | `net8.0`    | AutoCAD.NET 25.x   | ✅ Full coverage |
| 2026    | `net8.0`    | AutoCAD.NET 25.1.x | ✅ Full coverage |

## Installation

1. Clone this repository
2. Add as a Claude Code plugin:

   ```bash
   claude plugin add /path/to/autocad-dotnet-claude-skill
   ```
3. The skill is now available in all Claude Code sessions

## Structure

```
autocad-dotnet-claude-skill/
├── skills/autocad-dotnet/SKILL.md   # Entry point — routes to the right reference
├── patterns/                         # How to use the API (20 guides)
│   ├── transactions.md              # Transaction lifecycle and patterns
│   ├── document-database-editor.md  # The core trio
│   ├── entity-creation.md           # Creating and adding entities
│   ├── block-references.md          # Blocks, attributes, nesting
│   ├── commands.md                  # CommandMethod, flags, LISP interop
│   ├── selection-sets.md            # Selection filters and processing
│   ├── xdata.md                     # Extended data read/write
│   ├── geometry.md                  # Points, vectors, matrices, transforms
│   ├── palettes.md                  # PaletteSet, WPF/WinForms hosting
│   ├── cui-customization.md         # Ribbon, toolbars, menus
│   └── ... (20 total)
├── api/                             # Exact API signatures (auto-generated)
│   ├── 2025/                        # Generated from 25.x NuGet XML docs
│   │   ├── _index.md               # Master class listing
│   │   ├── DatabaseServices.md      # Entities, database, transactions
│   │   └── ...
│   └── 2026/                        # Generated from 26.x NuGet XML docs
├── gotchas/                         # What the docs don't tell you
│   ├── common-crashes.md            # Things that crash with zero error
│   ├── thread-safety.md             # What must run on main thread
│   ├── document-locking.md          # The #1 source of mysterious failures
│   └── ...
└── tools/
    └── generate-api-index.csx       # Regenerate API index for new versions
```

## How It Works

When invoked, the skill:

1. Detects your target AutoCAD version from `.csproj` references
2. Routes to the correct API version (2025 or 2026)
3. Provides pattern-based guidance for common tasks
4. Looks up exact API signatures when needed
5. Warns about known gotchas relevant to your code

## Regenerating the API Index

When a new AutoCAD SDK ships:

```bash
# Install dotnet-script if needed
dotnet tool install -g dotnet-script

# Generate index for the new version
dotnet script tools/generate-api-index.csx -- \
  --version 2026 \
  --nuget-root ~/.nuget/packages \
  --output api/2026
```

## Contributing

Contributions welcome! Areas where help is most needed:

- **Pattern files** — additional guides for API areas we haven't covered
- **Gotchas** — hard-won knowledge from your own plugin development
- **Version quirks** — behavior changes you've discovered between versions
- **Code examples** — production-tested patterns that work reliably

Please ensure all code examples are original and compilable.

## License

MIT License. See [LICENSE](LICENSE) for details.

---

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/ces-logo-light.png" width="160" />
  <source media="(prefers-color-scheme: light)" srcset="assets/ces-logo-dark.png" width="160" />
  <img src="assets/ces-logo-dark.png" alt="CES" width="160" />
</picture>

<br />

<sub>
<strong>Childress Engineering Services</strong><br />
Structural · Curtainwall · Consulting · Residential · Architectural<br />
<a href="https://cesglobal.com">cesglobal.com</a>
</sub>

</div>
