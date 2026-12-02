# Backup e recuperação

Antes da revisão artística v1.146, a cópia `../Backups/TheLastSection-Restore-v1.145-Pre-Revisao-Artistica` preservou o commit `eb76f29`. A conferência abrangeu 9.053 hashes SHA-256 e a integridade do Git.

| Item | Registro |
|---|---|
| Cópia independente | `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Backup-v1.80` |
| Criação em São Paulo | 23/11/2026 às 21:22 |
| Tamanho e conteúdo | 25.024.954 bytes em 3.187 arquivos, com Assets, Packages, ProjectSettings, Arte, documentação, UserSettings e histórico Git. |
| Unity e versão | Unity 6000.6.6f1. Tag documental `v1.80` e versão jogável `1.76.1`. |
| Commit de origem | `92a436797425efa6e610d9e92d69a953370bedd1` |
| Tag de restauração local | `backup-pre-reestruturacao`, no commit de origem. |
| Ramos | `main` preserva a base. As entregas entram em `feature/reestruturacao-geral`. |
| GitHub | `main` e as 89 tags versionadas até `v1.80` foram conferidas no remoto. A tag de segurança adicional é local. |

## Verificações

- Os 3.187 arquivos foram comparados por SHA-256 com o original. A relação de diretórios também conferiu. A cópia tem o próprio banco de dados Git e arquivos físicos independentes.
- O `git fsck --full --no-dangling` da cópia passou. O commit, as referências, as 89 tags da época da cópia e o estado da árvore de trabalho conferiram.
- Os três arquivos editados localmente foram preservados na cópia. São `Assets/Settings/Mobile_Renderer.asset`, `Assets/Settings/PC_Renderer.asset` e `Assets/TheLastSection/Materials/Pele quente.mat`. A tag de restauração identifica o commit versionado. A cópia física preserva também essas edições.
- As 11 cenas do perfil de build foram encontradas na cópia. O manifesto de pacotes foi lido e não usa dependências externas por caminhos locais. Em 30/11/2026, o Unity 6000.6.6f1 abriu as onze cenas habilitadas de uma nova cópia isolada do backup. O carregamento confirmou a versão jogável 1.76.1.
- A cópia exclui os caches, logs e arquivos de IDE regeneráveis que estavam presentes na raiz. As preferências e o progresso em PlayerPrefs são armazenados pelo Unity fora da pasta do projeto.

## Recuperação

1. Duplique a pasta do backup para um novo diretório de recuperação.
2. Na pasta recuperada, confira `git log -1` e `git status --short`. O commit de origem e as três edições locais devem aparecer.
3. No Unity Hub, adicione a pasta recuperada e abra com a versão 6000.6.6f1. Aguarde a importação e abra `Assets/TheLastSection/Scenes/MenuPrincipal.unity`.
4. Para conferir a inicialização, use a cena de menu e teste a abertura da Cabine em Play Mode. Use um perfil de teste separado se for confirmar Novo Jogo.

