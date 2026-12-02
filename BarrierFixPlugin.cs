using System;
using BepInEx;
using HarmonyLib;

namespace MuchBetterTamesBarrierFix
{
	[BepInPlugin("com.thedefside.MuchBetterTamesBarrierFix", "MuchBetterTames Barrier Fix", "1.0.0")]
	[BepInDependency("com.ezat.MuchBetterTames", BepInDependency.DependencyFlags.HardDependency)]
	public class BarrierFixPlugin : BaseUnityPlugin
	{
		private const string TargetType = "TameCompanions.CompanionController";

		// Non-zero only while MuchBetterTames runs its stuck "hard reset".
		private static int _hardResetDepth;

		private void Awake()
		{
			try
			{
				Type type = AccessTools.TypeByName(TargetType);
				var hardReset = type == null ? null : AccessTools.Method(type, "HardReset");
				var clear = type == null ? null : AccessTools.Method(type, "ClearStatusEffects");
				if (hardReset == null || clear == null)
				{
					Logger.LogWarning("MuchBetterTames HardReset/ClearStatusEffects not found (mod changed?). Fix not applied.");
					return;
				}

				var harmony = new Harmony("com.thedefside.MuchBetterTamesBarrierFix");
				harmony.Patch(hardReset,
					prefix: new HarmonyMethod(typeof(BarrierFixPlugin), nameof(HardResetPrefix)),
					finalizer: new HarmonyMethod(typeof(BarrierFixPlugin), nameof(HardResetFinalizer)));
				harmony.Patch(clear,
					prefix: new HarmonyMethod(typeof(BarrierFixPlugin), nameof(ClearPrefix)));
				Logger.LogInfo("Applied: status effects are no longer cleared by the MuchBetterTames stuck hard-reset.");
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Failed to apply Barrier Fix: " + ex.Message);
			}
		}

		private static void HardResetPrefix()
		{
			_hardResetDepth++;
		}

		private static Exception HardResetFinalizer(Exception __exception)
		{
			if (_hardResetDepth > 0)
			{
				_hardResetDepth--;
			}
			return __exception;
		}

		private static bool ClearPrefix()
		{
			return _hardResetDepth == 0;
		}
	}
}
