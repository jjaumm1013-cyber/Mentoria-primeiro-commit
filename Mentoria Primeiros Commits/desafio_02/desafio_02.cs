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

Console.WriteLine("VOCÊ CHEGOU NO FINAL DA MASMORRA! SE PREPARE PARA A BATALHA FINAL!");
Thread.Sleep(1000);

// Menu de seleção de dificuldade
Console.WriteLine("\nEscolha a dificuldade:");
Console.WriteLine("[ 1 ] Fácil");
Console.WriteLine("[ 2 ] Normal");
Console.WriteLine("[ 3 ] Difícil");

escolha_dificuldade = LerOpcaoValida("Dificuldade: ", opcoes_dificuldade, "Opção inválida! Escolha apenas [ 1 ], [ 2 ] ou [ 3 ]");

multiplicador = escolha_dificuldade switch
{
    "1" => 0.75, // Fácil
    "2" => 1.0,  // Normal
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
    if (vida_demongorgon < 0)
        vida_demongorgon = 0;
    if (vida_vecna < 0)
        vida_vecna = 0;

    rodada++;
    Console.WriteLine($"\n{rodada}ª RODADA:");
    Console.WriteLine($"Heroi - Vida: {vida_heroi}/100 | Poções: {pocoes.Count}");
    Console.WriteLine($"Demongorgon - Vida: {vida_demongorgon}/{max_demongorgon}");
    Console.WriteLine($"Demodog     - Vida: {vida_demodog}/{max_demodog}");
    Console.WriteLine($"Vecna       - Vida: {vida_vecna}/{max_vecna}");
    Thread.Sleep(1000);

    Console.WriteLine("\nÉ o seu turno! Escolha sua ação: ");
    Console.WriteLine("[ 1 ] Atacar");
    Console.WriteLine($"[ 2 ] Usar poção ({pocoes.Count} restantes)");

    acao_heroi = LerOpcaoValida("Ação: ", rodada_heroi, "Opção inválida! Escolha apenas [ 1 ] ou [ 2 ]");

    // Turno do herói
    if (acao_heroi == "1")
    {
        Console.WriteLine("\nQual inimigo você deseja atacar: ");
        Console.WriteLine($"[ 1 ] Demongorgon - Vida: {vida_demongorgon}/{max_demongorgon}");
        Console.WriteLine($"[ 2 ] Demodog     - Vida: {vida_demodog}/{max_demodog}");
        Console.WriteLine($"[ 3 ] Vecna       - Vida: {vida_vecna}/{max_vecna}");

        escolha_heroi = LerOpcaoValida("Ação: \n", ataque_heroi, "Opção inválida! Escolha apenas [ 1 ], [ 2 ] ou [ 3 ]");

        switch (escolha_heroi)
        {
            case "1":
                vida_demongorgon = Atacar("Demongorgon", vida_demongorgon, random);
                break;

            case "2":
                vida_demodog = Atacar("Demodog", vida_demodog, random);
                break;

            case "3":
                vida_vecna = Atacar("Vecna", vida_vecna, random);
                break;
        }
    }
    else if (acao_heroi == "2")
    {
        vida_heroi = UsarPocao(vida_heroi, pocoes);
    }

    Thread.Sleep(1000);

    // Turno dos monstros (com multiplicador de dano)
    vida_heroi = TurnoMonstros(vida_heroi, vida_demongorgon, vida_demodog, vida_vecna, multiplicador, random);

} while (vida_heroi > 0 && (vida_demongorgon > 0 || vida_demodog > 0 || vida_vecna > 0));

Thread.Sleep(1000);

if (vida_demongorgon <= 0 && vida_demodog <= 0 && vida_vecna <= 0)
{
    Console.WriteLine("\nPARABÉNS! Você passou pela sala final! O tesouro está logo adiante...");
}
else
{
    Console.WriteLine("\nQue pena! Dessa vez o mal venceu...");
}

// =====================================================================
// MÉTODOS SEPARADOS
// =====================================================================

static string LerOpcaoValida(string texto_pergunta, string[] opcoes_validas, string mensagem_erro)
{
    string? entrada_usuario;
    do
    {
        Console.Write(texto_pergunta);
        entrada_usuario = Console.ReadLine();
        if (!opcoes_validas.Contains(entrada_usuario))
        {
            Console.WriteLine(mensagem_erro);
        }
    } while (!opcoes_validas.Contains(entrada_usuario));

    return entrada_usuario!;
}

static int Atacar(string nome_monstro, int vida_monstro, Random random)
{
    if (vida_monstro > 0)
    {
        int roleta_critico = random.Next(1, 11);
        int dano;

        if (roleta_critico <= 2) // Implementada a função de golpe crítico
        {
            dano = random.Next(65, 76);
            Console.WriteLine($"VOCÊ ACERTOU UM DANO CRÍTICO! Causou {dano} de dano no {nome_monstro}!");
            vida_monstro -= dano;
        }
        else
        {
            dano = random.Next(45, 56);
            Console.WriteLine($"Você acertou {dano} de dano no {nome_monstro}.");
            vida_monstro -= dano;
        }
    }
    else
    {
        Console.WriteLine($"O {nome_monstro} já foi derrotado! Você golpeou o vento.");
    }

    return vida_monstro;
}

static int UsarPocao(int vida_heroi, List<int> pocoes)
{
    if (pocoes.Count > 0)
    {
        pocoes.RemoveAt(0);
        vida_heroi += 50;
        if (vida_heroi > 100)
            vida_heroi = 100;
        Console.WriteLine("Você usou uma poção e recuperou vida!");
    }
    else
    {
        Console.WriteLine("Você não tem mais poções!");
    }

    return vida_heroi;
}

static int TurnoMonstros(int vida_heroi, int vida_demongorgon, int vida_demodog, int vida_vecna, double multiplicador, Random random)
{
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

    return vida_heroi;
}