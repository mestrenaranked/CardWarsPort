# CardWars — engenharia reversa para reconstrução mobile

**Etapa mais recente:** o projeto Unity já foi exportado em `../CardWars-Recovered/ExportedProject`, e 1.420 arquivos C# em sintaxe C# 4 foram compilados contra as DLLs originais com zero erros. Leia `PROGRESSO.md`. A importação pelo Unity Editor e o jogo em execução ainda não foram validados.

Análise de 27/11/2026 da pasta local `CW/CardWars`. Resultado: código intermediário e dados recuperados para iniciar a reconstrução. **Não é um APK, um projeto Unity restaurado ou um jogo mobile funcional.**

Atualização: o REA 6.10.1 já foi executado com Node 26.13.1. Os relatórios reais estão em `evidence/rea-verified` e `evidence/rea-core`. A inspeção completa de membros atingiu o limite de representação de 64 MiB e retornou cobertura parcial; a execução focada nos sistemas principais fica separada. O script foi corrigido para Windows PowerShell 5.1: avisos no stderr não interrompem uma execução com código de saída zero, e pacotes já instalados são reutilizados sem nova consulta ao npm.

Abra `RELATORIO.md` para os resultados e `catalogo-mobile.html` para consultar as 416 cartas, em português, com busca e filtros. O catálogo é um único HTML, funciona offline e tem controles adequados para toque. As artes não foram exportadas.

## Conteúdo

| Caminho | Conteúdo |
| --- | --- |
| `RELATORIO.md` | Diagnóstico, evidências, limitações e sequência de reconstrução |
| `data/blueprints/` | 45 tabelas originais, cópias byte a byte |
| `data/cards-localized.json` | 416 cartas com nomes/descrições PT/EN e parâmetros originais |
| `data/decks-grouped.json` | 391 blocos de decks, preservando linhas e atributos |
| `data/localization.json` | Dicionários PT/EN extraídos dos TextAssets |
| `data/text-assets/` | 45 TextAssets extraídos sem alterar bytes |
| `evidence/managed-audit.json` | Tipos, campos, assinaturas, métodos, CIL e regiões de exceção |
| `evidence/core.il` | CIL legível dos sistemas principais e habilidades |
| `evidence/symbols.json` | Índice de símbolos com tokens e RVAs |
| `evidence/callers.json` | Chamadores dos métodos referenciados no CIL |
| `evidence/script-registry.json` | Vínculo entre tabelas de cartas e classes da DLL |
| `evidence/unity-assets.json` | Inventário de objetos serializados, scripts e TextAssets |
| `evidence/validation.json` | Resultado da validação estática |
| `tools/` | Extração reproduzível, auditoria local e execução preparada do REA |

## Reproduzir a análise local

Requer PowerShell 7 com `System.Reflection.Metadata` e Python 3. Os arquivos originais devem continuar em `../CardWars/game`, ou informe `-GameRoot` / `--game` aos extratores. Execute a partir de `CW/CardWars-Reverse`:

```powershell
.\tools\audit-managed.ps1
python .\tools\extract-data.py
python .\tools\build-findings.py
python .\tools\verify.py
```

Essas ferramentas não executam a DLL, não se conectam ao servidor do jogo e não escrevem nos arquivos originais. Os relatórios e cópias em `data` são substituídos ao repetir a extração.

## REA: execução e histórico

Na primeira tentativa, o acesso do terminal ao npm foi negado com `EACCES`, sem instalação local disponível e com Node 24.15.0. Depois da instalação feita pelo usuário, o pacote oficial foi encontrado no cache e executado diretamente com Node 26.13.1.

O script foi testado com o REA e com um processo de teste no Windows PowerShell 5.1 que emite aviso e retorna códigos 0 e 7. Execute:

```powershell
.\tools\run-rea.ps1
```

Ele usa o pacote oficial `rea-agents@6.10.1`, lê `Assembly-CSharp.dll` com `inspect-managed-artifact` e `inspect-managed-members` e salva os resultados em `evidence/rea/`. A inspeção de membros seleciona sete tipos centrais por padrão para evitar o limite encontrado na varredura completa; altere `-TypeNames` para outras seleções. Não executa `setup`, não edita a configuração global do agente e não requer Hopper/Ghidra para essas duas operações gerenciadas. Nenhum resultado do extrator local é apresentado como saída do REA.

Fontes oficiais consultadas:

- https://github.com/morluto/rea
- https://github.com/morluto/rea/blob/main/docs/getting-started/cli.md
- https://raw.githubusercontent.com/morluto/rea/main/package.json
