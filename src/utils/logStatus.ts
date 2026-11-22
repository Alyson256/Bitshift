export type LogStatusLevel = "success" | "warning" | "error" | "info";

export function classifyLogLine(line: string): LogStatusLevel {
  const upper = line.trim().toUpperCase();
  if (!upper) return "info";

  // 1. Errors take precedence (e.g. "[!] Service — Failed")
  if (
    upper.includes("[ERRO]") ||
    upper.includes("[ERR]") ||
    upper.includes("[ERROR]") ||
    upper.includes("[FAIL]") ||
    upper.includes("— FAILED") ||
    upper.includes("FAILED") ||
    upper.includes("FALHA") ||
    upper.includes("EXCEÇÃO") ||
    upper.includes("EXCEPTION") ||
    upper.includes("ACCESS DENIED") ||
    upper.includes("ACESSO NEGADO")
  ) {
    return "error";
  }

  // 2. Skipped / Warnings
  if (
    upper.includes("[AVISO]") ||
    upper.includes("[WARN]") ||
    upper.includes("[SKIP]") ||
    upper.includes("[!]") ||
    upper.includes("SKIPPED") ||
    upper.includes("SKIPPING") ||
    upper.includes("IGNORADO") ||
    upper.includes("NOT FOUND") ||
    upper.includes("NÃO ENCONTRADO") ||
    upper.includes("ALREADY") ||
    upper.includes("CANCELAD")
  ) {
    return "warning";
  }

  // 3. Success
  if (
    upper.includes("[OK]") ||
    upper.includes("✓") ||
    upper.includes("SUCESSO") ||
    upper.includes("SUCCESS") ||
    upper.includes("CONCLUÍD") ||
    upper.includes("COMPLETED") ||
    upper.includes("APPLIED")
  ) {
    return "success";
  }

  return "info";
}
