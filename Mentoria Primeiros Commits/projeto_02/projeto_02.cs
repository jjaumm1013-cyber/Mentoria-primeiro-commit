/* 
Projeto 2 · Lista de tarefas apresentação 04/12 · entrega 05/12
☐ Menu: 1 adicionar, 2 listar, 3 concluir, 4 remover, 0 sair
☐ Tarefas guardadas numa List<string> e listadas com número
☐ Cada opção do menu é um método
☐ Não quebra se o usuário digitar texto no lugar de número, nem um número fora da lista ( int.TryParse )
Extras (+20 XP cada): prioridade (alta, média, baixa), contador de pendentes e concluídas
*/

#:property PublishAot=false
using System.Text.Json;

// Variáveis declaradas
string? escolha_menu;
List<string> lista_prioridade_alta = [];
List<string> lista_prioridade_media = [];
List<string> lista_prioridade_baixa = [];
List<string> lista_tarefas_concluidas = [];
string[] opcoes_validas_menu = ["0", "1", "2", "3", "4"];
string[] opcoes_prioridade_tarefa = ["1", "2", "3"];

// Ao abrir o programa: lê o JSON se existir e restaura as 4 listas
if (File.Exists("tarefas.json"))
{
    string texto = File.ReadAllText("tarefas.json");
    List<List<string>>? dados_salvos = JsonSerializer.Deserialize<List<List<string>>>(texto);

    if (dados_salvos != null && dados_salvos.Count == 4)
    {
        lista_prioridade_alta.AddRange(dados_salvos[0]);
        lista_prioridade_media.AddRange(dados_salvos[1]);
        lista_prioridade_baixa.AddRange(dados_salvos[2]);
        lista_tarefas_concluidas.AddRange(dados_salvos[3]);
    }
}

// Menu principal do programa
do
{
    Console.Clear();
    Console.WriteLine("========= LISTA DE TAREFAS =========");
    Console.WriteLine("\nMENU");
    Console.WriteLine("\nSelecione uma das opções abaixo:");
    Console.WriteLine("[ 0 ] Finalizar programa");
    Console.WriteLine("[ 1 ] Adicionar tarefas");
    Console.WriteLine("[ 2 ] Visualizar listas");
    Console.WriteLine("[ 3 ] Concluir tarefas");
    Console.WriteLine("[ 4 ] Remover tarefas");

    // Validação da escolha no menu principal
    do
    {
        Console.Write("\nSelecione uma das opções acima: ");
        escolha_menu = Console.ReadLine();
        if (!opcoes_validas_menu.Contains(escolha_menu))
        {
            Console.WriteLine("Opção inválida! Digite apenas 0, 1, 2, 3 ou 4.");
            Thread.Sleep(800);
        }
    } while (!opcoes_validas_menu.Contains(escolha_menu));

    // Chamada dos métodos conforme a escolha
    switch (escolha_menu)
    {
        case "1":
            AdicionarTarefa(lista_prioridade_alta, lista_prioridade_media, lista_prioridade_baixa, opcoes_prioridade_tarefa);
            break;
        case "2":
            VisualizarTarefas(lista_prioridade_alta, lista_prioridade_media, lista_prioridade_baixa, lista_tarefas_concluidas);
            break;
        case "3":
            ConcluirTarefa(lista_prioridade_alta, lista_prioridade_media, lista_prioridade_baixa, lista_tarefas_concluidas, opcoes_prioridade_tarefa);
            break;
        case "4":
            RemoverTarefa(lista_prioridade_alta, lista_prioridade_media, lista_prioridade_baixa, opcoes_prioridade_tarefa);
            break;
    }

} while (escolha_menu != "0");

// Ao sair (opção 0): agrupa as 4 listas e salva no arquivo tarefas.json
List<List<string>> todas_listas = [lista_prioridade_alta, lista_prioridade_media, lista_prioridade_baixa, lista_tarefas_concluidas];
string json = JsonSerializer.Serialize(todas_listas);
File.WriteAllText("tarefas.json", json);

Console.WriteLine("\nDados salvos! Encerrando o programa...");
Thread.Sleep(1000);
Console.WriteLine("Programa encerrado!");

// =====================================================================
// MÉTODOS DAS OPÇÕES DO MENU
// =====================================================================

