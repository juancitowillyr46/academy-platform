import { QueryClient } from "@tanstack/react-query";

// Server data lives only here (6.5); retries on errors are decided with error handling (HU-10.04).
export const queryClient = new QueryClient();
