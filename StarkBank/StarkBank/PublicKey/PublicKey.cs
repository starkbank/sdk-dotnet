using System;
using StarkBank.Utils;
using System.Collections.Generic;

namespace StarkBank
{
    public class PublicKey : StarkCore.Utils.SubResource
    {
        /// <summary>
        /// PublicKey object
        /// <br/>
        /// The PublicKey object contains a public key used by Stark Bank to sign its responses, such as webhook messages.
        /// Use it to verify that a message really came from Stark Bank. The most recent PublicKey is the one currently
        /// in use by the API; older ones can be used to verify older messages.
        /// <br/>
        /// Properties:
        /// <list>
        ///     <item>Content [string]: PEM-encoded public key content. ex: "-----BEGIN PUBLIC KEY-----\nMFYwEAYHKoZIzj0CAQYFK4EEAAoDQgAE...\n-----END PUBLIC KEY-----"</item>
        ///     <item>Created [DateTime]: creation datetime for the PublicKey. ex: DateTime(2020, 3, 10, 10, 30, 0, 0)</item>
        /// </list>
        /// </summary>
        public string Content { get; }
        public DateTime? Created { get; }

        /// <summary>
        /// PublicKey object
        /// <br/>
        /// The PublicKey object contains a public key used by Stark Bank to sign its responses, such as webhook messages.
        /// Use it to verify that a message really came from Stark Bank. The most recent PublicKey is the one currently
        /// in use by the API; older ones can be used to verify older messages.
        /// <br/>
        /// Attributes (return-only):
        /// <list>
        ///     <item>content [string]: PEM-encoded public key content. ex: "-----BEGIN PUBLIC KEY-----\nMFYwEAYHKoZIzj0CAQYFK4EEAAoDQgAE...\n-----END PUBLIC KEY-----"</item>
        ///     <item>created [DateTime]: creation datetime for the PublicKey. ex: DateTime(2020, 3, 10, 10, 30, 0, 0)</item>
        /// </list>
        /// </summary>
        public PublicKey(string content, DateTime? created)
        {
            Content = content;
            Created = created;
        }

        /// <summary>
        /// Retrieve PublicKeys
        /// <br/>
        /// Receive an IEnumerable of PublicKey objects, ordered by creation date from newest to oldest
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>limit [integer, default null]: maximum number of objects to be retrieved. It must be an integer between 1 and 100. Unlimited if null. ex: 1</item>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>IEnumerable of PublicKey objects with updated attributes</item>
        /// </list>
        /// </summary>
        public static IEnumerable<PublicKey> Query(int? limit = null, User user = null)
        {
            string cursor = null;
            while (true)
            {
                (List<PublicKey> publicKeys, string nextCursor) = Page(cursor: cursor, limit: limit, user: user);
                foreach (PublicKey publicKey in publicKeys)
                {
                    yield return publicKey;
                }
                cursor = nextCursor;
                if (limit != null || string.IsNullOrEmpty(cursor))
                {
                    yield break;
                }
            }
        }

        /// <summary>
        /// Retrieve paged PublicKeys
        /// <br/>
        /// Receive a list of up to 100 PublicKey objects, ordered by creation date from newest to oldest,
        /// and the cursor to the next page. Use this function instead of query if you want to manually page your requests.
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>cursor [string, default null]: cursor returned on the previous page function call</item>
        ///     <item>limit [integer, default 100]: maximum number of objects to be retrieved. It must be an integer between 1 and 100. ex: 50</item>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>list of PublicKey objects with updated attributes</item>
        ///     <item>cursor to retrieve the next page of PublicKey objects</item>
        /// </list>
        /// </summary>
        public static (List<PublicKey> page, string pageCursor) Page(string cursor = null, int? limit = null, User user = null)
        {
            // Rest.GetPage can't be used: StarkCore derives the list key from the resource name's last word ("keys"),
            // but this endpoint returns "publicKeys"
            dynamic json = Rest.GetRaw(
                path: "public-key",
                query: new Dictionary<string, object> {
                    { "cursor", cursor },
                    { "limit", limit }
                },
                user: user
            ).Json();
            StarkCore.Utils.Api.ResourceMaker resourceMaker = ResourceMaker;
            List<PublicKey> publicKeys = new List<PublicKey>();
            foreach (dynamic publicKeyJson in json["publicKeys"])
            {
                publicKeys.Add(StarkCore.Utils.Api.FromApiJson(resourceMaker, publicKeyJson) as PublicKey);
            }
            string pageCursor = json["cursor"];
            return (publicKeys, pageCursor);
        }

        internal static StarkCore.Utils.SubResource ResourceMaker(dynamic json)
        {
            string content = json.content;
            string createdString = json.created;
            DateTime? created = StarkCore.Utils.Checks.CheckDateTime(createdString);
            return new PublicKey(content: content, created: created);
        }
    }
}
