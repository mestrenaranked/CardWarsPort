# CardWars: resultado da engenharia reversa inicial

> Atualização posterior em 27/11/2026: o usuário instalou Node/REA e o problema de avisos nativos no Windows PowerShell foi corrigido. O REA 6.10.1 executou a inspeção real da DLL; os relatórios estão em `evidence/rea-verified` e `evidence/rea-core`. A inspeção geral de membros retornou cobertura parcial por limite de representação de 64 MiB, por isso o script agora seleciona sete tipos centrais por padrão. As menções abaixo ao REA não executado descrevem o estado da primeira análise, não o estado atual. Ainda não há reconstrução C# compilável nem APK.

## Diagnóstico

A pasta contém uma build Unity para Windows, não o projeto de desenvolvimento. O jogo está em `CardWars/game`; o executável externo `CardWars/CardWars.exe` não foi executado nem identificado em profundidade. A versão encontrada no cabeçalho de `globalgamemanagers` é **Unity 2017.4.40f1**.

A lógica está em `CardWars_Data/Managed/Assembly-CSharp.dll`, com metadados .NET/Mono legíveis. Não foi necessário analisar código nativo do UnityPlayer para recuperar essa lógica. Há 2.112 tipos e 14.368 definições de métodos; 13.787 têm corpo CIL e todos esses corpos foram decodificados sem erro. Os demais não têm RVA de corpo; isso não significa falha de extração.

**Viabilidade:** há material substancial para reconstruir o jogo. O caminho proposto é restaurar um projeto Unity, validar a partida original e adaptar/compilar para Android. Isso é uma recomendação técnica baseada na estrutura encontrada, não prova de que o jogo já possa ser recompilado. Ainda faltam recuperar objetos visuais, reconstruir referências de cena/prefab e transformar CIL em código editável e compilável.

O REA não rodou: o terminal não conseguiu baixar o pacote do npm (`EACCES`). A documentação oficial foi consultada e o procedimento está preparado em `tools/run-rea.ps1`. A auditoria concluída foi feita por um leitor estático local separado, identificado em seus relatórios como **ManagedAudit (local fallback; NOT REA)**.

## Material efetivamente recuperado

| Item | Quantidade | Evidência |
| --- | ---: | --- |
| Tabelas JSON originais | 45 | `evidence/blueprints.json`, com SHA-256 |
| Criaturas | 341 | `db_Creatures.json` |
| Feitiços | 48 | `db_Spells.json` |
| Construções | 27 | `db_Buildings.json` |
| Cartas nessas três tabelas | 416 | `data/cards-localized.json` |
| Líderes | 72 | `db_Leaders.json` |
| Blocos de decks | 391 | `data/decks-grouped.json` |
| Linhas da tabela de decks | 15.317 | Não são 15.317 decks: linhas vazias continuam o bloco anterior |
| Missões | 346 | `db_Quest.json` |
| TextAssets | 45 | `evidence/unity-assets.json` |
| Classes distintas referidas por ScriptName | 201 | `evidence/script-registry.json` |
| Vínculos de ScriptName encontrados | 488 | Todos resolvem para um tipo na DLL |

Os arquivos do jogo interno totalizam 2.905.694.063 bytes, em 601 arquivos. Isso não estima o tamanho final do aplicativo Android. Os grandes `.resS` contêm recursos ainda não convertidos; não devem ser copiados indiscriminadamente para um APK.

Todos os 416 nomes de cartas foram resolvidos em português. Os textos são UTF-8; os bytes originais foram preservados. Nas descrições normalizadas, substituímos apenas marcadores cujos nomes correspondem diretamente a campos da tabela, como `<val1>`; expressões contextuais restantes precisam de um formatador em runtime. Os valores são de base, não resultados finais após nível, fusão, buffs ou regras de missão. `db_Cards.json` contém 31 registros auxiliares e não representa o catálogo principal.

## Regras comprovadas e pontos de entrada

Tokens são identificadores de metadados da DLL, não endereços de memória. `evidence/core.il` permite localizar os métodos abaixo; `managed-audit.json` preserva seus offsets, assinaturas e referências.

