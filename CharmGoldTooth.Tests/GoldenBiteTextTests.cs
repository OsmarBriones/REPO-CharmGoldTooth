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
				"Press [interact] while holding food to eat it: heals 10 HP per $100.",
				GoldenBiteText.Describe(10f));
		}

		[TestMethod]
		public void Describe_ShowsNothingWhenThePowerIsOff()
		{
			Assert.IsNull(GoldenBiteText.Describe(0f));
		}
	}
}
