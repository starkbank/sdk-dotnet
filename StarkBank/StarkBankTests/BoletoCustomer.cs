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
            Boleto boleto = Boleto.Create(new List<Boleto>() { BoletoTest.Example() }).First();
            List<BoletoCustomer> customers = BoletoCustomer.Query(limit: 10, taxID: boleto.TaxID).ToList();
            Assert.Single(customers);
            Assert.Equal(boleto.TaxID, customers.First().TaxID);
            Assert.False(string.IsNullOrEmpty(customers.First().ID));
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
        }

        [Fact]
        public void Get()
        {
            BoletoCustomer customer = BoletoCustomer.Query(limit: 1).First();
            BoletoCustomer got = BoletoCustomer.Get(customer.ID);
            Assert.Equal(customer.ID, got.ID);
            Assert.Equal(customer.Name, got.Name);
            Assert.Equal(customer.TaxID, got.TaxID);
        }

        [Fact]
        public void GetInvalid()
        {
            StarkCore.Error.InputErrors error = Assert.Throws<StarkCore.Error.InputErrors>(() => BoletoCustomer.Get("0"));
            Assert.Equal("invalidCustomer", error.Errors.First().Code);
        }
    }
}
