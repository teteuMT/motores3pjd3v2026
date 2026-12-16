using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Adicionado ao robô (o PlayerRobot dos Starter Assets) pelo LevelManager.
/// Recebe as mensagens do PlayerInput (Input Action asset "PlataformaInput", Action Map "Player"):
/// OnAtirar, OnPausar e OnContinuar. Os outros (andar, pular, correr) continuam no StarterAssetsInputs.
/// </summary>
public class PlataformaPlayer : MonoBehaviour
{
    private PlataformaConfig config;
    private StarterAssetsInputs starterInputs;
    private ThirdPersonController controller;
    private bool holdingFire;
    private float fireTimer;
    private bool frozen;

    public void Setup(PlataformaConfig gameConfig)
    {
        config = gameConfig;
        starterInputs = GetComponent<StarterAssetsInputs>();
        controller = GetComponent<ThirdPersonController>();
    }

    // ---------- Mensagens do PlayerInput (SendMessages) ----------

    public void OnAtirar(InputValue value)
    {
        holdingFire = value.isPressed;

        if (holdingFire)
        {
            fireTimer = 0f; // atira na hora ao apertar
        }
    }

    public void OnPausar(InputValue value)
    {
        if (!value.isPressed || LevelManager.Instance == null || LevelManager.Instance.LevelFinished)
        {
            return;
        }

        PlataformaFlow.TogglePause();
    }

    public void OnContinuar(InputValue value)
    {
        if (value.isPressed && LevelManager.Instance != null)
        {
            LevelManager.Instance.ContinueAfterVictory();
        }
    }

    // ---------- Tiro com mira automática ----------

    private void Update()
    {
        if (config == null || frozen || PlataformaFlow.IsPaused)
        {
            return;
        }

        fireTimer -= Time.deltaTime;

        if (holdingFire && fireTimer <= 0f)
        {
            fireTimer = config.fireInterval;
            ShootNearestCoin();
        }
    }

    private void ShootNearestCoin()
    {
        if (BulletPool.Instance == null)
        {
            return;
        }

        Vector3 origin = transform.position + Vector3.up * 1.2f + transform.forward * 0.4f;
        CoinTarget nearest = null;
        float best = config.shootRange * config.shootRange;

        for (int i = 0; i < CoinTarget.Active.Count; i++)
        {
            CoinTarget coin = CoinTarget.Active[i];

            if (coin.IsCollected)
            {
                continue;
            }

            float distance = (coin.AimPoint - origin).sqrMagnitude;

            if (distance < best)
            {
                best = distance;
                nearest = coin;
            }
        }

        if (nearest == null)
        {
            PlataformaEvents.NotifyMessage("Nenhuma moeda ao alcance.");
            return;
        }

        BulletPool.Instance.Fire(origin, nearest);
    }

    // ---------- Travar o robô (vitória / pausa) ----------

    public void SetFrozen(bool value)
    {
        frozen = value;
        holdingFire = false;
        ClearMovementInput();

        if (controller != null)
        {
            controller.enabled = !value;
        }
    }

    /// <summary>Zera os valores do StarterAssetsInputs e libera/prende o cursor.</summary>
    public void SetMenuMode(bool menuOpen)
    {
        ClearMovementInput();
        holdingFire = false;

        if (starterInputs != null)
        {
            starterInputs.cursorInputForLook = !menuOpen;
            starterInputs.cursorLocked = !menuOpen;
        }

        Cursor.lockState = menuOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = menuOpen;
    }

    private void ClearMovementInput()
    {
        if (starterInputs == null)
        {
            return;
        }

        starterInputs.move = Vector2.zero;
        starterInputs.look = Vector2.zero;
        starterInputs.jump = false;
        starterInputs.sprint = false;
    }
}
