# Pistas e dicas da Administração

A v1.109 revisa a oitava fase. Os horários aparecem no conteúdo dos documentos. O quadro primeiro pede a cronologia e depois a interpretação do que aconteceu com o rolo e a rede elétrica.

## Das fontes ao protocolo

| Fonte | O que permite verificar |
|---|---|
| Ordem de recolhimento no Passado | Quando a retirada foi autorizada em relação à sessão. |
| Controle da rede no Presente | O intervalo observado cobre a interrupção. A hora de impressão do extrato é posterior à medição. |
| Relatório de encerramento no Presente | Quando a versão oficial foi enviada e qual causa atribuiu à interrupção. |

Depois das três leituras, abra **Cronologia** no Presente. Os botões identificam os documentos pelo nome. Ordene os acontecimentos descritos. A ordem incompatível devolve a contagem do quadro a **0/3**. A ordenação concluída habilita três hipóteses. Uma hipótese incompatível conserva a cronologia e marca o conflito. A hipótese sustentada pelas fontes aciona a gaveta. Na v1.119, a pilha acompanha a bandeja. A mira no protocolo e a faixa de leitura só ficam disponíveis quando o movimento termina. [Gaveta do protocolo](VALIDACAO_9_GAVETA_ADMINISTRACAO.md)

**J** abre o diário durante a exploração ou na mesa. No quadro, **Documentos** faz a mesma consulta. **H** ou **Dicas** abre ajuda opcional. Solicite cada nível adicional pelo botão ou por **H**. **Esc** preserva o nível. Ao fechar a consulta ou a ajuda, o foco retorna à seleção anterior e o quadro conserva a etapa e os avisos.

Em **CasoAdministracao**, estão os textos, as hipóteses, a conclusão exigida e três dicas para cada uma das seis metas com ajuda. A espera da gaveta tem um estado próprio no HUD. Na cena **Administracao**, as duas etapas usam as mesmas opções nativas do quadro. Os botões horizontais dão acesso à ajuda, ao diário e à volta.

## Verificações na Unity

- A cápsula passou pelos sete trechos previstos em cada época. Os ensaios leram as fontes em duas ordens. Uma partida usou ajuda e a outra resolveu a investigação sem pedir dicas.
- Reler um documento conservou a contagem. O quadro exigiu as três fontes, recusou a ordem incorreta e apresentou a conclusão com a gaveta ainda fechada. As duas hipóteses incorretas conservaram a cronologia.
- O teclado virtual e os eventos dos botões conferiram **J**, **H**, setas, **Enter**, **Esc** e **Voltar**. A navegação passou pelas opções disponíveis, pelo diário e pelas dicas. O diário e a ajuda devolveram a seleção e preservaram o estado da tentativa.
- Só a conclusão correta acionou a gaveta. A pausa congelou a abertura, e o protocolo ficou oculto até o fim do deslocamento de **46 cm**. As duas partidas leram o protocolo e chegaram ao Arquivo Fechado. Uma nova visita reiniciou o quadro e a gaveta e conservou a memória.
- A cena reduzida às mudanças desta etapa produziu a mesma serialização nativa após a regravação. O indexador de busca do Editor registrou uma exceção durante o ensaio. [Cronologia](Dicas_Administracao_Quadro.png) · [Diário](Dicas_Administracao_Diario.png) · [Ajuda](Dicas_Administracao_Ajuda.png) · [Protocolo revelado](Dicas_Administracao_Protocolo.png)

## Build Windows

A build Windows x64 empacotou **11 cenas** com **zero erros** e gerou **126.477.208 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado. As verificações geraram `ADMIN_DICAS_WINDOWS_OK` e `ADMIN_DICAS_PLAYER_BOOT_OK`.

## Roteiro manual

1. Abra **Administracao**. Leia o controle e o relatório no Presente e a ordem no escritório do Passado.
2. Volte ao Presente e abra **Cronologia**. Compare os documentos com **J**, monte a sequência e escolha qual hipótese as evidências sustentam.
3. Experimente uma hipótese incorreta e use **H**. Feche a dica e confira a seleção. Complete a conclusão e aguarde a gaveta.
4. Leia o protocolo e abra o **Arquivo Fechado**. Em uma nova visita, confira a gaveta fechada, o quadro inicial e o protocolo em **Memórias**.

O percurso completo no executável com teclado e mouse, a leitura em movimento e a escuta dos botões e da gaveta seguem para conferência manual.
