import Svg, { Circle, Path } from "react-native-svg";

import { type IconTone, useThemeColor } from "@/shared/theme/colors";

// Line icons of the design system (6.5): 24 × 24 grid, 2 px stroke, round ends; color from a theme tone.
interface IconProps {
  tone?: IconTone;
  size?: number;
}

function Icon({ tone = "text", size = 24, children }: IconProps & { children: React.ReactNode }) {
  const color = useThemeColor(tone);
  return (
    <Svg width={size} height={size} viewBox="0 0 24 24" fill="none" stroke={color} strokeWidth={2} strokeLinecap="round" strokeLinejoin="round">
      {children}
    </Svg>
  );
}

export const HomeIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M3 11l9-7 9 7" />
    <Path d="M5 10v10h14V10" />
  </Icon>
);

export const SearchIcon = (props: IconProps) => (
  <Icon {...props}>
    <Circle cx={11} cy={11} r={7} />
    <Path d="M20 20l-3.5-3.5" />
  </Icon>
);

export const MoreIcon = (props: IconProps) => (
  <Icon {...props}>
    <Circle cx={5} cy={12} r={1} />
    <Circle cx={12} cy={12} r={1} />
    <Circle cx={19} cy={12} r={1} />
  </Icon>
);

export const PlusIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M12 5v14M5 12h14" />
  </Icon>
);

export const BackIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M15 5l-7 7 7 7" />
  </Icon>
);

export const ChevronIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M9 5l7 7-7 7" />
  </Icon>
);

export const PhoneIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M5 4h4l2 5-2.5 1.5a11 11 0 005 5L15 13l5 2v4a2 2 0 01-2 2A16 16 0 013 6a2 2 0 012-2" />
  </Icon>
);

export const ChatIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M21 11.5a8.5 8.5 0 01-12.4 7.6L3 21l1.9-5.6A8.5 8.5 0 1121 11.5z" />
  </Icon>
);

export const WhatsAppIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M3 21l1.65-4.8A9 9 0 1112 21a9 9 0 01-4.4-1.15L3 21z" />
    <Path d="M9 8.5c-.8.8-.8 2.2.6 4.1 1.4 1.9 3.1 3.1 4.6 3.1.8 0 1.5-.7 1.5-1.3l-2-1-1 1c-1.2-.5-2.3-1.6-2.8-2.8l1-1-1-2.100z" />
  </Icon>
);

export const MailIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M3 7a2 2 0 012-2h14a2 2 0 012 2v10a2 2 0 01-2 2H5a2 2 0 01-2-2V7z" />
    <Path d="M4 7l8 6 8-6" />
  </Icon>
);

export const AlertIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M12 3l10 18H2L12 3z" />
    <Path d="M12 10v4" />
    <Path d="M12 17.5v.01" />
  </Icon>
);

export const PlayersIcon = (props: IconProps) => (
  <Icon {...props}>
    <Circle cx={9} cy={8} r={3.5} />
    <Path d="M2.5 20a6.5 6.5 0 0113 0" />
    <Path d="M16 4.5a3.5 3.5 0 010 7" />
    <Path d="M18 14.5a6.5 6.5 0 013.5 5.5" />
  </Icon>
);

/** One person: the "Datos del jugador" section and the players list (boards 4 and 5). */
export const PersonIcon = (props: IconProps) => (
  <Icon {...props}>
    <Circle cx={12} cy={8} r={4} />
    <Path d="M4 21c1.5-4 4.5-6 8-6s6.5 2 8 6" />
  </Icon>
);

/** Cancel and go back (boards 8 and 9), and clear a text field. */
export const CloseIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M6 6l12 12M18 6L6 18" />
  </Icon>
);

/** Date fields (6.5): opens the calendar. */
export const CalendarIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M5 5h14a1 1 0 011 1v13a1 1 0 01-1 1H5a1 1 0 01-1-1V6a1 1 0 011-1z" />
    <Path d="M4 10h16M8 3v4M16 3v4" />
  </Icon>
);

/** The chosen option of a selector (6.5). */
export const CheckIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M5 12.5l4.5 4.5L19 7.5" />
  </Icon>
);

/** The academy: tab Academia and the "Tu academia" section (board 18). */
export const ShieldIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M12 3l8 3v6c0 4.5-3.4 8.2-8 9-4.6-.8-8-4.5-8-9V6l8-3z" />
  </Icon>
);

/** A field that opens a list (6.5 "Selector"). */
export const DownIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M6 9l6 6 6-6" />
  </Icon>
);

/** Charges and payments: tab Cobros and what a player owes (boards 5 and 14). */
export const WalletIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M5 6h14a2 2 0 012 2v9a2 2 0 01-2 2H5a2 2 0 01-2-2V8a2 2 0 012-2z" />
    <Path d="M3 10h18M16 15h2" />
  </Icon>
);

export const InfoIcon = (props: IconProps) => (
  <Icon {...props}>
    <Circle cx={12} cy={12} r={9} />
    <Path d="M12 11v5M12 8h.01" />
  </Icon>
);

/** A player's data in the academy: position, join date, league card (board 5, HU-02.19). */
export const ShirtIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M9 3l-5 3 2 4 2-1v12h8V9l2 1 2-4-5-3c-.5 1.5-1.7 2.5-3 2.5S9.5 4.5 9 3z" />
  </Icon>
);

/** Write something that is missing, such as the data consent from the player file (board 5, HU-02.21). */
export const EditIcon = (props: IconProps) => (
  <Icon {...props}>
    <Path d="M14 3H6a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2v-6" />
    <Path d="M17.5 2.5a2.1 2.1 0 0 1 3 3L13 13l-4 1 1-4z" />
  </Icon>
);
