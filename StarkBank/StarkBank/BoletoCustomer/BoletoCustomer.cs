using System;
using StarkBank.Utils;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace StarkBank
{
    /// <summary>
    /// BoletoCustomer object
    /// <br/>
    /// The payer of your boletos. A BoletoCustomer is created with the first boleto issued to a tax ID
    /// and updated with the name and address of the next boletos issued to it.
    /// Use its ID to create a BoletoLink.
    /// <br/>
    /// Attributes (return-only):
    /// <list>
    ///     <item>ID [string]: unique id returned by the API. ex: "5656565656565656"</item>
    ///     <item>Name [string]: payer full name. ex: "Anthony Edward Stark"</item>
    ///     <item>TaxID [string]: payer tax ID (CPF or CNPJ). ex: "012.345.678-90"</item>
    ///     <item>Email [string]: payer email, null if unknown. ex: "tony@starkindustries.com"</item>
    ///     <item>Phone [string]: payer phone, null if unknown. ex: "+5511999999999"</item>
    ///     <item>Tags [list of strings]: list of strings for tagging. ex: ["travel", "food"]</item>
    ///     <item>Address [dictionary of strings]: payer address with the keys streetLine1, streetLine2, district, city, zipCode and stateCode</item>
    ///     <item>ChargeCount [dictionary of integers]: number of boletos of this customer. Keys: "pending" and "overdue". ex: {"pending": 2, "overdue": 1}</item>
    /// </list>
    /// </summary>
    public partial class BoletoCustomer : Resource
    {
        public string Name { get; }
        public string TaxID { get; }
        public string Email { get; }
        public string Phone { get; }
        public List<string> Tags { get; }
        public Dictionary<string, string> Address { get; }
        public Dictionary<string, int> ChargeCount { get; }

        public BoletoCustomer(string id, string name, string taxID, string email, string phone,
            List<string> tags, Dictionary<string, string> address, Dictionary<string, int> chargeCount) : base(id)
        {
            Name = name;
            TaxID = taxID;
            Email = email;
            Phone = phone;
            Tags = tags;
            Address = address;
            ChargeCount = chargeCount;
        }

        /// <summary>
        /// Retrieve a specific BoletoCustomer
        /// <br/>
        /// Receive a single BoletoCustomer object by passing its id
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>id [string]: object unique id. ex: "5656565656565656"</item>
        /// </list>
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>user [Organization/Project object]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>BoletoCustomer object with updated attributes</item>
        /// </list>
        /// </summary>
        public static BoletoCustomer Get(string id, User user = null)
        {
            StarkCore.Utils.Response response = Rest.GetRaw(
                path: "boleto/customer/" + Uri.EscapeDataString(id),
                query: null,
                user: user,
                raiseException: true
            );
            return ResourceMaker(response.Json()["customer"]) as BoletoCustomer;
        }

        /// <summary>
        /// Retrieve BoletoCustomers
        /// <br/>
        /// Receive an IEnumerable of BoletoCustomer objects of your Workspace
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>limit [integer, default null]: maximum number of objects to be retrieved. Unlimited if null. ex: 35</item>
        ///     <item>taxID [string, default null]: filter customers by tax ID. ex: "012.345.678-90"</item>
        ///     <item>tags [list of strings, default null]: tags to filter retrieved objects. ex: ["tony", "stark"]</item>
        ///     <item>user [Organization/Project object]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>IEnumerable of BoletoCustomer objects with updated attributes</item>
        /// </list>
        /// </summary>
        public static IEnumerable<BoletoCustomer> Query(int? limit = null, string taxID = null, List<string> tags = null, User user = null)
        {
            int remaining = limit ?? int.MaxValue;
            string cursor = null;
            do
            {
                List<BoletoCustomer> page;
                (page, cursor) = Page(cursor: cursor, limit: Math.Min(remaining, 100), taxID: taxID, tags: tags, user: user);
                foreach (BoletoCustomer customer in page)
                {
                    yield return customer;
                    remaining--;
                    if (remaining == 0)
                    {
                        yield break;
                    }
                }
            } while (cursor != null);
        }

        /// <summary>
        /// Retrieve paged BoletoCustomers
        /// <br/>
        /// Receive a list of up to 100 BoletoCustomer objects and the cursor to the next page.
        /// Use this function instead of query if you want to manually page your requests.
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>cursor [string, default null]: cursor returned on the previous page function call</item>
        ///     <item>limit [integer, default null]: maximum number of objects to be retrieved, from 1 to 100. ex: 35</item>
        ///     <item>taxID [string, default null]: filter customers by tax ID. ex: "012.345.678-90"</item>
        ///     <item>tags [list of strings, default null]: tags to filter retrieved objects. ex: ["tony", "stark"]</item>
        ///     <item>user [Organization/Project object]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>list of BoletoCustomer objects with updated attributes and cursor to retrieve the next page of BoletoCustomer objects</item>
        /// </list>
        /// </summary>
        public static (List<BoletoCustomer> page, string pageCursor) Page(string cursor = null, int? limit = null,
            string taxID = null, List<string> tags = null, User user = null)
        {
            // status is left out on purpose: the API answers 500 when it is combined with taxId or tags
            StarkCore.Utils.Response response = Rest.GetRaw(
                path: "boleto/customer",
                query: new Dictionary<string, object> {
                    { "cursor", cursor },
                    { "limit", limit },
                    { "taxId", taxID },
                    { "tags", tags }
                },
                user: user,
                raiseException: true
            );
            JObject json = response.Json();
            List<BoletoCustomer> customers = new List<BoletoCustomer>();
            foreach (JToken customer in json["customers"])
            {
                customers.Add(ResourceMaker(customer) as BoletoCustomer);
            }
            return (customers, (string)json["cursor"]);
        }

        internal static Resource ResourceMaker(dynamic json)
        {
            string id = json.id;
            string name = json.name;
            string taxID = json.taxId;
            string email = json.email;
            string phone = json.phone;
            List<string> tags = json.tags.ToObject<List<string>>();
            Dictionary<string, string> address = json.address.ToObject<Dictionary<string, string>>();
            Dictionary<string, int> chargeCount = json.chargeCount.ToObject<Dictionary<string, int>>();

            return new BoletoCustomer(
                id: id, name: name, taxID: taxID, email: email, phone: phone, tags: tags, address: address,
                chargeCount: chargeCount
            );
        }
    }
}
