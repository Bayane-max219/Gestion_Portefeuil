using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Gestion_Portefeuil
{
    internal static class Database
    {
        private static readonly string _databaseFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "budget.db");
        private static readonly string _connectionString = $"Data Source={_databaseFile}";

        public static string ConnectionString => _connectionString;

        public static void Initialize()
        {
            EnsureDatabaseFile();
            EnsureTables();
            EnsureSeedData();
        }

        private static void EnsureDatabaseFile()
        {
            if (!File.Exists(_databaseFile))
            {
                using (File.Create(_databaseFile))
                {
                }
            }
        }

        private static void EnsureTables()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Utilisateur (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nom TEXT NOT NULL,
                        Login TEXT NOT NULL UNIQUE,
                        MotDePasse TEXT NOT NULL
                    );";
                command.ExecuteNonQuery();
            }

            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Categorie (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nom TEXT NOT NULL,
                        Type TEXT NOT NULL CHECK(Type IN ('Revenu', 'Depense'))
                    );";
                command.ExecuteNonQuery();
            }

            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Mouvement (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Date TEXT NOT NULL,
                        Montant REAL NOT NULL,
                        Type TEXT NOT NULL CHECK(Type IN ('Revenu', 'Depense')),
                        CategorieId INTEGER NULL,
                        Description TEXT,
                        UtilisateurId INTEGER NOT NULL DEFAULT 1,
                        FOREIGN KEY (CategorieId) REFERENCES Categorie(Id),
                        FOREIGN KEY (UtilisateurId) REFERENCES Utilisateur(Id)
                    );";
                command.ExecuteNonQuery();
            }

            EnsureUtilisateurColumnOnMouvement(connection);
            EnsureDefaultUtilisateur(connection);
        }

        private static void EnsureUtilisateurColumnOnMouvement(SqliteConnection connection)
        {
            using (var cmdInfo = connection.CreateCommand())
            {
                cmdInfo.CommandText = "PRAGMA table_info(Mouvement);";
                using var reader = cmdInfo.ExecuteReader();
                bool hasUtilisateurId = false;
                while (reader.Read())
                {
                    var name = reader.GetString(1);
                    if (string.Equals(name, "UtilisateurId", StringComparison.OrdinalIgnoreCase))
                    {
                        hasUtilisateurId = true;
                        break;
                    }
                }

                if (!hasUtilisateurId)
                {
                    using var alter = connection.CreateCommand();
                    alter.CommandText = "ALTER TABLE Mouvement ADD COLUMN UtilisateurId INTEGER NULL;";
                    alter.ExecuteNonQuery();
                }
            }
        }

        private static void EnsureDefaultUtilisateur(SqliteConnection connection)
        {
            using (var check = connection.CreateCommand())
            {
                check.CommandText = "SELECT COUNT(*) FROM Utilisateur;";
                var count = Convert.ToInt32(check.ExecuteScalar());
                if (count == 0)
                {
                    using var insert = connection.CreateCommand();
                    insert.CommandText = @"INSERT INTO Utilisateur (Nom, Login, MotDePasse) VALUES ('Utilisateur par défaut', 'admin', 'admin');";
                    insert.ExecuteNonQuery();
                }
            }

            int defaultId;
            using (var cmdId = connection.CreateCommand())
            {
                cmdId.CommandText = "SELECT Id FROM Utilisateur ORDER BY Id LIMIT 1;";
                defaultId = Convert.ToInt32(cmdId.ExecuteScalar());
            }

            using (var update = connection.CreateCommand())
            {
                update.CommandText = "UPDATE Mouvement SET UtilisateurId = @uid WHERE UtilisateurId IS NULL;";
                update.Parameters.AddWithValue("@uid", defaultId);
                update.ExecuteNonQuery();
            }
        }

        private static void EnsureSeedData()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            bool shouldSeedDefaults = false;

            using (var check = connection.CreateCommand())
            {
                check.CommandText = "SELECT COUNT(*) FROM Categorie;";
                var count = Convert.ToInt32(check.ExecuteScalar());
                if (count == 0)
                {
                    shouldSeedDefaults = true;
                }
            }

            void InsertCategorie(string nom, string type)
            {
                using var insert = connection.CreateCommand();
                insert.CommandText = "INSERT INTO Categorie (Nom, Type) VALUES ($nom, $type);";
                insert.Parameters.AddWithValue("$nom", nom);
                insert.Parameters.AddWithValue("$type", type);
                insert.ExecuteNonQuery();
            }

            if (shouldSeedDefaults)
            {
                InsertCategorie("Salaire", "Revenu");
                InsertCategorie("Autre revenu", "Revenu");
                InsertCategorie("Loyer", "Depense");
                InsertCategorie("Nourriture", "Depense");
                InsertCategorie("Transport", "Depense");
                InsertCategorie("Loisir", "Depense");
                InsertCategorie("Autre dépense", "Depense");
            }
            else
            {
                using (var checkAutre = connection.CreateCommand())
                {
                    checkAutre.CommandText = "SELECT COUNT(*) FROM Categorie WHERE Nom = $nom AND Type = $type;";
                    checkAutre.Parameters.AddWithValue("$nom", "Autre dépense");
                    checkAutre.Parameters.AddWithValue("$type", "Depense");
                    var countAutre = Convert.ToInt32(checkAutre.ExecuteScalar());
                    if (countAutre == 0)
                    {
                        InsertCategorie("Autre dépense", "Depense");
                    }
                }
            }
        }

        public static DataTable GetCategories(string type)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Nom FROM Categorie WHERE Type = $type ORDER BY Nom;";
            command.Parameters.AddWithValue("$type", type);

            using var reader = command.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);
            return table;
        }

        public static void AddMouvement(DateTime date, decimal montant, string type, int utilisateurId, int? categorieId, string description)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Mouvement (Date, Montant, Type, CategorieId, Description, UtilisateurId)
                VALUES ($date, $montant, $type, $categorieId, $description, $utilisateurId);";
            command.Parameters.AddWithValue("$date", date.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("$montant", montant);
            command.Parameters.AddWithValue("$type", type);
            if (categorieId.HasValue)
            {
                command.Parameters.AddWithValue("$categorieId", categorieId.Value);
            }
            else
            {
                command.Parameters.AddWithValue("$categorieId", DBNull.Value);
            }
            command.Parameters.AddWithValue("$description", description ?? string.Empty);
            command.Parameters.AddWithValue("$utilisateurId", utilisateurId);
            command.ExecuteNonQuery();
        }

        public static void UpdateMouvement(int id, DateTime date, decimal montant, string type, int utilisateurId, int? categorieId, string description)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Mouvement
                SET Date = $date,
                    Montant = $montant,
                    Type = $type,
                    CategorieId = $categorieId,
                    Description = $description
                WHERE Id = $id AND UtilisateurId = $utilisateurId;";
            command.Parameters.AddWithValue("$id", id);
            command.Parameters.AddWithValue("$date", date.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("$montant", montant);
            command.Parameters.AddWithValue("$type", type);
            if (categorieId.HasValue)
            {
                command.Parameters.AddWithValue("$categorieId", categorieId.Value);
            }
            else
            {
                command.Parameters.AddWithValue("$categorieId", DBNull.Value);
            }
            command.Parameters.AddWithValue("$description", description ?? string.Empty);
            command.Parameters.AddWithValue("$utilisateurId", utilisateurId);
            command.ExecuteNonQuery();
        }

        public static void DeleteMouvement(int id, int utilisateurId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Mouvement WHERE Id = $id AND UtilisateurId = $utilisateurId;";
            command.Parameters.AddWithValue("$id", id);
            command.Parameters.AddWithValue("$utilisateurId", utilisateurId);
            command.ExecuteNonQuery();
        }

        public static DataTable GetMouvementsByMonth(int utilisateurId, int year, int month)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT m.Id,
                       m.Date,
                       m.Montant,
                       m.Type,
                       c.Nom AS Categorie,
                       m.CategorieId,
                       m.Description
                FROM Mouvement m
                LEFT JOIN Categorie c ON m.CategorieId = c.Id
                WHERE m.UtilisateurId = $utilisateurId
                  AND strftime('%Y', m.Date) = $year
                  AND strftime('%m', m.Date) = $month
                ORDER BY m.Date;";
            command.Parameters.AddWithValue("$utilisateurId", utilisateurId);
            command.Parameters.AddWithValue("$year", year.ToString("D4"));
            command.Parameters.AddWithValue("$month", month.ToString("D2"));

            using var reader = command.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);
            return table;
        }

        public static (decimal totalRevenu, decimal totalDepense) GetTotalsByMonth(int utilisateurId, int year, int month)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT
                    IFNULL(SUM(CASE WHEN Type = 'Revenu' THEN Montant END), 0),
                    IFNULL(SUM(CASE WHEN Type = 'Depense' THEN Montant END), 0)
                FROM Mouvement
                WHERE UtilisateurId = $utilisateurId
                  AND strftime('%Y', Date) = $year
                  AND strftime('%m', Date) = $month;";
            command.Parameters.AddWithValue("$utilisateurId", utilisateurId);
            command.Parameters.AddWithValue("$year", year.ToString("D4"));
            command.Parameters.AddWithValue("$month", month.ToString("D2"));

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var revenu = reader.IsDBNull(0) ? 0m : (decimal)reader.GetDouble(0);
                var depense = reader.IsDBNull(1) ? 0m : (decimal)reader.GetDouble(1);
                return (revenu, depense);
            }

            return (0m, 0m);
        }

        public static bool AnyUtilisateurExists()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Utilisateur;";
            var count = Convert.ToInt32(command.ExecuteScalar());
            return count > 0;
        }

        public static int CreateUtilisateur(string nom, string login, string motDePasse)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Utilisateur (Nom, Login, MotDePasse)
                VALUES ($nom, $login, $motDePasse);
                SELECT last_insert_rowid();";
            command.Parameters.AddWithValue("$nom", nom);
            command.Parameters.AddWithValue("$login", login);
            command.Parameters.AddWithValue("$motDePasse", motDePasse);
            var id = Convert.ToInt32(command.ExecuteScalar());
            return id;
        }

        public static (int id, string nom)? Authenticate(string login, string motDePasse)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Nom
                FROM Utilisateur
                WHERE Login = $login AND MotDePasse = $motDePasse;";
            command.Parameters.AddWithValue("$login", login);
            command.Parameters.AddWithValue("$motDePasse", motDePasse);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                int id = reader.GetInt32(0);
                string nom = reader.GetString(1);
                return (id, nom);
            }

            return null;
        }
    }
}
