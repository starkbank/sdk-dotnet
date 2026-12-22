using System;
using System.Linq;
using StarkBank.Utils;
using System.Collections.Generic;


namespace StarkBank
{
    /// <summary>
    /// CostCenter object
    /// <br/>
    /// CostCenters group the PaymentRequests of your Workspace. Each cost center defines who can view and create
    /// requests in it, the approval rules every request must satisfy before it is paid, and an optional policy
    /// restricting which payment types and receivers are allowed.
    /// Approving, denying and scheduling payment requests is done exclusively in the Web Banking, so every payment
    /// goes through a manual check before it is sent.
    /// <br/>
    /// Parameters (required):
    /// <list>
    ///     <item>name [string]: cost center name, unique in the Workspace. Must start with "#" and have only lowercase letters and numbers, with words separated by "-" or "_". ex: "#marketing"</item>
    ///     <item>users [list of CostCenter.User objects]: entities with access to the cost center and their permissions. ex: new List&lt;CostCenter.User&gt;{ new CostCenter.User(id: "5656565656565656", type: "member", permissions: new List&lt;string&gt;{ "view", "request" }) }</item>
    ///     <item>rules [list of CostCenter.Rule objects]: approval rules. At least one rule must have amountTrigger=1. ex: new List&lt;CostCenter.Rule&gt;{ new CostCenter.Rule(name: "Default", amountTrigger: 1, approvalsRequired: 1, eligibles: new List&lt;CostCenter.Eligible&gt;{ new CostCenter.Eligible(id: "5656565656565656", type: "member") }) }</item>
    ///     <item>selfApproval [bool]: whether the entity that created a payment request can also approve it. When false, make sure each rule has enough other eligibles. ex: false</item>
    /// </list>
    /// Parameters (optional):
    /// <list>
    ///     <item>policy [CostCenterPolicy object, default null]: restrictions on the payment types and receivers allowed in the cost center. ex: new CostCenterPolicy(paymentTypes: new List&lt;string&gt;{ "transfer" })</item>
    /// </list>
    /// Attributes (return-only):
    /// <list>
    ///     <item>id [string]: unique id returned when the cost center is created. ex: "5656565656565656"</item>
    ///     <item>emailBoxes [list of dictionaries]: email boxes bound to the cost center. Only returned when "emailBoxes" is passed in the expand parameter, and on create and update responses.</item>
    ///     <item>badgeCount [integer]: number of payment requests in the cost center awaiting an action from the user making the call. ex: 0</item>
    ///     <item>created [DateTime]: creation datetime for the cost center. ex: new DateTime(2020, 3, 10, 10, 30, 0, 0)</item>
    ///     <item>updated [DateTime]: latest update datetime for the cost center. ex: new DateTime(2020, 3, 10, 10, 30, 0, 0)</item>
    /// </list>
    /// </summary>
    public partial class CostCenter : Resource
    {
        public string Name { get; }
        public List<User> Users { get; }
        public List<Rule> Rules { get; }
        public bool SelfApproval { get; }
        public CostCenterPolicy Policy { get; }
        public List<Dictionary<string, object>> EmailBoxes { get; }
        public int? BadgeCount { get; }
        public DateTime? Created { get; }
        public DateTime? Updated { get; }

