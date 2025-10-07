public static class GameSettings {
    public static int MaxLevel = 100;
    public static bool IsLevelValid(int level) {
        return level < MaxLevel ? true : false;
    }
}