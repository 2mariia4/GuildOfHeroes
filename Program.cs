Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");
guild.Heroes.Add(yaroslav);
guild.Heroes.Add(anastasia);
guild.Heroes.Add(artem);
guild.Heroes.Add(alexander);
guild.Heroes.Add(sergey);

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.Heroes.Count}");

if (guild.Heroes.Count > 0) {
    Console.WriteLine($"Первый: {guild.Heroes[0].Name}");
    Console.WriteLine($"Последний: {guild.Heroes[guild.Heroes.Count - 1].Name}");
}

Console.WriteLine();
foreach (Hero hero in guild.Heroes) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

int strongCount = 0;
foreach (Hero hero in guild.Heroes) {
    if (hero.Health >= 120) {
        strongCount += 1;
    }
}
Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {strongCount}");

if (guild.Heroes.Count > 0) {
    Hero strongest = guild.Heroes[0];
    foreach (Hero hero in guild.Heroes) {
        if (hero.Health > strongest.Health) {
            strongest = hero;
        }
    }
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}

// Game
Game sims4 = new Game("The Sims 4", "Life Simulation", 8, 2014);
Game minecraft = new Game("Minecraft", "Sandbox", 9, 2011);
Game ets2 = new Game("Euro Truck Simulator 2", "Simulation", 9, 2012);
Game spore = new Game("Spore", "God Game", 7, 2008);

GameCatalog catalog = new GameCatalog("Мой каталог игр");
catalog.Games.Add(sims4);
catalog.Games.Add(minecraft);
catalog.Games.Add(ets2);
catalog.Games.Add(spore);

Console.WriteLine();
Console.WriteLine($">>> {catalog.Title}: {catalog.Games.Count} записей <<<");

if (catalog.Games.Count > 0) {
    Console.WriteLine($"Первая: {catalog.Games[0].Title}");
    Console.WriteLine($"Последняя: {catalog.Games[catalog.Games.Count - 1].Title}");
}

Console.WriteLine();
foreach (Game game in catalog.Games) {
    Console.WriteLine(game.GetInfo());
    Console.WriteLine();
}

int topRated = 0;
foreach (Game game in catalog.Games) {
    if (game.Rating >= 9) {
        topRated += 1;
    }
}
Console.WriteLine($"Игр с рейтингом от 9: {topRated}");