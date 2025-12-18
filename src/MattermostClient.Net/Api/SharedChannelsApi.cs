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
    public interface ISharedChannelsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Check if user can DM another user in shared channels context
        /// </summary>
        /// <remarks>
        /// Checks if a user can send direct messages to another user, considering shared channel restrictions. This is specifically for shared channels where DMs require direct connections between clusters.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have permission to view the user. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="otherUserId">Other user GUID</param>
        /// <returns>CanUserDirectMessage200Response</returns>
        CanUserDirectMessage200Response CanUserDirectMessage(string userId, string otherUserId);

        /// <summary>
        /// Check if user can DM another user in shared channels context
        /// </summary>
        /// <remarks>
        /// Checks if a user can send direct messages to another user, considering shared channel restrictions. This is specifically for shared channels where DMs require direct connections between clusters.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have permission to view the user. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="otherUserId">Other user GUID</param>
        /// <returns>ApiResponse of CanUserDirectMessage200Response</returns>
        ApiResponse<CanUserDirectMessage200Response> CanUserDirectMessageWithHttpInfo(string userId, string otherUserId);
        /// <summary>
        /// Get all shared channels for team.
        /// </summary>
        /// <remarks>
        /// Get all shared channels for a team.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team Id</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of sharedchannels per page. (optional, default to 0)</param>
        /// <returns>List&lt;SharedChannel&gt;</returns>
        List<SharedChannel> GetAllSharedChannels(string teamId, int? page = default, int? perPage = default);

        /// <summary>
        /// Get all shared channels for team.
        /// </summary>
        /// <remarks>
        /// Get all shared channels for a team.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team Id</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of sharedchannels per page. (optional, default to 0)</param>
        /// <returns>ApiResponse of List&lt;SharedChannel&gt;</returns>
        ApiResponse<List<SharedChannel>> GetAllSharedChannelsWithHttpInfo(string teamId, int? page = default, int? perPage = default);
        /// <summary>
        /// Get remote cluster info by ID for user.
        /// </summary>
        /// <remarks>
        /// Get remote cluster info based on remoteId.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated and user must belong to at least one channel shared with the remote cluster. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <returns>RemoteClusterInfo</returns>
        RemoteClusterInfo GetRemoteClusterInfo(string remoteId);

        /// <summary>
        /// Get remote cluster info by ID for user.
        /// </summary>
        /// <remarks>
        /// Get remote cluster info based on remoteId.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated and user must belong to at least one channel shared with the remote cluster. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <returns>ApiResponse of RemoteClusterInfo</returns>
        ApiResponse<RemoteClusterInfo> GetRemoteClusterInfoWithHttpInfo(string remoteId);
        /// <summary>
        /// Get remote clusters for a shared channel
        /// </summary>
        /// <remarks>
        /// Gets the remote clusters information for a shared channel.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>List&lt;RemoteClusterInfo&gt;</returns>
        List<RemoteClusterInfo> GetSharedChannelRemotes(string channelId);

        /// <summary>
        /// Get remote clusters for a shared channel
        /// </summary>
        /// <remarks>
        /// Gets the remote clusters information for a shared channel.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of List&lt;RemoteClusterInfo&gt;</returns>
        ApiResponse<List<RemoteClusterInfo>> GetSharedChannelRemotesWithHttpInfo(string channelId);
        /// <summary>
        /// Get shared channel remotes by remote cluster.
        /// </summary>
        /// <remarks>
        /// Get a list of the channels shared with a given remote cluster and their status.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="includeUnconfirmed">Include those Shared channel remotes that are unconfirmed (optional)</param>
        /// <param name="excludeConfirmed">Show only those Shared channel remotes that are not confirmed yet (optional)</param>
        /// <param name="excludeHome">Show only those Shared channel remotes that were shared with this server (optional)</param>
        /// <param name="excludeRemote">Show only those Shared channel remotes that were shared from this server (optional)</param>
        /// <param name="includeDeleted">Include those Shared channel remotes that have been deleted (optional)</param>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of shared channels per page (optional)</param>
        /// <returns>List&lt;SharedChannelRemote&gt;</returns>
        List<SharedChannelRemote> GetSharedChannelRemotesByRemoteCluster(string remoteId, bool? includeUnconfirmed = default, bool? excludeConfirmed = default, bool? excludeHome = default, bool? excludeRemote = default, bool? includeDeleted = default, int? page = default, int? perPage = default);

        /// <summary>
        /// Get shared channel remotes by remote cluster.
        /// </summary>
        /// <remarks>
        /// Get a list of the channels shared with a given remote cluster and their status.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="includeUnconfirmed">Include those Shared channel remotes that are unconfirmed (optional)</param>
        /// <param name="excludeConfirmed">Show only those Shared channel remotes that are not confirmed yet (optional)</param>
        /// <param name="excludeHome">Show only those Shared channel remotes that were shared with this server (optional)</param>
        /// <param name="excludeRemote">Show only those Shared channel remotes that were shared from this server (optional)</param>
        /// <param name="includeDeleted">Include those Shared channel remotes that have been deleted (optional)</param>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of shared channels per page (optional)</param>
        /// <returns>ApiResponse of List&lt;SharedChannelRemote&gt;</returns>
        ApiResponse<List<SharedChannelRemote>> GetSharedChannelRemotesByRemoteClusterWithHttpInfo(string remoteId, bool? includeUnconfirmed = default, bool? excludeConfirmed = default, bool? excludeHome = default, bool? excludeRemote = default, bool? includeDeleted = default, int? page = default, int? perPage = default);
        /// <summary>
        /// Invites a remote cluster to a channel.
        /// </summary>
        /// <remarks>
        /// Invites a remote cluster to a channel, sharing the channel if needed. If the remote cluster was already invited to the channel, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to invite the remote cluster to</param>
        /// <returns>StatusOK</returns>
        StatusOK InviteRemoteClusterToChannel(string remoteId, string channelId);

        /// <summary>
        /// Invites a remote cluster to a channel.
        /// </summary>
        /// <remarks>
        /// Invites a remote cluster to a channel, sharing the channel if needed. If the remote cluster was already invited to the channel, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to invite the remote cluster to</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> InviteRemoteClusterToChannelWithHttpInfo(string remoteId, string channelId);
        /// <summary>
        /// Uninvites a remote cluster to a channel.
        /// </summary>
        /// <remarks>
        /// Stops sharing a channel with a remote cluster. If the channel was not shared with the remote, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to uninvite the remote cluster to</param>
        /// <returns>StatusOK</returns>
        StatusOK UninviteRemoteClusterToChannel(string remoteId, string channelId);

        /// <summary>
        /// Uninvites a remote cluster to a channel.
        /// </summary>
        /// <remarks>
        /// Stops sharing a channel with a remote cluster. If the channel was not shared with the remote, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to uninvite the remote cluster to</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> UninviteRemoteClusterToChannelWithHttpInfo(string remoteId, string channelId);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ISharedChannelsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Check if user can DM another user in shared channels context
        /// </summary>
        /// <remarks>
        /// Checks if a user can send direct messages to another user, considering shared channel restrictions. This is specifically for shared channels where DMs require direct connections between clusters.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have permission to view the user. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="otherUserId">Other user GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CanUserDirectMessage200Response</returns>
        System.Threading.Tasks.Task<CanUserDirectMessage200Response> CanUserDirectMessageAsync(string userId, string otherUserId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Check if user can DM another user in shared channels context
        /// </summary>
        /// <remarks>
        /// Checks if a user can send direct messages to another user, considering shared channel restrictions. This is specifically for shared channels where DMs require direct connections between clusters.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have permission to view the user. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="otherUserId">Other user GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CanUserDirectMessage200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<CanUserDirectMessage200Response>> CanUserDirectMessageWithHttpInfoAsync(string userId, string otherUserId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get all shared channels for team.
        /// </summary>
        /// <remarks>
        /// Get all shared channels for a team.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team Id</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of sharedchannels per page. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;SharedChannel&gt;</returns>
        System.Threading.Tasks.Task<List<SharedChannel>> GetAllSharedChannelsAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get all shared channels for team.
        /// </summary>
        /// <remarks>
        /// Get all shared channels for a team.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team Id</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of sharedchannels per page. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;SharedChannel&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<SharedChannel>>> GetAllSharedChannelsWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get remote cluster info by ID for user.
        /// </summary>
        /// <remarks>
        /// Get remote cluster info based on remoteId.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated and user must belong to at least one channel shared with the remote cluster. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RemoteClusterInfo</returns>
        System.Threading.Tasks.Task<RemoteClusterInfo> GetRemoteClusterInfoAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get remote cluster info by ID for user.
        /// </summary>
        /// <remarks>
        /// Get remote cluster info based on remoteId.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated and user must belong to at least one channel shared with the remote cluster. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RemoteClusterInfo)</returns>
        System.Threading.Tasks.Task<ApiResponse<RemoteClusterInfo>> GetRemoteClusterInfoWithHttpInfoAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get remote clusters for a shared channel
        /// </summary>
        /// <remarks>
        /// Gets the remote clusters information for a shared channel.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;RemoteClusterInfo&gt;</returns>
        System.Threading.Tasks.Task<List<RemoteClusterInfo>> GetSharedChannelRemotesAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get remote clusters for a shared channel
        /// </summary>
        /// <remarks>
        /// Gets the remote clusters information for a shared channel.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;RemoteClusterInfo&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<RemoteClusterInfo>>> GetSharedChannelRemotesWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get shared channel remotes by remote cluster.
        /// </summary>
        /// <remarks>
        /// Get a list of the channels shared with a given remote cluster and their status.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="includeUnconfirmed">Include those Shared channel remotes that are unconfirmed (optional)</param>
        /// <param name="excludeConfirmed">Show only those Shared channel remotes that are not confirmed yet (optional)</param>
        /// <param name="excludeHome">Show only those Shared channel remotes that were shared with this server (optional)</param>
        /// <param name="excludeRemote">Show only those Shared channel remotes that were shared from this server (optional)</param>
        /// <param name="includeDeleted">Include those Shared channel remotes that have been deleted (optional)</param>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of shared channels per page (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;SharedChannelRemote&gt;</returns>
        System.Threading.Tasks.Task<List<SharedChannelRemote>> GetSharedChannelRemotesByRemoteClusterAsync(string remoteId, bool? includeUnconfirmed = default, bool? excludeConfirmed = default, bool? excludeHome = default, bool? excludeRemote = default, bool? includeDeleted = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get shared channel remotes by remote cluster.
        /// </summary>
        /// <remarks>
        /// Get a list of the channels shared with a given remote cluster and their status.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="includeUnconfirmed">Include those Shared channel remotes that are unconfirmed (optional)</param>
        /// <param name="excludeConfirmed">Show only those Shared channel remotes that are not confirmed yet (optional)</param>
        /// <param name="excludeHome">Show only those Shared channel remotes that were shared with this server (optional)</param>
        /// <param name="excludeRemote">Show only those Shared channel remotes that were shared from this server (optional)</param>
        /// <param name="includeDeleted">Include those Shared channel remotes that have been deleted (optional)</param>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of shared channels per page (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;SharedChannelRemote&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<SharedChannelRemote>>> GetSharedChannelRemotesByRemoteClusterWithHttpInfoAsync(string remoteId, bool? includeUnconfirmed = default, bool? excludeConfirmed = default, bool? excludeHome = default, bool? excludeRemote = default, bool? includeDeleted = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Invites a remote cluster to a channel.
        /// </summary>
        /// <remarks>
        /// Invites a remote cluster to a channel, sharing the channel if needed. If the remote cluster was already invited to the channel, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to invite the remote cluster to</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> InviteRemoteClusterToChannelAsync(string remoteId, string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Invites a remote cluster to a channel.
        /// </summary>
        /// <remarks>
        /// Invites a remote cluster to a channel, sharing the channel if needed. If the remote cluster was already invited to the channel, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to invite the remote cluster to</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> InviteRemoteClusterToChannelWithHttpInfoAsync(string remoteId, string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Uninvites a remote cluster to a channel.
        /// </summary>
        /// <remarks>
        /// Stops sharing a channel with a remote cluster. If the channel was not shared with the remote, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to uninvite the remote cluster to</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> UninviteRemoteClusterToChannelAsync(string remoteId, string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Uninvites a remote cluster to a channel.
        /// </summary>
        /// <remarks>
        /// Stops sharing a channel with a remote cluster. If the channel was not shared with the remote, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to uninvite the remote cluster to</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> UninviteRemoteClusterToChannelWithHttpInfoAsync(string remoteId, string channelId, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ISharedChannelsApi : ISharedChannelsApiSync, ISharedChannelsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class SharedChannelsApi : IDisposable, ISharedChannelsApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="SharedChannelsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public SharedChannelsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SharedChannelsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public SharedChannelsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="SharedChannelsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public SharedChannelsApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="SharedChannelsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public SharedChannelsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SharedChannelsApi"/> class.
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
        public SharedChannelsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="SharedChannelsApi"/> class using Configuration object.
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
        public SharedChannelsApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="SharedChannelsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public SharedChannelsApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Check if user can DM another user in shared channels context Checks if a user can send direct messages to another user, considering shared channel restrictions. This is specifically for shared channels where DMs require direct connections between clusters.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have permission to view the user. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="otherUserId">Other user GUID</param>
        /// <returns>CanUserDirectMessage200Response</returns>
        public CanUserDirectMessage200Response CanUserDirectMessage(string userId, string otherUserId)
        {
            MattermostClient.Net.Client.ApiResponse<CanUserDirectMessage200Response> localVarResponse = CanUserDirectMessageWithHttpInfo(userId, otherUserId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Check if user can DM another user in shared channels context Checks if a user can send direct messages to another user, considering shared channel restrictions. This is specifically for shared channels where DMs require direct connections between clusters.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have permission to view the user. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="otherUserId">Other user GUID</param>
        /// <returns>ApiResponse of CanUserDirectMessage200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<CanUserDirectMessage200Response> CanUserDirectMessageWithHttpInfo(string userId, string otherUserId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling SharedChannelsApi->CanUserDirectMessage");

            // verify the required parameter 'otherUserId' is set
            if (otherUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'otherUserId' when calling SharedChannelsApi->CanUserDirectMessage");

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

            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("other_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(otherUserId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<CanUserDirectMessage200Response>("/api/v4/sharedchannels/users/{user_id}/can_dm/{other_user_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CanUserDirectMessage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Check if user can DM another user in shared channels context Checks if a user can send direct messages to another user, considering shared channel restrictions. This is specifically for shared channels where DMs require direct connections between clusters.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have permission to view the user. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="otherUserId">Other user GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CanUserDirectMessage200Response</returns>
        public async System.Threading.Tasks.Task<CanUserDirectMessage200Response> CanUserDirectMessageAsync(string userId, string otherUserId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<CanUserDirectMessage200Response> localVarResponse = await CanUserDirectMessageWithHttpInfoAsync(userId, otherUserId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Check if user can DM another user in shared channels context Checks if a user can send direct messages to another user, considering shared channel restrictions. This is specifically for shared channels where DMs require direct connections between clusters.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have permission to view the user. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="otherUserId">Other user GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CanUserDirectMessage200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<CanUserDirectMessage200Response>> CanUserDirectMessageWithHttpInfoAsync(string userId, string otherUserId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling SharedChannelsApi->CanUserDirectMessage");

            // verify the required parameter 'otherUserId' is set
            if (otherUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'otherUserId' when calling SharedChannelsApi->CanUserDirectMessage");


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

            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("other_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(otherUserId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<CanUserDirectMessage200Response>("/api/v4/sharedchannels/users/{user_id}/can_dm/{other_user_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CanUserDirectMessage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get all shared channels for team. Get all shared channels for a team.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team Id</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of sharedchannels per page. (optional, default to 0)</param>
        /// <returns>List&lt;SharedChannel&gt;</returns>
        public List<SharedChannel> GetAllSharedChannels(string teamId, int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<SharedChannel>> localVarResponse = GetAllSharedChannelsWithHttpInfo(teamId, page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get all shared channels for team. Get all shared channels for a team.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team Id</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of sharedchannels per page. (optional, default to 0)</param>
        /// <returns>ApiResponse of List&lt;SharedChannel&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<SharedChannel>> GetAllSharedChannelsWithHttpInfo(string teamId, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling SharedChannelsApi->GetAllSharedChannels");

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

            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            if (page != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "page", page));
            }
            if (perPage != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "per_page", perPage));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<SharedChannel>>("/api/v4/sharedchannels/{team_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAllSharedChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get all shared channels for team. Get all shared channels for a team.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team Id</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of sharedchannels per page. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;SharedChannel&gt;</returns>
        public async System.Threading.Tasks.Task<List<SharedChannel>> GetAllSharedChannelsAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<SharedChannel>> localVarResponse = await GetAllSharedChannelsWithHttpInfoAsync(teamId, page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get all shared channels for team. Get all shared channels for a team.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team Id</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of sharedchannels per page. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;SharedChannel&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<SharedChannel>>> GetAllSharedChannelsWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling SharedChannelsApi->GetAllSharedChannels");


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

            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            if (page != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "page", page));
            }
            if (perPage != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "per_page", perPage));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<SharedChannel>>("/api/v4/sharedchannels/{team_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAllSharedChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get remote cluster info by ID for user. Get remote cluster info based on remoteId.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated and user must belong to at least one channel shared with the remote cluster. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <returns>RemoteClusterInfo</returns>
        public RemoteClusterInfo GetRemoteClusterInfo(string remoteId)
        {
            MattermostClient.Net.Client.ApiResponse<RemoteClusterInfo> localVarResponse = GetRemoteClusterInfoWithHttpInfo(remoteId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get remote cluster info by ID for user. Get remote cluster info based on remoteId.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated and user must belong to at least one channel shared with the remote cluster. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <returns>ApiResponse of RemoteClusterInfo</returns>
        public MattermostClient.Net.Client.ApiResponse<RemoteClusterInfo> GetRemoteClusterInfoWithHttpInfo(string remoteId)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling SharedChannelsApi->GetRemoteClusterInfo");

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
            var localVarResponse = this.Client.Get<RemoteClusterInfo>("/api/v4/sharedchannels/remote_info/{remote_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetRemoteClusterInfo", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get remote cluster info by ID for user. Get remote cluster info based on remoteId.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated and user must belong to at least one channel shared with the remote cluster. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RemoteClusterInfo</returns>
        public async System.Threading.Tasks.Task<RemoteClusterInfo> GetRemoteClusterInfoAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<RemoteClusterInfo> localVarResponse = await GetRemoteClusterInfoWithHttpInfoAsync(remoteId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get remote cluster info by ID for user. Get remote cluster info based on remoteId.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated and user must belong to at least one channel shared with the remote cluster. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Remote Cluster GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RemoteClusterInfo)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<RemoteClusterInfo>> GetRemoteClusterInfoWithHttpInfoAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling SharedChannelsApi->GetRemoteClusterInfo");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<RemoteClusterInfo>("/api/v4/sharedchannels/remote_info/{remote_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetRemoteClusterInfo", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get remote clusters for a shared channel Gets the remote clusters information for a shared channel.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>List&lt;RemoteClusterInfo&gt;</returns>
        public List<RemoteClusterInfo> GetSharedChannelRemotes(string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<List<RemoteClusterInfo>> localVarResponse = GetSharedChannelRemotesWithHttpInfo(channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get remote clusters for a shared channel Gets the remote clusters information for a shared channel.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of List&lt;RemoteClusterInfo&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<RemoteClusterInfo>> GetSharedChannelRemotesWithHttpInfo(string channelId)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling SharedChannelsApi->GetSharedChannelRemotes");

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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<RemoteClusterInfo>>("/api/v4/sharedchannels/{channel_id}/remotes", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSharedChannelRemotes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get remote clusters for a shared channel Gets the remote clusters information for a shared channel.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;RemoteClusterInfo&gt;</returns>
        public async System.Threading.Tasks.Task<List<RemoteClusterInfo>> GetSharedChannelRemotesAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<RemoteClusterInfo>> localVarResponse = await GetSharedChannelRemotesWithHttpInfoAsync(channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get remote clusters for a shared channel Gets the remote clusters information for a shared channel.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;RemoteClusterInfo&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<RemoteClusterInfo>>> GetSharedChannelRemotesWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling SharedChannelsApi->GetSharedChannelRemotes");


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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<RemoteClusterInfo>>("/api/v4/sharedchannels/{channel_id}/remotes", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSharedChannelRemotes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get shared channel remotes by remote cluster. Get a list of the channels shared with a given remote cluster and their status.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="includeUnconfirmed">Include those Shared channel remotes that are unconfirmed (optional)</param>
        /// <param name="excludeConfirmed">Show only those Shared channel remotes that are not confirmed yet (optional)</param>
        /// <param name="excludeHome">Show only those Shared channel remotes that were shared with this server (optional)</param>
        /// <param name="excludeRemote">Show only those Shared channel remotes that were shared from this server (optional)</param>
        /// <param name="includeDeleted">Include those Shared channel remotes that have been deleted (optional)</param>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of shared channels per page (optional)</param>
        /// <returns>List&lt;SharedChannelRemote&gt;</returns>
        public List<SharedChannelRemote> GetSharedChannelRemotesByRemoteCluster(string remoteId, bool? includeUnconfirmed = default, bool? excludeConfirmed = default, bool? excludeHome = default, bool? excludeRemote = default, bool? includeDeleted = default, int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<SharedChannelRemote>> localVarResponse = GetSharedChannelRemotesByRemoteClusterWithHttpInfo(remoteId, includeUnconfirmed, excludeConfirmed, excludeHome, excludeRemote, includeDeleted, page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get shared channel remotes by remote cluster. Get a list of the channels shared with a given remote cluster and their status.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="includeUnconfirmed">Include those Shared channel remotes that are unconfirmed (optional)</param>
        /// <param name="excludeConfirmed">Show only those Shared channel remotes that are not confirmed yet (optional)</param>
        /// <param name="excludeHome">Show only those Shared channel remotes that were shared with this server (optional)</param>
        /// <param name="excludeRemote">Show only those Shared channel remotes that were shared from this server (optional)</param>
        /// <param name="includeDeleted">Include those Shared channel remotes that have been deleted (optional)</param>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of shared channels per page (optional)</param>
        /// <returns>ApiResponse of List&lt;SharedChannelRemote&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<SharedChannelRemote>> GetSharedChannelRemotesByRemoteClusterWithHttpInfo(string remoteId, bool? includeUnconfirmed = default, bool? excludeConfirmed = default, bool? excludeHome = default, bool? excludeRemote = default, bool? includeDeleted = default, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling SharedChannelsApi->GetSharedChannelRemotesByRemoteCluster");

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
            if (includeUnconfirmed != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_unconfirmed", includeUnconfirmed));
            }
            if (excludeConfirmed != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_confirmed", excludeConfirmed));
            }
            if (excludeHome != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_home", excludeHome));
            }
            if (excludeRemote != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_remote", excludeRemote));
            }
            if (includeDeleted != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_deleted", includeDeleted));
            }
            if (page != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "page", page));
            }
            if (perPage != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "per_page", perPage));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<SharedChannelRemote>>("/api/v4/remotecluster/{remote_id}/sharedchannelremotes", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSharedChannelRemotesByRemoteCluster", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get shared channel remotes by remote cluster. Get a list of the channels shared with a given remote cluster and their status.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="includeUnconfirmed">Include those Shared channel remotes that are unconfirmed (optional)</param>
        /// <param name="excludeConfirmed">Show only those Shared channel remotes that are not confirmed yet (optional)</param>
        /// <param name="excludeHome">Show only those Shared channel remotes that were shared with this server (optional)</param>
        /// <param name="excludeRemote">Show only those Shared channel remotes that were shared from this server (optional)</param>
        /// <param name="includeDeleted">Include those Shared channel remotes that have been deleted (optional)</param>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of shared channels per page (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;SharedChannelRemote&gt;</returns>
        public async System.Threading.Tasks.Task<List<SharedChannelRemote>> GetSharedChannelRemotesByRemoteClusterAsync(string remoteId, bool? includeUnconfirmed = default, bool? excludeConfirmed = default, bool? excludeHome = default, bool? excludeRemote = default, bool? includeDeleted = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<SharedChannelRemote>> localVarResponse = await GetSharedChannelRemotesByRemoteClusterWithHttpInfoAsync(remoteId, includeUnconfirmed, excludeConfirmed, excludeHome, excludeRemote, includeDeleted, page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get shared channel remotes by remote cluster. Get a list of the channels shared with a given remote cluster and their status.  ##### Permissions &#x60;manage_secure_connections&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="includeUnconfirmed">Include those Shared channel remotes that are unconfirmed (optional)</param>
        /// <param name="excludeConfirmed">Show only those Shared channel remotes that are not confirmed yet (optional)</param>
        /// <param name="excludeHome">Show only those Shared channel remotes that were shared with this server (optional)</param>
        /// <param name="excludeRemote">Show only those Shared channel remotes that were shared from this server (optional)</param>
        /// <param name="includeDeleted">Include those Shared channel remotes that have been deleted (optional)</param>
        /// <param name="page">The page to select (optional)</param>
        /// <param name="perPage">The number of shared channels per page (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;SharedChannelRemote&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<SharedChannelRemote>>> GetSharedChannelRemotesByRemoteClusterWithHttpInfoAsync(string remoteId, bool? includeUnconfirmed = default, bool? excludeConfirmed = default, bool? excludeHome = default, bool? excludeRemote = default, bool? includeDeleted = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling SharedChannelsApi->GetSharedChannelRemotesByRemoteCluster");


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
            if (includeUnconfirmed != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_unconfirmed", includeUnconfirmed));
            }
            if (excludeConfirmed != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_confirmed", excludeConfirmed));
            }
            if (excludeHome != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_home", excludeHome));
            }
            if (excludeRemote != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_remote", excludeRemote));
            }
            if (includeDeleted != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_deleted", includeDeleted));
            }
            if (page != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "page", page));
            }
            if (perPage != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "per_page", perPage));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<SharedChannelRemote>>("/api/v4/remotecluster/{remote_id}/sharedchannelremotes", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSharedChannelRemotesByRemoteCluster", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Invites a remote cluster to a channel. Invites a remote cluster to a channel, sharing the channel if needed. If the remote cluster was already invited to the channel, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to invite the remote cluster to</param>
        /// <returns>StatusOK</returns>
        public StatusOK InviteRemoteClusterToChannel(string remoteId, string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = InviteRemoteClusterToChannelWithHttpInfo(remoteId, channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Invites a remote cluster to a channel. Invites a remote cluster to a channel, sharing the channel if needed. If the remote cluster was already invited to the channel, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to invite the remote cluster to</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> InviteRemoteClusterToChannelWithHttpInfo(string remoteId, string channelId)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling SharedChannelsApi->InviteRemoteClusterToChannel");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling SharedChannelsApi->InviteRemoteClusterToChannel");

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
            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/remotecluster/{remote_id}/channels/{channel_id}/invite", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("InviteRemoteClusterToChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Invites a remote cluster to a channel. Invites a remote cluster to a channel, sharing the channel if needed. If the remote cluster was already invited to the channel, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to invite the remote cluster to</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> InviteRemoteClusterToChannelAsync(string remoteId, string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await InviteRemoteClusterToChannelWithHttpInfoAsync(remoteId, channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Invites a remote cluster to a channel. Invites a remote cluster to a channel, sharing the channel if needed. If the remote cluster was already invited to the channel, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to invite the remote cluster to</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> InviteRemoteClusterToChannelWithHttpInfoAsync(string remoteId, string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling SharedChannelsApi->InviteRemoteClusterToChannel");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling SharedChannelsApi->InviteRemoteClusterToChannel");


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
            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/remotecluster/{remote_id}/channels/{channel_id}/invite", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("InviteRemoteClusterToChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Uninvites a remote cluster to a channel. Stops sharing a channel with a remote cluster. If the channel was not shared with the remote, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to uninvite the remote cluster to</param>
        /// <returns>StatusOK</returns>
        public StatusOK UninviteRemoteClusterToChannel(string remoteId, string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = UninviteRemoteClusterToChannelWithHttpInfo(remoteId, channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Uninvites a remote cluster to a channel. Stops sharing a channel with a remote cluster. If the channel was not shared with the remote, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to uninvite the remote cluster to</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> UninviteRemoteClusterToChannelWithHttpInfo(string remoteId, string channelId)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling SharedChannelsApi->UninviteRemoteClusterToChannel");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling SharedChannelsApi->UninviteRemoteClusterToChannel");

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
            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/remotecluster/{remote_id}/channels/{channel_id}/uninvite", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UninviteRemoteClusterToChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Uninvites a remote cluster to a channel. Stops sharing a channel with a remote cluster. If the channel was not shared with the remote, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to uninvite the remote cluster to</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> UninviteRemoteClusterToChannelAsync(string remoteId, string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await UninviteRemoteClusterToChannelWithHttpInfoAsync(remoteId, channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Uninvites a remote cluster to a channel. Stops sharing a channel with a remote cluster. If the channel was not shared with the remote, calling this endpoint will have no effect.  ##### Permissions &#x60;manage_shared_channels&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">The remote cluster GUID</param>
        /// <param name="channelId">The channel GUID to uninvite the remote cluster to</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> UninviteRemoteClusterToChannelWithHttpInfoAsync(string remoteId, string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling SharedChannelsApi->UninviteRemoteClusterToChannel");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling SharedChannelsApi->UninviteRemoteClusterToChannel");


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
            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/remotecluster/{remote_id}/channels/{channel_id}/uninvite", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UninviteRemoteClusterToChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
