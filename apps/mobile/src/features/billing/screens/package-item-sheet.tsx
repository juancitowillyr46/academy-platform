import { moneyInput } from "@academy-platform/domain";
import { useState } from "react";
import { KeyboardAvoidingView, Modal, Platform, Pressable, ScrollView, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";

import { Button, ButtonText } from "@/shared/ui/button";
import { Input } from "@/shared/ui/input";
import { OptionField } from "@/shared/ui/select-field";
import { Text } from "@/shared/ui/text";

import type { Concept } from "../api";
import { priceText } from "../labels";
import type { PackageItem } from "../packages-api";

interface PackageItemSheetProps {
  /** The item being changed, or `null` to add one. */
  item: PackageItem | null;
  /** Concepts that can be chosen: the active ones not yet in the package, plus the one of the item. */
  concepts: readonly Concept[];
  onSave: (item: PackageItem) => void;
  onRemove: () => void;
  onClose: () => void;
}

const digits = (text: string) => text.replace(/\D/g, "").slice(0, 3);

// Board 23f "Concepto del paquete" (HU-04.02). It is mounted each time it opens, so it starts from the item.
export function PackageItemSheet({ item, concepts, onSave, onRemove, onClose }: PackageItemSheetProps) {
  const insets = useSafeAreaInsets();
  const [conceptId, setConceptId] = useState(item?.conceptId ?? "");
  const [price, setPrice] = useState(item?.price === null || item === null ? "" : moneyInput(String(item.price)));
  const [months, setMonths] = useState(item?.promoMonths ? String(item.promoMonths) : "");
  const [quantity, setQuantity] = useState(String(item?.quantity ?? 1));
  const [submitted, setSubmitted] = useState(false);

  const concept = concepts.find((option) => option.id === conceptId);
  const monthly = concept?.billingPeriod === "MONTHLY";
  const errors = {
    concept: concept ? undefined : "Elige el concepto.",
    price: monthly && months && !price ? "La promoción necesita un precio." : undefined,
    months: monthly && months && Number(months) < 1 ? "Escribe al menos 1 mes." : undefined,
    quantity: Number(quantity) < 1 ? "Escribe al menos 1." : undefined,
  };

  const save = () => {
    setSubmitted(true);
    if (!concept || Object.values(errors).some(Boolean)) return;
    onSave({
      conceptId: concept.id,
      conceptName: concept.name,
      billingPeriod: concept.billingPeriod,
      listPrice: concept.defaultPrice,
      price: price ? Number(price.replace(/\./g, "")) : null,
      promoMonths: monthly && months ? Number(months) : null,
      quantity: Number(quantity),
    });
  };

  return (
    <Modal visible transparent animationType="slide" onRequestClose={onClose}>
      <KeyboardAvoidingView className="flex-1 justify-end" behavior={Platform.OS === "ios" ? "padding" : undefined}>
        <Pressable accessibilityLabel="Cerrar" className="absolute inset-0 bg-text opacity-40" onPress={onClose} />
        <View accessibilityViewIsModal className="max-h-9/10 rounded-t-block bg-background px-6 pt-7" style={{ paddingBottom: insets.bottom + 16 }}>
          <Text variant="section" accessibilityRole="header">
            Concepto del paquete
          </Text>
          <Text variant="label" tone="muted" className="mb-3">
            Precio especial opcional; vacío usa el precio de lista
          </Text>
          <ScrollView contentContainerClassName="gap-4" keyboardShouldPersistTaps="handled">
            <OptionField
              label="Concepto"
              required
              options={concepts.map((option) => ({ value: option.id, label: option.name, detail: priceText(option) }))}
              value={conceptId}
              onChange={setConceptId}
              error={submitted ? errors.concept : undefined}
            />
            <View className="gap-2">
              <Input
                label="Precio en el paquete"
                prefix="$"
                value={price}
                onChangeText={(text) => setPrice(moneyInput(text))}
                keyboardType="number-pad"
                error={submitted ? errors.price : undefined}
              />
              {concept ? (
                <Text variant="label" tone="muted">
                  Precio de lista: {priceText(concept)}
                </Text>
              ) : null}
            </View>
            <View className="gap-2">
              <Input
                label="Meses con ese precio"
                value={concept && !monthly ? "" : months}
                onChangeText={(text) => setMonths(digits(text))}
                editable={!concept || monthly}
                keyboardType="number-pad"
                error={submitted ? errors.months : undefined}
              />
              <Text variant="label" tone="muted">
                Solo para lo que se cobra cada mes
              </Text>
            </View>
            <Input
              label="Cantidad"
              required
              value={quantity}
              onChangeText={(text) => setQuantity(digits(text))}
              keyboardType="number-pad"
              error={submitted ? errors.quantity : undefined}
            />
            <Button className="mt-1" onPress={save}>
              <ButtonText>{item ? "Listo" : "Agregar al paquete"}</ButtonText>
            </Button>
            {item ? (
              <Pressable accessibilityRole="button" onPress={onRemove} className="min-h-11 items-center justify-center active:opacity-60">
                <Text className="font-bold text-danger">Quitar del paquete</Text>
              </Pressable>
            ) : (
              <Button variant="secondary" onPress={onClose}>
                <ButtonText>Cerrar</ButtonText>
              </Button>
            )}
          </ScrollView>
        </View>
      </KeyboardAvoidingView>
    </Modal>
  );
}
