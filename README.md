# CannoliU

A decompilation of Guns, Gore & Cannoli, built for Wii U. Almost no bugs left, with more optimizations.

## Download

Get the latest Wii U build from the [Releases page](../../releases/latest).

1. Extract `CannoliU-WiiU-v1.0.zip`.
2. Copy the `Unity-master_p01` folder to `sd:/install/Unity-master_p01` on the SD card.

## Project

- Engine: Unity 2017.1.3p3 with the Wii U support add-on.
- Source folders: `Assets`, `Packages`, `ProjectSettings`, `RetailMeta`.
- `Library`, `Temp`, `Logs`, `Build` and `UserSettings` are not in the repo. Unity makes them again when you open the project.
- The Wii U port code is in `Assets/Scripts/Assembly-CSharp` (for example `WiiUOptions.cs`, `SettingsWindow.cs`, `WiiUParticleOptimizer.cs`).

## License

MIT. See `LICENSE`.
