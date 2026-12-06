using BepInEx;
using CharmCore.Api;
using CharmGoldTooth.Domain;
using UnityEngine;

namespace CharmGoldTooth
{
	[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
	[BepInDependency("com.osmar.Pockets", BepInDependency.DependencyFlags.HardDependency)]
	[BepInDependency("com.osmar.CharmCore", BepInDependency.DependencyFlags.HardDependency)]
	public class CharmGoldToothPlugin : BaseUnityPlugin
	{
		public const string PluginGuid = "com.osmar.CharmGoldTooth";
		public const string PluginName = "CharmGoldTooth";
		public const string PluginVersion = "1.0.0";

		internal static new BepInEx.Logging.ManualLogSource Logger { get; private set; } = null!;

		private void Awake()
		{
			Logger = base.Logger;

			// Prevent the plugin from being deleted
			this.gameObject.transform.parent = null;
			this.gameObject.hideFlags = HideFlags.HideAndDontSave;

			// Registering binds Enabled, WearPercent, HealPerHundredDollars, MonsterBiteHealth and the Debug section (DebugMode) in this mod config file.
			GoldToothCharm charm = new GoldToothCharm();
			CharmsApi.Register(charm, Config);

			this.gameObject.AddComponent<GoldenBite>().Charm = charm;

			Logger.LogInfo($"{PluginName} {PluginVersion} loaded!");
		}
	}
}
