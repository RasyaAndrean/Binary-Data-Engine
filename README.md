<div align="center">

<br>

<h1>Binary Data Engine</h1>

<p><strong>High-performance binary file analysis and pattern search engine</strong></p>

<p>
  <a href="https://github.com/RasyaAndrean/Binary-Data-Engine/actions/workflows/ci.yml"><img src="https://github.com/RasyaAndrean/Binary-Data-Engine/actions/workflows/ci.yml/badge.svg" alt="CI/CD"></a>
  <a href="https://opensource.org/licenses/Apache-2.0"><img src="https://img.shields.io/badge/License-Apache_2.0-blue.svg" alt="License"></a>
  <a href="https://dotnet.microsoft.com"><img src="https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet" alt=".NET 8"></a>
  <a href="https://isocpp.org"><img src="https://img.shields.io/badge/C%2B%2B-20-00599C?logo=cplusplus" alt="C++20"></a>
  <a href="https://github.com/RasyaAndrean/Binary-Data-Engine/releases"><img src="https://img.shields.io/badge/Platform-Windows_x64-0078D4?logo=windows" alt="Platform"></a>
</p>

<p>
  <a href="#getting-started">Getting Started</a> &middot;
  <a href="documentation/architecture/ARCHITECTURE.md">Architecture</a> &middot;
  <a href="documentation/api/API.md">API Reference</a> &middot;
  <a href="CONTRIBUTING.md">Contributing</a> &middot;
  <a href="ROADMAP.md">Roadmap</a>
</p>

<br>

</div>

---

## About

Binary Data Engine is a desktop application for inspecting and searching binary files. It combines a **C++20 native backend** for raw speed with a **.NET 8 WPF frontend** for a modern editing experience.

**Key capabilities:**

- **Zero-copy memory mapping** &mdash; opens files of any size without loading them entirely into RAM
- **Array-of-Bytes (AOB) pattern search** &mdash; Boyer-Moore-Horspool algorithm with wildcard mask support
- **IOCP pipe server** &mdash; async named-pipe IPC between the frontend and backend
- **Three-panel interface** &mdash; file tree, hex editor, and search panel in one window

## Getting Started

### Prerequisites

| Requirement | Version |
|---|---|
| Windows | 10 or later (x64) |
| .NET SDK | 8.0+ |
| Visual Studio / MSVC Build Tools | 2022+ |
| CMake | 3.28+ |

### Build

```bash
git clone https://github.com/RasyaAndrean/Binary-Data-Engine.git
cd Binary-Data-Engine

# Frontend (C# WPF)
dotnet build Frontend/BinaryDataEngine.WPF/BinaryDataEngine.WPF.csproj -c Release

# Backend (C++ DLL)
cd Backend/DataEngine.DLL
cmake -B build -DCMAKE_BUILD_TYPE=Release
cmake --build build --config Release
```

### Run

```bash
# Copy DataEngine.dll from Backend/DataEngine.DLL/build/Release/ into the frontend output directory, then:
Frontend\BinaryDataEngine.WPF\bin\x64\Release\net8.0-windows\BinaryDataEngine.WPF.exe
```

### Test

```bash
# C# unit tests (48 tests)
dotnet test Frontend/BinaryDataEngine.WPF.Tests/BinaryDataEngine.WPF.Tests.csproj

# C++ unit tests
cd Backend/DataEngine.Test
cmake -B build && cmake --build build --config Release
cd build && ctest --output-on-failure -C Release
```

## Architecture

```
                    ┌──────────────────────────────────────────┐
                    │      BinaryDataEngine.WPF  (.NET 8)      │
                    │               MVVM  Pattern               │
                    │                                          │
                    │  MainViewModel ─┬─ HexEditorViewModel    │
                    │                 ├─ SearchViewModel        │
                    │                 └─ FileSystemService      │
                    └──────────┬───────────────────────────────┘
                               │  Named Pipe (JSON)
                               ▼
                    ┌──────────────────────────────────────────┐
                    │      DataEngine.dll  (C++20)              │
                    │                                          │
                    │  MemoryMap ── AOBSearch ── SharedMemory   │
                    │         PipeServer  ── ErrorHandler       │
                    └──────────────────────────────────────────┘
```

The frontend communicates with the native backend over a **named pipe** using a JSON request/response protocol. The backend performs all heavy work &mdash; file I/O, pattern matching, and memory management &mdash; while the frontend handles rendering and user interaction.

