import test from "node:test";
import assert from "node:assert/strict";
import worker from "../src/index.js";

test("health reports remote execution disabled", async () => {
  const r = await worker.fetch(new Request("https://example.test/health"));
  assert.equal(r.status, 200);
  assert.equal((await r.json()).remoteExecution, false);
  assert.equal(r.headers.get("cache-control"), "no-store");
});
test("unimplemented routes fail closed", async () => {
  for (const path of ["/tasks", "/mcp", "/devices", "/execute", "/health"]) {
    const r = await worker.fetch(new Request("https://example.test" + path, { method: "POST" }));
    assert.equal(r.status, 404);
  }
});
