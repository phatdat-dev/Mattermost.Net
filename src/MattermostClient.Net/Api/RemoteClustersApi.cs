/*
 * Mattermost API
 *
 * The Mattermost Web Services API enables Mattermost clients and third-party applications to interact with Mattermost servers.  [Official JavaScript and Golang drivers](#/#official-drivers) are available to simplify API integration.  By using this API, you agree to our [terms of service](https://about.mattermost.com/default-terms/).  [Find out more about Mattermost](https://about.mattermost.com/) ## Contents ### Core Concepts * [Schema & Conventions](#/#schema- -conventions) * [Authentication](#/#authentication) * [Rate Limiting](#/#rate-limiting) * [Error Handling](#/#error-handling) * [WebSocket](#/#websocket)    * [Authentication](#/#authentication-1)    * [Websocket Events](#/#websocket-events)    * [Websocket API](#/#websocket-api)  ### Drivers * [Official Drivers](#/#official-drivers) * [Community-built Drivers](#/#community-built-drivers) ### Community * [Support](#/#support) * [Contributing](#/#contributing)  ## Schema & Conventions - All API access is through HTTP(S) requests at `your-mattermost-url/api/v4`. - All request and response bodies are `application/json`. - When using endpoints that require a user id, the string `me` can be used in place of the user id to indicate the action is to be taken for the logged in user. - For all endpoints that implement pagination via the `per_page` parameter:    - Maximum items per page: 200 (requests exceeding this will be silently truncated)    - Default value if a paged API requires a `per_page` parameter and it is not provided: 60  ## Authentication    There are multiple ways to authenticate against the Mattermost API.    All examples assume there is a Mattermost instance running at http://localhost:8065.    ### Session Token    Make an HTTP POST to `your-mattermost-url/api/v4/users/login` with a JSON   body indicating the user's `login_id`, `password` and optionally the MFA   `token`. The `login_id` can be an email, username or an AD/LDAP ID   depending on the system's configuration.    ```bash   curl -i -d '{\"login_id\":\"someone@nowhere.com\",\"password\":\"thisisabadpassword\"}' http://localhost:8065/api/v4/users/login   ```    NOTE: If you're running cURL on windows, you will have to change the single quotes to double quotes, and escape the inner double quotes with backslash, like below:     ```bash   curl -i -d \"{\\\"login_id\\\":\\\"someone@nowhere.com\\\",\\\"password\\\":\\\"thisisabadpassword\\\"}\" http://localhost:8065/api/v4/users/login   ```    If successful, the response will contain a `Token` header and a user object in the body.    ```http   HTTP/1.1 200 OK   Content-Type: application/json   Permissions-Policy:   Referrer-Policy: no-referrer   Token: ckh3t4knu3fzujt76o57f5jo4w   Vary: Origin   Vary: Accept-Encoding   X-Content-Type-Options: nosniff   X-Request-Id: bk3uzm335jr9tnoh4mcsybmmjr   X-Version-Id: 10.6.0.13685270376.215f100adf6ccda09afcaaa84ac4bfbd.true   Date: Fri, 28 Mar 2025 09:33:22 GMT   Content-Length: 796    {{user object as json}}   ```    Include the `Token` as part of the `Authorization` header on your future API requests with the `Bearer` method.    ```bash   curl -i -H 'Authorization: Bearer ckh3t4knu3fzujt76o57f5jo4w' http://localhost:8065/api/v4/users/me   ```   Alternatively, include the `Token` as your `MMAUTHTOKEN` cookie value on you future API requests:    ```bash   curl -i -H 'Cookie: MMAUTHTOKEN=ckh3t4knu3fzujt76o57f5jo4w' http://localhost:8065/api/v4/users/me   ```     You should now be able to access the API as the user you logged in as.     ### Personal Access Tokens    Using [personal access tokens](https://developers.mattermost.com/integrate/reference/personal-access-token/) is very similar to using a session token. The only real difference is that session tokens will expire, while personal access tokens will live until they are manually revoked by the user or an admin.    Just like session tokens, include the personal access token as part of the `Authorization` header in your requests using the `Bearer` method. Assuming our personal access token is `9xuqwrwgstrb3mzrxb83nb357a`, we could use it as shown below.    ```bash   curl -i -H 'Authorization: Bearer 9xuqwrwgstrb3mzrxb83nb357a' http://localhost:8065/api/v4/users/me   ```  ## Rate Limiting   Whenever you make an HTTP request to the Mattermost API you might notice   the following headers included in the response:    ```http   X-Ratelimit-Limit: 10   X-Ratelimit-Remaining: 9   X-Ratelimit-Reset: 1441983590   ```     These headers are telling you your current rate limit status.     | Header                  | Description                                                        |   |:- -- -- -- -- -- -- -- -- -- -- --|:- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --|   | X-Ratelimit-Limit      | The maximum number of requests you can make per second.            |   | X-Ratelimit-Remaining  | The number of requests remaining in the current window.            |   | X-Ratelimit-Reset      | The remaining UTC epoch seconds before the rate limit resets.      |    If you exceed your rate limit for a window you will receive the following error in the body of the response:    ```http   HTTP/1.1 429 Too Many Requests   Date: Tue, 10 Sep 2015 11:20:28 GMT   X-RateLimit-Limit: 10   X-RateLimit-Remaining: 0   X-RateLimit-Reset: 1    limit exceeded   ```  ## Error Handling    All errors will return an appropriate HTTP response code along with the   following JSON body:    ```json   {       \"id\": \"the.error.id\",       \"message\": \"Something went wrong\", // the reason for the error       \"request_id\": \"\", // the ID of the request       \"status_code\": 0, // the HTTP status code       \"is_oauth\": false // whether the error is OAuth specific   }    ```  ## WebSocket  In addition to the HTTP RESTful web service, Mattermost also offers a WebSocket event delivery system and some API functionality.   To connect to the WebSocket follow the standard opening handshake as [defined by the RFC specification](https://tools.ietf.org/html/rfc6455#section-1.3) to the `/api/v4/websocket` endpoint of Mattermost.   ### Authentication    The Mattermost WebSocket can be authenticated using [the standard API authentication methods](/#/#authentication) (by a cookie or with an explicit Authorization header) or through an authentication challenge. If you're authenticating from a browser and have logged in with the Mattermost API, your authentication cookie should already be set. This is how the Mattermost webapp authenticates with the WebSocket.    To authenticate with an authentication challenge, first connect the WebSocket and then send the following JSON over the connection:     ```json   {     \"seq\": 1,     \"action\": \"authentication_challenge\",     \"data\": {       \"token\": \"mattermosttokengoeshere\"     }   }   ```    If successful, you will receive a standard OK response over the WebSocket connection:     ```json   {     \"status\": \"OK\",     \"seq_reply\": 1   }   ```    Once successfully authenticated, the server will pass a `hello` WebSocket event containing server version over the connection.  ### Websocket Events    WebSocket events are primarily used to alert the client to changes in Mattermost, such as delivering new posts or alerting the client that another user is typing in a channel.    Events on the WebSocket will have the form:    ```json   {     \"event\": \"hello\",     \"data\": {       \"server_version\": \"3.6.0.1451.1c38da627ebb4e3635677db6939e9195\"     },     \"broadcast\":{       \"omit_users\": null,       \"user_id\": \"ay5sq51sebfh58ktrce5ijtcwy\",       \"channel_id\": \"\",       \"team_id\": \"\"     },     \"seq\": 0   }   ```    The `event` field indicates the event type, `data` contains any data relevant to the event and `broadcast` contains information about who the event was sent to. For example, the above example has `user_id` set to \"ay5sq51sebfh58ktrce5ijtcwy\" meaning that only the user with that ID received this event broadcast. The `omit_users` field can contain an array of user IDs that were specifically omitted from receiving the event.    The list of Mattermost WebSocket events are:    - added_to_team   - authentication_challenge   - channel_converted   - channel_created   - channel_deleted   - channel_member_updated   - channel_updated   - channel_viewed   - config_changed   - delete_team   - direct_added   - emoji_added   - ephemeral_message   - group_added   - hello   - leave_team   - license_changed   - memberrole_updated   - new_user   - plugin_disabled   - plugin_enabled   - plugin_statuses_changed   - post_deleted   - post_edited   - post_unread   - posted   - preference_changed   - preferences_changed   - preferences_deleted   - reaction_added   - reaction_removed   - response   - role_updated   - status_change   - typing   - update_team   - user_added   - user_removed   - user_role_updated   - user_updated   - dialog_opened   - thread_updated   - thread_follow_changed   - thread_read_changed  ### Websocket API    Mattermost has some basic support for WebSocket APIs. A connected WebSocket can make requests by sending the following over the connection:    ```json   {     \"action\": \"user_typing\",     \"seq\": 2,     \"data\": {       \"channel_id\": \"nhze199c4j87ped4wannrjdt9c\",       \"parent_id\": \"\"     }   }   ```    This is an example of making a `user_typing` request, with the purpose of alerting the server that the connected client has begun typing in a channel or thread. The `action` field indicates what is being requested, and performs a similar duty as the route in a HTTP API. The `data` field is used to add any additional data along with the request. The server supports binary websocket messages as well in case the client has such a requirement.    The `seq` or sequence number is set by the client and should be incremented with every use. It is used to distinguish responses to requests that come down the WebSocket. For example, a standard response to the above request would be:     ```json   {     \"status\": \"OK\",     \"seq_reply\": 2   }   ```    Notice `seq_reply` is 2, matching the `seq` of the original request. Using this a client can distinguish which request the response is meant for.    If there was any information to respond with, it would be encapsulated in a `data` field.    In the case of an error, the response would be:     ```json   {     \"status\": \"FAIL\",     \"seq_reply\": 2,     \"error\": {       \"id\": \"some.error.id.here\",       \"message\": \"Some error message here\"     }   }   ```     The list of WebSocket API actions is:    - user_typing   - get_statuses   - get_statuses_by_ids     To see how these actions work, please refer to either the [Golang WebSocket driver](https://github.com/mattermost/mattermost/blob/master/server/public/model/websocket_client.go) or our [JavaScript WebSocket driver](https://github.com/mattermost/mattermost/blob/master/webapp/platform/client/src/websocket.ts).  ## Drivers   The easiest way to interact with the Mattermost Web Service API is through   a language specific driver.    ### Official Drivers    * Mattermost JavaScript/TypeScript Driver     * [NPM](https://www.npmjs.com/package/@mattermost/client)     * [Source](https://github.com/mattermost/mattermost/tree/master/webapp/platform/client)    * [Mattermost Golang Driver](https://pkg.go.dev/github.com/mattermost/mattermost/server/public/model#Client4)    ### Community-built Drivers    For community-built drivers and API wrappers, see [our app directory](https://mattermost.com/marketplace-category/mattermost-developers-tools/).  ## Support Mattermost core committers work with the community to keep the API documentation up-to-date. If you have questions on API routes not listed in this reference, you can: - [Join the Mattermost community server](https://community.mattermost.com) to ask questions in the Developers channel - Contact us at feedback@mattermost.com  [Bug reports](https://github.com/mattermost/mattermost/issues) in the documentation or the API are also welcome, as are pull requests to fix the issues.  ## Contributing When you have answers to API questions not addressed in our documentation we ask you to consider making a pull request to improve our reference. Small and large changes are all welcome.  We also have [Help Wanted tickets](https://github.com/mattermost/mattermost/issues?q=is%3Aopen+is%3Aissue+label%3AArea%2FAPI) available for community members who would like to help others more easily use the APIs. We acknowledge everyone's contribution in the [release notes of our next version](https://docs.mattermost.com/administration/changelog.html#contributors).  The source code for this API reference is hosted at https://github.com/mattermost/mattermost/tree/master/api. 
 *
 * The version of the OpenAPI document: 4.0.0
 * Generated by: https://github.com/openapitools/openapi-generator.git
 */


