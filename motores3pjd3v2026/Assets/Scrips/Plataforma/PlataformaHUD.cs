using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// HUD da cena GUI_Plataforma: moedas, nome da fase, alvo atual, mensagens e tela de vitória.
/// Só escuta o PlataformaEvents (Observer).
/// </summary>
public class PlataformaHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text targetText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private TMP_Text hintText;

    [Header("Vitória")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TMP_Text victoryTitle;
    [SerializeField] private TMP_Text victoryCoins;
    [SerializeField] private TMP_Text victoryHint;

    private int totalPoints;
    private Coroutine messageRoutine;
    private Coroutine targetRoutine;

    private void OnEnable()
    {
        PlataformaEvents.OnLevelStarted += HandleLevelStarted;
        PlataformaEvents.OnCoinsChanged += HandleCoins;
        PlataformaEvents.OnCoinHit += HandleCoinHit;
        PlataformaEvents.OnCheckpointReached += HandleCheckpoint;
        PlataformaEvents.OnLevelCompleted += HandleLevelCompleted;
        PlataformaEvents.OnMessage += ShowMessage;
    }

    private void OnDisable()
    {
        PlataformaEvents.OnLevelStarted -= HandleLevelStarted;
        PlataformaEvents.OnCoinsChanged -= HandleCoins;
        PlataformaEvents.OnCoinHit -= HandleCoinHit;
        PlataformaEvents.OnCheckpointReached -= HandleCheckpoint;
        PlataformaEvents.OnLevelCompleted -= HandleLevelCompleted;
        PlataformaEvents.OnMessage -= ShowMessage;
    }

    private void Start()
    {
        victoryPanel.SetActive(false);
        messageText.text = string.Empty;
        targetText.text = string.Empty;
        hintText.text = "WASD andar  |  Espaço pular  |  Shift correr  |  Clique/E atirar  |  P pausar";
    }

    private void HandleLevelStarted(int index, string levelName, int total)
    {
        totalPoints = total;
        levelText.text = levelName;
        victoryPanel.SetActive(false);
    }

    private void HandleCoins(int coins)
    {
        coinsText.text = "Moedas: " + coins + " / " + totalPoints;
    }

    private void HandleCoinHit(string coinName, int hits, int needed)
    {
        targetText.text = coinName + ": " + hits + " / " + needed + " tiros";

        if (targetRoutine != null)
        {
            StopCoroutine(targetRoutine);
        }

        targetRoutine = StartCoroutine(ClearAfter(targetText, 1.5f));
    }

    private void HandleCheckpoint()
    {
        ShowMessage("CHECKPOINT! Progresso salvo (autosave).");
    }

    private void HandleLevelCompleted(int coins, int total, int coinCount, int coinTotal, bool lastLevel)
    {
        victoryPanel.SetActive(true);
        victoryTitle.text = lastLevel ? "VOCÊ VENCEU O JOGO!" : "FASE CONCLUÍDA!";
        victoryCoins.text = "Moedas: " + coins + " de " + total + "\n(" + coinCount + " de " + coinTotal + " moedas destruídas)";
        victoryHint.text = lastLevel
            ? "Aperte ENTER (ou Y no controle) para voltar ao menu"
            : "Aperte ENTER (ou Y no controle) para ir para a próxima fase";
    }

    private void ShowMessage(string message)
    {
        messageText.text = message;

        if (messageRoutine != null)
        {
            StopCoroutine(messageRoutine);
        }

        messageRoutine = StartCoroutine(ClearAfter(messageText, 2.5f));
    }

    private IEnumerator ClearAfter(TMP_Text text, float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        text.text = string.Empty;
    }
}
