using System.Globalization;

namespace CharmGoldTooth.Domain
{
	/// <summary>The sentence the player reads while holding the valuable, built from the settings in force.</summary>
	internal static class GoldenBiteText
	{
		internal static string? Describe(float healPerHundredDollars)
		{
			return healPerHundredDollars <= 0f
				? null
				: $"Hold a valuable or a small monster and press [interact] to eat it. You heal {Number(healPerHundredDollars)} HP for every $100 of a valuable's value you eat; a monster loses the health you gain.";
		}

		private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
	}
}