| Constatação | Evidência local |
| --- | --- |
| Dois jogadores, quatro pistas e cinco cartas iniciais | Constantes `MAX_PLAYERS=2`, `LANE_COUNT=4`, `CARDS_TO_DEAL=5` em `GameState`; `Setup` contém o código de distribuição |
| Limite de sete cartas na mão | `GameState.MAX_HAND=7`; `DrawCard`, token `0x06000F6D`, retorna sem comprar quando a contagem é >= 7 ou o deck está vazio |
| Duas posições de carta por pista, com criatura e construção verificadas separadamente | `GameState.StartTurn` percorre quatro pistas e duas posições; `CanPlayCard`, token `0x06000F67`, verifica ocupação por tipo |
| Pistas adversárias usam orientação espelhada | Construtor de `GameState`: atribui `OpponentLane` com índice `3 - laneIndex` |
| Regras de jogada específicas por habilidade | `CardForm.CanPlay`, token `0x060002EF`, resolve a classe e invoca `CanPlay` por reflexão |
| Atualização de estados e compra na abertura do turno | `GameState.StartTurn`, token `0x06000FD4`: reseta estados, chama hooks das cartas e compra quando há deck |
| Contadores e estados individuais de carta | `Moved`, `Flooped`, `Helpless`, `Protected`, `Fresh`, `Used`, lidos no mesmo método |
| Pontos mágicos iniciais e limite configurados | `db_Parameters`: `Starting_Magic_Points=2`, `Max_Magic_Points=10`; consumidos por `ParametersManager+<Load>c__Iterator0.MoveNext`, token `0x06003611` |
| Regras configuráveis de deck | `Min_Cards_In_Deck=10`, `Max_Duplicates_In_Deck=4`; validação em `PlayerDeckManager.CheckValidity`, token `0x060018C1` |
| Fases explícitas de preparação, combate, habilidades e resultados | Enum `BattlePhase`: 53 valores; máquina de apresentação em `BattlePhaseManager` |
| Anel de timing configurado por líder | `db_Leaders`: áreas de acerto/crítico, tempo de giro, modificador crítico; entrada de toque em `CWBattleRingTapDelegate` |

Essas constatações não comprovam ainda a fórmula completa de dano nem a ordem de todos os efeitos. Não se deve substituir o combate por ATK versus DEF sem reconstruir hooks, alvos, estados, timing e habilidades. O método `SetMagicPoints` apenas atribui um valor; o limite da tabela não implica, por si só, que toda atribuição seja limitada a 10.

## Arquitetura encontrada

| Sistema | Classes e dados relevantes | Tratamento para mobile |
| --- | --- | --- |
| Estado de partida | `GameState`, `Lane`, `CardItem`, `CardForm`, `Deck` | Recuperar modelo sem dependência da interface; validar comandos e transições |
| Turnos e apresentação | `BattlePhaseManager`, `BattleManagerScript` | Reconstituir fluxo e ligação às animações |
| Cartas e efeitos | `CardScript`, 201 classes de ScriptName, `db_FloopActions` | Manter registro explícito de habilidades, alvo e ordem de execução |
| IA | `AIDeckManager`, métodos `ScoreBoard`, `EvaluateLanePlacement` | Recuperar decisões e avaliação; comparar situações fixas |
| Campanha | `db_Quest`, condições, drops, decks, mapas | Reutilizar tabelas e reconstruir progressão |
| Coleção e fusão | `PlayerDeckManager`, `db_Fusion`, `db_RankUp` | Restaurar inventário, requisitos e economia local |
| Interface | Classes `CW*`, NGUI, delegates de toque/arrasto/long press | Recriar prefabs e ajustar resolução, área segura e gestos |
| Persistência | `PlayerInfoScript.Serialize/Deserialize`, `Save/Load`, cloud | Recuperar schema e implementar save versionado com gravação atômica |
| Serviços | `SQServer`, `SQWebFileServer`, `TFServer`, multiplayer | Isolar por interfaces; implementar caminho local para o MVP offline |

Já há código de interação por toque, como `CWDeckLongPressZoom`, `CWTBTapToBringForward` e `CWBattleRingTapDelegate`. Isso favorece reaproveitar o comportamento, mas não prova que os prefabs desta build estejam prontos para Android.

## Rede e salvamento

