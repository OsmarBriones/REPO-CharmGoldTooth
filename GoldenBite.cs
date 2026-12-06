using CharmGoldTooth.Domain;
using UnityEngine;

namespace CharmGoldTooth
{
	/// <summary>
	/// Golden Bite, owner side. While the Gold Tooth is pocketed, pressing E (Interact) while holding a valuable or a small monster
	/// heals the local player (health is owned by each player's own machine) and asks the host to take the same amount away from
	/// a valuable; a monster is eaten whole by the host, which heals the player with the monster's health.
	/// </summary>
	internal sealed class GoldenBite : MonoBehaviour
	{
		/// <summary>How long a bitten object is remembered, in seconds: its new value or health takes a moment to arrive, and a second press before then would heal from the old number.</summary>
		private const float RememberSeconds = 0.5f;

		internal GoldToothCharm Charm { get; set; } = null!;

		private void Update()
		{
			if (Charm == null || !Charm.IsActive)
			{
				return;
			}

			if (!SemiFunc.InputDown(InputKey.Interact))
			{
				return;
			}

			Charm.Recent.Prune(Time.time);
			TryEat();
		}

		private void TryEat()
		{
			PhysGrabber? grabber = PhysGrabber.instance;
			if (grabber == null || !grabber.grabbed || grabber.grabbedPhysGrabObject == null)
			{
				Charm.LogDebug("E pressed: not holding anything");
				return;
			}

			PlayerAvatar? avatar = PlayerAvatar.instance;
			PlayerHealth? health = avatar != null ? avatar.playerHealth : null;
			if (avatar == null || health == null || avatar.deadSet || avatar.isDisabled)
			{
				Charm.LogDebug("E pressed: the player is dead or disabled");
				return;
			}

			PhysGrabObject physGrabObject = grabber.grabbedPhysGrabObject;
			int viewId = physGrabObject.photonView != null ? physGrabObject.photonView.ViewID : 0;
			int key = ValuableKey.Of(SemiFunc.IsMultiplayer(), viewId, physGrabObject.gameObject.GetInstanceID());
			if (Charm.Recent.Contains(key, Time.time))
			{
				if (Charm.DebugMode) { Charm.LogDebug($"E pressed: {physGrabObject.name} (key {key}) was just bitten; ignored"); }
				return;
			}

			int missing = health.maxHealth - health.health;
			int amount;
			bool monster = false;
			bool head = false;
			ValuableObject? valuable = physGrabObject.GetComponent<ValuableObject>();
			if (valuable != null)
			{
				amount = BiteHealing.HealAmount(valuable.dollarValueCurrent, Charm.HealPerHundredDollars.Value, missing);
				if (Charm.DebugMode) { Charm.LogDebug($"E pressed on {valuable.name} (key {key}): value {valuable.dollarValueCurrent:0}, heal {amount}, health {health.health}/{health.maxHealth}"); }
			}
			else if (BombHeads.EdibleHead(physGrabObject) != null)
			{
				// A bomb thrower's head has no health or value: it heals a fixed amount and its explosion is cancelled.
				head = true;
				amount = BiteHealing.HeadHeal(missing);
				if (Charm.DebugMode) { Charm.LogDebug($"E pressed on the bomb head {physGrabObject.name} (key {key}): heal {amount}, health {health.health}/{health.maxHealth}"); }
			}
			else if (SmallMonsters.IsEdible(physGrabObject))
			{
				// Eaten whole: the host heals as much health as the monster had (only the host knows it), so here only "is anything missing" matters.
				monster = true;
				amount = missing > 0 ? 1 : 0;
				if (Charm.DebugMode) { Charm.LogDebug($"E pressed on the monster {physGrabObject.name} (key {key}), health {health.health}/{health.maxHealth}"); }
			}
			else
			{
				if (Charm.DebugMode) { Charm.LogDebug($"E pressed: {physGrabObject.name} is neither a valuable, a bomb head nor a small monster"); }
				return;
			}

			if (amount < 1)
			{
				Charm.LogDebug("Bite refused: nothing to heal, or health is full");
				return;
			}

			Charm.Recent.TryAdd(key, Time.time, RememberSeconds);
			if (!Charm.TryUse())
			{
				Charm.Recent.Remove(key);
				Charm.LogDebug("Bite refused: the charm is not ready");
				return;
			}

			if (monster)
			{
				if (Charm.DebugMode) { Charm.LogDebug($"Golden Bite: asking the host to eat the monster with key {key}"); }
				Charm.SendToHost(GoldToothCharm.EatAction, key, 0);
				return;
			}

			health.Heal(amount, true);
			if (Charm.DebugMode) { Charm.LogDebug($"Golden Bite: healed {amount} (health now {health.health}/{health.maxHealth}); asking the host to take it from key {key}"); }
			Charm.SendToHost(GoldToothCharm.EatAction, key, amount);
		}
	}
}
