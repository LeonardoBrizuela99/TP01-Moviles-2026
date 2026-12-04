using TMPro;
using UnityEngine;

public class PlayerHud : MonoBehaviour
{
    [SerializeField] private PlayerMovement truck;
    [SerializeField] private TextMeshProUGUI bagText;
    [SerializeField] private TextMeshProUGUI moneyText;

    private int lastBags = -1;
    private float lastMoney = -1f;

    void Update()
    {
        if (truck.moneycount != lastBags)
        {
            lastBags = truck.moneycount;
            bagText.text = lastBags.ToString();
        }

        if (truck.money != lastMoney)
        {
            lastMoney = truck.money;
            moneyText.text = lastMoney.ToString();
        }
    }
}