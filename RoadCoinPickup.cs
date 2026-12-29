using UnityEngine;

public class RoadCoinPickup : MonoBehaviour
{
    public int coinValue = 25;
    public CustomCoinGarage garageEconomy;
    public CarAudioController audioController;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (garageEconomy != null) garageEconomy.AddRoadCoins(coinValue);
        if (audioController != null) audioController.PlayCoinSound();
        gameObject.SetActive(false);
    }
}
