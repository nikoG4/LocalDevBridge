# P0 development

Server: install Node.js 22+; in server run npm test (no dependencies needed for unit tests). For local Workers emulation run npm install and npm run dev. Do not deploy until desired; the health endpoint is the only enabled route.

Windows: install .NET 10 SDK, open clients/windows/LocalDevBridge/LocalDevBridge.csproj in Visual Studio or build with dotnet build. Windows Sandbox must already be supported and enabled. Run the app, create a local diagnostic, reject or approve it. Approval launches a fixed Windows guest diagnostic with networking and redirection disabled. There is no project mount, remote transport, or result export in P0. Guest availability and isolation settings must be verified on real Windows before use. No host fallback is permitted.

P1: test real guest isolation and build the safe snapshot pipeline; P2: authenticated relay/pairing; P3: MCP adapter and plugin review; P4: shared context.
