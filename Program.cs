Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);

alexander.TakeDamage(10);
alexander.Heal(10);

Console.WriteLine(">>> Участники готовы <<<");
Console.WriteLine();
Console.WriteLine(yaroslav.GetInfo());
Console.WriteLine();
Console.WriteLine(anastasia.GetInfo());
Console.WriteLine();
Console.WriteLine(artem.GetInfo());
Console.WriteLine();
Console.WriteLine(alexander.GetInfo());
Console.WriteLine($"Предел здоровья Александра: {alexander.MaxHealth}");

// Game
Console.WriteLine();
Console.WriteLine("Game");
Console.WriteLine();

Game sims4 = new Game("  The Sims 4  ", "Life Simulator", 2014);

Console.WriteLine("До действий:");
Console.WriteLine(sims4.GetInfo());

sims4.SetRating(9.5);
Console.WriteLine();
Console.WriteLine($"После SetRating(9.5): {sims4.Rating}");

sims4.SetRating(15);
Console.WriteLine($"После SetRating(15): {sims4.Rating} (недопустимое значение отклонено)");

sims4.SetRating(-3);
Console.WriteLine($"После SetRating(-3): {sims4.Rating} (недопустимое значение отклонено)");

Console.WriteLine();
Console.WriteLine("Проверка границ конструктора:");

Game lowYear = new Game("Old Game", "Retro", 1900);
Console.WriteLine($"Год 1900 → {lowYear.ReleaseYear}");

Game highYear = new Game("Future Game", "Sci-Fi", 3000);
Console.WriteLine($"Год 3000 → {highYear.ReleaseYear}");

Game emptyTitle = new Game("   ", "Arcade", 2020);
Console.WriteLine($"Пустое название → [{emptyTitle.Title}]");

Console.WriteLine();
Console.WriteLine("Изменение одного объекта не влияет на другой:");
Console.WriteLine($"Sims 4 рейтинг: {sims4.Rating}");
Console.WriteLine($"Old Game рейтинг: {lowYear.Rating}");