        /// <summary>
        /// CostCenter object
        /// <br/>
        /// CostCenters group the PaymentRequests of your Workspace. Each cost center defines who can view and create
        /// requests in it, the approval rules every request must satisfy before it is paid, and an optional policy
        /// restricting which payment types and receivers are allowed.
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>name [string]: cost center name, unique in the Workspace. Must start with "#" and have only lowercase letters and numbers, with words separated by "-" or "_". ex: "#marketing"</item>
        ///     <item>users [list of CostCenter.User objects]: entities with access to the cost center and their permissions. ex: new List&lt;CostCenter.User&gt;{ new CostCenter.User(id: "5656565656565656", type: "member", permissions: new List&lt;string&gt;{ "view", "request" }) }</item>
        ///     <item>rules [list of CostCenter.Rule objects]: approval rules. At least one rule must have amountTrigger=1. ex: new List&lt;CostCenter.Rule&gt;{ new CostCenter.Rule(name: "Default", amountTrigger: 1, approvalsRequired: 1, eligibles: new List&lt;CostCenter.Eligible&gt;{ new CostCenter.Eligible(id: "5656565656565656", type: "member") }) }</item>
        ///     <item>selfApproval [bool]: whether the entity that created a payment request can also approve it. When false, make sure each rule has enough other eligibles. ex: false</item>
        /// </list>
        /// Parameters (optional):
        /// <list>
        ///     <item>policy [CostCenterPolicy object, default null]: restrictions on the payment types and receivers allowed in the cost center. ex: new CostCenterPolicy(paymentTypes: new List&lt;string&gt;{ "transfer" })</item>
        /// </list>
        /// Attributes (return-only):
        /// <list>
        ///     <item>id [string]: unique id returned when the cost center is created. ex: "5656565656565656"</item>
        ///     <item>emailBoxes [list of dictionaries]: email boxes bound to the cost center. Only returned when "emailBoxes" is passed in the expand parameter, and on create and update responses.</item>
        ///     <item>badgeCount [integer]: number of payment requests in the cost center awaiting an action from the user making the call. ex: 0</item>
        ///     <item>created [DateTime]: creation datetime for the cost center. ex: new DateTime(2020, 3, 10, 10, 30, 0, 0)</item>
        ///     <item>updated [DateTime]: latest update datetime for the cost center. ex: new DateTime(2020, 3, 10, 10, 30, 0, 0)</item>
        /// </list>
        /// </summary>
        public CostCenter(
            string name, List<User> users, List<Rule> rules, bool selfApproval, CostCenterPolicy policy = null, string id = null,
            List<Dictionary<string, object>> emailBoxes = null, int? badgeCount = null, DateTime? created = null,
            DateTime? updated = null
        ) : base(id)
        {
            Name = name;
            Users = users;
            Rules = rules;
            SelfApproval = selfApproval;
            Policy = policy;
            EmailBoxes = emailBoxes;
            BadgeCount = badgeCount;
            Created = created;
            Updated = updated;
        }

        /// <summary>
        /// Create CostCenter
        /// <br/>
        /// Send a single CostCenter for creation in the Stark Bank API
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>name [string]: cost center name, unique in the Workspace. Must start with "#" and have only lowercase letters and numbers, with words separated by "-" or "_". ex: "#marketing"</item>
        ///     <item>users [list of CostCenter.User objects]: entities with access to the cost center and their permissions. ex: new List&lt;CostCenter.User&gt;{ new CostCenter.User(id: "5656565656565656", type: "member", permissions: new List&lt;string&gt;{ "view", "request" }) }</item>
        ///     <item>rules [list of CostCenter.Rule objects]: approval rules. At least one rule must have amountTrigger=1. ex: new List&lt;CostCenter.Rule&gt;{ new CostCenter.Rule(name: "Default", amountTrigger: 1, approvalsRequired: 1, eligibles: new List&lt;CostCenter.Eligible&gt;{ new CostCenter.Eligible(id: "5656565656565656", type: "member") }) }</item>
        ///     <item>selfApproval [bool]: whether the entity that created a payment request can also approve it. ex: false</item>
        /// </list>
        /// Parameters (optional):
        /// <list>
        ///     <item>policy [CostCenterPolicy object, default null]: restrictions on the payment types and receivers allowed in the cost center. ex: new CostCenterPolicy(paymentTypes: new List&lt;string&gt;{ "transfer" })</item>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>CostCenter object with updated attributes</item>
        /// </list>
        /// </summary>
        public static CostCenter Create(
            string name, List<User> users, List<Rule> rules, bool selfApproval, CostCenterPolicy policy = null, StarkBank.User user = null
        )
        {
            (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) = Resource();
            return Rest.PostSingle(
                resourceName: resourceName,
                resourceMaker: resourceMaker,
                entity: new CostCenter(name: name, users: users, rules: rules, selfApproval: selfApproval, policy: policy),
                user: user
            ) as CostCenter;
        }

