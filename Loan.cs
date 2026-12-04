public class Loan {
    public int Id { get; private set; }
    public int MinRating { get; private set; }
    public Game? BorrowedGame { get; private set; }
    public bool IsFinished { get; private set; }

    public Loan(int id, int minRating) {
        Id = id;
        MinRating = minRating;
        if (MinRating < 0) {
            MinRating = 0;
        }
        BorrowedGame = null;
        IsFinished = false;
    }

    public bool TryStart(Game game) {
        if (IsFinished) {
            return false;
        }
        if (BorrowedGame != null) {
            return false;
        }
        if (game.Rating < MinRating) {
            return false;
        }
        BorrowedGame = game;
        return true;
    }

    public bool TryFinish() {
        if (IsFinished) {
            return false;
        }
        if (BorrowedGame == null) {
            return false;
        }

        BorrowedGame.Rate(10);
        IsFinished = true;
        return true;
    }
}