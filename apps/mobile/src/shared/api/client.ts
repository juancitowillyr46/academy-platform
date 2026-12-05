import { createClient, type Client, type paths } from "@academy-platform/api-client";

/** Removes `tenantId` from the path parameters: the client fills it with the active academy. */
type WithoutTenantId<Operation> = Operation extends { parameters: { path: infer PathParams } }
  ? Omit<Operation, "parameters"> & {
      parameters: Omit<Operation["parameters"], "path"> &
        // Like the generated types, a route with no other path parameter gets `path?: never`.
        (keyof Omit<PathParams, "tenantId"> extends never ? { path?: never } : { path: Omit<PathParams, "tenantId"> });
    }
  : Operation;

export type TenantScopedPaths = {
  [Path in keyof paths]: { [Method in keyof paths[Path]]: WithoutTenantId<paths[Path][Method]> };
};

export type ApiClient = Client<TenantScopedPaths>;

export interface ApiClientOptions {
  baseUrl: string;
  /** Access token of the current session (HU-10.03). */
  getToken: () => Promise<string | null> | string | null;
  /** Active academy (HU-10.05). */
  getTenantId: () => string | null;
  /** Sign-out on a 401 (HU-10.04); HU-10.03 passes the real one, which also goes to the login. */
  onUnauthorized?: () => void;
}

const METHODS = ["GET", "POST", "PUT", "PATCH", "DELETE"] as const;

export function createApiClient({ baseUrl, getToken, getTenantId, onUnauthorized }: ApiClientOptions): ApiClient {
  const client = createClient<paths>({ baseUrl });

  client.use({
    async onRequest({ request, schemaPath }) {
      // A request without a session or without its academy is never sent half-built.
      const token = await getToken();
      if (!token) throw new Error(`No session token for ${schemaPath}.`);
      if (schemaPath.includes("{tenantId}") && !getTenantId()) {
        throw new Error(`No active academy for ${schemaPath}.`);
      }
      request.headers.set("Authorization", `Bearer ${token}`);
      return request;
    },
    onResponse({ response }) {
      if (response.status === 401) onUnauthorized?.();
    },
  });

  // The tenant comes only from the route (B1): every call gets the active academy as `tenantId`.
  // openapi-fetch ignores path parameters that the route does not have.
  const scoped = { ...client } as Record<string, unknown>;
  for (const method of METHODS) {
    const call = client[method] as (path: string, init?: { params?: { path?: object } }) => unknown;
    scoped[method] = (path: string, init: { params?: { path?: object } } = {}) =>
      call(path, {
        ...init,
        params: { ...init.params, path: { ...init.params?.path, tenantId: getTenantId() ?? undefined } },
      });
  }
  return scoped as unknown as ApiClient;
}
