using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Moeda da fase. NÃO é coletada ao encostar: precisa levar tiros
/// (CoinData.hitsToCollect: 5 na pequena, 10 na grande). Cada moeda tem um id único na fase,
/// usado pelo save para não reaparecer depois do checkpoint.
/// </summary>
public class CoinTarget : MonoBehaviour
{
    public static readonly List<CoinTarget> Active = new List<CoinTarget>();

    [SerializeField] private string coinId = "moeda";
    [SerializeField] private CoinData data;
    [SerializeField] private Transform visual;
    [SerializeField] private float spinSpeed = 90f;

    private int hits;
    private Coroutine flashRoutine;

    public string CoinId => coinId;
    public CoinData Data => data;
    public int Points => data != null ? data.points : 1;
    public int HitsToCollect => data != null ? data.hitsToCollect : 5;
    public bool IsCollected { get; private set; }

    /// <summary>Ponto para onde as balas miram.</summary>
    public Vector3 AimPoint => visual != null ? visual.position : transform.position;

    private void OnEnable()
    {
        if (!Active.Contains(this))
        {
            Active.Add(this);
        }
    }

    private void OnDisable()
    {
        Active.Remove(this);
    }

    private void Update()
    {
        Transform t = visual != null ? visual : transform;
        t.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }

    /// <summary>Usado pelo save: some sem dar pontos (já tinha sido coletada antes do checkpoint).</summary>
    public void HideAsAlreadyCollected()
    {
        IsCollected = true;
        gameObject.SetActive(false);
    }

    /// <summary>Uma bala acertou a moeda.</summary>
    public void Hit()
    {
        if (IsCollected)
        {
            return;
        }

        hits++;
        PlataformaEvents.NotifyCoinHit(data != null ? data.displayName : "Moeda", hits, HitsToCollect);

        if (hits >= HitsToCollect)
        {
            IsCollected = true;

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.CollectCoin(this);
            }

            gameObject.SetActive(false);
            return;
        }

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(Punch());
    }

    private IEnumerator Punch()
    {
        Transform t = visual != null ? visual : transform;
        Vector3 baseScale = t.localScale;
        float time = 0f;

        while (time < 0.12f)
        {
            time += Time.deltaTime;
            t.localScale = baseScale * (1f + 0.25f * Mathf.Sin(time / 0.12f * Mathf.PI));
            yield return null;
        }

        t.localScale = baseScale;
    }
}
