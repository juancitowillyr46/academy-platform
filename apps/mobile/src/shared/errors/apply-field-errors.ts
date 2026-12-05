import { fieldErrors, type ApiProblem } from "@academy-platform/domain";
import type { FieldValues, Path, UseFormSetError } from "react-hook-form";

/** Marks each field of a VALIDATION_ERROR on the form; the API keys (`player.firstName`) are the field names. */
export function applyFieldErrors<T extends FieldValues>(
  problem: Partial<ApiProblem> | null | undefined,
  setError: UseFormSetError<T>,
): void {
  for (const [field, message] of Object.entries(fieldErrors(problem))) {
    setError(field as Path<T>, { type: "server", message });
  }
}
