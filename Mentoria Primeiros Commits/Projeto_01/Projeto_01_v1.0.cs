/* 
O computador sorteia um número secreto e o jogador tenha adivinhar, recebendo dias até acertar
REQUISITOS:
1. Sortear um número de 1 a 100;
2. Ler o palpite do jogador e dizer se o número secreto é maior ou menor;
3. Repetir até o jogador acertar;
4. No fim, mostrar em quantas tenativas ele acertou.

Extras: 
1. Definir níveis de de dificuldade (1 a 10, 1 a 100, 1 a 1.000);
2. Limite de tentativas;
3. Opção de jogar de novo no final.
*/

Random random = new Random();

// Variáveis para repetir ou encerrar o jogo ao final do desafio
string[] opcoes_repetir = ["S", "N"];
string? repetir; // variável inicia nula

do
{
    Console.Clear(); // Limpa o terminal a cada partida

    // Menu inicial do sorteador
    Console.WriteLine("Bem vindos ao sorteador virtual!");
    Console.WriteLine("Nível 1 - de 1 a 10;");
    Console.WriteLine("Nível 2 - de 1 a 100;");
    Console.WriteLine("Nível 3 - de 1 a 1.000;");

    // Foi criada uma lista delimitando os níveis a serem escolhidos
    string[] opcoes_validas = ["1", "2", "3"];
    string? seletor_de_nivel;

    do
    {
        // Qualquer input fora da lista 'opcoes_validas' será rejeitado, e o loop se repete até que um número válido seja inserido pelo usuário
        Console.Write("Qual nível de dificuldade deseja jogar? ");
        seletor_de_nivel = Console.ReadLine();
        if (!opcoes_validas.Contains(seletor_de_nivel))
        {
            Console.WriteLine("Opção inválida! Digite apenas 1, 2 ou 3.");
        }
    } while (!opcoes_validas.Contains(seletor_de_nivel));

    // Mensagem de confirmação do nível escolhido
    Console.WriteLine($"Nível {seletor_de_nivel} escolhido!");

    // Loop caso a opção 1 seja escolhida
    if (seletor_de_nivel == "1")
    {
        // É sorteado um número de 1 a 10
        int numero_sorteado = random.Next(1, 11);
        int numero_escolhido;
        bool entrada_valida;
        int tentativas = 0;
        int limite_tentativas = 3;
        Console.WriteLine("Você tem um total de 3 TENTATIVAS disponíveis!");

        do
        {
            do
            {
                // No laço mais interno é solicitado que o usuário informe um número
                Console.Write($"{tentativas + 1}ª TENTATIVA: Escolha um número entre 1 a 10: ");
                string? entrada = Console.ReadLine();
                entrada_valida = int.TryParse(entrada, out numero_escolhido) && (numero_escolhido >= 1 && numero_escolhido <= 10);
                // A linha acima pega o input do usuário e transforma em 'int'. Caso o valor esteja dentro do intervalo definido, a variável 'entrada_valida' passa para o próximo loop

                // Verificação da variável 'entrada_valida'. Caso ela esteja fora do intervalo pré-determinado, a mensagem irá aparecer e o loop é reiniciado
                if (!entrada_valida)
                {
                    Console.WriteLine("Entrada inválida! Digite um número inteiro entre 1 e 10!.");
                }
            } while (!entrada_valida);

            // Contador de tentativas
            tentativas++;

            // Este loop foi criado para informar se o número escolhido pelo usuário é maior ou menor do que o número sorteado
            if (numero_escolhido == numero_sorteado)
            {
                Console.WriteLine($"Parabéns! Você acertou o número {numero_sorteado} em {tentativas} tentativa(s)!");
            }
            else if (tentativas >= limite_tentativas)
            {
                Console.WriteLine($"Você Perdeu! Suas {limite_tentativas} tentativas acabaram! O número era {numero_sorteado}. Mais sorte na próxima!");
            }
            else if (numero_escolhido > numero_sorteado)
            {
                Console.WriteLine("O número sorteado é MENOR que o seu palpite. Tente novamente!");
            }
            else
            {
                Console.WriteLine("O número sorteado é MAIOR que o seu palpite. Tente novamente!");
            }
        } while (numero_escolhido != numero_sorteado && tentativas < limite_tentativas); // O laço externo se repete enquanto o número escolhido for diferente do número sorteado ou o limite de tentativas ser atingido
    }

    // O nível 2 funciona da mesma maneira do primeiro nível, mudando apenas o intervalo do número sorteado
    if (seletor_de_nivel == "2")
    {
        // É sorteado um número de 1 a 100
        int numero_sorteado = random.Next(1, 101);
        int numero_escolhido;
        bool entrada_valida;
        int tentativas = 0;
        int limite_tentativas = 10;
        Console.WriteLine("Você tem um total de 10 TENTATIVAS disponíveis!");

        do
        {
            do
            {
                // No laço mais interno é solicitado que o usuário informe um número
                Console.Write($"{tentativas + 1}ª TENTATIVA: Escolha um número entre 1 a 100: ");
                string? entrada = Console.ReadLine();
                entrada_valida = int.TryParse(entrada, out numero_escolhido) && (numero_escolhido >= 1 && numero_escolhido <= 100);
                // A linha acima pega o input do usuário e transforma em 'int'. Caso o valor esteja dentro do intervalo definido, a variável 'entrada_valida' passa para o próximo loop

                // Verificação da variável 'entrada_valida'. Caso ela esteja fora do intervalo pré-determinado, a mensagem irá aparecer e o loop é reiniciado
                if (!entrada_valida)
                {
                    Console.WriteLine("Entrada inválida! Digite um número inteiro entre 1 e 100!.");
                }
            } while (!entrada_valida);

            // Contador de tentativas
            tentativas++;

            // Este loop foi criado para informar se o número escolhido pelo usuário é maior ou menor do que o número sorteado
            if (numero_escolhido == numero_sorteado)
            {
                Console.WriteLine($"Parabéns! Você acertou o número {numero_sorteado} em {tentativas} tentativa(s)!");
            }
            else if (tentativas >= limite_tentativas)
            {
                Console.WriteLine($"Você Perdeu! Suas {limite_tentativas} tentativas acabaram! O número era {numero_sorteado}. Mais sorte na próxima!");
            }
            else if (numero_escolhido > numero_sorteado)
            {
                Console.WriteLine("O número sorteado é MENOR que o seu palpite. Tente novamente!");
            }
            else
            {
                Console.WriteLine("O número sorteado é MAIOR que o seu palpite. Tente novamente!");
            }
        } while (numero_escolhido != numero_sorteado && tentativas < limite_tentativas); // O laço externo se repete enquanto o número escolhido for diferente do número sorteado ou o limite de tentativas ser atingido
    }

    // O nível 3 funciona da mesma maneira do primeiro nível, mudando apenas o intervalo do número sorteado
    if (seletor_de_nivel == "3")
    {
        // É sorteado um número de 1 a 1000
        int numero_sorteado = random.Next(1, 1001);
        int numero_escolhido;
        bool entrada_valida;
        int tentativas = 0;
        int limite_tentativas = 20;
        Console.WriteLine("Você tem um total de 20 TENTATIVAS disponíveis!");

        do
        {
            do
            {
                // No laço mais interno é solicitado que o usuário informe um número
                Console.Write($"{tentativas + 1}ª TENTATIVA: Escolha um número entre 1 a 1000: ");
                string? entrada = Console.ReadLine();
                entrada_valida = int.TryParse(entrada, out numero_escolhido) && (numero_escolhido >= 1 && numero_escolhido <= 1000);
                // A linha acima pega o input do usuário e transforma em 'int'. Caso o valor esteja dentro do intervalo definido, a variável 'entrada_valida' passa para o próximo loop

                // Verificação da variável 'entrada_valida'. Caso ela esteja fora do intervalo pré-determinado, a mensagem irá aparecer e o loop é reiniciado
                if (!entrada_valida)
                {
                    Console.WriteLine("Entrada inválida! Digite um número inteiro entre 1 e 1000!.");
                }
            } while (!entrada_valida);

            // Contador de tentativas
            tentativas++;

            // Este loop foi criado para informar se o número escolhido pelo usuário é maior ou menor do que o número sorteado
            if (numero_escolhido == numero_sorteado)
            {
                Console.WriteLine($"Parabéns! Você acertou o número {numero_sorteado} em {tentativas} tentativa(s)!");
            }
            else if (tentativas >= limite_tentativas)
            {
                Console.WriteLine($"Você Perdeu! Suas {limite_tentativas} tentativas acabaram! O número era {numero_sorteado}. Mais sorte na próxima!");
            }
            else if (numero_escolhido > numero_sorteado)
            {
                Console.WriteLine("O número sorteado é MENOR que o seu palpite. Tente novamente!");
            }
            else
            {
                Console.WriteLine("O número sorteado é MAIOR que o seu palpite. Tente novamente!");
            }
        } while (numero_escolhido != numero_sorteado && tentativas < limite_tentativas); // O laço externo se repete enquanto o número escolhido for diferente do número sorteado ou o limite de tentativas ser atingido
    }

    do
    {
        // Pergunta para jogar novamente
        Console.Write("Deseja jogar novamente? [S/N] ");
        repetir = Console.ReadLine()?.ToUpper();

        // Verificação da pergunta anterior
        if (!opcoes_repetir.Contains(repetir))
        {
            Console.WriteLine("Opção inválida! Digite apenas S para SIM ou N para NÃO.");
        }
    } while (!opcoes_repetir.Contains(repetir));

} while (repetir == "S");

Console.WriteLine("Obrigado por jogar! Até a próxima!");