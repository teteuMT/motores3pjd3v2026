using UnityEngine;

/// <summary>Zona de vitória no fim da fase.</summary>
[RequireComponent(typeof(BoxCollider))]
public class VictoryZone : MonoBehaviour
{
    private BoxCollider area;

    private void Awake()
    {
        area = GetComponent<BoxCollider>();
        area.isTrigger = true;
    }

    public bool Contains(Vector3 point)
    {
        return area != null && area.bounds.Contains(point + Vector3.up * 0.5f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlataformaPlayer>() != null && LevelManager.Instance != null)
        {
            LevelManager.Instance.CompleteLevel();
        }
    }
}
