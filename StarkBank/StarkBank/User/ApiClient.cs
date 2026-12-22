

namespace StarkBank
{
    /// <summary>
    /// ApiClient object
    /// <br/>
    /// The ApiClient object is an authentication entity for the SDK that can be
    /// bound to a single Workspace or to your entire Organization.
    /// All requests to the Stark Bank API must be authenticated via an SDK user,
    /// which must have been previously created at the Stark Bank website
    /// [https://web.sandbox.starkbank.com] or [https://web.starkbank.com]
    /// before you can use it in this SDK. ApiClients may be passed as the user parameter on
    /// each request or may be defined as the default user at the start (See README).
    /// If you are accessing a specific Workspace using ApiClient credentials, you should
    /// specify the workspace ID when building the ApiClient object or by request, using
    /// the ApiClient.Replace(apiClient, workspaceID) method, which creates a copy of the apiClient
    /// object with the altered workspace ID.
    /// <br/>
    /// Properties:
    /// <list>
    ///     <item>ID [string]: unique id required to identify the API client. ex: "5656565656565656"</item>
    ///     <item>Environment [string]: environment where the API client is being used. ex: "sandbox" or "production"</item>
    ///     <item>WorkspaceID [string]: unique id of the accessed Workspace, if any. ex: null or "4848484848484848"</item>
    ///     <item>Pem [string]: private key in pem format</item>
    /// </list>
    /// </summary>
    public class ApiClient : User
    {
        public string WorkspaceID { get; }

        /// <summary>
        /// ApiClient object
        /// <br/>
        /// The ApiClient object is an authentication entity for the SDK that can be
        /// bound to a single Workspace or to your entire Organization.
        /// All requests to the Stark Bank API must be authenticated via an SDK user,
        /// which must have been previously created at the Stark Bank website
        /// [https://web.sandbox.starkbank.com] or [https://web.starkbank.com]
        /// before you can use it in this SDK. ApiClients may be passed as the user parameter on
        /// each request or may be defined as the default user at the start (See README).
        /// If you are accessing a specific Workspace using ApiClient credentials, you should
        /// specify the workspace ID when building the ApiClient object or by request, using
        /// the ApiClient.Replace(apiClient, workspaceID) method, which creates a copy of the apiClient
        /// object with the altered workspace ID.
        /// <br/>
        /// Parameters (required):
        /// <list>
        ///     <item>environment [string]: environment where the API client is being used. ex: "sandbox" or "production"</item>
        ///     <item>id [string]: unique id required to identify the API client. ex: "5656565656565656"</item>
        ///     <item>privateKey [string]: private key in pem format</item>
        /// </list>
        /// <br/>
        /// Parameters (optional):
        /// <list>
        ///     <item>workspaceID [string, default null]: unique id of the accessed Workspace, if any. ex: null or "4848484848484848"</item>
        /// </list>
        /// </summary>
        public ApiClient(string environment, string id, string privateKey, string workspaceID = null) : base(environment, id, privateKey)
        {
            WorkspaceID = workspaceID;
        }

        public override string AccessId()
        {
            if (string.IsNullOrEmpty(WorkspaceID))
            {
                return "api-client/" + ID;
            }
            return "api-client/" + ID + "/workspace/" + WorkspaceID;
        }

        public static ApiClient Replace(ApiClient apiClient, string workspaceID)
        {
            return new ApiClient(
                id: apiClient.ID,
                environment: apiClient.Environment,
                privateKey: apiClient.Pem,
                workspaceID: workspaceID
            );
        }
    }
}
