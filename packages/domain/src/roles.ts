// Gender-neutral role labels used across the app (HU-01.11, 6.5).
export const roleLabels: Record<string, string> = {
  OWNER: "Dueño(a)",
  ADMIN: "Administrador(a)",
  STAFF: "Staff",
  VIEWER: "Solo consulta",
};

export const roleLabel = (role: string | null | undefined) => (role ? (roleLabels[role] ?? role) : "");
