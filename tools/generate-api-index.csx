#!/usr/bin/env dotnet-script
// AutoCAD .NET API Index Generator
// Parses NuGet XML documentation files and generates structured markdown reference files.
//
// Autodesk's XML docs contain malformed XML (unescaped & < > from C# generics and
// ref/out params). This parser uses regex extraction instead of XDocument to handle it.
//
// Usage:
//   dotnet script generate-api-index.csx -- --version 2025 --nuget-root C:\Users\jguia\.nuget\packages --output ../api/2025
//   dotnet script generate-api-index.csx -- --version 2026 --nuget-root C:\Users\jguia\.nuget\packages --output ../api/2026

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

// ─── Configuration ──────────────────────────────────────────────────────────

var versionMap = new Dictionary<string, VersionConfig>
{
    ["2025"] = new VersionConfig
    {
        DotNetTarget = "net8.0",
        Packages = new[]
        {
            new PackageInfo("autocad.net", "25.0.1", "lib/net8.0"),
            new PackageInfo("autocad.net.core", "25.0.0", "lib/net8.0"),
            new PackageInfo("autocad.net.model", "25.0.0", "lib/net8.0"),
        }
    },
    ["2026"] = new VersionConfig
    {
        DotNetTarget = "net8.0",
        Packages = new[]
        {
            new PackageInfo("autocad.net", "25.1.0", "lib/net8.0"),
            new PackageInfo("autocad.net.core", "25.1.0", "lib/net8.0"),
            new PackageInfo("autocad.net.model", "25.1.0", "lib/net8.0"),
        }
    }
};

const int SPLIT_THRESHOLD = 50;

// ─── Argument Parsing ───────────────────────────────────────────────────────

string version = null, nugetRoot = null, outputDir = null;
for (int i = 0; i < Args.Count; i++)
{
    switch (Args[i])
    {
        case "--version": version = Args[++i]; break;
        case "--nuget-root": nugetRoot = Args[++i]; break;
        case "--output": outputDir = Args[++i]; break;
    }
}

if (version == null || nugetRoot == null || outputDir == null)
{
    Console.WriteLine("Usage: dotnet script generate-api-index.csx -- --version 2025|2026 --nuget-root <path> --output <path>");
    return;
}

if (!versionMap.ContainsKey(version))
{
    Console.Error.WriteLine($"Unknown version: {version}. Supported: {string.Join(", ", versionMap.Keys)}");
    return;
}

var config = versionMap[version];

// ─── Data Model ─────────────────────────────────────────────────────────────

class VersionConfig
{
    public string DotNetTarget { get; set; }
    public PackageInfo[] Packages { get; set; }
}

class PackageInfo
{
    public string Name, Version, LibPath;
    public PackageInfo(string n, string v, string l) { Name = n; Version = v; LibPath = l; }
}

enum MemberKind { Type, Method, Property, Event, Field, Unknown }

class TypeInfo
{
    public string FullName, Namespace, Name, Summary, SourceXml;
    public List<MemberInfo> Members = new();
}

class MemberInfo
{
    public MemberKind Kind;
    public string Name, Signature, Summary;
    public List<(string name, string desc)> Params = new();
    public string Returns, Remarks;
}

// ─── Regex-Based XML Parser ─────────────────────────────────────────────────
// Handles Autodesk's malformed XML (unescaped & < > in member names and summaries)

// Match <member name="X:full.name"> ... </member> blocks
static Regex rxMemberBlock = new Regex(
    @"<member\s+name=""([^""]+)""\s*>(.*?)</member>",
    RegexOptions.Singleline | RegexOptions.Compiled);

static Regex rxSummary = new Regex(
    @"<summary>(.*?)</summary>",
    RegexOptions.Singleline | RegexOptions.Compiled);

static Regex rxParam = new Regex(
    @"<param\s+name=""([^""]+)""[^>]*>(.*?)</param>",
    RegexOptions.Singleline | RegexOptions.Compiled);

static Regex rxReturns = new Regex(
    @"<returns>(.*?)</returns>",
    RegexOptions.Singleline | RegexOptions.Compiled);

static Regex rxRemarks = new Regex(
    @"<remarks>(.*?)</remarks>",
    RegexOptions.Singleline | RegexOptions.Compiled);

