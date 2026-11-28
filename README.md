# LocalDevBridge

Open-source infrastructure connecting ordinary AI chat interfaces to user-controlled local development environments. No AI API key, terminal setup, public IP, or commercial subscription to Bridge should be required for end users.

## Goals

- Official ChatGPT plugin (subject to review and plan availability), with a future Claude MCP adapter.
- A provider-independent Cloudflare relay; Windows desktop client initiates outbound connections.
- Local, explicit, single-use human approval of execution; the relay cannot grant it.
- Real OS/VM isolation: only an explicitly selected project snapshot is exposed. No host home directory, credentials, system files, admin privileges, or host shell.
- Review and explicitly apply changes back to the host project; never automatically overwrite the original.
- Future opt-in shared project context and conversation import where providers permit it.

## Status

Early development. Not published as a ChatGPT plugin and not ready for remote execution. Initial milestone is a local approval and policy prototype, followed by isolated execution, authenticated device pairing, relay transport, and an MCP adapter. No unrestricted command endpoint will be exposed.

## Planned layout

- `server/`: Cloudflare relay and provider adapters.
- `clients/windows/`: local approval UI and isolated executor.
- `docs/`: architecture, threat model, and test plan.

## Licensing

Apache-2.0 is the intended license; see LICENSE when added.
