// A fake Supabase client for Jest: the session lives in memory and every change reaches the listener.
// Use it with `jest.mock("@/shared/auth/supabase", () => require("../test-support/fake-supabase"))`.
type Listener = (event: string, session: unknown) => void;

let session: unknown = null;
let listener: Listener | undefined;

const auth = {
  onAuthStateChange: jest.fn((callback: Listener) => {
    listener = callback;
    Promise.resolve().then(() => callback("INITIAL_SESSION", session));
    return { data: { subscription: { unsubscribe: jest.fn() } } };
  }),
  getSession: jest.fn(async () => ({ data: { session }, error: null })),
  signOut: jest.fn(async () => {
    session = null;
    listener?.("SIGNED_OUT", null);
    return { error: null };
  }),
  signInWithPassword: jest.fn(),
};

export const supabase = { auth };

export function setFakeSession(value: unknown) {
  session = value;
}

export const fakeSession = { access_token: "token-123", user: { id: "user-1", email: "gloria.two@test.com" } };

/** Answers every API call with this status and body (JSON). */
export function respondWith(status: number, body?: unknown) {
  (globalThis.fetch as jest.Mock).mockImplementation(
    async () =>
      new Response(body === undefined ? null : JSON.stringify(body), {
        status,
        headers: { "Content-Type": "application/json" },
      }),
  );
}

export const academy = (id: string, name: string, role = "OWNER", primaryColor: string | null = null) => ({
  tenantId: id,
  name,
  slug: name.toLowerCase().replace(/ /g, "-"),
  role,
  branding: { displayName: name, primaryColor, logoUrl: null },
});
