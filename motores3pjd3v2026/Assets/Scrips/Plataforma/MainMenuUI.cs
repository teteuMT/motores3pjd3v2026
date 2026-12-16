using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Menu inicial: Continuar Jogo (só aparece se existir autosave no slot 0),
/// Novo Jogo, Carregar Jogo (slot 1) e Sair do Jogo.
/// </summary>
public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button continueButton;
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private TMP_Text infoText;

    private Coroutine messageRoutine;

    private void Awake()
    {
        continueButton.onClick.AddListener(() => PlataformaFlow.ContinueGame());
        newGameButton.onClick.AddListener(PlataformaFlow.NewGame);
        loadButton.onClick.AddListener(() => PlataformaFlow.LoadGame());
        quitButton.onClick.AddListener(PlataformaFlow.QuitGame);
    }

    private void OnEnable()
    {
        PlataformaEvents.OnMessage += ShowMessage;
    }

    private void OnDisable()
    {
        PlataformaEvents.OnMessage -= ShowMessage;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SaveSystem save = SaveSystem.Instance;
        bool hasAutosave = save.HasSave(SaveSystem.AutoSaveSlot);

        // O botão Continuar só existe se o slot 0 não estiver vazio.
        continueButton.gameObject.SetActive(hasAutosave);
        messageText.text = string.Empty;

        string info = "Saves em: " + save.GetFilePath(0).Replace("save_slot0.dat", string.Empty);

        if (hasAutosave && save.LoadDataInFile(SaveSystem.AutoSaveSlot))
        {
            SaveSystem.SaveData data = save.GetSlotData(SaveSystem.AutoSaveSlot);
            info = "Autosave: " + PlataformaConfig.Load().GetLevelName(data.levelIndex)
                + (data.checkpointReached ? " (checkpoint)" : " (início)") + "\n" + info;
        }

        infoText.text = info;

        (hasAutosave ? continueButton : newGameButton).Select();
    }

    private void ShowMessage(string message)
    {
        messageText.text = message;

        if (messageRoutine != null)
        {
            StopCoroutine(messageRoutine);
        }

        messageRoutine = StartCoroutine(Clear());
    }

    private IEnumerator Clear()
    {
        yield return new WaitForSecondsRealtime(3f);
        messageText.text = string.Empty;
    }
}
