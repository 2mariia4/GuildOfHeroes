public class Game {
    public string Title;
    public string Genre;
    public int ReleaseYear;
    public double Rating;

    public Game(string title, string genre, int releaseYear) {
        Title = title;
        Genre = genre;
        ReleaseYear = releaseYear;
        Rating = 0;
    }

    public void SetRating(double newRating) {
        if (newRating < 0 || newRating > 10) {
            return;
        }
        Rating = newRating;
    }
}