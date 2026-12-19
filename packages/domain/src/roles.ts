// Gender-neutral role labels used across the app (HU-01.11, 6.5).
export const roleLabels: Record<string, string> = {
  OWNER: "Administrador(a) principal",
  ADMIN: "Administrador(a)",
  STAFF: "Staff",
  VIEWER: "Solo consulta",
};

/** Who sees and collects charges and payments: every role but VIEWER (HU-05.02). */
export const handlesMoney = (role: string | null | undefined) => role === "OWNER" || role === "ADMIN" || role === "STAFF";

/** Who reverses a payment (HU-05.04). */
export const reversesPayments = (role: string | null | undefined) => role === "OWNER" || role === "ADMIN";

/** Who sees the month's collection (HU-05.07): the API refuses it to the rest. */
export const seesCollections = (role: string | null | undefined) => role === "OWNER" || role === "ADMIN";

export const roleLabel = (role: string | null | undefined) => (role ? (roleLabels[role] ?? role) : "");
