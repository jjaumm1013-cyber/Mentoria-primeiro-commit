/* 
Desafio 1 · 
Jokenpô Pedra, papel e tesoura contra o computador. 
☐ O jogador escolhe pedra, papel ou tesoura; o computador sorteia a dele 
☐ O programa mostra as duas escolhas e quem venceu a rodada 
☐ Partida em melhor de 5, com placar na tela a cada rodada 
☐ Não quebra com opção inválida
Extras: modo "melhor de N" escolhido pelo jogador, estatísticas no fim (vitórias, derrotas, empates).
*/

// Declaração das variáveis
Random random = new Random();
string? escolha_maquina;
string? escolha_jogador;
string[] opcoes_validas = ["1", "2", "3"];
string? seletor_de_nivel;
string nome_jogada_jogador;
string nome_jogada_maquina;
string[] opcoes_repetir = ["S", "N"];
string? repetir;

do // Loop para permitir o usuário jogar novamente.
{
    // Menu inicial do Jokenpô
    Console.Clear();
    int cont_vitorias_jogador = 0;
    int cont_vitorias_maquina = 0;
    int cont_rodadas = 0;
    int cont_empates = 0;
    Console.WriteLine("Bem vindo ao Jokenpô!");
    Console.WriteLine("Informe qual nível você quer jogar:");
    Console.WriteLine("[1] Melhor de 3");
    Console.WriteLine("[2] Melhor de 5");
    Console.WriteLine("[3] Melhor de 7");

    do
    {
        // Laço para determinar qual será o nível escolhido. Programa so segue após selecionar uma opção válida.
        Console.Write("Qual formato você deseja jogar? ");
        seletor_de_nivel = Console.ReadLine();
        if (!opcoes_validas.Contains(seletor_de_nivel))
        {
            Console.WriteLine("Opção inválida! Digite apenas 1, 2 ou 3.");
        }
    } while (!opcoes_validas.Contains(seletor_de_nivel));

    // Define a meta de vitórias usando switch
    int vitorias_necessarias = seletor_de_nivel switch
    {
        "1" => 2, // Melhor de 3
        "2" => 3, // Melhor de 5
        "3" => 4, // Melhor de 7
        _   => 3
    };

    // Loop da partida inteira
    do
    {
        Console.Clear();
        Console.WriteLine($"--- RODADA {cont_rodadas + 1} | PLACAR: Você {cont_vitorias_jogador} x {cont_vitorias_maquina} Máquina ---");
        Console.WriteLine("Escolha apenas o número: ");
        Console.WriteLine("[1] Pedra");
        Console.WriteLine("[2] Papel");
        Console.WriteLine("[3] Tesoura");

        // Loop interno apenas para validar a jogada do usuário
        do
        {
            Console.Write("Qual a sua escolha? ");
            escolha_jogador = Console.ReadLine();
            if (!opcoes_validas.Contains(escolha_jogador))
            {
                Console.WriteLine("Opção inválida! Digite apenas 1, 2 ou 3.");
            }
        } while (!opcoes_validas.Contains(escolha_jogador));

        // Opção para máquina sortear sua escolha na rodada
        escolha_maquina = random.Next(1, 4).ToString();

        nome_jogada_jogador = escolha_jogador switch
        {
            "1" => "Pedra",
            "2" => "Papel",
            "3" => "Tesoura",
            _   => "Inválido"
        };

        nome_jogada_maquina = escolha_maquina switch
        {
            "1" => "Pedra",
            "2" => "Papel",
            "3" => "Tesoura",
            _   => "Inválido"
        };

        Console.WriteLine($"\nVocê escolheu {nome_jogada_jogador} e a máquina escolheu {nome_jogada_maquina}.");

        if (escolha_maquina == escolha_jogador)
        {
            cont_rodadas++;
            cont_empates++;
            Console.WriteLine("Rodada terminou em empate! Vamos novamente!");
        }
        else if ((escolha_jogador == "1" && escolha_maquina == "3") || (escolha_jogador == "2" && escolha_maquina == "1") || (escolha_jogador == "3" && escolha_maquina == "2"))
        {
            cont_rodadas++;
            cont_vitorias_jogador++;
            Console.WriteLine("Parabéns! Você ganhou esta rodada!");
        }
        else
        {
            cont_rodadas++;
            cont_vitorias_maquina++;
            Console.WriteLine("Que pena! Eu ganhei esta rodada!");
        }

        Console.WriteLine("\nPressione Enter para continuar...");
        Console.ReadLine();

    } while (cont_vitorias_jogador < vitorias_necessarias && cont_vitorias_maquina < vitorias_necessarias);

    Console.WriteLine ("====== PLACAR FINAL ======");
    Console.WriteLine ($" Total de rodadas: {cont_rodadas}");
    Console.WriteLine ($" Vitórias do jogador: {cont_vitorias_jogador}");
    Console.WriteLine ($" Vitórias da máquina: {cont_vitorias_maquina}");
    Console.WriteLine ($" Total de empates: {cont_empates}");
    Console.WriteLine ("==========================");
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

