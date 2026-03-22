using System;
using Dapper;
using UnoGame.Desktop.Model;
using UnoGame.Desktop.Services;

namespace UnoGame.Desktop.Data.Repositories
{
    public class GameHistoryRepository
    {
        private readonly DatabaseService _db;

        public GameHistoryRepository(DatabaseService db) => _db = db;

        public void Insert(GameHistory history)
        {
            using var conn = _db.CreateConnection();
            conn.Execute(@"
                INSERT INTO GameHistory (UserId, Mode, Difficulty, Players, Result, DurationSeconds, PlayedAt)
                VALUES (@UserId, @Mode, @Difficulty, @Players, @Result, @DurationSeconds, @PlayedAt)", history);
        }

        public List<GameHistory> GetByUser(int userId)
        {
            using var conn = _db.CreateConnection();
            return conn.Query<GameHistory>(
                "SELECT * FROM GameHistory WHERE UserId = @UserId ORDER BY PlayedAt DESC",
                new { UserId = userId }).ToList();
        }
    }
}