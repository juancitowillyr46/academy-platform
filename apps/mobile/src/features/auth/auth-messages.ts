import type { AuthError } from "@supabase/supabase-js";

// Spanish messages for Supabase Auth errors; the API's own codes live in packages/domain.
const messages: Record<string, string> = {
  invalid_credentials: "El correo o la contraseña no coinciden.",
  email_not_confirmed: "Confirma tu correo antes de entrar. Revisa tu bandeja de entrada.",
  user_banned: "Tu cuenta está bloqueada. Habla con el administrador(a) principal de tu academia.",
  over_request_rate_limit: "Hiciste muchos intentos. Espera unos minutos y vuelve a intentarlo.",
};

export const offlineMessage = "No pudimos conectarnos. Revisa tu internet y vuelve a intentarlo.";
const fallbackMessage = "No pudimos iniciar sesión. Vuelve a intentarlo.";

export function authErrorMessage(error: AuthError): string {
  if (error.code && messages[error.code]) return messages[error.code];
  // supabase-js reports a network failure as a retryable error without an HTTP status.
  if (error.name === "AuthRetryableFetchError") return offlineMessage;
  return fallbackMessage;
}
