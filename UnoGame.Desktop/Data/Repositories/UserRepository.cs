using System.Linq;
using Dapper;
using UnoGame.Desktop.Model;
using UnoGame.Desktop.Services;

namespace UnoGame.Desktop.Data.Repositories
{
    public class UserRepository
    {
        private readonly DatabaseService _db;

        public UserRepository(DatabaseService db) => _db = db;

        public UserProfile? GetByUsername(string username)
        {
            using var conn = _db.CreateConnection();
            return conn.Query<UserProfile>(
                "SELECT * FROM Users WHERE Username = @Username",
                new { Username = username }).FirstOrDefault();
        }

        public void Insert(UserProfile user)
        {
            using var conn = _db.CreateConnection();
            conn.Execute(@"
                INSERT INTO Users (Username, Level, Experience, GamesPlayed, GamesWon)
                VALUES (@Username, @Level, @Experience, @GamesPlayed, @GamesWon)", user);
        }

        public void Update(UserProfile user)
        {
            using var conn = _db.CreateConnection();
            conn.Execute(@"
                UPDATE Users SET
                    Username = @Username,
                    Level = @Level,
                    Experience = @Experience,
                    GamesPlayed = @GamesPlayed,
                    GamesWon = @GamesWon
                WHERE Id = @Id", user);
        }
    }
}