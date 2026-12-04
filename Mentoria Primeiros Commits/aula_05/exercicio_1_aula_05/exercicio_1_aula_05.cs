int [] estoque = [200, 450, 700, 175, 250];

int soma = 0;

foreach (int i in estoque)
{
    Console.WriteLine (i);
    soma += i;
}

Console.WriteLine ($"Temos no estoque um total de {soma} itens.");