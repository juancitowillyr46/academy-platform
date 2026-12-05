/* global jest */
// Public values the app reads at start-up; tests never reach a real server.
process.env.EXPO_PUBLIC_API_URL = "https://api.test";
process.env.EXPO_PUBLIC_SUPABASE_URL = "https://supabase.test";
process.env.EXPO_PUBLIC_SUPABASE_ANON_KEY = "test-anon-key";

// The app's API client keeps the fetch it finds when it is created, so the fake one exists from the start.
globalThis.fetch = jest.fn(async () => new Response(null, { status: 200 }));
