class Warrior : Hero, IPhysicalFighter {
    public Warrior (string name, int level) {
        _name = name;
        _level = level;
    }

    public override void UseAbility() {
        Attack();
        LevelUp();
    }
    public void Attack() {
        Console.WriteLine($"{_name} отправляет в нокаут...");
    }
}