using Xunit;
using StarkBank;
using System;
using System.Linq;
using System.Collections.Generic;


namespace StarkBankTests
{
    public class CostCenterTest : IDisposable
    {
        public readonly StarkBank.User user = TestUser.SetDefaultProject();
        private readonly List<string> createdIds = new List<string>();

        // Deletes only the centers this run created, so the shared sandbox is left untouched.
        public void Dispose()
        {
            foreach (string id in createdIds)
            {
                // Timeouts are frequent in the sandbox; leftovers are swept separately.
                try
                {
                    CostCenter.Delete(id: id);
                } catch (Exception)
                {
                }
            }
        }

        [Fact]
        public void CreateGetAndDelete()
        {
            CostCenter example = Example();
            CostCenter center = Create(example);
            Assert.NotNull(center.ID);
            Assert.Equal(new List<string> { "20.018.183/0001-80" }, center.Policy.AllowedTaxIds);
            Assert.Equal(ProjectId(), center.Rules.First().Eligibles.First().ID);
            Assert.Equal(new List<string> { "tony@starkbank.com" }, center.Policy.AllowedPixKeys);
            Assert.Single(center.Policy.AllowedAccounts);
            Assert.Equal("6341320293413440", center.Policy.AllowedAccounts.First()["accountNumber"].ToString());

            CostCenter getCenter = CostCenter.Get(
                id: center.ID,
                parameters: new Dictionary<string, object> { { "expand", new List<string> { "emailBoxes" } } }
            );
            Assert.Equal(center.ID, getCenter.ID);
            Assert.Equal(center.Name, getCenter.Name);
            Assert.NotEmpty(getCenter.Users);

            CostCenter deleted = CostCenter.Delete(id: center.ID);
            Assert.Equal(center.ID, deleted.ID);

            StarkCore.Error.InputErrors e = Assert.Throws<StarkCore.Error.InputErrors>(() => CostCenter.Get(id: center.ID));
            Assert.Contains("invalidCostCenter", ErrorCodes(e));
        }

        [Fact]
        public void CreateWithDictionaries()
        {
            Dictionary<string, object> center = new Dictionary<string, object> {
                { "name", Example().Name },
                { "selfApproval", true },
                { "policy", new Dictionary<string, object> {
                    { "paymentTypes", new List<string> { "transfer" } },
                    { "allowedPixKeys", new List<string> { "tony@starkbank.com" } }
                } },
                { "users", new List<Dictionary<string, object>> {
                    new Dictionary<string, object> {
                        { "id", ProjectId() }, { "type", "project" }, { "permissions", new List<string> { "view" } }
                    }
                } },
                { "rules", new List<Dictionary<string, object>> {
                    new Dictionary<string, object> {
                        { "name", "Default" }, { "amountTrigger", 1 }, { "approvalsRequired", 1 },
                        { "eligibles", new List<Dictionary<string, object>> {
                            new Dictionary<string, object> { { "id", ProjectId() }, { "type", "project" } }
                        } }
                    }
                } }
            };
            CostCenter created = CostCenter.Create(center);
            createdIds.Add(created.ID);
            Assert.NotNull(created.ID);
            Assert.Equal(new List<string> { "transfer" }, created.Policy.PaymentTypes);
            Assert.Equal(new List<string> { "tony@starkbank.com" }, created.Policy.AllowedPixKeys);
            Assert.True(created.SelfApproval);
        }

        [Fact]
        public void Update()
        {
            CostCenter center = Create(Example());
            string name = center.Name + "-updated";

            CostCenter updated = CostCenter.Update(
                id: center.ID,
                name: name,
                selfApproval: true,
                policy: new CostCenterPolicy(paymentTypes: new List<string> { "transfer", "boleto-payment" })
            );
            Assert.Equal(name, updated.Name);
            Assert.True(updated.SelfApproval);
            Assert.Equal(new List<string> { "transfer", "boleto-payment" }, updated.Policy.PaymentTypes);
            Assert.Empty(updated.Policy.AllowedTaxIds);
            Assert.Single(updated.Rules);

            updated = CostCenter.Update(
                id: center.ID,
                policy: new CostCenterPolicy(
                    paymentTypes: new List<string>(),
                    allowedTaxIds: new List<string>(),
                    allowedPixKeys: new List<string>(),
                    allowedAccounts: new List<Dictionary<string, object>>()
                )
            );
            Assert.Empty(updated.Policy.PaymentTypes);

            CostCenter fresh = Example();
            updated = CostCenter.Update(id: center.ID, users: fresh.Users, rules: fresh.Rules);
            Assert.Equal(ProjectId(), updated.Users.First().ID);
        }

