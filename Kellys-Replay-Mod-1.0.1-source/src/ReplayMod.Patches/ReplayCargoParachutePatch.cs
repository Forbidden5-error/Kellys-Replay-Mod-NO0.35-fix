using HarmonyLib;
using ReplayMod.Core;

namespace ReplayMod.Patches;

// Format 10 recreates cargo chutes from recorded visual state. The native
// airdrop RPC would otherwise create a second, independently simulated rig.
[HarmonyPatch(typeof(GroundVehicle),"UserCode_RpcAirdrop_512856946")]
internal static class ReplayGroundVehicleAirdropPatch
{
    [HarmonyPrefix]
    private static bool Prefix()=>!ReplayRuntime.IsPlayback||ReplayRuntime.FormatMajor<10;
}
