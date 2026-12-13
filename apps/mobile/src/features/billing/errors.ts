import { toUserMessage } from "@academy-platform/domain";

import { ProblemError } from "@/shared/api/problem-error";

/** What a form says when saving fails: the first field message, or the one of the error code (6.5). */
export function saveErrorText(failure: unknown): string {
  if (!(failure instanceof ProblemError)) return "No pudimos conectarnos. Revisa tu conexión e intenta de nuevo.";
  return Object.values(failure.problem?.errors ?? {})[0]?.[0] ?? toUserMessage(failure.problem);
}
