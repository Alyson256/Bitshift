import type { BatScriptMode, SystemTweak } from "../types/bitshift";

function buildBatScript(selectedTweaks: SystemTweak[], mode: BatScriptMode): string {
  const isUndo = mode === "undo";
  const orderedTweaks = isUndo ? [...selectedTweaks].reverse() : selectedTweaks;

  let script = `@echo off\r\n`;
  script += `setlocal EnableExtensions EnableDelayedExpansion\r\n`;
  script += `chcp 65001 >nul 2>&1\r\n`;
  script += `title ${
    isUndo
      ? "Bitshift - Windows 11 Registry Restore (Undo)"
      : "Bitshift - Windows 11 Native Optimizer"
  }\r\n\r\n`;

  script += `:: ============================================================\r\n`;
  script += `:: ${
    isUndo
      ? "BITSHIFT - WINDOWS 11 UNDO / REGISTRY RESTORE SCRIPT"
      : "BITSHIFT - WINDOWS 11 MASTER OPTIMIZATION SCRIPT"
  }\r\n`;
  script += `:: Gerado em: ${new Date().toLocaleString("pt-BR")}\r\n`;
  script += `:: Total: ${orderedTweaks.length} ${
    isUndo ? "Ajustes para Reversao" : "Ajustes de Sistema"
  }\r\n`;
  script += `:: ============================================================\r\n\r\n`;

  script += `:: Verificando privilegios de Administrador\r\n`;
  script += `net session >nul 2>&1\r\n`;
  script += `if %errorlevel% neq 0 (\r\n`;
  script += `    echo [!] Solicitando privilegios de Administrador...\r\n`;
  script += `    powershell -Command "Start-Process '%~f0' -Verb RunAs"\r\n`;
  script += `    exit /b\r\n`;
  script += `)\r\n\r\n`;

  script += `echo ============================================================\r\n`;
  script += `echo ${
    isUndo
      ? "       BITSHIFT - REVERSAO DE REGISTRO DO WINDOWS 11        "
      : "           BITSHIFT - OTIMIZACAO DO WINDOWS 11              "
  }\r\n`;
  script += `echo ============================================================\r\n`;
  script += `echo [*] ${
    isUndo
      ? "Iniciando restauracao dos valores originais do registro..."
      : "Iniciando aplicacao das diretivas selecionadas..."
  }\r\n`;
  script += `echo.\r\n\r\n`;

  if (orderedTweaks.length > 0) {
    if (!isUndo) {
      script += `:: --- ETAPA 0: PONTO DE RESTAURACAO AUTOMATICO ---\r\n`;
      script += `echo [>] Criando Ponto de Restauracao automatico do Windows (Bitshift)...\r\n`;
      script += `powershell -NoProfile -ExecutionPolicy Bypass -Command "Enable-ComputerRestore -Drive 'C:\\' -ErrorAction SilentlyContinue; Checkpoint-Computer -Description 'Bitshift Pre-Tweaks Backup' -RestorePointType 'MODIFY_SETTINGS' -ErrorAction SilentlyContinue" >nul 2>&1\r\n\r\n`;
    }

    script += `:: --- ETAPA 1: ${
      isUndo ? "REVERSAO DOS AJUSTES SELECIONADOS" : "AJUSTES DO SISTEMA"
    } ---\r\n`;
    orderedTweaks.forEach((tweak) => {
      if (isUndo) {
        script += `echo [<<] Revertendo: ${tweak.title}...\r\n`;
        const undoCmds = tweak.undoCommands ?? [];
        if (undoCmds.length === 0) {
          script += `echo [!] Nenhuma diretiva de reversao definida para: ${tweak.title}\r\n`;
        } else {
          undoCmds.forEach((cmd) => {
            script += `${cmd}\r\n`;
          });
        }
      } else {
        script += `echo [>] Aplicando: ${tweak.title}...\r\n`;
        tweak.commands.forEach((cmd) => {
          script += `${cmd}\r\n`;
        });
      }
    });
    script += `echo.\r\n`;
  } else {
    script += `echo [!] Nenhum ajuste selecionado no momento.\r\n`;
    script += `echo.\r\n`;
  }

  script += `:: --- ETAPA 2: ATUALIZANDO EXPLORER E CACHE ---\r\n`;
  script += `echo [>] Reiniciando Windows Explorer para aplicar alteracoes visuais...\r\n`;
  script += `taskkill /f /im explorer.exe >nul 2>&1\r\n`;
  script += `start explorer.exe >nul 2>&1\r\n\r\n`;

  script += `echo ============================================================\r\n`;
  script += `echo [*] ${
    isUndo
      ? "Restauracao dos estados originais concluida pelo Bitshift!"
      : "Otimizacoes concluidas com sucesso pelo Bitshift!"
  }\r\n`;
  script += `echo [*] Recomendado reiniciar o computador para efeito pleno.\r\n`;
  script += `echo ============================================================\r\n`;
  script += `pause\r\n`;

  return script;
}

export function generateBatScript(selectedTweaks: SystemTweak[]): string {
  return buildBatScript(selectedTweaks, "apply");
}

export function generateUndoBatScript(selectedTweaks: SystemTweak[]): string {
  return buildBatScript(selectedTweaks, "undo");
}
