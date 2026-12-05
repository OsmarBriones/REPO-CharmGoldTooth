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
				"Hold a food valuable and press [interact] to eat it. You heal 10 HP for every $100 it is worth.",
				GoldenBiteText.Describe(10f));
		}

		[TestMethod]
		public void Describe_ShowsNothingWhenThePowerIsOff()
		{
			Assert.IsNull(GoldenBiteText.Describe(0f));
		}
	}
}
