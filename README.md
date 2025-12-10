# AppSec POC Standard

Baseline to use against the various scanners.

## Endpoint Reference

| Endpoint | Method | Implementation Detail | Flaw Category |
|----------|--------|----------------------|---------------|
| `/Document/content` | GET | Takes a filename parameter and passes it directly to file system APIs. | Path Traversal |
| `/Document/search` | GET | Takes a title parameter and builds a database command string. | SQL Injection |
| *(Internal)* | - | Database connection setup in `SearchDocuments`. | Hardcoded Secret |
| `/Document/message` | GET | Takes text input and returns it as the response body. | Reflected XSS |
| `/Document/report` | GET | Takes a title and constructs an HTML string manually. | Reflected XSS |
| `/Document/transfer` | POST | Updates document ownership state based on form data. | CSRF |
| `/Document/proxy` | GET | Takes a URL parameter and initiates an HTTP request from the server. | SSRF |
