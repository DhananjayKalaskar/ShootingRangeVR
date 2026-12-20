using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

// Serializable data structure for high score JSON
[Serializable]
public class SaveData
{
    public int highScore;
}

// Handles high score persistence with AES-256 encryption to prevent casual tampering
// Uses fixed key/IV for simplicity (in production, consider per-install or cloud-based solutions)
public class SaveSystem
{
    private static readonly string FilePath = Path.Combine(Application.persistentDataPath, "highscore.dat");

    // 32-byte key (AES-256) and 16-byte IV - keep these consistent so old saves can be decrypted
    private static readonly byte[] Key = Encoding.UTF8.GetBytes("VRShootGame2026!SecretKey32Bytes");
    private static readonly byte[] IV = Encoding.UTF8.GetBytes("VRShootInitVec16");

    public static void SaveHighScore(int score)
    {
        try
        {
            SaveData data = new SaveData { highScore = score };
            string json = JsonUtility.ToJson(data);
            byte[] encrypted = Encrypt(json);  // Encrypt before writing to disk
            File.WriteAllBytes(FilePath, encrypted);
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveSystem] Failed to save high score: {e.Message}");
        }
    }

    public static int LoadHighScore()
    {
        // No save file = new player, return 0
        if (!File.Exists(FilePath))
            return 0;

        try
        {
            byte[] encrypted = File.ReadAllBytes(FilePath);
            string json = Decrypt(encrypted);  // Decrypt on load
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            return data != null ? data.highScore : 0;
        }
        catch (Exception e)
        {
            // If decrypt fails (corrupted/tampered), reset and log warning to prevent boot crash
            Debug.LogWarning($"[SaveSystem] Save file invalid or tampered. Resetting to 0. ({e.Message})");
            return 0;
        }
    }

    // Admin function to wipe high score for testing or player request
    public static void ResetHighScore()
    {
        SaveHighScore(0);
    }

    // AES-256 encryption with PKCS7 padding (default Unity + System.Security.Cryptography)
    private static byte[] Encrypt(string plainText)
    {
        using Aes aes = Aes.Create();
        aes.Key = Key;
        aes.IV = IV;

        using MemoryStream ms = new MemoryStream();
        using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
        using (StreamWriter sw = new StreamWriter(cs))
        {
            sw.Write(plainText);
        }
        return ms.ToArray();
    }

    // AES-256 decryption
    private static string Decrypt(byte[] cipherBytes)
    {
        using Aes aes = Aes.Create();
        aes.Key = Key;
        aes.IV = IV;

        using MemoryStream ms = new MemoryStream(cipherBytes);
        using CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
        using StreamReader sr = new StreamReader(cs);
        return sr.ReadToEnd();
    }
}
