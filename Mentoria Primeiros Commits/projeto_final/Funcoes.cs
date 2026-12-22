using System.Text.Json;

// =====================================================================
// MODELOS DE DADOS
// =====================================================================
public record registro_valor(decimal valor, DateTime data_hora);

public record dados_financeiros(
    Dictionary<string, Dictionary<string, List<registro_valor>>> receitas_por_mes,
    Dictionary<string, Dictionary<string, List<registro_valor>>> despesas_por_mes
);

public static class Funcoes
{
    // =====================================================================
    // MÉTODOS DE PERSISTÊNCIA (JSON)
    // =====================================================================

    public static void Salvar_dados_json(
        string caminho_arquivo,
        Dictionary<string, Dictionary<string, List<registro_valor>>> receitas_por_mes,
        Dictionary<string, Dictionary<string, List<registro_valor>>> despesas_por_mes
    )
    {
        dados_financeiros dados_para_salvar = new(receitas_por_mes, despesas_por_mes);
        JsonSerializerOptions opcoes_json = new() { WriteIndented = true };

        string texto_json = JsonSerializer.Serialize(dados_para_salvar, opcoes_json);
        File.WriteAllText(caminho_arquivo, texto_json);
    }

    public static void Carregar_dados_json(
        string caminho_arquivo,
        Dictionary<string, Dictionary<string, List<registro_valor>>> receitas_por_mes,
        Dictionary<string, Dictionary<string, List<registro_valor>>> despesas_por_mes
    )
    {
        if (!File.Exists(caminho_arquivo)) return;

        try
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("Carregando dados salvos");
            for (int i = 0; i < 3; i++)
            {
                Thread.Sleep(250);
                Console.Write(".");
            }
            Console.ResetColor();

            string texto_json = File.ReadAllText(caminho_arquivo);
            dados_financeiros? dados_carregados = JsonSerializer.Deserialize<dados_financeiros>(texto_json);

            if (dados_carregados is not null)
            {
                foreach (var (mes, categorias) in dados_carregados.receitas_por_mes)
                {
                    receitas_por_mes[mes] = categorias;
                }

                foreach (var (mes, categorias) in dados_carregados.despesas_por_mes)
                {
                    despesas_por_mes[mes] = categorias;
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" OK!");
            Console.ResetColor();
            Thread.Sleep(500);
        }
        catch
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n⚠ Aviso: Não foi possível carregar o arquivo JSON anterior. Iniciando com dados vazios.");
            Console.ResetColor();
            Thread.Sleep(1500);
        }
    }

    // =====================================================================
    // MÉTODOS AUXILIARES VISUAIS
    // =====================================================================

    public static void Exibir_cabecalho(string titulo, ConsoleColor cor_borda)
    {
        Console.ForegroundColor = cor_borda;
        Console.WriteLine("╔══════════════════════════════════════════════════╗");
        Console.WriteLine($"║{titulo.PadLeft(25 + titulo.Length / 2).PadRight(50)}║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝");
        Console.ResetColor();
    }

    public static void Exibir_tabela_meses()
    {
        Console.WriteLine("┌──────────────────────────────────────────────────┐");
        Console.WriteLine("│ [ 1 ] Janeiro    [ 2 ] Fevereiro  [ 3 ] Março    │");
        Console.WriteLine("│ [ 4 ] Abril      [ 5 ] Maio       [ 6 ] Junho    │");
        Console.WriteLine("│ [ 7 ] Julho      [ 8 ] Agosto     [ 9 ] Setembro │");
        Console.WriteLine("│ [10 ] Outubro    [11 ] Novembro   [12 ] Dezembro │");
        Console.WriteLine("└──────────────────────────────────────────────────┘");
    }

    // =====================================================================
    // MÉTODOS DO PROGRAMA
    // =====================================================================
    
    public static void Consultar_saldo_e_despesas(
        string[] lista_meses,
        string[] opcoes_repetir,
        Dictionary<string, Dictionary<string, List<registro_valor>>> receitas_por_mes,
        Dictionary<string, Dictionary<string, List<registro_valor>>> despesas_por_mes
    )
    {
        string repetir_pesquisa;

        do
        {
            Console.Clear();
            Exibir_cabecalho("SALDOS E DESPESAS", ConsoleColor.Cyan);
            Console.WriteLine("\nQual mês você deseja visualizar?");
            Exibir_tabela_meses();

            string escolha_mes = Ler_opcao_valida(
                "\n> Escolha um mês (1 a 12): ",
                lista_meses,
                "Opção inválida! Digite um número entre 1 e 12."
            );

            Console.WriteLine($"\nBuscando registros do mês {escolha_mes}...");
            Thread.Sleep(600);

            Dictionary<string, List<registro_valor>> receitas_do_mes = receitas_por_mes[escolha_mes];
            Dictionary<string, List<registro_valor>> despesas_do_mes = despesas_por_mes[escolha_mes];

            bool teve_receita = receitas_do_mes.Values.Any(lista_valores => lista_valores.Count > 0);
            bool teve_despesa = despesas_do_mes.Values.Any(lista_valores => lista_valores.Count > 0);

            Console.WriteLine($"\n═════════════════ RESUMO DO MÊS {escolha_mes} ═════════════════");

            if (!teve_receita && !teve_despesa)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n  ℹ Não houve movimentações registradas neste mês.");
                Console.ResetColor();
                Thread.Sleep(900);
            }
            else
            {
                decimal total_receitas = 0;
                decimal total_despesas = 0;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n[ + RECEITAS ]");
                Console.ResetColor();
                Thread.Sleep(400);

                List<string> chaves_receitas = [.. receitas_do_mes.Keys];
                for (int i = 0; i < chaves_receitas.Count; i++)
                {
                    string nome_categoria = chaves_receitas[i];
                    List<registro_valor> registros_categoria = receitas_do_mes[nome_categoria];

                    if (registros_categoria.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.WriteLine($"  • {nome_categoria}: Nenhum valor registrado.");
                        Console.ResetColor();
                    }
                    else
                    {
                        decimal subtotal = registros_categoria.Sum(item => item.valor);
                        total_receitas += subtotal;
                        Console.WriteLine($"  • {nome_categoria}: R$ {subtotal:F2} ({registros_categoria.Count} registro(s))");

                        foreach (registro_valor item in registros_categoria)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine($"      └─ R$ {item.valor:F2} em {item.data_hora:dd/MM/yyyy HH:mm:ss}");
                            Console.ResetColor();
                        }
                    }
                }

                Thread.Sleep(500);

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[ - DESPESAS ]");
                Console.ResetColor();
                Thread.Sleep(400);

                List<string> chaves_despesas = [.. despesas_do_mes.Keys];
                for (int i = 0; i < chaves_despesas.Count; i++)
                {
                    string nome_categoria = chaves_despesas[i];
                    List<registro_valor> registros_categoria = despesas_do_mes[nome_categoria];

                    if (registros_categoria.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.WriteLine($"  • {nome_categoria}: Nenhum valor registrado.");
                        Console.ResetColor();
                    }
                    else
                    {
                        decimal subtotal = registros_categoria.Sum(item => item.valor);
                        total_despesas += subtotal;
                        Console.WriteLine($"  • {nome_categoria}: R$ {subtotal:F2} ({registros_categoria.Count} registro(s))");

                        foreach (registro_valor item in registros_categoria)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine($"      └─ R$ {item.valor:F2} em {item.data_hora:dd/MM/yyyy HH:mm:ss}");
                            Console.ResetColor();
                        }
                    }
                }

                Thread.Sleep(500);

                decimal saldo_final = total_receitas - total_despesas;
                Console.WriteLine("\n────────────────────────────────────────────────────");
                Console.WriteLine($"  Total de Receitas: R$ {total_receitas:F2}");
                Console.WriteLine($"  Total de Despesas: R$ {total_despesas:F2}");
                Console.ForegroundColor = saldo_final >= 0 ? ConsoleColor.Green : ConsoleColor.Red;
                Console.WriteLine($"  Saldo do Mês:      R$ {saldo_final:F2}");
                Console.ResetColor();
                Console.WriteLine("────────────────────────────────────────────────────");
                Thread.Sleep(800);
            }

            repetir_pesquisa = Ler_opcao_valida(
                "\n> Deseja fazer uma nova pesquisa? [S/N]: ",
                opcoes_repetir,
                "Opção inválida! Digite apenas S para Sim ou N para Não.",
                converter_para_maiuscula: true
            );

        } while (repetir_pesquisa == "S");
    }

    public static void Adicionar_receita(
        string[] lista_meses,
        string[] categorias_receitas,
        string[] opcoes_repetir,
        Dictionary<string, Dictionary<string, List<registro_valor>>> receitas_por_mes
    )
    {
        string repetir_cadastro;

        do
        {
            Console.Clear();
            Exibir_cabecalho("ADICIONAR RECEITAS", ConsoleColor.Green);
            Console.WriteLine("\nPara qual mês deseja adicionar a receita?");
            Exibir_tabela_meses();

            string escolha_mes = Ler_opcao_valida(
                "\n> Escolha um mês (1 a 12): ",
                lista_meses,
                "Opção inválida! Digite um número entre 1 e 12."
            );

            Thread.Sleep(300);
            Console.WriteLine("\nSelecione a categoria da receita:");
            Console.WriteLine("────────────────────────────────────────────────────");
            string[] opcoes_categoria = new string[categorias_receitas.Length];
            for (int i = 0; i < categorias_receitas.Length; i++)
            {
                opcoes_categoria[i] = (i + 1).ToString();
                Console.WriteLine($"  [ {i + 1} ] {categorias_receitas[i]}");
            }
            Console.WriteLine("────────────────────────────────────────────────────");

            string escolha_categoria = Ler_opcao_valida(
                "\n> Escolha a categoria: ",
                opcoes_categoria,
                $"Opção inválida! Digite um número entre 1 e {categorias_receitas.Length}."
            );

            string nome_categoria = categorias_receitas[int.Parse(escolha_categoria) - 1];

            decimal valor_receita;
            bool valor_valido;

            do
            {
                Console.Write($"\n> Informe o valor da receita para \"{nome_categoria}\" (R$): ");
                valor_valido = decimal.TryParse(Console.ReadLine(), out valor_receita);

                if (!valor_valido || valor_receita <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("✗ Valor inválido! Digite um número maior que zero.");
                    Console.ResetColor();
                    valor_valido = false;
                    Thread.Sleep(800);
                }
            } while (!valor_valido);

            DateTime agora = DateTime.Now;
            registro_valor novo_registro = new(valor_receita, agora);
            receitas_por_mes[escolha_mes][nome_categoria].Add(novo_registro);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✓ Receita de R$ {valor_receita:F2} adicionada em \"{nome_categoria}\" (Mês {escolha_mes})!");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  Registrado em: {agora:dd/MM/yyyy HH:mm:ss}");
            Console.ResetColor();
            Thread.Sleep(1100);

            repetir_cadastro = Ler_opcao_valida(
                "\n> Deseja adicionar outra receita? [S/N]: ",
                opcoes_repetir,
                "Opção inválida! Digite apenas S para Sim ou N para Não.",
                converter_para_maiuscula: true
            );

        } while (repetir_cadastro == "S");
    }

    public static void Adicionar_despesa(
        string[] lista_meses,
        string[] categorias_despesas,
        string[] opcoes_repetir,
        Dictionary<string, Dictionary<string, List<registro_valor>>> receitas_por_mes,
        Dictionary<string, Dictionary<string, List<registro_valor>>> despesas_por_mes
    )
    {
        string repetir_cadastro;

        do
        {
            Console.Clear();
            Exibir_cabecalho("ADICIONAR DESPESAS", ConsoleColor.Red);
            Console.WriteLine("\nPara qual mês deseja adicionar a despesa?");
            Exibir_tabela_meses();

            string escolha_mes = Ler_opcao_valida(
                "\n> Escolha um mês (1 a 12): ",
                lista_meses,
                "Opção inválida! Digite um número entre 1 e 12."
            );

            decimal total_receitas_mes = receitas_por_mes[escolha_mes].Values.Sum(lista => lista.Sum(item => item.valor));
            decimal total_despesas_mes = despesas_por_mes[escolha_mes].Values.Sum(lista => lista.Sum(item => item.valor));
            decimal saldo_atual_mes = total_receitas_mes - total_despesas_mes;

            Thread.Sleep(300);
            Console.ForegroundColor = saldo_atual_mes > 0 ? ConsoleColor.Green : ConsoleColor.Yellow;
            Console.WriteLine($"\n  Saldo disponível no mês {escolha_mes}: R$ {saldo_atual_mes:F2}");
            Console.ResetColor();

            Console.WriteLine("\nSelecione a categoria da despesa:");
            Console.WriteLine("────────────────────────────────────────────────────");
            string[] opcoes_categoria = new string[categorias_despesas.Length];
            for (int i = 0; i < categorias_despesas.Length; i++)
            {
                opcoes_categoria[i] = (i + 1).ToString();
                Console.WriteLine($"  [ {i + 1} ] {categorias_despesas[i]}");
            }
            Console.WriteLine("────────────────────────────────────────────────────");

            string escolha_categoria = Ler_opcao_valida(
                "\n> Escolha a categoria: ",
                opcoes_categoria,
                $"Opção inválida! Digite um número entre 1 e {categorias_despesas.Length}."
            );

            string nome_categoria = categorias_despesas[int.Parse(escolha_categoria) - 1];

            decimal valor_despesa;
            bool valor_valido;

            do
            {
                Console.Write($"\n> Informe o valor da despesa para \"{nome_categoria}\" (R$): ");
                valor_valido = decimal.TryParse(Console.ReadLine(), out valor_despesa);

                if (!valor_valido || valor_despesa <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("✗ Valor inválido! Digite um número maior que zero.");
                    Console.ResetColor();
                    valor_valido = false;
                    Thread.Sleep(800);
                }
            } while (!valor_valido);

            if (valor_despesa > saldo_atual_mes)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n✗ Saldo insuficiente! A despesa de R$ {valor_despesa:F2} é maior que o saldo disponível (R$ {saldo_atual_mes:F2}).");
                Console.WriteLine("  A despesa NÃO foi adicionada.");
                Console.ResetColor();
                Thread.Sleep(1400);
            }
            else
            {
                DateTime agora = DateTime.Now;
                registro_valor novo_registro = new(valor_despesa, agora);
                despesas_por_mes[escolha_mes][nome_categoria].Add(novo_registro);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n✓ Despesa de R$ {valor_despesa:F2} adicionada em \"{nome_categoria}\" (Mês {escolha_mes})!");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"  Registrado em: {agora:dd/MM/yyyy HH:mm:ss}");
                Console.ResetColor();
                Thread.Sleep(1100);
            }

            repetir_cadastro = Ler_opcao_valida(
                "\n> Deseja adicionar outra despesa? [S/N]: ",
                opcoes_repetir,
                "Opção inválida! Digite apenas S para Sim ou N para Não.",
                converter_para_maiuscula: true
            );

        } while (repetir_cadastro == "S");
    }

    public static void Alterar_movimentacao(
        string[] lista_meses,
        string[] categorias_receitas,
        string[] categorias_despesas,
        string[] opcoes_repetir,
        Dictionary<string, Dictionary<string, List<registro_valor>>> receitas_por_mes,
        Dictionary<string, Dictionary<string, List<registro_valor>>> despesas_por_mes
    )
    {
        string repetir_alteracao;
        string[] opcoes_tipo = ["1", "2"];

        do
        {
            Console.Clear();
            Exibir_cabecalho("ALTERAR RECEITAS OU DESPESAS", ConsoleColor.Yellow);
            Console.WriteLine("\nO que você deseja alterar?");
            Console.WriteLine("────────────────────────────────────────────────────");
            Console.WriteLine("  [ 1 ] Receita");
            Console.WriteLine("  [ 2 ] Despesa");
            Console.WriteLine("────────────────────────────────────────────────────");

            string escolha_tipo = Ler_opcao_valida(
                "\n> Escolha uma opção (1 ou 2): ",
                opcoes_tipo,
                "Opção inválida! Digite apenas 1 para Receita ou 2 para Despesa."
            );

            bool eh_receita = escolha_tipo == "1";
            string nome_tipo = eh_receita ? "receita" : "despesa";
            string[] lista_categorias = eh_receita ? categorias_receitas : categorias_despesas;
            Dictionary<string, Dictionary<string, List<registro_valor>>> mapa_alvo = eh_receita ? receitas_por_mes : despesas_por_mes;

            Thread.Sleep(300);
            Console.WriteLine($"\nDe qual mês deseja alterar uma {nome_tipo}?");
            Exibir_tabela_meses();

            string escolha_mes = Ler_opcao_valida(
                "\n> Escolha um mês (1 a 12): ",
                lista_meses,
                "Opção inválida! Digite um número entre 1 e 12."
            );

            Console.WriteLine($"\nCarregando {nome_tipo}s do mês {escolha_mes}...");
            Thread.Sleep(500);

            Dictionary<string, List<registro_valor>> dados_do_mes = mapa_alvo[escolha_mes];
            bool possui_registros_no_mes = dados_do_mes.Values.Any(lista => lista.Count > 0);

            if (!possui_registros_no_mes)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n  ℹ Não há nenhuma {nome_tipo} registrada no mês {escolha_mes} para alterar.");
                Console.ResetColor();
                Thread.Sleep(1100);
            }
            else
            {
                Console.WriteLine($"\n══════════ {nome_tipo.ToUpper()}S DO MÊS {escolha_mes} ══════════");
                string[] opcoes_categoria = new string[lista_categorias.Length];

                for (int i = 0; i < lista_categorias.Length; i++)
                {
                    string nome_cat = lista_categorias[i];
                    List<registro_valor> lista_cat = dados_do_mes[nome_cat];
                    opcoes_categoria[i] = (i + 1).ToString();

                    Console.WriteLine($"\n  [ {i + 1} ] {nome_cat} ({lista_cat.Count} registro(s)):");
                    if (lista_cat.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.WriteLine("        • Nenhum registro nesta categoria.");
                        Console.ResetColor();
                    }
                    else
                    {
                        foreach (registro_valor item in lista_cat)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine($"        └─ R$ {item.valor:F2} em {item.data_hora:dd/MM/yyyy HH:mm:ss}");
                            Console.ResetColor();
                        }
                    }
                }

                Thread.Sleep(400);

                string escolha_categoria = Ler_opcao_valida(
                    "\n> Selecione o número da categoria desejada: ",
                    opcoes_categoria,
                    $"Opção inválida! Digite um número entre 1 e {lista_categorias.Length}."
                );

                string categoria_selecionada = lista_categorias[int.Parse(escolha_categoria) - 1];
                List<registro_valor> registros_selecionados = dados_do_mes[categoria_selecionada];

                if (registros_selecionados.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\n  ℹ A categoria \"{categoria_selecionada}\" não possui registros para alterar.");
                    Console.ResetColor();
                    Thread.Sleep(1100);
                }
                else
                {
                    Console.WriteLine($"\nRegistros em \"{categoria_selecionada}\":");
                    Console.WriteLine("────────────────────────────────────────────────────");
                    for (int i = 0; i < registros_selecionados.Count; i++)
                    {
                        registro_valor item = registros_selecionados[i];
                        Console.WriteLine($"  [ {i + 1} ] R$ {item.valor:F2} em {item.data_hora:dd/MM/yyyy HH:mm:ss}");
                    }
                    Console.WriteLine("────────────────────────────────────────────────────");

                    int indice_registro;
                    bool indice_valido;

                    do
                    {
                        Console.Write("\n> Digite o número do registro que deseja alterar: ");
                        indice_valido = int.TryParse(Console.ReadLine(), out indice_registro);

                        if (!indice_valido || indice_registro < 1 || indice_registro > registros_selecionados.Count)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"✗ Opção inválida! Digite um número entre 1 e {registros_selecionados.Count}.");
                            Console.ResetColor();
                            indice_valido = false;
                            Thread.Sleep(800);
                        }
                    } while (!indice_valido);

                    registro_valor registro_antigo = registros_selecionados[indice_registro - 1];

                    decimal novo_valor;
                    bool valor_valido;

                    do
                    {
                        Console.Write($"\n> Informe o novo valor para substituir R$ {registro_antigo.valor:F2} (R$): ");
                        valor_valido = decimal.TryParse(Console.ReadLine(), out novo_valor);

                        if (!valor_valido || novo_valor <= 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("✗ Valor inválido! Digite um número maior que zero.");
                            Console.ResetColor();
                            valor_valido = false;
                            Thread.Sleep(800);
                        }
                    } while (!valor_valido);

                    if (!eh_receita)
                    {
                        decimal total_receitas_mes = receitas_por_mes[escolha_mes].Values.Sum(lista => lista.Sum(item => item.valor));
                        decimal total_despesas_mes = despesas_por_mes[escolha_mes].Values.Sum(lista => lista.Sum(item => item.valor));
                        decimal saldo_disponivel = (total_receitas_mes - total_despesas_mes) + registro_antigo.valor;

                        if (novo_valor > saldo_disponivel)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"\n✗ Saldo insuficiente! O novo valor (R$ {novo_valor:F2}) é maior que o saldo disponível (R$ {saldo_disponivel:F2}).");
                            Console.WriteLine("  A alteração NÃO foi aplicada.");
                            Console.ResetColor();
                            Thread.Sleep(1400);
                        }
                        else
                        {
                            DateTime agora = DateTime.Now;
                            registros_selecionados[indice_registro - 1] = new registro_valor(novo_valor, agora);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"\n✓ Despesa alterada de R$ {registro_antigo.valor:F2} para R$ {novo_valor:F2}!");
                            Console.ResetColor();
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine($"  Atualizado em: {agora:dd/MM/yyyy HH:mm:ss}");
                            Console.ResetColor();
                            Thread.Sleep(1100);
                        }
                    }
                    else
                    {
                        DateTime agora = DateTime.Now;
                        registros_selecionados[indice_registro - 1] = new registro_valor(novo_valor, agora);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"\n✓ Receita alterada de R$ {registro_antigo.valor:F2} para R$ {novo_valor:F2}!");
                        Console.ResetColor();
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.WriteLine($"  Atualizado em: {agora:dd/MM/yyyy HH:mm:ss}");
                        Console.ResetColor();
                        Thread.Sleep(1100);
                    }
                }
            }

            repetir_alteracao = Ler_opcao_valida(
                "\n> Deseja fazer outra alteração? [S/N]: ",
                opcoes_repetir,
                "Opção inválida! Digite apenas S para Sim ou N para Não.",
                converter_para_maiuscula: true
            );

        } while (repetir_alteracao == "S");
    }

    public static string Ler_opcao_valida(
        string texto_pergunta,
        string[] opcoes_validas,
        string mensagem_erro,
        bool converter_para_maiuscula = false
    )
    {
        string? entrada_usuario;

        do
        {
            Console.Write(texto_pergunta);
            entrada_usuario = Console.ReadLine();

            if (converter_para_maiuscula)
            {
                entrada_usuario = entrada_usuario?.ToUpper();
            }

            if (!opcoes_validas.Contains(entrada_usuario))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ {mensagem_erro}");
                Console.ResetColor();
                Thread.Sleep(800);
            }
        } while (!opcoes_validas.Contains(entrada_usuario));

        return entrada_usuario!;
    }
}