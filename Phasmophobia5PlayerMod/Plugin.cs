using BepInEx;
using BepInEx.Unity.IL2CPP;
using BepInEx.Logging;
using HarmonyLib;
using Photon.Realtime;
using Photon.Pun;
using System.Reflection;
using System.Linq;

namespace Phasmophobia5PlayerMod
{
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class Plugin : BasePlugin
    {
        internal static new ManualLogSource Log;

        public override void Load()
        {
            Log = base.Log;
            Log.LogInfo($"Plugin {PluginInfo.PLUGIN_GUID} is loaded!");

            // Apply Harmony patches manually
            try
            {
                var harmony = new Harmony(PluginInfo.PLUGIN_GUID);

                // Find all CreateRoom methods
                var photonNetworkType = typeof(PhotonNetwork);
                var createRoomMethods = photonNetworkType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .Where(m => m.Name == "CreateRoom");

                int patchedCount = 0;
                foreach (var method in createRoomMethods)
                {
                    try
                    {
                        var prefix = typeof(PhotonNetworkPatches).GetMethod("CreateRoom_Prefix", BindingFlags.Public | BindingFlags.Static);
                        harmony.Patch(method, new HarmonyMethod(prefix));
                        Log.LogInfo($"Patched: {method.Name}({string.Join(", ", method.GetParameters().Select(p => p.ParameterType.Name))})");
                        patchedCount++;
                    }
                    catch (System.Exception ex)
                    {
                        Log.LogWarning($"Failed to patch {method.Name}: {ex.Message}");
                    }
                }

                // Also patch JoinOrCreateRoom
                var joinOrCreateMethods = photonNetworkType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .Where(m => m.Name == "JoinOrCreateRoom");

                foreach (var method in joinOrCreateMethods)
                {
                    try
                    {
                        var prefix = typeof(PhotonNetworkPatches).GetMethod("CreateRoom_Prefix", BindingFlags.Public | BindingFlags.Static);
                        harmony.Patch(method, new HarmonyMethod(prefix));
                        Log.LogInfo($"Patched: {method.Name}({string.Join(", ", method.GetParameters().Select(p => p.ParameterType.Name))})");
                        patchedCount++;
                    }
                    catch (System.Exception ex)
                    {
                        Log.LogWarning($"Failed to patch {method.Name}: {ex.Message}");
                    }
                }

                Log.LogInfo($"Successfully patched {patchedCount} methods!");
            }
            catch (System.Exception ex)
            {
                Log.LogError($"Failed to apply patches: {ex}");
            }
        }
    }

    /// <summary>
    /// Harmony patches for PhotonNetwork methods
    /// </summary>
    public static class PhotonNetworkPatches
    {
        // Universal prefix that works for all CreateRoom/JoinOrCreateRoom variants
        public static void CreateRoom_Prefix(RoomOptions roomOptions)
        {
            if (roomOptions != null)
            {
                var originalValue = roomOptions.MaxPlayers;
                if (originalValue == 4)
                {
                    roomOptions.MaxPlayers = 5;
                    Plugin.Log.LogWarning($"Modified MaxPlayers: {originalValue} -> 5");
                }
                else
                {
                    Plugin.Log.LogInfo($"MaxPlayers is already {originalValue}, no change needed");
                }
            }
            else
            {
                Plugin.Log.LogWarning("RoomOptions is null, cannot modify MaxPlayers");
            }
        }
    }
}
