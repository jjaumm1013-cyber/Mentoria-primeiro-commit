string[] matriz = ["B123","C234","A345","C15","B177","G3003","C235","B179"];
foreach (string i in matriz)
{
    if (i.StartsWith("B"))
    {
        Console.WriteLine (i);
    }
}