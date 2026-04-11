# Roadmap

## Version 1.0 (Current)

**Released** &mdash; March 2026

- Core hex editor with memory-mapped file access
- Boyer-Moore-Horspool AOB pattern search with wildcard masks
- IOCP-based named pipe server for frontend-backend IPC
- WPF frontend with MVVM architecture and dark theme
- 48 C# unit tests + C++ test suite
- Error handling with 8 error codes mapped across all layers
- Apache 2.0 license

---

## Version 1.1 (Q2 2026)

**Focus: Performance and Stability**

- [ ] Parallel pattern search across multiple cores
- [ ] Cache-aware memory mapping to reduce page faults
- [ ] Prefetch optimization for sequential file access
- [ ] Recent files menu
- [ ] Search history
- [ ] Export search results to CSV/JSON
- [ ] Keyboard shortcuts
- [ ] Graceful handling of corrupted files and memory pressure

## Version 1.2 (Q3 2026)

**Focus: Linux Support**

- [ ] GTK+ frontend for Linux
- [ ] CMake + GCC/Clang build configuration
- [ ] Cross-platform CI on GitHub Actions
- [ ] Feature parity with Windows version
- **Platforms:** Ubuntu 20.04+, Fedora 35+, Debian 11+

## Version 1.3 (Q4 2026)

**Focus: macOS Support**

- [ ] Cocoa frontend for macOS
- [ ] Apple Silicon (ARM64) native build
- [ ] Homebrew formula and DMG packaging
- **Platforms:** macOS 11+

---

## Version 2.0 (2027)

**Focus: Advanced Features**

- [ ] GPU-accelerated pattern search (CUDA + OpenCL fallback)
- [ ] Cloud storage integration (S3, Azure Blob, GCS)
- [ ] Plugin SDK for custom search modules
- [ ] Instruction disassembler (x86-64)
- [ ] String extraction and filtering
- [ ] PE / ELF binary format parsers

---

## Release Schedule

| Version | Target | Type |
|---------|--------|------|
| 1.0 | March 2026 | Stable |
| 1.1 | June 2026 | Feature |
| 1.2 | September 2026 | Feature |
| 1.3 | December 2026 | Feature |
| 2.0 | 2027 | Major |

## Known Limitations (1.0)

| Limitation | Workaround |
|---|---|
| Single-threaded pattern search | Search smaller regions |
| Windows-only | WSL2 for Linux workflows |
| No export functionality | Copy-paste from hex view |

## Suggesting Features

- Open a [GitHub Issue](https://github.com/RasyaAndrean/Binary-Data-Engine/issues) with the `feature request` label
- Start a [GitHub Discussion](https://github.com/RasyaAndrean/Binary-Data-Engine/discussions)
