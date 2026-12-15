using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

/// <summary>
/// Small, local account store for the single-player game.
/// Account records live in persistentDataPath; passwords are never stored as text.
/// </summary>
public static class AccountDatabase
{
    [Serializable]
    private class Database
    {
        public List<Account> accounts = new List<Account>();
    }

    [Serializable]
    private class Account
    {
        public string username;
        public string salt;
        public string passwordHash;
    }

    private static Database database;
    private static readonly string DatabasePath = Path.Combine(
        Application.persistentDataPath,
        "accounts.json");

    public static string CurrentUsername { get; private set; }
    public static bool IsUnityAccount { get; private set; }

    public static void ActivateUnityAccount(string playerId)
    {
        if (string.IsNullOrWhiteSpace(playerId))
            throw new ArgumentException("Player ID is required.", nameof(playerId));

        CurrentUsername = "ugs_" + playerId;
        IsUnityAccount = true;
    }

    public static bool Register(string username, string password, out string message)
    {
        username = NormalizeUsername(username);
        if (!IsValidUsername(username))
        {
            message = "Nama akun harus 3-16 karakter: huruf, angka, atau _.";
            return false;
        }

        if (string.IsNullOrEmpty(password) || password.Length < 6)
        {
            message = "Password minimal 6 karakter.";
            return false;
        }

        LoadDatabase();
        if (Find(username) != null)
        {
            message = "Nama akun sudah digunakan.";
            return false;
        }

        byte[] salt = new byte[16];
        using (var random = RandomNumberGenerator.Create())
            random.GetBytes(salt);

        database.accounts.Add(new Account
        {
            username = username,
            salt = Convert.ToBase64String(salt),
            passwordHash = HashPassword(password, salt)
        });

        if (!SaveDatabase())
        {
            database.accounts.RemoveAt(database.accounts.Count - 1);
            message = "Database akun gagal disimpan.";
            return false;
        }

        CurrentUsername = username;
        IsUnityAccount = false;
        message = "Akun dibuat. Selamat bermain!";
        return true;
    }

    public static bool Login(string username, string password, out string message)
    {
        username = NormalizeUsername(username);
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            message = "Masukkan nama akun dan password.";
            return false;
        }

        LoadDatabase();
        Account account = Find(username);
        if (account == null || !VerifyPassword(password, account))
        {
            message = "Nama akun atau password salah.";
            return false;
        }

        CurrentUsername = account.username;
        IsUnityAccount = false;
        message = "Login berhasil. Selamat bermain!";
        return true;
    }

    public static void Logout()
    {
        CurrentUsername = null;
        IsUnityAccount = false;
    }

    private static string NormalizeUsername(string username)
    {
        return (username ?? string.Empty).Trim().ToLowerInvariant();
    }

    private static bool IsValidUsername(string username)
    {
        if (username.Length < 3 || username.Length > 16)
            return false;

        for (int i = 0; i < username.Length; i++)
        {
            char character = username[i];
            if (!((character >= 'a' && character <= 'z') ||
                  (character >= '0' && character <= '9') || character == '_'))
                return false;
        }

        return true;
    }

    private static void LoadDatabase()
    {
        if (database != null)
            return;

        try
        {
            if (File.Exists(DatabasePath))
                database = JsonUtility.FromJson<Database>(File.ReadAllText(DatabasePath));
        }
        catch (Exception exception)
        {
            Debug.LogError("Database akun tidak dapat dibaca: " + exception.Message);
        }

        if (database == null || database.accounts == null)
            database = new Database();
    }

    private static bool SaveDatabase()
    {
        try
        {
            string directory = Path.GetDirectoryName(DatabasePath);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(DatabasePath, JsonUtility.ToJson(database, true));
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError("Database akun gagal disimpan: " + exception.Message);
            return false;
        }
    }

    private static Account Find(string username)
    {
        return database.accounts.Find(account =>
            string.Equals(account.username, username, StringComparison.OrdinalIgnoreCase));
    }

    private static string HashPassword(string password, byte[] salt)
    {
        using (var deriveBytes = new Rfc2898DeriveBytes(
            password, salt, 100000, HashAlgorithmName.SHA256))
        {
            return Convert.ToBase64String(deriveBytes.GetBytes(32));
        }
    }

    private static bool VerifyPassword(string password, Account account)
    {
        try
        {
            byte[] salt = Convert.FromBase64String(account.salt);
            byte[] expected = Convert.FromBase64String(account.passwordHash);
            byte[] actual = Convert.FromBase64String(HashPassword(password, salt));
            if (expected.Length != actual.Length)
                return false;

            int difference = 0;
            for (int i = 0; i < expected.Length; i++)
                difference |= expected[i] ^ actual[i];
            return difference == 0;
        }
        catch (Exception exception)
        {
            Debug.LogError("Data akun rusak: " + exception.Message);
            return false;
        }
    }
}
