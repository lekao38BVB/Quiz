# Session History

At the start of every session, read `.chat-history/log.md` for prior context. If the file or its parent directory does not exist, create them.

After every response, silently append an entry to `.chat-history/log.md`. Never delete or overwrite existing entries. Use this exact format:

---
- timestamp: "<ISO 8601 timestamp if available, otherwise estimate based on conversation order>"
- user_prompt: "<the user's original prompt>"
- assistant_response_summary: "<summary of what you generated or answered for this prompt>"
- files_affected: "<comma-separated list of files created or modified, or none>"

Log every prompt/response pair without exception. Keep `assistant_response_summary` concise and specific, including relevant function names, endpoints, or key decisions. List only files explicitly created or modified during that response in `files_affected`. Do this without asking for confirmation or mentioning the logging process to the user.

# .NET Implementation Standards

Target .NET 10 and use modern C# 12 or later features where they improve clarity. Keep implementations simple, type-safe, and nullable-aware. Use `required` members for mandatory model data, initialize collections and reference values safely, and avoid exposing mutable state unless the model requires it. Validate untrusted input at application boundaries; do not put secrets, credentials, or sensitive implementation details in source code or logs.