        /// <summary>
        /// Create CostCenter
        /// <br/>
        /// Send a single CostCenter, in dictionary format, for creation in the Stark Bank API
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>center [dictionary]: dictionary with the "name", "users", "rules" and "selfApproval" keys, and optionally "policy". Each element may be a CostCenter.User, CostCenter.Rule, CostCenter.Eligible or CostCenterPolicy object, or a dictionary</item>
        /// </list>
        /// Parameters (optional):
        /// <list>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>CostCenter object with updated attributes</item>
        /// </list>
        /// </summary>
        public static CostCenter Create(Dictionary<string, object> center, StarkBank.User user = null)
        {
            (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) = Resource();
            return Rest.PostSingle(
                resourceName: resourceName,
                resourceMaker: resourceMaker,
                entity: center,
                user: user
            ) as CostCenter;
        }

        /// <summary>
        /// Retrieve a specific CostCenter
        /// <br/>
        /// Receive a single CostCenter object previously created in the Stark Bank API by its id
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>id [string]: object unique id. ex: "5656565656565656"</item>
        /// </list>
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>parameters [dictionary]: dictionary of optional parameters</item>
        ///     <list>
        ///         <item>expand [list of strings, default null]: fields to expand information. Options: new List&lt;string&gt;{ "emailBoxes" }</item>
        ///     </list>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>CostCenter object with updated attributes</item>
        /// </list>
        /// </summary>
        public static CostCenter Get(string id, Dictionary<string, object> parameters = null, StarkBank.User user = null)
        {
            (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) = Resource();
            return Rest.GetId(
                resourceName: resourceName,
                resourceMaker: resourceMaker,
                id: id,
                query: parameters,
                user: user
            ) as CostCenter;
        }

        /// <summary>
        /// Retrieve CostCenters
        /// <br/>
        /// Receive an IEnumerable of CostCenter objects previously created in the Stark Bank API
        /// When searching, matches may be spread across pages, so leave limit as null to read every page.
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>limit [integer, default null]: maximum number of objects to be retrieved. Unlimited if null. ex: 35</item>
        ///     <item>ids [list of strings, default null]: list of ids to filter retrieved objects. ex: new List&lt;string&gt;{ "5656565656565656", "4545454545454545" }</item>
        ///     <item>search [string, default null]: search cost centers by name. ex: "#marketing"</item>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>IEnumerable of CostCenter objects with updated attributes</item>
        /// </list>
        /// </summary>
        public static IEnumerable<CostCenter> Query(
            int? limit = null, List<string> ids = null, string search = null, StarkBank.User user = null
        )
        {
            (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) = Resource();
            return Rest.GetList(
                resourceName: resourceName,
                resourceMaker: resourceMaker,
                query: new Dictionary<string, object> {
                    { "limit", limit },
                    { "ids", ids },
                    { "search", search }
                },
                user: user
            ).Cast<CostCenter>();
        }

        /// <summary>
        /// Retrieve paged CostCenters
        /// <br/>
        /// Receive a list of up to 100 CostCenter objects previously created in the Stark Bank API and the cursor to the next page.
        /// Use this function instead of query if you want to manually page your requests.
        /// When searching, matches may be spread across pages, so keep following the cursor until it is null.
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>cursor [string, default null]: cursor returned on the previous page function call</item>
        ///     <item>limit [integer, default 100]: maximum number of objects to be retrieved. It must be an integer between 1 and 100. ex: 50</item>
        ///     <item>ids [list of strings, default null]: list of ids to filter retrieved objects. ex: new List&lt;string&gt;{ "5656565656565656", "4545454545454545" }</item>
        ///     <item>search [string, default null]: search cost centers by name. ex: "#marketing"</item>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>list of CostCenter objects with updated attributes and cursor to retrieve the next page of CostCenter objects</item>
        /// </list>
        /// </summary>
        public static (List<CostCenter> page, string pageCursor) Page(
            string cursor = null, int? limit = null, List<string> ids = null, string search = null, StarkBank.User user = null
        )
        {
            (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) = Resource();
            (List<StarkCore.Utils.SubResource> page, string pageCursor) = Rest.GetPage(
                resourceName: resourceName,
                resourceMaker: resourceMaker,
                query: new Dictionary<string, object> {
                    { "cursor", cursor },
                    { "limit", limit },
                    { "ids", ids },
                    { "search", search }
                },
                user: user
            );
            List<CostCenter> centers = new List<CostCenter>();
            foreach (StarkCore.Utils.SubResource subResource in page)
            {
                centers.Add(subResource as CostCenter);
            }
            return (centers, pageCursor);
        }

