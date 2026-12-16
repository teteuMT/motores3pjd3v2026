using UnityEngine;

/// <summary>
/// Configuração geral do jogo de plataforma (ScriptableObject).
/// Fica em Assets/Resources para poder ser carregado de qualquer lugar, mas também é
/// ligado direto nas cenas que o usam.
/// </summary>
[CreateAssetMenu(fileName = "PlataformaConfig", menuName = "Plataforma/Configuracao", order = 0)]
public class PlataformaConfig : ScriptableObject
{
    public const string ResourcePath = "PlataformaConfig";

    [Header("Cenas")]
    [Tooltip("Fases em ordem (nomes das cenas). Índice 0 = Fase 1.")]
    public string[] levelScenes = { "Fase1", "Fase2" };
    public string[] levelNames = { "Fase 1 - Pradaria", "Fase 2 - Ruínas Lunares" };
    public string menuScene = "MenuInicial";
    public string guiScene = "GUI_Plataforma";

    [Header("Tiro (Object Pool)")]
    public GameObject bulletPrefab;
    [Tooltip("Distância máxima até a moeda para o robô atirar.")]
    public float shootRange = 16f;
    [Tooltip("Tempo entre tiros (s) segurando o botão.")]
    public float fireInterval = 0.15f;
    public float bulletSpeed = 22f;
    public float bulletLifetime = 3f;
    public int poolDefaultCapacity = 20;
    public int poolMaxSize = 100;

    [Header("Fase")]
    [Tooltip("Abaixo dessa altura o robô morreu (caiu da fase).")]
    public float fallY = -8f;

    public int LevelCount => levelScenes != null ? levelScenes.Length : 0;

    public string GetLevelName(int index)
    {
        if (levelNames != null && index >= 0 && index < levelNames.Length)
        {
            return levelNames[index];
        }

        return "Fase " + (index + 1);
    }

    private static PlataformaConfig cached;

    /// <summary>Configuração carregada de Resources (usada quando uma cena não tem a referência).</summary>
    public static PlataformaConfig Load()
    {
        if (cached == null)
        {
            cached = Resources.Load<PlataformaConfig>(ResourcePath);
        }

        return cached;
    }
}