var allTypes = new Dictionary<string, TypeInfo>();

Console.WriteLine($"Generating API index for AutoCAD {version} ({config.DotNetTarget})");
Console.WriteLine();

foreach (var pkg in config.Packages)
{
    var pkgDir = Path.Combine(nugetRoot, pkg.Name, pkg.Version, pkg.LibPath);
    if (!Directory.Exists(pkgDir))
    {
        Console.Error.WriteLine($"  WARNING: Package directory not found: {pkgDir}");
        continue;
    }

    foreach (var xmlFile in Directory.GetFiles(pkgDir, "*.xml"))
    {
        var fileName = Path.GetFileName(xmlFile);
        Console.Write($"  Parsing {fileName}...");

        var content = File.ReadAllText(xmlFile);
        var matches = rxMemberBlock.Matches(content);

        if (matches.Count == 0)
        {
            Console.WriteLine(" (empty)");
            continue;
        }

        int typeCount = 0, memberCount = 0;

        foreach (Match m in matches)
        {
            var nameAttr = m.Groups[1].Value;
            var body = m.Groups[2].Value;

            if (nameAttr.Length < 3) continue;
            var prefix = nameAttr[0];
            var fullName = nameAttr.Substring(2);

            var summary = CleanText(rxSummary.Match(body).Groups[1].Value);
            var remarks = CleanText(rxRemarks.Match(body).Groups[1].Value);
            var returns = CleanText(rxReturns.Match(body).Groups[1].Value);

            if (prefix == 'T')
            {
                var (ns, typeName) = SplitTypeName(fullName);
                if (!allTypes.ContainsKey(fullName))
                {
                    allTypes[fullName] = new TypeInfo
                    {
                        FullName = fullName, Namespace = ns, Name = typeName,
                        Summary = summary, SourceXml = fileName
                    };
                    typeCount++;
                }
            }
            else
            {
                var kind = prefix switch
                {
                    'M' => MemberKind.Method, 'P' => MemberKind.Property,
                    'E' => MemberKind.Event, 'F' => MemberKind.Field,
                    _ => MemberKind.Unknown
                };

                var (ownerFullName, memberName, signature) = ParseMemberName(fullName);

                if (!allTypes.ContainsKey(ownerFullName))
                {
                    var (ns, typeName) = SplitTypeName(ownerFullName);
                    allTypes[ownerFullName] = new TypeInfo
                    {
                        FullName = ownerFullName, Namespace = ns, Name = typeName,
                        Summary = "", SourceXml = fileName
                    };
                }

                var paramInfos = rxParam.Matches(body)
                    .Select(pm => (pm.Groups[1].Value, CleanText(pm.Groups[2].Value)))
                    .ToList();

                allTypes[ownerFullName].Members.Add(new MemberInfo
                {
                    Kind = kind, Name = memberName, Signature = signature,
                    Summary = summary, Params = paramInfos,
                    Returns = returns, Remarks = remarks
                });
                memberCount++;
            }
        }

        Console.WriteLine($" {typeCount} types, {memberCount} members");
    }
}

Console.WriteLine();
Console.WriteLine($"Total: {allTypes.Count} types, {allTypes.Values.Sum(t => t.Members.Count)} members");
Console.WriteLine();

// ─── Group by Namespace ─────────────────────────────────────────────────────

var namespaces = allTypes.Values
    .GroupBy(t => t.Namespace)
    .OrderBy(g => g.Key)
    .ToDictionary(g => g.Key, g => g.OrderBy(t => t.Name).ToList());

// ─── Generate Output ────────────────────────────────────────────────────────

Directory.CreateDirectory(outputDir);

// --- Master Index ---
Console.WriteLine("Writing _index.md...");
var indexSb = new StringBuilder();
indexSb.AppendLine($"# AutoCAD {version} .NET API Index");
indexSb.AppendLine();
indexSb.AppendLine($"> Auto-generated from Autodesk NuGet packages ({config.DotNetTarget})  ");
indexSb.AppendLine($"> Generated: {DateTime.Now:yyyy-MM-dd}  ");
indexSb.AppendLine($"> Packages: AutoCAD.NET {config.Packages[0].Version}, .Core {config.Packages[1].Version}, .Model {config.Packages[2].Version}");
indexSb.AppendLine();
indexSb.AppendLine($"**Total:** {allTypes.Count} types, {allTypes.Values.Sum(t => t.Members.Count)} members across {namespaces.Count} namespaces");
indexSb.AppendLine();

