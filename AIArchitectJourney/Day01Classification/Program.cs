using System;

Console.WriteLine("=== Customer Support Classification ===");
Console.WriteLine();

Console.Write("Enter customer message: ");
var message = Console.ReadLine() ?? string.Empty;

string category;

if (message.Contains("password", StringComparison.OrdinalIgnoreCase))
{
    category = "Password Support";
}
else if (message.Contains("payment", StringComparison.OrdinalIgnoreCase))
{
    category = "Billing Support";
}
else if (message.Contains("refund", StringComparison.OrdinalIgnoreCase))
{
    category = "Refund Support";
}
else
{
    category = "General Support";
}

Console.WriteLine();
Console.WriteLine($"Message: {message}");
Console.WriteLine($"Category: {category}");
Console.WriteLine("Classification completed using traditional rules.");