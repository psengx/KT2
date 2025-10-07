class HeroManager<T> where T : Hero {
    private List<T> _heroes;
    public List<T> Heroes {
        get { return _heroes; }
    }
    
    public HeroManager (List<T> heroes) {
        _heroes = heroes;
    }

    public void AddHero(T hero) {
        _heroes.Add(hero);
    }
    public void LevelUpHero(string name) {
        T hero = _heroes.FirstOrDefault(p => p.Name == name);
        if (_heroes.Contains(hero)) {
            hero.LevelUp();
        }
    }
    public void DisplayHeroes() {
        foreach (T hero in _heroes) {
            hero.ShowInfo();
        }
    }
}