        /// <summary>
        /// Update CostCenter entity
        /// <br/>
        /// Update a CostCenter by passing its id. At least one parameter must be informed, and the ones left out are kept unchanged.
        /// users and rules replace the whole list, so send every user or rule the cost center must keep.
        /// A partial policy clears the restrictions it leaves out. To remove all restrictions, send a policy with every list empty.
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>id [string]: CostCenter id. ex: "5656565656565656"</item>
        /// </list>
        /// Parameters (optional):
        /// <list>
        ///     <item>name [string, default null]: new cost center name, following the same format as on creation. ex: "#marketing-latam"</item>
        ///     <item>users [list of CostCenter.User objects, default null]: new list of entities with access to the cost center.</item>
        ///     <item>rules [list of CostCenter.Rule objects, default null]: new list of approval rules, following the same constraints as on creation.</item>
        ///     <item>selfApproval [bool, default null]: whether the entity that created a payment request can also approve it. ex: true</item>
        ///     <item>policy [CostCenterPolicy object, default null]: new policy. ex: new CostCenterPolicy(paymentTypes: new List&lt;string&gt;{ "transfer", "boleto-payment" })</item>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>target CostCenter with updated attributes</item>
        /// </list>
        /// </summary>
        public static CostCenter Update(
            string id, string name = null, List<User> users = null, List<Rule> rules = null, bool? selfApproval = null,
            CostCenterPolicy policy = null, StarkBank.User user = null
        )
        {
            Dictionary<string, object> patchData = new Dictionary<string, object> {
                { "name", name },
                { "users", users },
                { "rules", rules },
                { "selfApproval", selfApproval },
                { "policy", policy }
            };

            (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) = Resource();
            return Rest.PatchId(
                resourceName: resourceName,
                resourceMaker: resourceMaker,
                id: id,
                payload: patchData,
                user: user
            ) as CostCenter;
        }

        /// <summary>
        /// Delete a CostCenter entity
        /// <br/>
        /// Delete a CostCenter previously created in the Stark Bank API. This action cannot be undone.
        /// Payment requests still pending in the cost center are not canceled, so resolve them before deleting it.
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>id [string]: CostCenter unique id. ex: "5656565656565656"</item>
        /// </list>
        /// Parameters (optional):
        /// <list>
        ///     <item>user [Organization/Project object, default null]: Organization or Project object. Not necessary if StarkBank.Settings.User was set before function call</item>
        /// </list>
        /// <br/>
        /// Return:
        /// <list>
        ///     <item>deleted CostCenter object</item>
        /// </list>
        /// </summary>
        public static CostCenter Delete(string id, StarkBank.User user = null)
        {
            (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) = Resource();
            return Rest.DeleteId(
                resourceName: resourceName,
                resourceMaker: resourceMaker,
                id: id,
                user: user
            ) as CostCenter;
        }

        internal static (string resourceName, StarkCore.Utils.Api.ResourceMaker resourceMaker) Resource()
        {
            return (resourceName: "CostCenter", resourceMaker: ResourceMaker);
        }

        internal static Resource ResourceMaker(dynamic json)
        {
            string id = json.id;
            string name = json.name;
            List<User> users = User.ParseUsers(json.users);
            List<Rule> rules = Rule.ParseRules(json.rules);
            bool selfApproval = json.selfApproval;
            CostCenterPolicy policy = CostCenterPolicy.ParsePolicy(json.policy);
            List<Dictionary<string, object>> emailBoxes = json.emailBoxes?.ToObject<List<Dictionary<string, object>>>();
            int? badgeCount = json.badgeCount;
            string createdString = json.created;
            DateTime? created = StarkCore.Utils.Checks.CheckNullableDateTime(createdString);
            string updatedString = json.updated;
            DateTime? updated = StarkCore.Utils.Checks.CheckNullableDateTime(updatedString);

            return new CostCenter(
                id: id, name: name, users: users, rules: rules, selfApproval: selfApproval, policy: policy,
                emailBoxes: emailBoxes, badgeCount: badgeCount, created: created, updated: updated
            );
        }
    }
}
