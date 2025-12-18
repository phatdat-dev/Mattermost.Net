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
    public interface IAccessControlApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Assign an access control policy to channels
        /// </summary>
        /// <remarks>
        /// Assigns an access control policy to a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="assignAccessControlPolicyToChannelsRequest"></param>
        /// <returns>StatusOK</returns>
        StatusOK AssignAccessControlPolicyToChannels(string policyId, AssignAccessControlPolicyToChannelsRequest assignAccessControlPolicyToChannelsRequest);

        /// <summary>
        /// Assign an access control policy to channels
        /// </summary>
        /// <remarks>
        /// Assigns an access control policy to a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="assignAccessControlPolicyToChannelsRequest"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> AssignAccessControlPolicyToChannelsWithHttpInfo(string policyId, AssignAccessControlPolicyToChannelsRequest assignAccessControlPolicyToChannelsRequest);
        /// <summary>
        /// Check an access control policy expression
        /// </summary>
        /// <remarks>
        /// Checks the syntax and validity of an access control policy expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="checkAccessControlPolicyExpressionRequest"></param>
        /// <returns>List&lt;ExpressionError&gt;</returns>
        List<ExpressionError> CheckAccessControlPolicyExpression(CheckAccessControlPolicyExpressionRequest checkAccessControlPolicyExpressionRequest);

        /// <summary>
        /// Check an access control policy expression
        /// </summary>
        /// <remarks>
        /// Checks the syntax and validity of an access control policy expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="checkAccessControlPolicyExpressionRequest"></param>
        /// <returns>ApiResponse of List&lt;ExpressionError&gt;</returns>
        ApiResponse<List<ExpressionError>> CheckAccessControlPolicyExpressionWithHttpInfo(CheckAccessControlPolicyExpressionRequest checkAccessControlPolicyExpressionRequest);
        /// <summary>
        /// Create an access control policy
        /// </summary>
        /// <remarks>
        /// Creates a new access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicy"></param>
        /// <returns>AccessControlPolicy</returns>
        AccessControlPolicy CreateAccessControlPolicy(AccessControlPolicy accessControlPolicy);

        /// <summary>
        /// Create an access control policy
        /// </summary>
        /// <remarks>
        /// Creates a new access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicy"></param>
        /// <returns>ApiResponse of AccessControlPolicy</returns>
        ApiResponse<AccessControlPolicy> CreateAccessControlPolicyWithHttpInfo(AccessControlPolicy accessControlPolicy);
        /// <summary>
        /// Delete an access control policy
        /// </summary>
        /// <remarks>
        /// Deletes an access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <returns>StatusOK</returns>
        StatusOK DeleteAccessControlPolicy(string policyId);

        /// <summary>
        /// Delete an access control policy
        /// </summary>
        /// <remarks>
        /// Deletes an access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> DeleteAccessControlPolicyWithHttpInfo(string policyId);
        /// <summary>
        /// Get an access control policy
        /// </summary>
        /// <remarks>
        /// Gets a specific access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <returns>AccessControlPolicy</returns>
        AccessControlPolicy GetAccessControlPolicy(string policyId);

        /// <summary>
        /// Get an access control policy
        /// </summary>
        /// <remarks>
        /// Gets a specific access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <returns>ApiResponse of AccessControlPolicy</returns>
        ApiResponse<AccessControlPolicy> GetAccessControlPolicyWithHttpInfo(string policyId);
        /// <summary>
        /// Get autocomplete fields for access control policies
        /// </summary>
        /// <remarks>
        /// Provides a list of fields that can be used for autocompletion when creating/editing access control policy expressions. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of fields to return.</param>
        /// <param name="after">The field ID to start after for pagination. (optional)</param>
        /// <returns>AccessControlFieldsAutocompleteResponse</returns>
        AccessControlFieldsAutocompleteResponse GetAccessControlPolicyAutocompleteFields(int limit, string? after = default);

        /// <summary>
        /// Get autocomplete fields for access control policies
        /// </summary>
        /// <remarks>
        /// Provides a list of fields that can be used for autocompletion when creating/editing access control policy expressions. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of fields to return.</param>
        /// <param name="after">The field ID to start after for pagination. (optional)</param>
        /// <returns>ApiResponse of AccessControlFieldsAutocompleteResponse</returns>
        ApiResponse<AccessControlFieldsAutocompleteResponse> GetAccessControlPolicyAutocompleteFieldsWithHttpInfo(int limit, string? after = default);
        /// <summary>
        /// Get the visual AST for a CEL expression
        /// </summary>
        /// <remarks>
        /// Retrieves the visual AST for a CEL expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cELExpression"></param>
        /// <returns>VisualExpression</returns>
        VisualExpression GetCELVisualAST(CELExpression cELExpression);

        /// <summary>
        /// Get the visual AST for a CEL expression
        /// </summary>
        /// <remarks>
        /// Retrieves the visual AST for a CEL expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cELExpression"></param>
        /// <returns>ApiResponse of VisualExpression</returns>
        ApiResponse<VisualExpression> GetCELVisualASTWithHttpInfo(CELExpression cELExpression);
        /// <summary>
        /// Get access control attributes for a channel
        /// </summary>
        /// <remarks>
        /// Retrieves the effective access control policy attributes for a specific channel. This can be used to understand what attributes are currently being applied to the channel by the access control system. ##### Permissions Must have &#x60;read_channel&#x60; permission for the specified channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel.</param>
        /// <returns>Dictionary&lt;string, Object&gt;</returns>
        Dictionary<string, Object> GetChannelAccessControlAttributes(string channelId);

        /// <summary>
        /// Get access control attributes for a channel
        /// </summary>
        /// <remarks>
        /// Retrieves the effective access control policy attributes for a specific channel. This can be used to understand what attributes are currently being applied to the channel by the access control system. ##### Permissions Must have &#x60;read_channel&#x60; permission for the specified channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel.</param>
        /// <returns>ApiResponse of Dictionary&lt;string, Object&gt;</returns>
        ApiResponse<Dictionary<string, Object>> GetChannelAccessControlAttributesWithHttpInfo(string channelId);
        /// <summary>
        /// Get channels for an access control policy
        /// </summary>
        /// <remarks>
        /// Retrieves a paginated list of channels to which a specific access control policy is applied. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="limit">The maximum number of channels to return.</param>
        /// <param name="after">The channel ID to start after for pagination. (optional)</param>
        /// <returns>ChannelsWithCount</returns>
        ChannelsWithCount GetChannelsForAccessControlPolicy(string policyId, int limit, string? after = default);

        /// <summary>
        /// Get channels for an access control policy
        /// </summary>
        /// <remarks>
        /// Retrieves a paginated list of channels to which a specific access control policy is applied. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="limit">The maximum number of channels to return.</param>
        /// <param name="after">The channel ID to start after for pagination. (optional)</param>
        /// <returns>ApiResponse of ChannelsWithCount</returns>
        ApiResponse<ChannelsWithCount> GetChannelsForAccessControlPolicyWithHttpInfo(string policyId, int limit, string? after = default);
        /// <summary>
        /// Search access control policies
        /// </summary>
        /// <remarks>
        /// Searches for access control policies based on given criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicySearch"></param>
        /// <returns>AccessControlPoliciesWithCount</returns>
        AccessControlPoliciesWithCount SearchAccessControlPolicies(AccessControlPolicySearch accessControlPolicySearch);

        /// <summary>
        /// Search access control policies
        /// </summary>
        /// <remarks>
        /// Searches for access control policies based on given criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicySearch"></param>
        /// <returns>ApiResponse of AccessControlPoliciesWithCount</returns>
        ApiResponse<AccessControlPoliciesWithCount> SearchAccessControlPoliciesWithHttpInfo(AccessControlPolicySearch accessControlPolicySearch);
        /// <summary>
        /// Search channels for an access control policy
        /// </summary>
        /// <remarks>
        /// Searches for channels associated with a specific access control policy based on search criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="channelSearch"></param>
        /// <returns>ChannelsWithCount</returns>
        ChannelsWithCount SearchChannelsForAccessControlPolicy(string policyId, ChannelSearch channelSearch);

        /// <summary>
        /// Search channels for an access control policy
        /// </summary>
        /// <remarks>
        /// Searches for channels associated with a specific access control policy based on search criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="channelSearch"></param>
        /// <returns>ApiResponse of ChannelsWithCount</returns>
        ApiResponse<ChannelsWithCount> SearchChannelsForAccessControlPolicyWithHttpInfo(string policyId, ChannelSearch channelSearch);
        /// <summary>
        /// Test an access control policy expression
        /// </summary>
        /// <remarks>
        /// Tests an access control policy expression against users to see who would be affected. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queryExpressionParams"></param>
        /// <returns>AccessControlPolicyTestResponse</returns>
        AccessControlPolicyTestResponse TestAccessControlPolicyExpression(QueryExpressionParams queryExpressionParams);

        /// <summary>
        /// Test an access control policy expression
        /// </summary>
        /// <remarks>
        /// Tests an access control policy expression against users to see who would be affected. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queryExpressionParams"></param>
        /// <returns>ApiResponse of AccessControlPolicyTestResponse</returns>
        ApiResponse<AccessControlPolicyTestResponse> TestAccessControlPolicyExpressionWithHttpInfo(QueryExpressionParams queryExpressionParams);
        /// <summary>
        /// Unassign an access control policy from channels
        /// </summary>
        /// <remarks>
        /// Unassigns an access control policy from a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="unassignAccessControlPolicyFromChannelsRequest"></param>
        /// <returns>StatusOK</returns>
        StatusOK UnassignAccessControlPolicyFromChannels(string policyId, UnassignAccessControlPolicyFromChannelsRequest unassignAccessControlPolicyFromChannelsRequest);

        /// <summary>
        /// Unassign an access control policy from channels
        /// </summary>
        /// <remarks>
        /// Unassigns an access control policy from a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="unassignAccessControlPolicyFromChannelsRequest"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> UnassignAccessControlPolicyFromChannelsWithHttpInfo(string policyId, UnassignAccessControlPolicyFromChannelsRequest unassignAccessControlPolicyFromChannelsRequest);
        /// <summary>
        /// Activate or deactivate access control policies
        /// </summary>
        /// <remarks>
        /// Updates the active status of access control policies.  ##### Permissions Must have the &#x60;manage_system&#x60; permission. OR be a channel admin with manage_channel_access_rules permission for the specified channels. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicyActiveUpdateRequest"></param>
        /// <returns>AccessControlPolicy</returns>
        AccessControlPolicy UpdateAccessControlPoliciesActive(AccessControlPolicyActiveUpdateRequest accessControlPolicyActiveUpdateRequest);

        /// <summary>
        /// Activate or deactivate access control policies
        /// </summary>
        /// <remarks>
        /// Updates the active status of access control policies.  ##### Permissions Must have the &#x60;manage_system&#x60; permission. OR be a channel admin with manage_channel_access_rules permission for the specified channels. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicyActiveUpdateRequest"></param>
        /// <returns>ApiResponse of AccessControlPolicy</returns>
        ApiResponse<AccessControlPolicy> UpdateAccessControlPoliciesActiveWithHttpInfo(AccessControlPolicyActiveUpdateRequest accessControlPolicyActiveUpdateRequest);
        /// <summary>
        /// Activate or deactivate an access control policy
        /// </summary>
        /// <remarks>
        /// Updates the active status of an access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="active">Set to \&quot;true\&quot; to activate, \&quot;false\&quot; to deactivate.</param>
        /// <returns>StatusOK</returns>
        StatusOK UpdateAccessControlPolicyActiveStatus(string policyId, bool active);

        /// <summary>
        /// Activate or deactivate an access control policy
        /// </summary>
        /// <remarks>
        /// Updates the active status of an access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="active">Set to \&quot;true\&quot; to activate, \&quot;false\&quot; to deactivate.</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> UpdateAccessControlPolicyActiveStatusWithHttpInfo(string policyId, bool active);
        /// <summary>
        /// Validate if the current user matches a CEL expression
        /// </summary>
        /// <remarks>
        /// Validates whether the current authenticated user matches the given CEL expression. This is used to determine if a channel admin can test expressions they match. ##### Permissions Must have &#x60;manage_system&#x60; permission OR be a channel admin for the specified channel (channelId required for channel admins). 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="validateExpressionAgainstRequesterRequest"></param>
        /// <returns>ValidateExpressionAgainstRequester200Response</returns>
        ValidateExpressionAgainstRequester200Response ValidateExpressionAgainstRequester(ValidateExpressionAgainstRequesterRequest validateExpressionAgainstRequesterRequest);

        /// <summary>
        /// Validate if the current user matches a CEL expression
        /// </summary>
        /// <remarks>
        /// Validates whether the current authenticated user matches the given CEL expression. This is used to determine if a channel admin can test expressions they match. ##### Permissions Must have &#x60;manage_system&#x60; permission OR be a channel admin for the specified channel (channelId required for channel admins). 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="validateExpressionAgainstRequesterRequest"></param>
        /// <returns>ApiResponse of ValidateExpressionAgainstRequester200Response</returns>
        ApiResponse<ValidateExpressionAgainstRequester200Response> ValidateExpressionAgainstRequesterWithHttpInfo(ValidateExpressionAgainstRequesterRequest validateExpressionAgainstRequesterRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IAccessControlApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Assign an access control policy to channels
        /// </summary>
        /// <remarks>
        /// Assigns an access control policy to a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="assignAccessControlPolicyToChannelsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> AssignAccessControlPolicyToChannelsAsync(string policyId, AssignAccessControlPolicyToChannelsRequest assignAccessControlPolicyToChannelsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Assign an access control policy to channels
        /// </summary>
        /// <remarks>
        /// Assigns an access control policy to a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="assignAccessControlPolicyToChannelsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> AssignAccessControlPolicyToChannelsWithHttpInfoAsync(string policyId, AssignAccessControlPolicyToChannelsRequest assignAccessControlPolicyToChannelsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check an access control policy expression
        /// </summary>
        /// <remarks>
        /// Checks the syntax and validity of an access control policy expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="checkAccessControlPolicyExpressionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ExpressionError&gt;</returns>
        System.Threading.Tasks.Task<List<ExpressionError>> CheckAccessControlPolicyExpressionAsync(CheckAccessControlPolicyExpressionRequest checkAccessControlPolicyExpressionRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Check an access control policy expression
        /// </summary>
        /// <remarks>
        /// Checks the syntax and validity of an access control policy expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="checkAccessControlPolicyExpressionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ExpressionError&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ExpressionError>>> CheckAccessControlPolicyExpressionWithHttpInfoAsync(CheckAccessControlPolicyExpressionRequest checkAccessControlPolicyExpressionRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an access control policy
        /// </summary>
        /// <remarks>
        /// Creates a new access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicy"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AccessControlPolicy</returns>
        System.Threading.Tasks.Task<AccessControlPolicy> CreateAccessControlPolicyAsync(AccessControlPolicy accessControlPolicy, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create an access control policy
        /// </summary>
        /// <remarks>
        /// Creates a new access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicy"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AccessControlPolicy)</returns>
        System.Threading.Tasks.Task<ApiResponse<AccessControlPolicy>> CreateAccessControlPolicyWithHttpInfoAsync(AccessControlPolicy accessControlPolicy, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete an access control policy
        /// </summary>
        /// <remarks>
        /// Deletes an access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> DeleteAccessControlPolicyAsync(string policyId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete an access control policy
        /// </summary>
        /// <remarks>
        /// Deletes an access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> DeleteAccessControlPolicyWithHttpInfoAsync(string policyId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get an access control policy
        /// </summary>
        /// <remarks>
        /// Gets a specific access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AccessControlPolicy</returns>
        System.Threading.Tasks.Task<AccessControlPolicy> GetAccessControlPolicyAsync(string policyId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get an access control policy
        /// </summary>
        /// <remarks>
        /// Gets a specific access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AccessControlPolicy)</returns>
        System.Threading.Tasks.Task<ApiResponse<AccessControlPolicy>> GetAccessControlPolicyWithHttpInfoAsync(string policyId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get autocomplete fields for access control policies
        /// </summary>
        /// <remarks>
        /// Provides a list of fields that can be used for autocompletion when creating/editing access control policy expressions. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of fields to return.</param>
        /// <param name="after">The field ID to start after for pagination. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AccessControlFieldsAutocompleteResponse</returns>
        System.Threading.Tasks.Task<AccessControlFieldsAutocompleteResponse> GetAccessControlPolicyAutocompleteFieldsAsync(int limit, string? after = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get autocomplete fields for access control policies
        /// </summary>
        /// <remarks>
        /// Provides a list of fields that can be used for autocompletion when creating/editing access control policy expressions. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of fields to return.</param>
        /// <param name="after">The field ID to start after for pagination. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AccessControlFieldsAutocompleteResponse)</returns>
        System.Threading.Tasks.Task<ApiResponse<AccessControlFieldsAutocompleteResponse>> GetAccessControlPolicyAutocompleteFieldsWithHttpInfoAsync(int limit, string? after = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get the visual AST for a CEL expression
        /// </summary>
        /// <remarks>
        /// Retrieves the visual AST for a CEL expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cELExpression"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of VisualExpression</returns>
        System.Threading.Tasks.Task<VisualExpression> GetCELVisualASTAsync(CELExpression cELExpression, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get the visual AST for a CEL expression
        /// </summary>
        /// <remarks>
        /// Retrieves the visual AST for a CEL expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cELExpression"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (VisualExpression)</returns>
        System.Threading.Tasks.Task<ApiResponse<VisualExpression>> GetCELVisualASTWithHttpInfoAsync(CELExpression cELExpression, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get access control attributes for a channel
        /// </summary>
        /// <remarks>
        /// Retrieves the effective access control policy attributes for a specific channel. This can be used to understand what attributes are currently being applied to the channel by the access control system. ##### Permissions Must have &#x60;read_channel&#x60; permission for the specified channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dictionary&lt;string, Object&gt;</returns>
        System.Threading.Tasks.Task<Dictionary<string, Object>> GetChannelAccessControlAttributesAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get access control attributes for a channel
        /// </summary>
        /// <remarks>
        /// Retrieves the effective access control policy attributes for a specific channel. This can be used to understand what attributes are currently being applied to the channel by the access control system. ##### Permissions Must have &#x60;read_channel&#x60; permission for the specified channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dictionary&lt;string, Object&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<Dictionary<string, Object>>> GetChannelAccessControlAttributesWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get channels for an access control policy
        /// </summary>
        /// <remarks>
        /// Retrieves a paginated list of channels to which a specific access control policy is applied. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="limit">The maximum number of channels to return.</param>
        /// <param name="after">The channel ID to start after for pagination. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ChannelsWithCount</returns>
        System.Threading.Tasks.Task<ChannelsWithCount> GetChannelsForAccessControlPolicyAsync(string policyId, int limit, string? after = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get channels for an access control policy
        /// </summary>
        /// <remarks>
        /// Retrieves a paginated list of channels to which a specific access control policy is applied. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="limit">The maximum number of channels to return.</param>
        /// <param name="after">The channel ID to start after for pagination. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ChannelsWithCount)</returns>
        System.Threading.Tasks.Task<ApiResponse<ChannelsWithCount>> GetChannelsForAccessControlPolicyWithHttpInfoAsync(string policyId, int limit, string? after = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search access control policies
        /// </summary>
        /// <remarks>
        /// Searches for access control policies based on given criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicySearch"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AccessControlPoliciesWithCount</returns>
        System.Threading.Tasks.Task<AccessControlPoliciesWithCount> SearchAccessControlPoliciesAsync(AccessControlPolicySearch accessControlPolicySearch, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search access control policies
        /// </summary>
        /// <remarks>
        /// Searches for access control policies based on given criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicySearch"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AccessControlPoliciesWithCount)</returns>
        System.Threading.Tasks.Task<ApiResponse<AccessControlPoliciesWithCount>> SearchAccessControlPoliciesWithHttpInfoAsync(AccessControlPolicySearch accessControlPolicySearch, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search channels for an access control policy
        /// </summary>
        /// <remarks>
        /// Searches for channels associated with a specific access control policy based on search criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="channelSearch"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ChannelsWithCount</returns>
        System.Threading.Tasks.Task<ChannelsWithCount> SearchChannelsForAccessControlPolicyAsync(string policyId, ChannelSearch channelSearch, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search channels for an access control policy
        /// </summary>
        /// <remarks>
        /// Searches for channels associated with a specific access control policy based on search criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="channelSearch"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ChannelsWithCount)</returns>
        System.Threading.Tasks.Task<ApiResponse<ChannelsWithCount>> SearchChannelsForAccessControlPolicyWithHttpInfoAsync(string policyId, ChannelSearch channelSearch, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Test an access control policy expression
        /// </summary>
        /// <remarks>
        /// Tests an access control policy expression against users to see who would be affected. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queryExpressionParams"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AccessControlPolicyTestResponse</returns>
        System.Threading.Tasks.Task<AccessControlPolicyTestResponse> TestAccessControlPolicyExpressionAsync(QueryExpressionParams queryExpressionParams, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Test an access control policy expression
        /// </summary>
        /// <remarks>
        /// Tests an access control policy expression against users to see who would be affected. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queryExpressionParams"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AccessControlPolicyTestResponse)</returns>
        System.Threading.Tasks.Task<ApiResponse<AccessControlPolicyTestResponse>> TestAccessControlPolicyExpressionWithHttpInfoAsync(QueryExpressionParams queryExpressionParams, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Unassign an access control policy from channels
        /// </summary>
        /// <remarks>
        /// Unassigns an access control policy from a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="unassignAccessControlPolicyFromChannelsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> UnassignAccessControlPolicyFromChannelsAsync(string policyId, UnassignAccessControlPolicyFromChannelsRequest unassignAccessControlPolicyFromChannelsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Unassign an access control policy from channels
        /// </summary>
        /// <remarks>
        /// Unassigns an access control policy from a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="unassignAccessControlPolicyFromChannelsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> UnassignAccessControlPolicyFromChannelsWithHttpInfoAsync(string policyId, UnassignAccessControlPolicyFromChannelsRequest unassignAccessControlPolicyFromChannelsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Activate or deactivate access control policies
        /// </summary>
        /// <remarks>
        /// Updates the active status of access control policies.  ##### Permissions Must have the &#x60;manage_system&#x60; permission. OR be a channel admin with manage_channel_access_rules permission for the specified channels. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicyActiveUpdateRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AccessControlPolicy</returns>
        System.Threading.Tasks.Task<AccessControlPolicy> UpdateAccessControlPoliciesActiveAsync(AccessControlPolicyActiveUpdateRequest accessControlPolicyActiveUpdateRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Activate or deactivate access control policies
        /// </summary>
        /// <remarks>
        /// Updates the active status of access control policies.  ##### Permissions Must have the &#x60;manage_system&#x60; permission. OR be a channel admin with manage_channel_access_rules permission for the specified channels. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicyActiveUpdateRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AccessControlPolicy)</returns>
        System.Threading.Tasks.Task<ApiResponse<AccessControlPolicy>> UpdateAccessControlPoliciesActiveWithHttpInfoAsync(AccessControlPolicyActiveUpdateRequest accessControlPolicyActiveUpdateRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Activate or deactivate an access control policy
        /// </summary>
        /// <remarks>
        /// Updates the active status of an access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="active">Set to \&quot;true\&quot; to activate, \&quot;false\&quot; to deactivate.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> UpdateAccessControlPolicyActiveStatusAsync(string policyId, bool active, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Activate or deactivate an access control policy
        /// </summary>
        /// <remarks>
        /// Updates the active status of an access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="active">Set to \&quot;true\&quot; to activate, \&quot;false\&quot; to deactivate.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> UpdateAccessControlPolicyActiveStatusWithHttpInfoAsync(string policyId, bool active, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Validate if the current user matches a CEL expression
        /// </summary>
        /// <remarks>
        /// Validates whether the current authenticated user matches the given CEL expression. This is used to determine if a channel admin can test expressions they match. ##### Permissions Must have &#x60;manage_system&#x60; permission OR be a channel admin for the specified channel (channelId required for channel admins). 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="validateExpressionAgainstRequesterRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ValidateExpressionAgainstRequester200Response</returns>
        System.Threading.Tasks.Task<ValidateExpressionAgainstRequester200Response> ValidateExpressionAgainstRequesterAsync(ValidateExpressionAgainstRequesterRequest validateExpressionAgainstRequesterRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Validate if the current user matches a CEL expression
        /// </summary>
        /// <remarks>
        /// Validates whether the current authenticated user matches the given CEL expression. This is used to determine if a channel admin can test expressions they match. ##### Permissions Must have &#x60;manage_system&#x60; permission OR be a channel admin for the specified channel (channelId required for channel admins). 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="validateExpressionAgainstRequesterRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ValidateExpressionAgainstRequester200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<ValidateExpressionAgainstRequester200Response>> ValidateExpressionAgainstRequesterWithHttpInfoAsync(ValidateExpressionAgainstRequesterRequest validateExpressionAgainstRequesterRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IAccessControlApi : IAccessControlApiSync, IAccessControlApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class AccessControlApi : IDisposable, IAccessControlApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessControlApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public AccessControlApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessControlApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public AccessControlApi(string basePath)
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
        /// Initializes a new instance of the <see cref="AccessControlApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public AccessControlApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="AccessControlApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public AccessControlApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessControlApi"/> class.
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
        public AccessControlApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="AccessControlApi"/> class using Configuration object.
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
        public AccessControlApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="AccessControlApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public AccessControlApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Assign an access control policy to channels Assigns an access control policy to a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="assignAccessControlPolicyToChannelsRequest"></param>
        /// <returns>StatusOK</returns>
        public StatusOK AssignAccessControlPolicyToChannels(string policyId, AssignAccessControlPolicyToChannelsRequest assignAccessControlPolicyToChannelsRequest)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = AssignAccessControlPolicyToChannelsWithHttpInfo(policyId, assignAccessControlPolicyToChannelsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Assign an access control policy to channels Assigns an access control policy to a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="assignAccessControlPolicyToChannelsRequest"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> AssignAccessControlPolicyToChannelsWithHttpInfo(string policyId, AssignAccessControlPolicyToChannelsRequest assignAccessControlPolicyToChannelsRequest)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling AccessControlApi->AssignAccessControlPolicyToChannels");

            // verify the required parameter 'assignAccessControlPolicyToChannelsRequest' is set
            if (assignAccessControlPolicyToChannelsRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'assignAccessControlPolicyToChannelsRequest' when calling AccessControlApi->AssignAccessControlPolicyToChannels");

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
            localVarRequestOptions.Data = assignAccessControlPolicyToChannelsRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/access_control_policies/{policy_id}/assign", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AssignAccessControlPolicyToChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Assign an access control policy to channels Assigns an access control policy to a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="assignAccessControlPolicyToChannelsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> AssignAccessControlPolicyToChannelsAsync(string policyId, AssignAccessControlPolicyToChannelsRequest assignAccessControlPolicyToChannelsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await AssignAccessControlPolicyToChannelsWithHttpInfoAsync(policyId, assignAccessControlPolicyToChannelsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Assign an access control policy to channels Assigns an access control policy to a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="assignAccessControlPolicyToChannelsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> AssignAccessControlPolicyToChannelsWithHttpInfoAsync(string policyId, AssignAccessControlPolicyToChannelsRequest assignAccessControlPolicyToChannelsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling AccessControlApi->AssignAccessControlPolicyToChannels");

            // verify the required parameter 'assignAccessControlPolicyToChannelsRequest' is set
            if (assignAccessControlPolicyToChannelsRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'assignAccessControlPolicyToChannelsRequest' when calling AccessControlApi->AssignAccessControlPolicyToChannels");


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
            localVarRequestOptions.Data = assignAccessControlPolicyToChannelsRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/access_control_policies/{policy_id}/assign", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AssignAccessControlPolicyToChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Check an access control policy expression Checks the syntax and validity of an access control policy expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="checkAccessControlPolicyExpressionRequest"></param>
        /// <returns>List&lt;ExpressionError&gt;</returns>
        public List<ExpressionError> CheckAccessControlPolicyExpression(CheckAccessControlPolicyExpressionRequest checkAccessControlPolicyExpressionRequest)
        {
            MattermostClient.Net.Client.ApiResponse<List<ExpressionError>> localVarResponse = CheckAccessControlPolicyExpressionWithHttpInfo(checkAccessControlPolicyExpressionRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Check an access control policy expression Checks the syntax and validity of an access control policy expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="checkAccessControlPolicyExpressionRequest"></param>
        /// <returns>ApiResponse of List&lt;ExpressionError&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<ExpressionError>> CheckAccessControlPolicyExpressionWithHttpInfo(CheckAccessControlPolicyExpressionRequest checkAccessControlPolicyExpressionRequest)
        {
            // verify the required parameter 'checkAccessControlPolicyExpressionRequest' is set
            if (checkAccessControlPolicyExpressionRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'checkAccessControlPolicyExpressionRequest' when calling AccessControlApi->CheckAccessControlPolicyExpression");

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

            localVarRequestOptions.Data = checkAccessControlPolicyExpressionRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<ExpressionError>>("/api/v4/access_control_policies/cel/check", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CheckAccessControlPolicyExpression", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Check an access control policy expression Checks the syntax and validity of an access control policy expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="checkAccessControlPolicyExpressionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ExpressionError&gt;</returns>
        public async System.Threading.Tasks.Task<List<ExpressionError>> CheckAccessControlPolicyExpressionAsync(CheckAccessControlPolicyExpressionRequest checkAccessControlPolicyExpressionRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<ExpressionError>> localVarResponse = await CheckAccessControlPolicyExpressionWithHttpInfoAsync(checkAccessControlPolicyExpressionRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Check an access control policy expression Checks the syntax and validity of an access control policy expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="checkAccessControlPolicyExpressionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ExpressionError&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<ExpressionError>>> CheckAccessControlPolicyExpressionWithHttpInfoAsync(CheckAccessControlPolicyExpressionRequest checkAccessControlPolicyExpressionRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'checkAccessControlPolicyExpressionRequest' is set
            if (checkAccessControlPolicyExpressionRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'checkAccessControlPolicyExpressionRequest' when calling AccessControlApi->CheckAccessControlPolicyExpression");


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

            localVarRequestOptions.Data = checkAccessControlPolicyExpressionRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<ExpressionError>>("/api/v4/access_control_policies/cel/check", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CheckAccessControlPolicyExpression", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create an access control policy Creates a new access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicy"></param>
        /// <returns>AccessControlPolicy</returns>
        public AccessControlPolicy CreateAccessControlPolicy(AccessControlPolicy accessControlPolicy)
        {
            MattermostClient.Net.Client.ApiResponse<AccessControlPolicy> localVarResponse = CreateAccessControlPolicyWithHttpInfo(accessControlPolicy);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create an access control policy Creates a new access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicy"></param>
        /// <returns>ApiResponse of AccessControlPolicy</returns>
        public MattermostClient.Net.Client.ApiResponse<AccessControlPolicy> CreateAccessControlPolicyWithHttpInfo(AccessControlPolicy accessControlPolicy)
        {
            // verify the required parameter 'accessControlPolicy' is set
            if (accessControlPolicy == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'accessControlPolicy' when calling AccessControlApi->CreateAccessControlPolicy");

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

            localVarRequestOptions.Data = accessControlPolicy;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<AccessControlPolicy>("/api/v4/access_control_policies", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateAccessControlPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create an access control policy Creates a new access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicy"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AccessControlPolicy</returns>
        public async System.Threading.Tasks.Task<AccessControlPolicy> CreateAccessControlPolicyAsync(AccessControlPolicy accessControlPolicy, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<AccessControlPolicy> localVarResponse = await CreateAccessControlPolicyWithHttpInfoAsync(accessControlPolicy, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create an access control policy Creates a new access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicy"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AccessControlPolicy)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<AccessControlPolicy>> CreateAccessControlPolicyWithHttpInfoAsync(AccessControlPolicy accessControlPolicy, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'accessControlPolicy' is set
            if (accessControlPolicy == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'accessControlPolicy' when calling AccessControlApi->CreateAccessControlPolicy");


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

            localVarRequestOptions.Data = accessControlPolicy;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<AccessControlPolicy>("/api/v4/access_control_policies", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateAccessControlPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an access control policy Deletes an access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <returns>StatusOK</returns>
        public StatusOK DeleteAccessControlPolicy(string policyId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = DeleteAccessControlPolicyWithHttpInfo(policyId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an access control policy Deletes an access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> DeleteAccessControlPolicyWithHttpInfo(string policyId)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling AccessControlApi->DeleteAccessControlPolicy");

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
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/access_control_policies/{policy_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteAccessControlPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an access control policy Deletes an access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> DeleteAccessControlPolicyAsync(string policyId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await DeleteAccessControlPolicyWithHttpInfoAsync(policyId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an access control policy Deletes an access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> DeleteAccessControlPolicyWithHttpInfoAsync(string policyId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling AccessControlApi->DeleteAccessControlPolicy");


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

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/access_control_policies/{policy_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteAccessControlPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get an access control policy Gets a specific access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <returns>AccessControlPolicy</returns>
        public AccessControlPolicy GetAccessControlPolicy(string policyId)
        {
            MattermostClient.Net.Client.ApiResponse<AccessControlPolicy> localVarResponse = GetAccessControlPolicyWithHttpInfo(policyId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get an access control policy Gets a specific access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <returns>ApiResponse of AccessControlPolicy</returns>
        public MattermostClient.Net.Client.ApiResponse<AccessControlPolicy> GetAccessControlPolicyWithHttpInfo(string policyId)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling AccessControlApi->GetAccessControlPolicy");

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
            var localVarResponse = this.Client.Get<AccessControlPolicy>("/api/v4/access_control_policies/{policy_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAccessControlPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get an access control policy Gets a specific access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AccessControlPolicy</returns>
        public async System.Threading.Tasks.Task<AccessControlPolicy> GetAccessControlPolicyAsync(string policyId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<AccessControlPolicy> localVarResponse = await GetAccessControlPolicyWithHttpInfoAsync(policyId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get an access control policy Gets a specific access control policy by its ID. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AccessControlPolicy)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<AccessControlPolicy>> GetAccessControlPolicyWithHttpInfoAsync(string policyId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling AccessControlApi->GetAccessControlPolicy");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<AccessControlPolicy>("/api/v4/access_control_policies/{policy_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAccessControlPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get autocomplete fields for access control policies Provides a list of fields that can be used for autocompletion when creating/editing access control policy expressions. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of fields to return.</param>
        /// <param name="after">The field ID to start after for pagination. (optional)</param>
        /// <returns>AccessControlFieldsAutocompleteResponse</returns>
        public AccessControlFieldsAutocompleteResponse GetAccessControlPolicyAutocompleteFields(int limit, string? after = default)
        {
            MattermostClient.Net.Client.ApiResponse<AccessControlFieldsAutocompleteResponse> localVarResponse = GetAccessControlPolicyAutocompleteFieldsWithHttpInfo(limit, after);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get autocomplete fields for access control policies Provides a list of fields that can be used for autocompletion when creating/editing access control policy expressions. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of fields to return.</param>
        /// <param name="after">The field ID to start after for pagination. (optional)</param>
        /// <returns>ApiResponse of AccessControlFieldsAutocompleteResponse</returns>
        public MattermostClient.Net.Client.ApiResponse<AccessControlFieldsAutocompleteResponse> GetAccessControlPolicyAutocompleteFieldsWithHttpInfo(int limit, string? after = default)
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

            if (after != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "after", after));
            }
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "limit", limit));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<AccessControlFieldsAutocompleteResponse>("/api/v4/access_control_policies/cel/autocomplete/fields", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAccessControlPolicyAutocompleteFields", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get autocomplete fields for access control policies Provides a list of fields that can be used for autocompletion when creating/editing access control policy expressions. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of fields to return.</param>
        /// <param name="after">The field ID to start after for pagination. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AccessControlFieldsAutocompleteResponse</returns>
        public async System.Threading.Tasks.Task<AccessControlFieldsAutocompleteResponse> GetAccessControlPolicyAutocompleteFieldsAsync(int limit, string? after = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<AccessControlFieldsAutocompleteResponse> localVarResponse = await GetAccessControlPolicyAutocompleteFieldsWithHttpInfoAsync(limit, after, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get autocomplete fields for access control policies Provides a list of fields that can be used for autocompletion when creating/editing access control policy expressions. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="limit">The maximum number of fields to return.</param>
        /// <param name="after">The field ID to start after for pagination. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AccessControlFieldsAutocompleteResponse)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<AccessControlFieldsAutocompleteResponse>> GetAccessControlPolicyAutocompleteFieldsWithHttpInfoAsync(int limit, string? after = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (after != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "after", after));
            }
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "limit", limit));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<AccessControlFieldsAutocompleteResponse>("/api/v4/access_control_policies/cel/autocomplete/fields", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAccessControlPolicyAutocompleteFields", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the visual AST for a CEL expression Retrieves the visual AST for a CEL expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cELExpression"></param>
        /// <returns>VisualExpression</returns>
        public VisualExpression GetCELVisualAST(CELExpression cELExpression)
        {
            MattermostClient.Net.Client.ApiResponse<VisualExpression> localVarResponse = GetCELVisualASTWithHttpInfo(cELExpression);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the visual AST for a CEL expression Retrieves the visual AST for a CEL expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cELExpression"></param>
        /// <returns>ApiResponse of VisualExpression</returns>
        public MattermostClient.Net.Client.ApiResponse<VisualExpression> GetCELVisualASTWithHttpInfo(CELExpression cELExpression)
        {
            // verify the required parameter 'cELExpression' is set
            if (cELExpression == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'cELExpression' when calling AccessControlApi->GetCELVisualAST");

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

            localVarRequestOptions.Data = cELExpression;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<VisualExpression>("/api/v4/access_control_policies/cel/visual_ast", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetCELVisualAST", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the visual AST for a CEL expression Retrieves the visual AST for a CEL expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cELExpression"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of VisualExpression</returns>
        public async System.Threading.Tasks.Task<VisualExpression> GetCELVisualASTAsync(CELExpression cELExpression, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<VisualExpression> localVarResponse = await GetCELVisualASTWithHttpInfoAsync(cELExpression, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the visual AST for a CEL expression Retrieves the visual AST for a CEL expression. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cELExpression"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (VisualExpression)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<VisualExpression>> GetCELVisualASTWithHttpInfoAsync(CELExpression cELExpression, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'cELExpression' is set
            if (cELExpression == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'cELExpression' when calling AccessControlApi->GetCELVisualAST");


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

            localVarRequestOptions.Data = cELExpression;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<VisualExpression>("/api/v4/access_control_policies/cel/visual_ast", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetCELVisualAST", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get access control attributes for a channel Retrieves the effective access control policy attributes for a specific channel. This can be used to understand what attributes are currently being applied to the channel by the access control system. ##### Permissions Must have &#x60;read_channel&#x60; permission for the specified channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel.</param>
        /// <returns>Dictionary&lt;string, Object&gt;</returns>
        public Dictionary<string, Object> GetChannelAccessControlAttributes(string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<Dictionary<string, Object>> localVarResponse = GetChannelAccessControlAttributesWithHttpInfo(channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get access control attributes for a channel Retrieves the effective access control policy attributes for a specific channel. This can be used to understand what attributes are currently being applied to the channel by the access control system. ##### Permissions Must have &#x60;read_channel&#x60; permission for the specified channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel.</param>
        /// <returns>ApiResponse of Dictionary&lt;string, Object&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<Dictionary<string, Object>> GetChannelAccessControlAttributesWithHttpInfo(string channelId)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling AccessControlApi->GetChannelAccessControlAttributes");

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
            var localVarResponse = this.Client.Get<Dictionary<string, Object>>("/api/v4/channels/{channel_id}/access_control/attributes", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelAccessControlAttributes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get access control attributes for a channel Retrieves the effective access control policy attributes for a specific channel. This can be used to understand what attributes are currently being applied to the channel by the access control system. ##### Permissions Must have &#x60;read_channel&#x60; permission for the specified channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dictionary&lt;string, Object&gt;</returns>
        public async System.Threading.Tasks.Task<Dictionary<string, Object>> GetChannelAccessControlAttributesAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Dictionary<string, Object>> localVarResponse = await GetChannelAccessControlAttributesWithHttpInfoAsync(channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get access control attributes for a channel Retrieves the effective access control policy attributes for a specific channel. This can be used to understand what attributes are currently being applied to the channel by the access control system. ##### Permissions Must have &#x60;read_channel&#x60; permission for the specified channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dictionary&lt;string, Object&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Dictionary<string, Object>>> GetChannelAccessControlAttributesWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling AccessControlApi->GetChannelAccessControlAttributes");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<Dictionary<string, Object>>("/api/v4/channels/{channel_id}/access_control/attributes", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelAccessControlAttributes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channels for an access control policy Retrieves a paginated list of channels to which a specific access control policy is applied. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="limit">The maximum number of channels to return.</param>
        /// <param name="after">The channel ID to start after for pagination. (optional)</param>
        /// <returns>ChannelsWithCount</returns>
        public ChannelsWithCount GetChannelsForAccessControlPolicy(string policyId, int limit, string? after = default)
        {
            MattermostClient.Net.Client.ApiResponse<ChannelsWithCount> localVarResponse = GetChannelsForAccessControlPolicyWithHttpInfo(policyId, limit, after);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channels for an access control policy Retrieves a paginated list of channels to which a specific access control policy is applied. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="limit">The maximum number of channels to return.</param>
        /// <param name="after">The channel ID to start after for pagination. (optional)</param>
        /// <returns>ApiResponse of ChannelsWithCount</returns>
        public MattermostClient.Net.Client.ApiResponse<ChannelsWithCount> GetChannelsForAccessControlPolicyWithHttpInfo(string policyId, int limit, string? after = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling AccessControlApi->GetChannelsForAccessControlPolicy");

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
            if (after != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "after", after));
            }
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "limit", limit));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<ChannelsWithCount>("/api/v4/access_control_policies/{policy_id}/resources/channels", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelsForAccessControlPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channels for an access control policy Retrieves a paginated list of channels to which a specific access control policy is applied. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="limit">The maximum number of channels to return.</param>
        /// <param name="after">The channel ID to start after for pagination. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ChannelsWithCount</returns>
        public async System.Threading.Tasks.Task<ChannelsWithCount> GetChannelsForAccessControlPolicyAsync(string policyId, int limit, string? after = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<ChannelsWithCount> localVarResponse = await GetChannelsForAccessControlPolicyWithHttpInfoAsync(policyId, limit, after, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channels for an access control policy Retrieves a paginated list of channels to which a specific access control policy is applied. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="limit">The maximum number of channels to return.</param>
        /// <param name="after">The channel ID to start after for pagination. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ChannelsWithCount)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<ChannelsWithCount>> GetChannelsForAccessControlPolicyWithHttpInfoAsync(string policyId, int limit, string? after = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling AccessControlApi->GetChannelsForAccessControlPolicy");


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
            if (after != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "after", after));
            }
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "limit", limit));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<ChannelsWithCount>("/api/v4/access_control_policies/{policy_id}/resources/channels", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelsForAccessControlPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search access control policies Searches for access control policies based on given criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicySearch"></param>
        /// <returns>AccessControlPoliciesWithCount</returns>
        public AccessControlPoliciesWithCount SearchAccessControlPolicies(AccessControlPolicySearch accessControlPolicySearch)
        {
            MattermostClient.Net.Client.ApiResponse<AccessControlPoliciesWithCount> localVarResponse = SearchAccessControlPoliciesWithHttpInfo(accessControlPolicySearch);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search access control policies Searches for access control policies based on given criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicySearch"></param>
        /// <returns>ApiResponse of AccessControlPoliciesWithCount</returns>
        public MattermostClient.Net.Client.ApiResponse<AccessControlPoliciesWithCount> SearchAccessControlPoliciesWithHttpInfo(AccessControlPolicySearch accessControlPolicySearch)
        {
            // verify the required parameter 'accessControlPolicySearch' is set
            if (accessControlPolicySearch == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'accessControlPolicySearch' when calling AccessControlApi->SearchAccessControlPolicies");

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

            localVarRequestOptions.Data = accessControlPolicySearch;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<AccessControlPoliciesWithCount>("/api/v4/access_control_policies/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchAccessControlPolicies", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search access control policies Searches for access control policies based on given criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicySearch"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AccessControlPoliciesWithCount</returns>
        public async System.Threading.Tasks.Task<AccessControlPoliciesWithCount> SearchAccessControlPoliciesAsync(AccessControlPolicySearch accessControlPolicySearch, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<AccessControlPoliciesWithCount> localVarResponse = await SearchAccessControlPoliciesWithHttpInfoAsync(accessControlPolicySearch, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search access control policies Searches for access control policies based on given criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicySearch"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AccessControlPoliciesWithCount)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<AccessControlPoliciesWithCount>> SearchAccessControlPoliciesWithHttpInfoAsync(AccessControlPolicySearch accessControlPolicySearch, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'accessControlPolicySearch' is set
            if (accessControlPolicySearch == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'accessControlPolicySearch' when calling AccessControlApi->SearchAccessControlPolicies");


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

            localVarRequestOptions.Data = accessControlPolicySearch;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<AccessControlPoliciesWithCount>("/api/v4/access_control_policies/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchAccessControlPolicies", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search channels for an access control policy Searches for channels associated with a specific access control policy based on search criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="channelSearch"></param>
        /// <returns>ChannelsWithCount</returns>
        public ChannelsWithCount SearchChannelsForAccessControlPolicy(string policyId, ChannelSearch channelSearch)
        {
            MattermostClient.Net.Client.ApiResponse<ChannelsWithCount> localVarResponse = SearchChannelsForAccessControlPolicyWithHttpInfo(policyId, channelSearch);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search channels for an access control policy Searches for channels associated with a specific access control policy based on search criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="channelSearch"></param>
        /// <returns>ApiResponse of ChannelsWithCount</returns>
        public MattermostClient.Net.Client.ApiResponse<ChannelsWithCount> SearchChannelsForAccessControlPolicyWithHttpInfo(string policyId, ChannelSearch channelSearch)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling AccessControlApi->SearchChannelsForAccessControlPolicy");

            // verify the required parameter 'channelSearch' is set
            if (channelSearch == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelSearch' when calling AccessControlApi->SearchChannelsForAccessControlPolicy");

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
            localVarRequestOptions.Data = channelSearch;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<ChannelsWithCount>("/api/v4/access_control_policies/{policy_id}/resources/channels/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchChannelsForAccessControlPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search channels for an access control policy Searches for channels associated with a specific access control policy based on search criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="channelSearch"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ChannelsWithCount</returns>
        public async System.Threading.Tasks.Task<ChannelsWithCount> SearchChannelsForAccessControlPolicyAsync(string policyId, ChannelSearch channelSearch, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<ChannelsWithCount> localVarResponse = await SearchChannelsForAccessControlPolicyWithHttpInfoAsync(policyId, channelSearch, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search channels for an access control policy Searches for channels associated with a specific access control policy based on search criteria. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="channelSearch"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ChannelsWithCount)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<ChannelsWithCount>> SearchChannelsForAccessControlPolicyWithHttpInfoAsync(string policyId, ChannelSearch channelSearch, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling AccessControlApi->SearchChannelsForAccessControlPolicy");

            // verify the required parameter 'channelSearch' is set
            if (channelSearch == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelSearch' when calling AccessControlApi->SearchChannelsForAccessControlPolicy");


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
            localVarRequestOptions.Data = channelSearch;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ChannelsWithCount>("/api/v4/access_control_policies/{policy_id}/resources/channels/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchChannelsForAccessControlPolicy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Test an access control policy expression Tests an access control policy expression against users to see who would be affected. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queryExpressionParams"></param>
        /// <returns>AccessControlPolicyTestResponse</returns>
        public AccessControlPolicyTestResponse TestAccessControlPolicyExpression(QueryExpressionParams queryExpressionParams)
        {
            MattermostClient.Net.Client.ApiResponse<AccessControlPolicyTestResponse> localVarResponse = TestAccessControlPolicyExpressionWithHttpInfo(queryExpressionParams);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Test an access control policy expression Tests an access control policy expression against users to see who would be affected. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queryExpressionParams"></param>
        /// <returns>ApiResponse of AccessControlPolicyTestResponse</returns>
        public MattermostClient.Net.Client.ApiResponse<AccessControlPolicyTestResponse> TestAccessControlPolicyExpressionWithHttpInfo(QueryExpressionParams queryExpressionParams)
        {
            // verify the required parameter 'queryExpressionParams' is set
            if (queryExpressionParams == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'queryExpressionParams' when calling AccessControlApi->TestAccessControlPolicyExpression");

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

            localVarRequestOptions.Data = queryExpressionParams;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<AccessControlPolicyTestResponse>("/api/v4/access_control_policies/cel/test", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("TestAccessControlPolicyExpression", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Test an access control policy expression Tests an access control policy expression against users to see who would be affected. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queryExpressionParams"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AccessControlPolicyTestResponse</returns>
        public async System.Threading.Tasks.Task<AccessControlPolicyTestResponse> TestAccessControlPolicyExpressionAsync(QueryExpressionParams queryExpressionParams, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<AccessControlPolicyTestResponse> localVarResponse = await TestAccessControlPolicyExpressionWithHttpInfoAsync(queryExpressionParams, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Test an access control policy expression Tests an access control policy expression against users to see who would be affected. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queryExpressionParams"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AccessControlPolicyTestResponse)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<AccessControlPolicyTestResponse>> TestAccessControlPolicyExpressionWithHttpInfoAsync(QueryExpressionParams queryExpressionParams, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'queryExpressionParams' is set
            if (queryExpressionParams == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'queryExpressionParams' when calling AccessControlApi->TestAccessControlPolicyExpression");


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

            localVarRequestOptions.Data = queryExpressionParams;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<AccessControlPolicyTestResponse>("/api/v4/access_control_policies/cel/test", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("TestAccessControlPolicyExpression", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Unassign an access control policy from channels Unassigns an access control policy from a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="unassignAccessControlPolicyFromChannelsRequest"></param>
        /// <returns>StatusOK</returns>
        public StatusOK UnassignAccessControlPolicyFromChannels(string policyId, UnassignAccessControlPolicyFromChannelsRequest unassignAccessControlPolicyFromChannelsRequest)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = UnassignAccessControlPolicyFromChannelsWithHttpInfo(policyId, unassignAccessControlPolicyFromChannelsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Unassign an access control policy from channels Unassigns an access control policy from a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="unassignAccessControlPolicyFromChannelsRequest"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> UnassignAccessControlPolicyFromChannelsWithHttpInfo(string policyId, UnassignAccessControlPolicyFromChannelsRequest unassignAccessControlPolicyFromChannelsRequest)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling AccessControlApi->UnassignAccessControlPolicyFromChannels");

            // verify the required parameter 'unassignAccessControlPolicyFromChannelsRequest' is set
            if (unassignAccessControlPolicyFromChannelsRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'unassignAccessControlPolicyFromChannelsRequest' when calling AccessControlApi->UnassignAccessControlPolicyFromChannels");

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
            localVarRequestOptions.Data = unassignAccessControlPolicyFromChannelsRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/access_control_policies/{policy_id}/unassign", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnassignAccessControlPolicyFromChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Unassign an access control policy from channels Unassigns an access control policy from a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="unassignAccessControlPolicyFromChannelsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> UnassignAccessControlPolicyFromChannelsAsync(string policyId, UnassignAccessControlPolicyFromChannelsRequest unassignAccessControlPolicyFromChannelsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await UnassignAccessControlPolicyFromChannelsWithHttpInfoAsync(policyId, unassignAccessControlPolicyFromChannelsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Unassign an access control policy from channels Unassigns an access control policy from a list of channels. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="unassignAccessControlPolicyFromChannelsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> UnassignAccessControlPolicyFromChannelsWithHttpInfoAsync(string policyId, UnassignAccessControlPolicyFromChannelsRequest unassignAccessControlPolicyFromChannelsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling AccessControlApi->UnassignAccessControlPolicyFromChannels");

            // verify the required parameter 'unassignAccessControlPolicyFromChannelsRequest' is set
            if (unassignAccessControlPolicyFromChannelsRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'unassignAccessControlPolicyFromChannelsRequest' when calling AccessControlApi->UnassignAccessControlPolicyFromChannels");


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
            localVarRequestOptions.Data = unassignAccessControlPolicyFromChannelsRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/access_control_policies/{policy_id}/unassign", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnassignAccessControlPolicyFromChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Activate or deactivate access control policies Updates the active status of access control policies.  ##### Permissions Must have the &#x60;manage_system&#x60; permission. OR be a channel admin with manage_channel_access_rules permission for the specified channels. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicyActiveUpdateRequest"></param>
        /// <returns>AccessControlPolicy</returns>
        public AccessControlPolicy UpdateAccessControlPoliciesActive(AccessControlPolicyActiveUpdateRequest accessControlPolicyActiveUpdateRequest)
        {
            MattermostClient.Net.Client.ApiResponse<AccessControlPolicy> localVarResponse = UpdateAccessControlPoliciesActiveWithHttpInfo(accessControlPolicyActiveUpdateRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Activate or deactivate access control policies Updates the active status of access control policies.  ##### Permissions Must have the &#x60;manage_system&#x60; permission. OR be a channel admin with manage_channel_access_rules permission for the specified channels. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicyActiveUpdateRequest"></param>
        /// <returns>ApiResponse of AccessControlPolicy</returns>
        public MattermostClient.Net.Client.ApiResponse<AccessControlPolicy> UpdateAccessControlPoliciesActiveWithHttpInfo(AccessControlPolicyActiveUpdateRequest accessControlPolicyActiveUpdateRequest)
        {
            // verify the required parameter 'accessControlPolicyActiveUpdateRequest' is set
            if (accessControlPolicyActiveUpdateRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'accessControlPolicyActiveUpdateRequest' when calling AccessControlApi->UpdateAccessControlPoliciesActive");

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

            localVarRequestOptions.Data = accessControlPolicyActiveUpdateRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<AccessControlPolicy>("/api/v4/access_control_policies/activate", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateAccessControlPoliciesActive", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Activate or deactivate access control policies Updates the active status of access control policies.  ##### Permissions Must have the &#x60;manage_system&#x60; permission. OR be a channel admin with manage_channel_access_rules permission for the specified channels. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicyActiveUpdateRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AccessControlPolicy</returns>
        public async System.Threading.Tasks.Task<AccessControlPolicy> UpdateAccessControlPoliciesActiveAsync(AccessControlPolicyActiveUpdateRequest accessControlPolicyActiveUpdateRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<AccessControlPolicy> localVarResponse = await UpdateAccessControlPoliciesActiveWithHttpInfoAsync(accessControlPolicyActiveUpdateRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Activate or deactivate access control policies Updates the active status of access control policies.  ##### Permissions Must have the &#x60;manage_system&#x60; permission. OR be a channel admin with manage_channel_access_rules permission for the specified channels. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="accessControlPolicyActiveUpdateRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AccessControlPolicy)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<AccessControlPolicy>> UpdateAccessControlPoliciesActiveWithHttpInfoAsync(AccessControlPolicyActiveUpdateRequest accessControlPolicyActiveUpdateRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'accessControlPolicyActiveUpdateRequest' is set
            if (accessControlPolicyActiveUpdateRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'accessControlPolicyActiveUpdateRequest' when calling AccessControlApi->UpdateAccessControlPoliciesActive");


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

            localVarRequestOptions.Data = accessControlPolicyActiveUpdateRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<AccessControlPolicy>("/api/v4/access_control_policies/activate", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateAccessControlPoliciesActive", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Activate or deactivate an access control policy Updates the active status of an access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="active">Set to \&quot;true\&quot; to activate, \&quot;false\&quot; to deactivate.</param>
        /// <returns>StatusOK</returns>
        public StatusOK UpdateAccessControlPolicyActiveStatus(string policyId, bool active)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = UpdateAccessControlPolicyActiveStatusWithHttpInfo(policyId, active);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Activate or deactivate an access control policy Updates the active status of an access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="active">Set to \&quot;true\&quot; to activate, \&quot;false\&quot; to deactivate.</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> UpdateAccessControlPolicyActiveStatusWithHttpInfo(string policyId, bool active)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling AccessControlApi->UpdateAccessControlPolicyActiveStatus");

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
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "active", active));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<StatusOK>("/api/v4/access_control_policies/{policy_id}/activate", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateAccessControlPolicyActiveStatus", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Activate or deactivate an access control policy Updates the active status of an access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="active">Set to \&quot;true\&quot; to activate, \&quot;false\&quot; to deactivate.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> UpdateAccessControlPolicyActiveStatusAsync(string policyId, bool active, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await UpdateAccessControlPolicyActiveStatusWithHttpInfoAsync(policyId, active, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Activate or deactivate an access control policy Updates the active status of an access control policy. ##### Permissions Must have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="policyId">The ID of the access control policy.</param>
        /// <param name="active">Set to \&quot;true\&quot; to activate, \&quot;false\&quot; to deactivate.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> UpdateAccessControlPolicyActiveStatusWithHttpInfoAsync(string policyId, bool active, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'policyId' is set
            if (policyId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'policyId' when calling AccessControlApi->UpdateAccessControlPolicyActiveStatus");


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
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "active", active));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<StatusOK>("/api/v4/access_control_policies/{policy_id}/activate", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateAccessControlPolicyActiveStatus", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Validate if the current user matches a CEL expression Validates whether the current authenticated user matches the given CEL expression. This is used to determine if a channel admin can test expressions they match. ##### Permissions Must have &#x60;manage_system&#x60; permission OR be a channel admin for the specified channel (channelId required for channel admins). 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="validateExpressionAgainstRequesterRequest"></param>
        /// <returns>ValidateExpressionAgainstRequester200Response</returns>
        public ValidateExpressionAgainstRequester200Response ValidateExpressionAgainstRequester(ValidateExpressionAgainstRequesterRequest validateExpressionAgainstRequesterRequest)
        {
            MattermostClient.Net.Client.ApiResponse<ValidateExpressionAgainstRequester200Response> localVarResponse = ValidateExpressionAgainstRequesterWithHttpInfo(validateExpressionAgainstRequesterRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Validate if the current user matches a CEL expression Validates whether the current authenticated user matches the given CEL expression. This is used to determine if a channel admin can test expressions they match. ##### Permissions Must have &#x60;manage_system&#x60; permission OR be a channel admin for the specified channel (channelId required for channel admins). 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="validateExpressionAgainstRequesterRequest"></param>
        /// <returns>ApiResponse of ValidateExpressionAgainstRequester200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<ValidateExpressionAgainstRequester200Response> ValidateExpressionAgainstRequesterWithHttpInfo(ValidateExpressionAgainstRequesterRequest validateExpressionAgainstRequesterRequest)
        {
            // verify the required parameter 'validateExpressionAgainstRequesterRequest' is set
            if (validateExpressionAgainstRequesterRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'validateExpressionAgainstRequesterRequest' when calling AccessControlApi->ValidateExpressionAgainstRequester");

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

            localVarRequestOptions.Data = validateExpressionAgainstRequesterRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<ValidateExpressionAgainstRequester200Response>("/api/v4/access_control_policies/cel/validate_requester", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ValidateExpressionAgainstRequester", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Validate if the current user matches a CEL expression Validates whether the current authenticated user matches the given CEL expression. This is used to determine if a channel admin can test expressions they match. ##### Permissions Must have &#x60;manage_system&#x60; permission OR be a channel admin for the specified channel (channelId required for channel admins). 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="validateExpressionAgainstRequesterRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ValidateExpressionAgainstRequester200Response</returns>
        public async System.Threading.Tasks.Task<ValidateExpressionAgainstRequester200Response> ValidateExpressionAgainstRequesterAsync(ValidateExpressionAgainstRequesterRequest validateExpressionAgainstRequesterRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<ValidateExpressionAgainstRequester200Response> localVarResponse = await ValidateExpressionAgainstRequesterWithHttpInfoAsync(validateExpressionAgainstRequesterRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Validate if the current user matches a CEL expression Validates whether the current authenticated user matches the given CEL expression. This is used to determine if a channel admin can test expressions they match. ##### Permissions Must have &#x60;manage_system&#x60; permission OR be a channel admin for the specified channel (channelId required for channel admins). 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="validateExpressionAgainstRequesterRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ValidateExpressionAgainstRequester200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<ValidateExpressionAgainstRequester200Response>> ValidateExpressionAgainstRequesterWithHttpInfoAsync(ValidateExpressionAgainstRequesterRequest validateExpressionAgainstRequesterRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'validateExpressionAgainstRequesterRequest' is set
            if (validateExpressionAgainstRequesterRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'validateExpressionAgainstRequesterRequest' when calling AccessControlApi->ValidateExpressionAgainstRequester");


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

            localVarRequestOptions.Data = validateExpressionAgainstRequesterRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ValidateExpressionAgainstRequester200Response>("/api/v4/access_control_policies/cel/validate_requester", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ValidateExpressionAgainstRequester", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
