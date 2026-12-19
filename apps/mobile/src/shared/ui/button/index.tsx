// Based on the gluestack-ui v5 NativeWind v5 template (see apps/mobile/CLAUDE.md),
// restyled with the design system of docs/conventions.md 6.5.
import { createButton } from "@gluestack-ui/core/button/creator";
import { UIIcon } from "@gluestack-ui/core/icon/creator";
import {
  tva,
  useStyleContext,
  withStyleContext,
  type VariantProps,
} from "@gluestack-ui/utils/nativewind-utils";
import { styled } from "nativewind";
import React from "react";
import { ActivityIndicator, Pressable, Text, View } from "react-native";

import { typeScale } from "../text/styles";

const SCOPE = "BUTTON";
const Root = withStyleContext(Pressable, SCOPE);
const StyledUIIcon = styled(UIIcon, { className: "style" });

const UIButton = createButton({
  Root,
  Text,
  Group: View,
  Spinner: ActivityIndicator,
  Icon: StyledUIIcon,
});

// Heights: primary 52, secondary and danger 48, text button at least 44 (touch target).
const buttonStyle = tva({
  base: "flex-row items-center justify-center gap-2 rounded-field px-5 data-[disabled=true]:opacity-40",
  variants: {
    variant: {
      primary: "h-13 bg-primary data-[active=true]:opacity-90",
      secondary: "h-12 bg-primary-soft data-[active=true]:opacity-80",
      text: "min-h-11 px-2 data-[active=true]:opacity-60",
      danger: "h-12 bg-danger-soft data-[active=true]:opacity-80",
    },
  },
});

const buttonTextStyle = tva({
  base: "font-bold",
  parentVariants: {
    variant: {
      primary: "text-button text-on-primary",
      secondary: "text-section text-primary",
      text: "text-body-sm text-primary",
      danger: "text-section text-danger",
    },
  },
}, typeScale);

const buttonIconStyle = tva({
  base: "pointer-events-none h-5 w-5 shrink-0 fill-none",
  parentVariants: {
    variant: {
      primary: "text-on-primary",
      secondary: "text-primary",
      text: "text-primary",
      danger: "text-danger",
    },
  },
});

type ButtonProps = Omit<React.ComponentPropsWithoutRef<typeof UIButton>, "context"> &
  VariantProps<typeof buttonStyle> & { className?: string };

const Button = React.forwardRef<React.ComponentRef<typeof UIButton>, ButtonProps>(function Button(
  { className, variant = "primary", ...props },
  ref,
) {
  return (
    <UIButton
      ref={ref}
      {...props}
      className={buttonStyle({ variant, class: className })}
      context={{ variant }}
    />
  );
});

type ButtonTextProps = React.ComponentPropsWithoutRef<typeof UIButton.Text> & { className?: string };

const ButtonText = React.forwardRef<React.ComponentRef<typeof UIButton.Text>, ButtonTextProps>(
  function ButtonText({ className, ...props }, ref) {
    const { variant } = useStyleContext(SCOPE);
    return (
      <UIButton.Text
        ref={ref}
        {...props}
        className={buttonTextStyle({ parentVariants: { variant }, class: className })}
      />
    );
  },
);

const ButtonSpinner = UIButton.Spinner;

type ButtonIconProps = React.ComponentPropsWithoutRef<typeof UIButton.Icon> & {
  className?: string;
  as?: React.ElementType;
};

const ButtonIcon = React.forwardRef<React.ComponentRef<typeof UIButton.Icon>, ButtonIconProps>(
  function ButtonIcon({ className, ...props }, ref) {
    const { variant } = useStyleContext(SCOPE);
    return (
      <UIButton.Icon
        ref={ref}
        {...props}
        className={buttonIconStyle({ parentVariants: { variant }, class: className })}
      />
    );
  },
);

export { Button, ButtonIcon, ButtonSpinner, ButtonText };
