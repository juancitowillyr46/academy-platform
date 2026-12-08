import { Linking, Pressable, View } from "react-native";

import { MailIcon, PhoneIcon, WhatsAppIcon } from "@/shared/ui/icons";

/** Small round button beside a phone or an email: 34 visible, 44 of touch area (6.5). */
function ContactButton({ label, url, children }: { label: string; url: string; children: React.ReactNode }) {
  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={label}
      onPress={() => void Linking.openURL(url)}
      hitSlop={5}
      className="h-8.5 w-8.5 items-center justify-center rounded-full bg-surface active:opacity-60"
    >
      {children}
    </Pressable>
  );
}

export function PhoneButtons({ name, phone }: { name: string; phone: string }) {
  return (
    <View className="flex-row gap-2.5">
      <ContactButton label={`Llamar a ${name}`} url={`tel:${phone}`}>
        <PhoneIcon size={16} />
      </ContactButton>
      <ContactButton label={`Escribir por WhatsApp a ${name}`} url={`https://wa.me/${phone.replace(/\D/g, "")}`}>
        <WhatsAppIcon size={16} />
      </ContactButton>
    </View>
  );
}

export function EmailButton({ name, email }: { name: string; email: string }) {
  return (
    <ContactButton label={`Escribir un correo a ${name}`} url={`mailto:${email}`}>
      <MailIcon size={16} />
    </ContactButton>
  );
}
