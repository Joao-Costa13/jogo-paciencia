# 🃏 Jogo Paciência (Console) — C# & Estruturas de Dados

Implementação do clássico jogo de cartas **Paciência (Klondike)** em aplicação console utilizando **C#** (.NET Framework 4.7.2) e coleções nativas de estruturas de dados (`Stack<T>` e `Queue<T>`).

Projeto prático desenvolvido em equipe (**João Pedro Sousa Costa**, **Tiago Sousa de Borba** e **Rafael Queiroz Vilaça**) como trabalho de encerramento do 2º período de Sistemas de Informação na **PUC Minas**, refinado após testes práticos e *code review*.

## 🛠️ Tecnologias e Estruturas Utilizadas
* **Linguagem:** C# (.NET Framework 4.7.2)
* **Estruturas de Dados:**
  * `Stack<T>` (Pilhas) para controle das 7 colunas do jogo (`0` a `6`) e das 4 fundações por naipe (`8` a `11`), utilizando `Push()`, `Pop()` e `Peek()`.
  * `Queue<T>` (Fila) para gerenciamento do monte de compra (`7`), utilizando `Enqueue()`, `Dequeue()` e `Peek()`.
  * `Dictionary<int, Stack<Carta>>` para mapear cada fundação ao respectivo índice e naipe.

## 🎮 Como Jogar
A cada rodada, o terminal exibe o topo do **Monte de Compra**, as **4 Fundações** e as **7 Colunas**, solicitando duas coordenadas inteiras: **`x` (origem)** e **`y` (destino)**.

### Mapa de Índices (`x` e `y`)
* **`0` a `6`:** Colunas da mesa (da esquerda para a direita).
* **`7`:** Monte de Compra.
* **`8`:** Fundação de **Copas (`C`)**
* **`9`:** Fundação de **Ouros (`O`)**
* **`10`:** Fundação de **Paus (`P`)**
* **`11`:** Fundação de **Espadas (`E`)**

### Regras de Movimentação
* **Girar o Monte de Compra:** Digite `x = 7` e `y = 7` para enviar a carta atual do topo para o final da fila e revelar a próxima.
* **Mover para as Colunas (`y` entre `0` e `6`):**
  * Se a coluna de destino estiver vazia, aceita qualquer carta.
  * Caso contrário, exige **cor alternada** (vermelho `C`/`O` com preto `P`/`E`) e **ordem crescente** (`cartaOrigem == topoDestino + 1`).
* **Mover para as Fundações (`y` entre `8` e `11`):**
  * A carta deve ter o naipe correspondente à fundação escolhida.
  * Se a fundação estiver vazia, aceita qualquer carta daquele naipe; caso contrário, exige **ordem decrescente** (`cartaOrigem < topoFundacao`).
* **Condição de Vitória:** O jogo termina quando todas as quatro fundações atingirem o valor `1` (Ás) no topo, exibindo o histórico completo de movimentos válidos (`x,y`).

## ▶️ Como Executar
1. Clone o repositório:
   ```bash
   git clone [https://github.com/Joao-Costa13/jogo-paciencia.git](https://github.com/Joao-Costa13/jogo-paciencia.git)