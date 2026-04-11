# Security Policy

## Supported Versions

| Version | Supported |
|---------|-----------|
| 1.0.x | Yes |
| < 1.0 | No |

## Reporting a Vulnerability

**Do not report security vulnerabilities through public GitHub issues.**

Instead, please open a [private security advisory](https://github.com/RasyaAndrean/Binary-Data-Engine/security/advisories/new) on this repository. You should receive a response within 48 hours.

### What to Include

- A clear description of the vulnerability
- Steps to reproduce the issue
- Potential impact
- Suggested fixes (optional)

### Our Commitment

- We will acknowledge receipt within 48 hours
- We will provide a detailed response within 7 days
- We will credit you (if desired) once the fix is released

## Security Considerations

### Memory Safety

- All C++ code follows RAII principles
- Memory mapping uses Windows API with proper cleanup
- Bounds checking is implemented for array operations

### IPC Security

- JSON message framing with size limits (4096 bytes)
- Command validation on both client and server sides
- Error code propagation without exposing internal state
- No execution of arbitrary code through IPC

### File Access

- Files are accessed read-only where possible
- File paths are validated before operations
- No execution of files or scripts from user input

## Security Best Practices for Contributors

1. All changes require review before merging
2. Security-related changes must include tests
3. Never commit API keys, passwords, or secrets
4. Always validate and sanitize user inputs
