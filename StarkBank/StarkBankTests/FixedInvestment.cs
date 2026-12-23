using Xunit;
using System;
using StarkBank;
using System.Linq;
using StarkCore.Error;
using System.Collections.Generic;


namespace StarkBankTests
{
    public class FixedInvestmentTest
    {
        public readonly User user = TestUser.SetDefaultProject();

        private static FixedInvestment NewInvestment(long amount)
        {
            return new FixedInvestment(amount: amount, type: "deposit", tags: new List<string> { "dotnet-sdk", "test" });
        }

        [Fact]
        public void Create()
        {
            List<FixedInvestment> investments = FixedInvestment.Create(new List<FixedInvestment> { NewInvestment(100000) });

            try
            {
                Assert.Single(investments);
                foreach (FixedInvestment investment in investments)
                {
                    TestUtils.Log(investment);
                    Assert.NotNull(investment.ID);
                    Assert.Equal(100000, investment.NominalAmount);
                    Assert.Contains(investment.Status, new List<string> { "processing", "active" });
                    Assert.NotNull(investment.Due);
                    Assert.NotNull(investment.StartDate);
                    Assert.Equal(TimeSpan.Zero, investment.StartDate.Value.TimeOfDay);
                    Assert.NotNull(investment.Created);
                }
            }
            finally
            {
                FixedInvestmentFixture.WithdrawAll(investments.Select(investment => investment.ID).ToList());
            }
        }

        [Fact]
        public void CreateBelowMinimum()
        {
            Assert.Throws<InputErrors>(() => FixedInvestment.Create(new List<FixedInvestment> { NewInvestment(99999) }));
        }

        [Fact]
        public void QueryAfterAndBefore()
        {
            DateTime before = DateTime.UtcNow.Date;
            DateTime after = before.AddDays(-30);
            FixedInvestmentFixture.RetryRead(() =>
            {
                foreach (FixedInvestment investment in FixedInvestment.Query(limit: 10, after: after, before: before))
                {
                    DateTime created = investment.Created.Value.ToUniversalTime().Date;
                    Assert.True(created >= after);
                    Assert.True(created <= before.AddDays(1));
                }
            });
        }

        [Fact]
        public void QueryStatusList()
        {
            List<string> status = new List<string> { "active", "voided" };
            FixedInvestmentFixture.RetryRead(() =>
            {
                foreach (FixedInvestment investment in FixedInvestment.Query(limit: 10, status: status))
                {
                    Assert.Contains(investment.Status, status);
                }
            });
        }

        [Fact]
        public void Page()
        {
            FixedInvestmentFixture.RetryRead(() =>
            {
                List<string> ids = new List<string>();
                List<FixedInvestment> page;
                string cursor = null;
                for (int i = 0; i < 2; i++)
                {
                    (page, cursor) = FixedInvestment.Page(limit: 2, cursor: cursor);
                    foreach (FixedInvestment investment in page)
                    {
                        Assert.DoesNotContain(investment.ID, ids);
                        ids.Add(investment.ID);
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
                (List<FixedInvestment> page, string cursor) = FixedInvestment.Page(limit: 1);
                int count = 0;
                foreach (FixedInvestment listed in page)
                {
                    FixedInvestment investment = FixedInvestment.Get(listed.ID);
                    Assert.Equal(listed.ID, investment.ID);
                    Assert.NotNull(investment.Updated);
                    Assert.NotNull(investment.StartDate);
                    Assert.Equal(TimeSpan.Zero, investment.StartDate.Value.TimeOfDay);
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
                    FixedInvestment.Get("123");
                }
                catch (InputErrors)
                {
                    return;
                }
                Assert.True(false, "expected InputErrors");
            });
        }

        [Fact]
        public void PatchPartial()
        {
            FixedInvestment investment = FixedInvestmentFixture.CreateActiveInvestment(200000);

            try
            {
                List<FixedInvestment> patched = FixedInvestment.Patch(new List<Dictionary<string, object>> {
                    FixedInvestmentFixture.Withdrawal(investment.ID, 100000)
                });

                Assert.Single(patched);
                Assert.Equal(investment.ID, patched[0].ID);
                Assert.Equal(100000, patched[0].Amount);
                Assert.Equal("active", patched[0].Status);
            }
            finally
            {
                FixedInvestmentFixture.WithdrawAll(new List<string> { investment.ID });
            }
        }

        [Fact]
        public void PatchFull()
        {
            FixedInvestment investment = FixedInvestmentFixture.CreateActiveInvestment(100000);

            List<FixedInvestment> patched = FixedInvestment.Patch(new List<Dictionary<string, object>> {
                FixedInvestmentFixture.Withdrawal(investment.ID, 0)
            });

            Assert.Equal(investment.ID, patched[0].ID);
            FixedInvestmentFixture.WaitForStatus(investment.ID, "voided");
        }

        [Fact]
        public void PatchFullMultiple()
        {
            List<string> ids = FixedInvestment.Create(new List<FixedInvestment> {
                NewInvestment(100000),
                NewInvestment(100000)
            }).Select(created => created.ID).ToList();
            Assert.Equal(2, ids.Count);
            Console.WriteLine($"created investments [{string.Join(", ", ids)}]");
            foreach (string id in ids)
            {
                FixedInvestmentFixture.WaitForStatus(id, "active");
            }

            List<FixedInvestment> patched = FixedInvestment.Patch(
                ids.Select(id => FixedInvestmentFixture.Withdrawal(id, 0)).ToList()
            );

            Assert.Equal(ids.OrderBy(id => id), patched.Select(investment => investment.ID).OrderBy(id => id));
            foreach (string id in ids)
            {
                FixedInvestmentFixture.WaitForStatus(id, "voided");
            }
        }

        [Fact]
        public void PatchRemainingBelowMinimum()
        {
            FixedInvestment investment = FixedInvestmentFixture.CreateActiveInvestment(100000);

            try
            {
                Assert.Throws<InputErrors>(() => FixedInvestment.Patch(new List<Dictionary<string, object>> {
                    FixedInvestmentFixture.Withdrawal(investment.ID, 50000)
                }));

                FixedInvestmentFixture.RetryRead(() => Assert.Equal(investment.Amount, FixedInvestment.Get(investment.ID).Amount));
            }
            finally
            {
                FixedInvestmentFixture.WithdrawAll(new List<string> { investment.ID });
            }
        }

        [Fact]
        public void PatchWithdrawnBelowMinimum()
        {
            FixedInvestment investment = FixedInvestmentFixture.CreateActiveInvestment(200000);

            try
            {
                Assert.Throws<InputErrors>(() => FixedInvestment.Patch(new List<Dictionary<string, object>> {
                    FixedInvestmentFixture.Withdrawal(investment.ID, investment.Amount - 50000)
                }));

                FixedInvestmentFixture.RetryRead(() => Assert.Equal(investment.Amount, FixedInvestment.Get(investment.ID).Amount));
            }
            finally
            {
                FixedInvestmentFixture.WithdrawAll(new List<string> { investment.ID });
            }
        }

        [Fact]
        public void PatchInvalidId()
        {
            Assert.Throws<InputErrors>(() => FixedInvestment.Patch(new List<Dictionary<string, object>> {
                FixedInvestmentFixture.Withdrawal("123", 0)
            }));
        }
    }
}