O trabalho de reestruturação segue na branch indicada no [Roadmap](ROADMAP.md#reestruturação-geral--sequência-de-entregas).

## Restauração antes da Cabine ampliada

Em 24/11/2026, às 11:39 no horário de São Paulo, foi criada a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.90-Pre-Cabine`. Ela preserva a branch `feature/reestruturacao-geral` em `d99f759` (`v1.90`), o histórico Git, as três edições preexistentes e o pacote da Cabine com os arquivos extraídos. Os 3.690 arquivos somam 29.000.586 bytes. A comparação por SHA-256 e `git fsck --full --no-dangling` passaram. Para recuperar essa revisão, duplique a pasta e abra a cópia com a Unity 6000.6.6f1.

## Restauração antes do Saguão ampliado

Em 24/11/2026, às 12:11 no horário de São Paulo, foi criada a cópia `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.91-Pre-Saguao`. A pasta guarda a branch `feature/reestruturacao-geral` em `2e74a98` (`v1.91`), o histórico, os ajustes locais de renderização e pele e o ZIP da Cabine. A comparação dos 3.729 arquivos por SHA-256 e a verificação do Git passaram. A cópia soma 29.797.815 bytes e pode ser duplicada e aberta na Unity 6000.6.6f1.

## Restauração antes de abrir a Bomboniere

Em 24/11/2026, às 16:44 no horário de São Paulo, a cópia `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.92-Pre-Bomboniere` guardou o projeto em `048b955` (`v1.92`), com histórico e ajustes locais. Passaram a comparação SHA-256 de 3.949 arquivos e `git fsck --full --no-dangling`. A cópia soma 36.196.157 bytes. Para restaurar, duplique a pasta e abra a cópia na Unity 6000.6.6f1.

## Restauração antes da Bilheteria ampliada

Em 24/11/2026, às 17:13 no horário de São Paulo, a cópia `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.93-Pre-Bilheteria` guardou o projeto em `4e536b9` (`v1.93`), com histórico Git e ajustes locais. Passaram a comparação SHA-256 de 4.144 arquivos e `git fsck --full --no-dangling`. A cópia soma 43.093.156 bytes. Para restaurar, duplique a pasta e abra a cópia na Unity 6000.6.6f1.

## Restauração antes da Manutenção ampliada

Para a entrega de 24/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.94-Pre-Manutencao` guardou a revisão `650f0ce` (`v1.94`), seu histórico e os ajustes locais. Os 4.235 arquivos somam 48.798.811 bytes. A comparação por SHA-256 e `git fsck --full --no-dangling` passaram. Duplique a pasta antes de abri-la na Unity 6000.6.6f1.

## Restauração antes do Depósito ampliado

Para a entrega de 24/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.95-Pre-Deposito` guardou a revisão `b93bde9` (`v1.95`), o histórico Git e os ajustes locais. Passaram a comparação por SHA-256 dos 4.330 arquivos e `git fsck --full --no-dangling`. A cópia soma 55.499.615 bytes. Duplique a pasta antes de abri-la na Unity 6000.6.6f1.

## Restauração antes do Corredor de Serviço ampliado

Para a entrega de 24/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.96-Pre-Corredor` guardou a revisão `82e3e02` (`v1.96`), o histórico e os ajustes locais. Passaram a comparação por SHA-256 dos 4.424 arquivos e `git fsck --full --no-dangling`. A cópia soma 62.825.911 bytes. Duplique a pasta antes de abri-la na Unity 6000.6.6f1.

## Restauração antes da Sala 2 ampliada

Para a entrega de 24/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.97-Pre-Sala2` guardou a revisão `8c89e43` (`v1.97`), o histórico e os ajustes locais. Passaram a comparação por SHA-256 dos 4.566 arquivos e `git fsck --full --no-dangling`. A configuração de usuário do Editor mudou durante a primeira cópia e foi recopiada e conferida antes das alterações da cena. A cópia soma 68.467.310 bytes. Duplique a pasta antes de abri-la na Unity 6000.6.6f1.

## Restauração antes da Administração ampliada

Para a entrega de 24/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.98-Pre-Administracao` guardou a revisão `c6d2df2` (`v1.98`), o histórico Git e os ajustes locais. Passaram a comparação por SHA-256 dos 4.676 arquivos e `git fsck --full --no-dangling`. A cópia soma 79.269.193 bytes. Duplique a pasta antes de abri-la na Unity 6000.6.6f1.

## Restauração antes do Arquivo Fechado ampliado

Para a entrega de 24/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.99-Pre-Arquivo` guardou a revisão `8a3103c` (`v1.99`), o histórico Git e os três ajustes locais. A cópia tem 4.790 arquivos e soma 87.575.281 bytes. A comparação SHA-256 conferiu os arquivos do projeto no escopo e o Git passou em `git fsck --full --no-dangling`. Quatro reflogs diferiram na comparação e a cópia abre em `8a3103c`. Duplique a pasta antes de abri-la na Unity 6000.6.6f1.

## Restauração antes de ampliar A Última Sessão

Em 25/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.100-Pre-UltimaSessao` guardou a revisão `4222820` (`v1.100`), com histórico Git e três ajustes locais. A cópia tem 4.895 arquivos e soma 96.165.786 bytes. A comparação SHA-256 dos 1.167 arquivos do projeto passou e `git fsck --full --no-dangling` confirmou a integridade do histórico. Duplique a pasta antes de abri-la na Unity 6000.6.6f1.

## Restauração antes da revisão dos puzzles da Cabine

Em 25/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.101-Pre-Dicas` guardou a revisão `5151c8a` (`v1.101`), com histórico Git e os três ajustes locais. A cópia tem 5.006 arquivos e soma 107.235.997 bytes. A comparação SHA-256 dos 1.207 arquivos do projeto passou, e `git fsck --full --no-dangling` confirmou a integridade do histórico. Duplique a pasta antes de abrir na Unity 6000.6.6f1.

## Restauração antes da revisão dos puzzles da Bilheteria

Em 26/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.102-Pre-Bilheteria-Puzzles` guardou a revisão `0f334ad` (`v1.102`), o histórico Git e três ajustes locais. A cópia tem 5.051 arquivos e soma 107.890.705 bytes. A comparação SHA-256 dos 1.214 arquivos do projeto e `git fsck --full --no-dangling` passaram. Duplique a pasta antes de abrir na Unity 6000.6.6f1.

## Restauração antes da revisão dos puzzles da Manutenção

Em 26/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.103-Pre-Manutencao-Puzzles` preservou a revisão `b46920f` (`v1.103`), o histórico Git e três ajustes locais. A cópia tem 5.096 arquivos e soma 108.696.800 bytes. A comparação SHA-256 dos 1.219 arquivos do projeto e `git fsck --full --no-dangling` passaram. Duplique a pasta antes de abrir na Unity 6000.6.6f1.

## Restauração antes da revisão de puzzles do Depósito

Em 26/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.104-Pre-Deposito-Puzzles` preservou a revisão `5f86de5` (`v1.104`), o histórico Git e três ajustes locais. A cópia tem 5.137 arquivos e soma 110.104.005 bytes. A comparação SHA-256 dos 1.217 arquivos das pastas do projeto e `git fsck --full --no-dangling` passaram. Duplique a pasta antes de abrir na Unity 6000.6.6f1.

## Restauração antes da revisão de puzzles do Corredor de Serviço

Em 26/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.105-Pre-Corredor-Puzzles` preservou a revisão `21a19db` (`v1.105`), o histórico Git e três ajustes locais. A cópia tem 5.177 arquivos e soma 111.077.078 bytes. A comparação SHA-256 dos 1.221 arquivos das pastas do projeto e `git fsck --full --no-dangling` passaram. Duplique a pasta antes de abrir na Unity 6000.6.6f1.

## Restauração antes da revisão de puzzles da Sala 2

Em 26/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.106-Pre-Sala2-Puzzles` preservou a revisão `2751493` (`v1.106`), o histórico Git e três ajustes locais. A cópia tem 5.220 arquivos e soma 112.392.894 bytes. A comparação SHA-256 dos 1.226 arquivos das pastas do projeto e `git fsck --full --no-dangling` passaram. Duplique a pasta antes de abrir na Unity 6000.6.6f1.

## Restauração antes da revisão de puzzles do Saguão

Em 26/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.107-Pre-Saguao-Puzzles` preservou a revisão `c39df44` (`v1.107`), o histórico Git e três ajustes locais. A cópia tem 5.260 arquivos e soma 114.476.288 bytes. A comparação SHA-256 dos 1.231 arquivos das pastas do projeto e `git fsck --full --no-dangling` passaram. Duplique a pasta antes de abrir na Unity 6000.6.6f1.

## Restauração antes da revisão de puzzles da Administração

Em 26/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.108-Pre-Administracao-Puzzles` preservou a revisão `37a7268` (`v1.108`), o histórico Git e três ajustes locais. A cópia tem 5.301 arquivos e soma 115.833.409 bytes. A comparação SHA-256 dos 1.235 arquivos das pastas do projeto e `git fsck --full --no-dangling` passaram. Duplique a pasta antes de abrir na Unity 6000.6.6f1.

## Restauração antes da revisão de puzzles do Arquivo Fechado

Em 26/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.109-Pre-Arquivo-Puzzles` preservou a revisão `7f6b6f0` (`v1.109`), o histórico Git e três ajustes locais. A cópia tem 5.342 arquivos e soma 117.357.590 bytes. A comparação SHA-256 dos 1.240 arquivos das pastas do projeto e `git fsck --full --no-dangling` passaram. Duplique a pasta antes de abrir na Unity 6000.6.6f1.

## Restauração antes da revisão de puzzles de A Última Sessão

Em 26/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.110-Pre-UltimaSessao-Puzzles` preservou a revisão `453a1e8` (`v1.110`), o histórico Git e três ajustes locais. A cópia tem 5.387 arquivos e soma 118.686.749 bytes. A comparação SHA-256 dos 1.245 arquivos das pastas do projeto e a verificação completa do Git passaram. Duplique a pasta antes de abrir na Unity 6000.6.6f1.

## Restauração antes da validação integrada da campanha

Em 26/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.111-Pre-Campanha-Puzzles` preservou a revisão `6548b49` (`v1.111`), o histórico Git e três ajustes locais. A cópia tem 5.431 arquivos e soma 121.451.636 bytes. A comparação SHA-256 dos 1.251 arquivos das pastas do projeto e a verificação completa do Git passaram. Duplique a pasta antes de abrir na Unity 6000.6.6f1.

## Restauração antes do modelo de Lia

Em 26/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.112-Pre-Lia` preservou a revisão `2bed5bc` (`v1.112`), o histórico Git e três ajustes locais. A cópia tem 5.450 arquivos e soma 121.670.437 bytes. A comparação SHA-256 dos 1.252 arquivos das pastas do projeto e a verificação completa do Git passaram. Duplique a pasta antes de abrir na Unity 6000.6.6f1.

## Restauração antes da locomoção de Lia

Em 26/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.113-Pre-Locomocao` preservou a revisão `a6f7c64` (`v1.113`), o histórico Git e três ajustes locais. A cópia tem 5.594 arquivos e soma 130.067.070 bytes. A comparação SHA-256 dos 1.308 arquivos das pastas do projeto e a verificação completa do Git passaram. Duplique a pasta antes de abrir na Unity 6000.6.6f1.

## Restauração antes dos gestos de Lia

Em 26/11/2026, a cópia física `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.114-Pre-Gestos` preservou a revisão `3c03a24` (`v1.114`), o histórico Git e três ajustes locais. A cópia tem 5.697 arquivos e soma 136.655.901 bytes. A comparação SHA-256 dos 1.346 arquivos das pastas do projeto e a verificação completa do Git passaram. Duplique a pasta antes de abrir na Unity 6000.6.6f1.

## Cópia anterior ao modelo e gesto de Marta

Em 26/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.115-Pre-Marta` preservou o commit `95c9bc3` (`v1.115`), o histórico e os três ajustes locais. A cópia tem 5.821 arquivos e 144.528.041 bytes. Foram conferidos 570 hashes SHA-256 e a integridade completa do Git.

## Cópia anterior à revisão da porta e da grade da Cabine

Em 27/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.116-Pre-Porta-Grade` preservou o commit `4a28bf9` (`v1.116`), as referências Git e os três ajustes locais. A cópia tem 5.971 arquivos e 152.302.167 bytes. Passaram 578 verificações SHA-256 e a verificação completa do Git.

## Cópia anterior à revisão das gavetas da Bilheteria

Em 27/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.117-Pre-Gavetas` preservou o commit `e57a32f` (`v1.117`), as referências Git e os três ajustes locais. A cópia tem 6.014 arquivos e soma 152.971.770 bytes. Foram verificados 582 hashes SHA-256 e a integridade completa do Git.

## Cópia anterior à revisão da gaveta da Administração

Em 27/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.118-Pre-Gaveta-Administracao` preservou o commit `74ddb5f` (`v1.118`), o histórico Git e três ajustes locais. A cópia tem 6.064 arquivos e 153.662.057 bytes. Foram conferidos 587 hashes SHA-256 e a integridade completa do Git.

## Cópia anterior à revisão dos rolos do projetor

Em 27/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.119-Pre-Rolos-Projetor` preservou o commit `f6e1e04` (`v1.119`), o histórico e três ajustes locais. A cópia tem 6.079 arquivos e 154.451.847 bytes. Foram conferidos 591 hashes SHA-256 e a integridade completa do Git.

## Cópia anterior à revisão do obturador da Sala 2

Em 27/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.120-Pre-Obturador-Sala2` preservou o commit `87f85ce` (`v1.120`), o histórico e três ajustes locais. Os 6.105 arquivos somam 160.940.526 bytes. A comparação por SHA-256 dos arquivos da cópia e a verificação completa da integridade do Git passaram.

## Cópia anterior à revisão da tampa do rolo B

Em 28/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.121-Pre-Tampa-Rolo-B` preservou o commit `c101084` (`v1.121`), o histórico e três ajustes locais. Os 6.141 arquivos somam 163.502.110 bytes. A comparação SHA-256 dos arquivos da cópia e a verificação completa da integridade do Git passaram.

## Cópia anterior à revisão da tampa da Manutenção

Em 28/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.122-Pre-Tampa-Manutencao` preservou o commit `9fddb9a` (`v1.122`), o histórico e três ajustes locais. Os 6.171 arquivos somam 171.841.259 bytes. A comparação SHA-256 dos arquivos da cópia e a verificação completa da integridade do Git passaram.

## Cópia anterior ao lote de apresentação v1.124

Em 30/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.123-Pre-Lote-Cabine-Final` preservou o commit `9add60b` (`v1.123`), o histórico e três ajustes locais. Os 6.201 arquivos somam 181.235.812 bytes. A comparação SHA-256 e a verificação completa da integridade do Git passaram.

## Cópia anterior à revisão de legibilidade v1.125

Em 30/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.124-Pre-Legibilidade` preservou o commit `fcec5c6` (`v1.124`), o histórico e três ajustes locais. A cópia consultada soma **6.237 arquivos** e **195.183.930 bytes**, com SHA-256 e integridade Git conferidos. As builds ficam na pasta de distribuição do projeto.

## Cópia anterior à revisão de painéis v1.126

Em 30/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.125-Pre-Paineis` preservou o commit `5a5e248` (`v1.125`), o histórico e os três ajustes locais. A cópia contém **6.310 arquivos** e **199.187.595 bytes**. O SHA-256 dos arquivos, o estado Git e a verificação completa de integridade passaram. As builds anteriores ficam na pasta de distribuição.

## Cópia anterior à revisão de HUDs v1.127

Em 30/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.126-Pre-HUDs` preservou o commit `cb9f599` (`v1.126`), o histórico e os três ajustes locais. A cópia contém **6.348 arquivos** e **200.473.865 bytes**, com SHA-256, estado Git e integridade verificados. Os pacotes anteriores permanecem na pasta de distribuição.

## Cópia anterior às telas e transições v1.128

Em 30/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.127-Pre-Telas` preservou o commit `17ee16b` (`v1.127`), o histórico e os três ajustes locais. A cópia contém **6.402 arquivos** e **204.584.647 bytes**, com SHA-256, estado Git e integridade verificados.

## Cópia anterior ao lote de abertura v1.129

Em 30/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.128-Pre-Abertura` preservou o commit `21674c1` (`v1.128`), o histórico e os três ajustes locais. Os **6.447 arquivos** somam **206.392.388 bytes**. Os hashes e a integridade do Git passaram.

## Cópia anterior à revisão de áudio v1.130

Em 30/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.129-Pre-Audio` preservou o commit `55edf44` (`v1.129`), o histórico e os três ajustes locais. A cópia contém **6.499 arquivos** e **207.451.473 bytes**. A comparação SHA-256, o estado da árvore de trabalho e a integridade do Git foram conferidos.

## Cópia anterior ao lote de atmosfera v1.131

Em 30/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.130-Pre-Atmosfera` preservou o commit `8a9b9de` (`v1.130`), o histórico e as três edições locais. A cópia contém **6.540 arquivos** e **208.930.475 bytes**. Foram conferidos os hashes, o estado de trabalho e a integridade do Git.

## Cópia anterior ao lote de passos v1.132

Em 30/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.131-Pre-Passos` preservou o commit `e1ef2d6` (`v1.131`), o histórico e os três ajustes locais. A cópia contém **6.666 arquivos** e **231.185.370 bytes**. Os hashes, o estado da árvore e a integridade do Git foram verificados.

## Cópia anterior à relíquia v1.133

Em 30/11/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.132-Pre-Segredos` preservou o commit `177bde4` (`v1.132`), o histórico e os três ajustes locais. A cópia contém **6.773 arquivos** e **232.188.788 bytes**. Os hashes, o estado da árvore e a integridade do Git foram conferidos.

## Cópia anterior ao catálogo de conquistas v1.134

Em 01/12/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.133-Pre-Conquistas` preservou o commit `eafa3af` (`v1.133`), o histórico e os três ajustes locais. A cópia contém **6.862 arquivos** e **234.134.885 bytes**. A comparação SHA-256, a árvore de trabalho e a integridade do Git foram conferidas.


## Cópia anterior ao ensaio Windows v1.135

Em 01/12/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.134-Pre-Apresentacao` preservou o commit `4cf2e60` (`v1.134`), o histórico e os três ajustes locais. A cópia contém **6.983 arquivos** e **236.151.069 bytes**. Foram conferidos os hashes, a árvore de trabalho e a integridade do Git.


## Cópia anterior à confirmação de saída v1.136

Em 01/12/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.135-Pre-Pausa` preservou o commit `f7ace2b` (`v1.135`), o histórico e os três ajustes gráficos locais. A cópia contém **7.006 arquivos** e **236.441.193 bytes**. Os hashes, a árvore de trabalho e a integridade do Git foram conferidos.

## Cópia anterior à entrega acadêmica V2

Em 02/12/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-V2-Pre-Entrega-2026-12-02` preservou o commit `3ecb696` (`v1.136`), o histórico e as edições locais das cenas, do perfil Windows, do ícone, do prefab de controles e dos materiais. Os **7.047 arquivos** somam **240.211.146 bytes**. Os hashes, o estado da árvore e a integridade do Git foram conferidos.

## Cópia anterior ao fechamento das frentes abaixo de 40%

Em 02/12/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.136.1-Pre-Fechamento` preservou o commit `137d3f6`, o histórico e as edições locais do projeto. A cópia contém **7.065 arquivos** e **240.366.623 bytes**. Os hashes, o estado da árvore e a integridade do Git foram conferidos.


## Cópia anterior à iluminação v1.138

Em 02/12/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.137-Pre-Iluminacao` preservou o commit `49d8980`, o histórico e as edições locais. A cópia contém **7.391 arquivos** e **247.298.995 bytes**. Os hashes, a árvore de trabalho e a integridade do Git foram conferidos.


## Cópia anterior à narrativa v1.139

Em 02/12/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.138-Pre-Narrativa` preservou o commit `88cfe14` (`v1.138`), o histórico e as edições locais. A cópia contém **7.537 arquivos** e **251.541.052 bytes**. Os hashes, a árvore de trabalho e a integridade do Git foram conferidos.


## Cópia anterior ao elenco v1.140

Em 02/12/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.139-Pre-NPCs` preservou o commit `4f34126` (`v1.139`), o histórico e as edições locais. Os **7.669 arquivos** somam **259.223.425 bytes**. A comparação SHA-256, a árvore de trabalho e a integridade do Git foram conferidas.

## Cópia anterior à coleção v1.141

Em 02/12/2026, `I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\TheLastSection-Restore-v1.140-Pre-Segredos` preservou o commit `0111141` (`v1.140`), o histórico e as edições locais. Os **8.342 arquivos** somam **285.964.138 bytes**. A comparação SHA-256, a árvore de trabalho e a integridade do Git foram conferidas.

## Cópia anterior à reorganização v1.143

Em 02/12/2026, a cópia `TheLastSection-Restore-v1.141.1-Pre-Organizacao` preservou o commit `a2c3e6a`, o histórico e o estado jogável local. A cópia contém **8.765 arquivos** e **291.787.219 bytes**. Os hashes SHA-256, a árvore de trabalho e a integridade do Git foram conferidos.

A pasta **Backups** passou a reunir as 54 cópias ao lado de **My project**. **Backups/Indice.csv** registra os caminhos anteriores, os caminhos atuais e o commit de cada cópia. Para recuperar uma revisão citada acima, procure o nome original no índice.

## Cópia anterior às correções v1.144

Em 02/12/2026, `../Backups/TheLastSection-Restore-v1.143-Pre-Playtest` preservou a base publicada `fd667ba`. Foram conferidos os hashes SHA-256 dos 8.907 arquivos copiados e a integridade do histórico Git. A cópia inclui `Assets`, `Arte`, `Docs`, `Documentacao`, `Packages` e `ProjectSettings`.

## Cópia anterior às correções v1.145

`../Backups/TheLastSection-Restore-v1.144-Pre-Cenario` preservou a base `b2695e5` antes da revisão das poses e do cenário. A cópia dos 8.981 arquivos e o histórico Git foram verificados em 02/12/2026.
