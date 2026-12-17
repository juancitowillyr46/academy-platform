import type { ApiProblem } from "@academy-platform/domain";
import type { components } from "@academy-platform/api-client";
import { useInfiniteQuery, useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import { api } from "@/shared/api/api";
import { ProblemError } from "@/shared/api/problem-error";
import { playersKey } from "@/shared/api/query-keys";
import { useActiveTenant } from "@/shared/tenant/active-tenant";

import type { enrollmentRequests } from "./enrollment";
import type { PlayerListItem, PlayerProfile } from "./labels";

const PAGE_SIZE = 20;

export interface PlayerFilters {
  search: string;
  /** Only active players, or every status. */
  onlyActive: boolean;
  /** Only players without an active GENERAL consent (HU-02.15); never for VIEWER. */
  withoutConsent: boolean;
  /** Only active players without charges (HU-04.10); never for VIEWER. */
  withoutCharges: boolean;
}

export function usePlayerSearch(filters: PlayerFilters) {
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useInfiniteQuery({
    queryKey: [...playersKey(tenantId), "search", filters],
    initialPageParam: 1,
    queryFn: async ({ pageParam }) => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/players", {
        params: {
          query: {
            search: filters.search.trim() || undefined,
            status: filters.onlyActive ? "ACTIVE" : undefined,
            withoutConsent: filters.withoutConsent ? true : undefined,
            withoutCharges: filters.withoutCharges ? true : undefined,
            page: pageParam,
            pageSize: PAGE_SIZE,
          },
        },
      });
      if (error || !data) throw new ProblemError(error ?? null);
      return data;
    },
    getNextPageParam: (last) => (last.page < last.totalPages ? last.page + 1 : undefined),
    select: (result) => ({
      items: result.pages.flatMap((page) => page.items) as PlayerListItem[],
      totalCount: result.pages[0]?.totalCount ?? 0,
    }),
  });
}

export function usePlayer(playerId: string) {
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useQuery({
    queryKey: [...playersKey(tenantId), "detail", playerId],
    queryFn: async (): Promise<PlayerProfile> => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/players/{playerId}", {
        params: { path: { playerId } },
      });
      if (error || !data) throw new ProblemError(error ?? null);
      return data;
    },
  });
}

/** First page of the guardians whose name (or complete document, for staff) matches; only with text (HU-02.14). */
export function useGuardianSearch(search: string) {
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  const text = search.trim();
  return useQuery({
    queryKey: [...playersKey(tenantId), "guardians", text],
    enabled: text.length > 0,
    queryFn: async () => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/guardians", {
        params: { query: { search: text, page: 1, pageSize: PAGE_SIZE } },
      });
      if (error || !data) throw new ProblemError(error ?? null);
      return data;
    },
  });
}

/** The adults with this document number; only for the roles that register people (HU-02.14, HU-04.12). */
export function usePersonByDocument(documentType: string, documentNumber: string, enabled: boolean) {
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  const number = documentNumber.trim();
  return useQuery({
    queryKey: [...playersKey(tenantId), "document", documentType, number],
    enabled,
    queryFn: async () => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/people/by-document", {
        params: { query: { documentType, documentNumber: number } },
      });
      if (error || !data) throw new ProblemError(error ?? null);
      return data;
    },
  });
}

export function useGuardian(guardianId: string) {
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useQuery({
    queryKey: [...playersKey(tenantId), "guardian", guardianId],
    queryFn: async () => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/guardians/{guardianId}", {
        params: { path: { guardianId } },
      });
      if (error || !data) throw new ProblemError(error ?? null);
      return data;
    },
  });
}

/** Runs a change and, when it works, refreshes every player query of the academy. Errors stay on the screen. */
function usePlayerChange<T>(change: (input: T) => Promise<{ error?: unknown; response: Response }>) {
  const queryClient = useQueryClient();
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useMutation({
    mutationFn: async (input: T) => {
      const { error, response } = await change(input);
      if (!response.ok) throw new ProblemError((error as Partial<ApiProblem> | undefined) ?? null);
    },
    onSuccess: () => queryClient.invalidateQueries({ queryKey: playersKey(tenantId) }),
  });
}

