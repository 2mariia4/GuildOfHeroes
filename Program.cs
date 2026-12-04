Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");
guild.AddHero(yaroslav);
guild.AddHero(anastasia);
guild.AddHero(artem);
guild.AddHero(alexander);
guild.AddHero(sergey);

Console.WriteLine($">>> {guild.Name}: участников {guild.MemberCount} <<<");
Console.WriteLine();

QuestBoard board = new QuestBoard(guild);

Quest floatQuest = new Quest(101, "Вернуть поплавок", 100, 30);
Console.WriteLine($"Поручение добавлено: {board.AddQuest(floatQuest)}");
Console.WriteLine($">>> №{floatQuest.Id}: {floatQuest.Title} <<<");

Console.WriteLine($"Назначение Сергея: {board.TryAssign(101, " сЕрГеЙ ")}");
Hero? assigned = floatQuest.AssignedHero;
if (assigned != null) {
    Console.WriteLine($"Исполнитель: {assigned.Name}");
}
Console.WriteLine($"Опыт после назначения: {sergey.Experience}");

Console.WriteLine($"Завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после завершения: {sergey.Experience}");
Console.WriteLine($"Повторное завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после повтора: {sergey.Experience}");

Console.WriteLine();
Console.WriteLine(floatQuest.GetInfo());
Console.WriteLine(sergey.GetInfo());

// Game
Game sims4     = new Game("The Sims 4", "Life Simulation", 8, 2014);
Game minecraft = new Game("Minecraft", "Sandbox", 9, 2011);
Game ets2      = new Game("Euro Truck Simulator 2", "Simulation", 9, 2012);
Game spore     = new Game("Spore", "God Game", 7, 2008);

GameCatalog catalog = new GameCatalog("Мой каталог игр");

Console.WriteLine();
Console.WriteLine($">>> {catalog.Title} <<<");

Console.WriteLine($"Принят The Sims 4: {catalog.AddGame(sims4)}");
Console.WriteLine($"Принят Minecraft: {catalog.AddGame(minecraft)}");
Console.WriteLine($"Принят ETS2: {catalog.AddGame(ets2)}");
Console.WriteLine($"Принят Spore: {catalog.AddGame(spore)}");

Loan loan = new Loan(301, 8);
Console.WriteLine($"Выдача The Sims 4: {loan.TryStart(sims4)}");
Console.WriteLine($"Повторная выдача: {loan.TryStart(minecraft)}");
Console.WriteLine($"Завершение: {loan.TryFinish()}");
Console.WriteLine($"Повтор завершения: {loan.TryFinish()}");

Game? afterLoan = catalog.FindGameByTitle("The Sims 4");
if (afterLoan != null) {
    Console.WriteLine($"Рейтинг после выдачи: {afterLoan.Rating}");
}