# Nxa.Avalonia.Modern

A modern cross-platform [Avalonia UI](https://avaloniaui.net/) project template using C# and declarative UI.

## Features

- **Cross-platform:** Desktop, Browser, Android and iOS projects.
- **Declarative UI:** Uses [Avalonia.Markup.Declarative](https://github.com/AvaloniaUI/Avalonia.Markup.Declarative).
- **Navigation:** Uses [Nxa.Avalonia.Router](https://github.com/nxa-lab/nxa-avalonia-router).
- **State management:** Uses [Nxa.Avalonia.Provider](https://github.com/nxa-lab/nxa-avalonia-provider).
- **Central package management:** Shared dependency versions through `Directory.Packages.props`.

## Installation

Install the template using the .NET CLI:

```bash
dotnet new install Nxa.Avalonia.Modern
```

## Create a project

```bash
dotnet new nxa-avalonia-xplat -n MyApp
```

Navigate to the generated directory:

```bash
cd MyApp
```

Restore dependencies:

```bash
dotnet restore
```

## Project structure

```text
MyApp/
├── MyApp/                 # Shared application code
├── MyApp.Desktop/         # Desktop application
├── MyApp.Browser/         # Browser application
├── MyApp.Android/         # Android application
├── MyApp.iOS/             # iOS application
├── Directory.Packages.props
└── MyApp.sln
```

## Requirements

- .NET 10 SDK
- Platform-specific workloads and tooling for the targets you want to build.

## License

MIT