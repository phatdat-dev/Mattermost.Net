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
    public interface IWebhooksApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Create an incoming webhook
        /// </summary>
        /// <remarks>
        /// Create an incoming webhook for a channel. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_incoming_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createIncomingWebhookRequest">Incoming webhook to be created</param>
        /// <returns>IncomingWebhook</returns>
        IncomingWebhook CreateIncomingWebhook(CreateIncomingWebhookRequest createIncomingWebhookRequest);

        /// <summary>
        /// Create an incoming webhook
        /// </summary>
        /// <remarks>
        /// Create an incoming webhook for a channel. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_incoming_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createIncomingWebhookRequest">Incoming webhook to be created</param>
        /// <returns>ApiResponse of IncomingWebhook</returns>
        ApiResponse<IncomingWebhook> CreateIncomingWebhookWithHttpInfo(CreateIncomingWebhookRequest createIncomingWebhookRequest);
        /// <summary>
        /// Create an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Create an outgoing webhook for a team. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_outgoing_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createOutgoingWebhookRequest">Outgoing webhook to be created</param>
        /// <returns>OutgoingWebhook</returns>
        OutgoingWebhook CreateOutgoingWebhook(CreateOutgoingWebhookRequest createOutgoingWebhookRequest);

        /// <summary>
        /// Create an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Create an outgoing webhook for a team. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_outgoing_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createOutgoingWebhookRequest">Outgoing webhook to be created</param>
        /// <returns>ApiResponse of OutgoingWebhook</returns>
        ApiResponse<OutgoingWebhook> CreateOutgoingWebhookWithHttpInfo(CreateOutgoingWebhookRequest createOutgoingWebhookRequest);
        /// <summary>
        /// Delete an incoming webhook
        /// </summary>
        /// <remarks>
        /// Delete an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming webhook GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK DeleteIncomingWebhook(string hookId);

        /// <summary>
        /// Delete an incoming webhook
        /// </summary>
        /// <remarks>
        /// Delete an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming webhook GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> DeleteIncomingWebhookWithHttpInfo(string hookId);
        /// <summary>
        /// Delete an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Delete an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK DeleteOutgoingWebhook(string hookId);

        /// <summary>
        /// Delete an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Delete an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> DeleteOutgoingWebhookWithHttpInfo(string hookId);
        /// <summary>
        /// Get an incoming webhook
        /// </summary>
        /// <remarks>
        /// Get an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <returns>IncomingWebhook</returns>
        IncomingWebhook GetIncomingWebhook(string hookId);

        /// <summary>
        /// Get an incoming webhook
        /// </summary>
        /// <remarks>
        /// Get an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <returns>ApiResponse of IncomingWebhook</returns>
        ApiResponse<IncomingWebhook> GetIncomingWebhookWithHttpInfo(string hookId);
        /// <summary>
        /// List incoming webhooks
        /// </summary>
        /// <remarks>
        /// Get a page of a list of incoming webhooks. Optionally filter for a specific team using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="includeTotalCount">Appends a total count of returned hooks inside the response object - ex: &#x60;{ \&quot;incoming_webhooks\&quot;: [], \&quot;total_count\&quot;: 0 }&#x60;. (optional, default to false)</param>
        /// <returns>List&lt;IncomingWebhook&gt;</returns>
        List<IncomingWebhook> GetIncomingWebhooks(int? page = default, int? perPage = default, string? teamId = default, bool? includeTotalCount = default);

        /// <summary>
        /// List incoming webhooks
        /// </summary>
        /// <remarks>
        /// Get a page of a list of incoming webhooks. Optionally filter for a specific team using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="includeTotalCount">Appends a total count of returned hooks inside the response object - ex: &#x60;{ \&quot;incoming_webhooks\&quot;: [], \&quot;total_count\&quot;: 0 }&#x60;. (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;IncomingWebhook&gt;</returns>
        ApiResponse<List<IncomingWebhook>> GetIncomingWebhooksWithHttpInfo(int? page = default, int? perPage = default, string? teamId = default, bool? includeTotalCount = default);
        /// <summary>
        /// Get an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Get an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <returns>OutgoingWebhook</returns>
        OutgoingWebhook GetOutgoingWebhook(string hookId);

        /// <summary>
        /// Get an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Get an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <returns>ApiResponse of OutgoingWebhook</returns>
        ApiResponse<OutgoingWebhook> GetOutgoingWebhookWithHttpInfo(string hookId);
        /// <summary>
        /// List outgoing webhooks
        /// </summary>
        /// <remarks>
        /// Get a page of a list of outgoing webhooks. Optionally filter for a specific team or channel using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team/channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="channelId">The ID of the channel to get hooks for. (optional)</param>
        /// <returns>List&lt;OutgoingWebhook&gt;</returns>
        List<OutgoingWebhook> GetOutgoingWebhooks(int? page = default, int? perPage = default, string? teamId = default, string? channelId = default);

        /// <summary>
        /// List outgoing webhooks
        /// </summary>
        /// <remarks>
        /// Get a page of a list of outgoing webhooks. Optionally filter for a specific team or channel using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team/channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="channelId">The ID of the channel to get hooks for. (optional)</param>
        /// <returns>ApiResponse of List&lt;OutgoingWebhook&gt;</returns>
        ApiResponse<List<OutgoingWebhook>> GetOutgoingWebhooksWithHttpInfo(int? page = default, int? perPage = default, string? teamId = default, string? channelId = default);
        /// <summary>
        /// Regenerate the token for the outgoing webhook.
        /// </summary>
        /// <remarks>
        /// Regenerate the token for the outgoing webhook. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK RegenOutgoingHookToken(string hookId);

        /// <summary>
        /// Regenerate the token for the outgoing webhook.
        /// </summary>
        /// <remarks>
        /// Regenerate the token for the outgoing webhook. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> RegenOutgoingHookTokenWithHttpInfo(string hookId);
        /// <summary>
        /// Update an incoming webhook
        /// </summary>
        /// <remarks>
        /// Update an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <param name="updateIncomingWebhookRequest">Incoming webhook to be updated</param>
        /// <returns>IncomingWebhook</returns>
        IncomingWebhook UpdateIncomingWebhook(string hookId, UpdateIncomingWebhookRequest updateIncomingWebhookRequest);

        /// <summary>
        /// Update an incoming webhook
        /// </summary>
        /// <remarks>
        /// Update an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <param name="updateIncomingWebhookRequest">Incoming webhook to be updated</param>
        /// <returns>ApiResponse of IncomingWebhook</returns>
        ApiResponse<IncomingWebhook> UpdateIncomingWebhookWithHttpInfo(string hookId, UpdateIncomingWebhookRequest updateIncomingWebhookRequest);
        /// <summary>
        /// Update an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Update an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">outgoing Webhook GUID</param>
        /// <param name="updateOutgoingWebhookRequest">Outgoing webhook to be updated</param>
        /// <returns>OutgoingWebhook</returns>
        OutgoingWebhook UpdateOutgoingWebhook(string hookId, UpdateOutgoingWebhookRequest updateOutgoingWebhookRequest);

        /// <summary>
        /// Update an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Update an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">outgoing Webhook GUID</param>
        /// <param name="updateOutgoingWebhookRequest">Outgoing webhook to be updated</param>
        /// <returns>ApiResponse of OutgoingWebhook</returns>
        ApiResponse<OutgoingWebhook> UpdateOutgoingWebhookWithHttpInfo(string hookId, UpdateOutgoingWebhookRequest updateOutgoingWebhookRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IWebhooksApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Create an incoming webhook
        /// </summary>
        /// <remarks>
        /// Create an incoming webhook for a channel. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_incoming_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createIncomingWebhookRequest">Incoming webhook to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of IncomingWebhook</returns>
        System.Threading.Tasks.Task<IncomingWebhook> CreateIncomingWebhookAsync(CreateIncomingWebhookRequest createIncomingWebhookRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create an incoming webhook
        /// </summary>
        /// <remarks>
        /// Create an incoming webhook for a channel. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_incoming_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createIncomingWebhookRequest">Incoming webhook to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (IncomingWebhook)</returns>
        System.Threading.Tasks.Task<ApiResponse<IncomingWebhook>> CreateIncomingWebhookWithHttpInfoAsync(CreateIncomingWebhookRequest createIncomingWebhookRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Create an outgoing webhook for a team. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_outgoing_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createOutgoingWebhookRequest">Outgoing webhook to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OutgoingWebhook</returns>
        System.Threading.Tasks.Task<OutgoingWebhook> CreateOutgoingWebhookAsync(CreateOutgoingWebhookRequest createOutgoingWebhookRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Create an outgoing webhook for a team. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_outgoing_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createOutgoingWebhookRequest">Outgoing webhook to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OutgoingWebhook)</returns>
        System.Threading.Tasks.Task<ApiResponse<OutgoingWebhook>> CreateOutgoingWebhookWithHttpInfoAsync(CreateOutgoingWebhookRequest createOutgoingWebhookRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete an incoming webhook
        /// </summary>
        /// <remarks>
        /// Delete an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> DeleteIncomingWebhookAsync(string hookId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete an incoming webhook
        /// </summary>
        /// <remarks>
        /// Delete an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> DeleteIncomingWebhookWithHttpInfoAsync(string hookId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Delete an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> DeleteOutgoingWebhookAsync(string hookId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Delete an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> DeleteOutgoingWebhookWithHttpInfoAsync(string hookId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get an incoming webhook
        /// </summary>
        /// <remarks>
        /// Get an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of IncomingWebhook</returns>
        System.Threading.Tasks.Task<IncomingWebhook> GetIncomingWebhookAsync(string hookId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get an incoming webhook
        /// </summary>
        /// <remarks>
        /// Get an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (IncomingWebhook)</returns>
        System.Threading.Tasks.Task<ApiResponse<IncomingWebhook>> GetIncomingWebhookWithHttpInfoAsync(string hookId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List incoming webhooks
        /// </summary>
        /// <remarks>
        /// Get a page of a list of incoming webhooks. Optionally filter for a specific team using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="includeTotalCount">Appends a total count of returned hooks inside the response object - ex: &#x60;{ \&quot;incoming_webhooks\&quot;: [], \&quot;total_count\&quot;: 0 }&#x60;. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;IncomingWebhook&gt;</returns>
        System.Threading.Tasks.Task<List<IncomingWebhook>> GetIncomingWebhooksAsync(int? page = default, int? perPage = default, string? teamId = default, bool? includeTotalCount = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List incoming webhooks
        /// </summary>
        /// <remarks>
        /// Get a page of a list of incoming webhooks. Optionally filter for a specific team using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="includeTotalCount">Appends a total count of returned hooks inside the response object - ex: &#x60;{ \&quot;incoming_webhooks\&quot;: [], \&quot;total_count\&quot;: 0 }&#x60;. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;IncomingWebhook&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<IncomingWebhook>>> GetIncomingWebhooksWithHttpInfoAsync(int? page = default, int? perPage = default, string? teamId = default, bool? includeTotalCount = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Get an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OutgoingWebhook</returns>
        System.Threading.Tasks.Task<OutgoingWebhook> GetOutgoingWebhookAsync(string hookId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Get an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OutgoingWebhook)</returns>
        System.Threading.Tasks.Task<ApiResponse<OutgoingWebhook>> GetOutgoingWebhookWithHttpInfoAsync(string hookId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List outgoing webhooks
        /// </summary>
        /// <remarks>
        /// Get a page of a list of outgoing webhooks. Optionally filter for a specific team or channel using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team/channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="channelId">The ID of the channel to get hooks for. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;OutgoingWebhook&gt;</returns>
        System.Threading.Tasks.Task<List<OutgoingWebhook>> GetOutgoingWebhooksAsync(int? page = default, int? perPage = default, string? teamId = default, string? channelId = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List outgoing webhooks
        /// </summary>
        /// <remarks>
        /// Get a page of a list of outgoing webhooks. Optionally filter for a specific team or channel using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team/channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="channelId">The ID of the channel to get hooks for. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;OutgoingWebhook&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<OutgoingWebhook>>> GetOutgoingWebhooksWithHttpInfoAsync(int? page = default, int? perPage = default, string? teamId = default, string? channelId = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Regenerate the token for the outgoing webhook.
        /// </summary>
        /// <remarks>
        /// Regenerate the token for the outgoing webhook. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> RegenOutgoingHookTokenAsync(string hookId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Regenerate the token for the outgoing webhook.
        /// </summary>
        /// <remarks>
        /// Regenerate the token for the outgoing webhook. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> RegenOutgoingHookTokenWithHttpInfoAsync(string hookId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an incoming webhook
        /// </summary>
        /// <remarks>
        /// Update an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <param name="updateIncomingWebhookRequest">Incoming webhook to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of IncomingWebhook</returns>
        System.Threading.Tasks.Task<IncomingWebhook> UpdateIncomingWebhookAsync(string hookId, UpdateIncomingWebhookRequest updateIncomingWebhookRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update an incoming webhook
        /// </summary>
        /// <remarks>
        /// Update an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <param name="updateIncomingWebhookRequest">Incoming webhook to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (IncomingWebhook)</returns>
        System.Threading.Tasks.Task<ApiResponse<IncomingWebhook>> UpdateIncomingWebhookWithHttpInfoAsync(string hookId, UpdateIncomingWebhookRequest updateIncomingWebhookRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Update an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">outgoing Webhook GUID</param>
        /// <param name="updateOutgoingWebhookRequest">Outgoing webhook to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OutgoingWebhook</returns>
        System.Threading.Tasks.Task<OutgoingWebhook> UpdateOutgoingWebhookAsync(string hookId, UpdateOutgoingWebhookRequest updateOutgoingWebhookRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update an outgoing webhook
        /// </summary>
        /// <remarks>
        /// Update an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">outgoing Webhook GUID</param>
        /// <param name="updateOutgoingWebhookRequest">Outgoing webhook to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OutgoingWebhook)</returns>
        System.Threading.Tasks.Task<ApiResponse<OutgoingWebhook>> UpdateOutgoingWebhookWithHttpInfoAsync(string hookId, UpdateOutgoingWebhookRequest updateOutgoingWebhookRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IWebhooksApi : IWebhooksApiSync, IWebhooksApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class WebhooksApi : IDisposable, IWebhooksApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="WebhooksApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public WebhooksApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WebhooksApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public WebhooksApi(string basePath)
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
        /// Initializes a new instance of the <see cref="WebhooksApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public WebhooksApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="WebhooksApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public WebhooksApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WebhooksApi"/> class.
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
        public WebhooksApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="WebhooksApi"/> class using Configuration object.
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
        public WebhooksApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="WebhooksApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public WebhooksApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Create an incoming webhook Create an incoming webhook for a channel. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_incoming_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createIncomingWebhookRequest">Incoming webhook to be created</param>
        /// <returns>IncomingWebhook</returns>
        public IncomingWebhook CreateIncomingWebhook(CreateIncomingWebhookRequest createIncomingWebhookRequest)
        {
            MattermostClient.Net.Client.ApiResponse<IncomingWebhook> localVarResponse = CreateIncomingWebhookWithHttpInfo(createIncomingWebhookRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create an incoming webhook Create an incoming webhook for a channel. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_incoming_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createIncomingWebhookRequest">Incoming webhook to be created</param>
        /// <returns>ApiResponse of IncomingWebhook</returns>
        public MattermostClient.Net.Client.ApiResponse<IncomingWebhook> CreateIncomingWebhookWithHttpInfo(CreateIncomingWebhookRequest createIncomingWebhookRequest)
        {
            // verify the required parameter 'createIncomingWebhookRequest' is set
            if (createIncomingWebhookRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createIncomingWebhookRequest' when calling WebhooksApi->CreateIncomingWebhook");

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

            localVarRequestOptions.Data = createIncomingWebhookRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<IncomingWebhook>("/api/v4/hooks/incoming", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateIncomingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create an incoming webhook Create an incoming webhook for a channel. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_incoming_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createIncomingWebhookRequest">Incoming webhook to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of IncomingWebhook</returns>
        public async System.Threading.Tasks.Task<IncomingWebhook> CreateIncomingWebhookAsync(CreateIncomingWebhookRequest createIncomingWebhookRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<IncomingWebhook> localVarResponse = await CreateIncomingWebhookWithHttpInfoAsync(createIncomingWebhookRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create an incoming webhook Create an incoming webhook for a channel. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_incoming_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createIncomingWebhookRequest">Incoming webhook to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (IncomingWebhook)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<IncomingWebhook>> CreateIncomingWebhookWithHttpInfoAsync(CreateIncomingWebhookRequest createIncomingWebhookRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'createIncomingWebhookRequest' is set
            if (createIncomingWebhookRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createIncomingWebhookRequest' when calling WebhooksApi->CreateIncomingWebhook");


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

            localVarRequestOptions.Data = createIncomingWebhookRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<IncomingWebhook>("/api/v4/hooks/incoming", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateIncomingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create an outgoing webhook Create an outgoing webhook for a team. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_outgoing_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createOutgoingWebhookRequest">Outgoing webhook to be created</param>
        /// <returns>OutgoingWebhook</returns>
        public OutgoingWebhook CreateOutgoingWebhook(CreateOutgoingWebhookRequest createOutgoingWebhookRequest)
        {
            MattermostClient.Net.Client.ApiResponse<OutgoingWebhook> localVarResponse = CreateOutgoingWebhookWithHttpInfo(createOutgoingWebhookRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create an outgoing webhook Create an outgoing webhook for a team. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_outgoing_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createOutgoingWebhookRequest">Outgoing webhook to be created</param>
        /// <returns>ApiResponse of OutgoingWebhook</returns>
        public MattermostClient.Net.Client.ApiResponse<OutgoingWebhook> CreateOutgoingWebhookWithHttpInfo(CreateOutgoingWebhookRequest createOutgoingWebhookRequest)
        {
            // verify the required parameter 'createOutgoingWebhookRequest' is set
            if (createOutgoingWebhookRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createOutgoingWebhookRequest' when calling WebhooksApi->CreateOutgoingWebhook");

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

            localVarRequestOptions.Data = createOutgoingWebhookRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<OutgoingWebhook>("/api/v4/hooks/outgoing", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateOutgoingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create an outgoing webhook Create an outgoing webhook for a team. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_outgoing_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createOutgoingWebhookRequest">Outgoing webhook to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OutgoingWebhook</returns>
        public async System.Threading.Tasks.Task<OutgoingWebhook> CreateOutgoingWebhookAsync(CreateOutgoingWebhookRequest createOutgoingWebhookRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<OutgoingWebhook> localVarResponse = await CreateOutgoingWebhookWithHttpInfoAsync(createOutgoingWebhookRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create an outgoing webhook Create an outgoing webhook for a team. ##### Permissions &#x60;manage_webhooks&#x60; for the team the webhook is in.  &#x60;manage_others_outgoing_webhooks&#x60; for the team the webhook is in if the user is different than the requester. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createOutgoingWebhookRequest">Outgoing webhook to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OutgoingWebhook)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<OutgoingWebhook>> CreateOutgoingWebhookWithHttpInfoAsync(CreateOutgoingWebhookRequest createOutgoingWebhookRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'createOutgoingWebhookRequest' is set
            if (createOutgoingWebhookRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createOutgoingWebhookRequest' when calling WebhooksApi->CreateOutgoingWebhook");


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

            localVarRequestOptions.Data = createOutgoingWebhookRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<OutgoingWebhook>("/api/v4/hooks/outgoing", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateOutgoingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an incoming webhook Delete an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming webhook GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK DeleteIncomingWebhook(string hookId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = DeleteIncomingWebhookWithHttpInfo(hookId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an incoming webhook Delete an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming webhook GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> DeleteIncomingWebhookWithHttpInfo(string hookId)
        {
            // verify the required parameter 'hookId' is set
            if (hookId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'hookId' when calling WebhooksApi->DeleteIncomingWebhook");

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

            localVarRequestOptions.PathParameters.Add("hook_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(hookId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/hooks/incoming/{hook_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteIncomingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an incoming webhook Delete an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> DeleteIncomingWebhookAsync(string hookId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await DeleteIncomingWebhookWithHttpInfoAsync(hookId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an incoming webhook Delete an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> DeleteIncomingWebhookWithHttpInfoAsync(string hookId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'hookId' is set
            if (hookId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'hookId' when calling WebhooksApi->DeleteIncomingWebhook");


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

            localVarRequestOptions.PathParameters.Add("hook_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(hookId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/hooks/incoming/{hook_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteIncomingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an outgoing webhook Delete an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK DeleteOutgoingWebhook(string hookId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = DeleteOutgoingWebhookWithHttpInfo(hookId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an outgoing webhook Delete an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> DeleteOutgoingWebhookWithHttpInfo(string hookId)
        {
            // verify the required parameter 'hookId' is set
            if (hookId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'hookId' when calling WebhooksApi->DeleteOutgoingWebhook");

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

            localVarRequestOptions.PathParameters.Add("hook_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(hookId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/hooks/outgoing/{hook_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteOutgoingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an outgoing webhook Delete an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> DeleteOutgoingWebhookAsync(string hookId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await DeleteOutgoingWebhookWithHttpInfoAsync(hookId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an outgoing webhook Delete an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> DeleteOutgoingWebhookWithHttpInfoAsync(string hookId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'hookId' is set
            if (hookId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'hookId' when calling WebhooksApi->DeleteOutgoingWebhook");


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

            localVarRequestOptions.PathParameters.Add("hook_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(hookId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/hooks/outgoing/{hook_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteOutgoingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get an incoming webhook Get an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <returns>IncomingWebhook</returns>
        public IncomingWebhook GetIncomingWebhook(string hookId)
        {
            MattermostClient.Net.Client.ApiResponse<IncomingWebhook> localVarResponse = GetIncomingWebhookWithHttpInfo(hookId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get an incoming webhook Get an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <returns>ApiResponse of IncomingWebhook</returns>
        public MattermostClient.Net.Client.ApiResponse<IncomingWebhook> GetIncomingWebhookWithHttpInfo(string hookId)
        {
            // verify the required parameter 'hookId' is set
            if (hookId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'hookId' when calling WebhooksApi->GetIncomingWebhook");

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

            localVarRequestOptions.PathParameters.Add("hook_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(hookId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<IncomingWebhook>("/api/v4/hooks/incoming/{hook_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetIncomingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get an incoming webhook Get an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of IncomingWebhook</returns>
        public async System.Threading.Tasks.Task<IncomingWebhook> GetIncomingWebhookAsync(string hookId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<IncomingWebhook> localVarResponse = await GetIncomingWebhookWithHttpInfoAsync(hookId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get an incoming webhook Get an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (IncomingWebhook)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<IncomingWebhook>> GetIncomingWebhookWithHttpInfoAsync(string hookId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'hookId' is set
            if (hookId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'hookId' when calling WebhooksApi->GetIncomingWebhook");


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

            localVarRequestOptions.PathParameters.Add("hook_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(hookId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<IncomingWebhook>("/api/v4/hooks/incoming/{hook_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetIncomingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List incoming webhooks Get a page of a list of incoming webhooks. Optionally filter for a specific team using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="includeTotalCount">Appends a total count of returned hooks inside the response object - ex: &#x60;{ \&quot;incoming_webhooks\&quot;: [], \&quot;total_count\&quot;: 0 }&#x60;. (optional, default to false)</param>
        /// <returns>List&lt;IncomingWebhook&gt;</returns>
        public List<IncomingWebhook> GetIncomingWebhooks(int? page = default, int? perPage = default, string? teamId = default, bool? includeTotalCount = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<IncomingWebhook>> localVarResponse = GetIncomingWebhooksWithHttpInfo(page, perPage, teamId, includeTotalCount);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List incoming webhooks Get a page of a list of incoming webhooks. Optionally filter for a specific team using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="includeTotalCount">Appends a total count of returned hooks inside the response object - ex: &#x60;{ \&quot;incoming_webhooks\&quot;: [], \&quot;total_count\&quot;: 0 }&#x60;. (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;IncomingWebhook&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<IncomingWebhook>> GetIncomingWebhooksWithHttpInfo(int? page = default, int? perPage = default, string? teamId = default, bool? includeTotalCount = default)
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
            if (teamId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_id", teamId));
            }
            if (includeTotalCount != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_total_count", includeTotalCount));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<IncomingWebhook>>("/api/v4/hooks/incoming", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetIncomingWebhooks", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List incoming webhooks Get a page of a list of incoming webhooks. Optionally filter for a specific team using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="includeTotalCount">Appends a total count of returned hooks inside the response object - ex: &#x60;{ \&quot;incoming_webhooks\&quot;: [], \&quot;total_count\&quot;: 0 }&#x60;. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;IncomingWebhook&gt;</returns>
        public async System.Threading.Tasks.Task<List<IncomingWebhook>> GetIncomingWebhooksAsync(int? page = default, int? perPage = default, string? teamId = default, bool? includeTotalCount = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<IncomingWebhook>> localVarResponse = await GetIncomingWebhooksWithHttpInfoAsync(page, perPage, teamId, includeTotalCount, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List incoming webhooks Get a page of a list of incoming webhooks. Optionally filter for a specific team using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="includeTotalCount">Appends a total count of returned hooks inside the response object - ex: &#x60;{ \&quot;incoming_webhooks\&quot;: [], \&quot;total_count\&quot;: 0 }&#x60;. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;IncomingWebhook&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<IncomingWebhook>>> GetIncomingWebhooksWithHttpInfoAsync(int? page = default, int? perPage = default, string? teamId = default, bool? includeTotalCount = default, System.Threading.CancellationToken cancellationToken = default)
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
            if (teamId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_id", teamId));
            }
            if (includeTotalCount != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_total_count", includeTotalCount));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<IncomingWebhook>>("/api/v4/hooks/incoming", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetIncomingWebhooks", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get an outgoing webhook Get an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <returns>OutgoingWebhook</returns>
        public OutgoingWebhook GetOutgoingWebhook(string hookId)
        {
            MattermostClient.Net.Client.ApiResponse<OutgoingWebhook> localVarResponse = GetOutgoingWebhookWithHttpInfo(hookId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get an outgoing webhook Get an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <returns>ApiResponse of OutgoingWebhook</returns>
        public MattermostClient.Net.Client.ApiResponse<OutgoingWebhook> GetOutgoingWebhookWithHttpInfo(string hookId)
        {
            // verify the required parameter 'hookId' is set
            if (hookId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'hookId' when calling WebhooksApi->GetOutgoingWebhook");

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

            localVarRequestOptions.PathParameters.Add("hook_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(hookId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<OutgoingWebhook>("/api/v4/hooks/outgoing/{hook_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetOutgoingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get an outgoing webhook Get an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OutgoingWebhook</returns>
        public async System.Threading.Tasks.Task<OutgoingWebhook> GetOutgoingWebhookAsync(string hookId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<OutgoingWebhook> localVarResponse = await GetOutgoingWebhookWithHttpInfoAsync(hookId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get an outgoing webhook Get an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OutgoingWebhook)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<OutgoingWebhook>> GetOutgoingWebhookWithHttpInfoAsync(string hookId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'hookId' is set
            if (hookId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'hookId' when calling WebhooksApi->GetOutgoingWebhook");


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

            localVarRequestOptions.PathParameters.Add("hook_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(hookId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<OutgoingWebhook>("/api/v4/hooks/outgoing/{hook_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetOutgoingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List outgoing webhooks Get a page of a list of outgoing webhooks. Optionally filter for a specific team or channel using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team/channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="channelId">The ID of the channel to get hooks for. (optional)</param>
        /// <returns>List&lt;OutgoingWebhook&gt;</returns>
        public List<OutgoingWebhook> GetOutgoingWebhooks(int? page = default, int? perPage = default, string? teamId = default, string? channelId = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<OutgoingWebhook>> localVarResponse = GetOutgoingWebhooksWithHttpInfo(page, perPage, teamId, channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List outgoing webhooks Get a page of a list of outgoing webhooks. Optionally filter for a specific team or channel using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team/channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="channelId">The ID of the channel to get hooks for. (optional)</param>
        /// <returns>ApiResponse of List&lt;OutgoingWebhook&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<OutgoingWebhook>> GetOutgoingWebhooksWithHttpInfo(int? page = default, int? perPage = default, string? teamId = default, string? channelId = default)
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
            if (teamId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_id", teamId));
            }
            if (channelId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "channel_id", channelId));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<OutgoingWebhook>>("/api/v4/hooks/outgoing", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetOutgoingWebhooks", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List outgoing webhooks Get a page of a list of outgoing webhooks. Optionally filter for a specific team or channel using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team/channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="channelId">The ID of the channel to get hooks for. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;OutgoingWebhook&gt;</returns>
        public async System.Threading.Tasks.Task<List<OutgoingWebhook>> GetOutgoingWebhooksAsync(int? page = default, int? perPage = default, string? teamId = default, string? channelId = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<OutgoingWebhook>> localVarResponse = await GetOutgoingWebhooksWithHttpInfoAsync(page, perPage, teamId, channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List outgoing webhooks Get a page of a list of outgoing webhooks. Optionally filter for a specific team or channel using query parameters. ##### Permissions &#x60;manage_webhooks&#x60; for the system or &#x60;manage_webhooks&#x60; for the specific team/channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of hooks per page. (optional, default to 60)</param>
        /// <param name="teamId">The ID of the team to get hooks for. (optional)</param>
        /// <param name="channelId">The ID of the channel to get hooks for. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;OutgoingWebhook&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<OutgoingWebhook>>> GetOutgoingWebhooksWithHttpInfoAsync(int? page = default, int? perPage = default, string? teamId = default, string? channelId = default, System.Threading.CancellationToken cancellationToken = default)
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
            if (teamId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_id", teamId));
            }
            if (channelId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "channel_id", channelId));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<OutgoingWebhook>>("/api/v4/hooks/outgoing", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetOutgoingWebhooks", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Regenerate the token for the outgoing webhook. Regenerate the token for the outgoing webhook. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK RegenOutgoingHookToken(string hookId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = RegenOutgoingHookTokenWithHttpInfo(hookId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Regenerate the token for the outgoing webhook. Regenerate the token for the outgoing webhook. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> RegenOutgoingHookTokenWithHttpInfo(string hookId)
        {
            // verify the required parameter 'hookId' is set
            if (hookId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'hookId' when calling WebhooksApi->RegenOutgoingHookToken");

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

            localVarRequestOptions.PathParameters.Add("hook_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(hookId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/hooks/outgoing/{hook_id}/regen_token", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RegenOutgoingHookToken", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Regenerate the token for the outgoing webhook. Regenerate the token for the outgoing webhook. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> RegenOutgoingHookTokenAsync(string hookId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await RegenOutgoingHookTokenWithHttpInfoAsync(hookId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Regenerate the token for the outgoing webhook. Regenerate the token for the outgoing webhook. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Outgoing webhook GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> RegenOutgoingHookTokenWithHttpInfoAsync(string hookId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'hookId' is set
            if (hookId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'hookId' when calling WebhooksApi->RegenOutgoingHookToken");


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

            localVarRequestOptions.PathParameters.Add("hook_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(hookId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/hooks/outgoing/{hook_id}/regen_token", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RegenOutgoingHookToken", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update an incoming webhook Update an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <param name="updateIncomingWebhookRequest">Incoming webhook to be updated</param>
        /// <returns>IncomingWebhook</returns>
        public IncomingWebhook UpdateIncomingWebhook(string hookId, UpdateIncomingWebhookRequest updateIncomingWebhookRequest)
        {
            MattermostClient.Net.Client.ApiResponse<IncomingWebhook> localVarResponse = UpdateIncomingWebhookWithHttpInfo(hookId, updateIncomingWebhookRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update an incoming webhook Update an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <param name="updateIncomingWebhookRequest">Incoming webhook to be updated</param>
        /// <returns>ApiResponse of IncomingWebhook</returns>
        public MattermostClient.Net.Client.ApiResponse<IncomingWebhook> UpdateIncomingWebhookWithHttpInfo(string hookId, UpdateIncomingWebhookRequest updateIncomingWebhookRequest)
        {
            // verify the required parameter 'hookId' is set
            if (hookId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'hookId' when calling WebhooksApi->UpdateIncomingWebhook");

            // verify the required parameter 'updateIncomingWebhookRequest' is set
            if (updateIncomingWebhookRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateIncomingWebhookRequest' when calling WebhooksApi->UpdateIncomingWebhook");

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

            localVarRequestOptions.PathParameters.Add("hook_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(hookId)); // path parameter
            localVarRequestOptions.Data = updateIncomingWebhookRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<IncomingWebhook>("/api/v4/hooks/incoming/{hook_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateIncomingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update an incoming webhook Update an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <param name="updateIncomingWebhookRequest">Incoming webhook to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of IncomingWebhook</returns>
        public async System.Threading.Tasks.Task<IncomingWebhook> UpdateIncomingWebhookAsync(string hookId, UpdateIncomingWebhookRequest updateIncomingWebhookRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<IncomingWebhook> localVarResponse = await UpdateIncomingWebhookWithHttpInfoAsync(hookId, updateIncomingWebhookRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update an incoming webhook Update an incoming webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">Incoming Webhook GUID</param>
        /// <param name="updateIncomingWebhookRequest">Incoming webhook to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (IncomingWebhook)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<IncomingWebhook>> UpdateIncomingWebhookWithHttpInfoAsync(string hookId, UpdateIncomingWebhookRequest updateIncomingWebhookRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'hookId' is set
            if (hookId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'hookId' when calling WebhooksApi->UpdateIncomingWebhook");

            // verify the required parameter 'updateIncomingWebhookRequest' is set
            if (updateIncomingWebhookRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateIncomingWebhookRequest' when calling WebhooksApi->UpdateIncomingWebhook");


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

            localVarRequestOptions.PathParameters.Add("hook_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(hookId)); // path parameter
            localVarRequestOptions.Data = updateIncomingWebhookRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<IncomingWebhook>("/api/v4/hooks/incoming/{hook_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateIncomingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update an outgoing webhook Update an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">outgoing Webhook GUID</param>
        /// <param name="updateOutgoingWebhookRequest">Outgoing webhook to be updated</param>
        /// <returns>OutgoingWebhook</returns>
        public OutgoingWebhook UpdateOutgoingWebhook(string hookId, UpdateOutgoingWebhookRequest updateOutgoingWebhookRequest)
        {
            MattermostClient.Net.Client.ApiResponse<OutgoingWebhook> localVarResponse = UpdateOutgoingWebhookWithHttpInfo(hookId, updateOutgoingWebhookRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update an outgoing webhook Update an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">outgoing Webhook GUID</param>
        /// <param name="updateOutgoingWebhookRequest">Outgoing webhook to be updated</param>
        /// <returns>ApiResponse of OutgoingWebhook</returns>
        public MattermostClient.Net.Client.ApiResponse<OutgoingWebhook> UpdateOutgoingWebhookWithHttpInfo(string hookId, UpdateOutgoingWebhookRequest updateOutgoingWebhookRequest)
        {
            // verify the required parameter 'hookId' is set
            if (hookId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'hookId' when calling WebhooksApi->UpdateOutgoingWebhook");

            // verify the required parameter 'updateOutgoingWebhookRequest' is set
            if (updateOutgoingWebhookRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateOutgoingWebhookRequest' when calling WebhooksApi->UpdateOutgoingWebhook");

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

            localVarRequestOptions.PathParameters.Add("hook_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(hookId)); // path parameter
            localVarRequestOptions.Data = updateOutgoingWebhookRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<OutgoingWebhook>("/api/v4/hooks/outgoing/{hook_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateOutgoingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update an outgoing webhook Update an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">outgoing Webhook GUID</param>
        /// <param name="updateOutgoingWebhookRequest">Outgoing webhook to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OutgoingWebhook</returns>
        public async System.Threading.Tasks.Task<OutgoingWebhook> UpdateOutgoingWebhookAsync(string hookId, UpdateOutgoingWebhookRequest updateOutgoingWebhookRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<OutgoingWebhook> localVarResponse = await UpdateOutgoingWebhookWithHttpInfoAsync(hookId, updateOutgoingWebhookRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update an outgoing webhook Update an outgoing webhook given the hook id. ##### Permissions &#x60;manage_webhooks&#x60; for system or &#x60;manage_webhooks&#x60; for the specific team or &#x60;manage_webhooks&#x60; for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="hookId">outgoing Webhook GUID</param>
        /// <param name="updateOutgoingWebhookRequest">Outgoing webhook to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OutgoingWebhook)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<OutgoingWebhook>> UpdateOutgoingWebhookWithHttpInfoAsync(string hookId, UpdateOutgoingWebhookRequest updateOutgoingWebhookRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'hookId' is set
            if (hookId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'hookId' when calling WebhooksApi->UpdateOutgoingWebhook");

            // verify the required parameter 'updateOutgoingWebhookRequest' is set
            if (updateOutgoingWebhookRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateOutgoingWebhookRequest' when calling WebhooksApi->UpdateOutgoingWebhook");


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

            localVarRequestOptions.PathParameters.Add("hook_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(hookId)); // path parameter
            localVarRequestOptions.Data = updateOutgoingWebhookRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<OutgoingWebhook>("/api/v4/hooks/outgoing/{hook_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateOutgoingWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