using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using MattermostClient.Net.Client;
using MattermostClient.Net.Model;

namespace MattermostClient.Net.Api
{

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IRemoteClustersApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Accept a remote cluster invite code.
        /// </summary>
        /// <remarks>
        /// Accepts a remote cluster invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="acceptRemoteClusterInviteRequest"> (optional)</param>
        /// <returns>RemoteCluster</returns>
        RemoteCluster AcceptRemoteClusterInvite(AcceptRemoteClusterInviteRequest? acceptRemoteClusterInviteRequest = default);

        /// <summary>
        /// Accept a remote cluster invite code.
        /// </summary>
        /// <remarks>
        /// Accepts a remote cluster invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="acceptRemoteClusterInviteRequest"> (optional)</param>
        /// <returns>ApiResponse of RemoteCluster</returns>
        ApiResponse<RemoteCluster> AcceptRemoteClusterInviteWithHttpInfo(AcceptRemoteClusterInviteRequest? acceptRemoteClusterInviteRequest = default);
        /// <summary>
        /// Create a new remote cluster.
        /// </summary>
        /// <remarks>
        /// Create a new remote cluster and generate an invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createRemoteClusterRequest"> (optional)</param>
        /// <returns>CreateRemoteCluster201Response</returns>
        CreateRemoteCluster201Response CreateRemoteCluster(CreateRemoteClusterRequest? createRemoteClusterRequest = default);