foreach (var (ns, types) in namespaces)
{
    var shortNs = ns.Replace("Autodesk.AutoCAD.", "");
    if (shortNs == ns) shortNs = ns.Replace("Autodesk.", ""); // non-AutoCAD namespaces
    indexSb.AppendLine($"## {shortNs}");
    indexSb.AppendLine();
    indexSb.AppendLine("| Class | Members | Description |");
    indexSb.AppendLine("|-------|---------|-------------|");
    foreach (var type in types)
    {
        indexSb.AppendLine($"| `{type.Name}` | {type.Members.Count} | {Truncate(type.Summary, 80)} |");
    }
    indexSb.AppendLine();
}

File.WriteAllText(Path.Combine(outputDir, "_index.md"), indexSb.ToString());

// --- Per-Namespace Files ---
foreach (var (ns, types) in namespaces)
{
    var shortNs = ns.Replace("Autodesk.AutoCAD.", "");
    if (shortNs == ns) shortNs = ns.Replace("Autodesk.", "");

    var bigTypes = types.Where(t => t.Members.Count >= SPLIT_THRESHOLD).ToList();
    var smallTypes = types.Where(t => t.Members.Count < SPLIT_THRESHOLD).ToList();

    Console.Write($"  Writing {shortNs}.md...");
    var nsSb = new StringBuilder();
    nsSb.AppendLine($"# {shortNs}");
    nsSb.AppendLine();
    nsSb.AppendLine($"> Namespace: `{ns}`  ");
    nsSb.AppendLine($"> AutoCAD {version} ({config.DotNetTarget})");
    nsSb.AppendLine();

    if (bigTypes.Any())
    {
        nsSb.AppendLine("## Large Classes (separate files)");
        nsSb.AppendLine();
        foreach (var bt in bigTypes)
            nsSb.AppendLine($"- **[`{bt.Name}`]({shortNs}.{bt.Name}.md)** ({bt.Members.Count} members) — {Truncate(bt.Summary, 60)}");
        nsSb.AppendLine();
    }

    if (smallTypes.Any())
    {
        nsSb.AppendLine("---");
        nsSb.AppendLine();
        foreach (var type in smallTypes)
            WriteTypeMarkdown(nsSb, type);
    }

    File.WriteAllText(Path.Combine(outputDir, $"{shortNs}.md"), nsSb.ToString());
    Console.WriteLine($" {smallTypes.Count} inline, {bigTypes.Count} split");

    foreach (var bigType in bigTypes)
    {
        var typeSb = new StringBuilder();
        typeSb.AppendLine($"# {shortNs}.{bigType.Name}");
        typeSb.AppendLine();
        typeSb.AppendLine($"> Namespace: `{ns}`  ");
        typeSb.AppendLine($"> AutoCAD {version} ({config.DotNetTarget})  ");
        typeSb.AppendLine($"> {bigType.Members.Count} members");
        typeSb.AppendLine();
        WriteTypeMarkdown(typeSb, bigType);

        var fn = $"{shortNs}.{bigType.Name}.md";
        File.WriteAllText(Path.Combine(outputDir, fn), typeSb.ToString());
        Console.WriteLine($"    Split: {fn} ({bigType.Members.Count} members)");
    }
}

Console.WriteLine();
Console.WriteLine($"Done! Output: {outputDir}");
Console.WriteLine($"  Files: {Directory.GetFiles(outputDir, "*.md").Length}");

// ─── Helpers ────────────────────────────────────────────────────────────────

