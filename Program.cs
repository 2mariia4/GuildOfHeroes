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

board.AddQuest(new Quest(101, "Вернуть поплавок", 100, 30));
board.TryAssign(101, "Сергей");
board.TryComplete(101);

board.AddQuest(new Quest(102, "Проверить нижнюю площадку", 100, 10));
board.AddQuest(new Quest(103, "Снять мерки для насоса больницы", 100, 20));
board.AddQuest(new Quest(104, "Обследовать ответвление", 100, 15));

Console.WriteLine($"Сергей на №102: {board.TryAssign(102, "Сергей")}");
Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
Console.WriteLine($"Отмена №102: {board.TryCancel(102)}");
Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
Console.WriteLine($"Завершение №103: {board.TryComplete(103)}");
Console.WriteLine($"Ярослав на №104: {board.TryAssign(104, "Ярослав")}");
Console.WriteLine($"Удалить Сергея: {board.TryRemoveMember("Сергей")}");

Console.WriteLine();
List<Quest> quests = board.GetQuests();
foreach (Quest quest in quests) {
    Console.WriteLine(quest.GetInfo());
}

Console.WriteLine($"Открыто: {board.CountByStatus(QuestStatus.Open)}, " +
                  $"назначено: {board.CountByStatus(QuestStatus.Assigned)}, " +
                  $"выполнено: {board.CountByStatus(QuestStatus.Completed)}, " +
                  $"отменено: {board.CountByStatus(QuestStatus.Cancelled)}");

Quest? yaroslavQuest = board.FindActiveQuest("Ярослав");
if (yaroslavQuest != null) {
    Console.WriteLine($"Ярослав сейчас: №{yaroslavQuest.Id} «{yaroslavQuest.Title}»");
}

Quest? sergeyQuest = board.FindActiveQuest("Сергей");
if (sergeyQuest == null) {
    Console.WriteLine("Сергей сейчас: свободен");
}

Console.WriteLine();
Console.WriteLine(sergey.GetInfo());

// Game
Game sims4 = new Game("The Sims 4", "Life Simulation", 8, 2014);
Game minecraft = new Game("Minecraft", "Sandbox", 9, 2011);
Game ets2 = new Game("Euro Truck Simulator 2", "Simulation", 9, 2012);
Game spore = new Game("Spore", "God Game", 7, 2008);

GameCatalog catalog = new GameCatalog("Мой каталог игр");

Console.WriteLine();
Console.WriteLine($">>> {catalog.Title} <<<");

Console.WriteLine($"Принят The Sims 4: {catalog.AddGame(sims4)}");
Console.WriteLine($"Принят Minecraft: {catalog.AddGame(minecraft)}");
Console.WriteLine($"Принят ETS2: {catalog.AddGame(ets2)}");
Console.WriteLine($"Принят Spore: {catalog.AddGame(spore)}");

Loan loan1 = new Loan(301, 8);
catalog.AddLoan(loan1);

Console.WriteLine($"Старт выдачи The Sims 4: {loan1.TryStart(sims4)}");
Console.WriteLine($"The Sims 4 занята: {catalog.IsGameBusy(sims4)}");

Loan loan2 = new Loan(302, 8);
catalog.AddLoan(loan2);
Console.WriteLine($"Повторный старт для той же игры: {loan2.TryStart(sims4)}");

Console.WriteLine($"Отмена loan1: {loan1.TryCancel()}");
Console.WriteLine($"The Sims 4 занята: {catalog.IsGameBusy(sims4)}");
Console.WriteLine($"Старт loan2 после отмены: {loan2.TryStart(sims4)}");