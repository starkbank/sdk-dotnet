using Xunit;
using StarkBank;
using System.Linq;
using System.Collections.Generic;

namespace StarkBankTests
{
    public class BoletoCustomerTest
    {
        public readonly User user = TestUser.SetDefaultProject();

        [Fact]
        public void Query()
        {
            BoletoCustomer first = BoletoCustomer.Query(limit: 3).First();
            List<BoletoCustomer> customers = BoletoCustomer.Query(limit: 10, taxID: first.TaxID).ToList();
            Assert.All(customers, customer => Assert.Equal(first.TaxID, customer.TaxID));
            Assert.Contains(first.ID, customers.Select(customer => customer.ID));
        }

        [Fact]
        public void Page()
        {
            List<string> ids = new List<string>();
            string cursor = null;
            for (int i = 0; i < 2; i++)
            {
                List<BoletoCustomer> page;
                (page, cursor) = BoletoCustomer.Page(limit: 2, cursor: cursor);
                ids.AddRange(page.Select(customer => customer.ID));
                if (cursor == null)
                {
                    break;
                }
            }
            Assert.Equal(ids.Count, ids.Distinct().Count());

            BoletoCustomer first = BoletoCustomer.Page(limit: 3).page.First();
            List<BoletoCustomer> byTaxID = BoletoCustomer.Page(limit: 100, taxID: first.TaxID).page;
            Assert.All(byTaxID, customer => Assert.Equal(first.TaxID, customer.TaxID));
            Assert.Contains(first.ID, byTaxID.Select(customer => customer.ID));
        }

        [Fact]
        public void Get()
        {
            BoletoCustomer customer = BoletoCustomer.Query(limit: 1).First();
            BoletoCustomer got = BoletoCustomer.Get(customer.ID);
            Assert.Equal(customer.ID, got.ID);
            Assert.Equal(customer.Name, got.Name);
            Assert.Equal(customer.TaxID, got.TaxID);
            Assert.NotNull(got.ChargeCount);
        }

        [Fact]
        public void GetInvalid()
        {
            StarkCore.Error.InputErrors error = Assert.Throws<StarkCore.Error.InputErrors>(() => BoletoCustomer.Get("0"));
            Assert.Equal("invalidCustomer", error.Errors.First().Code);
        }
    }
}
