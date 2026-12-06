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
				"Eat valuables (20 HP per $100) or small monsters (all their health) with [interact].",
				GoldenBiteText.Describe(20f));
		}

		[TestMethod]
		public void Describe_ShowsNothingWhenThePowerIsOff()
		{
			Assert.IsNull(GoldenBiteText.Describe(0f));
		}
	}
}
