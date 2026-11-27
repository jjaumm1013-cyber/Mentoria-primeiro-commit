/* 
Generate a random number of days until expiration
Display an expiration message based on the days remaining
Display a discount message if a discount applies
*/

using System.IO.Compression;

Random random = new Random();
int dias_ate_expiracao = random.Next(12);
int porcentagem_de_desconto = 0;

Console.WriteLine ($"Sua assinatura irá expirar em {dias_ate_expiracao} dias!");

if (dias_ate_expiracao == 0)
{
    Console.WriteLine ("Sua assinatura expirou!");
}
else if (dias_ate_expiracao == 1)
{
    porcentagem_de_desconto = 20;
    Console.WriteLine ($"Sua assinatura irá expirar amanhã! Renove agora e ganhe {porcentagem_de_desconto}% de desconto na sua mensalidade!");
}
else if (dias_ate_expiracao <= 5)
{
    porcentagem_de_desconto = 10;
    Console.WriteLine ($"Sua assinatura irá expirar em {dias_ate_expiracao} dias! Renove agora e ganhe {porcentagem_de_desconto}% de desconto na sua mensalidade!");
}
else if (dias_ate_expiracao  <= 10)
{
    porcentagem_de_desconto = 5;
    Console.WriteLine ($"Sua assinatura irá expirar em {dias_ate_expiracao} dias! Renove agora e ganhe {porcentagem_de_desconto}% de desconto na sua mensalidade!");
}
else
{
    Console.WriteLine ("");
}