        /// <summary>
        /// Create a new remote cluster.
        /// </summary>
        /// <remarks>
        /// Create a new remote cluster and generate an invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createRemoteClusterRequest"> (optional)</param>
        /// <returns>ApiResponse of CreateRemoteCluster201Response</returns>
        ApiResponse<CreateRemoteCluster201Response> CreateRemoteClusterWithHttpInfo(CreateRemoteClusterRequest? createRemoteClusterRequest = default);
        /// <summary>
        /// Delete a remote cluster.
        /// </summary>
        /// <remarks>
        /// Deletes a Remote Cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <returns></returns>
        void DeleteRemoteCluster(string remoteId);

        /// <summary>
        /// Delete a remote cluster.
        /// </summary>
        /// <remarks>
        /// Deletes a Remote Cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> DeleteRemoteClusterWithHttpInfo(string remoteId);
        /// <summary>
        /// Generate invite code.
        /// </summary>
        /// <remarks>
        /// Generates an invite code for a given remote cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="generateRemoteClusterInviteRequest"> (optional)</param>
        /// <returns>string</returns>
        string GenerateRemoteClusterInvite(GenerateRemoteClusterInviteRequest? generateRemoteClusterInviteRequest = default);

        /// <summary>
        /// Generate invite code.
        /// </summary>
        /// <remarks>
        /// Generates an invite code for a given remote cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="generateRemoteClusterInviteRequest"> (optional)</param>
        /// <returns>ApiResponse of string</returns>
        ApiResponse<string> GenerateRemoteClusterInviteWithHttpInfo(GenerateRemoteClusterInviteRequest? generateRemoteClusterInviteRequest = default);
        /// <summary>
        /// Get a remote cluster.
        /// </summary>
        /// <remarks>
        /// Get the Remote Cluster details from the provided id string.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <returns>RemoteCluster</returns>
        RemoteCluster GetRemoteCluster(string remoteId);

        /// <summary>
        /// Get a remote cluster.
        /// </summary>
        /// <remarks>
        /// Get the Remote Cluster details from the provided id string.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <returns>ApiResponse of RemoteCluster</returns>
        ApiResponse<RemoteCluster> GetRemoteClusterWithHttpInfo(string remoteId);
        /// <summary>
        /// Get a list of remote clusters.
        /// </summary>
        /// <remarks>
        /// Get a list of remote clusters.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of remote clusters per page (optional)</param>
        /// <param name="excludeOffline">Exclude offline remote clusters (optional)</param>
        /// <param name="inChannel">Select remote clusters in channel (optional)</param>
        /// <param name="notInChannel">Select remote clusters not in this channel (optional)</param>
        /// <param name="onlyConfirmed">Select only remote clusters already confirmed (optional)</param>
        /// <param name="onlyPlugins">Select only remote clusters that belong to a plugin (optional)</param>
        /// <param name="excludePlugins">Select only remote clusters that don&#39;t belong to a plugin (optional)</param>
        /// <param name="includeDeleted">Include those remote clusters that have been deleted (optional)</param>
        /// <returns>List&lt;RemoteCluster&gt;</returns>
        List<RemoteCluster> GetRemoteClusters(int? page = default, int? perPage = default, bool? excludeOffline = default, string? inChannel = default, string? notInChannel = default, bool? onlyConfirmed = default, bool? onlyPlugins = default, bool? excludePlugins = default, bool? includeDeleted = default);