        [Fact]
        public void EmptyUpdate()
        {
            CostCenter center = Create(Example());
            StarkCore.Error.InputErrors e = Assert.Throws<StarkCore.Error.InputErrors>(() => CostCenter.Update(id: center.ID));
            Assert.Contains("invalidJson", ErrorCodes(e));
        }

        [Fact]
        public void InvalidName()
        {
            CostCenter example = Example();
            StarkCore.Error.InputErrors e = Assert.Throws<StarkCore.Error.InputErrors>(() => CostCenter.Create(
                name: "Invalid Name", users: example.Users, rules: example.Rules, selfApproval: example.SelfApproval
            ));
            Assert.Contains("invalidName", ErrorCodes(e));
        }

        [Fact]
        public void DuplicateName()
        {
            CostCenter center = Create(Example());
            CostCenter example = Example();
            StarkCore.Error.InputErrors e = Assert.Throws<StarkCore.Error.InputErrors>(() => CostCenter.Create(
                name: center.Name, users: example.Users, rules: example.Rules, selfApproval: example.SelfApproval
            ));
            Assert.Contains("invalidCostCenter", ErrorCodes(e));
        }

        [Fact]
        public void Query()
        {
            CostCenter center = Create(Example());
            List<CostCenter> centers = CostCenter.Query(ids: new List<string> { center.ID }).ToList();
            Assert.Equal(new List<string> { center.ID }, centers.Select(found => found.ID).ToList());

            centers = CostCenter.Query(limit: 5).ToList();
            Assert.True(centers.Count > 0 && centers.Count <= 5);
        }

        [Fact]
        public void Search()
        {
            CostCenter center = Create(Example());
            List<CostCenter> centers = CostCenter.Query(search: center.Name).ToList();
            Assert.Contains(center.ID, centers.Select(found => found.ID));
        }

        [Fact]
        public void Page()
        {
            for (int i = 0; i < 3; i++)
            {
                Create(Example());
            }

            (List<CostCenter> page, string cursor) = CostCenter.Page(limit: 2);
            Assert.Equal(2, page.Count);
            Assert.NotNull(cursor);

            HashSet<string> ids = new HashSet<string>(page.Select(found => found.ID));
            (page, cursor) = CostCenter.Page(limit: 2, cursor: cursor);
            foreach (CostCenter center in page)
            {
                Assert.DoesNotContain(center.ID, ids);
                ids.Add(center.ID);
            }
            Assert.True(ids.Count >= 3);
        }

        private CostCenter Create(CostCenter example)
        {
            CostCenter center = CostCenter.Create(
                name: example.Name,
                users: example.Users,
                rules: example.Rules,
                selfApproval: example.SelfApproval,
                policy: example.Policy
            );
            createdIds.Add(center.ID);
            return center;
        }

        private string ProjectId()
        {
            return ((StarkBank.Project)user).ID;
        }

        private static List<string> ErrorCodes(StarkCore.Error.InputErrors e)
        {
            return e.Errors.Select(error => error.Code).ToList();
        }

        internal CostCenter Example()
        {
            return new CostCenter(
                name: "#sdk-test-" + Guid.NewGuid().ToString("N").Substring(0, 12),
                selfApproval: false,
                users: new List<CostCenter.User> {
                    new CostCenter.User(id: ProjectId(), type: "project", permissions: new List<string> { "view", "request" })
                },
                rules: new List<CostCenter.Rule> {
                    new CostCenter.Rule(
                        name: "Default",
                        amountTrigger: 1,
                        approvalsRequired: 1,
                        eligibles: new List<CostCenter.Eligible> {
                            new CostCenter.Eligible(id: ProjectId(), type: "project")
                        }
                    )
                },
                policy: new CostCenterPolicy(
                    paymentTypes: new List<string> { "transfer", "brcode-payment" },
                    allowedTaxIds: new List<string> { "20018183000180" },
                    allowedPixKeys: new List<string> { "tony@starkbank.com" },
                    allowedAccounts: new List<Dictionary<string, object>> {
                        new Dictionary<string, object> {
                            { "bankCode", "20018183" }, { "branchCode", "0001" },
                            { "accountNumber", "6341320293413440" }, { "taxId", "20.018.183/0001-80" }
                        }
                    }
                )
            );
        }
    }
}
