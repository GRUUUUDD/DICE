using System.Text;
using DicePoker.Core.Models;
using DicePoker.Core.Logic;

Console.OutputEncoding = Encoding.UTF8;

while (true)
{
	Console.Clear();
	Console.WriteLine("╔════════════════════════════╗");
	Console.WriteLine("║   DICE POKER - MAIN MENU   ║");
	Console.WriteLine("╚════════════════════════════╝");
	Console.WriteLine();
	Console.WriteLine("1. Новая игра");
	Console.WriteLine("2. Выход");
	Console.Write("\nВыбор: ");

	var choice = Console.ReadLine();

	if (choice == "1")
	{
		var hand = new DiceHand();
		hand.RollAll();

		Console.WriteLine("\nВаша рука:");
		foreach (var die in hand.Dice)
		{
			Console.Write($"[{die.Value}] ");
		}

		var values = hand.Dice.Select(d => d.Value).ToArray();
		var rank = HandEvaluator.Evaluate(values);
		Console.WriteLine($"\n\nКомбинация: {rank}");

		Console.WriteLine("\nНажмите Enter...");
		Console.ReadLine();
	}
	else if (choice == "2")
	{
		break;
	}
}
