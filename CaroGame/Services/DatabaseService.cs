using CaroGame.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CaroGame.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService()
        {
            string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CaroGame");
            Directory.CreateDirectory(dbPath);
            _connectionString = $"Data Source={Path.Combine(dbPath, "caro_game.db")}";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='Players';";
                var result = command.ExecuteScalar();

                if (result == null)
                {
                    command.CommandText = @"
                        CREATE TABLE Players (
                            Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                            Username TEXT NOT NULL UNIQUE,
                            Email TEXT,
                            PasswordHash TEXT NOT NULL,
                            Wins INTEGER NOT NULL DEFAULT 0,
                            Losses INTEGER NOT NULL DEFAULT 0,
                            Draws INTEGER NOT NULL DEFAULT 0,
                            Elo INTEGER NOT NULL DEFAULT 1200
                        );
                        CREATE TABLE Matches (
                            Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                            PlayerXId INTEGER NOT NULL,
                            PlayerOId INTEGER NOT NULL,
                            WinnerId INTEGER,
                            StartTime TEXT NOT NULL,
                            EndTime TEXT,
                            FOREIGN KEY(PlayerXId) REFERENCES Players(Id),
                            FOREIGN KEY(PlayerOId) REFERENCES Players(Id),
                            FOREIGN KEY(WinnerId) REFERENCES Players(Id)
                        );
                        CREATE TABLE Moves (
                            Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                            MatchId INTEGER NOT NULL,
                            PlayerId INTEGER NOT NULL,
                            Row INTEGER NOT NULL,
                            Column INTEGER NOT NULL,
                            MoveNumber INTEGER NOT NULL,
                            FOREIGN KEY(MatchId) REFERENCES Matches(Id),
                            FOREIGN KEY(PlayerId) REFERENCES Players(Id)
                        );
                    ";
                    command.ExecuteNonQuery();

                    // Tự động tạo tài khoản Máy
                    CreatePlayer("Máy", "bot@caro.game", "bot_password");
                }
            }
        }

        public Player AuthenticatePlayer(string username, string password)
        {
            var player = GetPlayerByUsername(username);
            if (player != null && BCrypt.Net.BCrypt.Verify(password, player.PasswordHash))
            {
                return player;
            }
            return null;
        }

        public bool IsUsernameExists(string username)
        {
            return GetPlayerByUsername(username) != null;
        }

        public void CreatePlayer(string username, string email, string password)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO Players (Username, Email, PasswordHash) VALUES ($username, $email, $passwordHash);";
                command.Parameters.AddWithValue("$username", username);
                command.Parameters.AddWithValue("$email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
                command.Parameters.AddWithValue("$passwordHash", passwordHash);
                command.ExecuteNonQuery();
            }
        }

        public Player GetPlayerByUsername(string username)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT * FROM Players WHERE Username = $username;";
                command.Parameters.AddWithValue("$username", username);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapReaderToPlayer(reader);
                    }
                }
            }
            return null;
        }

        public Player GetBotPlayer()
        {
            return GetPlayerByUsername("Máy");
        }

        public Player GetPlayerById(int id)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT * FROM Players WHERE Id = $id;";
                command.Parameters.AddWithValue("$id", id);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapReaderToPlayer(reader);
                    }
                }
            }
            return null;
        }

        public int CreateMatch(Match match)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO Matches (PlayerXId, PlayerOId, StartTime) VALUES ($pX, $pO, $start); SELECT last_insert_rowid();";
                command.Parameters.AddWithValue("$pX", match.PlayerXId);
                command.Parameters.AddWithValue("$pO", match.PlayerOId);
                command.Parameters.AddWithValue("$start", match.StartTime.ToString("o"));
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public void UpdateMatch(Match match)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "UPDATE Matches SET EndTime = $end, WinnerId = $winner WHERE Id = $id;";
                command.Parameters.AddWithValue("$end", match.EndTime?.ToString("o"));
                command.Parameters.AddWithValue("$winner", match.WinnerId.HasValue ? (object)match.WinnerId.Value : DBNull.Value);
                command.Parameters.AddWithValue("$id", match.Id);
                command.ExecuteNonQuery();
            }
        }

        public void CreateMove(Move move)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO Moves (MatchId, PlayerId, Row, Column, MoveNumber) VALUES ($mId, $pId, $r, $c, $mn);";
                command.Parameters.AddWithValue("$mId", move.MatchId);
                command.Parameters.AddWithValue("$pId", move.PlayerId);
                command.Parameters.AddWithValue("$r", move.Row);
                command.Parameters.AddWithValue("$c", move.Column);
                command.Parameters.AddWithValue("$mn", move.MoveNumber);
                command.ExecuteNonQuery();
            }
        }

        // Sửa tên phương thức ở đây
        public List<MatchHistoryItem> GetMatchHistory(int playerId)
        {
            var history = new List<MatchHistoryItem>();
            var currentPlayer = GetPlayerById(playerId);
            if (currentPlayer == null) return history;

            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT 
                        m.Id,
                        pX.Username AS PlayerX,
                        pO.Username AS PlayerO,
                        pW.Username AS Winner,
                        m.StartTime
                    FROM Matches m
                    JOIN Players pX ON m.PlayerXId = pX.Id
                    JOIN Players pO ON m.PlayerOId = pO.Id
                    LEFT JOIN Players pW ON m.WinnerId = pW.Id
                    WHERE m.PlayerXId = $playerId OR m.PlayerOId = $playerId
                    ORDER BY m.StartTime DESC;
                ";
                command.Parameters.AddWithValue("$playerId", playerId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var playerXName = reader["PlayerX"].ToString();
                        var playerOName = reader["PlayerO"].ToString();
                        var opponent = (currentPlayer.Username == playerXName) ? playerOName : playerXName;

                        string result;
                        if (reader["Winner"] == DBNull.Value) result = "Hòa";
                        else result = (reader["Winner"].ToString() == currentPlayer.Username) ? "Thắng" : "Thua";

                        history.Add(new MatchHistoryItem
                        {
                            MatchId = Convert.ToInt32(reader["Id"]),
                            OpponentName = opponent,
                            Result = result,
                            MatchTime = DateTime.Parse(reader["StartTime"].ToString()).ToLocalTime()
                        });
                    }
                }
            }
            return history;
        }

        public (Match, List<Move>) GetMatchById(int matchId)
        {
            Match match = null;
            var moves = new List<Move>();
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                var matchCmd = connection.CreateCommand();
                matchCmd.CommandText = "SELECT * FROM Matches WHERE Id = $id;";
                matchCmd.Parameters.AddWithValue("$id", matchId);
                using (var reader = matchCmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        match = new Match
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            PlayerXId = Convert.ToInt32(reader["PlayerXId"]),
                            PlayerOId = Convert.ToInt32(reader["PlayerOId"]),
                            WinnerId = reader["WinnerId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["WinnerId"]),
                            StartTime = DateTime.Parse(reader["StartTime"].ToString()),
                            EndTime = reader["EndTime"] == DBNull.Value ? (DateTime?)null : DateTime.Parse(reader["EndTime"].ToString()),
                        };
                    }
                }

                if (match != null)
                {
                    var moveCmd = connection.CreateCommand();
                    moveCmd.CommandText = "SELECT * FROM Moves WHERE MatchId = $id ORDER BY MoveNumber;";
                    moveCmd.Parameters.AddWithValue("$id", matchId);
                    using (var reader = moveCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            moves.Add(new Move
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                MatchId = matchId,
                                PlayerId = Convert.ToInt32(reader["PlayerId"]),
                                Row = Convert.ToInt32(reader["Row"]),
                                Column = Convert.ToInt32(reader["Column"]),
                                MoveNumber = Convert.ToInt32(reader["MoveNumber"])
                            });
                        }
                    }
                }
            }
            return (match, moves);
        }

        public void UpdatePlayerStats(int playerXId, int playerOId, int? winnerId)
        {
            var pX = GetPlayerById(playerXId);
            var pO = GetPlayerById(playerOId);

            double scoreX = 0.5; // Hòa
            if (winnerId.HasValue) scoreX = (winnerId.Value == playerXId) ? 1.0 : 0.0;

            var (newEloX, newEloO) = Utils.EloCalculator.CalculateElo(pX.Elo, pO.Elo, scoreX);

            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();

                string updateSql = @"UPDATE Players SET 
                                        Wins = Wins + $wins, 
                                        Losses = Losses + $losses, 
                                        Draws = Draws + $draws,
                                        Elo = $elo
                                     WHERE Id = $id;";

                // Cập nhật cho Player X
                command.CommandText = updateSql;
                command.Parameters.AddWithValue("$wins", winnerId.HasValue && winnerId.Value == pX.Id ? 1 : 0);
                command.Parameters.AddWithValue("$losses", winnerId.HasValue && winnerId.Value == pO.Id ? 1 : 0);
                command.Parameters.AddWithValue("$draws", !winnerId.HasValue ? 1 : 0);
                command.Parameters.AddWithValue("$elo", newEloX);
                command.Parameters.AddWithValue("$id", pX.Id);
                command.ExecuteNonQuery();

                // Cập nhật cho Player O
                command.Parameters.Clear();
                command.Parameters.AddWithValue("$wins", winnerId.HasValue && winnerId.Value == pO.Id ? 1 : 0);
                command.Parameters.AddWithValue("$losses", winnerId.HasValue && winnerId.Value == pX.Id ? 1 : 0);
                command.Parameters.AddWithValue("$draws", !winnerId.HasValue ? 1 : 0);
                command.Parameters.AddWithValue("$elo", newEloO);
                command.Parameters.AddWithValue("$id", pO.Id);
                command.ExecuteNonQuery();
            }
        }

        private Player MapReaderToPlayer(SqliteDataReader reader)
        {
            return new Player
            {
                Id = Convert.ToInt32(reader["Id"]),
                Username = reader["Username"].ToString(),
                Email = reader["Email"] == DBNull.Value ? null : reader["Email"].ToString(),
                PasswordHash = reader["PasswordHash"].ToString(),
                Wins = Convert.ToInt32(reader["Wins"]),
                Losses = Convert.ToInt32(reader["Losses"]),
                Draws = Convert.ToInt32(reader["Draws"]),
                Elo = Convert.ToInt32(reader["Elo"])
            };
        }
    }
}

