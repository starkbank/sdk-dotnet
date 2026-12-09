using System;
using StarkBank;
using Xunit;
using System.Linq;
using System.Collections.Generic;


namespace StarkBankTests
{
    public class PublicKeyTest
    {
        public readonly User user = TestUser.SetDefaultProject();

        [Fact]
        public void Query()
        {
            List<PublicKey> publicKeys = PublicKey.Query().ToList();
            Assert.NotEmpty(publicKeys);
            foreach (PublicKey publicKey in publicKeys)
            {
                Assert.Contains("BEGIN PUBLIC KEY", publicKey.Content);
                Assert.NotNull(publicKey.Created);
            }
            for (int i = 1; i < publicKeys.Count; i++)
            {
                Assert.True(publicKeys[i - 1].Created >= publicKeys[i].Created);
            }
        }

        [Fact]
        public void QueryWithLimit()
        {
            List<PublicKey> allPublicKeys = PublicKey.Query().ToList();
            List<PublicKey> publicKeys = PublicKey.Query(limit: 1).ToList();
            Assert.Single(publicKeys);
            Assert.Equal(allPublicKeys[0].Content, publicKeys[0].Content);
        }

        [Fact]
        public void QueryInvalidLimit()
        {
            StarkCore.Error.InputErrors e = Assert.Throws<StarkCore.Error.InputErrors>(
                () => PublicKey.Query(limit: 150).ToList()
            );
            Assert.Equal("invalidLimit", Assert.Single(e.Errors).Code);
        }

        [Fact]
        public void Page()
        {
            HashSet<string> contents = new HashSet<string>();
            string cursor = null;
            for (int i = 0; i < 2; i++)
            {
                (List<PublicKey> publicKeys, string pageCursor) = PublicKey.Page(cursor: cursor, limit: 1);
                Assert.True(publicKeys.Count <= 1);
                foreach (PublicKey publicKey in publicKeys)
                {
                    Assert.True(contents.Add(publicKey.Content));
                }
                cursor = pageCursor;
                if (string.IsNullOrEmpty(cursor))
                {
                    break;
                }
            }
            Assert.NotEmpty(contents);
        }
    }
}