// [ 1 ] Método para adicionar tarefas
static void AdicionarTarefa(List<string> lista_alta, List<string> lista_media, List<string> lista_baixa, string[] opcoes_prioridade)
{
    Console.WriteLine("\nMENU SELECIONADO: [ 1 ] Adicionar tarefas");
    Thread.Sleep(800);

    Console.Write("Informe qual tarefa você deseja adicionar: ");
    string? tarefa_adicionada = Console.ReadLine();
    string? prioridade_tarefa;

    // Menu para seleção da prioridade da tarefa
    do
    {
        Console.WriteLine("\nInforme qual o grau de prioridade desta tarefa:");
        Console.WriteLine("[ 1 ] Alta");
        Console.WriteLine("[ 2 ] Média");
        Console.WriteLine("[ 3 ] Baixa");
        Console.Write("Prioridade: ");
        prioridade_tarefa = Console.ReadLine();

        if (!opcoes_prioridade.Contains(prioridade_tarefa))
        {
            Console.WriteLine("Opção inválida! Digite apenas 1, 2 ou 3.");
            Thread.Sleep(800);
        }
    } while (!opcoes_prioridade.Contains(prioridade_tarefa));

    // Tratamento para não serem adicionadas tarefas em brano às listas
    if (!string.IsNullOrWhiteSpace(tarefa_adicionada))
    {
        if (prioridade_tarefa == "1") lista_alta.Add(tarefa_adicionada);
        else if (prioridade_tarefa == "2") lista_media.Add(tarefa_adicionada);
        else lista_baixa.Add(tarefa_adicionada);

        Console.WriteLine("\nTarefa adicionada com sucesso!");
    }
    else
    {
        Console.WriteLine("\nTarefa em branco não foi adicionada.");
    }

    Thread.Sleep(1000);
    Console.WriteLine("Pressione Enter para voltar ao menu...");
    Console.ReadLine();
}

// [ 2 ] Método para visualizar todas as listas e contadores
static void VisualizarTarefas(List<string> lista_alta, List<string> lista_media, List<string> lista_baixa, List<string> lista_concluidas)
{
    int total_pendentes = lista_alta.Count + lista_media.Count + lista_baixa.Count;

    Console.WriteLine("\nMENU SELECIONADO: [ 2 ] Visualizar tarefas");
    Thread.Sleep(800);
    Console.WriteLine($"RESUMO: {total_pendentes} pendente(s) | {lista_concluidas.Count} concluída(s)");
    Thread.Sleep(800);

    // Listagem de atividades de alta prioridade
    Console.WriteLine("\nTarefas de ALTA prioridade:");
    if (lista_alta.Count == 0) Console.WriteLine("Não há atividades de ALTA prioridade.");
    else
    {
        int cont_alta = 0;
        foreach (string atividades_alta in lista_alta)
        {
            cont_alta++;
            Console.WriteLine($"{cont_alta} - {atividades_alta}");
        }
    }
    Thread.Sleep(600);

    // Listagem de atividades de média prioridade
    Console.WriteLine("\nTarefas de MÉDIA prioridade:");
    if (lista_media.Count == 0) Console.WriteLine("Não há atividades de MÉDIA prioridade.");
    else
    {
        int cont_media = 0;
        foreach (string atividades_media in lista_media)
        {
            cont_media++;
            Console.WriteLine($"{cont_media} - {atividades_media}");
        }
    }
    Thread.Sleep(600);

    // Listagem de atividades de baixa prioridade
    Console.WriteLine("\nTarefas de BAIXA prioridade:");
    if (lista_baixa.Count == 0) Console.WriteLine("Não há atividades de BAIXA prioridade.");
    else
    {
        int cont_baixa = 0;
        foreach (string atividades_baixa in lista_baixa)
        {
            cont_baixa++;
            Console.WriteLine($"{cont_baixa} - {atividades_baixa}");
        }
    }
    Thread.Sleep(600);

    // Listagem de atividades concluídas
    Console.WriteLine("\nTarefas CONCLUÍDAS:");
    if (lista_concluidas.Count == 0) Console.WriteLine("Nenhuma tarefa foi concluída ainda.");
    else
    {
        int cont_concluidas = 0;
        foreach (string atividades_concluidas in lista_concluidas)
        {
            cont_concluidas++;
            Console.WriteLine($"{cont_concluidas} - {atividades_concluidas}");
        }
    }

    Thread.Sleep(1000);
    Console.WriteLine("\nPressione Enter para voltar ao menu...");
    Console.ReadLine();
}

