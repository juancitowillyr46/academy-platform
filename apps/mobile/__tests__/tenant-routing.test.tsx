import { renderRouter, screen } from "expo-router/testing-library";

import AppLayout from "../app/(app)/_layout";
import AppIndex from "../app/(app)/(tabs)/index";
import TabsLayout from "../app/(app)/(tabs)/_layout";
import AuthLayout from "../app/(auth)/_layout";
import LoginRoute from "../app/(auth)/login";
import RootLayout from "../app/_layout";
import SelectTenantRoute from "../app/select-tenant";

// eslint-disable-next-line @typescript-eslint/no-require-imports -- jest.mock factories must require lazily.
jest.mock("@/shared/auth/supabase", () => require("../test-support/fake-supabase"));

const { setFakeSession, fakeSession, respondWith, academy } = jest.requireMock("@/shared/auth/supabase");

test("with a session and no active academy, a route in (app) shows select-tenant", async () => {
  setFakeSession(fakeSession);
  respondWith(200, [academy("t-1", "Academia Los Pumas"), academy("t-2", "Tigres FC", "ADMIN")]);

  await renderRouter(
    {
      _layout: RootLayout,
      "(app)/_layout": AppLayout,
      "(app)/(tabs)/_layout": TabsLayout,
      "(app)/(tabs)/index": AppIndex,
      "(auth)/_layout": AuthLayout,
      "(auth)/login": LoginRoute,
      "select-tenant": SelectTenantRoute,
    },
    { initialUrl: "/" },
  );

  expect(await screen.findByTestId("select-tenant-screen")).toBeTruthy();
  expect(screen.queryByTestId("home-screen")).toBeNull();
});
