abstract class Hero {
    protected string _name;
    protected int _level;
    public string Name { get { return _name; } set { _name = value; } }
    public int Level { get { return _level; } set { _level = value; } }
    public abstract void UseAbility();
    public virtual void LevelUp() {
        if (GameSettings.IsLevelValid(_level)) {
            _level++;
            Console.WriteLine($"Уровень {_name} повышен до {_level}");
        } else {
            Console.WriteLine("Достигнут максимальный уровень");
        }
    }
    public virtual void ShowInfo() {
        Console.WriteLine($"{_name} - {_level}");
    }
}