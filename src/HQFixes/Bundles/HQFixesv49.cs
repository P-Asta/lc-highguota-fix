using System.Collections.Generic;
using GameNetcodeStuff;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace HQFixes;

public class HQFixesv49 : FixFolder
{
	public static int randomSeed;

	public override void OnBoot()
	{
		new Fix(typeof(SandSpiderAI), "RemoveWeb", HQFixes.webFixOn.Value, this);
		new Fix(typeof(GrabbableObject), "PocketItem", HQFixes.QEFixOn.Value, this);
		new Fix(typeof(EntranceTeleport), "TeleportPlayer", HQFixes.webFixOn.Value, this,
			null, AccessTools.Method(typeof(HQFixesv49), "ResetHinderedPrefix"));
		new Fix(typeof(PlayerControllerB), "TeleportPlayer", HQFixes.webFixOn.Value, this,
			null, AccessTools.Method(typeof(HQFixesv49), "ResetHinderedPrefix"));
		new Fix(typeof(PlayerControllerB), "Update", HQFixes.webFixOn.Value || HQFixes.interactFixOn.Value, this);
		new Fix(typeof(StartOfRound), "OpenShipDoors", true, this);
		new Fix(typeof(PlayerControllerB), "DiscardHeldObject", HQFixes.interactFixOn.Value, this);
		new Fix(typeof(StartOfRound), "ResetShip", HQFixes.salesWeatherRerollFixOn.Value, this);
		new Fix(typeof(StartOfRound), "StartGame", HQFixes.salesWeatherRerollFixOn.Value, this);
	}

	public static void StartOfRound_ResetShip_Postfix(ref StartOfRound __instance)
	{
		if (((NetworkBehaviour)__instance).IsServer)
		{
			__instance.randomMapSeed = 0;
		}
	}

	public static void StartOfRound_StartGame_Prefix(ref StartOfRound __instance)
	{
		randomSeed = __instance.randomMapSeed;
	}

	public static void StartOfRound_StartGame_Postfix(ref StartOfRound __instance)
	{
		if (!__instance.currentLevel.spawnEnemiesAndScrap && ((NetworkBehaviour)__instance).IsServer)
		{
			__instance.randomMapSeed = randomSeed;
		}
	}

	public static void GrabbableObject_PocketItem_Prefix(ref PlayerControllerB ___playerHeldBy)
	{
		if (!((Object)(object)___playerHeldBy == (Object)null))
		{
			___playerHeldBy.equippedUsableItemQE = false;
		}
	}

	public static void StartOfRound_OpenShipDoors_Prefix(StartOfRound __instance)
	{
		HQFixes.logger.LogInfo($"HQFixes: Random Map Seed is {__instance.randomMapSeed}");
	}

	public static void SandSpiderAI_RemoveWeb_Postfix(int trapID, List<SandSpiderWebTrap> ___webTraps)
	{
		if (!((Object)(object)StartOfRound.Instance == (Object)null) &&
		    !((Object)(object)StartOfRound.Instance.localPlayerController == (Object)null) &&
		    (Object)(object)___webTraps[trapID] != (Object)null &&
		    (Object)(object)___webTraps[trapID].currentTrappedPlayer == (Object)(object)StartOfRound.Instance.localPlayerController)
		{
			var currentTrappedPlayer = ___webTraps[trapID].currentTrappedPlayer;
			currentTrappedPlayer.hinderedMultiplier *= 0.8f;
		}
	}

	public static void ResetHinderedPrefix()
	{
		if (!((Object)(object)StartOfRound.Instance == (Object)null) &&
		    !((Object)(object)StartOfRound.Instance.localPlayerController == (Object)null))
		{
			StartOfRound.Instance.localPlayerController.hinderedMultiplier = 1f;
			StartOfRound.Instance.localPlayerController.isMovementHindered = 0;
		}
	}

	public static bool PlayerControllerB_DiscardHeldObject_Prefix(PlayerControllerB __instance)
	{
		if (!((NetworkBehaviour)__instance).IsOwner) return true;
		if ((Object)(object)__instance.currentlyHeldObjectServer == (Object)null) return false;
		return true;
	}

	public static void PlayerControllerB_Update_Postfix(ref PlayerControllerB __instance)
	{
		if ((Object)(object)StartOfRound.Instance == (Object)null ||
		    (Object)(object)StartOfRound.Instance.localPlayerController == (Object)null ||
		    (Object)(object)__instance != (Object)(object)StartOfRound.Instance.localPlayerController)
		{
			return;
		}

		if (HQFixes.webFixOn.Value)
		{
			__instance.hinderedMultiplier = Mathf.Max(1f, __instance.hinderedMultiplier);

			if (HQFixes.timeSinceSpiderCheck < 0f || Time.realtimeSinceStartup - HQFixes.timeSinceSpiderCheck > 1f)
			{
				HQFixes.timeSinceSpiderCheck = Time.realtimeSinceStartup;

				var webs = Object.FindObjectsOfType<SandSpiderWebTrap>();
				var closestSqrDist = -1f;

				foreach (var web in webs)
				{
					var sqrDist = Vector3.SqrMagnitude(web.transform.position - __instance.transform.position);

					if (closestSqrDist > sqrDist || closestSqrDist < 0f)
					{
						closestSqrDist = sqrDist;
						if (sqrDist < 25f) break;
					}

					if (sqrDist > 25f && (bool)AccessTools.Field(typeof(SandSpiderWebTrap), "hinderingLocalPlayer").GetValue(web))
					{
						AccessTools.Method(typeof(SandSpiderWebTrap), "PlayerLeaveWeb").Invoke(web, new object[] { __instance });
					}
				}

				if (closestSqrDist > 25f && __instance.isInsideFactory)
				{
					__instance.isMovementHindered = 0;
					__instance.hinderedMultiplier = 1f;
				}
			}
		}

		if (!HQFixes.interactFixOn.Value) return;

		if (__instance.isGrabbingObjectAnimation)
		{
			if (HQFixes.timeSinceGrabbing < 0f)
			{
				HQFixes.timeSinceGrabbing = Time.realtimeSinceStartup;
			}
			else if (Time.realtimeSinceStartup - HQFixes.timeSinceGrabbing > 1f)
			{
				__instance.isGrabbingObjectAnimation = false;
				HQFixes.timeSinceGrabbing = -1f;
			}
		}
		else
		{
			HQFixes.timeSinceGrabbing = -1f;
		}
	}
}