// [ 3 ] Método para concluir tarefas
static void ConcluirTarefa(List<string> lista_alta, List<string> lista_media, List<string> lista_baixa, List<string> lista_concluidas, string[] opcoes_prioridade)
{
    string[] opcoes_repetir_concluir = ["S", "N"];
    string? repetir_concluir;

    // Menu para selecionar qual a prioridade de tarefas que você deseja concluir
    do
    {
        Console.WriteLine("\nMENU SELECIONADO: [ 3 ] Concluir tarefas");
        Thread.Sleep(800);

        Console.WriteLine("\nTarefas de ALTA prioridade:");
        if (lista_alta.Count == 0) Console.WriteLine("Não há atividades de ALTA prioridade.");
        else
        {
            int cont_alta = 0;
            foreach (string atividades_alta in lista_alta)
            {
                cont_alta++;
                Console.WriteLine($"{cont_alta} - {atividades_alta}");
            }
        }

        Console.WriteLine("\nTarefas de MÉDIA prioridade:");
        if (lista_media.Count == 0) Console.WriteLine("Não há atividades de MÉDIA prioridade.");
        else
        {
            int cont_media = 0;
            foreach (string atividades_media in lista_media)
            {
                cont_media++;
                Console.WriteLine($"{cont_media} - {atividades_media}");
            }
        }

        Console.WriteLine("\nTarefas de BAIXA prioridade:");
        if (lista_baixa.Count == 0) Console.WriteLine("Não há atividades de BAIXA prioridade.");
        else
        {
            int cont_baixa = 0;
            foreach (string atividades_baixa in lista_baixa)
            {
                cont_baixa++;
                Console.WriteLine($"{cont_baixa} - {atividades_baixa}");
            }
        }

        Thread.Sleep(1000);

        string? lista_escolhida_concluir;
        do
        {
            Console.WriteLine("\nDe qual lista deseja concluir uma atividade?");
            Console.WriteLine("[ 1 ] Alta");
            Console.WriteLine("[ 2 ] Média");
            Console.WriteLine("[ 3 ] Baixa");
            Console.Write("Lista: ");
            lista_escolhida_concluir = Console.ReadLine();

            if (!opcoes_prioridade.Contains(lista_escolhida_concluir))
            {
                Console.WriteLine("Opção inválida! Digite apenas 1, 2 ou 3.");
                Thread.Sleep(800);
            }
        } while (!opcoes_prioridade.Contains(lista_escolhida_concluir));

        // Foi utilizaso um switch para selecionar a lista
        List<string> lista_alvo = lista_escolhida_concluir switch
        {
            "1" => lista_alta,
            "2" => lista_media,
            _   => lista_baixa
        };

        // Verifica se a lista de tarefa está vazia
        if (lista_alvo.Count == 0)
        {
            Console.WriteLine("\nEsta lista não possui tarefas pendentes para concluir.");
            Thread.Sleep(1000);
        }
        else
        {
            Console.WriteLine("\nTarefas disponíveis na lista selecionada:");
            int cont_alvo = 0;
            foreach (string tarefa in lista_alvo)
            {
                cont_alvo++;
                Console.WriteLine($"[ {cont_alvo} ] {tarefa}");
            }

            int indice_tarefa;
            bool indice_valido;

            do
            {
                Console.Write("\nDigite o número da tarefa que deseja concluir: ");
                indice_valido = int.TryParse(Console.ReadLine(), out indice_tarefa);

                if (!indice_valido || indice_tarefa < 1 || indice_tarefa > lista_alvo.Count)
                {
                    Console.WriteLine($"Opção inválida! Digite um número entre 1 e {lista_alvo.Count}.");
                    indice_valido = false;
                    Thread.Sleep(800);
                }
            } while (!indice_valido);

            string tarefa_concluida = lista_alvo[indice_tarefa - 1];
            lista_alvo.RemoveAt(indice_tarefa - 1);
            lista_concluidas.Add(tarefa_concluida);

            Console.WriteLine($"\nTarefa \"{tarefa_concluida}\" concluída com sucesso!");
            Thread.Sleep(1000);
        }

        do
        {
            Console.Write("\nDeseja concluir alguma tarefa adicional? [S/N] ");
            repetir_concluir = Console.ReadLine()?.ToUpper();

            if (!opcoes_repetir_concluir.Contains(repetir_concluir))
            {
                Console.WriteLine("Opção inválida! Digite apenas S para SIM ou N para NÃO.");
                Thread.Sleep(800);
            }
        } while (!opcoes_repetir_concluir.Contains(repetir_concluir));

    } while (repetir_concluir == "S");

    Console.WriteLine("\nPressione Enter para voltar ao menu principal...");
    Console.ReadLine();
}

