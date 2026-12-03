Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);

yaroslav.Health = 75;

Console.WriteLine(">>> Герой 1 <<<");
Console.WriteLine($"Имя: {yaroslav.Name}");
Console.WriteLine($"Здоровье: {yaroslav.Health}");
Console.WriteLine($"Уровень: {yaroslav.Level}");
Console.WriteLine($"Опыт: {yaroslav.Experience}");

Console.WriteLine();

Console.WriteLine(">>> Герой 2 <<<");
Console.WriteLine($"Имя: {anastasia.Name}");
Console.WriteLine($"Здоровье: {anastasia.Health}");
Console.WriteLine($"Уровень: {anastasia.Level}");
Console.WriteLine($"Опыт: {anastasia.Experience}");

Console.WriteLine();

Console.WriteLine(">>> Герой 3 <<<");
Console.WriteLine($"Имя: {artem.Name}");
Console.WriteLine($"Здоровье: {artem.Health}");
Console.WriteLine($"Уровень: {artem.Level}");
Console.WriteLine($"Опыт: {artem.Experience}");


// проект "каталог игр"
Game sims4 = new Game("The Sims 4", "Life Simulation", 2014);
Game minecraft = new Game("Minecraft", "Sandbox", 2011);
Game ets2 = new Game("Euro Truck Simulator 2", "Truck Simulator", 2012);

minecraft.Rating = 9.1;
sims4.Rating = 8.5;
ets2.Rating = 9.3;

Console.WriteLine(">>> Игра 1 <<<");
Console.WriteLine($"Название: {minecraft.Title}");
Console.WriteLine($"Жанр: {minecraft.Genre}");
Console.WriteLine($"Год выхода: {minecraft.ReleaseYear}");
Console.WriteLine($"Рейтинг: {minecraft.Rating}");

Console.WriteLine();

Console.WriteLine(">>> Игра 2 <<<");
Console.WriteLine($"Название: {sims4.Title}");
Console.WriteLine($"Жанр: {sims4.Genre}");
Console.WriteLine($"Год выхода: {sims4.ReleaseYear}");
Console.WriteLine($"Рейтинг: {sims4.Rating}");

Console.WriteLine();

Console.WriteLine(">>> Игра 3 <<<");
Console.WriteLine($"Название: {ets2.Title}");
Console.WriteLine($"Жанр: {ets2.Genre}");
Console.WriteLine($"Год выхода: {ets2.ReleaseYear}");
Console.WriteLine($"Рейтинг: {ets2.Rating}");