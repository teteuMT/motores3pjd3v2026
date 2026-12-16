using UnityEngine;

/// <summary>Tipo de moeda (ScriptableObject): quantos tiros precisa e quantos pontos vale.</summary>
[CreateAssetMenu(fileName = "Moeda_Nova", menuName = "Plataforma/Moeda", order = 1)]
public class CoinData : ScriptableObject
{
    public string displayName = "Moeda";
    [Min(1)] public int hitsToCollect = 5;
    [Min(1)] public int points = 1;
}