// [ 4 ] Método para remover tarefas
static void RemoverTarefa(List<string> lista_alta, List<string> lista_media, List<string> lista_baixa, string[] opcoes_prioridade)
{
    string[] opcoes_repetir_remover = ["S", "N"];
    string? repetir_remover;

    do
    {
        Console.WriteLine("\nMENU SELECIONADO: [ 4 ] Remover tarefas");
        Thread.Sleep(800);

        Console.WriteLine("\nTarefas de ALTA prioridade:");
        if (lista_alta.Count == 0) Console.WriteLine("Não há atividades de ALTA prioridade.");
        else
        {
            int cont_alta = 0;
            foreach (string atividades_alta in lista_alta)
            {
                cont_alta++;
                Console.WriteLine($"{cont_alta} - {atividades_alta}");
            }
        }

        Console.WriteLine("\nTarefas de MÉDIA prioridade:");
        if (lista_media.Count == 0) Console.WriteLine("Não há atividades de MÉDIA prioridade.");
        else
        {
            int cont_media = 0;
            foreach (string atividades_media in lista_media)
            {
                cont_media++;
                Console.WriteLine($"{cont_media} - {atividades_media}");
            }
        }

        Console.WriteLine("\nTarefas de BAIXA prioridade:");
        if (lista_baixa.Count == 0) Console.WriteLine("Não há atividades de BAIXA prioridade.");
        else
        {
            int cont_baixa = 0;
            foreach (string atividades_baixa in lista_baixa)
            {
                cont_baixa++;
                Console.WriteLine($"{cont_baixa} - {atividades_baixa}");
            }
        }

        Thread.Sleep(1000);

        string? lista_escolhida_remover;
        do
        {
            Console.WriteLine("\nDe qual lista deseja remover uma atividade?");
            Console.WriteLine("[ 1 ] Alta");
            Console.WriteLine("[ 2 ] Média");
            Console.WriteLine("[ 3 ] Baixa");
            Console.Write("Lista: ");
            lista_escolhida_remover = Console.ReadLine();

            if (!opcoes_prioridade.Contains(lista_escolhida_remover))
            {
                Console.WriteLine("Opção inválida! Digite apenas 1, 2 ou 3.");
                Thread.Sleep(800);
            }
        } while (!opcoes_prioridade.Contains(lista_escolhida_remover));

        List<string> lista_alvo = lista_escolhida_remover switch
        {
            "1" => lista_alta,
            "2" => lista_media,
            _   => lista_baixa
        };

        if (lista_alvo.Count == 0)
        {
            Console.WriteLine("\nEsta lista não possui tarefas para remover.");
            Thread.Sleep(1000);
        }
        else
        {
            Console.WriteLine("\nTarefas disponíveis na lista selecionada:");
            int cont_alvo = 0;
            foreach (string tarefa in lista_alvo)
            {
                cont_alvo++;
                Console.WriteLine($"[ {cont_alvo} ] {tarefa}");
            }

            int indice_tarefa;
            bool indice_valido;

            do
            {
                Console.Write("\nDigite o número da tarefa que deseja remover: ");
                indice_valido = int.TryParse(Console.ReadLine(), out indice_tarefa);

                if (!indice_valido || indice_tarefa < 1 || indice_tarefa > lista_alvo.Count)
                {
                    Console.WriteLine($"Opção inválida! Digite um número entre 1 e {lista_alvo.Count}.");
                    indice_valido = false;
                    Thread.Sleep(800);
                }
            } while (!indice_valido);

            string tarefa_removida = lista_alvo[indice_tarefa - 1];
            lista_alvo.RemoveAt(indice_tarefa - 1);

            Console.WriteLine($"\nTarefa \"{tarefa_removida}\" removida com sucesso!");
            Thread.Sleep(1000);
        }

        do
        {
            Console.Write("\nDeseja remover alguma tarefa adicional? [S/N] ");
            repetir_remover = Console.ReadLine()?.ToUpper();

            if (!opcoes_repetir_remover.Contains(repetir_remover))
            {
                Console.WriteLine("Opção inválida! Digite apenas S para SIM ou N para NÃO.");
                Thread.Sleep(800);
            }
        } while (!opcoes_repetir_remover.Contains(repetir_remover));

    } while (repetir_remover == "S");

    Console.WriteLine("\nPressione Enter para voltar ao menu principal...");
    Console.ReadLine();
}