using System;
using StarkBank.Utils;
using System.Collections.Generic;

namespace StarkBank
{
    public partial class CostCenter
    {
        /// <summary>
        /// CostCenter.Rule object
        /// <br/>
        /// The CostCenter.Rule object defines the approvals a payment request needs before it is paid.
        /// A rule is activated when the request amount is greater than or equal to its amountTrigger, and every
        /// activated rule must collect approvalsRequired approvals from its eligibles.
        /// At least one rule of the CostCenter must have amountTrigger=1, two rules cannot have the same set of
        /// eligibles, and approvalsRequired cannot be greater than the number of eligibles.
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>name [string]: rule name. ex: "Default"</item>
        ///     <item>amountTrigger [integer]: minimum request amount, in cents, that activates the rule. Must be at least 1. ex: 1 (= R$ 0.01)</item>
        ///     <item>approvalsRequired [integer]: number of approvals the request needs from the eligibles. ex: 1</item>
        ///     <item>eligibles [list of CostCenter.Eligible objects]: entities allowed to approve. ex: new List&lt;CostCenter.Eligible&gt;{ new CostCenter.Eligible(id: "5656565656565656", type: "member") }</item>
        /// </list>
        /// </summary>
        public partial class Rule : StarkCore.Utils.SubResource
        {
            public string Name { get; }
            public long AmountTrigger { get; }
            public int ApprovalsRequired { get; }
            public List<Eligible> Eligibles { get; }

            /// <summary>
            /// CostCenter.Rule object
            /// <br/>
            /// Parameters:
            /// <list>
            ///     <item>name [string]: rule name. ex: "Default"</item>
            ///     <item>amountTrigger [long]: minimum request amount, in cents, that activates the rule. ex: 1</item>
            ///     <item>approvalsRequired [integer]: number of approvals needed. ex: 1</item>
            ///     <item>eligibles [list of CostCenter.Eligible objects]: entities allowed to approve</item>
            /// </list>
            /// </summary>
            public Rule(string name, long amountTrigger, int approvalsRequired, List<Eligible> eligibles)
            {
                Name = name;
                AmountTrigger = amountTrigger;
                ApprovalsRequired = approvalsRequired;
                Eligibles = eligibles;
            }

            public static List<Rule> ParseRules(dynamic json)
            {
                if (json is null) return null;

                List<Rule> rules = new List<Rule>();

                foreach (dynamic rule in json)
                {
                    rules.Add(Rule.ResourceMaker(rule));
                }
                return rules;
            }

            internal static Rule ResourceMaker(dynamic json)
            {
                string name = json.name;
                long amountTrigger = json.amountTrigger;
                int approvalsRequired = json.approvalsRequired;
                List<Eligible> eligibles = Eligible.ParseEligibles(json.eligibles);

                return new Rule(
                    name: name, amountTrigger: amountTrigger, approvalsRequired: approvalsRequired, eligibles: eligibles
                );
            }
        }
    }
}
