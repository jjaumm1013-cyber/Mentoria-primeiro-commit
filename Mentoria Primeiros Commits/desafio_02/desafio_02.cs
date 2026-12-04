/* 
Desafio 2
Um herói enfrenta um monstro, um turno de cada vez.
☐ Herói e monstro têm pontos de vida
☐ A cada turno o jogador escolhe: atacar (dano aleatório) ou usar poção
☐ As poções ficam numa lista, que vai diminuindo
☐ O monstro ataca de volta; o jogo termina quando alguém chega a 0 de vida
☐ Ações separadas em métodos ( Atacar() , UsarPocao() …)
Extras: ataque crítico, mais de um monstro, níveis de dificuldade.
*/

// Criação de listas
string[] opcoes_dificuldade = ["1", "2", "3"];
string[] rodada_heroi = ["1", "2"];
string[] ataque_heroi = ["1", "2", "3"];
List<int> pocoes = [50, 50, 50, 50];
Random random = new Random();

string? escolha_dificuldade;
double multiplicador = 1.0;

Console.WriteLine ("VOCÊ CHEGOU NO FINAL DA MASMORRA! SE PREPARE PARA A BATALHA FINAL!");
Thread.Sleep(1000);

// Menu de seleção de dificuldade
Console.WriteLine ("\nEscolha a dificuldade:");
Console.WriteLine ("[ 1 ] Fácil");
Console.WriteLine ("[ 2 ] Normal");
Console.WriteLine ("[ 3 ] Difícil");

do
{
    Console.Write ("Dificuldade: ");
    escolha_dificuldade = Console.ReadLine ();
    if (!opcoes_dificuldade.Contains(escolha_dificuldade))
    {
        Console.WriteLine ("Opção inválida! Escolha apenas [ 1 ], [ 2 ] ou [ 3 ]");
    }
} while (!opcoes_dificuldade.Contains(escolha_dificuldade));

multiplicador = escolha_dificuldade switch
{
    "1" => 0.75, // Fácil
    "2" => 1.0, // Normal
    "3" => 1.25, // Difícil
    _   => 1.0
};

// Variáveis de vida do herói e dos monstros (multiplicador altera os valores com base no nível escolhido)
int vida_heroi = 100;

int max_demongorgon = (int)(150 * multiplicador);
int max_demodog = (int)(100 * multiplicador);
int max_vecna = (int)(250 * multiplicador);

int vida_demongorgon = max_demongorgon;
int vida_demodog = max_demodog;
int vida_vecna = max_vecna;
int rodada = 0;

string? acao_heroi;
string? escolha_heroi;

