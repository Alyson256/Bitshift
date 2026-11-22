import { COMMON_TRANSLATIONS } from "./common";
import { OVERVIEW_TRANSLATIONS } from "./overview";
import { PCBOOST_TRANSLATIONS } from "./pcboost";
import { SETTINGS_TRANSLATIONS } from "./settings";
import { TWEAKS_TRANSLATIONS } from "./tweaks";
import type { Language, TranslationDictionary, TranslationEntry } from "./types";

export type { Language, TranslationDictionary, TranslationEntry };

export const TRANSLATIONS: TranslationDictionary = {
  ...COMMON_TRANSLATIONS,
  ...OVERVIEW_TRANSLATIONS,
  ...PCBOOST_TRANSLATIONS,
  ...SETTINGS_TRANSLATIONS,
  ...TWEAKS_TRANSLATIONS,
};

export function getTranslation(key: string, lang: Language): string {
  const entry = TRANSLATIONS[key];
  if (!entry) return key;
  return entry[lang] || entry.pt || key;
}
