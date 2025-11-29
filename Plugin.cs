using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using ValkoGames.Core.Players;

namespace CryoStamina;

[BepInPlugin(PluginInfo.PluginGUID, PluginInfo.PluginName, PluginInfo.PluginVersion)]
[BepInProcess("Cryo.exe")]
public class Plugin : BasePlugin
{
    // Config entries
    public static ConfigEntry<int> MaxStamina;
    public static ConfigEntry<bool> InfiniteStamina;
    
    public override void Load()
    {
        // Create config entries
        MaxStamina = Config.Bind("Stamina", "Max Stamina", 12, 
            "Max Stamina to have");
        InfiniteStamina = Config.Bind("Stamina", "Infinite Stamina", true, 
            "Whether or not to drain stamina");
        
        Log.LogInfo($"Plugin {PluginInfo.PluginGUID} is loaded!");
        
        var harmony = new Harmony($"{PluginInfo.PluginGUID}");
        harmony.PatchAll(typeof(StaminaPatch));
    }
}

public class StaminaPatch
{
    [HarmonyPatch(typeof(PlayerController), "Update")]
    [HarmonyPrefix]
    public static void Player_Update(PlayerController __instance)
    {
        __instance.maxStamina = Plugin.MaxStamina.Value;
        if (Plugin.InfiniteStamina.Value)
        {
            __instance.stamina = __instance.maxStamina;
        }
    }
}