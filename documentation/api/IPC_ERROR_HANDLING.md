# IPC Error Handling

## Error Propagation

Errors flow from the C++ backend through the named pipe to the C# frontend:

1. **Backend** &mdash; A function returns an error code (e.g., `0x80000002`).
2. **Pipe response** &mdash; The server writes a JSON response with `error_code` and `error_message` fields.
3. **Frontend** &mdash; `PipeClientService.WaitForResponseAsync` calls `ErrorMapper.ThrowIfError`, which converts the code into the appropriate C# exception.

## Response Format

### Success

```json
{
  "command_id": 1,
  "command": "AOB_SEARCH",
  "error_code": 0,
  "error_message": null,
  "offset": 4660,
  "size": 3
}
```

### Error

```json
{
  "command_id": 1,
  "command": "AOB_SEARCH",
  "error_code": 2147483650,
  "error_message": "File not found",
  "offset": -1,
  "size": 0
}
```

`error_code` is the numeric value of the error (e.g., `0x80000002` = `2147483650`).

## Error Code Mapping

| Hex | Mapped Exception | Typical Cause |
|-----|-----------------|---------------|
| `0x80000001` | `DataEngineFileException` | Invalid file path or handle |
| `0x80000002` | `DataEngineFileException` | File does not exist |
| `0x80000003` | `DataEngineFileException` | Access denied |
| `0x80000004` | `DataEnginePatternException` | Pattern not found |
| `0x80000005` | `DataEnginePatternException` | Malformed pattern |
| `0x80000006` | `DataEnginePipeException` | Pipe broken or unavailable |
| `0x80000007` | `DataEngineException` | Out of memory |
| `0x80000009` | `DataEngineException` | Unknown failure |

## Timeout Handling

`WaitForResponseAsync` has a default 5-second timeout. If no matching response arrives, it throws `DataEnginePipeException` with the message "Response timeout".

## Recovery

- **Pipe errors** &mdash; The frontend can attempt to reconnect via `ConnectAsync`.
- **File errors** &mdash; Prompt the user to choose a different file.
- **Pattern errors** &mdash; Show a validation message and let the user correct the input.
- **Memory errors** &mdash; Suggest closing other applications or using a smaller file.
