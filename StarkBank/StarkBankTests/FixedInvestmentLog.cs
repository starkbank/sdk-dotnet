using Xunit;
using StarkBank;
using System.Linq;
using System.Reflection;
using StarkCore.Error;
using StarkCore.Utils;
using System.Collections.Generic;


namespace StarkBankTests
{
    public class FixedInvestmentLogTest
    {
        public readonly User user = TestUser.SetDefaultProject();

        [Fact]
        public void QueryByInvestmentIds()
        {
            FixedInvestmentFixture.RetryRead(() =>
            {
                // the ids come from Page so that a failed request raises right here instead of inside a lazy enumerator
                (List<FixedInvestment.Log> sample, string cursor) = FixedInvestment.Log.Page(limit: 10);
                List<string> investmentIds = sample.Where(log => log.Investment != null).Select(log => log.Investment.ID).Distinct().ToList();
                Assert.True(investmentIds.Count > 0);

                List<FixedInvestment.Log> logs = FixedInvestment.Log.Query(limit: 50, investmentIds: investmentIds).ToList();

                Assert.True(logs.Count > 0);
                foreach (FixedInvestment.Log log in logs)
                {
                    TestUtils.Log(log);
                    Assert.NotNull(log.Investment);
                    Assert.Contains(log.Investment.ID, investmentIds);
                    Assert.NotNull(log.Created);
                }
            });
        }

        [Fact]
        public void WithdrawnAmounts()
        {
            FixedInvestmentFixture.RetryRead(() =>
            {
                (List<FixedInvestment.Log> page, string cursor) = FixedInvestment.Log.Page(limit: 100);
                FixedInvestment.Log withdrawn = page.FirstOrDefault(log => log.Type == "withdrawn");
                if (withdrawn == null)
                {
                    // xUnit 2.4 cannot skip at runtime; an account that never withdrew has nothing to check
                    return;
                }

                long taxes = withdrawn.Taxes == null ? 0 : withdrawn.Taxes.Sum(tax => System.Convert.ToInt64(tax["amount"]));
                Assert.NotNull(withdrawn.TransactionId);
                Assert.Equal(withdrawn.WithdrawnInvestedAmount + withdrawn.YieldAmount - taxes, withdrawn.TransactionAmount);
            });
        }

        [Fact]
        public void Page()
        {
            FixedInvestmentFixture.RetryRead(() =>
            {
                List<string> ids = new List<string>();
                List<FixedInvestment.Log> page;
                string cursor = null;
                for (int i = 0; i < 2; i++)
                {
                    (page, cursor) = FixedInvestment.Log.Page(limit: 2, cursor: cursor);
                    foreach (FixedInvestment.Log log in page)
                    {
                        Assert.DoesNotContain(log.ID, ids);
                        ids.Add(log.ID);
                    }
                    if (cursor == null)
                    {
                        break;
                    }
                }
                Assert.True(ids.Count > 0);
            });
        }

        [Fact]
        public void Get()
        {
            FixedInvestmentFixture.RetryRead(() =>
            {
                // the sample comes from Page so that a failed request raises right here instead of inside a lazy
                // enumerator, and the loop must run at least once so that the test cannot pass empty
                (List<FixedInvestment.Log> page, string cursor) = FixedInvestment.Log.Page(limit: 1);
                int count = 0;
                foreach (FixedInvestment.Log listed in page)
                {
                    FixedInvestment.Log log = FixedInvestment.Log.Get(listed.ID);
                    Assert.Equal(listed.ID, log.ID);
                    Assert.NotNull(log.Investment);
                    count += 1;
                }
                Assert.True(count > 0);
            });
        }

        [Fact]
        public void GetInvalidId()
        {
            FixedInvestmentFixture.RetryRead(() =>
            {
                // a try/catch instead of Assert.Throws keeps a connect timeout as the original exception, which RetryRead can retry
                try
                {
                    FixedInvestment.Log.Get("123");
                }
                catch (InputErrors)
                {
                    return;
                }
                Assert.True(false, "expected InputErrors");
            });
        }
    }

    // no sandbox user: parses a log body locally
    public class FixedInvestmentLogParseTest
    {
        [Theory]
        [InlineData("{\"id\": \"5656565656565656\", \"type\": \"created\", \"investment\": null}")]
        [InlineData("{\"id\": \"5656565656565656\", \"type\": \"created\"}")]
        public void ParsesLogWithoutInvestment(string body)
        {
            // ResourceMaker is internal so that it stays out of the public API, so the test reaches it through reflection
            MethodInfo resourceMaker = typeof(FixedInvestment.Log).GetMethod(
                "ResourceMaker",
                BindingFlags.NonPublic | BindingFlags.Static
            );

            FixedInvestment.Log log = resourceMaker.Invoke(null, new object[] { Json.Decode(body) }) as FixedInvestment.Log;

            Assert.Equal("5656565656565656", log.ID);
            Assert.Equal("created", log.Type);
            Assert.Null(log.Investment);
        }
    }
}
