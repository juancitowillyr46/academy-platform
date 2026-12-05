import { useState } from "react";

import { Button, ButtonText } from "@/shared/ui/button";
import { ConfirmDialog } from "@/shared/ui/confirm-dialog";

import { signOut } from "./session";

/** "Salir" with the confirmation of wireframe "25 · ¿Salir?". */
export function SignOutButton() {
  const [confirming, setConfirming] = useState(false);

  return (
    <>
      <Button variant="secondary" onPress={() => setConfirming(true)}>
        <ButtonText>Salir</ButtonText>
      </Button>
      <ConfirmDialog
        open={confirming}
        title="¿Salir de PlayerTech?"
        message="Para volver a entrar tendrás que escribir tu correo y tu contraseña."
        confirmLabel="Salir"
        onConfirm={() => {
          setConfirming(false);
          void signOut();
        }}
        onCancel={() => setConfirming(false)}
      />
    </>
  );
}
