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

List<Hero> members = guild.GetMembers();

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.MemberCount}");

if (members.Count > 0) {
    Console.WriteLine($"Первый: {members[0].Name}");
    Console.WriteLine($"Последний: {members[members.Count - 1].Name}");
}

Console.WriteLine();
foreach (Hero hero in members) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

Hero? found = guild.FindHeroByName(" аРтЁм ");
if (found != null) {
    Console.WriteLine($"Найден по запросу « аРтЁм »: {found.Name}");
} else {
    Console.WriteLine("По запросу « аРтЁм » никого нет.");
}

Console.WriteLine($"Повтор Александра принят: {guild.AddHero(alexander)}");
Console.WriteLine($"Удалён отсутствующий: {guild.RemoveHero("Борис")}");
Console.WriteLine($"Участников после проверок: {guild.MemberCount}");

Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {guild.CountHealthy(120)}");

Hero? strongest = guild.FindStrongest();
if (strongest != null) {
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}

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

Console.WriteLine($"Повтор sims4: {catalog.AddGame(sims4)}");

Game minecraftTwin = new Game("  mInEcRaFt ", "Sandbox", 9, 2011);
Console.WriteLine($"Другой «  mInEcRaFt »: {catalog.AddGame(minecraftTwin)}");

// поиск: найден
Game? foundGame = catalog.FindGameByTitle("  ets2  ");
if (foundGame != null) {
    Console.WriteLine($"Найдено по «  ets2  »: {foundGame.Title}");
} else {
    Console.WriteLine("По «  ets2  » никого нет.");
}

Game? notFound = catalog.FindGameByTitle("Portal 2");
if (notFound != null) {
    Console.WriteLine($"Найдено: {notFound.Title}");
} else {
    Console.WriteLine("Portal 2 не найден.");
}

Console.WriteLine($"Игр до удаления: {catalog.GameCount}");
Console.WriteLine($"Удалён Minecraft: {catalog.RemoveGame("minecraft")}");
Console.WriteLine($"Удалён отсутствующий Portal 2: {catalog.RemoveGame("Portal 2")}");
Console.WriteLine($"Игр после: {catalog.GameCount}");

Console.WriteLine($"Игр с рейтингом от 9: {catalog.CountTopRated(9)}");

List<Game> gamesCopy = catalog.GetGames();
if (gamesCopy.Count > 0) {
    Console.WriteLine($"Первая: {gamesCopy[0].Title}");
    Console.WriteLine($"Последняя: {gamesCopy[gamesCopy.Count - 1].Title}");
}

Console.WriteLine();
foreach (Game game in gamesCopy) {
    Console.WriteLine(game.GetInfo());
    Console.WriteLine();
}