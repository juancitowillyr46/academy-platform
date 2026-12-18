import type { ComponentProps } from "react";
import { View } from "react-native";

import { Input } from "@/shared/ui/input";

import { DuplicateNotice, isDuplicatePhone } from "./duplicate-notice";

/** Duplicate availability is a warning card; malformed phone input stays a field error. */
export function PhoneField({ error, ...props }: ComponentProps<typeof Input>) {
  const duplicate = isDuplicatePhone(error);
  return (
    <View className="gap-3">
      <Input {...props} error={duplicate ? undefined : error} />
      {duplicate ? <DuplicateNotice kind="phone" /> : null}
    </View>
  );
}
