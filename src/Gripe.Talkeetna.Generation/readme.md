# Gripe.Talkeetna.Generation

A source-only package intended for helpers used when developing Roslyn source generators. No helper APIs are included yet.

Install it in a C# source generator project:

```cmd
dotnet add package Gripe.Talkeetna.Generation
```

The package adds its C# source files to the consuming project at compile time; it does not provide a library assembly. Future helper sources should be compatible with the project's `netstandard2.0` and C# 12 baseline.
