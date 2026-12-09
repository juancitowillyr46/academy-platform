import { roleLabel } from "@academy-platform/domain";
import { useEffect, useState } from "react";
import { ScrollView, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { signOut } from "@/shared/auth/session";
import { clearActiveTenant, useActiveTenant } from "@/shared/tenant/active-tenant";
import { useMyTenants } from "@/shared/tenant/use-my-tenants";
import { ConfirmDialog } from "@/shared/ui/confirm-dialog";

import { SectionTitle } from "@/shared/ui/section-title";
import { Text } from "@/shared/ui/text";

import { useInvitations, useMembers } from "../api";
import { MenuCard, type MenuRow } from "../components/menu-card";
import { initials, plural } from "../labels";
import { useAcademyNotice } from "../notice";

// Board 18 "Academia" (HU-01.11). OWNER and ADMIN see "Tu academia"; everyone sees "Tu cuenta".
// "Datos de la academia" comes with HU-01.10. OWNER and ADMIN also see "Cobros" with "Conceptos y paquetes" (HU-04.01).
export function AcademyScreen() {
  const tenant = useActiveTenant((state) => state.tenant);
  const manages = tenant?.role === "OWNER" || tenant?.role === "ADMIN";
  const { data: myTenants } = useMyTenants();
  const [leaving, setLeaving] = useState(false);
  const notice = useAcademyNotice((state) => state.notice);
  const clearNotice = useAcademyNotice((state) => state.clear);

  // "Nombre guardado" or "Datos legales guardados" after a form: shown once, for a few seconds.
  useEffect(() => {
    if (!notice) return;
    const timer = setTimeout(clearNotice, 4000);
    return () => clearTimeout(timer);
  }, [notice, clearNotice]);

  const accountRows: MenuRow[] = [];
  if (myTenants && myTenants.length > 1) {
    accountRows.push({
      title: "Cambiar de academia",
      detail: `Tienes ${plural(myTenants.length, "academia", "academias")}`,
      onPress: () => void clearActiveTenant(),
    });
  }
  accountRows.push({ title: "Salir", danger: true, noChevron: true, onPress: () => setLeaving(true) });

  return (
    <SafeAreaView testID="academy-screen" edges={["top"]} className="flex-1 bg-background">
      <ScrollView contentContainerClassName="grow gap-4 px-5 pt-6 pb-6">
        <View className="flex-row items-center gap-3">
          <View className="h-14 w-14 items-center justify-center rounded-field bg-primary">
            <Text variant="section" className="font-extrabold text-on-primary">
              {initials(tenant?.displayName ?? "")}
            </Text>
          </View>
          <View className="flex-1 gap-0.5">
            <Text variant="title" accessibilityRole="header" numberOfLines={2}>
              {tenant?.displayName}
            </Text>
            {tenant?.role ? <Text tone="muted">{roleLabel(tenant.role)}</Text> : null}
          </View>
        </View>

        {notice ? (
          <View role="status" className="rounded-field bg-primary-soft px-4 py-3">
            <Text className="text-primary">{notice}</Text>
          </View>
        ) : null}

        {manages ? <TeamSection /> : null}
        {manages ? <BillingSection /> : null}

        <SectionTitle title="Tu cuenta" />
        <MenuCard rows={accountRows} />
      </ScrollView>

      <ConfirmDialog
        open={leaving}
        title="¿Salir de PlayerTech?"
        message="Para volver a entrar tendrás que escribir tu correo y tu contraseña."
        confirmLabel="Salir"
        onConfirm={() => {
          setLeaving(false);
          void signOut();
        }}
        onCancel={() => setLeaving(false)}
      />
    </SafeAreaView>
  );
}

function BillingSection() {
  return (
    <>
      <SectionTitle title="Cobros" />
      <MenuCard rows={[{ title: "Conceptos y paquetes", detail: "Mensualidades, matrícula y uniformes", onPress: () => router.push("/academy/concepts") }]} />
    </>
  );
}

function TeamSection() {
  const members = useMembers();
  const invitations = useInvitations();
  const active = members.data?.filter((member) => member.status === "ACTIVE").length;
  const pending = invitations.data?.length;
  const team =
    active === undefined || pending === undefined
      ? "Equipo e invitaciones"
      : pending > 0
        ? `${plural(active, "activo", "activos")} · ${plural(pending, "invitación pendiente", "invitaciones pendientes")}`
        : plural(active, "activo", "activos");

  return (
    <>
      <SectionTitle title="Tu academia" />
      <MenuCard
        rows={[
          { title: "Datos de la academia", detail: "Nombre que ven tu equipo y los acudientes", onPress: () => router.push("/academy/details") },
          { title: "Datos legales", detail: "Razón social, NIT y contacto de los recibos", onPress: () => router.push("/academy/legal") },
          { title: "Miembros", detail: team, onPress: () => router.push("/academy/members") },
        ]}
      />
    </>
  );
}
