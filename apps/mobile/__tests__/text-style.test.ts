import { textStyle } from "@/shared/ui/text/styles";

// [Unit] HU-05.09, criterion 7: the overdue amount is as large as the received one (conventions 6.5).
test("a text keeps its size when it has a color", () => {
  expect(textStyle({ variant: "title", class: "text-danger" }).split(" ")).toEqual(expect.arrayContaining(["text-title", "text-danger"]));
  expect(textStyle({ variant: "label", tone: "muted" }).split(" ")).toEqual(expect.arrayContaining(["text-label", "text-text-muted"]));
});
