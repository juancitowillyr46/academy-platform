import { moneyText } from "@academy-platform/domain";
import { Pressable, View } from "react-native";

import { DateField } from "@/shared/ui/date-field";
import { CheckIcon } from "@/shared/ui/icons";
import { InfoNote } from "@/shared/ui/info-note";
import { OptionField } from "@/shared/ui/select-field";
import { Text } from "@/shared/ui/text";

import type { Concept } from "../api";
import { draftLines, LATER, LOOSE, startDateRange, type ChargesDraft } from "../charges-draft";
import { chargesSummary } from "../charges-summary";
import { namesText, priceText } from "../labels";
import type { Package } from "../packages-api";

const BILLING_DAYS = Array.from({ length: 28 }, (_, index) => ({ value: String(index + 1), label: String(index + 1) }));

interface ChargesPickerProps {
  draft: ChargesDraft;
  onChange: (draft: ChargesDraft) => void;
  /** Only the packages that can be chosen today. */
  packages: readonly Package[];
  /** The whole catalog; only the active concepts are offered. */
  concepts: readonly Concept[];
  /** Offers "Definir los cobros después" and says this under the date when it is chosen. */
  laterNote?: string;
}

// Boards 5d, 13b and 13c: a package or loose concepts, start date, billing day and what will be charged.
export function ChargesPicker({ draft, onChange, packages, concepts, laterNote }: ChargesPickerProps) {
  const loose = draft.option === LOOSE;
  const summary = chargesSummary(draftLines(draft, packages, concepts), draft.startDate, Number(draft.billingDay) || null);
  const range = startDateRange();
  const set = (changes: Partial<ChargesDraft>) => onChange({ ...draft, ...changes });

  return (
    <>
      <View>
        <View className="min-h-11 flex-row items-center gap-2.5">
          <Text variant="section" accessibilityRole="header" className="flex-1">
            {loose ? "Elige los conceptos *" : "Elige un paquete *"}
          </Text>
          {loose ? (
            <Pressable accessibilityRole="button" onPress={() => set({ option: "", conceptIds: [] })} className="min-h-11 justify-center px-1 active:opacity-60">
              <Text className="font-bold text-primary">Usar un paquete</Text>
            </Pressable>
          ) : null}
        </View>
        {loose ? (
          concepts
            .filter((concept) => concept.isActive)
            .map((concept) => {
              const checked = draft.conceptIds.includes(concept.id);
              return (
                <Choice
                  key={concept.id}
                  multiple
                  checked={checked}
                  title={concept.name}
                  detail={priceText(concept)}
                  onPress={() => set({ conceptIds: checked ? draft.conceptIds.filter((id) => id !== concept.id) : [...draft.conceptIds, concept.id] })}
                />
              );
            })
        ) : (
          <>
            {packages.map((item) => (
              <Choice
                key={item.id}
                checked={draft.option === item.id}
                title={item.name}
                detail={item.description || namesText(item.items.map((line) => line.conceptName))}
                onPress={() => set({ option: item.id })}
              />
            ))}
            <Choice checked={false} title="Sin paquete" detail="Elegir los conceptos uno por uno" onPress={() => set({ option: LOOSE })} />
            {laterNote ? (
              <Choice checked={draft.option === LATER} title="Definir los cobros después" detail="Queda inscrito; se asignan desde su ficha" onPress={() => set({ option: LATER })} />
            ) : null}
          </>
        )}
      </View>

      <View className="flex-row gap-2.5">
        <View className="flex-1">
          <DateField label="Fecha de inicio" required value={draft.startDate} onChange={(startDate) => set({ startDate })} minimumDate={range.min} maximumDate={range.max} />
        </View>
        <View className="flex-1">
          <OptionField label="Día de cobro" required options={BILLING_DAYS} value={draft.billingDay} onChange={(billingDay) => set({ billingDay })} />
        </View>
      </View>

      {laterNote && draft.option === LATER ? <InfoNote>{laterNote}</InfoNote> : null}

      {summary.lines.length > 0 ? (
        <View className="gap-2">
          <Text variant="section" accessibilityRole="header">
            Se cobra hoy
          </Text>
          {summary.lines.map((line) => (
            <AmountRow key={line.description} name={line.description} amount={line.amount} />
          ))}
          <View className="border-t border-neutral pt-2">
            <AmountRow name="Total" amount={summary.total} bold />
          </View>
          {summary.later ? <InfoNote>{["El primer mes se cobra completo.", summary.later]}</InfoNote> : null}
        </View>
      ) : null}
    </>
  );
}

export function AmountRow({ name, amount, bold = false }: { name: string; amount: number; bold?: boolean }) {
  return (
    <View className="flex-row justify-between gap-3">
      <Text variant={bold ? "name" : undefined} className="flex-1">
        {name}
      </Text>
      <Text variant={bold ? "name" : undefined}>{moneyText(amount)}</Text>
    </View>
  );
}

interface ChoiceProps {
  checked: boolean;
  /** Several can be marked. */
  multiple?: boolean;
  title: string;
  detail: string;
  onPress: () => void;
}

function Choice({ checked, multiple = false, title, detail, onPress }: ChoiceProps) {
  return (
    <Pressable
      accessibilityRole={multiple ? "checkbox" : "radio"}
      accessibilityState={{ checked }}
      accessibilityLabel={`${title}, ${detail}`}
      onPress={onPress}
      className="min-h-15 flex-row items-center gap-3 border-b border-surface py-2 active:opacity-60"
    >
      <View aria-hidden className={`h-6 w-6 items-center justify-center ${multiple ? "rounded-icon" : "rounded-full"} ${checked ? "bg-primary-soft" : "bg-surface"}`}>
        {checked ? <CheckIcon tone="primary" size={16} /> : null}
      </View>
      <View className="min-w-0 flex-1 gap-0.5">
        <Text variant="name">{title}</Text>
        <Text variant="label" tone="muted">
          {detail}
        </Text>
      </View>
    </Pressable>
  );
}
