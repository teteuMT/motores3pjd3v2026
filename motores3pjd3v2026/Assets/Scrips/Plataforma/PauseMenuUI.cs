using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Menu de pausa (abre/fecha com P, Esc ou Start). Três opções:
/// Salvar Jogo (slot 1 + slot 0), Carregar Jogo (slot 1) e Voltar ao Menu.
/// </summary>
public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button menuButton;

    private void Awake()
    {
        saveButton.onClick.AddListener(PlataformaFlow.SaveGame);
        loadButton.onClick.AddListener(() => PlataformaFlow.LoadGame());
        menuButton.onClick.AddListener(PlataformaFlow.GoToMenu);
    }

    private void OnEnable()
    {
        PlataformaEvents.OnPauseChanged += HandlePause;
    }

    private void OnDisable()
    {
        PlataformaEvents.OnPauseChanged -= HandlePause;
    }

    private void Start()
    {
        panel.SetActive(PlataformaFlow.IsPaused);
    }

    private void HandlePause(bool paused)
    {
        panel.SetActive(paused);

        if (paused)
        {
            saveButton.Select();
        }
    }
}
