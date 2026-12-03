public class Game {
    private string _title = "Без названия";

    public string Title {
        get {
            return _title;
        }
        private set {
            if (string.IsNullOrWhiteSpace(value)) {
                _title = "Без названия";
                return;
            }
            _title = value.Trim();
        }
    }

    public string Genre { get; private set; }
    public int ReleaseYear { get; private set; }
    public double Rating { get; private set; }

    public Game(string title, string genre, int releaseYear) {
        Title = title;

        if (string.IsNullOrWhiteSpace(genre)) {
            Genre = "Неизвестный жанр";
        } else {
            Genre = genre.Trim();
        }

        if (releaseYear < 1950) {
            ReleaseYear = 1950;
        } else if (releaseYear > 2100) {
            ReleaseYear = 2100;
        } else {
            ReleaseYear = releaseYear;
        }

        Rating = 0;
    }

    public void SetRating(double newRating) {
        if (newRating < 0 || newRating > 10) {
            return;
        }
        Rating = newRating;
    }

    public string GetInfo() {
        return $"Игра: {Title}\n" +
               $"Жанр: {Genre}\n" +
               $"Год выпуска: {ReleaseYear}\n" +
               $"Рейтинг: {Rating}";
    }
}