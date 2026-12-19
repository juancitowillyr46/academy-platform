import { moneyText } from "@academy-platform/domain";
import { useState } from "react";
import { KeyboardAvoidingView, Modal, Platform, Pressable, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";

import { Button, ButtonSpinner, ButtonText } from "@/shared/ui/button";
import { Input } from "@/shared/ui/input";
import { Text } from "@/shared/ui/text";

import { saveErrorText } from "../errors";
import { useReversePayment, type PaymentDetail } from "../payments-api";

interface ReversePaymentSheetProps {
  payment: PaymentDetail;
  onClose: () => void;
  onReversed: () => void;
}

// Board 15e: what is owed again, the receipt that becomes void and the reason, which is required. Mounted only while it is open.
export function ReversePaymentSheet({ payment, onClose, onReversed }: ReversePaymentSheetProps) {
  const insets = useSafeAreaInsets();
  const reverse = useReversePayment(payment.id);
  const [reason, setReason] = useState("");
  return (
    <Modal visible transparent animationType="slide" onRequestClose={onClose}>
      <KeyboardAvoidingView className="flex-1 justify-end" behavior={Platform.OS === "ios" ? "padding" : undefined}>
        <Pressable accessibilityLabel="Cancelar" className="absolute inset-0 bg-text opacity-40" onPress={onClose} />
        <View accessibilityViewIsModal className="gap-3 rounded-t-block bg-background px-6 pt-7" style={{ paddingBottom: insets.bottom + 24 }}>
          <Text variant="section" accessibilityRole="header">
            ¿Revertir el pago de {moneyText(payment.amount)}?
          </Text>
          <Text tone="muted">
            Se vuelven a deber {moneyText(payment.amount)} y el recibo N.º {payment.receiptCode} queda anulado. No se puede deshacer.
          </Text>
          <Input label="Motivo" required value={reason} onChangeText={setReason} maxLength={200} autoCapitalize="sentences" />
          {reverse.error ? (
            <View role="alert" className="rounded-field bg-danger-soft px-4 py-3">
              <Text className="text-danger">{saveErrorText(reverse.error)}</Text>
            </View>
          ) : null}
          <View className="mt-2 flex-row gap-2.5">
            <Button variant="secondary" className="flex-1" onPress={onClose}>
              <ButtonText>Cancelar</ButtonText>
            </Button>
            <Button
              variant="danger"
              className="flex-1"
              isDisabled={!reason.trim() || reverse.isPending}
              onPress={() => reverse.mutate(reason.trim(), { onSuccess: onReversed })}
            >
              {reverse.isPending ? <ButtonSpinner /> : null}
              <ButtonText>Revertir pago</ButtonText>
            </Button>
          </View>
        </View>
      </KeyboardAvoidingView>
    </Modal>
  );
}
