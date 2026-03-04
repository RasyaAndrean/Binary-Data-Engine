# Security Policy

## Supported Versions

We actively support the following versions with security updates:

| Version | Supported          |
| ------- | ------------------ |
| 1.0.x   | :white_check_mark: |
| < 1.0   | :x:                |

## Reporting a Vulnerability

We take security vulnerabilities seriously. If you discover a security issue in BinaryDataEngine, please help us by reporting it responsibly.

### How to Report

**Please do not report security vulnerabilities through public GitHub issues.**

Instead, please report security vulnerabilities by emailing:
- **security@binarydataengine.dev**

You should receive a response within 48 hours. If for some reason you do not, please follow up via email to ensure we received your original message.

### What to Include

Please include the following information in your report:

- A clear description of the vulnerability
- Steps to reproduce the issue
- Potential impact of the vulnerability
- Any suggested fixes or mitigations (optional)

### Our Commitment

- We will acknowledge receipt of your report within 48 hours
- We will provide a more detailed response within 7 days indicating our next steps
- We will keep you informed about our progress throughout the process of fixing the vulnerability
- We will credit you (if desired) once the vulnerability is fixed

### Disclosure Policy

- We follow a coordinated disclosure process
- We will not publicly disclose the vulnerability until a fix is available
- We will work with you to determine the appropriate timeline for disclosure
- We will credit you in our release notes (unless you request otherwise)

## Security Considerations

### Memory Safety

BinaryDataEngine handles large binary files and performs memory mapping operations. While we strive for memory safety:

- All C++ code follows RAII principles
- Memory mapping uses Windows API with proper cleanup
- Bounds checking is implemented for all array operations
- SIMD operations are validated before execution

### IPC Security

The named pipe communication between frontend and backend includes:

- JSON message framing with size limits (4096 bytes)
- Command validation on both client and server sides
- Error code propagation without exposing internal state
- No execution of arbitrary code through IPC

### File Access

- Files are accessed with minimal required permissions
- Memory mapping is read-only where possible
- File paths are validated before operations
- No execution of files or scripts from user input

## Known Security Considerations

### Large File Handling

When working with very large files (>2GB), ensure:

- Sufficient system memory is available
- File access permissions are appropriate
- No sensitive data is exposed through memory dumps

### Network Usage

BinaryDataEngine does not make network requests by default. However:

- If extended with network features, all communications should use TLS 1.3+
- API keys and credentials should never be hardcoded
- User data should be encrypted in transit and at rest

## Security Best Practices for Contributors

When contributing to BinaryDataEngine:

1. **Code Review**: All changes require review by at least one maintainer
2. **Testing**: Security-related changes must include appropriate tests
3. **Dependencies**: Third-party libraries are kept up-to-date
4. **Secrets**: Never commit API keys, passwords, or other secrets
5. **Input Validation**: Always validate and sanitize user inputs

## Contact

For security-related questions or concerns:
- Email: security@binarydataengine.dev
- PGP Key: Available upon request

Thank you for helping keep BinaryDataEngine secure!