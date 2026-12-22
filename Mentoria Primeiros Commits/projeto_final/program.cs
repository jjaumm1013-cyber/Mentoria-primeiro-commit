
// Definição de variáveis utilizadas no método
string caminho_arquivo = "controlador_gastos.json";
string[] lista_meses = ["1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12"];
string[] opcoes_validas_menu = ["0", "1", "2", "3", "4"];
string[] opcoes_repetir = ["S", "N"];
string[] categorias_despesas = ["Alimentação", "Transporte", "Lazer", "Contas Fixas"];
string[] categorias_receitas = ["Salário", "Freelance", "Outros"];

Dictionary<string, Dictionary<string, List<registro_valor>>> despesas_por_mes = new();
Dictionary<string, Dictionary<string, List<registro_valor>>> receitas_por_mes = new();

// Inicializa os 12 meses com as categorias vazias
foreach (string mes in lista_meses)
{
    despesas_por_mes[mes] = new Dictionary<string, List<registro_valor>>();
    foreach (string categoria in categorias_despesas)
        despesas_por_mes[mes][categoria] = [];

    receitas_por_mes[mes] = new Dictionary<string, List<registro_valor>>();
    foreach (string categoria in categorias_receitas)
        receitas_por_mes[mes][categoria] = [];
}

// Chamando os métodos do outro arquivo usando "Funcoes."
Funcoes.Carregar_dados_json(caminho_arquivo, receitas_por_mes, despesas_por_mes);

string escolha_menu;

// Menu principal
do
{
    Console.Clear();
    Funcoes.Exibir_cabecalho("CONTROLADOR DE GASTOS", ConsoleColor.Cyan);
    Console.WriteLine("  Bem-vindo ao seu gerenciador financeiro!");
    Console.WriteLine("────────────────────────────────────────────────────");
    Console.WriteLine("  [ 1 ] Consultar saldo e despesas");
    Console.WriteLine("  [ 2 ] Adicionar receitas");
    Console.WriteLine("  [ 3 ] Adicionar despesas");
    Console.WriteLine("  [ 4 ] Alterar receitas ou despesas");
    Console.WriteLine("────────────────────────────────────────────────────");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("  [ 0 ] Salvar alterações e sair do programa");
    Console.ResetColor();
    Console.WriteLine("────────────────────────────────────────────────────");

    escolha_menu = Funcoes.Ler_opcao_valida(
        "\n> Escolha uma das opções do menu acima: ",
        opcoes_validas_menu,
        "Opção inválida! Digite apenas 0, 1, 2, 3 ou 4."
    );

    // Métodos utilizados para cada um dos menus selecionados
    switch (escolha_menu)
    {
        case "1":
            Funcoes.Consultar_saldo_e_despesas(lista_meses, opcoes_repetir, receitas_por_mes, despesas_por_mes);
            break;
        case "2":
            Funcoes.Adicionar_receita(lista_meses, categorias_receitas, opcoes_repetir, receitas_por_mes);
            break;
        case "3":
            Funcoes.Adicionar_despesa(lista_meses, categorias_despesas, opcoes_repetir, receitas_por_mes, despesas_por_mes);
            break;
        case "4":
            Funcoes.Alterar_movimentacao(lista_meses, categorias_receitas, categorias_despesas, opcoes_repetir, receitas_por_mes, despesas_por_mes);
            break;
    }

} while (escolha_menu != "0");

// Salva as alterações feitas em arquivo JSON
// Ao sair (opção 0): salva todas as alterações no arquivo JSON
Console.Clear();
Funcoes.Exibir_cabecalho("ENCERRANDO PROGRAMA", ConsoleColor.Yellow);
Console.Write("Salvando alterações no arquivo JSON");
for (int i = 0; i < 3; i++)
{
    Thread.Sleep(350);
    Console.Write(".");
}

Funcoes.Salvar_dados_json(caminho_arquivo, receitas_por_mes, despesas_por_mes);

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"\n\n✓ Alterações salvas com sucesso em \"{caminho_arquivo}\"!");
Console.ResetColor();
Thread.Sleep(1000);
Console.WriteLine("Até a próxima! Programa encerrado.");
Thread.Sleep(800);