/* 
Ask for the user's name
Ask for the user's age
Display a personalized message that includes both pieces of information
*/

Console.Write ("Me informe qual o seu nome? ");
string name = Console.ReadLine ();
Console.Write ("Me informe qual a sua idade? ");
string idade = Console.ReadLine ();
Console.WriteLine ($"Seu nome é {name} e sua idade é de {idade} anos.");