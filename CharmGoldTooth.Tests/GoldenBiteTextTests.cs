using CharmGoldTooth.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmGoldTooth.Tests
{
	[TestClass]
	public class GoldenBiteTextTests
	{
		[TestMethod]
		public void Describe_UsesTheSettingsInForce1()
		{
			Assert.AreEqual(
				"Hold a valuable or a small monster and press [interact] to eat it. A valuable heals 20 HP for every $100 of its value you eat; a monster is eaten whole and heals as much as it had.",
				GoldenBiteText.Describe(20f));
		}

		[TestMethod]
		public void Describe_ShowsNothingWhenThePowerIsOff()
		{
			Assert.IsNull(GoldenBiteText.Describe(0f));
		}
	}
}
