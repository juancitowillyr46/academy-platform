import type { SheetAction as PlayerSheetAction } from "@/shared/ui/actions-sheet";

import type { PlayerGuardian } from "../labels";

export type PlayerAction =
  | { kind: "makePrimary"; guardian: PlayerGuardian }
  | { kind: "unlink"; guardian: PlayerGuardian }
  | { kind: "delete" };

export type SheetAction = PlayerSheetAction<PlayerAction>;

/** "Más": only deleting; the data is edited from each section of the file (HU-02.19). */
export const playerActions = (playerName: string): SheetAction[] => [
  {
    title: `Borrar a ${playerName.split(" ")[0]}`,
    detail: "Solo si se registró por error. No se puede con autorización vigente",
    danger: true,
    action: { kind: "delete" },
  },
];

/** A guardian's row: make primary (when not) and unlink. The primary guardian has no actions. */
export function guardianActions(guardian: PlayerGuardian, guardians: PlayerGuardian[]): SheetAction[] {
  if (guardian.isPrimary) return [];
  const primary = guardians.find((item) => item.isPrimary);
  return [
    {
      title: "Hacer principal",
      detail: primary ? `${primary.fullName.split(" ")[0]} deja de recibir los avisos como principal` : "Recibe los avisos como principal",
      action: { kind: "makePrimary", guardian },
    },
    {
      title: "Quitar como acudiente",
      detail: "Sus datos siguen registrados en la academia",
      danger: true,
      action: { kind: "unlink", guardian },
    },
  ];
}
