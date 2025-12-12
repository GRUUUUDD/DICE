using System.Text;
using DicePoker.Core.Data.Abstractions;
using DicePoker.Core.Data.Repositories;
using DicePoker.Core.Game;
using DicePoker.Core.Logic;
using DicePoker.Core.Models;
using DicePoker.Core.Services;

// Устанавливаем кодировку для правильного отображения кириллицы в консоли
Console.OutputEncoding = Encoding.UTF8;

// Настройка путей к директориям для хранения данных
string savesDir = Path.Combine(AppContext.BaseDirectory, "data");
string saveFilePath = Path.Combine(savesDir, "save.json");
string recordsFilePath = Path.Combine(savesDir, "records.json");

// Dependency Injection: инициализируем репозитории и бизнес-сервисы
// Репозитории работают с хранилищем (файловая система)
// Сервисы реализуют бизнес-логику приложения
IGameRepository gameRepository = new JsonFileGameRepository(savesDir);
IRecordsRepository recordsRepository = new JsonFileRecordsRepository(recordsFilePath);

GamePersistenceService gamePersistenceService = new GamePersistenceService(gameRepository);
RecordsManagementService recordsService = new RecordsManagementService(recordsRepository, topCount: 10);

/// <summary>
/// Главный цикл приложения - обработка выбора пользователя в главном меню
/// </summary>
while (true)
{
	Console.Clear();
	PrintHeader();
	Console.WriteLine("1) Новая игра");
	Console.WriteLine("2) Загрузить игру");
	Console.WriteLine("3) Таблица рекордов");
	Console.WriteLine("4) Выход");
	Console.Write("\nВыбор: ");
    string? choice = Console.ReadLine();
	switch (choice)
	{
		case "1":
			// Запуск новой игры с двумя игроками
			StartNewGame();
			break;
		case "2":
			// Загрузка и продолжение сохраненной игры
			await LoadAndResume();
			break;
		case "3":
			// Отображение таблицы лучших рекордов
			await ShowRecords();
			break;
		case "4":
			// Выход из приложения
			return;
		default:
			// Неверный выбор - продолжаем цикл
			continue;
	}
}

/// <summary>
/// Выводит заголовок приложения
/// </summary>
void PrintHeader()
{
	Console.WriteLine("=== Кости (Покерные комбинации) ===");
}

/// <summary>
/// Запускает новую игру с двумя игроками.
/// Запрашивает имена игроков и опциональное ограничение времени на ход,
/// затем начинает основной игровой цикл.
/// </summary>
void StartNewGame()
{
	Console.Clear();
	PrintHeader();
	
	// Запрашиваем имена двух игроков
	Console.Write("Имя игрока 1: ");
    string p1 = Console.ReadLine() ?? "Игрок 1";
	Console.Write("Имя игрока 2: ");
    string p2 = Console.ReadLine() ?? "Игрок 2";
	
	// Запрашиваем опциональное ограничение времени на ход
	Console.Write("Ограничение времени на ход (сек, 0 = без ограничения): ");
	int.TryParse(Console.ReadLine(), out int secondsPerMove);

    // Создаем новое состояние игры и запускаем основной цикл
    GameState state = new GameState(p1, p2, secondsPerMove);
	RunGameLoop(state).GetAwaiter().GetResult();
}

/// <summary>
/// Загружает сохраненную игру и продолжает её.
/// Если сохранения нет или оно повреждено, выводит соответствующее сообщение.
/// </summary>
async Task LoadAndResume()
{
    // Проверяем, существует ли сохранение
    bool hasSave = await gamePersistenceService.HasSavedGameAsync();
	if (!hasSave)
	{
		Console.WriteLine("\nНет сохранения. Нажмите Enter.");
		Console.ReadLine();
		return;
	}

    // Загружаем сохраненное состояние игры
    GameState? state = await gamePersistenceService.LoadGameAsync();
	if (state == null)
	{
		Console.WriteLine("\nОшибка загрузки сохранения. Нажмите Enter.");
		Console.ReadLine();
		return;
	}

	// Продолжаем игру с загруженным состоянием
	RunGameLoop(state).GetAwaiter().GetResult();
}

