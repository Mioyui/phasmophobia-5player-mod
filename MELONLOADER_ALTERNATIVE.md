# Alternative: Using MelonLoader instead of BepInEx
# MelonLoader may not be detected by the game

## Why MelonLoader?

- Different injection method than BepInEx
- Different file structure
- May bypass detection

## Installation Steps

1. Download MelonLoader from: https://github.com/LavaGang/MelonLoader/releases
2. Run MelonLoader.Installer.exe
3. Select Phasmophobia.exe
4. Install for IL2CPP

## Convert Mod to MelonLoader

Our mod needs to be converted from BepInEx to MelonLoader format.

### Required Changes:

1. Change base class from `BasePlugin` to `MelonMod`
2. Use MelonLoader's Harmony instead of BepInEx's
3. Adjust entry point

### Modified Plugin.cs for MelonLoader:

```csharp
using MelonLoader;
using HarmonyLib;
using Photon.Realtime;
using Photon.Pun;
using System.Reflection;
using System.Linq;

[assembly: MelonInfo(typeof(Phasmophobia5PlayerMod.Mod), "Phasmophobia5PlayerMod", "1.0.0", "YourName")]
[assembly: MelonGame("Kinetic Games", "Phasmophobia")]

namespace Phasmophobia5PlayerMod
{
    public class Mod : MelonMod
    {
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Phasmophobia 5-Player Mod loaded!");

            try
            {
                var photonNetworkType = typeof(PhotonNetwork);
                var createRoomMethods = photonNetworkType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .Where(m => m.Name == "CreateRoom");

                int patchedCount = 0;
                foreach (var method in createRoomMethods)
                {
                    try
                    {
                        HarmonyInstance.Patch(method, 
                            prefix: new HarmonyMethod(typeof(Patches).GetMethod("CreateRoom_Prefix")));
                        LoggerInstance.Msg($"Patched: {method.Name}");
                        patchedCount++;
                    }
                    catch (System.Exception ex)
                    {
                        LoggerInstance.Warning($"Failed to patch {method.Name}: {ex.Message}");
                    }
                }

                LoggerInstance.Msg($"Successfully patched {patchedCount} methods!");
            }
            catch (System.Exception ex)
            {
                LoggerInstance.Error($"Failed to apply patches: {ex}");
            }
        }
    }

    public static class Patches
    {
        public static void CreateRoom_Prefix(RoomOptions roomOptions)
        {
            if (roomOptions != null && roomOptions.MaxPlayers == 4)
            {
                roomOptions.MaxPlayers = 5;
                MelonLogger.Msg("Modified MaxPlayers: 4 -> 5");
            }
        }
    }
}
```

## Note

If MelonLoader also triggers detection, we'll need to use memory patching instead.
