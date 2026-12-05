const preset = require("jest-expo/jest-preset");

// gluestack-ui, NativeWind and react-native-css ship untranspiled code, so Jest must transform them.
const [nodeModules, ...rest] = preset.transformIgnorePatterns;

module.exports = {
  preset: "jest-expo",
  setupFiles: ["<rootDir>/jest.setup.js"],
  moduleNameMapper: { "[.]css$": "<rootDir>/__mocks__/style.js" },
  transformIgnorePatterns: [
    nodeModules.replace("standard-navigation", "standard-navigation|@gluestack-ui|nativewind|react-native-css"),
    ...rest,
  ],
};
