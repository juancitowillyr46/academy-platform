import type { components } from "@academy-platform/api-client";

import { errorMessages } from "./messages";

/** Problem Details body the API sends (RFC 9457 with code, traceId and errors). */
export type ApiProblem = components["schemas"]["ApiProblem"];

const GENERIC_MESSAGE = "Algo salió mal. Si se repite, comparte este código con soporte:";

/** Spanish message for the user. INTERNAL_ERROR and unknown codes give the trace id for support. */
export function toUserMessage(problem: Partial<ApiProblem> | null | undefined): string {
  const message = problem?.code ? errorMessages[problem.code] : undefined;
  if (message) return message;
  return problem?.traceId ? `${GENERIC_MESSAGE} ${problem.traceId}` : "Algo salió mal. Intenta de nuevo.";
}

/** First message of each validation error, keyed by field path (`player.firstName`). */
export function fieldErrors(problem: Partial<ApiProblem> | null | undefined): Record<string, string> {
  const result: Record<string, string> = {};
  for (const [field, messages] of Object.entries(problem?.errors ?? {})) {
    if (messages[0]) result[field] = messages[0];
  }
  return result;
}
