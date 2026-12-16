using System.Collections;
using System.Collections.Generic;
using StarterAssets;
using UnityEngine;

/// <summary>
/// Singleton de cada fase. Posiciona o robô (início ou checkpoint), conta as moedas,
/// cuida do checkpoint (autosave no slot 0), da morte e da zona de vitória.
/// </summary>
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Fase")]
    [SerializeField] private PlataformaConfig config;
    [SerializeField] private int levelIndex;
    [SerializeField] private Transform startPoint;
    [SerializeField] private float startYaw = 90f;
    [SerializeField] private Checkpoint checkpoint;
    [SerializeField] private VictoryZone victoryZone;

    private ThirdPersonController player;
    private PlataformaPlayer platformPlayer;
    private CharacterController characterController;

    private readonly List<CoinTarget> coins = new List<CoinTarget>();
    private readonly List<string> collectedIds = new List<string>();
    private int currentCoins;
    private int totalPoints;
    private bool dead;

    public bool LevelFinished { get; private set; }
    public int LevelIndex => levelIndex;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (config == null)
        {
            config = PlataformaConfig.Load();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private IEnumerator Start()
    {
        Time.timeScale = 1f;

        FindPlayer();
        coins.AddRange(FindObjectsByType<CoinTarget>(FindObjectsInactive.Include, FindObjectsSortMode.None));

        totalPoints = 0;

        for (int i = 0; i < coins.Count; i++)
        {
            totalPoints += coins[i].Points;
        }

        SaveSystem save = SaveSystem.Instance;
        SaveSystem.SaveData progress = save.Current;

        if (progress.levelIndex == levelIndex && progress.checkpointReached && checkpoint != null)
        {
            // Começa no checkpoint: moedas do momento do checkpoint, sem as moedas já coletadas.
            currentCoins = progress.checkpointCoins;
            collectedIds.AddRange(progress.collectedCoinIds);

            for (int i = 0; i < coins.Count; i++)
            {
                if (collectedIds.Contains(coins[i].CoinId))
                {
                    coins[i].HideAsAlreadyCollected();
                }
            }

            checkpoint.SetActive(true);
            PlacePlayer(checkpoint.SpawnPosition, checkpoint.SpawnYaw);
        }
        else
        {
            // Começo da fase: contador zerado.
            save.StartNewProgress(levelIndex);
            currentCoins = 0;
            PlacePlayer(startPoint != null ? startPoint.position : Vector3.zero, startYaw);
        }

        // Espera a cena GUI (aditiva) carregar antes de avisar a interface.
        yield return null;
        yield return null;

        PlataformaEvents.NotifyLevelStarted(levelIndex, config.GetLevelName(levelIndex), totalPoints);
        PlataformaEvents.NotifyCoinsChanged(currentCoins);

        if (progress.checkpointReached && checkpoint != null && checkpoint.IsActive)
        {
            PlataformaEvents.NotifyMessage("Continuando do checkpoint.");
        }
    }

    private void FindPlayer()
    {
        player = FindAnyObjectByType<ThirdPersonController>();

        if (player == null)
        {
            Debug.LogError("[LevelManager] Robô (ThirdPersonController) não encontrado na cena.");
            return;
        }

        characterController = player.GetComponent<CharacterController>();

        // O respawn antigo volta para o início; aqui quem cuida da morte é o LevelManager.
        RespawnPlayer oldRespawn = player.GetComponent<RespawnPlayer>();

        if (oldRespawn != null)
        {
            oldRespawn.enabled = false;
        }

        platformPlayer = player.GetComponent<PlataformaPlayer>();

        if (platformPlayer == null)
        {
            platformPlayer = player.gameObject.AddComponent<PlataformaPlayer>();
        }

        platformPlayer.Setup(config);
        platformPlayer.SetMenuMode(false);
    }

    private void PlacePlayer(Vector3 position, float yaw)
    {
        if (player == null)
        {
            return;
        }

        if (characterController != null)
        {
            characterController.enabled = false;
        }

        player.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));

        if (characterController != null)
        {
            characterController.enabled = true;
        }

        player.ResetCameraRotation(yaw);
    }

    private void OnEnable()
    {
        PlataformaEvents.OnPauseChanged += HandlePause;
    }

    private void OnDisable()
    {
        PlataformaEvents.OnPauseChanged -= HandlePause;
    }

    private void HandlePause(bool paused)
    {
        if (platformPlayer != null && !LevelFinished)
        {
            platformPlayer.SetMenuMode(paused);
        }
    }

    private void Update()
    {
        if (player == null || LevelFinished || dead)
        {
            return;
        }

        Vector3 position = player.transform.position;

        // Reserva dos triggers: confere as áreas por posição também.
        if (checkpoint != null && !checkpoint.IsActive && checkpoint.Contains(position))
        {
            ReachCheckpoint(checkpoint);
        }

        if (victoryZone != null && victoryZone.Contains(position))
        {
            CompleteLevel();
        }

        if (position.y < config.fallY)
        {
            StartCoroutine(Die());
        }
    }

    // ---------------- Moedas ----------------

    public void CollectCoin(CoinTarget coin)
    {
        if (collectedIds.Contains(coin.CoinId))
        {
            return;
        }

        collectedIds.Add(coin.CoinId);
        currentCoins += coin.Points;
        PlataformaEvents.NotifyCoinsChanged(currentCoins);
        PlataformaEvents.NotifyMessage(coin.Data != null ? coin.Data.displayName + " coletada! +" + coin.Points : "Moeda coletada!");
    }

    // ---------------- Checkpoint ----------------

    public void ReachCheckpoint(Checkpoint cp)
    {
        if (cp == null || cp.IsActive || LevelFinished)
        {
            return;
        }

        cp.SetActive(true);

        // Guarda as moedas e as moedas já coletadas no momento do checkpoint e faz o autosave (slot 0).
        SaveSystem.Instance.SetCheckpoint(levelIndex, currentCoins, collectedIds);
        SaveSystem.Instance.SaveCurrentToSlot(SaveSystem.AutoSaveSlot);

        PlataformaEvents.NotifyCheckpointReached();
    }

    // ---------------- Morte ----------------

    private IEnumerator Die()
    {
        dead = true;
        PlataformaEvents.NotifyMessage("Você caiu! Voltando...");
        yield return new WaitForSeconds(1.2f);
        PlataformaFlow.ReloadFromProgress();
    }

    // ---------------- Vitória ----------------

    public void CompleteLevel()
    {
        if (LevelFinished)
        {
            return;
        }

        LevelFinished = true;

        if (PlataformaFlow.IsPaused)
        {
            PlataformaFlow.SetPaused(false);
        }

        if (platformPlayer != null)
        {
            platformPlayer.SetFrozen(true);
        }

        bool lastLevel = levelIndex >= config.LevelCount - 1;

        // Autosave ao passar de fase: a próxima fase começa do início com 0 moedas.
        int nextLevel = lastLevel ? 0 : levelIndex + 1;
        SaveSystem.Instance.StartNewProgress(nextLevel);
        SaveSystem.Instance.SaveCurrentToSlot(SaveSystem.AutoSaveSlot);

        int coinCount = 0;

        for (int i = 0; i < coins.Count; i++)
        {
            if (collectedIds.Contains(coins[i].CoinId))
            {
                coinCount++;
            }
        }

        PlataformaEvents.NotifyLevelCompleted(currentCoins, totalPoints, coinCount, coins.Count, lastLevel);
    }

    /// <summary>Chamado pela tecla de continuar na tela de vitória.</summary>
    public void ContinueAfterVictory()
    {
        if (!LevelFinished)
        {
            return;
        }

        if (levelIndex >= config.LevelCount - 1)
        {
            PlataformaFlow.GoToMenu();
        }
        else
        {
            PlataformaFlow.LoadLevel(levelIndex + 1);
        }
    }
}
