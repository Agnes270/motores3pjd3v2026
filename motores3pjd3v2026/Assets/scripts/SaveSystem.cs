
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public static class SaveSystem
{
    private static string Chave = "RoboJogo2026";

    private static string Caminho(int slot)
    {
        return Path.Combine(
            Application.persistentDataPath,
            "save" + slot + ".dat"
        );
    }

    public static void Salvar(SaveData dados, int slot)
    {
        string json = JsonUtility.ToJson(dados);
        string criptografado = Criptografar(json);

        File.WriteAllText(Caminho(slot), criptografado);

        Debug.Log("Jogo salvo no slot " + slot);
    }

    public static SaveData Carregar(int slot)
    {
        string caminho = Caminho(slot);

        if (!File.Exists(caminho))
            return null;

        try
        {
            string criptografado = File.ReadAllText(caminho);
            string json = Descriptografar(criptografado);

            return JsonUtility.FromJson<SaveData>(json);
        }
        catch
        {
            Debug.LogError("Erro ao carregar o slot " + slot);
            return null;
        }
    }

    public static bool ExisteSave(int slot)
    {
        return File.Exists(Caminho(slot));
    }

    private static byte[] GerarChave()
    {
        using (SHA256 sha = SHA256.Create())
        {
            return sha.ComputeHash(Encoding.UTF8.GetBytes(Chave));
        }
    }

    private static string Criptografar(string texto)
    {
        byte[] chave = GerarChave();
        byte[] dados = Encoding.UTF8.GetBytes(texto);

        using (Aes aes = Aes.Create())
        {
            aes.Key = chave;
            aes.GenerateIV();

            using (MemoryStream memoria = new MemoryStream())
            {
                memoria.Write(aes.IV, 0, aes.IV.Length);

                using (CryptoStream criptografia = new CryptoStream(
                    memoria,
                    aes.CreateEncryptor(),
                    CryptoStreamMode.Write))
                {
                    criptografia.Write(dados, 0, dados.Length);
                    criptografia.FlushFinalBlock();
                }

                return System.Convert.ToBase64String(memoria.ToArray());
            }
        }
    }

    private static string Descriptografar(string texto)
    {
        byte[] chave = GerarChave();
        byte[] dados = System.Convert.FromBase64String(texto);

        using (Aes aes = Aes.Create())
        {
            aes.Key = chave;

            byte[] iv = new byte[16];
            System.Array.Copy(dados, 0, iv, 0, 16);

            aes.IV = iv;

            using (MemoryStream memoria = new MemoryStream(
                dados, 16, dados.Length - 16))
            using (CryptoStream criptografia = new CryptoStream(
                memoria,
                aes.CreateDecryptor(),
                CryptoStreamMode.Read))
            using (StreamReader leitor = new StreamReader(criptografia))
            {
                return leitor.ReadToEnd();
            }
        }
    }
}
