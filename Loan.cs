public class Loan {
    public int Id { get; private set; }
    public int MinRating { get; private set; }
    public Game? BorrowedGame { get; private set; }
    public LoanStatus Status { get; private set; }

    public Loan(int id, int minRating) {
        Id = id;
        MinRating = minRating;
        if (MinRating < 0) {
            MinRating = 0;
        }
        BorrowedGame = null;
        Status = LoanStatus.Open;
    }

    public bool TryStart(Game game) {
        if (Status != LoanStatus.Open) {
            return false;
        }
        if (game.Rating < MinRating) {
            return false;
        }

        BorrowedGame = game;
        Status = LoanStatus.Active;
        return true;
    }

    public bool TryFinish() {
        if (Status != LoanStatus.Active) {
            return false;
        }
        if (BorrowedGame == null) {
            return false;
        }

        BorrowedGame.Rate(10);
        Status = LoanStatus.Returned;
        return true;
    }

    public bool TryCancel() {
        if (Status != LoanStatus.Open && Status != LoanStatus.Active) {
            return false;
        }

        Status = LoanStatus.Cancelled;
        return true;
    }
}