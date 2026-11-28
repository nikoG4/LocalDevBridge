// P0: a public, non-sensitive health endpoint only. All device and execution routes fail closed.
export default {
  async fetch(request) {
    const path = new URL(request.url).pathname;
    const headers = { "cache-control": "no-store", "x-content-type-options": "nosniff" };
    if (path === "/health" && request.method === "GET") {
      return Response.json({ service: "localdevbridge", version: "0.1.0-dev", remoteExecution: false }, { headers });
    }
    return Response.json({ error: "not_found" }, { status: 404, headers });
  }
};
