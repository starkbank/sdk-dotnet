using Xunit;
using System;
using StarkBank;
using StarkCore.Utils;
using System.Reflection;


namespace StarkBankTests
{
    public class FixedInvestmentPositionTest
    {
        public readonly User user = TestUser.SetDefaultProject();

        private static void AssertPosition(FixedInvestmentPosition position)
        {
            Assert.NotNull(position);
            Assert.Equal(7, position.ToJson().Count);
            TestUtils.Log(position);
        }

        [Fact]
        public void Position()
        {
            FixedInvestmentPosition position = null;
            FixedInvestmentFixture.RetryRead(() =>
            {
                position = FixedInvestment.Position(after: DateTime.UtcNow.Date.AddDays(-30), before: DateTime.UtcNow.Date);
            });
            AssertPosition(position);
        }

        [Fact]
        public void PositionOneYear()
        {
            FixedInvestmentPosition position = null;
            FixedInvestmentFixture.RetryRead(() =>
            {
                position = FixedInvestment.Position(after: DateTime.UtcNow.Date.AddYears(-1), before: DateTime.UtcNow.Date);
            });
            AssertPosition(position);
        }
    }

    // no sandbox user: parses a response body locally
    public class FixedInvestmentPositionParseTest
    {
        private static FixedInvestmentPosition Parse(string body)
        {
            // ResourceMaker is internal so that it stays out of the public API, so the test reaches it through reflection
            MethodInfo resourceMaker = typeof(FixedInvestmentPosition).GetMethod(
                "ResourceMaker",
                BindingFlags.NonPublic | BindingFlags.Static
            );
            return resourceMaker.Invoke(null, new object[] { Json.Decode(body)["response"] }) as FixedInvestmentPosition;
        }

        [Fact]
        public void ParsesResponseWithSevenAmounts()
        {
            string body = "{\"response\": {\"initialNominalAmount\": 161265163, \"depositedAmount\": 1900000, "
                + "\"withdrawnAmount\": 417054, \"yieldAmount\": 81894, \"finalNominalAmount\": 162829295, "
                + "\"irPreview\": 1256365, \"regressiveAndFeePreview\": 3824}}";

            FixedInvestmentPosition position = Parse(body);

            Assert.Equal(161265163, position.InitialNominalAmount);
            Assert.Equal(1900000, position.DepositedAmount);
            Assert.Equal(417054, position.WithdrawnAmount);
            Assert.Equal(81894, position.YieldAmount);
            Assert.Equal(162829295, position.FinalNominalAmount);
            Assert.Equal(1256365, position.IrPreview);
            Assert.Equal(3824, position.RegressiveAndFeePreview);
        }

        [Fact]
        public void ParsesResponseWithMissingAmountAsNull()
        {
            string body = "{\"response\": {\"initialNominalAmount\": 0, \"depositedAmount\": null}}";

            FixedInvestmentPosition position = Parse(body);

            Assert.Equal(0, position.InitialNominalAmount);
            Assert.Null(position.DepositedAmount);
            Assert.Null(position.IrPreview);
        }
    }
}
