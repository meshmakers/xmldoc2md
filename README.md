# XMLDoc2Markdown

Tool to generate markdown from C# XML documentation. This is the Meshmakers fork of
[XMLDoc2Markdown](https://github.com/charlesdevandiere/xmldoc2md), targeting .NET 11 and shipped as
the `Meshmakers.XMLDoc2Markdown` NuGet package with the `mmxmldoc2md` command.

## Documenting assemblies of newer .NET versions

The tool is built for .NET 11 and rolls forward to the newest installed runtime
(`RollForward=LatestMajor`), so it documents assemblies built for .NET 11 and for newer versions
as long as a runtime at least as new as the target assembly is installed. The .NET 11 runtime is the
minimum to run the tool; assemblies built for .NET 10 or older still load into it. Framework
assemblies the target references are always taken from the runtime the tool runs on (never from
another installed runtime), and a missing input assembly is reported as `Assembly not found`.

## How to use

### Install tool

```shell
dotnet tool install -g Meshmakers.XMLDoc2Markdown
```

### Generate documentation

```shell
mmxmldoc2md <DLL_SOURCE_PATH> <OUTPUT_DIRECTORY>
```

The XML documentation file (`<assembly>.xml`) must sit next to the DLL, so build the assembly with
`<GenerateDocumentationFile>` (or `<DocumentationFile>`) enabled.

#### Example

```shell
mmxmldoc2md Sample.dll docs
```

### Display command line help

```shell
mmxmldoc2md -h
```

## Output layout

Public types are grouped by namespace. Each namespace below the assembly's root namespace becomes a
sub folder with a Docusaurus `_category_.json`; the assembly's root namespace is written to the
output root.

Types declared in the **global namespace** have no namespace at all. They are listed under the
`<global namespace>` heading and their pages are written to the output root. This matters for
executables: since .NET 10 the compiler emits the entry point wrapper of a top-level statement app
as `public partial class Program` in the global namespace, so every such assembly contains at least
one global-namespace type.

Documenting a host executable is usually pointless - it typically has no public API besides that
generated `Program` class. Point the tool at the libraries instead.

See the complete documentation of the upstream project
[here](https://charlesdevandiere.github.io/xmldoc2md/).
