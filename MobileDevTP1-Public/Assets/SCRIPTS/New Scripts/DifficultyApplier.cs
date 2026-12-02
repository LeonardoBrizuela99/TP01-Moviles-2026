using System.Collections;
using UnityEngine;

public class DifficultyApplier : MonoBehaviour
{
    [SerializeField] private DifficultyData defaultDifficulty;
    [SerializeField] private GameObject[] obstacles;
    [SerializeField] private Vector3 bagDirection = Vector3.right;

    IEnumerator Start()
    {
        DifficultyData d = defaultDifficulty;

        if (GameModeManager.Instance != null && GameModeManager.Instance.CurrentDifficulty != null)
            d = GameModeManager.Instance.CurrentDifficulty;

        if (d == null) yield break;

        for (int i = 0; i < obstacles.Length; i++)
        {
            if (obstacles[i] != null)
                obstacles[i].SetActive(i < d.obstacleCount);
        }

        yield return null;

        if (!d.bagsMove) yield break;

        foreach (GameObject bag in GameObject.FindGameObjectsWithTag("MoneyBag"))
        {
            bag.AddComponent<MoneyBagMove>().Setup(d.bagSpeed, d.bagDistance, bagDirection);
        }
    }
}