        /// <summary>
        /// Get a list of remote clusters.
        /// </summary>
        /// <remarks>
        /// Get a list of remote clusters.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of remote clusters per page (optional)</param>
        /// <param name="excludeOffline">Exclude offline remote clusters (optional)</param>
        /// <param name="inChannel">Select remote clusters in channel (optional)</param>
        /// <param name="notInChannel">Select remote clusters not in this channel (optional)</param>
        /// <param name="onlyConfirmed">Select only remote clusters already confirmed (optional)</param>
        /// <param name="onlyPlugins">Select only remote clusters that belong to a plugin (optional)</param>
        /// <param name="excludePlugins">Select only remote clusters that don&#39;t belong to a plugin (optional)</param>
        /// <param name="includeDeleted">Include those remote clusters that have been deleted (optional)</param>
        /// <returns>ApiResponse of List&lt;RemoteCluster&gt;</returns>
        ApiResponse<List<RemoteCluster>> GetRemoteClustersWithHttpInfo(int? page = default, int? perPage = default, bool? excludeOffline = default, string? inChannel = default, string? notInChannel = default, bool? onlyConfirmed = default, bool? onlyPlugins = default, bool? excludePlugins = default, bool? includeDeleted = default);
        /// <summary>
        /// Patch a remote cluster.
        /// </summary>
        /// <remarks>
        /// Partially update a Remote Cluster by providing only the fields you want to update. Ommited fields will not be updated.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="patchRemoteClusterRequest"> (optional)</param>
        /// <returns>RemoteCluster</returns>
        RemoteCluster PatchRemoteCluster(string remoteId, PatchRemoteClusterRequest? patchRemoteClusterRequest = default);

