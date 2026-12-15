using StarkBank.Utils;
using System.Collections.Generic;

namespace StarkBank
{
    /// <summary>
    /// BoletoLink object
    /// <br/>
    /// The payer page that shows every boleto of one BoletoCustomer.
    /// Creating a link again for the same customer returns the same ID and URL.
    /// The link never expires and cannot be revoked: send it only to the payer.
    /// <br/>
    /// Attributes (return-only):
    /// <list>
    ///     <item>ID [string]: unique id of the link, 32 lowercase hexadecimal characters. ex: "0123456789abcdef0123456789abcdef"</item>
    ///     <item>Url [string]: payer page URL. ex: "https://boleto.starkbank.com/boletolink/0123456789abcdef0123456789abcdef"</item>
    /// </list>
    /// </summary>
    public partial class BoletoLink : Resource
    {
        public string Url { get; }

        public BoletoLink(string id, string url) : base(id)
        {
            Url = url;
        }

        /// <summary>
        /// Create a BoletoLink
        /// <br/>
        /// Create the payer page link of a BoletoCustomer, optionally sending it by email.
        /// Each call with emails sends the link to each address again.
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>customerID [string]: BoletoCustomer unique id. ex: "5656565656565656"</item>
        /// </list>
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>emails [list of strings, default null]: addresses that receive the link. Any invalid address fails the whole call. ex: ["tony@starkindustries.com"]</item>
        ///     <item>user [Organization/Project object]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>BoletoLink object with updated attributes</item>
        /// </list>
        /// </summary>
        public static BoletoLink Create(string customerID, List<string> emails = null, User user = null)
        {
            StarkCore.Utils.Response response = Rest.PostRaw(
                path: "boleto-link",
                payload: Payload(customerID: customerID, emails: emails),
                query: null,
                user: user,
                raiseException: true
            );
            return ResourceMaker(response.Json()["sharedlink"]) as BoletoLink;
        }

        // The API rejects null and empty emails, so the key is left out when there is none
        internal static Dictionary<string, object> Payload(string customerID, List<string> emails)
        {
            Dictionary<string, object> payload = new Dictionary<string, object> { { "customerId", customerID } };
            if (emails != null && emails.Count > 0)
            {
                payload["emails"] = emails;
            }
            return payload;
        }

        internal static Resource ResourceMaker(dynamic json)
        {
            string id = json.id;
            string url = json.url;

            return new BoletoLink(id: id, url: url);
        }
    }
}
