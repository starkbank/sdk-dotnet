using System;
using System.Linq;
using StarkBank.Utils;
using System.Collections.Generic;

namespace StarkBank
{
    /// <summary>
    /// FixedInvestment object
    /// <br/>
    /// A FixedInvestment applies your account balance in a digital fixed income product indexed to the CDI.
    /// When you initialize a FixedInvestment, the entity will not be automatically
    /// created in the Stark Bank API. The 'Create' function sends the objects
    /// to the Stark Bank API and returns the list of created objects.
    /// Investments can be created at any time, but they only start to yield on the same day when created
    /// on a business day from 10 AM to 5 PM, Brasília time (GMT-3). Investments created outside this window
    /// start to yield on the next business day. The minimum amount to be invested is 100000 (= R$ 1,000.00),
    /// and a partial withdrawal must leave at least 100000 (= R$ 1,000.00) in the investment.
    /// <br/>
    /// Parameters (required):
    /// <list>
    ///     <item>Amount [long integer]: amount available in the investment in cents. It changes with the yield, the taxes and every withdrawal. ex: 101360 (= R$ 1,013.60)</item>
    ///     <item>Type [string]: investment type. Options: "deposit" (uses the account balance)</item>
    /// </list>
    /// <br/>
    /// Parameters (optional):
    /// <list>
    ///     <item>Due [DateTime, default null]: due datetime of the investment. If not informed, it is set by Stark Bank. ex: new DateTime(2027, 11, 13, 9, 30, 0, 0)</item>
    ///     <item>Tags [list of strings, default null]: list of strings for reference when searching for investments. ex: new List&lt;string&gt;{ "reserve", "monthly" }</item>
    /// </list>
    /// <br/>
    /// Attributes (return-only):
    /// <list>
    ///     <item>ID [string]: unique id returned when the FixedInvestment is created. ex: "5656565656565656"</item>
    ///     <item>NominalAmount [long integer]: amount originally invested in cents. It does not change after withdrawals. ex: 100000 (= R$ 1,000.00)</item>
    ///     <item>YieldAmount [long integer]: gross yield of the investment in cents. ex: 1754 (= R$ 17.54)</item>
    ///     <item>Tax [long integer]: total amount of taxes in cents, the sum of the amounts in Taxes. ex: 394 (= R$ 3.94)</item>
    ///     <item>Taxes [list of dictionaries]: list of taxes with type and amount. ex: [{"type": "ir", "amount": 394}]</item>
    ///     <item>StartDate [DateTime]: date the investment starts to yield. ex: new DateTime(2025, 2, 13)</item>
    ///     <item>Interest [double]: percentage of the index paid by the investment. ex: 100 (= 100% of the CDI)</item>
    ///     <item>InterestType [string]: index the investment yields over. ex: "cdi"</item>
    ///     <item>Status [string]: current FixedInvestment status. ex: "processing", "active", "failed" or "voided"</item>
    ///     <item>Transactions [list of dictionaries]: ledger transactions linked to the investment. The first one is the deposit into the investment, and each following one is a withdrawal. ex: [{"id": "5656565656565656"}]</item>
    ///     <item>Created [DateTime]: creation datetime for the FixedInvestment. ex: new DateTime(2020, 3, 10, 10, 30, 0, 0)</item>
    ///     <item>Updated [DateTime]: latest update datetime for the FixedInvestment. ex: new DateTime(2020, 3, 10, 10, 30, 0, 0)</item>
    /// </list>
    /// </summary>
    public partial class FixedInvestment : Resource
    {
        public long Amount { get; }
        public string Type { get; }
        public DateTime? Due { get; }
        public List<string> Tags { get; }
        public long? NominalAmount { get; }
        public long? YieldAmount { get; }
        public long? Tax { get; }
        public List<Dictionary<string, object>> Taxes { get; }
        public DateTime? StartDate { get; }
        public double? Interest { get; }
        public string InterestType { get; }
        public string Status { get; }
        public List<Dictionary<string, object>> Transactions { get; }
        public DateTime? Created { get; }
        public DateTime? Updated { get; }

