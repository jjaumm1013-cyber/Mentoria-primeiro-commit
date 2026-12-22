# 💰 Controlador de Gastos

Aplicação de linha de comando (CLI) desenvolvida em **C# (.NET 10)** para gerenciamento de finanças pessoais, com separação por mês e categoria, validação de saldo, interface colorida no terminal e persistência de dados em JSON.

---

## ✨ Funcionalidades

- **Consulta de saldos e despesas (`[1]`):** Exibe o resumo mensal detalhado, separando receitas e despesas por categoria, com data/hora de cada registro, subtotais e saldo final do mês.
- **Cadastro de receitas (`[2]`):** Permite registrar entradas nas categorias *Salário*, *Freelance* e *Outros*, gravando automaticamente a data e o horário do lançamento (`DateTime.Now`).
- **Cadastro de despesas (`[3]`):** Permite registrar saídas nas categorias *Alimentação*, *Transporte*, *Lazer* e *Contas Fixas*. É feita uma verificação no saldo para que não seja lançada uma despesa maior do que o limite disponível.
- **Alteração de movimentações (`[4]`):** Permite editar o valor de qualquer receita ou despesa já registrada, atualizando a data/hora da modificação e respeitando o limite de saldo para despesas.
- **Persistência em JSON (`[0]`):** Ao encerrar pelo menu, todos os registros são salvos automaticamente em `controlador_gastos.json` (formatado com indentação) e recarregados na próxima execução.
- **Validação de entradas e UX:** Tratamento de entradas inválidas com `Ler_opcao_valida` e `decimal.TryParse`/`int.TryParse`, além de feedback visual com cores no console e pausas sutis (`Thread.Sleep`).

---

## 🗂️ Estrutura do Projeto

```text
projeto_final/
├── program.cs                 # Fluxo principal, inicialização dos dicionários e menu
├── Funcoes.cs                 # Métodos de negócio, interface visual, JSON e records de dados
├── controlador_gastos.json    # Arquivo gerado automaticamente com os dados salvos
└── projeto_final.csproj       # Configuração do projeto .NET
```

### Modelagem dos dados

Os registros são organizados em dicionários aninhados seguindo a hierarquia **Mês → Categoria → Lista de Registros**:

```csharp
Dictionary<string, Dictionary<string, List<registro_valor>>>
```

- `registro_valor(decimal valor, DateTime data_hora)`: armazena cada lançamento com seu valor e timestamp.
- `dados_financeiros`: agrupa `receitas_por_mes` e `despesas_por_mes` para serialização com `System.Text.Json`.

---

## 🚀 Como Executar

### Pré-requisitos
- [.NET SDK](https://dotnet.microsoft.com/download) instalado (versão 10 ou superior).

### Passo a passo

1. Clone ou baixe este repositório e acesse a pasta do projeto no terminal:
   ```bash
   cd projeto_final
   ```
2. Execute a aplicação:
   ```bash
   dotnet run
   ```
3. Utilize os números do menu para navegar entre as opções e finalize escolhendo **`[ 0 ]`** para garantir que as alterações sejam salvas no arquivo `controlador_gastos.json`.

---

## 📝 Convenções

- Variáveis e parâmetros escritos em **`snake_case`**.
- Uso de `decimal` para precisão monetária.

---

## 👤 Autor

Desenvolvido por **João Pedro Gonçalves Barros e Silva**  
GitHub: [@jjaumm1013-cyber](https://github.com/jjaumm1013-cyber)