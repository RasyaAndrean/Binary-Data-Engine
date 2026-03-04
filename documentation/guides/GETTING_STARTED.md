# Getting Started Guide

Welcome to BinaryDataEngine! This guide will help you get up and running with your first binary file analysis project.

## Table of Contents

- [What is BinaryDataEngine?](#what-is-binarydataengine)
- [Installation](#installation)
- [Your First Analysis](#your-first-analysis)
- [Understanding the Interface](#understanding-the-interface)
- [Basic Operations](#basic-operations)
- [Next Steps](#next-steps)

## What is BinaryDataEngine?

BinaryDataEngine is a powerful tool for analyzing large binary files in real-time. It combines:

- **High-performance C++ backend** for fast file processing
- **Modern WPF interface** for intuitive file exploration
- **Advanced pattern search** with SIMD acceleration
- **Real-time hex editing** with professional features

### Key Features

- **Zero-copy memory mapping** for efficient handling of large files
- **Array-of-Bytes (AOB) search** with wildcard support
- **Hex editor** with line numbers and ASCII preview
- **File tree browser** for easy navigation
- **Error handling** with user-friendly messages

## Installation

### System Requirements

- **Operating System**: Windows 10 or later (64-bit)
- **Memory**: 4GB RAM minimum, 8GB recommended
- **Storage**: 100MB free space for installation

### Download and Install

1. **Download** the latest release from GitHub Releases
2. **Extract** the ZIP file to your desired location
3. **Run** `BinaryDataEngine.WPF.exe` to start the application

No additional installation is required - BinaryDataEngine is a portable application.

### Verify Installation

After starting the application, you should see:

- A three-panel interface (files, hex view, search)
- A dark theme with professional appearance
- Responsive controls and menus

## Your First Analysis

Let's analyze a simple binary file to get familiar with the interface.

### Step 1: Open a File

1. **Click** the "Open File" button in the toolbar
2. **Navigate** to a binary file on your system
3. **Select** the file and click "Open"

For this tutorial, you can use any binary file such as:
- Executable files (.exe, .dll)
- Image files (.jpg, .png)
- Document files (.pdf, .docx)
- Or create a test file with random data

### Step 2: Explore the File

Once opened, you'll see:

- **File Tree** (left panel): Shows the file structure
- **Hex View** (center): Displays file contents in hexadecimal
- **Search Panel** (right): For pattern searching

### Step 3: Navigate the Hex View

- **Scroll** through the file using the scrollbar
- **Click** on any byte to select it
- **Use arrow keys** for precise navigation
- **Notice** the line numbers and ASCII representation

### Step 4: Perform a Simple Search

1. **Enter** a hex pattern in the search box (e.g., `48 8B`)
2. **Click** "Search" or press Enter
3. **View results** in the results list
4. **Click** on a result to jump to that location

## Understanding the Interface

### Main Window Layout

```
┌─────────────────────────────────────────────────┐
│ Toolbar: [Open File] [Search] [Settings] [Help] │
├─────────────────────────────────────────────────┤
│ File Tree          │ Hex Editor          │ Search Panel │
│                    │                     │              │
│ ┌────────────────┐ │ ┌─────────────────┐ │ ┌──────────┐ │
│ │ 📁 Directory   │ │ │ 0000: 48 8B 00 │ │ │ Pattern:  │ │
│ │   ├── 📄 file1 │ │ │ 0010: 00 00 00 │ │ │ [_______] │ │
│ │   └── 📄 file2 │ │ │ 0020: FF FF FF │ │ │ Mask:     │ │
│ └────────────────┘ │ └─────────────────┘ │ │ [_______] │ │
├────────────────────┼─────────────────────┼────────────┤
│ Status Bar: Ready  │ Offset: 0x0000      │ Results: 0  │
└─────────────────────────────────────────────────┘
```

### Toolbar Buttons

- **Open File**: Browse and select files for analysis
- **Search**: Execute pattern search (also available in search panel)
- **Settings**: Configure application preferences
- **Help**: Access documentation and tutorials

### Panels Explained

#### File Tree Panel

- **Hierarchical view** of directories and files
- **Lazy loading** for large directory structures
- **Context menu** for file operations
- **Drag and drop** support for opening files

#### Hex Editor Panel

- **Hexadecimal display** of file contents
- **ASCII representation** alongside hex values
- **Line numbers** for easy reference
- **Selection highlighting** for search results
- **Offset display** in status bar

#### Search Panel

- **Pattern input** in hexadecimal format
- **Mask support** for wildcards (use ?? for any byte)
- **Search results** with offset and preview
- **Result navigation** (previous/next buttons)

## Basic Operations

### Opening Files

#### Method 1: Toolbar Button

1. Click the "Open File" button
2. Navigate to your file
3. Click "Open"

#### Method 2: Drag and Drop

1. Locate your file in Windows Explorer
2. Drag the file onto the application window
3. Drop it to open

#### Method 3: Recent Files

1. Click the "Open File" dropdown
2. Select from recently opened files

### Hex Navigation

#### Basic Navigation

- **Mouse**: Click and drag to select bytes
- **Keyboard**: Arrow keys for precise movement
- **Scrollbar**: Quick navigation through large files

#### Advanced Navigation

- **Go to Offset**: Right-click → "Go to Offset"
- **Find Next**: F3 after performing a search
- **Bookmark**: Right-click → "Add Bookmark"

### Pattern Searching

#### Simple Search

1. Enter hex bytes: `48 8B 00`
2. Click "Search"
3. Review results in the list

#### Wildcard Search

1. Enter pattern: `48 8B ?? ??`
2. Enter mask: `FF FF 00 00`
3. Click "Search"
4. Results show matches where ?? bytes can be anything

#### Search Tips

- **Spaces are optional**: `488B00` works the same as `48 8B 00`
- **Case insensitive**: `48` or `48` both work
- **Maximum pattern length**: 256 bytes
- **Search timeout**: 30 seconds for large files

### Working with Results

#### Viewing Results

- **Click** on any result to jump to that location
- **Double-click** to center the view on the match
- **Right-click** for additional options

#### Exporting Results

1. Right-click on results list
2. Select "Export Results"
3. Choose format (CSV, JSON, or Text)
4. Save to desired location

## Common Tasks

### Analyzing an Executable

1. **Open** the .exe file
2. **Search** for common patterns:
   - `MZ` (DOS header)
   - `PE` (PE header)
   - Function prologues: `55 8B EC` (x86) or `48 8B` (x64)

### Finding Text in Binary Files

1. **Convert** text to hex (e.g., "Hello" → `48 65 6C 6C 6F`)
2. **Search** for the hex pattern
3. **Use wildcards** for case-insensitive search

### Comparing File Sections

1. **Open** first file and note offsets of interest
2. **Open** second file
3. **Search** for patterns from the first file
4. **Compare** offsets and surrounding data

## Troubleshooting

### Common Issues

#### File Won't Open

**Problem**: "Access denied" or "File not found"
**Solution**:
- Check file permissions
- Ensure file is not locked by another program
- Try running as administrator

#### Search Returns No Results

**Problem**: Pattern search finds nothing
**Solutions**:
- Verify pattern format (hex bytes only)
- Check for typos in hex values
- Try shorter patterns first
- Ensure file is properly loaded

#### Application is Slow

**Problem**: UI becomes unresponsive during large file operations
**Solutions**:
- Close other applications to free memory
- Work with smaller file segments
- Use search instead of scrolling through large files
- Check system resources (Task Manager)

#### Hex Display Issues

**Problem**: Garbled or incorrect hex display
**Solutions**:
- Verify file encoding (BinaryDataEngine works with any binary data)
- Check for file corruption
- Try reopening the file

### Getting Help

- **Documentation**: Check the [full documentation](../../documentation/)
- **GitHub Issues**: Search existing issues or create new ones
- **Community**: Join discussions for tips and tricks

## Advanced Features

### Keyboard Shortcuts

- `Ctrl+O`: Open file
- `Ctrl+F`: Focus search box
- `F3`: Find next result
- `Ctrl+G`: Go to offset
- `Ctrl+S`: Save current view
- `F1`: Open help

### Configuration Options

Access via Settings menu:

- **Theme**: Light or dark mode
- **Font**: Monospace font selection
- **Display**: Bytes per line, address format
- **Search**: Timeout settings, result limits

### Export Options

- **Hex Dump**: Export visible area as text
- **Binary Data**: Extract selected regions
- **Search Results**: Export all matches with context

## Next Steps

Now that you know the basics, explore these advanced topics:

### Learning Resources

- **[API Documentation](../../api/API.md)**: Technical details for developers
- **[Architecture Guide](../../architecture/ARCHITECTURE.md)**: System design overview
- **[Performance Guide](PERFORMANCE.md)**: Optimization techniques

### Advanced Tutorials

- **Reverse Engineering**: Analyzing compiled binaries
- **Data Recovery**: Finding deleted or corrupted data
- **Pattern Analysis**: Creating complex search patterns
- **Automation**: Scripting repetitive analysis tasks

### Community and Support

- **GitHub Repository**: Star and watch for updates
- **Issue Tracker**: Report bugs or request features
- **Discussions**: Ask questions and share ideas

---

**Congratulations!** You've completed the getting started guide. BinaryDataEngine is now ready for your binary analysis projects. Happy exploring! 🔍