/// <summary>
/// Выводит таблицу лучших рекордов и статистику.
/// Показывает топ-10 игроков по очкам, а также общую статистику.
/// </summary>
async Task ShowRecords()
{
	Console.Clear();
	PrintHeader();

    // Получаем список лучших рекордов
    IReadOnlyList<RecordEntry> list = await recordsService.GetTopRecordsAsync();
	if (list.Count == 0)
	{
		// Если рекордов нет, выводим соответствующее сообщение
		Console.WriteLine("Пока пусто.");
	}
	else
	{
		// Выводим таблицу рекордов
		Console.WriteLine("\n=== Топ-10 рекордов ===\n");
		int i = 1;
		foreach (RecordEntry r in list)
		{
			// Форматируем вывод: номер, имя игрока и его счет
			Console.WriteLine($"{i,2}. {r.PlayerName,-16}  {r.Score,8}");
			i++;
		}

        // Дополнительно показываем статистику рекордов
        RecordsStatistics stats = await recordsService.GetStatisticsAsync();
		Console.WriteLine($"\nВсего записей: {stats.TotalRecords}");
		Console.WriteLine($"Наивысший счет: {stats.HighestScore}");
		Console.WriteLine($"Средний счет: {stats.AverageScore}");
		if (stats.TopPlayer != null)
        {
            Console.WriteLine($"Лидер: {stats.TopPlayer}");
        }
    }
	
	// Ждем нажатия Enter для возврата в меню
	Console.WriteLine("\nEnter чтобы вернуться в меню.");
	Console.ReadLine();
}

/// <summary>
/// Функция, реализует основной игровой цикл.
/// Обрабатывает ходы двух игроков, управляет состоянием игры, сохранениями и отменой последнего действия.
/// Завершается после завершения полной игры (по 1 ходу каждого игрока).
/// </summary>
async Task RunGameLoop(GameState state)
{
    // Стек для отката последнего сделанного переброса (функция undo)
    Stack<GameSnapshot> undoStack = new Stack<GameSnapshot>();
	
	while (true)
	{
		Console.Clear();
		PrintHeader();
		PrintScores(state);
		Console.WriteLine($"\nХод: {state.CurrentPlayer.Name} (пере-бросов осталось: {state.RerollsLeft})");

		// Начинаем новый ход текущего игрока
		state.StartTurn();
		
		// Цикл действий в рамках одного хода
		while (true)
		{
			Console.WriteLine($"\nКости: [{string.Join(",", state.Hand.Values())}]");
			Console.WriteLine($"Подсказка (маска удержания): {HintGenerator.SuggestKeepMask(state.Hand.Values())}");
			Console.WriteLine("\nВыберите действие:");
			Console.WriteLine("1) Перебросить выбранные кости");
			Console.WriteLine("2) Завершить ход");
			Console.WriteLine("3) Сохранить игру");
			Console.WriteLine("4) История");
			Console.WriteLine("5) Отмена последнего действия (undo)");
			Console.WriteLine("6) Выход в главное меню");
			Console.Write("\nВаш выбор: ");

			// Читаем ввод с учетом опционального ограничения времени
			string? answer;
			if (state.SecondsPerMove > 0)
			{
				// Если установлено ограничение времени, используем функцию с таймаутом
				answer = ReadLineWithTimeout(state.SecondsPerMove);
				if (answer is null)
				{
					Console.WriteLine("\nВремя истекло. Ход завершён автоматически.");
					FinalizeTurn(state);
					break;
				}
			}
			else
			{
				// Иначе читаем ввод обычным способом
				answer = Console.ReadLine();
			}

			// Обрабатываем выбор игрока
			switch (answer)
			{
				case "1":
					// Переброс выбранных костей
					if (!state.CanReroll)
					{
						Console.WriteLine("Лимит перебросов в ходу — 2. Больше перебрасывать нельзя.");
						break;
					}
					// Сохраняем текущее состояние в стек для отката
					undoStack.Push(GameSnapshot.FromState(state));
					Console.Write("Введите индексы костей для переброса (0-4, через пробел): ");
                    string input = Console.ReadLine() ?? "";
                    int[] indices = ParseIndices(input);
					state.Reroll(indices);
					break;
				case "2":
					// Завершить ход и подсчитать очки
					FinalizeTurn(state);
					break;
				case "3":
					// Сохранить текущее состояние игры в файл
					await gamePersistenceService.SaveGameAsync(state);
					Console.WriteLine("Игра сохранена.");
					break;
				case "4":
					// Показать историю последних ходов (max 20)
					ShowHistory(state);
					break;
				case "5":
					// Отменить последний переброс (если возможно)
					if (undoStack.Count > 0)
					{
                        GameSnapshot snap = undoStack.Pop();
						state = snap.ToState();
						Console.WriteLine("Откат выполнен.");
					}
					else
					{
						Console.WriteLine("Нечего отменять.");
					}
					break;
				case "6":
					// Выход в главное меню
					return;
				default:
					Console.WriteLine("Неизвестная команда.");
					break;
			}

			// Если выбран пункт 2, выходим из цикла действий хода
			if (answer == "2")
			{
				break;
			}
		}

		// Проверяем, завершена ли игра (после 2-х ходов)
		if (state.TurnNumber > 2)
		{
			Console.Clear();
			PrintHeader();
			PrintScores(state);
			Console.WriteLine("\nИгра завершена!");

            // Определяем победителя
            string winner = state.Player1.Score == state.Player2.Score
				? "Ничья"
				: (state.Player1.Score > state.Player2.Score ? state.Player1.Name : state.Player2.Name);
			Console.WriteLine($"Победитель: {winner}");

			// Сохраняем рекорды обоих игроков в таблицу лучших
			await recordsService.AddRecordAsync(state.Player1.Name, state.Player1.Score);
			await recordsService.AddRecordAsync(state.Player2.Name, state.Player2.Score);

			Console.WriteLine("\nEnter чтобы вернуться в меню.");
			Console.ReadLine();
			return;
		}
	}
}

