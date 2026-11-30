using System;
using StarkBank.Utils;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace StarkBank
{
    /// <summary>
    /// CostCenterPolicy object
    /// <br/>
    /// The CostCenterPolicy object restricts the payments that can be requested in a CostCenter.
    /// An empty or missing list means no restriction on that dimension.
    /// allowedTaxIds, allowedPixKeys and allowedAccounts are evaluated together: a payment passes if it matches
    /// at least one of the restrictions it can be compared to. A payment that carries none of the restricted data,
    /// such as a utility payment, is not blocked by them, so use paymentTypes to block those.
    /// The policy is checked when the request is created and again right before the payment is sent.
    /// <br/>
    /// Parameters (optional):
    /// <list>
    ///     <item>paymentTypes [list of strings, default null]: allowed payment types. Options: "transfer", "boleto-payment", "utility-payment", "tax-payment", "darf-payment", "brcode-payment", "starkcode-payment", "transaction", "str-bacen-payment", "str-internal-request", "str-external-request", "str-institution-request" or "str-institution-reversal". ex: new List&lt;string&gt;{ "transfer", "brcode-payment" }</item>
    ///     <item>allowedTaxIds [list of strings, default null]: up to 100 receiver CPFs or CNPJs, with or without punctuation. ex: new List&lt;string&gt;{ "20.018.183/0001-80" }</item>
    ///     <item>allowedPixKeys [list of strings, default null]: up to 100 receiver Pix keys. ex: new List&lt;string&gt;{ "tony@starkbank.com" }</item>
    ///     <item>allowedAccounts [list of dictionaries, default null]: up to 100 receiver accounts, each with "bankCode", "branchCode", "accountNumber" and "taxId", all mandatory. ex: new List&lt;Dictionary&lt;string, object&gt;&gt;{ new Dictionary&lt;string, object&gt;{ { "bankCode", "20018183" }, { "branchCode", "0001" }, { "accountNumber", "6341320293413440" }, { "taxId", "20.018.183/0001-80" } } }</item>
    /// </list>
    /// </summary>
    public class CostCenterPolicy : StarkCore.Utils.SubResource
    {
        public List<string> PaymentTypes { get; }
        public List<string> AllowedTaxIds { get; }
        public List<string> AllowedPixKeys { get; }
        public List<Dictionary<string, object>> AllowedAccounts { get; }

        /// <summary>
        /// CostCenterPolicy object
        /// <br/>
        /// Parameters:
        /// <list>
        ///     <item>paymentTypes [list of strings, default null]: allowed payment types. ex: new List&lt;string&gt;{ "transfer" }</item>
        ///     <item>allowedTaxIds [list of strings, default null]: up to 100 receiver CPFs or CNPJs</item>
        ///     <item>allowedPixKeys [list of strings, default null]: up to 100 receiver Pix keys</item>
        ///     <item>allowedAccounts [list of dictionaries, default null]: up to 100 receiver accounts with "bankCode", "branchCode", "accountNumber" and "taxId"</item>
        /// </list>
        /// </summary>
        public CostCenterPolicy(
            List<string> paymentTypes = null, List<string> allowedTaxIds = null, List<string> allowedPixKeys = null,
            List<Dictionary<string, object>> allowedAccounts = null
        )
        {
            PaymentTypes = paymentTypes;
            AllowedTaxIds = allowedTaxIds;
            AllowedPixKeys = allowedPixKeys;
            AllowedAccounts = allowedAccounts;
        }

        public static CostCenterPolicy ParsePolicy(dynamic json)
        {
            // The API answers "policy": null when no policy was set.
            JToken token = json as JToken;
            if (token == null || token.Type == JTokenType.Null) return null;

            return CostCenterPolicy.ResourceMaker(json);
        }

        internal static CostCenterPolicy ResourceMaker(dynamic json)
        {
            JToken paymentTypes = json.paymentTypes;
            JToken allowedTaxIds = json.allowedTaxIds;
            JToken allowedPixKeys = json.allowedPixKeys;
            JToken allowedAccounts = json.allowedAccounts;

            return new CostCenterPolicy(
                paymentTypes: paymentTypes?.ToObject<List<string>>(),
                allowedTaxIds: allowedTaxIds?.ToObject<List<string>>(),
                allowedPixKeys: allowedPixKeys?.ToObject<List<string>>(),
                allowedAccounts: allowedAccounts?.ToObject<List<Dictionary<string, object>>>()
            );
        }
    }
}