void WriteTypeMarkdown(StringBuilder sb, TypeInfo type)
{
    sb.AppendLine($"### `{type.Name}`");
    if (!string.IsNullOrEmpty(type.Summary))
        sb.AppendLine($"> {type.Summary}");
    sb.AppendLine();

    var ctors = type.Members.Where(m => m.Kind == MemberKind.Method && m.Name == "#ctor").ToList();
    var methods = type.Members.Where(m => m.Kind == MemberKind.Method && m.Name != "#ctor").ToList();
    var props = type.Members.Where(m => m.Kind == MemberKind.Property).ToList();
    var events = type.Members.Where(m => m.Kind == MemberKind.Event).ToList();
    var fields = type.Members.Where(m => m.Kind == MemberKind.Field).ToList();

    if (ctors.Any())
    {
        sb.AppendLine("**Constructors:**");
        sb.AppendLine();
        foreach (var c in ctors)
        {
            var sig = c.Signature ?? "()";
            var desc = !string.IsNullOrEmpty(c.Summary) ? $" — {c.Summary}" : "";
            sb.AppendLine($"- `{type.Name}{sig}`{desc}");
        }
        sb.AppendLine();
    }

    if (props.Any())
    {
        sb.AppendLine("**Properties:**");
        sb.AppendLine();
        sb.AppendLine("| Property | Description |");
        sb.AppendLine("|----------|-------------|");
        foreach (var p in props.OrderBy(x => x.Name))
            sb.AppendLine($"| `{p.Name}` | {Truncate(p.Summary, 100)} |");
        sb.AppendLine();
    }

    if (methods.Any())
    {
        sb.AppendLine("**Methods:**");
        sb.AppendLine();
        sb.AppendLine("| Method | Description |");
        sb.AppendLine("|--------|-------------|");
        foreach (var m in methods.OrderBy(x => x.Name))
        {
            var sig = m.Signature != null ? $"{m.Name}{m.Signature}" : m.Name;
            sb.AppendLine($"| `{sig}` | {Truncate(m.Summary, 100)} |");
        }
        sb.AppendLine();
    }

    if (events.Any())
    {
        sb.AppendLine("**Events:**");
        sb.AppendLine();
        sb.AppendLine("| Event | Description |");
        sb.AppendLine("|-------|-------------|");
        foreach (var e in events.OrderBy(x => x.Name))
            sb.AppendLine($"| `{e.Name}` | {Truncate(e.Summary, 100)} |");
        sb.AppendLine();
    }

    if (fields.Any())
    {
        sb.AppendLine("**Fields:**");
        sb.AppendLine();
        sb.AppendLine("| Field | Description |");
        sb.AppendLine("|-------|-------------|");
        foreach (var f in fields.OrderBy(x => x.Name))
            sb.AppendLine($"| `{f.Name}` | {Truncate(f.Summary, 100)} |");
        sb.AppendLine();
    }

    sb.AppendLine("---");
    sb.AppendLine();
}

static (string ns, string name) SplitTypeName(string fullName)
{
    var dot = fullName.LastIndexOf('.');
    return dot < 0 ? ("", fullName) : (fullName[..dot], fullName[(dot + 1)..]);
}

static (string owner, string name, string sig) ParseMemberName(string fullName)
{
    string sig = null;
    var paren = fullName.IndexOf('(');

    string nameOnly;
    if (paren >= 0)
    {
        nameOnly = fullName[..paren];
        sig = CleanSignature(fullName[paren..]);
    }
    else nameOnly = fullName;

    var dot = nameOnly.LastIndexOf('.');
    return dot < 0
        ? (nameOnly, nameOnly, sig)
        : (nameOnly[..dot], nameOnly[(dot + 1)..], sig);
}

static string CleanSignature(string raw)
{
    if (string.IsNullOrEmpty(raw)) return raw;
    var r = Regex.Replace(raw, @"[A-Za-z0-9_.]+\.([A-Za-z0-9_]+)", "$1");
    r = r.Replace("&", "").Replace(",", ", ");
    return r;
}

static string CleanText(string text)
{
    if (string.IsNullOrEmpty(text)) return "";
    text = Regex.Replace(text, @"<[^>]+>", ""); // strip inner XML tags like <see cref="..."/>
    text = Regex.Replace(text, @"\s+", " ").Trim();
    text = text.Replace("|", "\\|");
    return text;
}

static string Truncate(string text, int max)
{
    if (string.IsNullOrEmpty(text)) return "";
    return text.Length <= max ? text : text[..(max - 3)] + "...";
}