`StreamingAssets/server_settings.json` aponta para `http://cardwars.retroretreat.net/`. A disponibilidade desse servidor não foi testada. Não se deve concluir que está desativado, nem que fornece tudo que uma versão mobile precisaria.

O CIL contém operações de login, horário, salvamento remoto, matchmaking, ranking e torneios. Exemplo verificável: `TFServer.PostToJSON`, token `0x06002014`, prepara um POST de formulário e chama `System.Net.WebClient.UploadStringAsync`. Seu modo `shortCircuitRequests` devolve um erro 503; portanto, ativá-lo não equivale a criar um modo offline funcional.

O primeiro port deve preservar uma partida local contra IA e persistência local. Inicialização, retomada e derrota/vitória precisam avançar sem aguardar callbacks remotos. Multiplayer e cloud ficam fora desse primeiro marco até serem implementados e testados. Não foram alteradas contas, saves existentes ou o servidor configurado.

## Plano executável de reconstrução

1. **Completar a análise com REA.** Usar Node compatível e `tools/run-rea.ps1`; comparar tipos, métodos e CIL com a auditoria local. Aceite: relatórios REA válidos, identidade da mesma DLL e divergências documentadas.
2. **Restaurar o projeto Unity.** Recuperar cenas, prefabs, texturas, materiais, modelos, animações, áudio e referências a MonoScripts com um extrator de projeto Unity compatível. Decompilar CIL para C# editável e resolver referências antigas. Aceite: projeto abre e compila; cenas essenciais e cartas sem referências ausentes. As ferramentas para essa recuperação completa ainda não estão instaladas aqui.
3. **Validar uma partida no computador.** Menu → seleção de líder/deck → paisagens → compra/invocação → FLOOP → ataque/defesa por timing → resultado → save/load. Aceite: uma partida completa, com casos fixos comparados ao original.
4. **Fechar dependências do modo offline.** Restaurar novo jogador, inventário, progressão e retomada com adaptadores locais. Aceite: abrir, jogar, salvar, fechar e continuar sem conexão, sem telas bloqueadas por requests.
5. **Criar build Android de teste.** Adaptar APIs/plugins incompatíveis, preservar tipos usados por reflexão no processo de stripping, ajustar toque e área segura e importar texturas/áudio com configurações móveis. Aceite: APK instala em aparelho real, conclui uma partida e retoma progresso após reinício.
6. **Ampliar cobertura.** Testar classes de habilidade por famílias, campanha, fusões, baralhos e limites de desempenho. Só depois tratar serviços online. iOS exigiria uma etapa própria de build e assinatura; o primeiro alvo proposto é Android.

### Casos de comportamento que precisam ser comparados ao original

- Cinco cartas iniciais; compra com 6/7 cartas; deck vazio e reshuffle.
- Custo e restrição de paisagem; pista cheia; substituição de criatura/construção.
- FLOOP sem recursos, já utilizado, alvo inválido, criatura recém-invocada.
- Ataque sem defensor, acerto, erro, crítico, modificadores e defesa por timing.
- Buff/debuff temporário, morte em cadeia, efeitos persistentes e ordem de hooks.
- Habilidade de líder e recarga; recompensas e condições de missão.
- Interrupção do aplicativo, retorno à partida, save corrompido e ausência de rede.

## Validação feita e limites

`tools/verify.py` compara cópias das tabelas com os originais, confere hashes dos arquivos serializados/TextAssets, intervalos dos objetos, unicidade dos IDs, resolução de ScriptName e destinos dos saltos do CIL. O resultado está em `evidence/validation.json`.

A auditoria preserva CIL, metadados, assinaturas em bytes e regiões de exceção. Referências genéricas podem aparecer como `TypeSpecification:<token>`; não são assinaturas C# completamente reconstruídas. A existência de uma classe de habilidade não prova que seu comportamento tenha sido validado. Texturas, meshes, áudio e referências completas de cena/prefab foram inventariados, mas não exportados/reconstruídos. Não houve teste de equivalência de gameplay, execução do jogo original, compilação Android ou teste em celular.

O catálogo HTML é uma ferramenta real de consulta dos dados recuperados. Não contém combate nem deve ser apresentado como port jogável.
