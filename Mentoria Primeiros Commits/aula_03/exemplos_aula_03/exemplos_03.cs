/* 
Operadores de comparação
1. '==' - igual a - Ex: 5 == 5
2. '!=' - não é igual a - Ex: 5 != 3
3. '>' - Maior que - Ex: 10 > 5
4. '<' - menor que - Ex: 5 < 10
5. >= maior ou igual a - Ex: 5 >= 5
6. <= menor ou igual a - Ex: 4 <= 3 (false)
*/

// if executa um bloco se a avaliação booliana é true. O bloco de código é definido por chaves

int total = 14;
if (total >= 15)
{
    Console.WriteLine("You win!");
}
else
{
    Console.WriteLine("Sorry, you lose.");
}

int total2 = 12;

if (total2 >=16)
{
    Console.WriteLine ("You win a new car!");
}
else if (total2 >= 10)
{
    Console.WriteLine ("You win a new laptop");
}
else
{
    Console.WriteLine ("You win a trip for two!");
}

/* 
Operadores lógicos
1. '&&' - true somente se ambos os lados estiverem true - Ex: true && false == false
2. '&#124;&#124' - true se pelo menos um lado estiver true Ex: true &#124;&#124 false == true
3. '!' - inverte o valor booliano - Ex: !true == false
*/

int age = 20;
bool hasTicket = true;

if (age >= 18 && hasTicket)
{
    Console.WriteLine("Entry granted.");
}
else
{
    Console.WriteLine("Entry denied.");
}

bool isWeekend = false;
bool isHoliday = true;

if (isWeekend || isHoliday)
{
    Console.WriteLine("The office is closed.");
}

bool isLoggedIn = false;

if (!isLoggedIn)
{
    Console.WriteLine("Please log in to continue.");
}

int roll1 = 6, roll2 = 6, roll3 = 5;

if ((roll1 == roll2) || (roll2 == roll3) || (roll1 == roll3))
{
    Console.WriteLine("You rolled doubles!");
}