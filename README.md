# CardWars-Port

Recuperação de uma build Unity de Card Wars e preparação para uma versão Android funcional.

## Estado deste checkpoint

- Projeto recuperado com 11 cenas, 1.511 prefabs e 1.420 arquivos C#.
- Código C# 4 compilado contra as DLLs originais com zero erros.
- O Unity 2017.4.40f1 também gerou `Assembly-CSharp.dll` durante a primeira importação, sem erros C# registrados no ponto verificado.
- A importação inicial dos recursos ainda estava em andamento ao criar este checkpoint.
- Menu, partida, salvamento e APK ainda não foram validados em execução.

## Abrir o projeto

1. Usar Unity **2017.4.40f1** para a primeira validação: https://unity.com/releases/editor/whats-new/2017.4.40f1 .
2. Abrir a raiz deste repositório, que contém `Assets` e `ProjectSettings`.
3. Aguardar a primeira importação. O clone não inclui o cache `Library`; cada computador precisa gerá-lo.
4. Depois da importação, consultar `RecoveryValidation/editor-validation.json`, gerado pelo verificador do Editor, ou usar `CardWars > Run Recovery Validation`.
5. O primeiro fluxo a testar é `Assets/Scene/Scenes/StartupScene.unity` → menu → deck → partida contra IA.

A versão antiga é um ponto de validação da recuperação. A adaptação para Android atual, SDK/JDK, plugins e dependências de servidor são etapas posteriores.

## Organização

| Pasta | Conteúdo |
| --- | --- |
| `Assets/`, `ProjectSettings/`, `Packages/` | Cenas, recursos, scripts e configurações recuperados |
| `Analysis/` | Relatórios, tabelas extraídas, evidências e ferramentas de reconstrução |
| `RecoverySnapshot.json` | Estado de validação registrado neste checkpoint |

Os scripts em `Analysis/tools` preservam o fluxo original de recuperação; alguns padrões de caminho se referem à estrutura local `CW` e precisam de parâmetros/ajustes em outro computador. Para trabalhar no jogo recuperado, abra a raiz do repositório.

Os `.meta` do Unity são versionados para preservar as referências. Caches, instaladores, saves, dados de ativação e logs locais não fazem parte deste repositório.
