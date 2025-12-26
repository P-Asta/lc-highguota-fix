using System.Collections.Generic;
using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;

namespace HQFixes;

public class HQFixesv56 : FixFolder
{
	public static List<VehicleController> cars = null!;
	public static bool carsCleared = false;
	public static int currentCarCount = -1;
	public static float timeSinceRefreshCruiser = 0f;
	public static float timeSinceDemagnet = 0f;
	public static VehicleController? lastCarMagneted = null;

	public override void OnBoot()
	{
		cars = new List<VehicleController>();
		new Fix(typeof(ElevatorAnimationEvents), "ElevatorFullyRunning", HQFixes.CruiserTeleportFixOn.Value, this);
		new Fix(typeof(StartOfRound), "Update", HQFixes.CruiserMagnetLagFixOn.Value, this);
		new Fix(typeof(VehicleController), "LateUpdate",
			HQFixes.CruiserMagnetLagFixOn.Value || HQFixes.CruiserMurderAuraFixOn.Value, this);
		new Fix(typeof(VehicleController), "CollectItemsInTruck", HQFixes.CruiserMagnetLagFixOn.Value, this);
		new Fix(typeof(GrabbableObject), "Update", HQFixes.CruiserMagnetLagFixOn.Value, this);
		new Fix(typeof(VehicleController), "OnTriggerEnter", HQFixes.CruiserMurderAuraFixOn.Value, this);
		new Fix(typeof(StartOfRound), "SetMagnetOn", HQFixes.CruiserMurderAuraFixOn.Value, this);
		new Fix(typeof(VehicleCollisionTrigger), "OnTriggerEnter", HQFixes.CruiserMurderAuraFixOn.Value, this);
	}

	public static bool VehicleCollisionTrigger_OnTriggerEnter_Prefix(VehicleCollisionTrigger __instance, Collider other)
	{
		if (other.gameObject.CompareTag("Player"))
		{
			var pc = other.gameObject.GetComponent<PlayerControllerB>();
			if ((Object)(object)pc == (Object)null) return false;

			if ((Object)(object)pc == (Object)(object)__instance.mainScript.currentDriver ||
			    (Object)(object)pc == (Object)(object)__instance.mainScript.currentPassenger)
			{
				return false;
			}
		}
		return true;
	}

	public static void StartOfRound_Update_Postfix()
	{
		if (Time.realtimeSinceStartup - timeSinceRefreshCruiser < 1f) return;

		timeSinceRefreshCruiser = Time.realtimeSinceStartup;
		carsCleared = true;
		currentCarCount = cars.Count;
		cars.Clear();
	}

	public static void VehicleController_LateUpdate_Postfix(VehicleController __instance)
	{
		if (HQFixes.CruiserMagnetLagFixOn.Value)
		{
			if (!cars.Contains(__instance)) cars.Add(__instance);
			if (cars.Count >= currentCarCount) carsCleared = false;
		}

		if (HQFixes.CruiserMurderAuraFixOn.Value && __instance.magnetedToShip)
		{
			lastCarMagneted = __instance;
		}
	}

	public static void StartOfRound_SetMagnetOn_Prefix(bool on)
	{
		if (!on) timeSinceDemagnet = Time.realtimeSinceStartup;
	}

	public static bool VehicleController_OnTriggerEnter_Prefix(VehicleController __instance)
	{
		// Note: this matches the decompiled logic (absolute timestamp comparison, not delta).
		return lastCarMagneted == null || __instance != lastCarMagneted || timeSinceDemagnet > 0.2f;
	}

	public static void GrabbableObject_Update_Postfix(GrabbableObject __instance)
	{
		if (carsCleared ||
		    (Object)(object)__instance == (Object)null ||
		    (Object)(object)GameNetworkManager.Instance.localPlayerController == (Object)null ||
		    cars == null)
		{
			return;
		}

		foreach (var car in cars)
		{
			if ((Object)(object)car == (Object)null) continue;

			if ((Object)(object)__instance.transform.parent == (Object)(object)car.transform)
			{
				if (car.magnetedToShip != __instance.isInShipRoom && !__instance.isHeld && !__instance.isHeldByEnemy)
				{
					GameNetworkManager.Instance.localPlayerController.SetItemInElevator(car.magnetedToShip,
						car.magnetedToShip, __instance);
				}
				break;
			}
		}
	}

	public static bool VehicleController_CollectItemsInTruck_Prefix()
	{
		return false;
	}

	public static void ElevatorAnimationEvents_ElevatorFullyRunning_Prefix()
	{
		if (!HQFixes.CruiserTeleportFixOn.Value ||
		    (Object)(object)GameNetworkManager.Instance == (Object)null ||
		    (Object)(object)GameNetworkManager.Instance.localPlayerController == (Object)null)
		{
			return;
		}

		var car = Object.FindObjectOfType<VehicleController>();
		if ((Object)(object)car == (Object)null) return;

		if (((Object)(object)GameNetworkManager.Instance.localPlayerController.transform.parent !=
		     (Object)null &&
		     (Object)(object)GameNetworkManager.Instance.localPlayerController.transform.parent ==
		     (Object)(object)car.transform) ||
		    ((Object)(object)car.currentPassenger != (Object)null &&
		     (Object)(object)car.currentPassenger == (Object)(object)GameNetworkManager.Instance.localPlayerController) ||
		    ((Object)(object)car.currentDriver != (Object)null &&
		     (Object)(object)car.currentDriver == (Object)(object)GameNetworkManager.Instance.localPlayerController))
		{
			HQFixes.logger.LogInfo("Player is in cruiser!");

			if (!GameNetworkManager.Instance.localPlayerController.isInElevator && car.magnetedToShip)
			{
				HQFixes.inShipByCar = true;
				GameNetworkManager.Instance.localPlayerController.isInElevator = true;
			}
		}

		HQFixes.logger.LogInfo($"Ship is leaving! Is in ship from car? {(HQFixes.inShipByCar ? "Yes" : "No")}");
	}

	public static void ElevatorAnimationEvents_ElevatorFullyRunning_Postfix()
	{
		if ((Object)(object)GameNetworkManager.Instance == (Object)null ||
		    (Object)(object)GameNetworkManager.Instance.localPlayerController == (Object)null)
		{
			return;
		}

		if (HQFixes.inShipByCar)
		{
			GameNetworkManager.Instance.localPlayerController.isInElevator = false;
		}

		HQFixes.inShipByCar = false;
	}
}


