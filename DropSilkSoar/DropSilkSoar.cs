using BepInEx;
using HarmonyLib;

namespace DropSilkSoar;

[BepInAutoPlugin(id: "io.github.danielstegink.dropsilksoar")]
public partial class DropSilkSoar : BaseUnityPlugin
{
    internal static DropSilkSoar instance;

    private void Awake()
    {
        // Put your initialization logic here
        instance = this;

        Log($"Plugin {Name} ({Id}) has loaded!");
    }

    private void Start()
    {
        Harmony harmony = new Harmony(Id);
        harmony.PatchAll();
    }

    /// <summary>
    /// Shared logger for external classes
    /// </summary>
    /// <param name="message"></param>
    internal void Log(string message)
    {
        Logger.LogInfo(message);
    }
}