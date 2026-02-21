@echo off
title Criando Estrutura do Projeto - Supply Wave
echo ============================================
echo   Supply Wave - Strategic Logistics Intelligence
echo   Criando estrutura de pastas e arquivos...
echo ============================================
echo.

REM --- Caminho base do projeto (dentro da pasta atual) ---
SET "BASE_DIR=%CD%\Supply Wave"

REM --- Criar pasta raiz ---
echo Criando pasta raiz em:
echo %BASE_DIR%
mkdir "%BASE_DIR%"

REM --- Criar subpastas principais ---
echo Criando subpastas...
mkdir "%BASE_DIR%\Data"
mkdir "%BASE_DIR%\Data\Raw"
mkdir "%BASE_DIR%\Data\Refined"

mkdir "%BASE_DIR%\Scripts"
mkdir "%BASE_DIR%\PBIX"
mkdir "%BASE_DIR%\Images"
mkdir "%BASE_DIR%\Docs"

REM --- Criar arquivos iniciais ---
echo Criando arquivos iniciais...
echo # Supply Wave - Strategic Logistics Intelligence > "%BASE_DIR%\README.md"
echo Estrutura inicial criada automaticamente em %DATE% %TIME% >> "%BASE_DIR%\README.md"

echo.
echo ============================================
echo   Estrutura criada com sucesso!
echo   Caminho: %BASE_DIR%
echo ============================================
pause