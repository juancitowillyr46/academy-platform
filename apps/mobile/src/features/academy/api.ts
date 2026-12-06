import type { ApiProblem } from "@academy-platform/domain";
import type { components } from "@academy-platform/api-client";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import { api } from "@/shared/api/api";
import { ProblemError } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";

type Schemas = components["schemas"];

// The OpenAPI does not list the enum values yet (HU-00.12): the screens use these codes.
export type MemberStatus = "ACTIVE" | "DISABLED";
export type InvitedRole = "ADMIN" | "STAFF" | "VIEWER";
export type TaxIdType = "NIT" | "CC";
export type TaxRegime = "VAT_RESPONSIBLE" | "NOT_VAT_RESPONSIBLE" | "SIMPLE_REGIME";

export interface Member {
  id: string;
  fullName: string | null;
  email: string | null;
  role: string;
  status: MemberStatus;
}

export interface Invitation {
  id: string;
  email: string;
  role: string;
  expiresAt: string;
}

export type LegalProfile = Omit<Schemas["LegalProfileResponse"], "taxIdType" | "taxRegime"> & { taxIdType: TaxIdType; taxRegime: TaxRegime };
export type LegalProfileInput = Omit<Schemas["SaveLegalProfileRequest"], "taxIdType" | "taxRegime"> & { taxIdType: TaxIdType; taxRegime: TaxRegime };

// The largest page the API gives (6.2): an academy's team fits in one.
const TEAM_PAGE_SIZE = 100;

/** Keys of everything about the active academy's team, invalidated together after a change. */
const teamKey = (tenantId: string | undefined) => ["academy", tenantId, "team"] as const;
const legalKey = (tenantId: string | undefined) => ["academy", tenantId, "legal-profile"] as const;

const fail = (error: unknown): never => {
  throw new ProblemError((error as Partial<ApiProblem> | undefined) ?? null);
};

export function useMembers(enabled = true) {
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useQuery({
    queryKey: [...teamKey(tenantId), "members"],
    enabled,
    queryFn: async (): Promise<Member[]> => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/members", { params: { query: { pageSize: TEAM_PAGE_SIZE } } });
      if (error || !data) return fail(error);
      return data.items.map((item) => ({ ...item, role: String(item.role), status: item.status as MemberStatus }));
    },
  });
}

export function useInvitations(enabled = true) {
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useQuery({
    queryKey: [...teamKey(tenantId), "invitations"],
    enabled,
    queryFn: async (): Promise<Invitation[]> => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/invitations", {
        params: { query: { status: "PENDING", pageSize: TEAM_PAGE_SIZE } },
      });
      if (error || !data) return fail(error);
      return data.items.map((item) => ({ ...item, role: String(item.role) }));
    },
  });
}

function useTeamChange<T>(change: (input: T) => Promise<{ error?: unknown; response: Response }>) {
  const queryClient = useQueryClient();
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useMutation({
    mutationFn: async (input: T) => {
      const { error, response } = await change(input);
      if (!response.ok) fail(error);
    },
    onSuccess: () => queryClient.invalidateQueries({ queryKey: teamKey(tenantId) }),
  });
}

export const useChangeMemberStatus = () =>
  useTeamChange(({ memberId, status }: { memberId: string; status: MemberStatus }) =>
    api.PATCH("/api/v1/tenants/{tenantId}/members/{memberId}", { params: { path: { memberId } }, body: { status } }),
  );

export const useInvite = () =>
  useTeamChange(({ email, role }: { email: string; role: InvitedRole }) =>
    api.POST("/api/v1/tenants/{tenantId}/invitations", { body: { email, role } }),
  );

/** The academy's legal data; `null` while the academy has none (the API answers 404). */
export function useLegalProfile() {
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useQuery({
    queryKey: legalKey(tenantId),
    queryFn: async (): Promise<LegalProfile | null> => {
      const { data, error, response } = await api.GET("/api/v1/tenants/{tenantId}/legal-profile");
      if (response.status === 404) return null;
      if (error || !data) return fail(error);
      return data as LegalProfile;
    },
  });
}

export function useSaveLegalProfile() {
  const queryClient = useQueryClient();
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useMutation({
    mutationFn: async (body: LegalProfileInput) => {
      const { error, response } = await api.PUT("/api/v1/tenants/{tenantId}/legal-profile", { body });
      if (!response.ok) fail(error);
    },
    onSuccess: () => queryClient.invalidateQueries({ queryKey: legalKey(tenantId) }),
  });
}

const detailsKey = (tenantId: string | undefined) => ["academy", tenantId, "details"] as const;

/** The academy's name and what support changes (board 19, HU-01.10): OWNER and ADMIN. */
export function useAcademyDetails() {
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useQuery({
    queryKey: detailsKey(tenantId),
    queryFn: async (): Promise<Schemas["GetTenantResponse"]> => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}");
      if (error || !data) return fail(error);
      return data;
    },
  });
}

export function useRenameAcademy() {
  const queryClient = useQueryClient();
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useMutation({
    mutationFn: async (name: string) => {
      const { error, response } = await api.PATCH("/api/v1/tenants/{tenantId}", { body: { name } });
      if (!response.ok) fail(error);
    },
    onSuccess: () => queryClient.invalidateQueries({ queryKey: detailsKey(tenantId) }),
  });
}

export const useRevokeInvitation = () =>
  useTeamChange((invitationId: string) =>
    api.POST("/api/v1/tenants/{tenantId}/invitations/{invitationId}/revoke", { params: { path: { invitationId } } }),
  );
