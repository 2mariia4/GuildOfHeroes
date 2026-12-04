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
    public int Rating { get; private set; }
    public int Year { get; private set; }

    public Game(string title, string genre, int rating, int year) {
        Title = title;
        Genre = genre;

        Rating = rating;

        if (Rating < 0) {
            Rating = 0;
        }

        if (Rating > 10) {
            Rating = 10;
        }

        Year = year;
    }

    public void Rate(int score) {
        if (score < 0 || score > 10) {
            return;
        }

        Rating = score;
    }

    public string GetInfo() {
        return $">>> {Title} <<<\n" +
               $"Жанр: {Genre}\n" +
               $"Рейтинг: {Rating}\n" +
               $"Год: {Year}";
    }
}