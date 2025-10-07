class Palladin : Hero, IMagicUser {
    public Palladin (string name, int level) {
        _name = name;
        _level = level;
    }

    public override void UseAbility() {
        CastSpell();
        Attack();
        LevelUp();
    }
    public void CastSpell() {
        Console.Write($"{_name} читает заклинание ");
    }
    public void Attack() {
        Console.WriteLine("и отправляет в нокаут...");
    }
}