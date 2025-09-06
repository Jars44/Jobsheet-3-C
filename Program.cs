using PBO;

Fighter hero = new Fighter();
hero.Nama = "Alucard";
hero.Health = 100;
hero.Level = 4;

Fighter hero2 = new Fighter();
hero2.Nama = "Balmond";
hero2.Health = 80;
hero2.Level = 9;

Console.WriteLine("DAFTAR HERO");
Console.WriteLine($"Nama: {hero.Nama}, Health: {hero.Health}, Level: {hero.Level}");
Console.WriteLine($"Nama: {hero2.Nama}, Health: {hero2.Health}, Level: {hero2.Level}");

Console.WriteLine("PENGUJIAN METHOD");
hero.Attack(hero2);
hero2.Attack(hero);
hero.Heal();

Console.WriteLine("INFORMASI HEALTH TERKINI");
Console.WriteLine($"{hero.Nama}, Memiliki health: {hero.Health}");
Console.WriteLine($"{hero2.Nama}, Memiliki health: {hero2.Health}");