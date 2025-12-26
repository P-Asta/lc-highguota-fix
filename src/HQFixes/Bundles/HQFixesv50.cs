using HarmonyLib;

namespace HQFixes;

public class HQFixesv50 : FixFolder
{
	public override void OnBoot()
	{
		new Fix(typeof(RadMechAI), "LateUpdate", HQFixes.MechDesyncFixOn.Value, this);
	}

	public static void RadMechAI_LateUpdate_Postfix(ref RadMechAI __instance)
	{
		if (((EnemyAI)__instance).currentBehaviourStateIndex != 2)
		{
			var finishingFlight = AccessTools.Field(typeof(RadMechAI), "finishingFlight");
			if ((bool)finishingFlight.GetValue(__instance))
			{
				finishingFlight.SetValue(__instance, false);
			}

			var inFlyingMode = AccessTools.Field(typeof(RadMechAI), "inFlyingMode");
			if ((bool)inFlyingMode.GetValue(__instance))
			{
				inFlyingMode.SetValue(__instance, false);
				((EnemyAI)__instance).inSpecialAnimation = false;
			}
		}
	}
}


