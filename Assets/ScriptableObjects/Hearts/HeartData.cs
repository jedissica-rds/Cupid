using UnityEngine;

[CreateAssetMenu(fileName = "HeartData", menuName = "Gameplay/Heart Data")]
public class HeartData : ScriptableObject
{
    [Header("Tipo")]
    public HeartType heartType;

    [Header("Pontuação")]
    public int points;
}



public enum HeartType
{
    TypeA,
    TypeB
}
