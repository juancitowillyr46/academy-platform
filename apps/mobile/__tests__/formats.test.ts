import { documentText, phoneInput, phoneText } from "@academy-platform/domain";

test("phones are grouped as typed and as read", () => {
  expect(phoneInput("3005550101")).toBe("300 5550101");
  expect(phoneInput("+57 300 555 0101")).toBe("300 5550101");
  expect(phoneText("+573005550101")).toBe("300 5550101");
  expect(phoneText("+13055550101")).toBe("+13055550101");
});

test("only numeric documents are read with dots", () => {
  expect(documentText("TI", "1098765432")).toBe("1.098.765.432");
  expect(documentText("PA", "1098765432")).toBe("1098765432");
  expect(documentText("CC", "AB123")).toBe("AB123");
});
