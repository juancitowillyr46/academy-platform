import type { SheetAction as PlayerSheetAction } from "@/shared/ui/actions-sheet";

import type { PlayerGuardian } from "../labels";

export type PlayerAction =
  | { kind: "viewGuardian"; guardian: PlayerGuardian }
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

/** A guardian's row (board 7b): "Ver ficha" for everyone; making primary and unlinking for OWNER and ADMIN, never for the primary. */
export function guardianActions(guardian: PlayerGuardian, guardians: PlayerGuardian[], canManage: boolean): SheetAction[] {
  const view: SheetAction = {
    title: `Ver ficha de ${guardian.fullName.split(" ")[0]}`,
    detail: "Su contacto y sus jugadores a cargo",
    action: { kind: "viewGuardian", guardian },
  };
  if (guardian.isPrimary || !canManage) return [view];
  const primary = guardians.find((item) => item.isPrimary);
  return [
    view,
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