/// <summary>
/// Функция, завершает ход текущего игрока, показывает результат комбинации и очков.
/// Затем передает ход следующему игроку.
/// </summary>
void FinalizeTurn(GameState state)
{
    // Завершаем ход, подсчитываем комбинацию и добавляем очки к счету игрока
    HandRank rank = state.EndTurnAndScore();
	Console.WriteLine($"\nКомбинация: {rank.Category}, очки: {rank.ScoreValue}");
	Console.WriteLine("Enter для продолжения...");
	Console.ReadLine();
}

/// <summary>
/// Функция, выводит историю последних 20 действий (ходов) в игре.
/// Помогает игроками проследить ход событий в текущей партии.
/// </summary>
void ShowHistory(GameState state)
{
	Console.WriteLine("\nИстория:");
	// Берем последние 20 записей истории
	foreach (string? h in state.History.TakeLast(20))
	{
		Console.WriteLine(h);
	}
}

/// <summary>
/// Функция, выводит текущий счет обоих игроков в одной строке.
/// </summary>
void PrintScores(GameState state)
{
	// Форматируем вывод: имя игрока 1 и его счет, затем имя игрока 2 и его счет
	Console.WriteLine($"{state.Player1.Name}: {state.Player1.Score} | {state.Player2.Name}: {state.Player2.Score}");
}

/// <summary>
/// Функция, читает строку ввода с ограничением времени (таймаут).
/// Возвращает введенную строку или null если время истекло до нажатия Enter.
/// </summary>
string? ReadLineWithTimeout(int seconds)
{
    StringBuilder line = new StringBuilder();
    // Вычисляем время истечения: текущее время + указанное количество секунд
    DateTime end = DateTime.UtcNow.AddSeconds(seconds);
	
	// Цикл проверки доступных клавиш с небольшой задержкой
	while (DateTime.UtcNow < end)
	{
		// Проверяем, была ли нажата клавиша
		if (Console.KeyAvailable)
		{
            ConsoleKeyInfo key = Console.ReadKey(true);
			// Если нажат Enter, возвращаем введенную строку
			if (key.Key == ConsoleKey.Enter)
            {
                return line.ToString();
            }
            // Если нажат Backspace, удаляем последний символ
            if (key.Key == ConsoleKey.Backspace && line.Length > 0)
			{
				line.Length--;
				Console.Write("\b \b");
			}
			// Если нажат обычный символ (не управляющая клавиша), добавляем его
			else if (!char.IsControl(key.KeyChar))
			{
				line.Append(key.KeyChar);
				Console.Write(key.KeyChar);
			}
		}
		// Небольшая задержка для снижения нагрузки на CPU
		Thread.Sleep(10);
	}
	// Если время истекло, возвращаем null
	return null;
}

/// <summary>
/// Функция, парсит строку с индексами костей (через пробел) в массив целых чисел.
/// Фильтрует некорректные значения, оставляя только индексы от 0 до 4 (для 5 костей).
/// </summary>
int[] ParseIndices(string input)
{
	// Разбиваем строку по пробелам, парсим каждую часть в число
	// Фильтруем: берем только корректные индексы (0-4), удаляем дубликаты
	return [.. input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
		.Select(s => int.TryParse(s, out int i) ? i : -1)
		.Where(i => i >= 0 && i < 5)
		.Distinct()];
}
