string [] fraudulent_orders_ids = new string [3];

fraudulent_orders_ids[0] = "A123";
fraudulent_orders_ids[1] = "B456";
fraudulent_orders_ids[2] = "C789";

// string[] fraudulent_orders_ids = ["A123", "B456", "C789"]; você também pode declarar uma lista assim

Console.WriteLine ($"first: {fraudulent_orders_ids[0]}");
Console.WriteLine ($"second: {fraudulent_orders_ids[1]}");
Console.WriteLine ($"third: {fraudulent_orders_ids[2]}");

fraudulent_orders_ids[0] = "F000";

Console.WriteLine ($"Reassign first: {fraudulent_orders_ids[0]}");
Console.WriteLine ($"The are {fraudulent_orders_ids.Length} fraudulent orders to process.");

string[] names = { "Rowena", "Robin", "Bao" };
foreach (string name in names)
{
    Console.WriteLine(name);
}