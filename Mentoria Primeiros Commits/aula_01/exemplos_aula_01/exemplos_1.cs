// 1. Comandos iniciais

Console.WriteLine ("Hello, World!"); 
Console.WriteLine("Hello" + " " + "world!");
Console.WriteLine("Line 1\nLine 2"); // '\n' para quebrar a linha 
Console.WriteLine("Name:\tAlex"); // '\t' para adicionar um espaço na tabulação
Console.WriteLine("Path: C:\\Users"); // '\\' para inserir uma barra invertida
Console.WriteLine("She said, \"Hi!\""); // '/"' para inserir uma aspa dupla
Console.Write("Hello"); // não quebra linha automaticamente
Console.Write(" ");
Console.Write("world!\n");
Console.WriteLine("Hello"); // quebra a linha automaticamente
Console.WriteLine(" ");
Console.WriteLine("world!");

// 2. Aceitando a entrada do usuário 

Console.Write ("Qual a sua cor favorita? ");
string favorite_color = Console.ReadLine();
Console.WriteLine ("Oh, eu amo " + favorite_color + " também!");

// 3. Manipulando cadeias de caracteres

string first = "Hello";
string last = "World";
string message = first + ", " + last + "!";
Console.WriteLine (message);

Console.Write ("Me informe qual é o seu nome? ");
string name = Console.ReadLine ();
Console.WriteLine ($"Hello, {name}! É um prazer te conhecer!");
Console.WriteLine (name.Length); // .Length retorna o comprimento da função
// .ToUpper() converte o texto para maiúsculas
// .ToLower() converte o texto para minúsculas
// .Replace (old, new) troca caracteres específicos

