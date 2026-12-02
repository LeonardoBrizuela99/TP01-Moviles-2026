using TMPro;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private DifficultyData[] difficulties; 
    [SerializeField] private TMP_Text difficultyLabel;

    void Start()
    {
        if (GameModeManager.Instance == null || difficulties.Length < 3)
        {
            Debug.LogWarning("SettingsManager: falta GameModeManager o asignar las 3 dificultades");
            return;
        }

        if (GameModeManager.Instance.CurrentDifficulty == null)
            SetDifficulty(0); 
        else
            Refresh();
    }

    public void SetDifficulty(int index)
    {
        if (GameModeManager.Instance == null) return;
        GameModeManager.Instance.SetDifficulty(difficulties[index]);
        Refresh();
    }

    private void Refresh()
    {
        if (difficultyLabel != null)
            difficultyLabel.text = "Dificultad: " + GameModeManager.Instance.CurrentDifficulty.displayName;
    }
}