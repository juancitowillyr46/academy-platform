import * as SecureStore from "expo-secure-store";

// SecureStore keeps about 2048 bytes per value and a Supabase session is already ~1800,
// so the session is split into chunks: `<key>` holds the chunk count, `<key>.N` each chunk.
const CHUNK_SIZE = 1800;

async function removeChunks(key: string, from: number, to: number) {
  for (let i = from; i < to; i++) await SecureStore.deleteItemAsync(`${key}.${i}`);
}

async function chunkCount(key: string) {
  return Number((await SecureStore.getItemAsync(key)) ?? 0);
}

/** Storage adapter for supabase-js (SecureStore keys allow only `[A-Za-z0-9._-]`). */
export const chunkedSecureStore = {
  async getItem(key: string): Promise<string | null> {
    const count = await chunkCount(key);
    if (count === 0) return null;
    const chunks: string[] = [];
    for (let i = 0; i < count; i++) {
      const chunk = await SecureStore.getItemAsync(`${key}.${i}`);
      if (chunk === null) return null;
      chunks.push(chunk);
    }
    return chunks.join("");
  },

  async setItem(key: string, value: string): Promise<void> {
    const previous = await chunkCount(key);
    const count = Math.ceil(value.length / CHUNK_SIZE);
    for (let i = 0; i < count; i++) {
      await SecureStore.setItemAsync(`${key}.${i}`, value.slice(i * CHUNK_SIZE, (i + 1) * CHUNK_SIZE));
    }
    await SecureStore.setItemAsync(key, String(count));
    await removeChunks(key, count, previous);
  },

  async removeItem(key: string): Promise<void> {
    const count = await chunkCount(key);
    await SecureStore.deleteItemAsync(key);
    await removeChunks(key, 0, count);
  },
};
