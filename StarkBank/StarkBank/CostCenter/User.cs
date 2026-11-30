using System;
using StarkBank.Utils;
using System.Collections.Generic;

namespace StarkBank
{
    public partial class CostCenter
    {
        /// <summary>
        /// CostCenter.User object
        /// <br/>
        /// The CostCenter.User object grants a member, project or other entity access to a CostCenter.
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>id [string]: unique id of the entity receiving access. ex: "5656565656565656"</item>
        ///     <item>type [string]: entity type. Options: "member", "project", "organization", "box" or "system"</item>
        ///     <item>permissions [list of strings]: permissions granted to the entity. Options: "view" (see the cost center and its requests), "request" (create payment requests) and "schedule" (schedule approved requests in the Web Banking). ex: new List&lt;string&gt;{ "view", "request" }</item>
        /// </list>
        /// Attributes (return-only):
        /// <list>
        ///     <item>name [string]: entity name. ex: "Tony Stark"</item>
        ///     <item>email [string]: entity email. ex: "tony@starkbank.com"</item>
        ///     <item>pictureUrl [string]: entity profile picture URL</item>
        ///     <item>status [string]: entity status. ex: "active"</item>
        /// </list>
        /// </summary>
        public partial class User : StarkCore.Utils.SubResource
        {
            public string ID { get; }
            public string Type { get; }
            public List<string> Permissions { get; }
            public string Name { get; }
            public string Email { get; }
            public string PictureUrl { get; }
            public string Status { get; }

            /// <summary>
            /// CostCenter.User object
            /// <br/>
            /// Parameters:
            /// <list>
            ///     <item>id [string]: unique id of the entity receiving access. ex: "5656565656565656"</item>
            ///     <item>type [string]: entity type. Options: "member", "project", "organization", "box" or "system"</item>
            ///     <item>permissions [list of strings]: permissions granted. Options: "view", "request" and "schedule"</item>
            ///     <item>name [string, default null]: return-only entity name</item>
            ///     <item>email [string, default null]: return-only entity email</item>
            ///     <item>pictureUrl [string, default null]: return-only entity profile picture URL</item>
            ///     <item>status [string, default null]: return-only entity status</item>
            /// </list>
            /// </summary>
            public User(
                string id, string type, List<string> permissions, string name = null, string email = null,
                string pictureUrl = null, string status = null
            )
            {
                ID = id;
                Type = type;
                Permissions = permissions;
                Name = name;
                Email = email;
                PictureUrl = pictureUrl;
                Status = status;
            }

            public static List<User> ParseUsers(dynamic json)
            {
                if (json is null) return null;

                List<User> users = new List<User>();

                foreach (dynamic user in json)
                {
                    users.Add(User.ResourceMaker(user));
                }
                return users;
            }

            internal static User ResourceMaker(dynamic json)
            {
                string id = json.id;
                string type = json.type;
                List<string> permissions = json.permissions?.ToObject<List<string>>();
                string name = json.name;
                string email = json.email;
                string pictureUrl = json.pictureUrl;
                string status = json.status;

                return new User(
                    id: id, type: type, permissions: permissions, name: name, email: email, pictureUrl: pictureUrl, status: status
                );
            }
        }
    }
}
