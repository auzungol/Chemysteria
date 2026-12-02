public static class GameSession
{
    public static GameLevel SelectedLevel { get; private set; }
    public static bool HasSelectedLevel =>
        SelectedLevel != GameLevel.None;

    public static void SelectLevel(GameLevel level)
    {
        SelectedLevel = level;
    }

    public static void ClearLevel()
    {
        SelectedLevel = GameLevel.None;
    }
}