import { toUserMessage, type ApiProblem } from "@academy-platform/domain";

import { createApiClient } from "@/shared/api/client";
import { applyFieldErrors } from "@/shared/errors/apply-field-errors";

const problem = (code: string, errors?: Record<string, string[]>): ApiProblem => ({
  type: "https://academy-platform/errors/x",
  title: "Error",
  status: 409,
  detail: "Detalle",
  instance: "/api/v1/tenants/t/players",
  code,
  traceId: "00-trace-01",
  errors: errors ?? null,
});

describe("error handling", () => {
  it("translates a known code and shows the trace id for an unknown one", () => {
    expect(toUserMessage(problem("DOCUMENT_ALREADY_EXISTS"))).toBe("Ya existe una persona con ese documento.");
    expect(toUserMessage(problem("SOMETHING_NEW"))).toBe(
      "Algo salió mal. Si se repite, comparte este código con soporte: 00-trace-01",
    );
  });

  it("assigns validation errors to the form fields", () => {
    const setError = jest.fn();

    applyFieldErrors(problem("VALIDATION_ERROR", { "player.firstName": ["Primero", "Segundo"] }), setError);

    expect(setError).toHaveBeenCalledWith("player.firstName", { type: "server", message: "Primero" });
  });

  it("calls the registered sign-out on a 401", async () => {
    globalThis.fetch = jest.fn().mockResolvedValue(
      new Response(JSON.stringify(problem("UNAUTHENTICATED")), {
        status: 401,
        headers: { "Content-Type": "application/problem+json" },
      }),
    ) as unknown as typeof fetch;
    const onUnauthorized = jest.fn();
    const api = createApiClient({
      baseUrl: "https://api.test",
      getToken: () => "expired-token",
      getTenantId: () => "0190a1b2-c3d4-7e5f-8a9b-0c1d2e3f4a5b",
      onUnauthorized,
    });

    await api.GET("/api/v1/me/tenants");

    expect(onUnauthorized).toHaveBeenCalledTimes(1);
  });
});
