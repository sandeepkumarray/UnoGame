using System;
using System.Data.SQLite;
using System.IO;

namespace UnoGame.Desktop.Services
{
    public class DatabaseService
    {
        private readonly string _connString;

        public DatabaseService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var folder = Path.Combine(appData, "UnoGame");
            Directory.CreateDirectory(folder);
            var dbPath = Path.Combine(folder, "unogame.db");
            _connString = $"Data Source={dbPath};Version=3;";
            Initialize();
        }

        void Initialize()
        {
            if (!File.Exists(GetPath()))
            {
                SQLiteConnection.CreateFile(GetPath());
            }
            using var conn = new SQLiteConnection(_connString);
            conn.Open();

            var createTable = @"
            CREATE TABLE IF NOT EXISTS Users(
              Id INTEGER PRIMARY KEY AUTOINCREMENT,
              Username TEXT NOT NULL UNIQUE,
              Level INTEGER DEFAULT 1,
              Experience INTEGER DEFAULT 0,
              GamesPlayed INTEGER DEFAULT 0,
              GamesWon INTEGER DEFAULT 0
            );
            CREATE TABLE IF NOT EXISTS GameHistory(
              Id INTEGER PRIMARY KEY AUTOINCREMENT,
              UserId INTEGER NOT NULL,
              Mode TEXT NOT NULL,
              Difficulty TEXT NOT NULL,
              Players INTEGER NOT NULL,
              Result TEXT,
              DurationSeconds INTEGER,
              PlayedAt DATETIME DEFAULT CURRENT_TIMESTAMP
            );
            CREATE TABLE IF NOT EXISTS Settings(
              Id INTEGER PRIMARY KEY,
              SoundEnabled INTEGER DEFAULT 1,
              MusicVolume REAL DEFAULT 0.7,
              SfxVolume REAL DEFAULT 0.8,
              Theme TEXT DEFAULT 'Dark'
            );";

            var command = new SQLiteCommand(createTable, conn);
            command.ExecuteNonQuery();

            var commandSett = new SQLiteCommand("INSERT OR IGNORE INTO Settings (Id) VALUES (1);", conn);
            commandSett.ExecuteNonQuery();

            conn.Close();
        }

        string GetPath() => new SQLiteConnectionStringBuilder(_connString).DataSource;

        public SQLiteConnection CreateConnection() => new SQLiteConnection(_connString);
    }

}