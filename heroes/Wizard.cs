class Wizard : Hero, IMagicUser {
    public Wizard (string name, int level) {
        _name = name;
        _level = level;
    }

    public override void UseAbility() {
        CastSpell();
        LevelUp();
    }
    public void CastSpell() {
        Console.WriteLine($"{_name} читает заклинание...");
    }

}