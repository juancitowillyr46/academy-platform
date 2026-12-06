import type { ApiProblem } from "@academy-platform/domain";

/** An API error with its Problem Details, so screens show the Spanish message of `packages/domain`. */
export class ProblemError extends Error {
  constructor(readonly problem: Partial<ApiProblem> | null) {
    super(problem?.code ?? "REQUEST_FAILED");
  }
}

/** The Problem Details of a query or mutation error; `null` when there is none (no connection). */
export const problemOf = (error: unknown): Partial<ApiProblem> | null => (error instanceof ProblemError ? error.problem : null);
