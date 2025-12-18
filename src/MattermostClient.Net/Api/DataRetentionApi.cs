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
    public interface IDataRetentionApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Add channels to a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Adds channels to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>StatusOK</returns>
        StatusOK AddChannelsToRetentionPolicy(string policyId, List<string> requestBody);

        /// <summary>
        /// Add channels to a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Adds channels to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> AddChannelsToRetentionPolicyWithHttpInfo(string policyId, List<string> requestBody);
        /// <summary>
        /// Add teams to a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Adds teams to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>StatusOK</returns>
        StatusOK AddTeamsToRetentionPolicy(string policyId, List<string> requestBody);

        /// <summary>
        /// Add teams to a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Adds teams to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> AddTeamsToRetentionPolicyWithHttpInfo(string policyId, List<string> requestBody);
        /// <summary>
        /// Create a new granular data retention policy
        /// </summary>
        /// <remarks>
        /// Creates a new granular data retention policy with the specified display name and post duration.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dataRetentionPolicyCreate"></param>
        /// <returns>DataRetentionPolicyWithTeamAndChannelCounts</returns>
        DataRetentionPolicyWithTeamAndChannelCounts CreateDataRetentionPolicy(DataRetentionPolicyCreate dataRetentionPolicyCreate);

        /// <summary>
        /// Create a new granular data retention policy
        /// </summary>
        /// <remarks>
        /// Creates a new granular data retention policy with the specified display name and post duration.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dataRetentionPolicyCreate"></param>
        /// <returns>ApiResponse of DataRetentionPolicyWithTeamAndChannelCounts</returns>
        ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts> CreateDataRetentionPolicyWithHttpInfo(DataRetentionPolicyCreate dataRetentionPolicyCreate);
        /// <summary>
        /// Delete a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Deletes a granular data retention policy.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <returns>StatusOK</returns>
        StatusOK DeleteDataRetentionPolicy(string policyId);

        /// <summary>
        /// Delete a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Deletes a granular data retention policy.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> DeleteDataRetentionPolicyWithHttpInfo(string policyId);
        /// <summary>
        /// Get the policies which are applied to a user&#39;s channels
        /// </summary>
        /// <remarks>
        /// Gets the policies which are applied to the all of the channels to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <returns>RetentionPolicyForChannelList</returns>
        RetentionPolicyForChannelList GetChannelPoliciesForUser(string userId, int? page = default, int? perPage = default);

        /// <summary>
        /// Get the policies which are applied to a user&#39;s channels
        /// </summary>
        /// <remarks>
        /// Gets the policies which are applied to the all of the channels to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of RetentionPolicyForChannelList</returns>
        ApiResponse<RetentionPolicyForChannelList> GetChannelPoliciesForUserWithHttpInfo(string userId, int? page = default, int? perPage = default);
        /// <summary>
        /// Get the channels for a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Gets the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 60)</param>
        /// <returns>List&lt;ChannelWithTeamData&gt;</returns>
        List<ChannelWithTeamData> GetChannelsForRetentionPolicy(string policyId, int? page = default, int? perPage = default);

        /// <summary>
        /// Get the channels for a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Gets the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;ChannelWithTeamData&gt;</returns>
        ApiResponse<List<ChannelWithTeamData>> GetChannelsForRetentionPolicyWithHttpInfo(string policyId, int? page = default, int? perPage = default);
        /// <summary>
        /// Get the granular data retention policies
        /// </summary>
        /// <remarks>
        /// Gets details about the granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <returns>List&lt;DataRetentionPolicyWithTeamAndChannelCounts&gt;</returns>
        List<DataRetentionPolicyWithTeamAndChannelCounts> GetDataRetentionPolicies(int? page = default, int? perPage = default);

        /// <summary>
        /// Get the granular data retention policies
        /// </summary>
        /// <remarks>
        /// Gets details about the granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;DataRetentionPolicyWithTeamAndChannelCounts&gt;</returns>
        ApiResponse<List<DataRetentionPolicyWithTeamAndChannelCounts>> GetDataRetentionPoliciesWithHttpInfo(int? page = default, int? perPage = default);
        /// <summary>
        /// Get the number of granular data retention policies
        /// </summary>
        /// <remarks>
        /// Gets the number of granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>GetDataRetentionPoliciesCount200Response</returns>
        GetDataRetentionPoliciesCount200Response GetDataRetentionPoliciesCount();

        /// <summary>
        /// Get the number of granular data retention policies
        /// </summary>
        /// <remarks>
        /// Gets the number of granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of GetDataRetentionPoliciesCount200Response</returns>
        ApiResponse<GetDataRetentionPoliciesCount200Response> GetDataRetentionPoliciesCountWithHttpInfo();
        /// <summary>
        /// Get the global data retention policy
        /// </summary>
        /// <remarks>
        /// Gets the current global data retention policy details from the server, including what data should be purged and the cutoff times for each data type that should be purged.  __Minimum server version__: 4.3  ##### Permissions Requires an active session but no other permissions.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>GlobalDataRetentionPolicy</returns>
        GlobalDataRetentionPolicy GetDataRetentionPolicy();

        /// <summary>
        /// Get the global data retention policy
        /// </summary>
        /// <remarks>
        /// Gets the current global data retention policy details from the server, including what data should be purged and the cutoff times for each data type that should be purged.  __Minimum server version__: 4.3  ##### Permissions Requires an active session but no other permissions.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of GlobalDataRetentionPolicy</returns>
        ApiResponse<GlobalDataRetentionPolicy> GetDataRetentionPolicyWithHttpInfo();
        /// <summary>
        /// Get a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Gets details about a granular data retention policies by ID.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <returns>DataRetentionPolicyWithTeamAndChannelCounts</returns>
        DataRetentionPolicyWithTeamAndChannelCounts GetDataRetentionPolicyByID(string policyId);

        /// <summary>
        /// Get a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Gets details about a granular data retention policies by ID.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <returns>ApiResponse of DataRetentionPolicyWithTeamAndChannelCounts</returns>
        ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts> GetDataRetentionPolicyByIDWithHttpInfo(string policyId);
        /// <summary>
        /// Get the policies which are applied to a user&#39;s teams
        /// </summary>
        /// <remarks>
        /// Gets the policies which are applied to the all of the teams to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <returns>RetentionPolicyForTeamList</returns>
        RetentionPolicyForTeamList GetTeamPoliciesForUser(string userId, int? page = default, int? perPage = default);

        /// <summary>
        /// Get the policies which are applied to a user&#39;s teams
        /// </summary>
        /// <remarks>
        /// Gets the policies which are applied to the all of the teams to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of RetentionPolicyForTeamList</returns>
        ApiResponse<RetentionPolicyForTeamList> GetTeamPoliciesForUserWithHttpInfo(string userId, int? page = default, int? perPage = default);
        /// <summary>
        /// Get the teams for a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Gets the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <returns>List&lt;Team&gt;</returns>
        List<Team> GetTeamsForRetentionPolicy(string policyId, int? page = default, int? perPage = default);

        /// <summary>
        /// Get the teams for a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Gets the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;Team&gt;</returns>
        ApiResponse<List<Team>> GetTeamsForRetentionPolicyWithHttpInfo(string policyId, int? page = default, int? perPage = default);
        /// <summary>
        /// Patch a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Patches (i.e. replaces the fields of) a granular data retention policy. If any fields are omitted, they will not be changed.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="dataRetentionPolicyWithTeamAndChannelIds"></param>
        /// <returns>DataRetentionPolicyWithTeamAndChannelCounts</returns>
        DataRetentionPolicyWithTeamAndChannelCounts PatchDataRetentionPolicy(string policyId, DataRetentionPolicyWithTeamAndChannelIds dataRetentionPolicyWithTeamAndChannelIds);

        /// <summary>
        /// Patch a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Patches (i.e. replaces the fields of) a granular data retention policy. If any fields are omitted, they will not be changed.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="dataRetentionPolicyWithTeamAndChannelIds"></param>
        /// <returns>ApiResponse of DataRetentionPolicyWithTeamAndChannelCounts</returns>
        ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts> PatchDataRetentionPolicyWithHttpInfo(string policyId, DataRetentionPolicyWithTeamAndChannelIds dataRetentionPolicyWithTeamAndChannelIds);
        /// <summary>
        /// Delete channels from a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Delete channels from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>StatusOK</returns>
        StatusOK RemoveChannelsFromRetentionPolicy(string policyId, List<string> requestBody);

        /// <summary>
        /// Delete channels from a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Delete channels from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> RemoveChannelsFromRetentionPolicyWithHttpInfo(string policyId, List<string> requestBody);
        /// <summary>
        /// Delete teams from a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Delete teams from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>StatusOK</returns>
        StatusOK RemoveTeamsFromRetentionPolicy(string policyId, List<string> requestBody);

        /// <summary>
        /// Delete teams from a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Delete teams from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> RemoveTeamsFromRetentionPolicyWithHttpInfo(string policyId, List<string> requestBody);
        /// <summary>
        /// Search for the channels in a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Searches for the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchChannelsForRetentionPolicyRequest"></param>
        /// <returns>List&lt;ChannelWithTeamData&gt;</returns>
        List<ChannelWithTeamData> SearchChannelsForRetentionPolicy(string policyId, SearchChannelsForRetentionPolicyRequest searchChannelsForRetentionPolicyRequest);

        /// <summary>
        /// Search for the channels in a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Searches for the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchChannelsForRetentionPolicyRequest"></param>
        /// <returns>ApiResponse of List&lt;ChannelWithTeamData&gt;</returns>
        ApiResponse<List<ChannelWithTeamData>> SearchChannelsForRetentionPolicyWithHttpInfo(string policyId, SearchChannelsForRetentionPolicyRequest searchChannelsForRetentionPolicyRequest);
        /// <summary>
        /// Search for the teams in a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Searches for the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchTeamsForRetentionPolicyRequest"></param>
        /// <returns>List&lt;Team&gt;</returns>
        List<Team> SearchTeamsForRetentionPolicy(string policyId, SearchTeamsForRetentionPolicyRequest searchTeamsForRetentionPolicyRequest);

        /// <summary>
        /// Search for the teams in a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Searches for the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchTeamsForRetentionPolicyRequest"></param>
        /// <returns>ApiResponse of List&lt;Team&gt;</returns>
        ApiResponse<List<Team>> SearchTeamsForRetentionPolicyWithHttpInfo(string policyId, SearchTeamsForRetentionPolicyRequest searchTeamsForRetentionPolicyRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IDataRetentionApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Add channels to a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Adds channels to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> AddChannelsToRetentionPolicyAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Add channels to a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Adds channels to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> AddChannelsToRetentionPolicyWithHttpInfoAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add teams to a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Adds teams to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> AddTeamsToRetentionPolicyAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Add teams to a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Adds teams to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> AddTeamsToRetentionPolicyWithHttpInfoAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a new granular data retention policy
        /// </summary>
        /// <remarks>
        /// Creates a new granular data retention policy with the specified display name and post duration.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dataRetentionPolicyCreate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DataRetentionPolicyWithTeamAndChannelCounts</returns>
        System.Threading.Tasks.Task<DataRetentionPolicyWithTeamAndChannelCounts> CreateDataRetentionPolicyAsync(DataRetentionPolicyCreate dataRetentionPolicyCreate, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a new granular data retention policy
        /// </summary>
        /// <remarks>
        /// Creates a new granular data retention policy with the specified display name and post duration.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dataRetentionPolicyCreate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DataRetentionPolicyWithTeamAndChannelCounts)</returns>
        System.Threading.Tasks.Task<ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts>> CreateDataRetentionPolicyWithHttpInfoAsync(DataRetentionPolicyCreate dataRetentionPolicyCreate, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Deletes a granular data retention policy.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> DeleteDataRetentionPolicyAsync(string policyId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Deletes a granular data retention policy.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> DeleteDataRetentionPolicyWithHttpInfoAsync(string policyId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get the policies which are applied to a user&#39;s channels
        /// </summary>
        /// <remarks>
        /// Gets the policies which are applied to the all of the channels to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RetentionPolicyForChannelList</returns>
        System.Threading.Tasks.Task<RetentionPolicyForChannelList> GetChannelPoliciesForUserAsync(string userId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get the policies which are applied to a user&#39;s channels
        /// </summary>
        /// <remarks>
        /// Gets the policies which are applied to the all of the channels to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RetentionPolicyForChannelList)</returns>
        System.Threading.Tasks.Task<ApiResponse<RetentionPolicyForChannelList>> GetChannelPoliciesForUserWithHttpInfoAsync(string userId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get the channels for a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Gets the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelWithTeamData&gt;</returns>
        System.Threading.Tasks.Task<List<ChannelWithTeamData>> GetChannelsForRetentionPolicyAsync(string policyId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get the channels for a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Gets the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelWithTeamData&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ChannelWithTeamData>>> GetChannelsForRetentionPolicyWithHttpInfoAsync(string policyId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get the granular data retention policies
        /// </summary>
        /// <remarks>
        /// Gets details about the granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;DataRetentionPolicyWithTeamAndChannelCounts&gt;</returns>
        System.Threading.Tasks.Task<List<DataRetentionPolicyWithTeamAndChannelCounts>> GetDataRetentionPoliciesAsync(int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get the granular data retention policies
        /// </summary>
        /// <remarks>
        /// Gets details about the granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;DataRetentionPolicyWithTeamAndChannelCounts&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<DataRetentionPolicyWithTeamAndChannelCounts>>> GetDataRetentionPoliciesWithHttpInfoAsync(int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get the number of granular data retention policies
        /// </summary>
        /// <remarks>
        /// Gets the number of granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GetDataRetentionPoliciesCount200Response</returns>
        System.Threading.Tasks.Task<GetDataRetentionPoliciesCount200Response> GetDataRetentionPoliciesCountAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get the number of granular data retention policies
        /// </summary>
        /// <remarks>
        /// Gets the number of granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GetDataRetentionPoliciesCount200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<GetDataRetentionPoliciesCount200Response>> GetDataRetentionPoliciesCountWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get the global data retention policy
        /// </summary>
        /// <remarks>
        /// Gets the current global data retention policy details from the server, including what data should be purged and the cutoff times for each data type that should be purged.  __Minimum server version__: 4.3  ##### Permissions Requires an active session but no other permissions.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GlobalDataRetentionPolicy</returns>
        System.Threading.Tasks.Task<GlobalDataRetentionPolicy> GetDataRetentionPolicyAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get the global data retention policy
        /// </summary>
        /// <remarks>
        /// Gets the current global data retention policy details from the server, including what data should be purged and the cutoff times for each data type that should be purged.  __Minimum server version__: 4.3  ##### Permissions Requires an active session but no other permissions.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GlobalDataRetentionPolicy)</returns>
        System.Threading.Tasks.Task<ApiResponse<GlobalDataRetentionPolicy>> GetDataRetentionPolicyWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Gets details about a granular data retention policies by ID.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DataRetentionPolicyWithTeamAndChannelCounts</returns>
        System.Threading.Tasks.Task<DataRetentionPolicyWithTeamAndChannelCounts> GetDataRetentionPolicyByIDAsync(string policyId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Gets details about a granular data retention policies by ID.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DataRetentionPolicyWithTeamAndChannelCounts)</returns>
        System.Threading.Tasks.Task<ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts>> GetDataRetentionPolicyByIDWithHttpInfoAsync(string policyId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get the policies which are applied to a user&#39;s teams
        /// </summary>
        /// <remarks>
        /// Gets the policies which are applied to the all of the teams to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RetentionPolicyForTeamList</returns>
        System.Threading.Tasks.Task<RetentionPolicyForTeamList> GetTeamPoliciesForUserAsync(string userId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get the policies which are applied to a user&#39;s teams
        /// </summary>
        /// <remarks>
        /// Gets the policies which are applied to the all of the teams to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RetentionPolicyForTeamList)</returns>
        System.Threading.Tasks.Task<ApiResponse<RetentionPolicyForTeamList>> GetTeamPoliciesForUserWithHttpInfoAsync(string userId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get the teams for a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Gets the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Team&gt;</returns>
        System.Threading.Tasks.Task<List<Team>> GetTeamsForRetentionPolicyAsync(string policyId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get the teams for a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Gets the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Team&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Team>>> GetTeamsForRetentionPolicyWithHttpInfoAsync(string policyId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Patches (i.e. replaces the fields of) a granular data retention policy. If any fields are omitted, they will not be changed.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="dataRetentionPolicyWithTeamAndChannelIds"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DataRetentionPolicyWithTeamAndChannelCounts</returns>
        System.Threading.Tasks.Task<DataRetentionPolicyWithTeamAndChannelCounts> PatchDataRetentionPolicyAsync(string policyId, DataRetentionPolicyWithTeamAndChannelIds dataRetentionPolicyWithTeamAndChannelIds, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Patch a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Patches (i.e. replaces the fields of) a granular data retention policy. If any fields are omitted, they will not be changed.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="dataRetentionPolicyWithTeamAndChannelIds"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DataRetentionPolicyWithTeamAndChannelCounts)</returns>
        System.Threading.Tasks.Task<ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts>> PatchDataRetentionPolicyWithHttpInfoAsync(string policyId, DataRetentionPolicyWithTeamAndChannelIds dataRetentionPolicyWithTeamAndChannelIds, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete channels from a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Delete channels from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> RemoveChannelsFromRetentionPolicyAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete channels from a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Delete channels from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> RemoveChannelsFromRetentionPolicyWithHttpInfoAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete teams from a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Delete teams from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> RemoveTeamsFromRetentionPolicyAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete teams from a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Delete teams from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> RemoveTeamsFromRetentionPolicyWithHttpInfoAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search for the channels in a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Searches for the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchChannelsForRetentionPolicyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelWithTeamData&gt;</returns>
        System.Threading.Tasks.Task<List<ChannelWithTeamData>> SearchChannelsForRetentionPolicyAsync(string policyId, SearchChannelsForRetentionPolicyRequest searchChannelsForRetentionPolicyRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search for the channels in a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Searches for the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchChannelsForRetentionPolicyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelWithTeamData&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ChannelWithTeamData>>> SearchChannelsForRetentionPolicyWithHttpInfoAsync(string policyId, SearchChannelsForRetentionPolicyRequest searchChannelsForRetentionPolicyRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search for the teams in a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Searches for the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchTeamsForRetentionPolicyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Team&gt;</returns>
        System.Threading.Tasks.Task<List<Team>> SearchTeamsForRetentionPolicyAsync(string policyId, SearchTeamsForRetentionPolicyRequest searchTeamsForRetentionPolicyRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search for the teams in a granular data retention policy
        /// </summary>
        /// <remarks>
        /// Searches for the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchTeamsForRetentionPolicyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Team&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Team>>> SearchTeamsForRetentionPolicyWithHttpInfoAsync(string policyId, SearchTeamsForRetentionPolicyRequest searchTeamsForRetentionPolicyRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IDataRetentionApi : IDataRetentionApiSync, IDataRetentionApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class DataRetentionApi : IDisposable, IDataRetentionApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataRetentionApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public DataRetentionApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataRetentionApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public DataRetentionApi(string basePath)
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
        /// Initializes a new instance of the <see cref="DataRetentionApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public DataRetentionApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="DataRetentionApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public DataRetentionApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataRetentionApi"/> class.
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
        public DataRetentionApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="DataRetentionApi"/> class using Configuration object.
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
        public DataRetentionApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="DataRetentionApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public DataRetentionApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Add channels to a granular data retention policy Adds channels to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>StatusOK</returns>
        public StatusOK AddChannelsToRetentionPolicy(string policyId, List<string> requestBody)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = AddChannelsToRetentionPolicyWithHttpInfo(policyId, requestBody);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add channels to a granular data retention policy Adds channels to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> AddChannelsToRetentionPolicyWithHttpInfo(string policyId, List<string> requestBody)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->AddChannelsToRetentionPolicy");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling DataRetentionApi->AddChannelsToRetentionPolicy");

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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/data_retention/policies/{policy_id}/channels", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddChannelsToRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Add channels to a granular data retention policy Adds channels to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> AddChannelsToRetentionPolicyAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await AddChannelsToRetentionPolicyWithHttpInfoAsync(policyId, requestBody, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add channels to a granular data retention policy Adds channels to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> AddChannelsToRetentionPolicyWithHttpInfoAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->AddChannelsToRetentionPolicy");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling DataRetentionApi->AddChannelsToRetentionPolicy");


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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/data_retention/policies/{policy_id}/channels", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddChannelsToRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Add teams to a granular data retention policy Adds teams to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>StatusOK</returns>
        public StatusOK AddTeamsToRetentionPolicy(string policyId, List<string> requestBody)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = AddTeamsToRetentionPolicyWithHttpInfo(policyId, requestBody);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add teams to a granular data retention policy Adds teams to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> AddTeamsToRetentionPolicyWithHttpInfo(string policyId, List<string> requestBody)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->AddTeamsToRetentionPolicy");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling DataRetentionApi->AddTeamsToRetentionPolicy");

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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/data_retention/policies/{policy_id}/teams", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddTeamsToRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Add teams to a granular data retention policy Adds teams to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> AddTeamsToRetentionPolicyAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await AddTeamsToRetentionPolicyWithHttpInfoAsync(policyId, requestBody, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add teams to a granular data retention policy Adds teams to a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> AddTeamsToRetentionPolicyWithHttpInfoAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->AddTeamsToRetentionPolicy");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling DataRetentionApi->AddTeamsToRetentionPolicy");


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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/data_retention/policies/{policy_id}/teams", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddTeamsToRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a new granular data retention policy Creates a new granular data retention policy with the specified display name and post duration.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dataRetentionPolicyCreate"></param>
        /// <returns>DataRetentionPolicyWithTeamAndChannelCounts</returns>
        public DataRetentionPolicyWithTeamAndChannelCounts CreateDataRetentionPolicy(DataRetentionPolicyCreate dataRetentionPolicyCreate)
        {
            MattermostClient.Net.Client.ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts> localVarResponse = CreateDataRetentionPolicyWithHttpInfo(dataRetentionPolicyCreate);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a new granular data retention policy Creates a new granular data retention policy with the specified display name and post duration.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dataRetentionPolicyCreate"></param>
        /// <returns>ApiResponse of DataRetentionPolicyWithTeamAndChannelCounts</returns>
        public MattermostClient.Net.Client.ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts> CreateDataRetentionPolicyWithHttpInfo(DataRetentionPolicyCreate dataRetentionPolicyCreate)
        {
            // verify the required parameter 'dataRetentionPolicyCreate' is set
            if (dataRetentionPolicyCreate == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'dataRetentionPolicyCreate' when calling DataRetentionApi->CreateDataRetentionPolicy");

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

            localVarRequestOptions.Data = dataRetentionPolicyCreate;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<DataRetentionPolicyWithTeamAndChannelCounts>("/api/v4/data_retention/policies", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateDataRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a new granular data retention policy Creates a new granular data retention policy with the specified display name and post duration.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dataRetentionPolicyCreate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DataRetentionPolicyWithTeamAndChannelCounts</returns>
        public async System.Threading.Tasks.Task<DataRetentionPolicyWithTeamAndChannelCounts> CreateDataRetentionPolicyAsync(DataRetentionPolicyCreate dataRetentionPolicyCreate, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts> localVarResponse = await CreateDataRetentionPolicyWithHttpInfoAsync(dataRetentionPolicyCreate, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a new granular data retention policy Creates a new granular data retention policy with the specified display name and post duration.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dataRetentionPolicyCreate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DataRetentionPolicyWithTeamAndChannelCounts)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts>> CreateDataRetentionPolicyWithHttpInfoAsync(DataRetentionPolicyCreate dataRetentionPolicyCreate, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'dataRetentionPolicyCreate' is set
            if (dataRetentionPolicyCreate == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'dataRetentionPolicyCreate' when calling DataRetentionApi->CreateDataRetentionPolicy");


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

            localVarRequestOptions.Data = dataRetentionPolicyCreate;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<DataRetentionPolicyWithTeamAndChannelCounts>("/api/v4/data_retention/policies", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateDataRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a granular data retention policy Deletes a granular data retention policy.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <returns>StatusOK</returns>
        public StatusOK DeleteDataRetentionPolicy(string policyId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = DeleteDataRetentionPolicyWithHttpInfo(policyId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a granular data retention policy Deletes a granular data retention policy.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> DeleteDataRetentionPolicyWithHttpInfo(string policyId)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->DeleteDataRetentionPolicy");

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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/data_retention/policies/{policy_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteDataRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a granular data retention policy Deletes a granular data retention policy.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> DeleteDataRetentionPolicyAsync(string policyId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await DeleteDataRetentionPolicyWithHttpInfoAsync(policyId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a granular data retention policy Deletes a granular data retention policy.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> DeleteDataRetentionPolicyWithHttpInfoAsync(string policyId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->DeleteDataRetentionPolicy");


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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/data_retention/policies/{policy_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteDataRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the policies which are applied to a user&#39;s channels Gets the policies which are applied to the all of the channels to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <returns>RetentionPolicyForChannelList</returns>
        public RetentionPolicyForChannelList GetChannelPoliciesForUser(string userId, int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<RetentionPolicyForChannelList> localVarResponse = GetChannelPoliciesForUserWithHttpInfo(userId, page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the policies which are applied to a user&#39;s channels Gets the policies which are applied to the all of the channels to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of RetentionPolicyForChannelList</returns>
        public MattermostClient.Net.Client.ApiResponse<RetentionPolicyForChannelList> GetChannelPoliciesForUserWithHttpInfo(string userId, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling DataRetentionApi->GetChannelPoliciesForUser");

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
            var localVarResponse = this.Client.Get<RetentionPolicyForChannelList>("/api/v4/users/{user_id}/data_retention/channel_policies", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelPoliciesForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the policies which are applied to a user&#39;s channels Gets the policies which are applied to the all of the channels to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RetentionPolicyForChannelList</returns>
        public async System.Threading.Tasks.Task<RetentionPolicyForChannelList> GetChannelPoliciesForUserAsync(string userId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<RetentionPolicyForChannelList> localVarResponse = await GetChannelPoliciesForUserWithHttpInfoAsync(userId, page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the policies which are applied to a user&#39;s channels Gets the policies which are applied to the all of the channels to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RetentionPolicyForChannelList)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<RetentionPolicyForChannelList>> GetChannelPoliciesForUserWithHttpInfoAsync(string userId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling DataRetentionApi->GetChannelPoliciesForUser");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<RetentionPolicyForChannelList>("/api/v4/users/{user_id}/data_retention/channel_policies", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelPoliciesForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the channels for a granular data retention policy Gets the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 60)</param>
        /// <returns>List&lt;ChannelWithTeamData&gt;</returns>
        public List<ChannelWithTeamData> GetChannelsForRetentionPolicy(string policyId, int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelWithTeamData>> localVarResponse = GetChannelsForRetentionPolicyWithHttpInfo(policyId, page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the channels for a granular data retention policy Gets the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;ChannelWithTeamData&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<ChannelWithTeamData>> GetChannelsForRetentionPolicyWithHttpInfo(string policyId, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->GetChannelsForRetentionPolicy");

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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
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
            var localVarResponse = this.Client.Get<List<ChannelWithTeamData>>("/api/v4/data_retention/policies/{policy_id}/channels", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelsForRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the channels for a granular data retention policy Gets the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelWithTeamData&gt;</returns>
        public async System.Threading.Tasks.Task<List<ChannelWithTeamData>> GetChannelsForRetentionPolicyAsync(string policyId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelWithTeamData>> localVarResponse = await GetChannelsForRetentionPolicyWithHttpInfoAsync(policyId, page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the channels for a granular data retention policy Gets the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelWithTeamData&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<ChannelWithTeamData>>> GetChannelsForRetentionPolicyWithHttpInfoAsync(string policyId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->GetChannelsForRetentionPolicy");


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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<ChannelWithTeamData>>("/api/v4/data_retention/policies/{policy_id}/channels", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelsForRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the granular data retention policies Gets details about the granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <returns>List&lt;DataRetentionPolicyWithTeamAndChannelCounts&gt;</returns>
        public List<DataRetentionPolicyWithTeamAndChannelCounts> GetDataRetentionPolicies(int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<DataRetentionPolicyWithTeamAndChannelCounts>> localVarResponse = GetDataRetentionPoliciesWithHttpInfo(page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the granular data retention policies Gets details about the granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;DataRetentionPolicyWithTeamAndChannelCounts&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<DataRetentionPolicyWithTeamAndChannelCounts>> GetDataRetentionPoliciesWithHttpInfo(int? page = default, int? perPage = default)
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

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<DataRetentionPolicyWithTeamAndChannelCounts>>("/api/v4/data_retention/policies", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetDataRetentionPolicies", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the granular data retention policies Gets details about the granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;DataRetentionPolicyWithTeamAndChannelCounts&gt;</returns>
        public async System.Threading.Tasks.Task<List<DataRetentionPolicyWithTeamAndChannelCounts>> GetDataRetentionPoliciesAsync(int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<DataRetentionPolicyWithTeamAndChannelCounts>> localVarResponse = await GetDataRetentionPoliciesWithHttpInfoAsync(page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the granular data retention policies Gets details about the granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;DataRetentionPolicyWithTeamAndChannelCounts&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<DataRetentionPolicyWithTeamAndChannelCounts>>> GetDataRetentionPoliciesWithHttpInfoAsync(int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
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

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<DataRetentionPolicyWithTeamAndChannelCounts>>("/api/v4/data_retention/policies", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetDataRetentionPolicies", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the number of granular data retention policies Gets the number of granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>GetDataRetentionPoliciesCount200Response</returns>
        public GetDataRetentionPoliciesCount200Response GetDataRetentionPoliciesCount()
        {
            MattermostClient.Net.Client.ApiResponse<GetDataRetentionPoliciesCount200Response> localVarResponse = GetDataRetentionPoliciesCountWithHttpInfo();
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the number of granular data retention policies Gets the number of granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of GetDataRetentionPoliciesCount200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<GetDataRetentionPoliciesCount200Response> GetDataRetentionPoliciesCountWithHttpInfo()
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


            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<GetDataRetentionPoliciesCount200Response>("/api/v4/data_retention/policies_count", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetDataRetentionPoliciesCount", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the number of granular data retention policies Gets the number of granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GetDataRetentionPoliciesCount200Response</returns>
        public async System.Threading.Tasks.Task<GetDataRetentionPoliciesCount200Response> GetDataRetentionPoliciesCountAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<GetDataRetentionPoliciesCount200Response> localVarResponse = await GetDataRetentionPoliciesCountWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the number of granular data retention policies Gets the number of granular (i.e. team or channel-specific) data retention policies from the server.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GetDataRetentionPoliciesCount200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<GetDataRetentionPoliciesCount200Response>> GetDataRetentionPoliciesCountWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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


            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<GetDataRetentionPoliciesCount200Response>("/api/v4/data_retention/policies_count", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetDataRetentionPoliciesCount", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the global data retention policy Gets the current global data retention policy details from the server, including what data should be purged and the cutoff times for each data type that should be purged.  __Minimum server version__: 4.3  ##### Permissions Requires an active session but no other permissions.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>GlobalDataRetentionPolicy</returns>
        public GlobalDataRetentionPolicy GetDataRetentionPolicy()
        {
            MattermostClient.Net.Client.ApiResponse<GlobalDataRetentionPolicy> localVarResponse = GetDataRetentionPolicyWithHttpInfo();
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the global data retention policy Gets the current global data retention policy details from the server, including what data should be purged and the cutoff times for each data type that should be purged.  __Minimum server version__: 4.3  ##### Permissions Requires an active session but no other permissions.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of GlobalDataRetentionPolicy</returns>
        public MattermostClient.Net.Client.ApiResponse<GlobalDataRetentionPolicy> GetDataRetentionPolicyWithHttpInfo()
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


            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<GlobalDataRetentionPolicy>("/api/v4/data_retention/policy", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetDataRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the global data retention policy Gets the current global data retention policy details from the server, including what data should be purged and the cutoff times for each data type that should be purged.  __Minimum server version__: 4.3  ##### Permissions Requires an active session but no other permissions.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GlobalDataRetentionPolicy</returns>
        public async System.Threading.Tasks.Task<GlobalDataRetentionPolicy> GetDataRetentionPolicyAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<GlobalDataRetentionPolicy> localVarResponse = await GetDataRetentionPolicyWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the global data retention policy Gets the current global data retention policy details from the server, including what data should be purged and the cutoff times for each data type that should be purged.  __Minimum server version__: 4.3  ##### Permissions Requires an active session but no other permissions.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GlobalDataRetentionPolicy)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<GlobalDataRetentionPolicy>> GetDataRetentionPolicyWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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


            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<GlobalDataRetentionPolicy>("/api/v4/data_retention/policy", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetDataRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a granular data retention policy Gets details about a granular data retention policies by ID.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <returns>DataRetentionPolicyWithTeamAndChannelCounts</returns>
        public DataRetentionPolicyWithTeamAndChannelCounts GetDataRetentionPolicyByID(string policyId)
        {
            MattermostClient.Net.Client.ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts> localVarResponse = GetDataRetentionPolicyByIDWithHttpInfo(policyId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a granular data retention policy Gets details about a granular data retention policies by ID.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <returns>ApiResponse of DataRetentionPolicyWithTeamAndChannelCounts</returns>
        public MattermostClient.Net.Client.ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts> GetDataRetentionPolicyByIDWithHttpInfo(string policyId)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->GetDataRetentionPolicyByID");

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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<DataRetentionPolicyWithTeamAndChannelCounts>("/api/v4/data_retention/policies/{policy_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetDataRetentionPolicyByID", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a granular data retention policy Gets details about a granular data retention policies by ID.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DataRetentionPolicyWithTeamAndChannelCounts</returns>
        public async System.Threading.Tasks.Task<DataRetentionPolicyWithTeamAndChannelCounts> GetDataRetentionPolicyByIDAsync(string policyId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts> localVarResponse = await GetDataRetentionPolicyByIDWithHttpInfoAsync(policyId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a granular data retention policy Gets details about a granular data retention policies by ID.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DataRetentionPolicyWithTeamAndChannelCounts)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts>> GetDataRetentionPolicyByIDWithHttpInfoAsync(string policyId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->GetDataRetentionPolicyByID");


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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<DataRetentionPolicyWithTeamAndChannelCounts>("/api/v4/data_retention/policies/{policy_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetDataRetentionPolicyByID", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the policies which are applied to a user&#39;s teams Gets the policies which are applied to the all of the teams to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <returns>RetentionPolicyForTeamList</returns>
        public RetentionPolicyForTeamList GetTeamPoliciesForUser(string userId, int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<RetentionPolicyForTeamList> localVarResponse = GetTeamPoliciesForUserWithHttpInfo(userId, page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the policies which are applied to a user&#39;s teams Gets the policies which are applied to the all of the teams to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of RetentionPolicyForTeamList</returns>
        public MattermostClient.Net.Client.ApiResponse<RetentionPolicyForTeamList> GetTeamPoliciesForUserWithHttpInfo(string userId, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling DataRetentionApi->GetTeamPoliciesForUser");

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
            var localVarResponse = this.Client.Get<RetentionPolicyForTeamList>("/api/v4/users/{user_id}/data_retention/team_policies", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamPoliciesForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the policies which are applied to a user&#39;s teams Gets the policies which are applied to the all of the teams to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RetentionPolicyForTeamList</returns>
        public async System.Threading.Tasks.Task<RetentionPolicyForTeamList> GetTeamPoliciesForUserAsync(string userId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<RetentionPolicyForTeamList> localVarResponse = await GetTeamPoliciesForUserWithHttpInfoAsync(userId, page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the policies which are applied to a user&#39;s teams Gets the policies which are applied to the all of the teams to which a user belongs.  __Minimum server version__: 5.35  ##### Permissions Must be logged in as the user or have the &#x60;manage_system&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of policies per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RetentionPolicyForTeamList)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<RetentionPolicyForTeamList>> GetTeamPoliciesForUserWithHttpInfoAsync(string userId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling DataRetentionApi->GetTeamPoliciesForUser");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<RetentionPolicyForTeamList>("/api/v4/users/{user_id}/data_retention/team_policies", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamPoliciesForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the teams for a granular data retention policy Gets the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <returns>List&lt;Team&gt;</returns>
        public List<Team> GetTeamsForRetentionPolicy(string policyId, int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Team>> localVarResponse = GetTeamsForRetentionPolicyWithHttpInfo(policyId, page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the teams for a granular data retention policy Gets the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;Team&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Team>> GetTeamsForRetentionPolicyWithHttpInfo(string policyId, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->GetTeamsForRetentionPolicy");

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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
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
            var localVarResponse = this.Client.Get<List<Team>>("/api/v4/data_retention/policies/{policy_id}/teams", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamsForRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the teams for a granular data retention policy Gets the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Team&gt;</returns>
        public async System.Threading.Tasks.Task<List<Team>> GetTeamsForRetentionPolicyAsync(string policyId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Team>> localVarResponse = await GetTeamsForRetentionPolicyWithHttpInfoAsync(policyId, page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the teams for a granular data retention policy Gets the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Team&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Team>>> GetTeamsForRetentionPolicyWithHttpInfoAsync(string policyId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->GetTeamsForRetentionPolicy");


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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Team>>("/api/v4/data_retention/policies/{policy_id}/teams", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamsForRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a granular data retention policy Patches (i.e. replaces the fields of) a granular data retention policy. If any fields are omitted, they will not be changed.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="dataRetentionPolicyWithTeamAndChannelIds"></param>
        /// <returns>DataRetentionPolicyWithTeamAndChannelCounts</returns>
        public DataRetentionPolicyWithTeamAndChannelCounts PatchDataRetentionPolicy(string policyId, DataRetentionPolicyWithTeamAndChannelIds dataRetentionPolicyWithTeamAndChannelIds)
        {
            MattermostClient.Net.Client.ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts> localVarResponse = PatchDataRetentionPolicyWithHttpInfo(policyId, dataRetentionPolicyWithTeamAndChannelIds);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a granular data retention policy Patches (i.e. replaces the fields of) a granular data retention policy. If any fields are omitted, they will not be changed.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="dataRetentionPolicyWithTeamAndChannelIds"></param>
        /// <returns>ApiResponse of DataRetentionPolicyWithTeamAndChannelCounts</returns>
        public MattermostClient.Net.Client.ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts> PatchDataRetentionPolicyWithHttpInfo(string policyId, DataRetentionPolicyWithTeamAndChannelIds dataRetentionPolicyWithTeamAndChannelIds)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->PatchDataRetentionPolicy");

            // verify the required parameter 'dataRetentionPolicyWithTeamAndChannelIds' is set
            if (dataRetentionPolicyWithTeamAndChannelIds == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'dataRetentionPolicyWithTeamAndChannelIds' when calling DataRetentionApi->PatchDataRetentionPolicy");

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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
            localVarRequestOptions.Data = dataRetentionPolicyWithTeamAndChannelIds;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Patch<DataRetentionPolicyWithTeamAndChannelCounts>("/api/v4/data_retention/policies/{policy_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchDataRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a granular data retention policy Patches (i.e. replaces the fields of) a granular data retention policy. If any fields are omitted, they will not be changed.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="dataRetentionPolicyWithTeamAndChannelIds"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DataRetentionPolicyWithTeamAndChannelCounts</returns>
        public async System.Threading.Tasks.Task<DataRetentionPolicyWithTeamAndChannelCounts> PatchDataRetentionPolicyAsync(string policyId, DataRetentionPolicyWithTeamAndChannelIds dataRetentionPolicyWithTeamAndChannelIds, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts> localVarResponse = await PatchDataRetentionPolicyWithHttpInfoAsync(policyId, dataRetentionPolicyWithTeamAndChannelIds, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a granular data retention policy Patches (i.e. replaces the fields of) a granular data retention policy. If any fields are omitted, they will not be changed.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="dataRetentionPolicyWithTeamAndChannelIds"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DataRetentionPolicyWithTeamAndChannelCounts)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<DataRetentionPolicyWithTeamAndChannelCounts>> PatchDataRetentionPolicyWithHttpInfoAsync(string policyId, DataRetentionPolicyWithTeamAndChannelIds dataRetentionPolicyWithTeamAndChannelIds, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->PatchDataRetentionPolicy");

            // verify the required parameter 'dataRetentionPolicyWithTeamAndChannelIds' is set
            if (dataRetentionPolicyWithTeamAndChannelIds == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'dataRetentionPolicyWithTeamAndChannelIds' when calling DataRetentionApi->PatchDataRetentionPolicy");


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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
            localVarRequestOptions.Data = dataRetentionPolicyWithTeamAndChannelIds;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PatchAsync<DataRetentionPolicyWithTeamAndChannelCounts>("/api/v4/data_retention/policies/{policy_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchDataRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete channels from a granular data retention policy Delete channels from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>StatusOK</returns>
        public StatusOK RemoveChannelsFromRetentionPolicy(string policyId, List<string> requestBody)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = RemoveChannelsFromRetentionPolicyWithHttpInfo(policyId, requestBody);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete channels from a granular data retention policy Delete channels from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> RemoveChannelsFromRetentionPolicyWithHttpInfo(string policyId, List<string> requestBody)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->RemoveChannelsFromRetentionPolicy");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling DataRetentionApi->RemoveChannelsFromRetentionPolicy");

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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/data_retention/policies/{policy_id}/channels", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveChannelsFromRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete channels from a granular data retention policy Delete channels from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> RemoveChannelsFromRetentionPolicyAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await RemoveChannelsFromRetentionPolicyWithHttpInfoAsync(policyId, requestBody, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete channels from a granular data retention policy Delete channels from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> RemoveChannelsFromRetentionPolicyWithHttpInfoAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->RemoveChannelsFromRetentionPolicy");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling DataRetentionApi->RemoveChannelsFromRetentionPolicy");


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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/data_retention/policies/{policy_id}/channels", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveChannelsFromRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete teams from a granular data retention policy Delete teams from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>StatusOK</returns>
        public StatusOK RemoveTeamsFromRetentionPolicy(string policyId, List<string> requestBody)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = RemoveTeamsFromRetentionPolicyWithHttpInfo(policyId, requestBody);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete teams from a granular data retention policy Delete teams from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> RemoveTeamsFromRetentionPolicyWithHttpInfo(string policyId, List<string> requestBody)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->RemoveTeamsFromRetentionPolicy");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling DataRetentionApi->RemoveTeamsFromRetentionPolicy");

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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/data_retention/policies/{policy_id}/teams", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveTeamsFromRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete teams from a granular data retention policy Delete teams from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> RemoveTeamsFromRetentionPolicyAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await RemoveTeamsFromRetentionPolicyWithHttpInfoAsync(policyId, requestBody, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete teams from a granular data retention policy Delete teams from a granular data retention policy.   __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_write_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> RemoveTeamsFromRetentionPolicyWithHttpInfoAsync(string policyId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->RemoveTeamsFromRetentionPolicy");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling DataRetentionApi->RemoveTeamsFromRetentionPolicy");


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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/data_retention/policies/{policy_id}/teams", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveTeamsFromRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search for the channels in a granular data retention policy Searches for the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchChannelsForRetentionPolicyRequest"></param>
        /// <returns>List&lt;ChannelWithTeamData&gt;</returns>
        public List<ChannelWithTeamData> SearchChannelsForRetentionPolicy(string policyId, SearchChannelsForRetentionPolicyRequest searchChannelsForRetentionPolicyRequest)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelWithTeamData>> localVarResponse = SearchChannelsForRetentionPolicyWithHttpInfo(policyId, searchChannelsForRetentionPolicyRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search for the channels in a granular data retention policy Searches for the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchChannelsForRetentionPolicyRequest"></param>
        /// <returns>ApiResponse of List&lt;ChannelWithTeamData&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<ChannelWithTeamData>> SearchChannelsForRetentionPolicyWithHttpInfo(string policyId, SearchChannelsForRetentionPolicyRequest searchChannelsForRetentionPolicyRequest)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->SearchChannelsForRetentionPolicy");

            // verify the required parameter 'searchChannelsForRetentionPolicyRequest' is set
            if (searchChannelsForRetentionPolicyRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'searchChannelsForRetentionPolicyRequest' when calling DataRetentionApi->SearchChannelsForRetentionPolicy");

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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
            localVarRequestOptions.Data = searchChannelsForRetentionPolicyRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<ChannelWithTeamData>>("/api/v4/data_retention/policies/{policy_id}/channels/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchChannelsForRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search for the channels in a granular data retention policy Searches for the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchChannelsForRetentionPolicyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelWithTeamData&gt;</returns>
        public async System.Threading.Tasks.Task<List<ChannelWithTeamData>> SearchChannelsForRetentionPolicyAsync(string policyId, SearchChannelsForRetentionPolicyRequest searchChannelsForRetentionPolicyRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelWithTeamData>> localVarResponse = await SearchChannelsForRetentionPolicyWithHttpInfoAsync(policyId, searchChannelsForRetentionPolicyRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search for the channels in a granular data retention policy Searches for the channels to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchChannelsForRetentionPolicyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelWithTeamData&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<ChannelWithTeamData>>> SearchChannelsForRetentionPolicyWithHttpInfoAsync(string policyId, SearchChannelsForRetentionPolicyRequest searchChannelsForRetentionPolicyRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->SearchChannelsForRetentionPolicy");

            // verify the required parameter 'searchChannelsForRetentionPolicyRequest' is set
            if (searchChannelsForRetentionPolicyRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'searchChannelsForRetentionPolicyRequest' when calling DataRetentionApi->SearchChannelsForRetentionPolicy");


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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
            localVarRequestOptions.Data = searchChannelsForRetentionPolicyRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<ChannelWithTeamData>>("/api/v4/data_retention/policies/{policy_id}/channels/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchChannelsForRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search for the teams in a granular data retention policy Searches for the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchTeamsForRetentionPolicyRequest"></param>
        /// <returns>List&lt;Team&gt;</returns>
        public List<Team> SearchTeamsForRetentionPolicy(string policyId, SearchTeamsForRetentionPolicyRequest searchTeamsForRetentionPolicyRequest)
        {
            MattermostClient.Net.Client.ApiResponse<List<Team>> localVarResponse = SearchTeamsForRetentionPolicyWithHttpInfo(policyId, searchTeamsForRetentionPolicyRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search for the teams in a granular data retention policy Searches for the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchTeamsForRetentionPolicyRequest"></param>
        /// <returns>ApiResponse of List&lt;Team&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Team>> SearchTeamsForRetentionPolicyWithHttpInfo(string policyId, SearchTeamsForRetentionPolicyRequest searchTeamsForRetentionPolicyRequest)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->SearchTeamsForRetentionPolicy");

            // verify the required parameter 'searchTeamsForRetentionPolicyRequest' is set
            if (searchTeamsForRetentionPolicyRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'searchTeamsForRetentionPolicyRequest' when calling DataRetentionApi->SearchTeamsForRetentionPolicy");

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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
            localVarRequestOptions.Data = searchTeamsForRetentionPolicyRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Team>>("/api/v4/data_retention/policies/{policy_id}/teams/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchTeamsForRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search for the teams in a granular data retention policy Searches for the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchTeamsForRetentionPolicyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Team&gt;</returns>
        public async System.Threading.Tasks.Task<List<Team>> SearchTeamsForRetentionPolicyAsync(string policyId, SearchTeamsForRetentionPolicyRequest searchTeamsForRetentionPolicyRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Team>> localVarResponse = await SearchTeamsForRetentionPolicyWithHttpInfoAsync(policyId, searchTeamsForRetentionPolicyRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search for the teams in a granular data retention policy Searches for the teams to which a granular data retention policy is applied.  __Minimum server version__: 5.35  ##### Permissions Must have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission.  ##### License Requires an E20 license. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the granular retention policy.</param>
        /// <param name="searchTeamsForRetentionPolicyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Team&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Team>>> SearchTeamsForRetentionPolicyWithHttpInfoAsync(string policyId, SearchTeamsForRetentionPolicyRequest searchTeamsForRetentionPolicyRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling DataRetentionApi->SearchTeamsForRetentionPolicy");

            // verify the required parameter 'searchTeamsForRetentionPolicyRequest' is set
            if (searchTeamsForRetentionPolicyRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'searchTeamsForRetentionPolicyRequest' when calling DataRetentionApi->SearchTeamsForRetentionPolicy");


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

            localVarRequestOptions.PathParameters.Add("policy_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(policyId)); // path parameter
            localVarRequestOptions.Data = searchTeamsForRetentionPolicyRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Team>>("/api/v4/data_retention/policies/{policy_id}/teams/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchTeamsForRetentionPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