        /// <summary>
        /// Patch a remote cluster.
        /// </summary>
        /// <remarks>
        /// Partially update a Remote Cluster by providing only the fields you want to update. Ommited fields will not be updated.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="patchRemoteClusterRequest"> (optional)</param>
        /// <returns>ApiResponse of RemoteCluster</returns>
        ApiResponse<RemoteCluster> PatchRemoteClusterWithHttpInfo(string remoteId, PatchRemoteClusterRequest? patchRemoteClusterRequest = default);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IRemoteClustersApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Accept a remote cluster invite code.
        /// </summary>
        /// <remarks>
        /// Accepts a remote cluster invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="acceptRemoteClusterInviteRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RemoteCluster</returns>
        System.Threading.Tasks.Task<RemoteCluster> AcceptRemoteClusterInviteAsync(AcceptRemoteClusterInviteRequest? acceptRemoteClusterInviteRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Accept a remote cluster invite code.
        /// </summary>
        /// <remarks>
        /// Accepts a remote cluster invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="acceptRemoteClusterInviteRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RemoteCluster)</returns>
        System.Threading.Tasks.Task<ApiResponse<RemoteCluster>> AcceptRemoteClusterInviteWithHttpInfoAsync(AcceptRemoteClusterInviteRequest? acceptRemoteClusterInviteRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a new remote cluster.
        /// </summary>
        /// <remarks>
        /// Create a new remote cluster and generate an invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createRemoteClusterRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CreateRemoteCluster201Response</returns>
        System.Threading.Tasks.Task<CreateRemoteCluster201Response> CreateRemoteClusterAsync(CreateRemoteClusterRequest? createRemoteClusterRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a new remote cluster.
        /// </summary>
        /// <remarks>
        /// Create a new remote cluster and generate an invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createRemoteClusterRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CreateRemoteCluster201Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<CreateRemoteCluster201Response>> CreateRemoteClusterWithHttpInfoAsync(CreateRemoteClusterRequest? createRemoteClusterRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a remote cluster.
        /// </summary>
        /// <remarks>
        /// Deletes a Remote Cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task DeleteRemoteClusterAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a remote cluster.
        /// </summary>
        /// <remarks>
        /// Deletes a Remote Cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> DeleteRemoteClusterWithHttpInfoAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate invite code.
        /// </summary>
        /// <remarks>
        /// Generates an invite code for a given remote cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="generateRemoteClusterInviteRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of string</returns>
        System.Threading.Tasks.Task<string> GenerateRemoteClusterInviteAsync(GenerateRemoteClusterInviteRequest? generateRemoteClusterInviteRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Generate invite code.
        /// </summary>
        /// <remarks>
        /// Generates an invite code for a given remote cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="generateRemoteClusterInviteRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (string)</returns>
        System.Threading.Tasks.Task<ApiResponse<string>> GenerateRemoteClusterInviteWithHttpInfoAsync(GenerateRemoteClusterInviteRequest? generateRemoteClusterInviteRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a remote cluster.
        /// </summary>
        /// <remarks>
        /// Get the Remote Cluster details from the provided id string.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RemoteCluster</returns>
        System.Threading.Tasks.Task<RemoteCluster> GetRemoteClusterAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a remote cluster.
        /// </summary>
        /// <remarks>
        /// Get the Remote Cluster details from the provided id string.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RemoteCluster)</returns>
        System.Threading.Tasks.Task<ApiResponse<RemoteCluster>> GetRemoteClusterWithHttpInfoAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a list of remote clusters.
        /// </summary>
        /// <remarks>
        /// Get a list of remote clusters.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of remote clusters per page (optional)</param>
        /// <param name="excludeOffline">Exclude offline remote clusters (optional)</param>
        /// <param name="inChannel">Select remote clusters in channel (optional)</param>
        /// <param name="notInChannel">Select remote clusters not in this channel (optional)</param>
        /// <param name="onlyConfirmed">Select only remote clusters already confirmed (optional)</param>
        /// <param name="onlyPlugins">Select only remote clusters that belong to a plugin (optional)</param>
        /// <param name="excludePlugins">Select only remote clusters that don&#39;t belong to a plugin (optional)</param>
        /// <param name="includeDeleted">Include those remote clusters that have been deleted (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;RemoteCluster&gt;</returns>
        System.Threading.Tasks.Task<List<RemoteCluster>> GetRemoteClustersAsync(int? page = default, int? perPage = default, bool? excludeOffline = default, string? inChannel = default, string? notInChannel = default, bool? onlyConfirmed = default, bool? onlyPlugins = default, bool? excludePlugins = default, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a list of remote clusters.
        /// </summary>
        /// <remarks>
        /// Get a list of remote clusters.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of remote clusters per page (optional)</param>
        /// <param name="excludeOffline">Exclude offline remote clusters (optional)</param>
        /// <param name="inChannel">Select remote clusters in channel (optional)</param>
        /// <param name="notInChannel">Select remote clusters not in this channel (optional)</param>
        /// <param name="onlyConfirmed">Select only remote clusters already confirmed (optional)</param>
        /// <param name="onlyPlugins">Select only remote clusters that belong to a plugin (optional)</param>
        /// <param name="excludePlugins">Select only remote clusters that don&#39;t belong to a plugin (optional)</param>
        /// <param name="includeDeleted">Include those remote clusters that have been deleted (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;RemoteCluster&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<RemoteCluster>>> GetRemoteClustersWithHttpInfoAsync(int? page = default, int? perPage = default, bool? excludeOffline = default, string? inChannel = default, string? notInChannel = default, bool? onlyConfirmed = default, bool? onlyPlugins = default, bool? excludePlugins = default, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch a remote cluster.
        /// </summary>
        /// <remarks>
        /// Partially update a Remote Cluster by providing only the fields you want to update. Ommited fields will not be updated.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="patchRemoteClusterRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RemoteCluster</returns>
        System.Threading.Tasks.Task<RemoteCluster> PatchRemoteClusterAsync(string remoteId, PatchRemoteClusterRequest? patchRemoteClusterRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Patch a remote cluster.
        /// </summary>
        /// <remarks>
        /// Partially update a Remote Cluster by providing only the fields you want to update. Ommited fields will not be updated.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="patchRemoteClusterRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RemoteCluster)</returns>
        System.Threading.Tasks.Task<ApiResponse<RemoteCluster>> PatchRemoteClusterWithHttpInfoAsync(string remoteId, PatchRemoteClusterRequest? patchRemoteClusterRequest = default, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IRemoteClustersApi : IRemoteClustersApiSync, IRemoteClustersApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class RemoteClustersApi : IDisposable, IRemoteClustersApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoteClustersApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public RemoteClustersApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoteClustersApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public RemoteClustersApi(string basePath)
        {
            this.Configuration = MattermostClient.Net.Client.Configuration.MergeConfigurations(
                MattermostClient.Net.Client.GlobalConfiguration.Instance,
                new MattermostClient.Net.Client.Configuration { BasePath = basePath }
            );
            this.ApiClient = new MattermostClient.Net.Client.ApiClient(this.Configuration.BasePath);
            this.Client =  this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            this.ExceptionFactory = MattermostClient.Net.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoteClustersApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public RemoteClustersApi(MattermostClient.Net.Client.Configuration configuration)
        {
            if (configuration == null) throw new ArgumentNullException("configuration");

            this.Configuration = MattermostClient.Net.Client.Configuration.MergeConfigurations(
                MattermostClient.Net.Client.GlobalConfiguration.Instance,
                configuration
            );
            this.ApiClient = new MattermostClient.Net.Client.ApiClient(this.Configuration.BasePath);
            this.Client = this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            ExceptionFactory = MattermostClient.Net.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoteClustersApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public RemoteClustersApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoteClustersApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public RemoteClustersApi(HttpClient client, string basePath, HttpClientHandler handler = null)
        {
            if (client == null) throw new ArgumentNullException("client");

            this.Configuration = MattermostClient.Net.Client.Configuration.MergeConfigurations(
                MattermostClient.Net.Client.GlobalConfiguration.Instance,
                new MattermostClient.Net.Client.Configuration { BasePath = basePath }
            );
            this.ApiClient = new MattermostClient.Net.Client.ApiClient(client, this.Configuration.BasePath, handler);
            this.Client =  this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            this.ExceptionFactory = MattermostClient.Net.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoteClustersApi"/> class using Configuration object.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public RemoteClustersApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
        {
            if (configuration == null) throw new ArgumentNullException("configuration");
            if (client == null) throw new ArgumentNullException("client");

            this.Configuration = MattermostClient.Net.Client.Configuration.MergeConfigurations(
                MattermostClient.Net.Client.GlobalConfiguration.Instance,
                configuration
            );
            this.ApiClient = new MattermostClient.Net.Client.ApiClient(client, this.Configuration.BasePath, handler);
            this.Client = this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            ExceptionFactory = MattermostClient.Net.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoteClustersApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public RemoteClustersApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
        {
            if (client == null) throw new ArgumentNullException("client");
            if (asyncClient == null) throw new ArgumentNullException("asyncClient");
            if (configuration == null) throw new ArgumentNullException("configuration");

            this.Client = client;
            this.AsynchronousClient = asyncClient;
            this.Configuration = configuration;
            this.ExceptionFactory = MattermostClient.Net.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Disposes resources if they were created by us
        /// </summary>
        public void Dispose()
        {
            this.ApiClient?.Dispose();
        }

        /// <summary>
        /// Holds the ApiClient if created
        /// </summary>
        public MattermostClient.Net.Client.ApiClient ApiClient { get; set; } = null;

        /// <summary>
        /// The client for accessing this underlying API asynchronously.
        /// </summary>
        public MattermostClient.Net.Client.IAsynchronousClient AsynchronousClient { get; set; }

        /// <summary>
        /// The client for accessing this underlying API synchronously.
        /// </summary>
        public MattermostClient.Net.Client.ISynchronousClient Client { get; set; }

        /// <summary>
        /// Gets the base path of the API client.
        /// </summary>
        /// <value>The base path</value>
        public string GetBasePath()
        {
            return this.Configuration.BasePath;
        }

        /// <summary>
        /// Gets or sets the configuration object
        /// </summary>
        /// <value>An instance of the Configuration</value>
        public MattermostClient.Net.Client.IReadableConfiguration Configuration { get; set; }

        /// <summary>
        /// Provides a factory method hook for the creation of exceptions.
        /// </summary>
        public MattermostClient.Net.Client.ExceptionFactory ExceptionFactory
        {
            get
            {
                if (_exceptionFactory != null && _exceptionFactory.GetInvocationList().Length > 1)
                {
                    throw new InvalidOperationException("Multicast delegate for ExceptionFactory is unsupported.");
                }
                return _exceptionFactory;
            }
            set { _exceptionFactory = value; }
        }

        /// <summary>
        /// Accept a remote cluster invite code. Accepts a remote cluster invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="acceptRemoteClusterInviteRequest"> (optional)</param>
        /// <returns>RemoteCluster</returns>
        public RemoteCluster AcceptRemoteClusterInvite(AcceptRemoteClusterInviteRequest? acceptRemoteClusterInviteRequest = default)
        {
            MattermostClient.Net.Client.ApiResponse<RemoteCluster> localVarResponse = AcceptRemoteClusterInviteWithHttpInfo(acceptRemoteClusterInviteRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Accept a remote cluster invite code. Accepts a remote cluster invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="acceptRemoteClusterInviteRequest"> (optional)</param>
        /// <returns>ApiResponse of RemoteCluster</returns>
        public MattermostClient.Net.Client.ApiResponse<RemoteCluster> AcceptRemoteClusterInviteWithHttpInfo(AcceptRemoteClusterInviteRequest? acceptRemoteClusterInviteRequest = default)
        {
            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = acceptRemoteClusterInviteRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<RemoteCluster>("/api/v4/remotecluster/accept_invite", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AcceptRemoteClusterInvite", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Accept a remote cluster invite code. Accepts a remote cluster invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="acceptRemoteClusterInviteRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RemoteCluster</returns>
        public async System.Threading.Tasks.Task<RemoteCluster> AcceptRemoteClusterInviteAsync(AcceptRemoteClusterInviteRequest? acceptRemoteClusterInviteRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<RemoteCluster> localVarResponse = await AcceptRemoteClusterInviteWithHttpInfoAsync(acceptRemoteClusterInviteRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Accept a remote cluster invite code. Accepts a remote cluster invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="acceptRemoteClusterInviteRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RemoteCluster)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<RemoteCluster>> AcceptRemoteClusterInviteWithHttpInfoAsync(AcceptRemoteClusterInviteRequest? acceptRemoteClusterInviteRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {

            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = acceptRemoteClusterInviteRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<RemoteCluster>("/api/v4/remotecluster/accept_invite", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AcceptRemoteClusterInvite", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a new remote cluster. Create a new remote cluster and generate an invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createRemoteClusterRequest"> (optional)</param>
        /// <returns>CreateRemoteCluster201Response</returns>
        public CreateRemoteCluster201Response CreateRemoteCluster(CreateRemoteClusterRequest? createRemoteClusterRequest = default)
        {
            MattermostClient.Net.Client.ApiResponse<CreateRemoteCluster201Response> localVarResponse = CreateRemoteClusterWithHttpInfo(createRemoteClusterRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a new remote cluster. Create a new remote cluster and generate an invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createRemoteClusterRequest"> (optional)</param>
        /// <returns>ApiResponse of CreateRemoteCluster201Response</returns>
        public MattermostClient.Net.Client.ApiResponse<CreateRemoteCluster201Response> CreateRemoteClusterWithHttpInfo(CreateRemoteClusterRequest? createRemoteClusterRequest = default)
        {
            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = createRemoteClusterRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<CreateRemoteCluster201Response>("/api/v4/remotecluster", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateRemoteCluster", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a new remote cluster. Create a new remote cluster and generate an invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createRemoteClusterRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CreateRemoteCluster201Response</returns>
        public async System.Threading.Tasks.Task<CreateRemoteCluster201Response> CreateRemoteClusterAsync(CreateRemoteClusterRequest? createRemoteClusterRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<CreateRemoteCluster201Response> localVarResponse = await CreateRemoteClusterWithHttpInfoAsync(createRemoteClusterRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a new remote cluster. Create a new remote cluster and generate an invite code.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createRemoteClusterRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CreateRemoteCluster201Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<CreateRemoteCluster201Response>> CreateRemoteClusterWithHttpInfoAsync(CreateRemoteClusterRequest? createRemoteClusterRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {

            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = createRemoteClusterRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<CreateRemoteCluster201Response>("/api/v4/remotecluster", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateRemoteCluster", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a remote cluster. Deletes a Remote Cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <returns></returns>
        public void DeleteRemoteCluster(string remoteId)
        {
            DeleteRemoteClusterWithHttpInfo(remoteId);
        }

        /// <summary>
        /// Delete a remote cluster. Deletes a Remote Cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> DeleteRemoteClusterWithHttpInfo(string remoteId)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling RemoteClustersApi->DeleteRemoteCluster");

            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("remote_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(remoteId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<Object>("/api/v4/remotecluster/{remote_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteRemoteCluster", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a remote cluster. Deletes a Remote Cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task DeleteRemoteClusterAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default)
        {
            await DeleteRemoteClusterWithHttpInfoAsync(remoteId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Delete a remote cluster. Deletes a Remote Cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> DeleteRemoteClusterWithHttpInfoAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling RemoteClustersApi->DeleteRemoteCluster");


            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("remote_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(remoteId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<Object>("/api/v4/remotecluster/{remote_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteRemoteCluster", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Generate invite code. Generates an invite code for a given remote cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="generateRemoteClusterInviteRequest"> (optional)</param>
        /// <returns>string</returns>
        public string GenerateRemoteClusterInvite(GenerateRemoteClusterInviteRequest? generateRemoteClusterInviteRequest = default)
        {
            MattermostClient.Net.Client.ApiResponse<string> localVarResponse = GenerateRemoteClusterInviteWithHttpInfo(generateRemoteClusterInviteRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Generate invite code. Generates an invite code for a given remote cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="generateRemoteClusterInviteRequest"> (optional)</param>
        /// <returns>ApiResponse of string</returns>
        public MattermostClient.Net.Client.ApiResponse<string> GenerateRemoteClusterInviteWithHttpInfo(GenerateRemoteClusterInviteRequest? generateRemoteClusterInviteRequest = default)
        {
            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = generateRemoteClusterInviteRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<string>("/api/v4/remotecluster/{remote_id}/generate_invite", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GenerateRemoteClusterInvite", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Generate invite code. Generates an invite code for a given remote cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="generateRemoteClusterInviteRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of string</returns>
        public async System.Threading.Tasks.Task<string> GenerateRemoteClusterInviteAsync(GenerateRemoteClusterInviteRequest? generateRemoteClusterInviteRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<string> localVarResponse = await GenerateRemoteClusterInviteWithHttpInfoAsync(generateRemoteClusterInviteRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Generate invite code. Generates an invite code for a given remote cluster.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="generateRemoteClusterInviteRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (string)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<string>> GenerateRemoteClusterInviteWithHttpInfoAsync(GenerateRemoteClusterInviteRequest? generateRemoteClusterInviteRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {

            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = generateRemoteClusterInviteRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<string>("/api/v4/remotecluster/{remote_id}/generate_invite", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GenerateRemoteClusterInvite", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a remote cluster. Get the Remote Cluster details from the provided id string.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <returns>RemoteCluster</returns>
        public RemoteCluster GetRemoteCluster(string remoteId)
        {
            MattermostClient.Net.Client.ApiResponse<RemoteCluster> localVarResponse = GetRemoteClusterWithHttpInfo(remoteId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a remote cluster. Get the Remote Cluster details from the provided id string.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <returns>ApiResponse of RemoteCluster</returns>
        public MattermostClient.Net.Client.ApiResponse<RemoteCluster> GetRemoteClusterWithHttpInfo(string remoteId)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling RemoteClustersApi->GetRemoteCluster");

            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("remote_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(remoteId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<RemoteCluster>("/api/v4/remotecluster/{remote_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetRemoteCluster", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a remote cluster. Get the Remote Cluster details from the provided id string.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RemoteCluster</returns>
        public async System.Threading.Tasks.Task<RemoteCluster> GetRemoteClusterAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<RemoteCluster> localVarResponse = await GetRemoteClusterWithHttpInfoAsync(remoteId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a remote cluster. Get the Remote Cluster details from the provided id string.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RemoteCluster)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<RemoteCluster>> GetRemoteClusterWithHttpInfoAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling RemoteClustersApi->GetRemoteCluster");


            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("remote_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(remoteId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<RemoteCluster>("/api/v4/remotecluster/{remote_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetRemoteCluster", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a list of remote clusters. Get a list of remote clusters.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of remote clusters per page (optional)</param>
        /// <param name="excludeOffline">Exclude offline remote clusters (optional)</param>
        /// <param name="inChannel">Select remote clusters in channel (optional)</param>
        /// <param name="notInChannel">Select remote clusters not in this channel (optional)</param>
        /// <param name="onlyConfirmed">Select only remote clusters already confirmed (optional)</param>
        /// <param name="onlyPlugins">Select only remote clusters that belong to a plugin (optional)</param>
        /// <param name="excludePlugins">Select only remote clusters that don&#39;t belong to a plugin (optional)</param>
        /// <param name="includeDeleted">Include those remote clusters that have been deleted (optional)</param>
        /// <returns>List&lt;RemoteCluster&gt;</returns>
        public List<RemoteCluster> GetRemoteClusters(int? page = default, int? perPage = default, bool? excludeOffline = default, string? inChannel = default, string? notInChannel = default, bool? onlyConfirmed = default, bool? onlyPlugins = default, bool? excludePlugins = default, bool? includeDeleted = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<RemoteCluster>> localVarResponse = GetRemoteClustersWithHttpInfo(page, perPage, excludeOffline, inChannel, notInChannel, onlyConfirmed, onlyPlugins, excludePlugins, includeDeleted);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of remote clusters. Get a list of remote clusters.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of remote clusters per page (optional)</param>
        /// <param name="excludeOffline">Exclude offline remote clusters (optional)</param>
        /// <param name="inChannel">Select remote clusters in channel (optional)</param>
        /// <param name="notInChannel">Select remote clusters not in this channel (optional)</param>
        /// <param name="onlyConfirmed">Select only remote clusters already confirmed (optional)</param>
        /// <param name="onlyPlugins">Select only remote clusters that belong to a plugin (optional)</param>
        /// <param name="excludePlugins">Select only remote clusters that don&#39;t belong to a plugin (optional)</param>
        /// <param name="includeDeleted">Include those remote clusters that have been deleted (optional)</param>
        /// <returns>ApiResponse of List&lt;RemoteCluster&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<RemoteCluster>> GetRemoteClustersWithHttpInfo(int? page = default, int? perPage = default, bool? excludeOffline = default, string? inChannel = default, string? notInChannel = default, bool? onlyConfirmed = default, bool? onlyPlugins = default, bool? excludePlugins = default, bool? includeDeleted = default)
        {
            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (page != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "page", page));
            }
            if (perPage != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "per_page", perPage));
            }
            if (excludeOffline != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_offline", excludeOffline));
            }
            if (inChannel != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "in_channel", inChannel));
            }
            if (notInChannel != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "not_in_channel", notInChannel));
            }
            if (onlyConfirmed != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "only_confirmed", onlyConfirmed));
            }
            if (onlyPlugins != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "only_plugins", onlyPlugins));
            }
            if (excludePlugins != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_plugins", excludePlugins));
            }
            if (includeDeleted != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_deleted", includeDeleted));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<RemoteCluster>>("/api/v4/remotecluster", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetRemoteClusters", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a list of remote clusters. Get a list of remote clusters.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of remote clusters per page (optional)</param>
        /// <param name="excludeOffline">Exclude offline remote clusters (optional)</param>
        /// <param name="inChannel">Select remote clusters in channel (optional)</param>
        /// <param name="notInChannel">Select remote clusters not in this channel (optional)</param>
        /// <param name="onlyConfirmed">Select only remote clusters already confirmed (optional)</param>
        /// <param name="onlyPlugins">Select only remote clusters that belong to a plugin (optional)</param>
        /// <param name="excludePlugins">Select only remote clusters that don&#39;t belong to a plugin (optional)</param>
        /// <param name="includeDeleted">Include those remote clusters that have been deleted (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;RemoteCluster&gt;</returns>
        public async System.Threading.Tasks.Task<List<RemoteCluster>> GetRemoteClustersAsync(int? page = default, int? perPage = default, bool? excludeOffline = default, string? inChannel = default, string? notInChannel = default, bool? onlyConfirmed = default, bool? onlyPlugins = default, bool? excludePlugins = default, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<RemoteCluster>> localVarResponse = await GetRemoteClustersWithHttpInfoAsync(page, perPage, excludeOffline, inChannel, notInChannel, onlyConfirmed, onlyPlugins, excludePlugins, includeDeleted, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of remote clusters. Get a list of remote clusters.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of remote clusters per page (optional)</param>
        /// <param name="excludeOffline">Exclude offline remote clusters (optional)</param>
        /// <param name="inChannel">Select remote clusters in channel (optional)</param>
        /// <param name="notInChannel">Select remote clusters not in this channel (optional)</param>
        /// <param name="onlyConfirmed">Select only remote clusters already confirmed (optional)</param>
        /// <param name="onlyPlugins">Select only remote clusters that belong to a plugin (optional)</param>
        /// <param name="excludePlugins">Select only remote clusters that don&#39;t belong to a plugin (optional)</param>
        /// <param name="includeDeleted">Include those remote clusters that have been deleted (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;RemoteCluster&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<RemoteCluster>>> GetRemoteClustersWithHttpInfoAsync(int? page = default, int? perPage = default, bool? excludeOffline = default, string? inChannel = default, string? notInChannel = default, bool? onlyConfirmed = default, bool? onlyPlugins = default, bool? excludePlugins = default, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {

            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (page != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "page", page));
            }
            if (perPage != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "per_page", perPage));
            }
            if (excludeOffline != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_offline", excludeOffline));
            }
            if (inChannel != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "in_channel", inChannel));
            }
            if (notInChannel != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "not_in_channel", notInChannel));
            }
            if (onlyConfirmed != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "only_confirmed", onlyConfirmed));
            }
            if (onlyPlugins != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "only_plugins", onlyPlugins));
            }
            if (excludePlugins != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_plugins", excludePlugins));
            }
            if (includeDeleted != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_deleted", includeDeleted));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<RemoteCluster>>("/api/v4/remotecluster", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetRemoteClusters", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a remote cluster. Partially update a Remote Cluster by providing only the fields you want to update. Ommited fields will not be updated.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="patchRemoteClusterRequest"> (optional)</param>
        /// <returns>RemoteCluster</returns>
        public RemoteCluster PatchRemoteCluster(string remoteId, PatchRemoteClusterRequest? patchRemoteClusterRequest = default)
        {
            MattermostClient.Net.Client.ApiResponse<RemoteCluster> localVarResponse = PatchRemoteClusterWithHttpInfo(remoteId, patchRemoteClusterRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a remote cluster. Partially update a Remote Cluster by providing only the fields you want to update. Ommited fields will not be updated.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="patchRemoteClusterRequest"> (optional)</param>
        /// <returns>ApiResponse of RemoteCluster</returns>
        public MattermostClient.Net.Client.ApiResponse<RemoteCluster> PatchRemoteClusterWithHttpInfo(string remoteId, PatchRemoteClusterRequest? patchRemoteClusterRequest = default)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling RemoteClustersApi->PatchRemoteCluster");

            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("remote_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(remoteId)); // path parameter
            localVarRequestOptions.Data = patchRemoteClusterRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Patch<RemoteCluster>("/api/v4/remotecluster/{remote_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchRemoteCluster", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a remote cluster. Partially update a Remote Cluster by providing only the fields you want to update. Ommited fields will not be updated.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="patchRemoteClusterRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RemoteCluster</returns>
        public async System.Threading.Tasks.Task<RemoteCluster> PatchRemoteClusterAsync(string remoteId, PatchRemoteClusterRequest? patchRemoteClusterRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<RemoteCluster> localVarResponse = await PatchRemoteClusterWithHttpInfoAsync(remoteId, patchRemoteClusterRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a remote cluster. Partially update a Remote Cluster by providing only the fields you want to update. Ommited fields will not be updated.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="patchRemoteClusterRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RemoteCluster)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<RemoteCluster>> PatchRemoteClusterWithHttpInfoAsync(string remoteId, PatchRemoteClusterRequest? patchRemoteClusterRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling RemoteClustersApi->PatchRemoteCluster");


            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("remote_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(remoteId)); // path parameter
            localVarRequestOptions.Data = patchRemoteClusterRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PatchAsync<RemoteCluster>("/api/v4/remotecluster/{remote_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchRemoteCluster", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
