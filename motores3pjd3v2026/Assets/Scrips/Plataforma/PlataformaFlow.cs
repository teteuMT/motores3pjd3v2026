using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Fluxo do jogo: novo jogo, continuar, salvar/carregar, pausa e troca de fases.
/// Usa o SaveSystem (Singleton) para os dados e o GameManager (Singleton) para carregar cenas.
/// </summary>
public static class PlataformaFlow
{
    public static bool IsPaused { get; private set; }

    private static PlataformaConfig Config => PlataformaConfig.Load();

    // ----------------- Menu inicial -----------------

    public static void NewGame()
    {
        SaveSystem.Instance.StartNewProgress(0);
        LoadLevel(0);
    }

    /// <summary>Continuar Jogo: carrega o autosave (slot 0).</summary>
    public static bool ContinueGame()
    {
        if (!SaveSystem.Instance.LoadSlotIntoCurrent(SaveSystem.AutoSaveSlot))
        {
            PlataformaEvents.NotifyMessage("Nenhum autosave encontrado.");
            return false;
        }

        LoadLevel(SaveSystem.Instance.Current.levelIndex);
        return true;
    }

    /// <summary>Carregar Jogo: carrega o slot 1 e copia para o slot 0 (autosave).</summary>
    public static bool LoadGame()
    {
        if (!SaveSystem.Instance.LoadSlotIntoCurrent(SaveSystem.ManualSlot))
        {
            PlataformaEvents.NotifyMessage("Não existe jogo salvo no slot 1.");
            return false;
        }

        SaveSystem.Instance.SaveCurrentToSlot(SaveSystem.AutoSaveSlot);
        LoadLevel(SaveSystem.Instance.Current.levelIndex);
        return true;
    }

    /// <summary>Salvar Jogo: grava o progresso atual no slot 1 e no slot 0 ao mesmo tempo.</summary>
    public static void SaveGame()
    {
        SaveSystem.Instance.SaveCurrentToSlot(SaveSystem.ManualSlot);
        SaveSystem.Instance.SaveCurrentToSlot(SaveSystem.AutoSaveSlot);
        PlataformaEvents.NotifyMessage("Jogo salvo no slot 1 (autosave atualizado).");
    }

    public static void GoToMenu()
    {
        SetPaused(false);
        LoadScene(Config.menuScene);
    }

    public static void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // ----------------- Fases -----------------

    /// <summary>Carrega a fase (sempre recarrega a cena, mesmo que já esteja aberta).</summary>
    public static void LoadLevel(int index)
    {
        PlataformaConfig config = Config;

        if (index < 0 || index >= config.LevelCount)
        {
            index = 0;
            SaveSystem.Instance.StartNewProgress(0);
        }

        SetPaused(false);
        LoadScene(config.levelScenes[index]);
    }

    /// <summary>Recarrega a fase atual a partir do progresso (usado ao morrer).</summary>
    public static void ReloadFromProgress()
    {
        LoadLevel(SaveSystem.Instance.Current.levelIndex);
    }

    // ----------------- Pausa -----------------

    public static void TogglePause()
    {
        SetPaused(!IsPaused);
    }

    public static void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        PlataformaEvents.NotifyPauseChanged(paused);
    }

    private static void LoadScene(string sceneName)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadScene(sceneName);
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        IsPaused = false;
    }
}
