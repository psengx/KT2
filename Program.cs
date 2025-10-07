Hero mag = new Wizard("Wizard", 43);
Hero physics = new Warrior("Warrior", 12);
Hero pallad = new Palladin("Palladin", 99);

HeroManager<Hero> randomHeroes = new HeroManager<Hero>([mag, physics, pallad]);

randomHeroes.DisplayHeroes();
Console.WriteLine();

mag.UseAbility();
physics.UseAbility();
pallad.UseAbility();
Console.WriteLine();

mag.LevelUp();
Console.WriteLine();

randomHeroes.LevelUpHero("Palladin");
randomHeroes.AddHero(new Wizard("Name", 54));
randomHeroes.DisplayHeroes();

