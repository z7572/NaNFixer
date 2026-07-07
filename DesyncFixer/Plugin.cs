using System;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine.SceneManagement;

namespace DesyncFixer;

[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    public const string PLUGIN_GUID = "z7572.DesyncFixer";
    public const string PLUGIN_NAME = "DesyncFixer";
    public const string PLUGIN_VERSION = "1.1.0";

    internal new static ManualLogSource Logger;

    private void Awake()
    {
        Logger = base.Logger;
        LogMessage("DesyncFixer is loaded!");
        try
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly());
        }
        catch (Exception e)
        {
            LogError(e);
        }
        SceneManager.sceneLoaded += Western4ExplosiveFix;
    }

    private static void Western4ExplosiveFix(Scene scene, LoadSceneMode loadSceneMode)
    {
        if (scene.name != "Western 4") return;
        foreach (var gameObject in scene.GetRootGameObjects())
        {
            foreach (var objectSpawner in gameObject.GetComponentsInChildren<ObjectSpawner>())
            {
                m_SyncPositionRef(objectSpawner) = true;
            }
        }
    }

    private static readonly AccessTools.FieldRef<ObjectSpawner, bool> m_SyncPositionRef = AccessTools.FieldRefAccess<ObjectSpawner, bool>("m_SyncPosition");
}