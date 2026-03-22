using System;
using Dapper;
using UnoGame.Desktop.Model;
using UnoGame.Desktop.Services;

namespace UnoGame.Desktop.Data.Repositories
{
    public class GameSettingsRepository
    {
        private readonly DatabaseService _db;

        public GameSettingsRepository(DatabaseService db) => _db = db;

        public GameSettings? Get()
        {
            using var conn = _db.CreateConnection();
            return conn.Query<GameSettings>("SELECT * FROM Settings WHERE Id = 1").FirstOrDefault();
        }

        public void Update(GameSettings settings)
        {
            using var conn = _db.CreateConnection();
            conn.Execute(@"
                UPDATE Settings SET
                    SoundEnabled = @SoundEnabled,
                    MusicVolume = @MusicVolume,
                    SfxVolume = @SfxVolume,
                    Theme = @Theme
                WHERE Id = @Id", settings);
        }
    }
}