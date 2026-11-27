/* 
Roll the dice
Display the roll and total
Award a bonus for doubles or triples
Display the final result
*/

Random dice = new Random();
int roll1 = dice.Next(1, 7);
int roll2 = dice.Next(1, 7);
int roll3 = dice.Next(1, 7);
int total = roll1 + roll2 + roll3;

Console.WriteLine ($"Você rodou {roll1} no primeiro dado, {roll2} no segundo dado e {roll3} no terceiro dado, totalizando {total}");

if ((roll1 == roll2) && (roll2 == roll3))
{
    Console.WriteLine ("Prêmio máximo! Você rodou 3 dados iguais!");
}
else if ((roll1 == roll2) || (roll1 == roll3) || (roll2 == roll3))
{
    Console.WriteLine ("Parabéns! Você rodou dois dados iguais!");
}
else
{
    Console.WriteLine ("Que pena! Você não rodou nenhum dado igual.");
}