        /// <summary>
        /// FixedInvestment object
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>amount [long integer]: amount available in the investment in cents. ex: 100000 (= R$ 1,000.00)</item>
        ///     <item>type [string]: investment type. Options: "deposit" (uses the account balance)</item>
        /// </list>
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>due [DateTime, default null]: due datetime of the investment. If not informed, it is set by Stark Bank</item>
        ///     <item>tags [list of strings, default null]: list of strings for reference when searching for investments</item>
        /// </list>
        /// <br/>
        /// Attributes (return-only):
        /// <list>
        ///     <item>id, nominalAmount, yieldAmount, tax, taxes, startDate, interest, interestType, status, transactions, created and updated are set by the API</item>
        /// </list>
        /// </summary>
        public FixedInvestment(
            long amount, string type, DateTime? due = null, List<string> tags = null, string id = null,
            long? nominalAmount = null, long? yieldAmount = null, long? tax = null,
            List<Dictionary<string, object>> taxes = null, DateTime? startDate = null, double? interest = null,
            string interestType = null, string status = null, List<Dictionary<string, object>> transactions = null,
            DateTime? created = null, DateTime? updated = null
        ) : base(id)
        {
            Amount = amount;
            Type = type;
            Due = due;
            Tags = tags;
            NominalAmount = nominalAmount;
            YieldAmount = yieldAmount;
            Tax = tax;
            Taxes = taxes;
            StartDate = startDate;
            Interest = interest;
            InterestType = interestType;
            Status = status;
            Transactions = transactions;
            Created = created;
            Updated = updated;
        }

        /// <summary>
        /// Create FixedInvestments
        /// <br/>
        /// Send a list of FixedInvestment objects for creation in the Stark Bank API
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>investments [list of FixedInvestment objects]: list of FixedInvestment objects to be created in the API</item>
        /// </list>
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>List of FixedInvestment objects with updated attributes</item>
        /// </list>
        /// </summary>
        public static List<FixedInvestment> Create(List<FixedInvestment> investments, User user = null)
        {
            (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) = Resource();
            return Rest.Post(
                resourceName: resourceName,
                resourceMaker: resourceMaker,
                entities: investments,
                user: user
            ).ToList().ConvertAll(o => (FixedInvestment)o);
        }

        /// <summary>
        /// Withdraw from FixedInvestments
        /// <br/>
        /// Withdraw from one or more FixedInvestments by setting the amount that remains in each of them.
        /// The difference is withdrawn. The investment stays active while the withdrawal is processed,
        /// and a full withdrawal makes it voided.
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>investments [list of dictionaries]: list of withdrawals, each with the investment "id" and the "amount" in cents that remains in it. Send 0 to withdraw everything. For a partial withdrawal, at least 100000 (= R$ 1,000.00) must remain. ex: new List&lt;Dictionary&lt;string, object&gt;&gt; { new Dictionary&lt;string, object&gt; { { "id", "5656565656565656" }, { "amount", 500000 } } }</item>
        /// </list>
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>List of FixedInvestment objects with updated attributes</item>
        /// </list>
        /// </summary>
        public static List<FixedInvestment> Patch(List<Dictionary<string, object>> investments, User user = null)
        {
            (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) = Resource();
            return Rest.PatchMulti(
                resourceName: resourceName,
                resourceMaker: resourceMaker,
                entities: investments,
                user: user
            ).ToList().ConvertAll(o => (FixedInvestment)o);
        }

        /// <summary>
        /// Retrieve a specific FixedInvestment
        /// <br/>
        /// Receive a single FixedInvestment object previously created in the Stark Bank API by its id
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>id [string]: object unique id. ex: "5656565656565656"</item>
        /// </list>
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>FixedInvestment object that corresponds to the given id</item>
        /// </list>
        /// </summary>
        public static FixedInvestment Get(string id, User user = null)
        {
            (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) = Resource();
            return Rest.GetId(
                resourceName: resourceName,
                resourceMaker: resourceMaker,
                id: id,
                user: user
            ) as FixedInvestment;
        }

        /// <summary>
        /// Retrieve FixedInvestments
        /// <br/>
        /// Receive an IEnumerable of FixedInvestment objects previously created in the Stark Bank API
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>limit [integer, default null]: maximum number of objects to be retrieved. Unlimited if null. ex: 35</item>
        ///     <item>after [DateTime, default null]: date filter for objects created only after specified date. ex: new DateTime(2020, 3, 10)</item>
        ///     <item>before [DateTime, default null]: date filter for objects created only before specified date. ex: new DateTime(2020, 3, 10)</item>
        ///     <item>status [list of strings, default null]: filter for status of retrieved objects. ex: new List&lt;string&gt;{ "active", "voided" }</item>
        ///     <item>sort [string, default "-created"]: sort order considered in response. Valid options are "created" or "-created"</item>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>IEnumerable of FixedInvestment objects with updated attributes</item>
        /// </list>
        /// </summary>
        public static IEnumerable<FixedInvestment> Query(int? limit = null, DateTime? after = null, DateTime? before = null,
            List<string> status = null, string sort = null, User user = null)
        {
            (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) = Resource();
            return Rest.GetList(
                resourceName: resourceName,
                resourceMaker: resourceMaker,
                query: new Dictionary<string, object> {
                    { "limit", limit },
                    { "after", new StarkCore.Utils.StarkDate(after) },
                    { "before", new StarkCore.Utils.StarkDate(before) },
                    { "status", status },
                    { "sort", sort }
                },
                user: user
            ).Cast<FixedInvestment>();
        }

