import { guardianDetail } from "@/features/players/labels";

// HU-02.14, criterion 7.
test("a guardian row names the players by relationship", () => {
  const player = (firstName: string, relationship: string) => ({ firstName, relationship });
  expect(guardianDetail([player("Tomás", "MOTHER"), player("Sofía", "MOTHER")])).toBe("Mamá de Tomás y Sofía");
  expect(guardianDetail([player("Tomás", "MOTHER"), player("Ana", "UNCLE_AUNT")])).toBe("Mamá de Tomás; tío o tía de Ana");
  expect(guardianDetail([player("Juan", "FATHER"), player("Isabel", "FATHER")])).toBe("Papá de Juan e Isabel");
  expect(guardianDetail([player("Luis", "SELF")])).toBe("El mismo jugador");
  expect(guardianDetail([])).toBeNull();
});