See [Architecture Documentation](documentation/architecture/ARCHITECTURE.md) for the full design.

## Project Structure

```
Binary-Data-Engine/
├── Frontend/
│   ├── BinaryDataEngine.WPF/            # WPF application (.NET 8)
│   │   ├── Views/                        #   XAML views
│   │   ├── ViewModels/                   #   MVVM view models
│   │   ├── Models/                       #   DTOs (PipeRequest, PipeResponse, etc.)
│   │   ├── Services/                     #   PipeClient, FileSystem, MemoryMap, Interop
│   │   ├── Exceptions/                   #   DataEngineException hierarchy + ErrorMapper
│   │   ├── Controls/                     #   HexEditor custom controls
│   │   ├── Themes/                       #   Dark theme resources
│   │   └── Tests/                        #   48 xUnit tests
│   └── BinaryDataEngine.WPF.Tests/       # Test runner project
│
├── Backend/
│   ├── DataEngine.DLL/                   # C++20 shared library
│   │   ├── exports/                      #   Public C API header
│   │   └── src/                          #   Memory map, AOB search, pipe server, shared memory
│   └── DataEngine.Test/                  # C++ unit tests
│
├── documentation/                        # Guides, API reference, architecture docs
├── .github/workflows/                    # CI/CD (build, test, release)
└── Uranus.sln                            # Visual Studio solution
```

## IPC Protocol

The frontend and backend communicate via the `\\.\pipe\DataEnginePipe` named pipe. Messages are newline-delimited JSON.

**Request:**
```json
{
  "command_id": 1,
  "command": "AOB_SEARCH",
  "file_path": "C:\\data.bin",
  "pattern": "48 8B 44",
  "mask": "FF FF FF"
}
```

**Response:**
```json
{
  "command_id": 1,
  "command": "AOB_SEARCH",
  "error_code": 0,
  "offset": 4660,
  "size": 3
}
```

See [IPC Protocol](documentation/api/IPC_PROTOCOL.md) for the full specification.

## Error Codes

| Code | Name | C# Exception | Description |
|------|------|-------------|-------------|
| `0x00000000` | Success | &mdash; | Operation completed successfully |
| `0x80000001` | InvalidFile | `DataEngineFileException` | Invalid file handle or operation |
| `0x80000002` | FileNotFound | `DataEngineFileException` | File not found |
| `0x80000003` | PermissionDenied | `DataEngineFileException` | Access denied |
| `0x80000004` | PatternNotFound | `DataEnginePatternException` | Pattern not found in data |
| `0x80000005` | InvalidPattern | `DataEnginePatternException` | Invalid pattern format |
| `0x80000006` | PipeError | `DataEnginePipeException` | Pipe communication error |
| `0x80000007` | MemoryError | `DataEngineException` | Memory allocation failed |
| `0x80000009` | UnknownError | `DataEngineException` | Unknown error |

## Documentation

| Document | Description |
|---|---|
| [Architecture](documentation/architecture/ARCHITECTURE.md) | System design and component interaction |
| [API Reference](documentation/api/API.md) | C++ and C# API specifications |
| [IPC Protocol](documentation/api/IPC_PROTOCOL.md) | Named pipe JSON protocol |
| [Error Handling](documentation/guides/ERROR_HANDLING.md) | Error codes, exceptions, recovery |
| [Getting Started](documentation/guides/GETTING_STARTED.md) | First-time user tutorial |
| [Development Setup](documentation/development/SETUP.md) | Build environment configuration |
| [Testing Guide](documentation/testing/TESTING.md) | Test strategy and execution |
| [Performance](documentation/guides/PERFORMANCE.md) | Optimization techniques |

## Contributing

Contributions are welcome. Please read [CONTRIBUTING.md](CONTRIBUTING.md) before submitting a pull request.

```
fork → branch → commit → push → pull request
```

## Roadmap

| Version | Target | Focus |
|---|---|---|
| **1.0** | March 2026 | Core engine, hex editor, pattern search |
| **1.1** | Q2 2026 | Performance optimization, stability |
| **1.2** | Q3 2026 | Linux support |
| **1.3** | Q4 2026 | macOS support |
| **2.0** | 2027 | GPU acceleration, plugin system |

See [ROADMAP.md](ROADMAP.md) for details.

## License

Licensed under the [Apache License 2.0](LICENSE).

---

<div align="center">
  <sub>Built by <a href="https://github.com/RasyaAndrean">RasyaAndrean</a></sub>
</div>
