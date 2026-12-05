import { act, renderRouter, screen } from "expo-router/testing-library";

import AppLayout from "../app/(app)/_layout";
import AppIndex from "../app/(app)/(tabs)/index";
import TabsLayout from "../app/(app)/(tabs)/_layout";
import AuthLayout from "../app/(auth)/_layout";
import LoginRoute from "../app/(auth)/login";
import RootLayout from "../app/_layout";
import SelectTenantRoute from "../app/select-tenant";
import { api } from "@/shared/api/api";

// eslint-disable-next-line @typescript-eslint/no-require-imports -- jest.mock factories must require lazily.
jest.mock("@/shared/auth/supabase", () => require("../test-support/fake-supabase"));

const { supabase, setFakeSession, fakeSession, respondWith, academy } = jest.requireMock("@/shared/auth/supabase");

const routes = {
  _layout: RootLayout,
  "(app)/_layout": AppLayout,
  "(app)/(tabs)/_layout": TabsLayout,
      "(app)/(tabs)/index": AppIndex,
  "(auth)/_layout": AuthLayout,
  "(auth)/login": LoginRoute,
  "select-tenant": SelectTenantRoute,
};

beforeEach(() => {
  jest.clearAllMocks();
  setFakeSession(null);
  // One academy: a signed-in user goes straight to the home screen.
  respondWith(200, [academy("t-1", "Academia Los Pumas")]);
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
