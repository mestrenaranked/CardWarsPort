# Progresso em 27/11/2026 — recuperação do projeto

## Atualização: licença ativada e compilação no Unity

O usuário abriu e ativou o Unity 2017.4.40f1. O log do Editor confirmou a abertura de `CardWars-Recovered/ExportedProject`, e o próprio Unity produziu `Library/ScriptAssemblies/Assembly-CSharp.dll` sem erros C# registrados no ponto observado. A primeira importação de texturas ainda estava em andamento. Isso comprova a compilação pelo Editor; não comprova que todas as importações terminaram nem que o jogo já roda.

Foi instalado `Assets/Editor/CardWarsRecoveryValidation.cs`, cuja fonte também foi compilada contra as DLLs do Editor sem erros nem avisos. Quando a importação e recompilação terminarem, ele registra uma verificação em `ExportedProject/RecoveryValidation/editor-validation.json`. Também pode ser executado pelo menu `CardWars > Run Recovery Validation`. O teste apenas consulta tipos carregados, cenas de build e diretórios de ferramentas; não entra em Play Mode, não altera cenas/configurações nem realiza chamadas de rede. O arquivo `evidence/editor-import-progress.json` registra a observação intermediária sem incluir os dados pessoais presentes no log de ativação.

O próximo teste de gameplay continua pendente até o fim dessa importação. O resultado automático deve ser lido antes de considerar o projeto pronto para Play Mode ou Android.

O AssetRipper 2.0.0 exportou o projeto Unity em `../CardWars-Recovered/ExportedProject`. A exportação concluiu as 9.470 coleções e a etapa de pós-processamento. A versão do projeto é 2017.4.40f1.

O ILSpy 11.2.0.10050 recuperou 1.420 arquivos C#. Para compatibilidade com o projeto antigo, a cópia ativa é `recovered-source/Assembly-CSharp-Legacy`, gerada com C# 4. O ILSpy ainda introduziu uma variável local por referência na coroutine `NcDrawFpsRect.FPS`; ela foi convertida para atribuição direta a `this.color`, sem alterar a escolha de cor. A cópia inicial em `recovered-source/Assembly-CSharp` usa C# 7.3 e foi mantida como referência; não é a fonte integrada no projeto final.

## Verificação

`evidence/source-compilation.json` registra a compilação da cópia C# 4 contra as 59 DLLs de referência originais: **sucesso, zero erros e 324 avisos**. O teste não carregou nem executou a DLL resultante, não usou o Unity Editor e não validou Android ou gameplay.

`tools/integrate-scripts.py` integrou as 1.420 fontes no projeto exportado, mapeando diretórios de namespace e preservando os 1.388 arquivos `.meta` existentes. O backup dos scripts anteriores está em `../CardWars-Recovered/AuxiliaryFiles/AssetRipperScriptSources.zip`. `evidence/script-integration.json` registra os hashes antes/depois.

`tools/audit-export.py` verifica a existência das cenas de build, duplicatas de GUID e referências de script nas cenas/prefabs/assets. Referências a `f5f67c52d1564df4a8936ccd202a3bd8` são do uGUI fornecido pelo Editor, conforme https://github.com/AssetRipper/AssetRipper/issues/1813 . Essa classificação não confirma a resolução real pelo Editor. Leia `evidence/unity-project-audit.json` para o resultado atualizado.

## Próximo requisito real

Agora é necessário o Unity Editor para importar e testar o projeto. A primeira tentativa deve usar 2017.4.40f1, correspondente à build. A instalação e eventual ativação precisam ser concluídas no computador. A primeira validação é no PC; não instalar os módulos Android antigos nessa etapa.

Depois de importar, testar `StartupScene`, menu, escolha de deck, partida contra IA, resultado e save/load. Só então migrar as APIs e plugins antigos para a versão escolhida para Android.

## Ferramentas reproduzíveis adicionadas

- `tools/decompile-project.ps1`: exporta C# pelo motor do ILSpy sem executar o jogo. Use destino novo/vazio. O padrão de linguagem é C# 4.
- `tools/check-recovered-source.ps1`: compila estaticamente a fonte recuperada contra as DLLs originais e grava os diagnósticos.
- `tools/integrate-scripts.py`: integração com backup e preservação de `.meta`, executável uma única vez por exportação.
- `tools/audit-export.py`: auditoria estática do projeto Unity exportado.

O relatório inicial `RELATORIO.md` foi mantido como registro das descobertas. Este arquivo e os relatórios JSON novos descrevem a etapa mais recente.