// Menu de batalha
do
{
    // Adicionado para os monstros não ficarem com vida negativa ao morrer
    if (vida_demodog < 0)
        vida_demodog = 0;
    else if (vida_demongorgon < 0)
        vida_demongorgon = 0;
    else if (vida_vecna < 0)
                vida_vecna = 0;

    rodada++;
    Console.WriteLine ($"\n{rodada}ª RODADA:");
    Console.WriteLine ($"Heroi - Vida: {vida_heroi}/100 | Poções: {pocoes.Count}");
    Console.WriteLine ($"Demongorgon - Vida: {vida_demongorgon}/{max_demongorgon}");
    Console.WriteLine ($"Demodog     - Vida: {vida_demodog}/{max_demodog}");
    Console.WriteLine ($"Vecna       - Vida: {vida_vecna}/{max_vecna}");
    Thread.Sleep(1000);

    Console.WriteLine ("\nÉ o seu turno! Escolha sua ação: ");
    Console.WriteLine ("[ 1 ] Atacar");
    Console.WriteLine ($"[ 2 ] Usar poção ({pocoes.Count} restantes)");
    do
    {
        Console.Write ("Ação: ");
        acao_heroi = Console.ReadLine ();
        if (!rodada_heroi.Contains(acao_heroi))
        {
            Console.WriteLine ("Opção inválida! Escolha apenas [ 1 ] ou [ 2 ]");
        }
    } while (!rodada_heroi.Contains(acao_heroi));
    
    // Turno do herói
    if (acao_heroi == "1")
    {
        Console.WriteLine ("\nQual inimigo você deseja atacar: ");
        Console.WriteLine ($"[ 1 ] Demongorgon - Vida: {vida_demongorgon}/{max_demongorgon}");
        Console.WriteLine ($"[ 2 ] Demodog     - Vida: {vida_demodog}/{max_demodog}");
        Console.WriteLine ($"[ 3 ] Vecna       - Vida: {vida_vecna}/{max_vecna}");
        do
        {
            Console.WriteLine ("Ação: ");
            escolha_heroi = Console.ReadLine ();
            if (!ataque_heroi.Contains(escolha_heroi))
            {
                Console.WriteLine ("Opção inválida! Escolha apenas [ 1 ], [ 2 ] ou [ 3 ]");
            }
        } while (!ataque_heroi.Contains(escolha_heroi));

        switch (escolha_heroi)
        {
            case "1":
            if (vida_demongorgon > 0)
            {
                int roleta_critico = random.Next(1, 11);
                int dano;

                if (roleta_critico <= 2) // Implementada a função de golpe crítico
                {
                    dano = random.Next(65, 76);
                    Console.WriteLine($"VOCÊ ACERTOU UM DANO CRÍTICO! Causou {dano} de dano no Demongorgon!");
                    vida_demongorgon -= dano;
                }
                else
                {
                    dano = random.Next(45, 56);
                    Console.WriteLine($"Você acertou {dano} de dano no Demongorgon.");
                    vida_demongorgon -= dano;
                }
            }
            else
                Console.WriteLine ("O Demongorgon já foi derrotado! Você golpeou o vento.");
            break;

            case "2":
            if (vida_demodog > 0)
            {
                int roleta_critico = random.Next(1, 11);
                int dano;

                if (roleta_critico <= 2)
                {
                    dano = random.Next(65, 76);
                    Console.WriteLine($"VOCÊ ACERTOU UM DANO CRÍTICO! Causou {dano} de dano no Demodog!");
                    vida_demodog -= dano;
                }
                else
                {
                    dano = random.Next(45, 56);
                    Console.WriteLine($"Você acertou {dano} de dano no Demodog.");
                    vida_demodog -= dano;
                }
            }
            else
                Console.WriteLine ("O Demodog já foi derrotado! Você golpeou o vento.");
            break;

            case "3":
            if (vida_vecna > 0)
            {
                int roleta_critico = random.Next(1, 11);
                int dano;

                if (roleta_critico <= 2)
                {
                    dano = random.Next(65, 76);
                    Console.WriteLine($"VOCÊ ACERTOU UM DANO CRÍTICO! Causou {dano} de dano no Vecna!");
                    vida_vecna -= dano;
                }
                else
                {
                    dano = random.Next(45, 56);
                    Console.WriteLine($"Você acertou {dano} de dano no Vecna.");
                    vida_vecna -= dano;
                }
            }
            else
                Console.WriteLine ("O Vecna já foi derrotado! Você golpeou o vento.");
            break;
        }
    }
    else if (acao_heroi == "2")
    {
        if (pocoes.Count > 0)
        {
            pocoes.RemoveAt(0);
            vida_heroi += 50;
            if (vida_heroi > 100)
                vida_heroi = 100;
            Console.WriteLine ("Você usou uma poção e recuperou vida!");
        }
        else
        {
            Console.WriteLine ("Você não tem mais poções!");
        }
    }

    Thread.Sleep(1000);

    // Turno dos monstros (com multiplicador de dano)
    if (vida_demongorgon > 0)
    {
        int dano = (int)(random.Next(6, 12) * multiplicador);
        vida_heroi -= dano;
        Console.WriteLine($"Demogorgon atacou e causou {dano} de dano!");
        Thread.Sleep(1000);
    }

    if (vida_demodog > 0)
    {
        int dano = (int)(random.Next(4, 9) * multiplicador);
        vida_heroi -= dano;
        Console.WriteLine($"Demodog mordeu e causou {dano} de dano!");
        Thread.Sleep(1000);
    }

    if (vida_vecna > 0)
    {
        int dano = (int)(random.Next(10, 18) * multiplicador);
        vida_heroi -= dano;
        Console.WriteLine($"Vecna lançou uma maldição e causou {dano} de dano!");
        Thread.Sleep(1000);
    }

} while (vida_heroi > 0 && (vida_demongorgon > 0 || vida_demodog > 0 || vida_vecna > 0));

Thread.Sleep(1000);

if (vida_demongorgon <= 0 && vida_demodog <= 0 && vida_vecna <= 0)
{
    Console.WriteLine ("\nPARABÉNS! Você passou pela sala final! O tesouro está logo adiante...");
}
else
{
    Console.WriteLine ("\nQue pena! Dessa vez o mal venceu...");
}