export const useMakePrimary = () =>
  usePlayerChange(({ playerId, guardianId }: { playerId: string; guardianId: string }) =>
    api.PATCH("/api/v1/tenants/{tenantId}/players/{playerId}/guardians/{guardianId}", {
      params: { path: { playerId, guardianId } },
      body: { isPrimary: true, relationship: null, receivesNotifications: null },
    }),
  );

export const useUnlinkGuardian = () =>
  usePlayerChange(({ playerId, guardianId }: { playerId: string; guardianId: string }) =>
    api.DELETE("/api/v1/tenants/{tenantId}/players/{playerId}/guardians/{guardianId}", {
      params: { path: { playerId, guardianId } },
    }),
  );

export const useDeletePlayer = () =>
  usePlayerChange(({ playerId }: { playerId: string }) =>
    api.DELETE("/api/v1/tenants/{tenantId}/players/{playerId}", { params: { path: { playerId } } }),
  );

type Schemas = components["schemas"];

/** Only the fields sent change (HU-02.10); the player's id is its person id. */
export const useCorrectPerson = () =>
  usePlayerChange(({ personId, body }: { personId: string; body: Schemas["CorrectPersonRequest"] }) =>
    api.PATCH("/api/v1/tenants/{tenantId}/people/{personId}", { params: { path: { personId } }, body }),
  );

/** Data the academy keeps about the player (board 8b): only what changed; a null field does not change (HU-02.19). */
export const useUpdatePlayer = () =>
  usePlayerChange(({ playerId, body }: { playerId: string; body: Schemas["UpdatePlayerRequest"] }) =>
    api.PATCH("/api/v1/tenants/{tenantId}/players/{playerId}", { params: { path: { playerId } }, body }),
  );

export const useLinkGuardian = () =>
  usePlayerChange(({ playerId, body }: { playerId: string; body: Schemas["LinkGuardianRequest"] }) =>
    api.POST("/api/v1/tenants/{tenantId}/players/{playerId}/guardians", { params: { path: { playerId } }, body }),
  );

/**
 * "Inscribir" (HU-02.17): registers the player and then the consent, when there is one. A consent that fails does not
 * fail the enrollment: the player is already saved and the file says the consent is missing.
 */
export function useEnrollPlayer() {
  const queryClient = useQueryClient();
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useMutation({
    mutationFn: async ({ register, consent }: ReturnType<typeof enrollmentRequests>) => {
      const { data, error } = await api.POST("/api/v1/tenants/{tenantId}/players", { body: register });
      if (error || !data) throw new ProblemError(error ?? null);
      let consentSaved = true;
      if (consent) {
        try {
          const { response } = await api.POST("/api/v1/tenants/{tenantId}/consents", { body: consent(data) });
          consentSaved = response.ok;
        } catch {
          consentSaved = false;
        }
      }
      return { playerId: data.playerId, consentSaved };
    },
    // Also after a failure: the player may have been saved and the answer lost.
    onSettled: () => queryClient.invalidateQueries({ queryKey: playersKey(tenantId) }),
  });
}

/** Data consent from the player file (HU-02.21); refreshes the file, the search and the home counts. */
export const useRegisterConsent = () =>
  usePlayerChange((body: Schemas["RegisterConsentRequest"]) => api.POST("/api/v1/tenants/{tenantId}/consents", { body }));

/** Availability exposes no guardian identity; the route and query key belong to the active academy. */
export function useGuardianPhoneInUse(phone: string, exceptPersonId: string | undefined, enabled: boolean) {
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useQuery({
    queryKey: [...playersKey(tenantId), "phone-in-use", phone, exceptPersonId ?? null],
    enabled: enabled && Boolean(tenantId),
    queryFn: async () => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/guardians/phone-in-use", {
        params: { query: { phone, exceptPersonId } },
      });
      if (error || !data) throw new ProblemError(error ?? null);
      return data;
    },
  });
}

/** Only availability and another document type; never player identities. */
export function usePlayerDocumentInUse(documentType: string, documentNumber: string, exceptPlayerId: string | undefined, enabled: boolean) {
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useQuery({
    queryKey: [...playersKey(tenantId), "document-in-use", documentType, documentNumber, exceptPlayerId ?? null],
    enabled: enabled && Boolean(tenantId),
    queryFn: async () => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/players/document-in-use", {
        params: { query: { documentType, documentNumber, exceptPlayerId } },
      });
      if (error || !data) throw new ProblemError(error ?? null);
      return data;
    },
  });
}
