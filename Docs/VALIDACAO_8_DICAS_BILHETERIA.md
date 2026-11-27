# Pistas e dicas da Bilheteria

A v1.103 revisa a segunda fase da campanha. O canhoto e o mapa passam a identificar um **código de série**. A posição da gaveta é descoberta no arquivo.

## Da pista ao registro

| Fonte | O que ela informa |
|---|---|
| Canhoto no guichê 1 do Presente | Sessão das 22h, fila B e assento 04. |
| Mapa no guichê 2 do Passado | Cada faixa de assentos tem uma série. A tabela aparece em ordem diferente da disposição física das gavetas. |
| Etiquetas do arquivo no Presente | A série identifica a gaveta. As três etiquetas aparecem tanto no móvel quanto no texto da mira. |

O jogador pode começar por qualquer uma das duas pistas. **J** consulta apenas as que já foram lidas. Depois de encontrar as duas, a interação com as gavetas fica disponível. Uma tentativa incorreta indica que a gaveta ficou fechada e permite tentar de novo. O registro das 22h17 só fica acessível depois de terminar o movimento de abertura. Na v1.118, mire na pasta inclinada dentro da bandeja. [Gavetas e registro](VALIDACAO_9_GAVETAS_BILHETERIA.md)

## Ajuda opcional

**H** abre a dica do objetivo atual. O primeiro nível sugere uma relação. No segundo, a ajuda aponta onde comparar as informações. O terceiro dá instruções diretas, incluindo o código quando o objetivo já é localizar a gaveta.

**H** e **Revelar próxima dica** avançam um nível por pedido. É possível chegar ao botão com a seta esquerda e usar **Enter**. Fechar e reabrir recupera o nível daquele objetivo durante a tentativa. O cartão de ajuda usa o mesmo controle de leitura que as pistas. **Esc** pausa, e retomar conserva a dica exibida.

O asset **CasoBilheteria** reúne as fontes, a solução e quatro objetivos com três níveis de ajuda cada. A espera pela abertura da gaveta tem uma mensagem de estado. As três instâncias de **Placa de orientação** e os nomes de interação são editáveis na cena. A Cabine e a Bilheteria compartilham a progressão dos níveis de ajuda.

## Verificações na Unity

- Duas partidas automatizadas partiram da abertura e avançaram à Manutenção. Uma leu o canhoto primeiro e usou as dicas. A outra começou pelo mapa e cruzou as pistas e as etiquetas sem abrir a ajuda.
- Foram conferidos o alcance das fontes e das gavetas, o diário com uma ou duas pistas, a tentativa nas duas gavetas incorretas e a leitura do registro só depois da abertura. **Esc** suspendeu a abertura, e a troca de época preservou a gaveta após o movimento.
- O teclado virtual, o clique no botão e a navegação por setas cobriram os três níveis, a pausa, o retorno à exploração e a reabertura no nível já solicitado. A Cabine passou no reteste de limite, reabertura e pausa do cronômetro.
- O avanço usou um perfil de teste com a memória da Cabine. A nova tentativa da Bilheteria iniciou com as pistas pendentes e a gaveta fechada, com a memória já gravada.

As capturas da Unity confirmaram a leitura dos três códigos e do cartão de ajuda. O indexador de busca registrou uma exceção durante o ensaio, que concluiu as duas partidas. A Unity regravou a versão enxuta da cena com o mesmo conteúdo da versão testada. [Etiquetas](Dicas_Bilheteria_Etiquetas.png) · [Cartão de ajuda](Dicas_Bilheteria_Ajuda.png)

## Build Windows

A build Windows x64 empacotou **11 cenas** com **zero erros** e gerou 126.438.309 bytes. O executável abriu o menu inicial em Direct3D 11 no perfil isolado. O Editor registrou `BILHETERIA_DICAS_WINDOWS_OK` e o teste do executável registrou `BILHETERIA_DICAS_PLAYER_BOOT_OK`.

## Roteiro manual

1. Abra **Bilheteria**. Comece pelo guichê de uma época e consulte **J**. Leia a outra pista e confira se o diário reúne as duas.
2. No arquivo da fila B, deduza o código pela faixa de assentos e procure a etiqueta correspondente. Teste uma gaveta incorreta e confira a mensagem.
3. Use **H** para testar os três níveis. Pause com **Esc**, retome e confira que a dica continua aberta.
4. Abra a gaveta correta, pause durante o movimento e retome. Leia o registro, avance à Manutenção e confira o reinício da investigação e a memória gravada.

A conferência com teclado e mouse no executável e a escuta da gaveta permanecem no roteiro manual.

O [roteiro da Manutenção](VALIDACAO_8_DICAS_MANUTENCAO.md) registra a continuação da revisão dos puzzles a partir do horário encontrado na Bilheteria.
