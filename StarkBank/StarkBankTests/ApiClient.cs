using Xunit;
using System;
using StarkBank;


namespace StarkBankTests
{
    public class ApiClientTest
    {
        [Fact]
        public void AccessIdWithoutWorkspace()
        {
            (string privateKey, _) = Key.Create();

            foreach (string workspaceID in new string[] { null, "" })
            {
                ApiClient apiClient = new ApiClient(
                    environment: "sandbox",
                    id: "5656565656565656",
                    privateKey: privateKey,
                    workspaceID: workspaceID
                );
                Assert.Equal("api-client/5656565656565656", apiClient.AccessId());
            }
        }

        [Fact]
        public void AccessIdWithWorkspace()
        {
            (string privateKey, _) = Key.Create();

            ApiClient apiClient = new ApiClient(
                environment: "sandbox",
                id: "5656565656565656",
                privateKey: privateKey,
                workspaceID: "4848484848484848"
            );
            Assert.Equal("api-client/5656565656565656/workspace/4848484848484848", apiClient.AccessId());
        }

        [Fact]
        public void Replace()
        {
            (string privateKey, _) = Key.Create();

            ApiClient apiClient = new ApiClient(
                environment: "sandbox",
                id: "5656565656565656",
                privateKey: privateKey,
                workspaceID: "1212121212121212"
            );
            ApiClient replaced = ApiClient.Replace(apiClient, "4848484848484848");

            Assert.IsType<ApiClient>(replaced);
            Assert.NotSame(apiClient, replaced);
            Assert.Equal(apiClient.ID, replaced.ID);
            Assert.Equal(apiClient.Environment, replaced.Environment);
            Assert.Equal(apiClient.Pem, replaced.Pem);
            Assert.Equal("4848484848484848", replaced.WorkspaceID);
            Assert.Equal("api-client/5656565656565656/workspace/4848484848484848", replaced.AccessId());
            Assert.Equal("1212121212121212", apiClient.WorkspaceID);
        }

        [Fact]
        public void InvalidPrivateKey()
        {
            string privateKey = "invalid";

            Exception expected = Assert.ThrowsAny<Exception>(
                () => new Organization(environment: "sandbox", id: "5656565656565656", privateKey: privateKey)
            );
            Exception actual = Assert.ThrowsAny<Exception>(
                () => new ApiClient(environment: "sandbox", id: "5656565656565656", privateKey: privateKey)
            );

            Assert.IsType(expected.GetType(), actual);
            Assert.Equal(expected.Message, actual.Message);
        }

        [Fact]
        public void GetBalance()
        {
            Balance balance = Balance.Get(user: TestUser.GetApiClient());
            Assert.NotNull(balance.ID);
            Assert.True(balance.Amount >= 0);
            Assert.Equal(3, balance.Currency.Length);
            Assert.True(balance.Updated <= DateTime.UtcNow);
            TestUtils.Log(balance);
        }
    }
}
