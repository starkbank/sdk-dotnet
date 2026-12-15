using Xunit;
using StarkBank;
using System.Linq;
using System.Collections.Generic;

namespace StarkBankTests
{
    public class BoletoLinkTest
    {
        public readonly User user = TestUser.SetDefaultProject();

        [Fact]
        public void Create()
        {
            BoletoLink link = BoletoLink.Create(customerID: CustomerID());
            Assert.Matches("^[0-9a-f]{32}$", link.ID);
            Assert.EndsWith("/boletolink/" + link.ID, link.Url);
        }

        [Fact]
        public void CreateTwice()
        {
            string customerID = CustomerID();
            BoletoLink first = BoletoLink.Create(customerID: customerID);
            BoletoLink second = BoletoLink.Create(customerID: customerID);
            Assert.Equal(first.ID, second.ID);
            Assert.Equal(first.Url, second.Url);
        }

        [Fact]
        public void CreateInvalidCustomer()
        {
            StarkCore.Error.InputErrors error = Assert.Throws<StarkCore.Error.InputErrors>(() => BoletoLink.Create(customerID: "0"));
            Assert.Equal("invalidCustomer", error.Errors.First().Code);
        }

        [Fact]
        public void CreateInvalidEmail()
        {
            StarkCore.Error.InputErrors error = Assert.Throws<StarkCore.Error.InputErrors>(
                () => BoletoLink.Create(customerID: CustomerID(), emails: new List<string> { "not-an-email" })
            );
            Assert.Equal("invalidEmail", error.Errors.First().Code);
        }

        private static string CustomerID()
        {
            Boleto boleto = Boleto.Create(new List<Boleto>() { BoletoTest.Example() }).First();
            return BoletoCustomer.Query(limit: 1, taxID: boleto.TaxID).First().ID;
        }
    }
}
