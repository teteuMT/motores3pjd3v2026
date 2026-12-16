using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

/// <summary>
/// Sistema de save (baseado no visto em aula). Singleton que sobrevive às trocas de cena.
/// - Cada slot tem o seu arquivo em Application.persistentDataPath (save_slot0.dat, save_slot1.dat).
/// - Os arquivos são encriptados com AES (não dá para editar no bloco de notas).
/// - Slot 0 = autosave (checkpoint / fim de fase). Slot 1 = save manual do menu de pausa.
/// - "Current" é o progresso da partida em andamento (o que seria salvo agora).
/// </summary>
public class SaveSystem : MonoBehaviour
{
    public const int AutoSaveSlot = 0;
    public const int ManualSlot = 1;
    private const int SlotCount = 2;

    private static SaveSystem instance;

    public static SaveSystem Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new GameObject("SaveSystem").AddComponent<SaveSystem>();
            }

            return instance;
        }
    }

    [SerializeField] private List<SaveData> saveDatas;

    /// <summary>Progresso da partida atual (fase, checkpoint, moedas do checkpoint).</summary>
    public SaveData Current { get; private set; } = new SaveData();

    private string dataFolder;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        dataFolder = Application.persistentDataPath;
        saveDatas = new List<SaveData>();

        for (int i = 0; i < SlotCount; i++)
        {
            saveDatas.Add(new SaveData());
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
    }

    public string GetFilePath(int slot)
    {
        return Path.Combine(dataFolder, "save_slot" + slot + ".dat");
    }

    public bool HasSave(int slot)
    {
        return File.Exists(GetFilePath(slot));
    }

    /// <summary>Começa uma partida nova (Fase 1, sem checkpoint).</summary>
    public void StartNewProgress(int levelIndex)
    {
        Current = new SaveData { levelIndex = levelIndex };
    }

    /// <summary>Marca o checkpoint no progresso atual.</summary>
    public void SetCheckpoint(int levelIndex, int coins, List<string> collectedCoinIds)
    {
        Current.levelIndex = levelIndex;
        Current.checkpointReached = true;
        Current.checkpointCoins = coins;
        Current.collectedCoinIds = new List<string>(collectedCoinIds);
    }

    /// <summary>Copia o progresso atual para o slot e grava o arquivo encriptado.</summary>
    public void SaveCurrentToSlot(int slot)
    {
        Current.savedAt = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        saveDatas[slot].CopyFrom(Current);
        SaveDataInFile(slot);
    }

    /// <summary>Lê o slot do arquivo e o transforma no progresso atual. Falso se não existir.</summary>
    public bool LoadSlotIntoCurrent(int slot)
    {
        if (!LoadDataInFile(slot))
        {
            return false;
        }

        Current = new SaveData();
        Current.CopyFrom(saveDatas[slot]);

        return true;
    }

    public SaveData GetSlotData(int slot)
    {
        return saveDatas[slot];
    }

    public void SaveDataInFile(int slot)
    {
        File.WriteAllText(GetFilePath(slot), Encryptor.Encrypt(saveDatas[slot].ToJson()));
        Debug.Log("[SaveSystem] Slot " + slot + " salvo em " + GetFilePath(slot));
    }

    public bool LoadDataInFile(int slot)
    {
        string path = GetFilePath(slot);

        if (!File.Exists(path))
        {
            return false;
        }

        try
        {
            saveDatas[slot].FromJson(Encryptor.Decrypt(File.ReadAllText(path)));
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError("[SaveSystem] Não foi possível ler o slot " + slot + ": " + ex.Message);
            return false;
        }
    }

    /// <summary>Dados que vão para o arquivo de save.</summary>
    [Serializable]
    public class SaveData
    {
        public int levelIndex;
        public bool checkpointReached;
        public int checkpointCoins;
        public List<string> collectedCoinIds = new List<string>();
        public string savedAt = "";

        public void CopyFrom(SaveData other)
        {
            levelIndex = other.levelIndex;
            checkpointReached = other.checkpointReached;
            checkpointCoins = other.checkpointCoins;
            collectedCoinIds = new List<string>(other.collectedCoinIds ?? new List<string>());
            savedAt = other.savedAt;
        }

        public string ToJson()
        {
            return JsonUtility.ToJson(this);
        }

        public void FromJson(string json)
        {
            JsonUtility.FromJsonOverwrite(json, this);

            if (collectedCoinIds == null)
            {
                collectedCoinIds = new List<string>();
            }
        }
    }

    /// <summary>Criptografia AES (CBC, PKCS7) como no exemplo de aula.</summary>
    private static class Encryptor
    {
        private const string IV = "1a1a1a1a1a1a1a1a";
        private const string Key = "1a1a1a1a1a1a1a1a1a1a1a1a1a1a1a13";

        private static Aes Create()
        {
            Aes aes = Aes.Create();
            aes.BlockSize = 128;
            aes.KeySize = 256;
            aes.IV = Encoding.ASCII.GetBytes(IV);
            aes.Key = Encoding.ASCII.GetBytes(Key);
            aes.Padding = PaddingMode.PKCS7;
            aes.Mode = CipherMode.CBC;
            return aes;
        }

        public static string Encrypt(string plain)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(plain);

            using (Aes aes = Create())
            using (ICryptoTransform encryptor = aes.CreateEncryptor())
            {
                return Convert.ToBase64String(encryptor.TransformFinalBlock(bytes, 0, bytes.Length));
            }
        }

        public static string Decrypt(string encrypted)
        {
            byte[] bytes = Convert.FromBase64String(encrypted);

            using (Aes aes = Create())
            using (ICryptoTransform decryptor = aes.CreateDecryptor())
            {
                return Encoding.UTF8.GetString(decryptor.TransformFinalBlock(bytes, 0, bytes.Length));
            }
        }
    }
}
