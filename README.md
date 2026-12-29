# Apex 300: Real Highway (Unity C# Starter Pack)

Final script and GitHub workflow bundle supporting both **Single Player** and **Multiplayer** hooks, 5-minute dynamic difficulty, 10 realistic locations, 24 custom-named coin cars, 1-click cockpit camera toggle, boost/NOS, and car audio hooks.

## Included Files
- `Assets/Scripts/RealisticRaceController.cs`
- `Assets/Scripts/AllLocationsManager.cs`
- `Assets/Scripts/CustomCoinGarage.cs`
- `Assets/Scripts/RoadCoinPickup.cs`
- `Assets/Scripts/CarAudioController.cs`
- `Assets/Scripts/AdMobManager.cs`
- `Assets/Scripts/GameModeManager.cs` (Single Player & Multiplayer match state + standings)
- `.github/workflows/build-android.yml`

## Important Note About 3D Assets & Live Multiplayer
- This archive contains **C# scripts, audio hooks, and CI config**—not 3D `.fbx` car models, road meshes, or baked lighting scenes. Import realistic PBR car/track assets in Unity URP before building for Google Play Store.
- `GameModeManager.cs` provides the mode toggle, room code, and leaderboard structure; connect **Netcode for GameObjects** or **Photon Fusion** for real-time online multiplayer sync.
- Replace Google AdMob test IDs in `AdMobManager.cs` with your live Ad Unit IDs before release.
