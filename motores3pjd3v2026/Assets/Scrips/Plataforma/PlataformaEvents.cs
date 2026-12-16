using System;
using UnityEngine;

/// <summary>
/// Observer com Static Event Channel do jogo de plataforma.
/// A fase (LevelManager, moedas, checkpoint) dispara; a GUI escuta.
/// </summary>
public static class PlataformaEvents
{
    /// <summary>(índice da fase, nome da fase, total de moedas em pontos)</summary>
    public static event Action<int, string, int> OnLevelStarted;

    /// <summary>(moedas atuais em pontos)</summary>
    public static event Action<int> OnCoinsChanged;

    /// <summary>(nome da moeda, tiros recebidos, tiros necessários)</summary>
    public static event Action<string, int, int> OnCoinHit;

    /// <summary>Checkpoint ativado (já salvo no autosave).</summary>
    public static event Action OnCheckpointReached;

    /// <summary>(moedas coletadas, total da fase, moedas inteiras coletadas, total de moedas inteiras, é a última fase?)</summary>
    public static event Action<int, int, int, int, bool> OnLevelCompleted;

    /// <summary>(pausado?)</summary>
    public static event Action<bool> OnPauseChanged;

    /// <summary>Mensagem rápida na tela (salvo, carregado, erro...).</summary>
    public static event Action<string> OnMessage;

    public static void NotifyLevelStarted(int index, string name, int totalCoins) { OnLevelStarted?.Invoke(index, name, totalCoins); }
    public static void NotifyCoinsChanged(int coins) { OnCoinsChanged?.Invoke(coins); }
    public static void NotifyCoinHit(string coinName, int hits, int needed) { OnCoinHit?.Invoke(coinName, hits, needed); }
    public static void NotifyCheckpointReached() { OnCheckpointReached?.Invoke(); }
    public static void NotifyLevelCompleted(int coins, int total, int coinCount, int coinTotal, bool last) { OnLevelCompleted?.Invoke(coins, total, coinCount, coinTotal, last); }
    public static void NotifyPauseChanged(bool paused) { OnPauseChanged?.Invoke(paused); }
    public static void NotifyMessage(string message) { OnMessage?.Invoke(message); }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        OnLevelStarted = null;
        OnCoinsChanged = null;
        OnCoinHit = null;
        OnCheckpointReached = null;
        OnLevelCompleted = null;
        OnPauseChanged = null;
        OnMessage = null;
    }
}
