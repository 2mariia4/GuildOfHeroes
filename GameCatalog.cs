public class GameCatalog {
    private List<Game> _games = new List<Game>();
    private readonly List<Loan> _loans = new List<Loan>();

    public string Title { get; private set; }

    public int GameCount {
        get { return _games.Count; }
    }

    public GameCatalog(string title) {
        Title = title;
    }

    public bool AddGame(Game game) {
        if (FindGameByTitle(game.Title) != null) {
            return false;
        }

        _games.Add(game);
        return true;
    }

    public Game? FindGameByTitle(string title) {
        if (string.IsNullOrWhiteSpace(title)) {
            return null;
        }

        string searchTitle = title.Trim();

        foreach (Game game in _games) {
            if (string.Equals(game.Title, searchTitle, StringComparison.OrdinalIgnoreCase)) {
                return game;
            }
        }

        return null;
    }

    public bool RemoveGame(string title) {
        Game? game = FindGameByTitle(title);
        if (game == null) {
            return false;
        }
        return _games.Remove(game);
    }

    public List<Game> GetGames() {
        List<Game> result = new List<Game>();
        foreach (Game game in _games) {
            result.Add(game);
        }
        return result;
    }

    public int CountTopRated(int minimum) {
        int count = 0;
        foreach (Game game in _games) {
            if (game.Rating >= minimum) {
                count += 1;
            }
        }
        return count;
    }

    public bool AddLoan(Loan loan) {
        if (loan.Status != LoanStatus.Open) {
            return false;
        }
        if (FindLoan(loan.Id) != null) {
            return false;
        }
        _loans.Add(loan);
        return true;
    }

    public Loan? FindLoan(int loanId) {
        foreach (Loan loan in _loans) {
            if (loan.Id == loanId) {
                return loan;
            }
        }
        return null;
    }

    public bool IsGameBusy(Game game) {
        foreach (Loan loan in _loans) {
            if (loan.Status == LoanStatus.Active && loan.BorrowedGame == game) {
                return true;
            }
        }
        return false;
    }
}