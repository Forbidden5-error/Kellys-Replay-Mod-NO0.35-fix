using System;
using HarmonyLib;
using UnityEngine;

namespace ReplayMod.Patches;

[HarmonyPatch(typeof(Unit))]
public class UnitPatch
{
	public static Action<Unit, DamageableIndex> onPartDetached;

	[HarmonyPatch("BreakPart")]
	[HarmonyPrefix]
	public static void BreakPartPatch(Unit __instance, DamageableIndex partID, Vector3 velocity, Vector3 relativePos)
	{
		onPartDetached?.Invoke(__instance, partID);
	}
}
