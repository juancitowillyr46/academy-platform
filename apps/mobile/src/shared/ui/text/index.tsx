import type { VariantProps } from "@gluestack-ui/utils/nativewind-utils";
import React from "react";
import { Text as RNText } from "react-native";

import { textStyle } from "./styles";

type TextProps = React.ComponentProps<typeof RNText> & VariantProps<typeof textStyle>;

const Text = React.forwardRef<React.ComponentRef<typeof RNText>, TextProps>(function Text(
  { className, variant = "body", tone = "default", ...props },
  ref,
) {
  return <RNText className={textStyle({ variant, tone, class: className })} {...props} ref={ref} />;
});

Text.displayName = "Text";
export { Text };
