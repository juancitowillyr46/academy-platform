// Typed client for the API. The types in schema.d.ts are generated from apps/api/openapi/v1.json
// with `pnpm generate`; never edit them by hand.
export { default as createClient } from "openapi-fetch";
export type { Client, Middleware } from "openapi-fetch";
export type { components, operations, paths } from "./schema";
