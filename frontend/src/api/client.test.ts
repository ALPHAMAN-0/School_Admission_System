import { afterEach, describe, expect, it, vi } from "vitest";
import { json, mockApi, problem, STUDENT_ID } from "../test/mockApi";
import { api, REQUEST_TIMEOUT_MS } from "./client";
import { ApiError, toUserMessage } from "./errors";

describe("api client", () => {
  afterEach(() => {
    delete window.__APP_CONFIG__;
    vi.unstubAllEnvs();
    vi.useRealTimers();
  });

  /** fetch that never answers, but rejects with the abort reason like the real one. */
  const hangingFetch = () =>
    vi.fn(
      (_input: RequestInfo | URL, init?: RequestInit) =>
        new Promise<Response>((_resolve, reject) =>
          init?.signal?.addEventListener("abort", () => reject(init.signal?.reason as Error)),
        ),
    );

  it("calls a same-origin relative base URL such as /api (the Vercel build)", async () => {
    vi.stubEnv("VITE_API_BASE_URL", "/api/");
    const fetchMock = vi.fn().mockResolvedValue(new Response("[]", { status: 200 }));
    vi.stubGlobal("fetch", fetchMock);

    await expect(api.listClasses()).resolves.toEqual([]);
    await api.getHold("h 1").catch(() => undefined);

    expect(fetchMock.mock.calls[0]?.[0]).toBe("/api/classes");
    expect(fetchMock.mock.calls[1]?.[0]).toBe("/api/holds/h%201");
  });

  it("gives up on a server that never answers and shows the unreachable message", async () => {
    vi.useFakeTimers();
    vi.stubGlobal("fetch", hangingFetch());

    const pending = api.listClasses().catch((caught: unknown) => caught);
    await vi.advanceTimersByTimeAsync(REQUEST_TIMEOUT_MS);
    const error = await pending;

    expect((error as ApiError).code).toBe("NETWORK_ERROR");
    expect(toUserMessage(error)).toMatch(/সার্ভারের সাথে যোগাযোগ করা যাচ্ছে না/);
  });

  it("passes the caller's own cancellation through as an abort, not as an error message", async () => {
    vi.stubGlobal("fetch", hangingFetch());
    const controller = new AbortController();

    const pending = api.listClasses(controller.signal).catch((caught: unknown) => caught);
    controller.abort();
    const error = await pending;

    expect(error).not.toBeInstanceOf(ApiError);
    expect((error as Error).name).toBe("AbortError");
  });

  it("explains rate limiting in plain words", async () => {
    mockApi({ "POST /classes": () => problem(429, "TOO_MANY_REQUESTS") });

    const error = await api.createClass("Class 6", 10).catch((caught: unknown) => caught);

    expect(toUserMessage(error)).toMatch(/এক মিনিট অপেক্ষা করে/);
    expect(toUserMessage(new ApiError(429, "HTTP_429"))).toMatch(/এক মিনিট অপেক্ষা করে/);
  });

  it("turns an unreachable server into a friendly Bengali message", async () => {
    vi.stubGlobal("fetch", vi.fn().mockRejectedValue(new TypeError("Failed to fetch")));

    const error = await api.listClasses().catch((caught: unknown) => caught);

    expect(error).toBeInstanceOf(ApiError);
    expect((error as ApiError).code).toBe("NETWORK_ERROR");
    expect(toUserMessage(error)).toMatch(/সার্ভারের সাথে যোগাযোগ করা যাচ্ছে না/);
  });

  it("maps API error codes to plain-language messages", async () => {
    mockApi({ "POST /classes/c_1/holds": () => problem(409, "NO_SEATS_AVAILABLE") });

    const error = await api.applyForSeat("c_1", STUDENT_ID).catch((caught: unknown) => caught);

    expect((error as ApiError).status).toBe(409);
    expect((error as ApiError).code).toBe("NO_SEATS_AVAILABLE");
    expect(toUserMessage(error)).toBe("দুঃখিত, এই ক্লাসে এখন কোনো খালি আসন নেই।");
  });

  it("handles a non-JSON error page from a proxy", async () => {
    mockApi({ "GET /classes": () => new Response("<html>Bad Gateway</html>", { status: 502 }) });

    const error = await api.listClasses().catch((caught: unknown) => caught);

    expect((error as ApiError).code).toBe("HTTP_502");
    expect(toUserMessage(error)).toMatch(/সার্ভারে একটি সমস্যা হয়েছে/);
  });

  it("treats a 200 that is not the expected JSON (e.g. a wrong API_BASE_URL) as an error, not empty data", async () => {
    mockApi({ "GET /classes": () => new Response("<!doctype html><html></html>", { status: 200 }) });
    const htmlError = await api.listClasses().catch((caught: unknown) => caught);

    mockApi({ "GET /me/holds": () => json({ unexpected: true }) });
    const shapeError = await api.myHolds(STUDENT_ID).catch((caught: unknown) => caught);

    expect((htmlError as ApiError).code).toBe("BAD_RESPONSE");
    expect((shapeError as ApiError).code).toBe("BAD_RESPONSE");
    expect(toUserMessage(htmlError)).toMatch(/অপ্রত্যাশিত উত্তর/);
  });

  it("sends the student ID header and uses the runtime API URL", async () => {
    window.__APP_CONFIG__ = { apiBaseUrl: "http://api.example.test:9000/" };
    const server = mockApi({ "DELETE /holds/h_1": () => new Response(null, { status: 204 }) });

    await expect(api.cancelHold("h_1", STUDENT_ID)).resolves.toBeUndefined();

    const [call] = server.calls;
    expect(call?.url.origin).toBe("http://api.example.test:9000");
    expect(call?.headers.get("X-Student-Id")).toBe(STUDENT_ID);
  });

  it("parses successful JSON responses", async () => {
    mockApi({ "GET /me/holds": () => json([{ holdId: "h_1", classId: "c_1", status: "HELD", expiresAt: "2026-11-01T04:10:00Z" }]) });

    const holds = await api.myHolds(STUDENT_ID);

    expect(holds).toHaveLength(1);
    expect(holds[0]?.status).toBe("HELD");
  });
});
