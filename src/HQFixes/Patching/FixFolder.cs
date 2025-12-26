using System.Collections.Generic;
using HarmonyLib;

namespace HQFixes;

public class FixFolder
{
	internal List<Fix>? fixes;

	public void PatchFixes(Harmony harmony)
	{
		HQFixes.logger.LogInfo($"HQFixes: Patching in bundle [{GetType().Name}]");

		if (fixes == null)
		{
			HQFixes.logger.LogInfo("HQFixes: Bundle fixes was null!");
			return;
		}

		foreach (var fix in fixes)
		{
			if (fix == null)
			{
				HQFixes.logger.LogInfo("Fix is null!");
				continue;
			}

			if (!fix.enabled) continue;

			HQFixes.logger.LogInfo($"HQFixes: Attempting to patch {fix.type.Name}.{fix.func}");
			var original = AccessTools.Method(fix.type, fix.func);
			if (original == null) continue;
			HQFixes.logger.LogInfo("Found original!");

			if (fix.specificPostfix != null || fix.specificPrefix != null)
			{
				if (fix.specificPostfix != null) HQFixes.logger.LogInfo("Using specific postfix!");
				if (fix.specificPrefix != null) HQFixes.logger.LogInfo("Using specific prefix!");

				harmony.Patch(
					original,
					prefix: fix.specificPrefix != null ? new HarmonyMethod(fix.specificPrefix) : null,
					postfix: fix.specificPostfix != null ? new HarmonyMethod(fix.specificPostfix) : null
				);
				continue;
			}

			var prefix = AccessTools.Method(GetType(), $"{fix.type.Name}_{fix.func}_Prefix");
			var postfix = AccessTools.Method(GetType(), $"{fix.type.Name}_{fix.func}_Postfix");

			if (prefix != null) HQFixes.logger.LogInfo("Found a prefix!");
			if (postfix != null) HQFixes.logger.LogInfo("Found a postfix!");

			harmony.Patch(
				original,
				prefix: prefix != null ? new HarmonyMethod(prefix) : null,
				postfix: postfix != null ? new HarmonyMethod(postfix) : null
			);
		}
	}

	public virtual void OnBoot() { }
}


