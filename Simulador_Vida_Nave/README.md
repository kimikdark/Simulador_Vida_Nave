# A Jornada de Sobrevivência

## Capítulo 1: O Despertar (O Estado do Jogo)
### Etapa 1

O objetivo aqui é isolar a lógica do jogo da interface visual.

- **Micro-Task 1.1:** Cria a classe `EstadoJogo.cs`. Adiciona propriedades automáticas (`int`) para Fome, Energia, Felicidade, Reputação, Vitalidade e Dinheiro. Define valores iniciais (ex: tudo a 100, Dinheiro a 50).
- **Micro-Task 1.2:** Na classe, cria os métodos de ação: `Comer()`, `Dormir()`, `Lazer()` e `Trabalhar()`. Dentro de cada um, programa os "ganhos e perdas" (ex: `Comer()` aumenta Fome em 20, mas tira 10 de Dinheiro).

---

## Capítulo 2: A Ponte entre Mundos (Ligar a UI às Variáveis)
### Etapa 2

Fazer com que o Form principal mostre a verdade sobre o estado do teu herói.

- **Micro-Task 2.1:** No teu `FormPrincipal`, instancia a classe: `private EstadoJogo _jogo = new EstadoJogo();`.
- **Micro-Task 2.2:** Cria um método público no Form chamado `AtualizarInterface()`. Ele deve ler os valores de `_jogo` e atualizar as `ProgressBar.Value` e a label do dinheiro.
- **Micro-Task 2.3:** Nos eventos de clique dos botões atuais (Comer, Trabalhar, etc.), chama o método correspondente da classe (ex: `_jogo.Comer();`) e, logo a seguir, chama o `AtualizarInterface()`.

---

## Capítulo 3: A Ameaça do Tempo (O Timer e Multiplicadores)
### Etapa 3

O mundo ganha vida própria. O tempo passa e a morte espreita.

- **Micro-Task 3.1:** Arrasta um componente `Timer` para o teu Form. Define o `Interval` para 1000 (1 segundo) e ativa-o (`Enabled = true`).
- **Micro-Task 3.2:** No evento `Tick` do Timer, cria a lógica de decaimento básico (ex: a cada segundo, a Fome desce 1, a Energia desce 1). Chama o `AtualizarInterface()`.
- **Micro-Task 3.3 (A Lógica Avançada):** Adiciona os teus modificadores condicionais: `if (_jogo.Vitalidade < 30) { _jogo.Fome -= 2; } else { _jogo.Fome -= 1; }`.
- **Micro-Task 3.4:** Cria a condição de Game Over. Se a Vitalidade ou a Fome chegarem a 0, para o Timer e mostra uma `MessageBox` a dizer "Foste de vela!".

---

## Capítulo 4: O Portal (Login e Personagens)
### Etapa 4

O jogo expande-se para além de uma única sessão.

- **Micro-Task 4.1:** Cria um novo Form chamado `FormLogin`. Configura o programa para iniciar por este ecrã.
- **Micro-Task 4.2:** Cria uma classe `Personagem` (com Nome, Classe ou Alinhamento Moral) e faz com que o `EstadoJogo` pertença a um Personagem.
- **Micro-Task 4.3 (Persistência):** Aprende a guardar os dados. Podes começar por salvar os personagens num ficheiro de texto simples ou JSON, evoluindo mais tarde para uma base de dados local (SQLite).

## Capítulo 5: Ética