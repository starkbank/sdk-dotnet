using System;
using StarkBank.Utils;
using System.Collections.Generic;

namespace StarkBank
{
    public partial class CostCenter
    {
        /// <summary>
        /// CostCenter.Eligible object
        /// <br/>
        /// The CostCenter.Eligible object identifies an entity allowed to approve the payment requests that activate a CostCenter.Rule.
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>id [string]: unique id of the entity allowed to approve. ex: "5656565656565656"</item>
        ///     <item>type [string]: entity type. Options: "member", "project", "organization", "box" or "system"</item>
        /// </list>
        /// Attributes (return-only):
        /// <list>
        ///     <item>name [string]: entity name. ex: "Tony Stark"</item>
        ///     <item>email [string]: entity email. ex: "tony@starkbank.com"</item>
        ///     <item>pictureUrl [string]: entity profile picture URL</item>
        ///     <item>status [string]: entity status. ex: "active"</item>
        /// </list>
        /// </summary>
        public partial class Eligible : StarkCore.Utils.SubResource
        {
            public string ID { get; }
            public string Type { get; }
            public string Name { get; }
            public string Email { get; }
            public string PictureUrl { get; }
            public string Status { get; }

            /// <summary>
            /// CostCenter.Eligible object
            /// <br/>
            /// Parameters:
            /// <list>
            ///     <item>id [string]: unique id of the entity allowed to approve. ex: "5656565656565656"</item>
            ///     <item>type [string]: entity type. Options: "member", "project", "organization", "box" or "system"</item>
            ///     <item>name [string, default null]: return-only entity name</item>
            ///     <item>email [string, default null]: return-only entity email</item>
            ///     <item>pictureUrl [string, default null]: return-only entity profile picture URL</item>
            ///     <item>status [string, default null]: return-only entity status</item>
            /// </list>
            /// </summary>
            public Eligible(
                string id, string type, string name = null, string email = null, string pictureUrl = null, string status = null
            )
            {
                ID = id;
                Type = type;
                Name = name;
                Email = email;
                PictureUrl = pictureUrl;
                Status = status;
            }

            public static List<Eligible> ParseEligibles(dynamic json)
            {
                if (json is null) return null;

                List<Eligible> eligibles = new List<Eligible>();

                foreach (dynamic eligible in json)
                {
                    eligibles.Add(Eligible.ResourceMaker(eligible));
                }
                return eligibles;
            }

            internal static Eligible ResourceMaker(dynamic json)
            {
                string id = json.id;
                string type = json.type;
                string name = json.name;
                string email = json.email;
                string pictureUrl = json.pictureUrl;
                string status = json.status;

                return new Eligible(
                    id: id, type: type, name: name, email: email, pictureUrl: pictureUrl, status: status
                );
            }
        }
    }
}
