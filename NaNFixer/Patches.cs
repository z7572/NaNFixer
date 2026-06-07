using HarmonyLib;
using UnityEngine;

namespace NaNFixer;

[HarmonyPatch]
internal class Patches
{
    [HarmonyPatch(typeof(NetworkSyncableObject))]
    private class NetworkSyncableObjectPatch
    {
        private static readonly AccessTools.FieldRef<NetworkSyncableObject, float> timeOfLastPackageRef = AccessTools.FieldRefAccess<NetworkSyncableObject, float>("m_TimeOfLastPackage");
        private static readonly AccessTools.FieldRef<NetworkSyncableObject, float> timeBetweenPackagesRef = AccessTools.FieldRefAccess<NetworkSyncableObject, float>("m_TimeBetweenPackages");
        private static readonly AccessTools.FieldRef<NetworkSyncableObject, Vector3> targetAngleRef = AccessTools.FieldRefAccess<NetworkSyncableObject, Vector3>("m_TargetAngle");
        private static readonly AccessTools.FieldRef<NetworkSyncableObject, Vector3> distanceToTravelRef = AccessTools.FieldRefAccess<NetworkSyncableObject, Vector3>("m_DistanceToTravel");
        private static readonly AccessTools.FieldRef<NetworkSyncableObject, float> positionSpeedRef = AccessTools.FieldRefAccess<NetworkSyncableObject, float>("m_PositionSpeed");
        private static readonly AccessTools.FieldRef<NetworkSyncableObject, Vector3> endPosRef = AccessTools.FieldRefAccess<NetworkSyncableObject, Vector3>("m_EndPos");

        [HarmonyPatch("SyncObjectState")]
        [HarmonyPrefix]
        private static void SyncObjectStatePrefix(NetworkSyncableObject __instance)
        {
            // 【修复 1】：防包堆积除以 0 (时间欺骗)
            ref var m_TimeOfLastPackage = ref timeOfLastPackageRef(__instance);
            ref var m_TimeBetweenPackages = ref timeBetweenPackagesRef(__instance);

            if (m_TimeOfLastPackage == 0f) return;

            var timeSinceLastPacket = Time.time - m_TimeOfLastPackage;

            if (timeSinceLastPacket < 0.001f)
            {
                var safeInterval = m_TimeBetweenPackages > 0.001f
                    ? m_TimeBetweenPackages
                    : 0.016f;

                m_TimeOfLastPackage = Time.time - safeInterval;

                LogWarning($"Packet burst detected! Prevented div-by-zero NaN risk for NSO [Index: {__instance.Index}]. Spoofed time interval to {safeInterval:F3}s.");
            }
        }

        [HarmonyPatch("SyncObjectState")]
        [HarmonyPostfix]
        private static void SyncObjectStatePostfix(NetworkSyncableObject __instance)
        {
            // 【修复 2】：防主机端物理鬼畜导致的越界零向量旋转崩溃
            ref var m_TargetAngle = ref targetAngleRef(__instance);
            if (m_TargetAngle.sqrMagnitude < 0.001f)
            {
                m_TargetAngle = Vector3.up;

                LogWarning($"Fixed zero-vector rotation risk for NSO [Index: {__instance.Index}]. Forced TargetAngle to Vector3.up.");
            }

            // 【修复 3】：防客机本地物理引擎爆炸导致的 Transform 永久投毒
            var pos = __instance.transform.position;
            var rot = __instance.transform.rotation;

            // 检查是否有任何分量变成 NaN
            if (float.IsNaN(pos.x) || float.IsNaN(pos.y) || float.IsNaN(pos.z) ||
                float.IsNaN(rot.x) || float.IsNaN(rot.y) || float.IsNaN(rot.z) || float.IsNaN(rot.w))
            {
                // 1. 直接无视插值，瞬移到网络传来的最新合法位置
                ref var m_EndPos = ref endPosRef(__instance);

                __instance.transform.position = m_EndPos; __instance.transform.rotation = Quaternion.identity;

                // 2. 【关键】清理已经被原方法算出 NaN 的插值变量，防止下一帧再次污染位置！
                ref var m_DistanceToTravel = ref distanceToTravelRef(__instance);
                ref var m_PositionSpeed = ref positionSpeedRef(__instance);

                m_DistanceToTravel = Vector3.zero;
                m_PositionSpeed = 0f;

                LogWarning($"CRITICAL FIX: Rescued NSO [Index: {__instance.Index}] from Physics NaN infection! Teleported to safe network position {m_EndPos}.");
            }
        }
    }
}