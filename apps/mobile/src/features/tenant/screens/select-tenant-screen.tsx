import { toUserMessage, type ApiProblem } from "@academy-platform/domain";
import { useEffect } from "react";
import { ActivityIndicator, Pressable, ScrollView, View } from "react-native";
import { SafeAreaView } from "react-native-safe-area-context";

import { useSession } from "@/shared/auth/session";
import { SignOutButton } from "@/shared/auth/sign-out-button";
import { selectActiveTenant, type ActiveTenant, type MemberRole } from "@/shared/tenant/active-tenant";
import { useMyTenants } from "@/shared/tenant/use-my-tenants";
import { useBrandColor } from "@/shared/theme/brand";
import { Button, ButtonText } from "@/shared/ui/button";
import { Text } from "@/shared/ui/text";

const ROLE_LABELS: Record<MemberRole, string> = {
  OWNER: "Dueño",
  ADMIN: "Administrador",
  STAFF: "Personal",
  VIEWER: "Solo consulta",
};

// Wireframes "2 · Elegir academia" and "26 · Sin academia"; with one academy the user goes straight in.
export function SelectTenantScreen() {
  const { data: tenants, error, isPending, refetch, isRefetching } = useMyTenants();
  const onlyOne = tenants?.length === 1 ? tenants[0] : null;

  useEffect(() => {
    if (onlyOne) void selectActiveTenant(onlyOne);
  }, [onlyOne]);

  return (
    <SafeAreaView testID="select-tenant-screen" className="flex-1 bg-background">
      {isPending || onlyOne ? (
        <View className="flex-1 items-center justify-center">
          <ActivityIndicator accessibilityLabel="Cargando tus academias" />
        </View>
      ) : error ? (
        <LoadError problem={error as Partial<ApiProblem>} retrying={isRefetching} onRetry={() => void refetch()} />
      ) : tenants.length === 0 ? (
        <NoAcademy />
      ) : (
        <AcademyList tenants={tenants} />
      )}
    </SafeAreaView>
  );
}

function AcademyList({ tenants }: { tenants: ActiveTenant[] }) {
  return (
    <ScrollView contentContainerClassName="px-6 pb-8 pt-18">
      <Text variant="title" accessibilityRole="header">
        ¿A qué academia entras?
      </Text>
      <Text tone="muted" className="mb-8 mt-2">
        Tienes acceso a {tenants.length}.
      </Text>
      <View className="border-t border-neutral">
        {tenants.map((tenant) => (
          <AcademyRow key={tenant.tenantId} tenant={tenant} />
        ))}
      </View>
    </ScrollView>
  );
}

function AcademyRow({ tenant }: { tenant: ActiveTenant }) {
  const color = useBrandColor(tenant.primaryColor);
  // Last two words, as in the wireframe: "Academia Los Pumas" → "LP".
  const initials = tenant.displayName
    .split(/\s+/)
    .slice(-2)
    .map((word) => word[0]?.toUpperCase())
    .join("");
  const role = tenant.role ? ROLE_LABELS[tenant.role] : null;

  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={role ? `${tenant.displayName}, ${role}` : tenant.displayName}
      className="min-h-19 flex-row items-center gap-4 border-b border-neutral active:opacity-60"
      onPress={() => void selectActiveTenant(tenant)}
    >
      <View className="h-11 w-11 items-center justify-center rounded-icon" style={{ backgroundColor: color }}>
        <Text className="font-bold text-on-primary">{initials}</Text>
      </View>
      <View className="flex-1 gap-0.5">
        <Text variant="name">{tenant.displayName}</Text>
        {role ? (
          <Text variant="label" tone="muted">
            {role}
          </Text>
        ) : null}
      </View>
      <Text tone="muted" aria-hidden>
        ›
      </Text>
    </Pressable>
  );
}

function NoAcademy() {
  const { session } = useSession();

  return (
    <View className="flex-1 px-6 pb-8 pt-18">
      <Text variant="title" accessibilityRole="header">
        Aún no tienes una academia
      </Text>
      <Text tone="muted" className="mt-2">
        Pide al dueño de tu academia que te invite a este correo:
      </Text>
      <Text variant="name" className="mt-4 rounded-field bg-surface px-4 py-3.5">
        {session?.user.email}
      </Text>
      <Text tone="muted" className="mt-4">
        Cuando te inviten, abre el enlace del correo o de WhatsApp en este celular.
      </Text>
      <View className="grow" />
      <SignOutButton />
    </View>
  );
}

// Pattern 5 of "24 · Mensajes": not the user's fault; can retry; the code helps support.
function LoadError({ problem, retrying, onRetry }: { problem: Partial<ApiProblem>; retrying: boolean; onRetry: () => void }) {
  return (
    <View className="flex-1 justify-center px-6">
      <View role="alert" className="gap-2 rounded-field bg-surface px-4 py-3.5">
        <Text variant="name">No pudimos cargar tus academias</Text>
        <Text tone="muted">{toUserMessage(problem)}</Text>
        <Button variant="secondary" className="mt-2 self-start" onPress={onRetry} isDisabled={retrying}>
          <ButtonText>Reintentar</ButtonText>
        </Button>
      </View>
    </View>
  );
}
