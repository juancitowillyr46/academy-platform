import { act, renderRouter, screen } from "expo-router/testing-library";

import AppLayout from "../app/(app)/_layout";
import AppIndex from "../app/(app)/index";
import AuthLayout from "../app/(auth)/_layout";
import LoginRoute from "../app/(auth)/login";
import RootLayout from "../app/_layout";
import { api } from "@/shared/api/api";

// A fake Supabase client: the session lives in memory and every change reaches the listener.
jest.mock("@/shared/auth/supabase", () => {
  let session: unknown = null;
  let listener: ((event: string, session: unknown) => void) | undefined;
  const auth = {
    onAuthStateChange: jest.fn((callback: (event: string, session: unknown) => void) => {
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
  return {
    supabase: { auth },
    setFakeSession: (value: unknown) => {
      session = value;
    },
  };
});

const { supabase, setFakeSession } = jest.requireMock("@/shared/auth/supabase");

const routes = {
  _layout: RootLayout,
  "(app)/_layout": AppLayout,
  "(app)/index": AppIndex,
  "(auth)/_layout": AuthLayout,
  "(auth)/login": LoginRoute,
};

const fakeSession = { access_token: "token-123", user: { id: "user-1", email: "ana.owner@test.com" } };

function respondWith(status: number) {
  (globalThis.fetch as jest.Mock).mockImplementation(async () => new Response(null, { status }));
}

beforeEach(() => {
  jest.clearAllMocks();
  setFakeSession(null);
  respondWith(200);
});

test("without a session, a route in (app) shows the login", async () => {
  await renderRouter(routes, { initialUrl: "/" });

  expect(await screen.findByTestId("login-screen")).toBeTruthy();
  expect(screen.queryByTestId("home-screen")).toBeNull();
});

test("a 401 from the API signs out and shows the login with the session-ended notice", async () => {
  setFakeSession(fakeSession);
  await renderRouter(routes, { initialUrl: "/" });
  expect(await screen.findByTestId("home-screen")).toBeTruthy();

  respondWith(401);
  await act(async () => {
    await api.GET("/api/v1/me/tenants");
  });

  expect(supabase.auth.signOut).toHaveBeenCalled();
  expect(await screen.findByTestId("login-screen")).toBeTruthy();
  expect(screen.getByText("Tu sesión terminó. Entra de nuevo")).toBeTruthy();
});
