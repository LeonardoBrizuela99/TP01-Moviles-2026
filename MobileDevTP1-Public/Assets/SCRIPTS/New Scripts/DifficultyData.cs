using UnityEngine;

[CreateAssetMenu(fileName = "Difficulty", menuName = "Game/Difficulty")]
public class DifficultyData : ScriptableObject
{
    public string displayName = "Normal";
    public bool bagsMove;
    public float bagSpeed = 1f;      
    public float bagDistance = 4f;   
    public int obstacleCount;       
}