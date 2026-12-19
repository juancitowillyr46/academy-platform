// Shared by the mobile app and the web: error codes with their Spanish messages (HU-10.04).
export { errorMessages } from "./errors/messages";
export { fieldErrors, toUserMessage, type ApiProblem } from "./errors/problem";
export { municipalities, searchMunicipalities, findMunicipality, type Municipality } from "./municipalities";
export { handlesMoney, reversesPayments, roleLabel, roleLabels, seesCollections } from "./roles";
export { allocatePayment, allocationState, isValidAllocation } from "./payments";
export { birthDateText, dayText, shortDate, timeText } from "./dates";
export { documentText, moneyInput, moneyText, phoneInput, phoneText, shortMoneyText } from "./formats";
export { DATA_POLICY_VERSION } from "./consent";
