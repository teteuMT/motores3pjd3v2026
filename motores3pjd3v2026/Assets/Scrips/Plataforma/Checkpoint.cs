using UnityEngine;

/// <summary>
/// Área de checkpoint (no meio da fase). Ao passar, o LevelManager salva o progresso no autosave.
/// Ao carregar o checkpoint, o robô aparece no centro desta área (SpawnPosition).
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Renderer[] flagRenderers;
    [SerializeField] private Color inactiveColor = new Color(0.8f, 0.2f, 0.2f);
    [SerializeField] private Color activeColor = new Color(0.2f, 1f, 0.3f);
    [SerializeField] private float spawnYaw = 90f;

    private BoxCollider area;

    public bool IsActive { get; private set; }
    public float SpawnYaw => spawnYaw;

    /// <summary>Centro da área, na altura do chão.</summary>
    public Vector3 SpawnPosition => transform.position + Vector3.up * 0.1f;

    private void Awake()
    {
        area = GetComponent<BoxCollider>();
        area.isTrigger = true;
        Paint(inactiveColor);
    }

    /// <summary>Confere se um ponto está dentro da área (reserva do trigger).</summary>
    public bool Contains(Vector3 point)
    {
        return area != null && area.bounds.Contains(point + Vector3.up * 0.5f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlataformaPlayer>() != null && LevelManager.Instance != null)
        {
            LevelManager.Instance.ReachCheckpoint(this);
        }
    }

    public void SetActive(bool value)
    {
        IsActive = value;
        Paint(value ? activeColor : inactiveColor);
    }

    private void Paint(Color color)
    {
        if (flagRenderers == null)
        {
            return;
        }

        MaterialPropertyBlock block = new MaterialPropertyBlock();

        for (int i = 0; i < flagRenderers.Length; i++)
        {
            if (flagRenderers[i] == null)
            {
                continue;
            }

            flagRenderers[i].GetPropertyBlock(block);
            block.SetColor("_BaseColor", color);
            block.SetColor("_Color", color);
            flagRenderers[i].SetPropertyBlock(block);
        }
    }
}
