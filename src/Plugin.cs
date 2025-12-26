using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace HQFixes;

[BepInPlugin("chboo1.lethalcompany.hqfixes", "High Quota Fixes", "1.56.7")]
public class HQFixes : BaseUnityPlugin
{
	public const string subVersion = "7";

	public static float timeSinceGrabbing = -1f;
	public static float timeSinceThrowing = -1f;

	public const string fact =
		"If bread is playing, HQFixes.timeSinceThrowing should always = 0, don't know what bug makes it not happen.";

	public const string fact2 = "Why are you reading this?";

	public const string fact3 =
		"If you are, DM me on discord and tell me if you like potatoes. I kind of wonder how often I'll get DMs about potatoes. I might not remember I wrote this, so make sure to remind me.";

	public const string fact4 = "Boo!";

	public const string funfact =
		"I actually have code that's a couple months old for a fix to bracken camping, which I'm too scared too delete but also elected that it's a little too dramatic to implement, so it's now permanently a comment.";

	public static float timeSinceSpiderCheck = -1f;
	public static bool inShipByCar = false;

	public static ConfigEntry<bool> webFixOn = null!;
	public static ConfigEntry<bool> interactFixOn = null!;
	public static ConfigEntry<bool> QEFixOn = null!;
	public static ConfigEntry<bool> salesWeatherRerollFixOn = null!;
	public static ConfigEntry<bool> MechDesyncFixOn = null!;
	public static ConfigEntry<bool> CruiserTeleportFixOn = null!;
	public static ConfigEntry<bool> CruiserMagnetLagFixOn = null!;
	public static ConfigEntry<bool> CruiserMurderAuraFixOn = null!;

	public static ManualLogSource logger = null!;

	public void Awake()
	{
		logger = Logger.CreateLogSource("chboo1.lethalcompany.hqfixes");

		webFixOn = Config.Bind("General.Toggles", "EnableWebFix", true, "Whether to enable the web bug fix");
		interactFixOn = Config.Bind("General.Toggles", "EnableInteractFix", true, "Whether to enable the interact bug fix");
		QEFixOn = Config.Bind("General.Toggles", "EnableQELockFix", true, "Whether to enable the QE lock bug fix");
		salesWeatherRerollFixOn = Config.Bind("General.Toggles", "EnableSalesAndWeatherRerollPatch", true,
			"Whether to disallow sales and weather rerolls.");
		MechDesyncFixOn = Config.Bind("General.Toggles", "EnableMechDesyncFix", true,
			"Whether to enable the Old bird Desync bug fix");
		CruiserTeleportFixOn = Config.Bind("General.Toggles", "EnableCruiserTeleportFix", true,
			"Whether to enable the fix for inconsistency on teleporting into the ship from a magneted cruiser.");
		CruiserMagnetLagFixOn = Config.Bind("General.Toggles", "EnableCruiserMagnetLagFix", true,
			"Whether to enable the fix for lagspikes when magneting cruiser.");
		CruiserMurderAuraFixOn = Config.Bind("General.Toggles", "EnableCruiserMurderAuraFixOn", true,
			"Whether to enable the fix for cruiser instakilling players upon demagnetizing.");

		var harmony = new Harmony("chboo1.lethalcompany.hqfixes");

		FixFolder fixFolder = new HQFixesv49();
		fixFolder.OnBoot();
		fixFolder.PatchFixes(harmony);

		FixFolder fixFolder2 = new HQFixesv50();
		fixFolder2.OnBoot();
		fixFolder2.PatchFixes(harmony);

		FixFolder fixFolder3 = new HQFixesv56();
		fixFolder3.OnBoot();
		fixFolder3.PatchFixes(harmony);

		if (UnityEngine.Random.Range(0, 100) == 0)
		{
			switch (UnityEngine.Random.Range(0, 100))
			{
				case 0:
					logger.LogInfo("HQFixes: Removing Bog Crawler...");
					break;
				case 1:
					logger.LogInfo("HQFixes: Removing Goopy Goblin...");
					break;
				case 2:
					logger.LogInfo("HQFixes: Adding John back into v62...");
					break;
				case 3:
					logger.LogInfo("HQFixes: Retroactively adding Jeff into every version of Lethal Company...");
					break;
				case 4:
					logger.LogInfo("HQFixes: Leaking Zeekerss' private beta code...");
					break;
				case 5:
					logger.LogInfo($"HQFixes: {UnityEngine.Random.Range(1, 256)}.{UnityEngine.Random.Range(0, 256)}.{UnityEngine.Random.Range(0, 256)}.{UnityEngine.Random.Range(0, 256)}");
					break;
				case 6:
					Logger.LogInfo("HQFixes: Hacking into your computer and removing every occurence of the letter F in your hard drive...");
					break;
				default:
					logger.LogInfo("HQFixes: I shat my pants");
					break;
			}
		}

		Logger.LogInfo($"HQ Fixes: Web Bug Fix is {(webFixOn.Value ? "On" : "Off")}!");
		Logger.LogInfo($"HQ Fixes: Interact Bug Fix is {(interactFixOn.Value ? "On" : "Off")}!");
		Logger.LogInfo($"HQ Fixes: QE Lock Fix is {(QEFixOn.Value ? "On" : "Off")}!");
		Logger.LogInfo($"HQ Fixes: Old Bird Desync Fix is {(MechDesyncFixOn.Value ? "On" : "Off")}!");
		Logger.LogInfo($"HQ Fixes: Cruiser Teleport Fix is {(CruiserTeleportFixOn.Value ? "On" : "Off")}!");
		Logger.LogInfo($"HQ Fixes: Cruiser Magnet Lag Fix is {(CruiserMagnetLagFixOn.Value ? "On" : "Off")}!");
		Logger.LogInfo("HQ Fixes is loaded!");
	}
}