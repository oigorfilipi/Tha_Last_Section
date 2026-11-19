# Validação 4C · Kit Low-Poly no Saguão

A v1.73 integra o kit em `Assets/TheLastSection/Scenes/Saguao.unity`.

| Área | Integração | Verificação |
|---|---|---|
| Entrada | Pórtico antes do projetor e cartaz na parede direita. | Cerca de 2,88 m sob o pórtico. A simulação confirmou a passagem central e os desvios. |
| Recepção no Passado | Rebobinadeira sobre o balcão. | A peça fica apoiada no tampo, abaixo da placa e fora da rota. |
| Espera direita | Duas poltronas perto do banco. | A posição final mantém a passagem ao lado do banco. Na grade de 5 cm, só a área dos novos colisores e a folga da cápsula deixaram de ser alcançáveis. |
| Contraste temporal | Materiais Toon, Presente azulado e Passado monocromático. | 73 MeshRenderers da cena e 37 slots de prefabs receberam materiais compartilhados. Os materiais do casaco claro e da pele de Marta continuam vinculados à testemunha. |

A simulação confirmou a visada das seis placas e a mira para o projetor, o relatório, Marta e a mesa de comparação. Os 95 scripts compilaram. Passaram 29 ensaios isolados com substitutos das APIs da Unity, incluindo fontes, escolhas, foco de teclado, reinício e Administração.

## Play Mode pendente

O ambiente de desenvolvimento apresentou erro de licença ao iniciar o Unity em modo de lote. A iluminação, o reconhecimento de Marta e a transição em jogo seguem para confirmação no Editor.

1. Abra **Saguão** pelo menu ou avance pela Sala 2. Passe sob o pórtico e contorne as duas poltronas junto ao banco direito.
2. No Presente, leia o **Relatório**. Use **J** para consultar o fotograma. No Passado, procure o casaco claro de Marta na **Espera** e registre o depoimento.
3. Volte ao Presente. Use a mesa de **Comparação** e confira as interações por teclado e mouse. Conclua a investigação e verifique se **Próxima fase** abre **Administração**.
4. Repita a leitura das pistas em **Padrão** e **Econômica**, com os efeitos opcionais ligados e desligados.

O [roteiro do mapa do Saguão](VALIDACAO_3G_SAGUAO.md) detalha o percurso e as fontes.