        /// <summary>
        /// Retrieve paged FixedInvestments
        /// <br/>
        /// Receive a list of up to 100 FixedInvestment objects previously created in the Stark Bank API and the cursor to the next page.
        /// Use this function instead of Query if you want to manually page your requests.
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>cursor [string, default null]: cursor returned on the previous page function call</item>
        ///     <item>limit [integer, default 100]: maximum number of objects to be retrieved. It must be an integer between 1 and 100. ex: 50</item>
        ///     <item>after [DateTime, default null]: date filter for objects created only after specified date. ex: new DateTime(2020, 3, 10)</item>
        ///     <item>before [DateTime, default null]: date filter for objects created only before specified date. ex: new DateTime(2020, 3, 10)</item>
        ///     <item>status [list of strings, default null]: filter for status of retrieved objects. ex: new List&lt;string&gt;{ "active", "voided" }</item>
        ///     <item>sort [string, default "-created"]: sort order considered in response. Valid options are "created" or "-created"</item>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>List of FixedInvestment objects with updated attributes</item>
        ///     <item>Cursor to retrieve the next page of FixedInvestment objects</item>
        /// </list>
        /// </summary>
        public static (List<FixedInvestment> page, string pageCursor) Page(string cursor = null, int? limit = null,
            DateTime? after = null, DateTime? before = null, List<string> status = null, string sort = null, User user = null)
        {
            (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) = Resource();
            (List<StarkCore.Utils.SubResource> page, string pageCursor) = Rest.GetPage(
                resourceName: resourceName,
                resourceMaker: resourceMaker,
                query: new Dictionary<string, object> {
                    { "cursor", cursor },
                    { "limit", limit },
                    { "after", new StarkCore.Utils.StarkDate(after) },
                    { "before", new StarkCore.Utils.StarkDate(before) },
                    { "status", status },
                    { "sort", sort }
                },
                user: user
            );
            List<FixedInvestment> investments = new List<FixedInvestment>();
            foreach (StarkCore.Utils.SubResource subResource in page)
            {
                investments.Add(subResource as FixedInvestment);
            }
            return (investments, pageCursor);
        }

        /// <summary>
        /// Retrieve the FixedInvestment position
        /// <br/>
        /// Receive the consolidated position of your FixedInvestments between two dates
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>after [DateTime]: start date of the position. ex: new DateTime(2026, 11, 26)</item>
        ///     <item>before [DateTime]: end date of the position. ex: new DateTime(2027, 11, 26)</item>
        /// </list>
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>FixedInvestmentPosition object with the consolidated amounts of the period</item>
        /// </list>
        /// </summary>
        public static FixedInvestmentPosition Position(DateTime after, DateTime before, User user = null)
        {
            (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) = Resource();
            dynamic json = Rest.GetRaw(
                path: $"{StarkCore.Utils.Api.Endpoint(resourceName)}/position",
                query: new Dictionary<string, object> {
                    { "after", new StarkCore.Utils.StarkDate(after) },
                    { "before", new StarkCore.Utils.StarkDate(before) }
                },
                user: user
            ).Json()["response"];
            return FixedInvestmentPosition.ResourceMaker(json) as FixedInvestmentPosition;
        }

        internal static (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) Resource()
        {
            return (resourceName: "FixedInvestment", resourceMaker: ResourceMaker);
        }

        internal static Resource ResourceMaker(dynamic json)
        {
            string id = json.id;
            long amount = json.amount;
            string type = json.type;
            string dueString = json.due;
            long? nominalAmount = json.nominalAmount;
            long? yieldAmount = json.yieldAmount;
            long? tax = json.tax;
            List<Dictionary<string, object>> taxes = json.taxes?.ToObject<List<Dictionary<string, object>>>();
            string startDateString = json.startDate;
            double? interest = json.interest;
            string interestType = json.interestType;
            string status = json.status;
            List<string> tags = json.tags?.ToObject<List<string>>();
            List<Dictionary<string, object>> transactions = json.transactions?.ToObject<List<Dictionary<string, object>>>();
            string createdString = json.created;
            string updatedString = json.updated;

            return new FixedInvestment(
                id: id, amount: amount, type: type, due: StarkCore.Utils.Checks.CheckNullableDateTime(dueString),
                tags: tags, nominalAmount: nominalAmount, yieldAmount: yieldAmount, tax: tax, taxes: taxes,
                startDate: StarkCore.Utils.Checks.CheckNullableDateTime(startDateString), interest: interest, interestType: interestType, status: status, transactions: transactions,
                created: StarkCore.Utils.Checks.CheckNullableDateTime(createdString),
                updated: StarkCore.Utils.Checks.CheckNullableDateTime(updatedString)
            );
        }
    }
}
