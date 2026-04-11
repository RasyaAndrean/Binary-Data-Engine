# API Reference

## C++ Backend API

The backend is a native DLL (`DataEngine.dll`) exporting a C API. All string parameters use `wchar_t*` (UTF-16). Functions return `DWORD` error codes where `0` means success.

### Exported Functions

#### MapFileToMemory

```cpp
DWORD MapFileToMemory(
    const wchar_t* filePath,    // Path to file
    HANDLE* outHandle,          // Receives file mapping handle
    BYTE** outPtr,              // Receives pointer to mapped data
    size_t* outSize);           // Receives file size in bytes
```

Opens a file and creates a read-only memory mapping. Returns `0` on success or an error code.

#### ReleaseMemoryMap

```cpp
DWORD ReleaseMemoryMap(HANDLE handle, BYTE* ptr);
```

Releases a memory mapping previously created by `MapFileToMemory`.

#### SearchAOBPattern

```cpp
INT64 SearchAOBPattern(
    const BYTE* data,           // Data buffer to search
    size_t dataSize,            // Size of data buffer
    const BYTE* pattern,        // Pattern bytes to find
    const BYTE* mask,           // Mask (0x00 = wildcard, non-zero = must match)
    size_t patternSize);        // Length of pattern and mask
```

Searches for an array-of-bytes pattern using the Boyer-Moore-Horspool algorithm. Returns the byte offset of the first match, or `-1` if not found.

#### CreateSharedMemory

```cpp
HANDLE CreateSharedMemory(const wchar_t* name, size_t size);
```

Creates a named shared memory region. Returns a handle, or `nullptr` on failure.

#### MapSharedMemory

```cpp
BYTE* MapSharedMemory(const wchar_t* name, size_t* outSize);
```

Maps an existing shared memory region by name. Returns a pointer to the data, or `nullptr` on failure.

#### ReleaseSharedMemory

```cpp
DWORD ReleaseSharedMemory(HANDLE handle);
```

Releases a shared memory mapping.

### Error Codes

| Hex | Name | Description |
|-----|------|-------------|
| `0x00000000` | Success | Operation completed |
| `0x80000001` | InvalidFile | Invalid file handle or operation |
| `0x80000002` | FileNotFound | File not found |
| `0x80000003` | PermissionDenied | Access denied |
| `0x80000004` | PatternNotFound | Pattern not found in data |
| `0x80000005` | InvalidPattern | Invalid pattern format |
| `0x80000006` | PipeError | Pipe communication error |
| `0x80000007` | MemoryError | Memory allocation failed |
| `0x80000009` | UnknownError | Unknown error |

---

## C# Frontend API

### P/Invoke Bindings (`DataEngineInterop`)

```csharp
internal static class DataEngineInterop
{
    static extern IntPtr CreateSharedMemory(string name, UIntPtr size);
    static extern bool MapFileToMemory(string filePath, out IntPtr handle, out IntPtr ptr, out UIntPtr outSize);
    static extern long SearchAOBPattern(IntPtr data, UIntPtr dataSize, IntPtr pattern, IntPtr mask, UIntPtr patternSize);
    static extern void ReleaseMemoryMap(IntPtr handle, IntPtr ptr);
}
```

### PipeClientService

Async named pipe client for communicating with the backend.

```csharp
public class PipeClientService : IDisposable
{
    public PipeClientService(string pipeName);
    public async Task<bool> ConnectAsync(int timeoutMs = 1000);
    public async Task<PipeResponse> SendCommandAsync(PipeRequest request);
    public void Dispose();
}
```

- `ConnectAsync` returns `false` if the pipe server is not running.
- `SendCommandAsync` sends a JSON request and waits for the response. Throws `DataEnginePipeException` on communication failure and the appropriate exception type if the response contains an error code.

### ViewModels

#### MainViewModel

```csharp
public class MainViewModel : INotifyPropertyChanged
{
    public ObservableCollection<FileViewModel> FileTree { get; }
    public HexEditorViewModel HexEditorViewModel { get; }
    public SearchViewModel SearchViewModel { get; }
    public ICommand OpenFileCommand { get; }
    public ICommand ExpandFolderCommand { get; }
    public string PipeStatus { get; set; }
    public string Throughput { get; set; }
    public string MemoryUsage { get; set; }
}
```

#### HexEditorViewModel

```csharp
public class HexEditorViewModel : INotifyPropertyChanged
{
    public byte[] Data { get; set; }
    public byte[] RawData { get; }
    public string HexDump { get; }
    public string LineNumbers { get; }
    public long CurrentOffset { get; set; }
    public long SelectionStart { get; set; }
    public long SelectionEnd { get; set; }
    public ICommand JumpToOffsetCommand { get; }
    public ICommand SelectRangeCommand { get; }
    public void LoadFileData(byte[] data);
}
```

#### SearchViewModel

```csharp
public class SearchViewModel : INotifyPropertyChanged
{
    public string Pattern { get; set; }
    public ObservableCollection<SearchResult> Results { get; }
    public ICommand SearchCommand { get; }
}
```

### Models

#### PipeRequest

```csharp
public class PipeRequest
{
    public int CommandId { get; set; }
    public string? Command { get; set; }        // "AOB_SEARCH", "MAP_FILE_TO_MEMORY", etc.
    public string? FilePath { get; set; }
    public string? Pattern { get; set; }
    public string? Mask { get; set; }
    public long Offset { get; set; }
    public long Size { get; set; }
    public string? SharedMemoryName { get; set; }
}
```

#### PipeResponse

```csharp
public class PipeResponse
{
    public int CommandId { get; set; }
    public string? Command { get; set; }
    public int ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
    public object? Result { get; set; }
    public long Offset { get; set; }
    public long Size { get; set; }
    public bool IsSuccess { get; }
    public bool IsError { get; }
}
```

### Exception Hierarchy

```
DataEngineException (base)
├── DataEngineFileException       codes 0x80000001-0x80000003
├── DataEnginePatternException    codes 0x80000004-0x80000005
└── DataEnginePipeException       code  0x80000006
```

See [Error Handling](../guides/ERROR_HANDLING.md) for details.
