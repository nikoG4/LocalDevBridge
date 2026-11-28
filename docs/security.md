# Security contract (P0)

Threats: stolen chat account, malicious model output, compromised relay, replay, project prompt injection, malicious build scripts, symlinks/junctions and guest escape.

The relay is untrusted for execution authorization. Only a local interactive user may approve an immutable request. Approval is one-time, expires, and is bound to the exact operation, project snapshot and arguments. The local policy independently validates those values before any launch. Reject expired or duplicate requests. Never accept a remote approval flag.

Host shell execution is forbidden. The intended Windows backend is a Windows Sandbox or dedicated VM with networking disabled by default, no clipboard/device redirection, no host credentials, and only an explicitly staged project snapshot mapped read-only. Build inside the guest copy. No writable host mapping; export and apply reviewed changes through a separately designed, validated import mechanism. Refuse to run if the isolation backend is unavailable. Windows Sandbox availability depends on Windows edition, virtualization and OS configuration.

P0 only launches a fixed, local diagnostic in a clean Windows Sandbox; it does not expose files or receive remote commands. Future project staging must reject reparse points and avoid leaking secrets. Guest output must be treated as untrusted data. No arbitrary shell endpoint, no auto-approval, no privileged operations, no silent fallback.

Before enabling remote operations: authenticated pairing, tenant isolation, request integrity, replay protection, size/time/resource limits, local approval audit, cancellation, sandbox escape tests, explicit network consent, and reviewed result export. Keep secrets out of logs. Plugin publication is subject to OpenAI review.
