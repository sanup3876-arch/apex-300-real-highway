# Apex 300: Real Highway

Realistic 3D car racing game starter repository for Unity (URP) and Android (Google Play Store).

## Features Planned
- 5-minute endurance race with 5 progressive difficulty phases
- 10 realistic locations (grip, fog/weather, traffic, coin multiplier)
- 24 custom-named coin-unlockable cars (no trademarked real brand names)
- 1-click Chase / Cockpit camera toggle and Boost/NOS
- Single Player & Multiplayer match hooks (`GameModeManager.cs`)
- Dynamic car audio hooks (`CarAudioController.cs`)
- Google AdMob integration hooks (`AdMobManager.cs`)

## Notes
- 3D car/road models, PBR textures, and audio clips must be imported separately in Unity.
- Replace AdMob test IDs before releasing on Google Play Store.
- Configure Unity license secrets in GitHub Actions before running Android builds.
