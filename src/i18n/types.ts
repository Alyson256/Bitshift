export type Language = "pt" | "en";

export interface TranslationEntry {
  pt: string;
  en: string;
}

export type TranslationDictionary = Record<string, TranslationEntry>;
