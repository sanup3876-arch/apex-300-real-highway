using System;
using System.Collections.Generic;
using UnityEngine;

public enum GamePlayMode
{
    SinglePlayer,
    Multiplayer
}

[Serializable]
public class RacerStanding
{
    public string racerName;
    public bool isLocalPlayer;
    public float distanceMeters;
    public float raceTimeSec;
    public bool finished;
}

public class GameModeManager : MonoBehaviour
{
    public GamePlayMode currentMode = GamePlayMode.SinglePlayer;
    public AllLocationsManager locationsManager;
    public CustomCoinGarage garageManager;
    public AdMobManager adMobManager;

    [Header("Multiplayer / Match Config")]
    public string roomCode = "APEX300";
    public int maxPlayers = 4;
    public bool isConnectedToMatch = false;

    public List<RacerStanding> standings = new List<RacerStanding>();

    public event Action<GamePlayMode> OnModeChanged;

    public void SetSinglePlayer()
    {
        currentMode = GamePlayMode.SinglePlayer;
        isConnectedToMatch = false;
        OnModeChanged?.Invoke(currentMode);
    }

    public void StartMultiplayerMatch(string matchRoomCode)
    {
        currentMode = GamePlayMode.Multiplayer;
        roomCode = string.IsNullOrWhiteSpace(matchRoomCode) ? "APEX300" : matchRoomCode.Trim().ToUpper();
        isConnectedToMatch = true;

        // Placeholder roster hook: wire to Photon Fusion / Netcode for GameObjects for live online sync
        standings.Clear();
        standings.Add(new RacerStanding { racerName = "You", isLocalPlayer = true });
        standings.Add(new RacerStanding { racerName = "Rival_01", isLocalPlayer = false });
        standings.Add(new RacerStanding { racerName = "Rival_02", isLocalPlayer = false });

        OnModeChanged?.Invoke(currentMode);
    }

    public void UpdatePlayerProgress(string racerName, bool isLocal, float distanceMeters, float elapsedSec, float raceDuration)
    {
        RacerStanding entry = standings.Find(s => s.racerName == racerName);
        if (entry == null)
        {
            entry = new RacerStanding { racerName = racerName, isLocalPlayer = isLocal };
            standings.Add(entry);
        }

        entry.distanceMeters = distanceMeters;
        entry.raceTimeSec = elapsedSec;
        if (elapsedSec >= raceDuration) entry.finished = true;

        standings.Sort((a, b) => b.distanceMeters.CompareTo(a.distanceMeters));
    }

    public void OnRaceCompleted(int baseCoinsEarned)
    {
        float mult = locationsManager != null && locationsManager.ActiveLocation != null
            ? locationsManager.ActiveLocation.coinMultiplier
            : 1f;
        int totalEarned = Mathf.RoundToInt(baseCoinsEarned * mult);

        if (garageManager != null) garageManager.AddRoadCoins(totalEarned);
        if (adMobManager != null) adMobManager.ShowInterstitialAfterRace();
    }
}
