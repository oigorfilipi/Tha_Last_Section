# The Last Section · Ficha de cortesia e Conquistas v1.133

## A descoberta

No Passado do Saguão, a segunda via do caixa da Bomboniere tem uma anotação que aponta para a prateleira baixa do estoque. A ficha de cortesia está perto das caixas de reposição. Ao recolher a ficha com **E**, Lia desbloqueia **Além do balcão**, com um cartão breve e uma confirmação sonora. O recibo continua sendo uma leitura opcional da investigação.

A ficha é um modelo original com 22 malhas. A fonte Blender contém a ficha, os materiais, a câmera e a iluminação do ícone. A Unity usa o modelo no prefab da ficha e o ícone na tela e no aviso. [Fonte Blender](../Arte/Segredos/Ficha%20de%20cortesia.blend)

## Conquistas e persistência

O menu **Conquistas** está ao lado de **Memórias**. Antes da coleta, a tela mostra **Conquista oculta** e **0/1**. Depois, revela **Além do balcão**, a descrição, o ícone e **1/1**. Setas alcançam o botão, Enter abre a tela e Esc devolve o foco a Conquistas.

| ID | Condição | Progresso |
|---|---|---|
| `exploracao.alem-do-balcao` | Recolher a ficha de cortesia no Passado | 0/1 até coletar. 1/1 depois da primeira coleta. |

A descoberta é guardada no perfil. **Novo Jogo** reinicia a campanha e a conquista continua disponível no painel. Nas voltas ao Saguão, a ficha já recolhida fica fora de cena. O aviso usa keyframes de movimento e opacidade e recebe o áudio pelo grupo **Efeitos**.

| Estado oculto | Estado desbloqueado |
|---|---|
| ![Painel com conquista oculta](Conquista_Oculta.png) | ![Além do balcão desbloqueada](Conquista_Desbloqueada.png) |

| Ficha no Saguão | Aviso de coleta |
|---|---|
| ![Ficha na prateleira da Bomboniere](Ficha_Cortesia_Saguao.png) | ![Aviso Além do balcão](Conquista_Aviso.png) |

## Verificações

- **Descoberta.** O ensaio abriu o recibo, verificou que a pista cabe no cartão e chegou ao alcance da ficha. A mira usou o filtro normal do jogador. O contador de fontes permaneceu com o mesmo valor.
- **Aviso.** A coleta mostrou o ícone e o título. O clip avançou até a exibição, congelou na pausa e terminou ao retomar. A segunda tentativa conservou o desbloqueio e não repetiu o som ou o aviso.
- **Repetição.** O primeiro percurso coletou a ficha. O segundo começou com Novo Jogo, refez o Saguão no Passado e confirmou a ficha já recolhida. Os dois percursos chegaram ao epílogo com 10/10 memórias.
- **Interface.** A navegação por setas, Enter e Esc foi verificada. O painel oculto, o painel desbloqueado e o aviso foram conferidos em 18 capturas, em 720p, 1080p e 4K, nos presets Padrão e Econômica.

O indexador de busca da Unity registrou uma exceção durante a abertura do Editor. Os percursos e a conferência da interface terminaram no mesmo processo.

## Windows

As duas builds Windows x64 incluíram 11 cenas com zero erros. O executável de teste iniciou em Direct3D 11 com Windows.Gaming.Input. Outro processo do Editor reabriu o perfil com 10/10 memórias e Além do balcão em 1/1. Os 225 arquivos do ZIP foram conferidos individualmente por SHA-256. O pacote tem 58.289.698 bytes e SHA-256 `bf89bd4c46e8659fd54c1dc42d50da74c63d2d44293b9c4b4535048841d6d0a5`.

## Pendências

Faltam a escuta e o percurso manual no executável, as próximas relíquias e as conquistas associadas aos marcos da campanha. [Status e percentuais](STATUS.md#quanto-falta-na-reestruturação)
