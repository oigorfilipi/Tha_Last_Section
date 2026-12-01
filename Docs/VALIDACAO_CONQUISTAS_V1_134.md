# The Last Section · Conquistas da campanha v1.134

## Catálogo

O menu **Conquistas** mostra cinco entradas. Cada página apresenta nome, ícone, condição e progresso. **Anterior** e **Próxima** também respondem a PgUp e PgDn. Esc volta ao menu. **Além do balcão** mantém a identidade oculta até a descoberta da ficha de cortesia.

| Conquista | ID | Condição |
|---|---|---|
| Primeira memória | `campanha.primeira-memoria` | Concluir a Cabine e gravar a primeira memória |
| Pelos bastidores | `campanha.pelos-bastidores` | Gravar cinco memórias distintas |
| A Última Seção | `campanha.ultima-secao` | Concluir a exibição e chegar ao epílogo |
| Acervo completo | `campanha.acervo-completo` | Gravar as dez memórias distintas |
| Além do balcão | `exploracao.alem-do-balcao` | Recolher a ficha de cortesia da Bomboniere |

## Perfil e avisos

O perfil conserva o maior progresso registrado para cada condição. Se um perfil antigo já tinha memórias, a abertura do menu aproveita os registros e atualiza o catálogo silenciosamente. **Novo Jogo** reinicia a campanha e conserva as conquistas e o melhor progresso de cada uma. Os novos desbloqueios recebem o aviso animado em jogo. Quando o epílogo libera **A Última Seção** e **Acervo completo** juntos, os avisos aparecem em sequência.

| Progresso recuperado de perfil anterior | Acervo completo |
|---|---|
| ![Pelos bastidores em 3/5](Conquistas_Progresso.png) | ![Cinco conquistas desbloqueadas](Conquistas_Acervo.png) |

| Primeiro aviso do epílogo | Segundo aviso do epílogo |
|---|---|
| ![Aviso A Última Seção](Conquistas_Aviso_Final.png) | ![Aviso Acervo completo](Conquistas_Aviso_Acervo.png) |

## Verificações

- **Migração.** Com três memórias antigas e a ficha recolhida, o perfil abriu com Primeira memória e Além do balcão desbloqueadas, Pelos bastidores em 3/5 e Acervo completo em 3/10. Um perfil concluído recuperou os quatro marcos da campanha. Abrir duas vezes conservou os mesmos valores e a migração ficou silenciosa.
- **Campanha.** Na campanha nova, as conquistas foram registradas após os marcos das fases. Nas duas rotas, com e sem dicas, os percursos chegaram ao epílogo com 10/10 memórias. Na segunda campanha, Novo Jogo conservou as cinco conquistas e as fases repetidas ficaram sem avisos duplicados.
- **Avisos.** A Última Seção apareceu antes de Acervo completo no epílogo. A posição do aviso manteve o botão Encerrar campanha visível. A coleta de Além do balcão continuou mostrando o aviso, congelando na pausa e evitando repetição.
- **Interface.** Foram conferidas as cinco páginas, os limites de navegação, o retorno de foco e três estados do painel em 18 capturas em 720p, 1080p e 4K, nos presets Padrão e Econômica. Outras duas capturas registraram a sequência do epílogo.

## Windows

As duas compilações Windows x64 incluíram 11 cenas com zero erros. O executável de teste iniciou em Direct3D 11 com Windows.Gaming.Input. Outro processo do Editor confirmou 5/5 conquistas e 10/10 memórias. Os 225 arquivos do ZIP foram conferidos por SHA-256. O pacote tem 58.307.642 bytes e SHA-256 `3d3059c858f1207e192f999a0bd8b8c2c2f40f2b058c9f60475c7d87d0ce54de`.

O catálogo pode ser editado em **Assets → TheLastSection → Resources → Conquistas**. Restam novas relíquias e condições ligadas a puzzles e exploração, além da conferência manual no executável. [Status e percentuais](STATUS.md#quanto-falta-na-reestruturação)
