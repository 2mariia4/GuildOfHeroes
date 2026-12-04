public class GameCatalog {
    public string Title { get; private set; }
    public List<Game> Games { get; private set; } = new List<Game>();

    public GameCatalog(string title) {
        Title = title;
    }
}