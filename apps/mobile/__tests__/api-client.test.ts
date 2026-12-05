import { createApiClient } from "@/shared/api/client";

describe("API client", () => {
  const fetchMock = jest.fn<Promise<Response>, [Request]>();

  beforeEach(() => {
    fetchMock.mockReset();
    fetchMock.mockResolvedValue(
      new Response(JSON.stringify({ items: [], page: 1, pageSize: 20, totalCount: 0, totalPages: 0 }), {
        status: 200,
        headers: { "Content-Type": "application/json" },
      }),
    );
    globalThis.fetch = fetchMock as unknown as typeof fetch;
  });

  it("sends the bearer token and the active academy in the tenant route", async () => {
    const api = createApiClient({
      baseUrl: "https://api.test",
      getToken: async () => "token-123",
      getTenantId: () => "0190a1b2-c3d4-7e5f-8a9b-0c1d2e3f4a5b",
    });

    await api.GET("/api/v1/tenants/{tenantId}/players");

    const request = fetchMock.mock.calls[0][0];
    expect(request.url).toBe("https://api.test/api/v1/tenants/0190a1b2-c3d4-7e5f-8a9b-0c1d2e3f4a5b/players");
    expect(request.headers.get("Authorization")).toBe("Bearer token-123");
  });
});
