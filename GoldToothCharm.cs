using System.Collections.Generic;
using CharmCore.Api;
using CharmGoldTooth.Domain;
using Photon.Pun;

namespace CharmGoldTooth
{
	/// <summary>
	/// Golden Bite: press E on a held valuable or small monster to eat it and heal. The owner heals on their own machine; the host
	/// takes the eaten value (or monster health) after validating the request (see <see cref="OnHostRequest"/>).
	/// </summary>
	internal sealed class GoldToothCharm : Charm
	{
		internal const string PrefabName = "Valuable Museum GoldTooth";

		/// <summary>The host request that asks for a food valuable to be consumed. Argument 0 is the valuable's key (int).</summary>
		internal const string EatAction = "eat";

		/// <summary>Damage a bite deals to a monster it eats: far more than any monster has, so its damage resistance cannot save it.</summary>
		private const int KillDamage = 1000000;

		internal GoldToothCharm()
			: base("GoldTooth", "Gold Tooth - Golden Bite", defaultWearPercent: 10f, defaultCooldownSeconds: null, PrefabName)
		{
			HealPerHundredDollars = AddSetting("HealPerHundredDollars", 20f, 0f, 100f, "Health points one bite heals for every $100 of the valuable's current value (rounded to a whole number, at least 1). The valuable loses the same amount of value, so a bite only takes what it heals. 0 means eating heals nothing, so the bite is refused.");
		}

		public override string? Description => GoldenBiteText.Describe(HealPerHundredDollars.Value);

		/// <summary>Health points healed per $100 of a valuable's current value (0 to 100).</summary>
		internal CharmSetting HealPerHundredDollars { get; }

		/// <summary>Valuables the local player has just eaten (short-lived), so a second E press cannot heal twice.</summary>
		internal RecentKeys Recent { get; } = new RecentKeys();

		protected override void OnDeactivated()
		{
			Recent.Clear();
		}

		protected override void OnLevelEnded()
		{
			Recent.Clear();
		}

		/// <summary>
		/// Host only: checks the sender really holds a valuable (not in a pocket) or a small monster, then takes the eaten
		/// value from the valuable, or eats the monster whole and heals the sender with its health. For a valuable the owner sends the health it healed.
		/// </summary>
		protected override void OnHostRequest(PlayerAvatar sender, string action, object[] args)
		{
			if (action != EatAction)
			{
				LogDebug($"Host: ignoring unknown request '{action}'");
				return;
			}

			if (args == null || args.Length < 2 || !(args[0] is int key) || !(args[1] is int healed) || !ValuableKey.IsUsable(SemiFunc.IsMultiplayer(), key))
			{
				LogDebug("Host: eat request without a usable key and heal amount; ignored");
				return;
			}

			PhysGrabObject? physGrabObject = Resolve(sender, key);
			if (physGrabObject == null)
			{
				LogDebug($"Host: eat request for key {key}: nothing found (already gone?); ignored");
				return;
			}

			if (!IsHeldBy(physGrabObject, sender))
			{
				LogDebug($"Host: refused {physGrabObject.name} (key {key}): the sender is not holding it");
				return;
			}

			healed = UnityEngine.Mathf.Clamp(healed, 0, BiteHealing.MaxHeal);
			ValuableObject? valuable = physGrabObject.GetComponent<ValuableObject>();
			if (valuable != null)
			{
				EatValuable(physGrabObject, valuable, key, healed);
				return;
			}

			EnemyBombThrowerHead? head = BombHeads.EdibleHead(physGrabObject);
			if (head != null)
			{
				// The sender lets go first (the vanilla way for the host to make a player release), then the head is switched off
				// before it can explode; the thrower grows a new one later. The owner heals itself with a fixed amount.
				PhysGrabber? grabber = sender.physGrabber;
				if (grabber != null)
				{
					grabber.OverrideGrabRelease(-1);
				}

				head.UpdateState(EnemyBombThrowerHead.State.Disabled);
				LogDebug($"Host: {physGrabObject.name} (key {key}) eaten, its explosion is cancelled");
				return;
			}

			EnemyHealth? monster = SmallMonsters.HealthOf(physGrabObject);
			if (monster != null)
			{
				EatMonster(sender, physGrabObject, monster);
				return;
			}

			LogDebug($"Host: refused {physGrabObject.name} (key {key}): neither a valuable, a bomb head nor a small monster");
		}

		/// <summary>
		/// Eats a small monster whole: it is killed with the game's own damage routine and the sender is healed with the health it had.
		/// Only the host knows a monster's current health, so the host heals the sender (<c>HealOther</c> reaches the owner's machine).
		/// </summary>
		private void EatMonster(PlayerAvatar sender, PhysGrabObject physGrabObject, EnemyHealth monster)
		{
			int health = UnityEngine.Mathf.Clamp(monster.healthCurrent, 0, BiteHealing.MaxHeal);
			if (health <= 0 || sender.playerHealth == null)
			{
				LogDebug($"Host: {physGrabObject.name} has no health to give; ignored");
				return;
			}

			monster.Hurt(KillDamage, UnityEngine.Vector3.zero);
			if (monster.healthCurrent > 0)
			{
				LogDebug($"Host: {physGrabObject.name} resisted and was not eaten");
				return;
			}

			LogDebug($"Host: {physGrabObject.name} eaten whole, healing the sender {health}");
			sender.playerHealth.HealOther(health, true);
		}

		private void EatValuable(PhysGrabObject physGrabObject, ValuableObject valuable, int key, int healed)
		{
			if (physGrabObject.dead || CharmsApi.CarrierOf(valuable) != null)
			{
				LogDebug($"Host: refused {valuable.name} (key {key}): it is gone or in a pocket");
				return;
			}

			PhysGrabObjectImpactDetector? detector = physGrabObject.impactDetector;
			float eaten = BiteHealing.ValueEaten(healed, HealPerHundredDollars.Value, valuable.dollarValueCurrent);
			if (detector == null || eaten <= 0f)
			{
				LogDebug($"Host: nothing to take from {valuable.name} (key {key})");
				return;
			}

			LogDebug($"Host: {valuable.name} (key {key}) loses {eaten:0} of {valuable.dollarValueCurrent:0}");

			// The game's own break routine: the value drops on every machine, the floating loss number shows,
			// and under 15% of its original value the valuable is destroyed (a fully eaten one is gone).
			detector.Break(eaten, physGrabObject.transform.position, detector.breakLevelLight, true);
		}

		private static bool IsHeldBy(PhysGrabObject physGrabObject, PlayerAvatar sender)
		{
			List<PhysGrabber> grabbing = physGrabObject.playerGrabbing;
			for (int i = 0; i < grabbing.Count; i++)
			{
				PhysGrabber grabber = grabbing[i];
				if (grabber != null && grabber.playerAvatar == sender)
				{
					return true;
				}
			}

			return false;
		}

		/// <summary>Finds the valuable behind a key with no scene search and no static reference. Alone the key is an instance id and only the sender's held valuable can be meant.</summary>
		private static PhysGrabObject? Resolve(PlayerAvatar sender, int key)
		{
			if (SemiFunc.IsMultiplayer())
			{
				PhotonView? view = PhotonView.Find(key);
				return view != null ? view.GetComponent<PhysGrabObject>() : null;
			}

			PhysGrabber? holder = sender.physGrabber;
			PhysGrabObject? held = holder != null && holder.grabbed ? holder.grabbedPhysGrabObject : null;
			return held != null && held.gameObject.GetInstanceID() == key ? held : null;
		}
	}
}
