using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CustomCoinCarItem
{
    public string id;
    public string customName;
    public string vehicleClass;
    public int coinPrice;
    public float topSpeedKmh;
    public float boostPower;
    public bool unlockedByDefault;
    public GameObject carPrefab;
}

public class CustomCoinGarage : MonoBehaviour
{
    private const string CoinKey = "PLAYER_COINS";
    public int TotalCoins { get; private set; }

    public List<CustomCoinCarItem> carShop = new List<CustomCoinCarItem>
    {
        new CustomCoinCarItem { id = "c01", customName = "Metro Glide", vehicleClass = "Compact", coinPrice = 0, topSpeedKmh = 185, boostPower = 1.35f, unlockedByDefault = true },
        new CustomCoinCarItem { id = "c02", customName = "Volta Hatch RS", vehicleClass = "Hot Hatch", coinPrice = 1500, topSpeedKmh = 215, boostPower = 1.45f },
        new CustomCoinCarItem { id = "c03", customName = "Korsa Touring", vehicleClass = "Sedan", coinPrice = 2500, topSpeedKmh = 230, boostPower = 1.50f },
        new CustomCoinCarItem { id = "c04", customName = "Kuro Drift X", vehicleClass = "Drift Coupe", coinPrice = 4500, topSpeedKmh = 260, boostPower = 1.68f },
        new CustomCoinCarItem { id = "c05", customName = "Shinkai GT", vehicleClass = "Turbo Coupe", coinPrice = 5000, topSpeedKmh = 275, boostPower = 1.70f },
        new CustomCoinCarItem { id = "c06", customName = "Ryu Apex Twin", vehicleClass = "AWD Tuner", coinPrice = 6500, topSpeedKmh = 310, boostPower = 1.75f },
        new CustomCoinCarItem { id = "c07", customName = "Vektor M-Line", vehicleClass = "Sport Coupe", coinPrice = 7500, topSpeedKmh = 295, boostPower = 1.72f },
        new CustomCoinCarItem { id = "c08", customName = "Strasse V8 Pro", vehicleClass = "Sport Sedan", coinPrice = 9500, topSpeedKmh = 315, boostPower = 1.78f },
        new CustomCoinCarItem { id = "c09", customName = "Nordic Silver GT", vehicleClass = "Grand Tourer", coinPrice = 10500, topSpeedKmh = 320, boostPower = 1.80f },
        new CustomCoinCarItem { id = "c10", customName = "Quasar V10 AWD", vehicleClass = "Mid-Engine GT", coinPrice = 12000, topSpeedKmh = 330, boostPower = 1.82f },
        new CustomCoinCarItem { id = "c11", customName = "Zuffen Track RS", vehicleClass = "Track Coupe", coinPrice = 13500, topSpeedKmh = 325, boostPower = 1.84f },
        new CustomCoinCarItem { id = "c12", customName = "Grinder V8", vehicleClass = "Muscle", coinPrice = 6000, topSpeedKmh = 270, boostPower = 1.65f },
        new CustomCoinCarItem { id = "c13", customName = "Titan Charger X", vehicleClass = "Heavy Muscle", coinPrice = 8000, topSpeedKmh = 300, boostPower = 1.74f },
        new CustomCoinCarItem { id = "c14", customName = "Terra Ridge 4x4", vehicleClass = "Off-Road SUV", coinPrice = 7000, topSpeedKmh = 225, boostPower = 1.55f },
        new CustomCoinCarItem { id = "c15", customName = "Monolith Box V8", vehicleClass = "Luxury 4x4", coinPrice = 11000, topSpeedKmh = 240, boostPower = 1.62f },
        new CustomCoinCarItem { id = "c16", customName = "Rosso Corsa 8", vehicleClass = "Supercar", coinPrice = 16000, topSpeedKmh = 340, boostPower = 1.88f },
        new CustomCoinCarItem { id = "c17", customName = "Toro Huracanis", vehicleClass = "V10 Exotic", coinPrice = 17500, topSpeedKmh = 345, boostPower = 1.90f },
        new CustomCoinCarItem { id = "c18", customName = "Toro Dominator V12", vehicleClass = "V12 Exotic", coinPrice = 22000, topSpeedKmh = 355, boostPower = 1.95f },
        new CustomCoinCarItem { id = "c19", customName = "AeroBlade 720", vehicleClass = "Carbon Supercar", coinPrice = 19000, topSpeedKmh = 348, boostPower = 1.92f },
        new CustomCoinCarItem { id = "c20", customName = "Valkor Hybrid R", vehicleClass = "Track Prototype", coinPrice = 26000, topSpeedKmh = 365, boostPower = 2.00f },
        new CustomCoinCarItem { id = "c21", customName = "VoltApex 918", vehicleClass = "Hybrid Hypercar", coinPrice = 24000, topSpeedKmh = 350, boostPower = 1.94f },
        new CustomCoinCarItem { id = "c22", customName = "Chronos Quad X", vehicleClass = "Hypercar", coinPrice = 35000, topSpeedKmh = 410, boostPower = 2.10f },
        new CustomCoinCarItem { id = "c23", customName = "Sovereign Jesko", vehicleClass = "Megacar", coinPrice = 40000, topSpeedKmh = 420, boostPower = 2.15f },
        new CustomCoinCarItem { id = "c24", customName = "Vanguard Interceptor", vehicleClass = "Patrol Unit", coinPrice = 14500, topSpeedKmh = 318, boostPower = 1.85f }
    };

    void Awake()
    {
        TotalCoins = PlayerPrefs.GetInt(CoinKey, 0);
        if (carShop.Count > 0 && carShop[0].unlockedByDefault)
            PlayerPrefs.SetInt("CAR_UNLOCKED_" + carShop[0].id, 1);
    }

    public void AddRoadCoins(int amount)
    {
        if (amount <= 0) return;
        TotalCoins += amount;
        PlayerPrefs.SetInt(CoinKey, TotalCoins);
        PlayerPrefs.Save();
    }

    public bool IsUnlocked(string id) => PlayerPrefs.GetInt("CAR_UNLOCKED_" + id, 0) == 1;

    public string GetSelectedCarId()
    {
        string saved = PlayerPrefs.GetString("SELECTED_CAR_ID", "");
        if (!string.IsNullOrEmpty(saved)) return saved;
        return carShop.Count > 0 ? carShop[0].id : "c01";
    }

    public bool TryBuyCar(string id)
    {
        if (IsUnlocked(id))
        {
            PlayerPrefs.SetString("SELECTED_CAR_ID", id);
            PlayerPrefs.Save();
            return true;
        }
        CustomCoinCarItem item = carShop.Find(x => x.id == id);
        if (item == null || TotalCoins < item.coinPrice) return false;

        TotalCoins -= item.coinPrice;
        PlayerPrefs.SetInt(CoinKey, TotalCoins);
        PlayerPrefs.SetInt("CAR_UNLOCKED_" + id, 1);
        PlayerPrefs.SetString("SELECTED_CAR_ID", id);
        PlayerPrefs.Save();
        return true;
    }
}
