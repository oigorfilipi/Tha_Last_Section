# The Last Section · Entrega acadêmica V2

Os arquivos de 02/12 estão em `Builds/Entrega-V2`. A apresentação de 03/12 usa uma fase completa como demonstração principal. O projeto conserva a identidade **InFyx** e a versão de aplicativo **1.0** configuradas pelo autor.

| Arquivo | Abertura |
|---|---|
| `TheLastSection-V2-Windows.zip` | Extraia e execute **The Last Section.exe**. |
| `TheLastSection-V2-Ensaio-Windows.zip` | Extraia e execute **Abrir ensaio.cmd**. Selecione qualquer um dos dez capítulos pelo menu. |
| `TheLastSection-V2-Fonte.zip` | Extraia e adicione no Unity Hub a pasta com **Assets**, **Packages** e **ProjectSettings**. Abra com **6000.6.6f1**. |
| `LEIA-ME.md` | Roteiro curto, comandos e recursos a mostrar no Editor. |

O pacote-fonte reúne 1.662 arquivos, as 11 cenas configuradas, os arquivos `.meta`, 14 fontes Blender em **Arte**, o GDD e a documentação. A primeira abertura em um computador sem o cache local da Unity precisa restaurar os pacotes registrados no manifesto.

## Ajustes encontrados na validação

- O GUID de `Assets/TheLastSection/Audio/Passos.meta` tinha 31 caracteres. A pasta voltou a importar com um GUID de 32 caracteres. Os clipes mantiveram seus próprios GUIDs.
- Nove cenas tinham a propriedade de inventário do HUD vazia. Restauramos a referência ao componente **PlayerInventory** da instância de **Jogador** em cada cena. A Cabine já tinha o vínculo. A verificação no Editor passou a exigir esse vínculo nas dez fases.
- A cópia de segurança preserva o estado anterior à entrega, incluindo as edições locais. O ZIP final incorpora o GUID corrigido e os nove vínculos restaurados. [Recuperação](BACKUP_E_RECUPERACAO.md#cópia-anterior-à-entrega-acadêmica-v2)

## Para demonstrar

Use a Cabine no projetor da sala. Mostre a alternância de épocas, a abertura da grade pelo carrinho, os dois fragmentos e a vitória. Use o perfil de ensaio para abrir outro capítulo. Reserve a derrota e a inspeção dos keyframes para perguntas. [Roteiro completo](VALIDACAO_APRESENTACAO_V1_135.md) · [Pausa e retorno ao menu](VALIDACAO_PAUSA_V1_136.md)


## Verificações

- **Editor.** O Unity 6000.6.6f1 importou a pasta de passos e abriu as onze cenas sem componentes de script ausentes. Foram conferidos os 704 GUIDs dos arquivos `.meta` de Assets, o vínculo do HUD ao inventário e o destino de pausa nas dez fases.
- **Pausa e áudio no Windows.** O Input System recebeu as ações de movimento, mira, pausa, abertura e cancelamento. O teste confirmou a trilha, as duas ambiências, o efeito repetido do rolo e a saída em silêncio durante a pausa.
- **Campanha no Windows.** A vitória e a derrota da Cabine passaram. A vitória abriu a Bilheteria sem as exceções de inventário da primeira compilação. Um segundo processo restaurou a memória da Cabine e confirmou que abandonar a Bilheteria preserva a memória e reinicia sua pista parcial.

Os testes de entrada usaram eventos gerados pelo Input System, e a verificação de áudio foi feita no sinal do mixer. Resta conferir teclado, mouse e alto-falantes do local durante o ensaio presencial. [Pendências](STATUS.md#quanto-falta-na-reestruturação)


## Integridade dos arquivos

As duas compilações Windows x64 têm 11 cenas e zero erros. O executável de ensaio abriu a partir da pasta final com os argumentos do atalho. Cada arquivo dentro dos três ZIPs foi comparado por SHA-256 com a origem.

| Arquivo | Entradas | Bytes | SHA-256 |
|---|---:|---:|---|
| TheLastSection-V2-Fonte.zip | 1662 | 94915910 | d33719ec7964ab2958743f3e3819a2437f723311cad6f9a1d8eda906eae2b26d |
| TheLastSection-V2-Windows.zip | 225 | 58305701 | 155b7e9243b85442961a1bb344e4318bc90e5dc30cb6873a267d9c722750e78c |
| TheLastSection-V2-Ensaio-Windows.zip | 226 | 58321082 | 0adec499aed722b4bb869ec1895b8144d8f1038503b5c883bf81556d2064aa7b |
