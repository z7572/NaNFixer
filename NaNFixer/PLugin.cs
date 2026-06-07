using System;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using HarmonyLib;

namespace NaNFixer;


[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    public const string PLUGIN_GUID = "z7572.NaNFixer";
    public const string PLUGIN_NAME = "NaNFixer";
    public const string PLUGIN_VERSION = "0.0.1";

    internal new static ManualLogSource Logger;

    private void Awake()
    {
        Logger = base.Logger;
        LogMessage("NaNFixer is loaded!");
        try
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly());
        }
        catch (Exception e)
        {
            LogError(e);
        }
    }
}