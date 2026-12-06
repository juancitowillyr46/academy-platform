import { renderRouter, screen } from "expo-router/testing-library";

import RootLayout from "../app/_layout";
import HomeRoute from "../app/(app)/(tabs)/index";

test("renders the home screen inside the root layout providers", async () => {
  await renderRouter({ _layout: RootLayout, index: HomeRoute });

  expect(await screen.findByTestId("home-screen")).toBeTruthy();
});
