using DicePoker.Core.Models;

Console.WriteLine("=== Dice Poker ===");

var die = new Die();
Console.WriteLine($"Первый бросок: {die.Value}");

die.Roll();
Console.WriteLine($"Второй бросок: {die.Value}");

Console.WriteLine("\nНажмите Enter для выхода...");
Console.ReadLine();
