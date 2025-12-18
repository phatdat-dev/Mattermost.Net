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
    public interface IBotsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Assign a bot to a user
        /// </summary>
        /// <remarks>
        /// Assign a bot to a specified user. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="userId">The user ID to assign the bot to.</param>
        /// <returns>Bot</returns>
        Bot AssignBot(string botUserId, string userId);

        /// <summary>
        /// Assign a bot to a user
        /// </summary>
        /// <remarks>
        /// Assign a bot to a specified user. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="userId">The user ID to assign the bot to.</param>
        /// <returns>ApiResponse of Bot</returns>
        ApiResponse<Bot> AssignBotWithHttpInfo(string botUserId, string userId);
        /// <summary>
        /// Convert a bot into a user
        /// </summary>
        /// <remarks>
        /// Convert a bot into a user.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="convertBotToUserRequest">Data to be used in the user creation</param>
        /// <param name="setSystemAdmin">Whether to give the user the system admin role. (optional, default to false)</param>
        /// <returns>StatusOK</returns>
        StatusOK ConvertBotToUser(string botUserId, ConvertBotToUserRequest convertBotToUserRequest, bool? setSystemAdmin = default);

        /// <summary>
        /// Convert a bot into a user
        /// </summary>
        /// <remarks>
        /// Convert a bot into a user.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="convertBotToUserRequest">Data to be used in the user creation</param>
        /// <param name="setSystemAdmin">Whether to give the user the system admin role. (optional, default to false)</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> ConvertBotToUserWithHttpInfo(string botUserId, ConvertBotToUserRequest convertBotToUserRequest, bool? setSystemAdmin = default);
        /// <summary>
        /// Convert a user into a bot
        /// </summary>
        /// <remarks>
        /// Convert a user into a bot.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK ConvertUserToBot(string userId);

        /// <summary>
        /// Convert a user into a bot
        /// </summary>
        /// <remarks>
        /// Convert a user into a bot.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> ConvertUserToBotWithHttpInfo(string userId);
        /// <summary>
        /// Create a bot
        /// </summary>
        /// <remarks>
        /// Create a new bot account on the system. Username is required. ##### Permissions Must have &#x60;create_bot&#x60; permission. __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <returns>Bot</returns>
        Bot CreateBot(CreateBotRequest createBotRequest);

        /// <summary>
        /// Create a bot
        /// </summary>
        /// <remarks>
        /// Create a new bot account on the system. Username is required. ##### Permissions Must have &#x60;create_bot&#x60; permission. __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <returns>ApiResponse of Bot</returns>
        ApiResponse<Bot> CreateBotWithHttpInfo(CreateBotRequest createBotRequest);
        /// <summary>
        /// Delete bot&#39;s LHS icon image
        /// </summary>
        /// <remarks>
        /// Delete bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns>StatusOK</returns>
        StatusOK DeleteBotIconImage(string botUserId);

        /// <summary>
        /// Delete bot&#39;s LHS icon image
        /// </summary>
        /// <remarks>
        /// Delete bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> DeleteBotIconImageWithHttpInfo(string botUserId);
        /// <summary>
        /// Disable a bot
        /// </summary>
        /// <remarks>
        /// Disable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns>Bot</returns>
        Bot DisableBot(string botUserId);

        /// <summary>
        /// Disable a bot
        /// </summary>
        /// <remarks>
        /// Disable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns>ApiResponse of Bot</returns>
        ApiResponse<Bot> DisableBotWithHttpInfo(string botUserId);
        /// <summary>
        /// Enable a bot
        /// </summary>
        /// <remarks>
        /// Enable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns>Bot</returns>
        Bot EnableBot(string botUserId);

        /// <summary>
        /// Enable a bot
        /// </summary>
        /// <remarks>
        /// Enable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns>ApiResponse of Bot</returns>
        ApiResponse<Bot> EnableBotWithHttpInfo(string botUserId);
        /// <summary>
        /// Get a bot
        /// </summary>
        /// <remarks>
        /// Get a bot specified by its bot id. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <returns>Bot</returns>
        Bot GetBot(string botUserId, bool? includeDeleted = default);

        /// <summary>
        /// Get a bot
        /// </summary>
        /// <remarks>
        /// Get a bot specified by its bot id. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <returns>ApiResponse of Bot</returns>
        ApiResponse<Bot> GetBotWithHttpInfo(string botUserId, bool? includeDeleted = default);
        /// <summary>
        /// Get bot&#39;s LHS icon
        /// </summary>
        /// <remarks>
        /// Get a bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must be logged in. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns></returns>
        void GetBotIconImage(string botUserId);

        /// <summary>
        /// Get bot&#39;s LHS icon
        /// </summary>
        /// <remarks>
        /// Get a bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must be logged in. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> GetBotIconImageWithHttpInfo(string botUserId);
        /// <summary>
        /// Get bots
        /// </summary>
        /// <remarks>
        /// Get a page of a list of bots. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <param name="onlyOrphaned">When true, only orphaned bots will be returned. A bot is considered orphaned if its owner has been deactivated. (optional)</param>
        /// <returns>List&lt;Bot&gt;</returns>
        List<Bot> GetBots(int? page = default, int? perPage = default, bool? includeDeleted = default, bool? onlyOrphaned = default);

        /// <summary>
        /// Get bots
        /// </summary>
        /// <remarks>
        /// Get a page of a list of bots. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <param name="onlyOrphaned">When true, only orphaned bots will be returned. A bot is considered orphaned if its owner has been deactivated. (optional)</param>
        /// <returns>ApiResponse of List&lt;Bot&gt;</returns>
        ApiResponse<List<Bot>> GetBotsWithHttpInfo(int? page = default, int? perPage = default, bool? includeDeleted = default, bool? onlyOrphaned = default);
        /// <summary>
        /// Patch a bot
        /// </summary>
        /// <remarks>
        /// Partially update a bot by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <returns>Bot</returns>
        Bot PatchBot(string botUserId, CreateBotRequest createBotRequest);

        /// <summary>
        /// Patch a bot
        /// </summary>
        /// <remarks>
        /// Partially update a bot by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <returns>ApiResponse of Bot</returns>
        ApiResponse<Bot> PatchBotWithHttpInfo(string botUserId, CreateBotRequest createBotRequest);
        /// <summary>
        /// Set bot&#39;s LHS icon image
        /// </summary>
        /// <remarks>
        /// Set a bot&#39;s LHS icon image based on bot_user_id string parameter. Icon image must be SVG format, all other formats are rejected. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="image">SVG icon image to be uploaded</param>
        /// <returns>StatusOK</returns>
        StatusOK SetBotIconImage(string botUserId, FileParameter image);

        /// <summary>
        /// Set bot&#39;s LHS icon image
        /// </summary>
        /// <remarks>
        /// Set a bot&#39;s LHS icon image based on bot_user_id string parameter. Icon image must be SVG format, all other formats are rejected. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="image">SVG icon image to be uploaded</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> SetBotIconImageWithHttpInfo(string botUserId, FileParameter image);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IBotsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Assign a bot to a user
        /// </summary>
        /// <remarks>
        /// Assign a bot to a specified user. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="userId">The user ID to assign the bot to.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Bot</returns>
        System.Threading.Tasks.Task<Bot> AssignBotAsync(string botUserId, string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Assign a bot to a user
        /// </summary>
        /// <remarks>
        /// Assign a bot to a specified user. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="userId">The user ID to assign the bot to.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Bot)</returns>
        System.Threading.Tasks.Task<ApiResponse<Bot>> AssignBotWithHttpInfoAsync(string botUserId, string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Convert a bot into a user
        /// </summary>
        /// <remarks>
        /// Convert a bot into a user.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="convertBotToUserRequest">Data to be used in the user creation</param>
        /// <param name="setSystemAdmin">Whether to give the user the system admin role. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> ConvertBotToUserAsync(string botUserId, ConvertBotToUserRequest convertBotToUserRequest, bool? setSystemAdmin = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Convert a bot into a user
        /// </summary>
        /// <remarks>
        /// Convert a bot into a user.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="convertBotToUserRequest">Data to be used in the user creation</param>
        /// <param name="setSystemAdmin">Whether to give the user the system admin role. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> ConvertBotToUserWithHttpInfoAsync(string botUserId, ConvertBotToUserRequest convertBotToUserRequest, bool? setSystemAdmin = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Convert a user into a bot
        /// </summary>
        /// <remarks>
        /// Convert a user into a bot.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> ConvertUserToBotAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Convert a user into a bot
        /// </summary>
        /// <remarks>
        /// Convert a user into a bot.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> ConvertUserToBotWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a bot
        /// </summary>
        /// <remarks>
        /// Create a new bot account on the system. Username is required. ##### Permissions Must have &#x60;create_bot&#x60; permission. __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Bot</returns>
        System.Threading.Tasks.Task<Bot> CreateBotAsync(CreateBotRequest createBotRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a bot
        /// </summary>
        /// <remarks>
        /// Create a new bot account on the system. Username is required. ##### Permissions Must have &#x60;create_bot&#x60; permission. __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Bot)</returns>
        System.Threading.Tasks.Task<ApiResponse<Bot>> CreateBotWithHttpInfoAsync(CreateBotRequest createBotRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete bot&#39;s LHS icon image
        /// </summary>
        /// <remarks>
        /// Delete bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> DeleteBotIconImageAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete bot&#39;s LHS icon image
        /// </summary>
        /// <remarks>
        /// Delete bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> DeleteBotIconImageWithHttpInfoAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Disable a bot
        /// </summary>
        /// <remarks>
        /// Disable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Bot</returns>
        System.Threading.Tasks.Task<Bot> DisableBotAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Disable a bot
        /// </summary>
        /// <remarks>
        /// Disable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Bot)</returns>
        System.Threading.Tasks.Task<ApiResponse<Bot>> DisableBotWithHttpInfoAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Enable a bot
        /// </summary>
        /// <remarks>
        /// Enable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Bot</returns>
        System.Threading.Tasks.Task<Bot> EnableBotAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Enable a bot
        /// </summary>
        /// <remarks>
        /// Enable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Bot)</returns>
        System.Threading.Tasks.Task<ApiResponse<Bot>> EnableBotWithHttpInfoAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a bot
        /// </summary>
        /// <remarks>
        /// Get a bot specified by its bot id. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Bot</returns>
        System.Threading.Tasks.Task<Bot> GetBotAsync(string botUserId, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a bot
        /// </summary>
        /// <remarks>
        /// Get a bot specified by its bot id. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Bot)</returns>
        System.Threading.Tasks.Task<ApiResponse<Bot>> GetBotWithHttpInfoAsync(string botUserId, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get bot&#39;s LHS icon
        /// </summary>
        /// <remarks>
        /// Get a bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must be logged in. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task GetBotIconImageAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get bot&#39;s LHS icon
        /// </summary>
        /// <remarks>
        /// Get a bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must be logged in. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> GetBotIconImageWithHttpInfoAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get bots
        /// </summary>
        /// <remarks>
        /// Get a page of a list of bots. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <param name="onlyOrphaned">When true, only orphaned bots will be returned. A bot is considered orphaned if its owner has been deactivated. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Bot&gt;</returns>
        System.Threading.Tasks.Task<List<Bot>> GetBotsAsync(int? page = default, int? perPage = default, bool? includeDeleted = default, bool? onlyOrphaned = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get bots
        /// </summary>
        /// <remarks>
        /// Get a page of a list of bots. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <param name="onlyOrphaned">When true, only orphaned bots will be returned. A bot is considered orphaned if its owner has been deactivated. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Bot&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Bot>>> GetBotsWithHttpInfoAsync(int? page = default, int? perPage = default, bool? includeDeleted = default, bool? onlyOrphaned = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch a bot
        /// </summary>
        /// <remarks>
        /// Partially update a bot by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Bot</returns>
        System.Threading.Tasks.Task<Bot> PatchBotAsync(string botUserId, CreateBotRequest createBotRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Patch a bot
        /// </summary>
        /// <remarks>
        /// Partially update a bot by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Bot)</returns>
        System.Threading.Tasks.Task<ApiResponse<Bot>> PatchBotWithHttpInfoAsync(string botUserId, CreateBotRequest createBotRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set bot&#39;s LHS icon image
        /// </summary>
        /// <remarks>
        /// Set a bot&#39;s LHS icon image based on bot_user_id string parameter. Icon image must be SVG format, all other formats are rejected. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="image">SVG icon image to be uploaded</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> SetBotIconImageAsync(string botUserId, FileParameter image, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Set bot&#39;s LHS icon image
        /// </summary>
        /// <remarks>
        /// Set a bot&#39;s LHS icon image based on bot_user_id string parameter. Icon image must be SVG format, all other formats are rejected. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="image">SVG icon image to be uploaded</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> SetBotIconImageWithHttpInfoAsync(string botUserId, FileParameter image, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IBotsApi : IBotsApiSync, IBotsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class BotsApi : IDisposable, IBotsApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="BotsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public BotsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BotsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public BotsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="BotsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public BotsApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="BotsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public BotsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BotsApi"/> class.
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
        public BotsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="BotsApi"/> class using Configuration object.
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
        public BotsApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="BotsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public BotsApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Assign a bot to a user Assign a bot to a specified user. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="userId">The user ID to assign the bot to.</param>
        /// <returns>Bot</returns>
        public Bot AssignBot(string botUserId, string userId)
        {
            MattermostClient.Net.Client.ApiResponse<Bot> localVarResponse = AssignBotWithHttpInfo(botUserId, userId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Assign a bot to a user Assign a bot to a specified user. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="userId">The user ID to assign the bot to.</param>
        /// <returns>ApiResponse of Bot</returns>
        public MattermostClient.Net.Client.ApiResponse<Bot> AssignBotWithHttpInfo(string botUserId, string userId)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->AssignBot");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling BotsApi->AssignBot");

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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Bot>("/api/v4/bots/{bot_user_id}/assign/{user_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AssignBot", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Assign a bot to a user Assign a bot to a specified user. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="userId">The user ID to assign the bot to.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Bot</returns>
        public async System.Threading.Tasks.Task<Bot> AssignBotAsync(string botUserId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Bot> localVarResponse = await AssignBotWithHttpInfoAsync(botUserId, userId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Assign a bot to a user Assign a bot to a specified user. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="userId">The user ID to assign the bot to.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Bot)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Bot>> AssignBotWithHttpInfoAsync(string botUserId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->AssignBot");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling BotsApi->AssignBot");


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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Bot>("/api/v4/bots/{bot_user_id}/assign/{user_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AssignBot", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Convert a bot into a user Convert a bot into a user.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="convertBotToUserRequest">Data to be used in the user creation</param>
        /// <param name="setSystemAdmin">Whether to give the user the system admin role. (optional, default to false)</param>
        /// <returns>StatusOK</returns>
        public StatusOK ConvertBotToUser(string botUserId, ConvertBotToUserRequest convertBotToUserRequest, bool? setSystemAdmin = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = ConvertBotToUserWithHttpInfo(botUserId, convertBotToUserRequest, setSystemAdmin);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Convert a bot into a user Convert a bot into a user.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="convertBotToUserRequest">Data to be used in the user creation</param>
        /// <param name="setSystemAdmin">Whether to give the user the system admin role. (optional, default to false)</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> ConvertBotToUserWithHttpInfo(string botUserId, ConvertBotToUserRequest convertBotToUserRequest, bool? setSystemAdmin = default)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->ConvertBotToUser");

            // verify the required parameter 'convertBotToUserRequest' is set
            if (convertBotToUserRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'convertBotToUserRequest' when calling BotsApi->ConvertBotToUser");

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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter
            if (setSystemAdmin != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "set_system_admin", setSystemAdmin));
            }
            localVarRequestOptions.Data = convertBotToUserRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/bots/{bot_user_id}/convert_to_user", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ConvertBotToUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Convert a bot into a user Convert a bot into a user.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="convertBotToUserRequest">Data to be used in the user creation</param>
        /// <param name="setSystemAdmin">Whether to give the user the system admin role. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> ConvertBotToUserAsync(string botUserId, ConvertBotToUserRequest convertBotToUserRequest, bool? setSystemAdmin = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await ConvertBotToUserWithHttpInfoAsync(botUserId, convertBotToUserRequest, setSystemAdmin, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Convert a bot into a user Convert a bot into a user.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="convertBotToUserRequest">Data to be used in the user creation</param>
        /// <param name="setSystemAdmin">Whether to give the user the system admin role. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> ConvertBotToUserWithHttpInfoAsync(string botUserId, ConvertBotToUserRequest convertBotToUserRequest, bool? setSystemAdmin = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->ConvertBotToUser");

            // verify the required parameter 'convertBotToUserRequest' is set
            if (convertBotToUserRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'convertBotToUserRequest' when calling BotsApi->ConvertBotToUser");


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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter
            if (setSystemAdmin != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "set_system_admin", setSystemAdmin));
            }
            localVarRequestOptions.Data = convertBotToUserRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/bots/{bot_user_id}/convert_to_user", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ConvertBotToUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Convert a user into a bot Convert a user into a bot.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK ConvertUserToBot(string userId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = ConvertUserToBotWithHttpInfo(userId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Convert a user into a bot Convert a user into a bot.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> ConvertUserToBotWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling BotsApi->ConvertUserToBot");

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

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/users/{user_id}/convert_to_bot", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ConvertUserToBot", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Convert a user into a bot Convert a user into a bot.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> ConvertUserToBotAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await ConvertUserToBotWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Convert a user into a bot Convert a user into a bot.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> ConvertUserToBotWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling BotsApi->ConvertUserToBot");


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

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/users/{user_id}/convert_to_bot", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ConvertUserToBot", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a bot Create a new bot account on the system. Username is required. ##### Permissions Must have &#x60;create_bot&#x60; permission. __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <returns>Bot</returns>
        public Bot CreateBot(CreateBotRequest createBotRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Bot> localVarResponse = CreateBotWithHttpInfo(createBotRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a bot Create a new bot account on the system. Username is required. ##### Permissions Must have &#x60;create_bot&#x60; permission. __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <returns>ApiResponse of Bot</returns>
        public MattermostClient.Net.Client.ApiResponse<Bot> CreateBotWithHttpInfo(CreateBotRequest createBotRequest)
        {
            // verify the required parameter 'createBotRequest' is set
            if (createBotRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createBotRequest' when calling BotsApi->CreateBot");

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

            localVarRequestOptions.Data = createBotRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Bot>("/api/v4/bots", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateBot", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a bot Create a new bot account on the system. Username is required. ##### Permissions Must have &#x60;create_bot&#x60; permission. __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Bot</returns>
        public async System.Threading.Tasks.Task<Bot> CreateBotAsync(CreateBotRequest createBotRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Bot> localVarResponse = await CreateBotWithHttpInfoAsync(createBotRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a bot Create a new bot account on the system. Username is required. ##### Permissions Must have &#x60;create_bot&#x60; permission. __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Bot)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Bot>> CreateBotWithHttpInfoAsync(CreateBotRequest createBotRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'createBotRequest' is set
            if (createBotRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createBotRequest' when calling BotsApi->CreateBot");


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

            localVarRequestOptions.Data = createBotRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Bot>("/api/v4/bots", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateBot", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete bot&#39;s LHS icon image Delete bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns>StatusOK</returns>
        public StatusOK DeleteBotIconImage(string botUserId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = DeleteBotIconImageWithHttpInfo(botUserId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete bot&#39;s LHS icon image Delete bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> DeleteBotIconImageWithHttpInfo(string botUserId)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->DeleteBotIconImage");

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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/bots/{bot_user_id}/icon", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteBotIconImage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete bot&#39;s LHS icon image Delete bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> DeleteBotIconImageAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await DeleteBotIconImageWithHttpInfoAsync(botUserId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete bot&#39;s LHS icon image Delete bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> DeleteBotIconImageWithHttpInfoAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->DeleteBotIconImage");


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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/bots/{bot_user_id}/icon", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteBotIconImage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Disable a bot Disable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns>Bot</returns>
        public Bot DisableBot(string botUserId)
        {
            MattermostClient.Net.Client.ApiResponse<Bot> localVarResponse = DisableBotWithHttpInfo(botUserId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Disable a bot Disable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns>ApiResponse of Bot</returns>
        public MattermostClient.Net.Client.ApiResponse<Bot> DisableBotWithHttpInfo(string botUserId)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->DisableBot");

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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Bot>("/api/v4/bots/{bot_user_id}/disable", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DisableBot", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Disable a bot Disable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Bot</returns>
        public async System.Threading.Tasks.Task<Bot> DisableBotAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Bot> localVarResponse = await DisableBotWithHttpInfoAsync(botUserId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Disable a bot Disable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Bot)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Bot>> DisableBotWithHttpInfoAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->DisableBot");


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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Bot>("/api/v4/bots/{bot_user_id}/disable", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DisableBot", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Enable a bot Enable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns>Bot</returns>
        public Bot EnableBot(string botUserId)
        {
            MattermostClient.Net.Client.ApiResponse<Bot> localVarResponse = EnableBotWithHttpInfo(botUserId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Enable a bot Enable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns>ApiResponse of Bot</returns>
        public MattermostClient.Net.Client.ApiResponse<Bot> EnableBotWithHttpInfo(string botUserId)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->EnableBot");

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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Bot>("/api/v4/bots/{bot_user_id}/enable", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("EnableBot", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Enable a bot Enable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Bot</returns>
        public async System.Threading.Tasks.Task<Bot> EnableBotAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Bot> localVarResponse = await EnableBotWithHttpInfoAsync(botUserId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Enable a bot Enable a bot. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Bot)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Bot>> EnableBotWithHttpInfoAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->EnableBot");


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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Bot>("/api/v4/bots/{bot_user_id}/enable", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("EnableBot", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a bot Get a bot specified by its bot id. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <returns>Bot</returns>
        public Bot GetBot(string botUserId, bool? includeDeleted = default)
        {
            MattermostClient.Net.Client.ApiResponse<Bot> localVarResponse = GetBotWithHttpInfo(botUserId, includeDeleted);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a bot Get a bot specified by its bot id. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <returns>ApiResponse of Bot</returns>
        public MattermostClient.Net.Client.ApiResponse<Bot> GetBotWithHttpInfo(string botUserId, bool? includeDeleted = default)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->GetBot");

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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter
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
            var localVarResponse = this.Client.Get<Bot>("/api/v4/bots/{bot_user_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetBot", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a bot Get a bot specified by its bot id. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Bot</returns>
        public async System.Threading.Tasks.Task<Bot> GetBotAsync(string botUserId, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Bot> localVarResponse = await GetBotWithHttpInfoAsync(botUserId, includeDeleted, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a bot Get a bot specified by its bot id. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Bot)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Bot>> GetBotWithHttpInfoAsync(string botUserId, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->GetBot");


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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<Bot>("/api/v4/bots/{bot_user_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetBot", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get bot&#39;s LHS icon Get a bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must be logged in. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns></returns>
        public void GetBotIconImage(string botUserId)
        {
            GetBotIconImageWithHttpInfo(botUserId);
        }

        /// <summary>
        /// Get bot&#39;s LHS icon Get a bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must be logged in. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> GetBotIconImageWithHttpInfo(string botUserId)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->GetBotIconImage");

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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<Object>("/api/v4/bots/{bot_user_id}/icon", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetBotIconImage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get bot&#39;s LHS icon Get a bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must be logged in. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task GetBotIconImageAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default)
        {
            await GetBotIconImageWithHttpInfoAsync(botUserId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Get bot&#39;s LHS icon Get a bot&#39;s LHS icon image based on bot_user_id string parameter. ##### Permissions Must be logged in. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> GetBotIconImageWithHttpInfoAsync(string botUserId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->GetBotIconImage");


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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<Object>("/api/v4/bots/{bot_user_id}/icon", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetBotIconImage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get bots Get a page of a list of bots. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <param name="onlyOrphaned">When true, only orphaned bots will be returned. A bot is considered orphaned if its owner has been deactivated. (optional)</param>
        /// <returns>List&lt;Bot&gt;</returns>
        public List<Bot> GetBots(int? page = default, int? perPage = default, bool? includeDeleted = default, bool? onlyOrphaned = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Bot>> localVarResponse = GetBotsWithHttpInfo(page, perPage, includeDeleted, onlyOrphaned);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get bots Get a page of a list of bots. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <param name="onlyOrphaned">When true, only orphaned bots will be returned. A bot is considered orphaned if its owner has been deactivated. (optional)</param>
        /// <returns>ApiResponse of List&lt;Bot&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Bot>> GetBotsWithHttpInfo(int? page = default, int? perPage = default, bool? includeDeleted = default, bool? onlyOrphaned = default)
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
            if (includeDeleted != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_deleted", includeDeleted));
            }
            if (onlyOrphaned != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "only_orphaned", onlyOrphaned));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<Bot>>("/api/v4/bots", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetBots", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get bots Get a page of a list of bots. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <param name="onlyOrphaned">When true, only orphaned bots will be returned. A bot is considered orphaned if its owner has been deactivated. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Bot&gt;</returns>
        public async System.Threading.Tasks.Task<List<Bot>> GetBotsAsync(int? page = default, int? perPage = default, bool? includeDeleted = default, bool? onlyOrphaned = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Bot>> localVarResponse = await GetBotsWithHttpInfoAsync(page, perPage, includeDeleted, onlyOrphaned, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get bots Get a page of a list of bots. ##### Permissions Must have &#x60;read_bots&#x60; permission for bots you are managing, and &#x60;read_others_bots&#x60; permission for bots others are managing. __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="includeDeleted">If deleted bots should be returned. (optional)</param>
        /// <param name="onlyOrphaned">When true, only orphaned bots will be returned. A bot is considered orphaned if its owner has been deactivated. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Bot&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Bot>>> GetBotsWithHttpInfoAsync(int? page = default, int? perPage = default, bool? includeDeleted = default, bool? onlyOrphaned = default, System.Threading.CancellationToken cancellationToken = default)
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
            if (includeDeleted != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_deleted", includeDeleted));
            }
            if (onlyOrphaned != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "only_orphaned", onlyOrphaned));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Bot>>("/api/v4/bots", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetBots", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a bot Partially update a bot by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <returns>Bot</returns>
        public Bot PatchBot(string botUserId, CreateBotRequest createBotRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Bot> localVarResponse = PatchBotWithHttpInfo(botUserId, createBotRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a bot Partially update a bot by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <returns>ApiResponse of Bot</returns>
        public MattermostClient.Net.Client.ApiResponse<Bot> PatchBotWithHttpInfo(string botUserId, CreateBotRequest createBotRequest)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->PatchBot");

            // verify the required parameter 'createBotRequest' is set
            if (createBotRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createBotRequest' when calling BotsApi->PatchBot");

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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter
            localVarRequestOptions.Data = createBotRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Bot>("/api/v4/bots/{bot_user_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchBot", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a bot Partially update a bot by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Bot</returns>
        public async System.Threading.Tasks.Task<Bot> PatchBotAsync(string botUserId, CreateBotRequest createBotRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Bot> localVarResponse = await PatchBotWithHttpInfoAsync(botUserId, createBotRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a bot Partially update a bot by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have &#x60;manage_bots&#x60; permission.  __Minimum server version__: 5.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="createBotRequest">Bot to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Bot)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Bot>> PatchBotWithHttpInfoAsync(string botUserId, CreateBotRequest createBotRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->PatchBot");

            // verify the required parameter 'createBotRequest' is set
            if (createBotRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createBotRequest' when calling BotsApi->PatchBot");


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

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter
            localVarRequestOptions.Data = createBotRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Bot>("/api/v4/bots/{bot_user_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchBot", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set bot&#39;s LHS icon image Set a bot&#39;s LHS icon image based on bot_user_id string parameter. Icon image must be SVG format, all other formats are rejected. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="image">SVG icon image to be uploaded</param>
        /// <returns>StatusOK</returns>
        public StatusOK SetBotIconImage(string botUserId, FileParameter image)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = SetBotIconImageWithHttpInfo(botUserId, image);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set bot&#39;s LHS icon image Set a bot&#39;s LHS icon image based on bot_user_id string parameter. Icon image must be SVG format, all other formats are rejected. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="image">SVG icon image to be uploaded</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> SetBotIconImageWithHttpInfo(string botUserId, FileParameter image)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->SetBotIconImage");

            // verify the required parameter 'image' is set
            if (image == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'image' when calling BotsApi->SetBotIconImage");

            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "multipart/form-data"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter
            localVarRequestOptions.FileParameters.Add("image", image);

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/bots/{bot_user_id}/icon", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetBotIconImage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set bot&#39;s LHS icon image Set a bot&#39;s LHS icon image based on bot_user_id string parameter. Icon image must be SVG format, all other formats are rejected. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="image">SVG icon image to be uploaded</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> SetBotIconImageAsync(string botUserId, FileParameter image, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await SetBotIconImageWithHttpInfoAsync(botUserId, image, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set bot&#39;s LHS icon image Set a bot&#39;s LHS icon image based on bot_user_id string parameter. Icon image must be SVG format, all other formats are rejected. ##### Permissions Must have &#x60;manage_bots&#x60; permission. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="botUserId">Bot user ID</param>
        /// <param name="image">SVG icon image to be uploaded</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> SetBotIconImageWithHttpInfoAsync(string botUserId, FileParameter image, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'botUserId' is set
            if (botUserId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'botUserId' when calling BotsApi->SetBotIconImage");

            // verify the required parameter 'image' is set
            if (image == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'image' when calling BotsApi->SetBotIconImage");


            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "multipart/form-data"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("bot_user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(botUserId)); // path parameter
            localVarRequestOptions.FileParameters.Add("image", image);

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/bots/{bot_user_id}/icon", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetBotIconImage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
