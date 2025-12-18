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
    public interface IThreadsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Get all unread mention counts from followed threads, per-channel
        /// </summary>
        /// <remarks>
        /// Get all unread mention counts from followed threads  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <returns></returns>
        void GetThreadMentionCountsByChannel(string userId, string teamId);

        /// <summary>
        /// Get all unread mention counts from followed threads, per-channel
        /// </summary>
        /// <remarks>
        /// Get all unread mention counts from followed threads  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> GetThreadMentionCountsByChannelWithHttpInfo(string userId, string teamId);
        /// <summary>
        /// Get a thread followed by the user
        /// </summary>
        /// <remarks>
        /// Get a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <returns></returns>
        void GetUserThread(string userId, string teamId, string threadId);

        /// <summary>
        /// Get a thread followed by the user
        /// </summary>
        /// <remarks>
        /// Get a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> GetUserThreadWithHttpInfo(string userId, string teamId, string threadId);
        /// <summary>
        /// Get all threads that user is following
        /// </summary>
        /// <remarks>
        /// Get all threads that user is following  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="since">Since filters the threads based on their LastUpdateAt timestamp. (optional)</param>
        /// <param name="deleted">Deleted will specify that even deleted threads should be returned (For mobile sync). (optional, default to false)</param>
        /// <param name="extended">Extended will enrich the response with participant details. (optional, default to false)</param>
        /// <param name="page">Page specifies which part of the results to return, by per_page. (optional, default to 0)</param>
        /// <param name="perPage">The size of the returned chunk of results. (optional, default to 60)</param>
        /// <param name="totalsOnly">Setting this to true will only return the total counts. (optional, default to false)</param>
        /// <param name="threadsOnly">Setting this to true will only return threads. (optional, default to false)</param>
        /// <returns>UserThreads</returns>
        UserThreads GetUserThreads(string userId, string teamId, int? since = default, bool? deleted = default, bool? extended = default, int? page = default, int? perPage = default, bool? totalsOnly = default, bool? threadsOnly = default);

        /// <summary>
        /// Get all threads that user is following
        /// </summary>
        /// <remarks>
        /// Get all threads that user is following  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="since">Since filters the threads based on their LastUpdateAt timestamp. (optional)</param>
        /// <param name="deleted">Deleted will specify that even deleted threads should be returned (For mobile sync). (optional, default to false)</param>
        /// <param name="extended">Extended will enrich the response with participant details. (optional, default to false)</param>
        /// <param name="page">Page specifies which part of the results to return, by per_page. (optional, default to 0)</param>
        /// <param name="perPage">The size of the returned chunk of results. (optional, default to 60)</param>
        /// <param name="totalsOnly">Setting this to true will only return the total counts. (optional, default to false)</param>
        /// <param name="threadsOnly">Setting this to true will only return threads. (optional, default to false)</param>
        /// <returns>ApiResponse of UserThreads</returns>
        ApiResponse<UserThreads> GetUserThreadsWithHttpInfo(string userId, string teamId, int? since = default, bool? deleted = default, bool? extended = default, int? page = default, int? perPage = default, bool? totalsOnly = default, bool? threadsOnly = default);
        /// <summary>
        /// Mark a thread that user is following as unread based on a post id
        /// </summary>
        /// <remarks>
        /// Mark a thread that user is following as unread  __Minimum server version__: 6.7  ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the thread is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team.  Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the thread for himself. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="postId">The ID of a post belonging to the thread to mark as unread.</param>
        /// <returns></returns>
        void SetThreadUnreadByPostId(string userId, string teamId, string threadId, string postId);

        /// <summary>
        /// Mark a thread that user is following as unread based on a post id
        /// </summary>
        /// <remarks>
        /// Mark a thread that user is following as unread  __Minimum server version__: 6.7  ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the thread is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team.  Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the thread for himself. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="postId">The ID of a post belonging to the thread to mark as unread.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> SetThreadUnreadByPostIdWithHttpInfo(string userId, string teamId, string threadId, string postId);
        /// <summary>
        /// Start following a thread
        /// </summary>
        /// <remarks>
        /// Start following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <returns></returns>
        void StartFollowingThread(string userId, string teamId, string threadId);

        /// <summary>
        /// Start following a thread
        /// </summary>
        /// <remarks>
        /// Start following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> StartFollowingThreadWithHttpInfo(string userId, string teamId, string threadId);
        /// <summary>
        /// Stop following a thread
        /// </summary>
        /// <remarks>
        /// Stop following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <returns></returns>
        void StopFollowingThread(string userId, string teamId, string threadId);

        /// <summary>
        /// Stop following a thread
        /// </summary>
        /// <remarks>
        /// Stop following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> StopFollowingThreadWithHttpInfo(string userId, string teamId, string threadId);
        /// <summary>
        /// Mark a thread that user is following read state to the timestamp
        /// </summary>
        /// <remarks>
        /// Mark a thread that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="timestamp">The timestamp to which the thread&#39;s \&quot;last read\&quot; state will be reset.</param>
        /// <returns></returns>
        void UpdateThreadReadForUser(string userId, string teamId, string threadId, string timestamp);

        /// <summary>
        /// Mark a thread that user is following read state to the timestamp
        /// </summary>
        /// <remarks>
        /// Mark a thread that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="timestamp">The timestamp to which the thread&#39;s \&quot;last read\&quot; state will be reset.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> UpdateThreadReadForUserWithHttpInfo(string userId, string teamId, string threadId, string timestamp);
        /// <summary>
        /// Mark all threads that user is following as read
        /// </summary>
        /// <remarks>
        /// Mark all threads that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <returns></returns>
        void UpdateThreadsReadForUser(string userId, string teamId);

        /// <summary>
        /// Mark all threads that user is following as read
        /// </summary>
        /// <remarks>
        /// Mark all threads that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> UpdateThreadsReadForUserWithHttpInfo(string userId, string teamId);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IThreadsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Get all unread mention counts from followed threads, per-channel
        /// </summary>
        /// <remarks>
        /// Get all unread mention counts from followed threads  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task GetThreadMentionCountsByChannelAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get all unread mention counts from followed threads, per-channel
        /// </summary>
        /// <remarks>
        /// Get all unread mention counts from followed threads  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> GetThreadMentionCountsByChannelWithHttpInfoAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a thread followed by the user
        /// </summary>
        /// <remarks>
        /// Get a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task GetUserThreadAsync(string userId, string teamId, string threadId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a thread followed by the user
        /// </summary>
        /// <remarks>
        /// Get a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> GetUserThreadWithHttpInfoAsync(string userId, string teamId, string threadId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get all threads that user is following
        /// </summary>
        /// <remarks>
        /// Get all threads that user is following  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="since">Since filters the threads based on their LastUpdateAt timestamp. (optional)</param>
        /// <param name="deleted">Deleted will specify that even deleted threads should be returned (For mobile sync). (optional, default to false)</param>
        /// <param name="extended">Extended will enrich the response with participant details. (optional, default to false)</param>
        /// <param name="page">Page specifies which part of the results to return, by per_page. (optional, default to 0)</param>
        /// <param name="perPage">The size of the returned chunk of results. (optional, default to 60)</param>
        /// <param name="totalsOnly">Setting this to true will only return the total counts. (optional, default to false)</param>
        /// <param name="threadsOnly">Setting this to true will only return threads. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserThreads</returns>
        System.Threading.Tasks.Task<UserThreads> GetUserThreadsAsync(string userId, string teamId, int? since = default, bool? deleted = default, bool? extended = default, int? page = default, int? perPage = default, bool? totalsOnly = default, bool? threadsOnly = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get all threads that user is following
        /// </summary>
        /// <remarks>
        /// Get all threads that user is following  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="since">Since filters the threads based on their LastUpdateAt timestamp. (optional)</param>
        /// <param name="deleted">Deleted will specify that even deleted threads should be returned (For mobile sync). (optional, default to false)</param>
        /// <param name="extended">Extended will enrich the response with participant details. (optional, default to false)</param>
        /// <param name="page">Page specifies which part of the results to return, by per_page. (optional, default to 0)</param>
        /// <param name="perPage">The size of the returned chunk of results. (optional, default to 60)</param>
        /// <param name="totalsOnly">Setting this to true will only return the total counts. (optional, default to false)</param>
        /// <param name="threadsOnly">Setting this to true will only return threads. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserThreads)</returns>
        System.Threading.Tasks.Task<ApiResponse<UserThreads>> GetUserThreadsWithHttpInfoAsync(string userId, string teamId, int? since = default, bool? deleted = default, bool? extended = default, int? page = default, int? perPage = default, bool? totalsOnly = default, bool? threadsOnly = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Mark a thread that user is following as unread based on a post id
        /// </summary>
        /// <remarks>
        /// Mark a thread that user is following as unread  __Minimum server version__: 6.7  ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the thread is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team.  Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the thread for himself. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="postId">The ID of a post belonging to the thread to mark as unread.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task SetThreadUnreadByPostIdAsync(string userId, string teamId, string threadId, string postId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Mark a thread that user is following as unread based on a post id
        /// </summary>
        /// <remarks>
        /// Mark a thread that user is following as unread  __Minimum server version__: 6.7  ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the thread is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team.  Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the thread for himself. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="postId">The ID of a post belonging to the thread to mark as unread.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> SetThreadUnreadByPostIdWithHttpInfoAsync(string userId, string teamId, string threadId, string postId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Start following a thread
        /// </summary>
        /// <remarks>
        /// Start following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task StartFollowingThreadAsync(string userId, string teamId, string threadId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Start following a thread
        /// </summary>
        /// <remarks>
        /// Start following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> StartFollowingThreadWithHttpInfoAsync(string userId, string teamId, string threadId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stop following a thread
        /// </summary>
        /// <remarks>
        /// Stop following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task StopFollowingThreadAsync(string userId, string teamId, string threadId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Stop following a thread
        /// </summary>
        /// <remarks>
        /// Stop following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> StopFollowingThreadWithHttpInfoAsync(string userId, string teamId, string threadId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Mark a thread that user is following read state to the timestamp
        /// </summary>
        /// <remarks>
        /// Mark a thread that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="timestamp">The timestamp to which the thread&#39;s \&quot;last read\&quot; state will be reset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task UpdateThreadReadForUserAsync(string userId, string teamId, string threadId, string timestamp, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Mark a thread that user is following read state to the timestamp
        /// </summary>
        /// <remarks>
        /// Mark a thread that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="timestamp">The timestamp to which the thread&#39;s \&quot;last read\&quot; state will be reset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> UpdateThreadReadForUserWithHttpInfoAsync(string userId, string teamId, string threadId, string timestamp, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Mark all threads that user is following as read
        /// </summary>
        /// <remarks>
        /// Mark all threads that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task UpdateThreadsReadForUserAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Mark all threads that user is following as read
        /// </summary>
        /// <remarks>
        /// Mark all threads that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> UpdateThreadsReadForUserWithHttpInfoAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IThreadsApi : IThreadsApiSync, IThreadsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class ThreadsApi : IDisposable, IThreadsApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public ThreadsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public ThreadsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="ThreadsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public ThreadsApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="ThreadsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public ThreadsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsApi"/> class.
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
        public ThreadsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ThreadsApi"/> class using Configuration object.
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
        public ThreadsApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ThreadsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public ThreadsApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Get all unread mention counts from followed threads, per-channel Get all unread mention counts from followed threads  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <returns></returns>
        public void GetThreadMentionCountsByChannel(string userId, string teamId)
        {
            GetThreadMentionCountsByChannelWithHttpInfo(userId, teamId);
        }

        /// <summary>
        /// Get all unread mention counts from followed threads, per-channel Get all unread mention counts from followed threads  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> GetThreadMentionCountsByChannelWithHttpInfo(string userId, string teamId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->GetThreadMentionCountsByChannel");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->GetThreadMentionCountsByChannel");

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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<Object>("/api/v4/users/{user_id}/teams/{team_id}/threads/mention_counts", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetThreadMentionCountsByChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get all unread mention counts from followed threads, per-channel Get all unread mention counts from followed threads  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task GetThreadMentionCountsByChannelAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            await GetThreadMentionCountsByChannelWithHttpInfoAsync(userId, teamId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Get all unread mention counts from followed threads, per-channel Get all unread mention counts from followed threads  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> GetThreadMentionCountsByChannelWithHttpInfoAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->GetThreadMentionCountsByChannel");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->GetThreadMentionCountsByChannel");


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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<Object>("/api/v4/users/{user_id}/teams/{team_id}/threads/mention_counts", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetThreadMentionCountsByChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a thread followed by the user Get a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <returns></returns>
        public void GetUserThread(string userId, string teamId, string threadId)
        {
            GetUserThreadWithHttpInfo(userId, teamId, threadId);
        }

        /// <summary>
        /// Get a thread followed by the user Get a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> GetUserThreadWithHttpInfo(string userId, string teamId, string threadId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->GetUserThread");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->GetUserThread");

            // verify the required parameter 'threadId' is set
            if (threadId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'threadId' when calling ThreadsApi->GetUserThread");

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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.PathParameters.Add("thread_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(threadId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<Object>("/api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserThread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a thread followed by the user Get a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task GetUserThreadAsync(string userId, string teamId, string threadId, System.Threading.CancellationToken cancellationToken = default)
        {
            await GetUserThreadWithHttpInfoAsync(userId, teamId, threadId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Get a thread followed by the user Get a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> GetUserThreadWithHttpInfoAsync(string userId, string teamId, string threadId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->GetUserThread");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->GetUserThread");

            // verify the required parameter 'threadId' is set
            if (threadId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'threadId' when calling ThreadsApi->GetUserThread");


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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.PathParameters.Add("thread_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(threadId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<Object>("/api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserThread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get all threads that user is following Get all threads that user is following  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="since">Since filters the threads based on their LastUpdateAt timestamp. (optional)</param>
        /// <param name="deleted">Deleted will specify that even deleted threads should be returned (For mobile sync). (optional, default to false)</param>
        /// <param name="extended">Extended will enrich the response with participant details. (optional, default to false)</param>
        /// <param name="page">Page specifies which part of the results to return, by per_page. (optional, default to 0)</param>
        /// <param name="perPage">The size of the returned chunk of results. (optional, default to 60)</param>
        /// <param name="totalsOnly">Setting this to true will only return the total counts. (optional, default to false)</param>
        /// <param name="threadsOnly">Setting this to true will only return threads. (optional, default to false)</param>
        /// <returns>UserThreads</returns>
        public UserThreads GetUserThreads(string userId, string teamId, int? since = default, bool? deleted = default, bool? extended = default, int? page = default, int? perPage = default, bool? totalsOnly = default, bool? threadsOnly = default)
        {
            MattermostClient.Net.Client.ApiResponse<UserThreads> localVarResponse = GetUserThreadsWithHttpInfo(userId, teamId, since, deleted, extended, page, perPage, totalsOnly, threadsOnly);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get all threads that user is following Get all threads that user is following  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="since">Since filters the threads based on their LastUpdateAt timestamp. (optional)</param>
        /// <param name="deleted">Deleted will specify that even deleted threads should be returned (For mobile sync). (optional, default to false)</param>
        /// <param name="extended">Extended will enrich the response with participant details. (optional, default to false)</param>
        /// <param name="page">Page specifies which part of the results to return, by per_page. (optional, default to 0)</param>
        /// <param name="perPage">The size of the returned chunk of results. (optional, default to 60)</param>
        /// <param name="totalsOnly">Setting this to true will only return the total counts. (optional, default to false)</param>
        /// <param name="threadsOnly">Setting this to true will only return threads. (optional, default to false)</param>
        /// <returns>ApiResponse of UserThreads</returns>
        public MattermostClient.Net.Client.ApiResponse<UserThreads> GetUserThreadsWithHttpInfo(string userId, string teamId, int? since = default, bool? deleted = default, bool? extended = default, int? page = default, int? perPage = default, bool? totalsOnly = default, bool? threadsOnly = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->GetUserThreads");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->GetUserThreads");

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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            if (since != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "since", since));
            }
            if (deleted != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "deleted", deleted));
            }
            if (extended != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "extended", extended));
            }
            if (page != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "page", page));
            }
            if (perPage != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "per_page", perPage));
            }
            if (totalsOnly != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "totalsOnly", totalsOnly));
            }
            if (threadsOnly != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "threadsOnly", threadsOnly));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<UserThreads>("/api/v4/users/{user_id}/teams/{team_id}/threads", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserThreads", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get all threads that user is following Get all threads that user is following  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="since">Since filters the threads based on their LastUpdateAt timestamp. (optional)</param>
        /// <param name="deleted">Deleted will specify that even deleted threads should be returned (For mobile sync). (optional, default to false)</param>
        /// <param name="extended">Extended will enrich the response with participant details. (optional, default to false)</param>
        /// <param name="page">Page specifies which part of the results to return, by per_page. (optional, default to 0)</param>
        /// <param name="perPage">The size of the returned chunk of results. (optional, default to 60)</param>
        /// <param name="totalsOnly">Setting this to true will only return the total counts. (optional, default to false)</param>
        /// <param name="threadsOnly">Setting this to true will only return threads. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UserThreads</returns>
        public async System.Threading.Tasks.Task<UserThreads> GetUserThreadsAsync(string userId, string teamId, int? since = default, bool? deleted = default, bool? extended = default, int? page = default, int? perPage = default, bool? totalsOnly = default, bool? threadsOnly = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<UserThreads> localVarResponse = await GetUserThreadsWithHttpInfoAsync(userId, teamId, since, deleted, extended, page, perPage, totalsOnly, threadsOnly, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get all threads that user is following Get all threads that user is following  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="since">Since filters the threads based on their LastUpdateAt timestamp. (optional)</param>
        /// <param name="deleted">Deleted will specify that even deleted threads should be returned (For mobile sync). (optional, default to false)</param>
        /// <param name="extended">Extended will enrich the response with participant details. (optional, default to false)</param>
        /// <param name="page">Page specifies which part of the results to return, by per_page. (optional, default to 0)</param>
        /// <param name="perPage">The size of the returned chunk of results. (optional, default to 60)</param>
        /// <param name="totalsOnly">Setting this to true will only return the total counts. (optional, default to false)</param>
        /// <param name="threadsOnly">Setting this to true will only return threads. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UserThreads)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<UserThreads>> GetUserThreadsWithHttpInfoAsync(string userId, string teamId, int? since = default, bool? deleted = default, bool? extended = default, int? page = default, int? perPage = default, bool? totalsOnly = default, bool? threadsOnly = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->GetUserThreads");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->GetUserThreads");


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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            if (since != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "since", since));
            }
            if (deleted != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "deleted", deleted));
            }
            if (extended != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "extended", extended));
            }
            if (page != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "page", page));
            }
            if (perPage != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "per_page", perPage));
            }
            if (totalsOnly != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "totalsOnly", totalsOnly));
            }
            if (threadsOnly != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "threadsOnly", threadsOnly));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<UserThreads>("/api/v4/users/{user_id}/teams/{team_id}/threads", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserThreads", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Mark a thread that user is following as unread based on a post id Mark a thread that user is following as unread  __Minimum server version__: 6.7  ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the thread is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team.  Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the thread for himself. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="postId">The ID of a post belonging to the thread to mark as unread.</param>
        /// <returns></returns>
        public void SetThreadUnreadByPostId(string userId, string teamId, string threadId, string postId)
        {
            SetThreadUnreadByPostIdWithHttpInfo(userId, teamId, threadId, postId);
        }

        /// <summary>
        /// Mark a thread that user is following as unread based on a post id Mark a thread that user is following as unread  __Minimum server version__: 6.7  ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the thread is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team.  Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the thread for himself. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="postId">The ID of a post belonging to the thread to mark as unread.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> SetThreadUnreadByPostIdWithHttpInfo(string userId, string teamId, string threadId, string postId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->SetThreadUnreadByPostId");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->SetThreadUnreadByPostId");

            // verify the required parameter 'threadId' is set
            if (threadId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'threadId' when calling ThreadsApi->SetThreadUnreadByPostId");

            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling ThreadsApi->SetThreadUnreadByPostId");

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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.PathParameters.Add("thread_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(threadId)); // path parameter
            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/set_unread/{post_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetThreadUnreadByPostId", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Mark a thread that user is following as unread based on a post id Mark a thread that user is following as unread  __Minimum server version__: 6.7  ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the thread is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team.  Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the thread for himself. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="postId">The ID of a post belonging to the thread to mark as unread.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task SetThreadUnreadByPostIdAsync(string userId, string teamId, string threadId, string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            await SetThreadUnreadByPostIdWithHttpInfoAsync(userId, teamId, threadId, postId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Mark a thread that user is following as unread based on a post id Mark a thread that user is following as unread  __Minimum server version__: 6.7  ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the thread is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team.  Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the thread for himself. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="postId">The ID of a post belonging to the thread to mark as unread.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> SetThreadUnreadByPostIdWithHttpInfoAsync(string userId, string teamId, string threadId, string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->SetThreadUnreadByPostId");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->SetThreadUnreadByPostId");

            // verify the required parameter 'threadId' is set
            if (threadId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'threadId' when calling ThreadsApi->SetThreadUnreadByPostId");

            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling ThreadsApi->SetThreadUnreadByPostId");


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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.PathParameters.Add("thread_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(threadId)); // path parameter
            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/set_unread/{post_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetThreadUnreadByPostId", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Start following a thread Start following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <returns></returns>
        public void StartFollowingThread(string userId, string teamId, string threadId)
        {
            StartFollowingThreadWithHttpInfo(userId, teamId, threadId);
        }

        /// <summary>
        /// Start following a thread Start following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> StartFollowingThreadWithHttpInfo(string userId, string teamId, string threadId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->StartFollowingThread");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->StartFollowingThread");

            // verify the required parameter 'threadId' is set
            if (threadId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'threadId' when calling ThreadsApi->StartFollowingThread");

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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.PathParameters.Add("thread_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(threadId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Object>("/api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/following", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("StartFollowingThread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Start following a thread Start following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task StartFollowingThreadAsync(string userId, string teamId, string threadId, System.Threading.CancellationToken cancellationToken = default)
        {
            await StartFollowingThreadWithHttpInfoAsync(userId, teamId, threadId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Start following a thread Start following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to follow</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> StartFollowingThreadWithHttpInfoAsync(string userId, string teamId, string threadId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->StartFollowingThread");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->StartFollowingThread");

            // verify the required parameter 'threadId' is set
            if (threadId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'threadId' when calling ThreadsApi->StartFollowingThread");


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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.PathParameters.Add("thread_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(threadId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/following", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("StartFollowingThread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Stop following a thread Stop following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <returns></returns>
        public void StopFollowingThread(string userId, string teamId, string threadId)
        {
            StopFollowingThreadWithHttpInfo(userId, teamId, threadId);
        }

        /// <summary>
        /// Stop following a thread Stop following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> StopFollowingThreadWithHttpInfo(string userId, string teamId, string threadId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->StopFollowingThread");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->StopFollowingThread");

            // verify the required parameter 'threadId' is set
            if (threadId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'threadId' when calling ThreadsApi->StopFollowingThread");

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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.PathParameters.Add("thread_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(threadId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<Object>("/api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/following", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("StopFollowingThread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Stop following a thread Stop following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task StopFollowingThreadAsync(string userId, string teamId, string threadId, System.Threading.CancellationToken cancellationToken = default)
        {
            await StopFollowingThreadWithHttpInfoAsync(userId, teamId, threadId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Stop following a thread Stop following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> StopFollowingThreadWithHttpInfoAsync(string userId, string teamId, string threadId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->StopFollowingThread");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->StopFollowingThread");

            // verify the required parameter 'threadId' is set
            if (threadId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'threadId' when calling ThreadsApi->StopFollowingThread");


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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.PathParameters.Add("thread_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(threadId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<Object>("/api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/following", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("StopFollowingThread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Mark a thread that user is following read state to the timestamp Mark a thread that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="timestamp">The timestamp to which the thread&#39;s \&quot;last read\&quot; state will be reset.</param>
        /// <returns></returns>
        public void UpdateThreadReadForUser(string userId, string teamId, string threadId, string timestamp)
        {
            UpdateThreadReadForUserWithHttpInfo(userId, teamId, threadId, timestamp);
        }

        /// <summary>
        /// Mark a thread that user is following read state to the timestamp Mark a thread that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="timestamp">The timestamp to which the thread&#39;s \&quot;last read\&quot; state will be reset.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> UpdateThreadReadForUserWithHttpInfo(string userId, string teamId, string threadId, string timestamp)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->UpdateThreadReadForUser");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->UpdateThreadReadForUser");

            // verify the required parameter 'threadId' is set
            if (threadId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'threadId' when calling ThreadsApi->UpdateThreadReadForUser");

            // verify the required parameter 'timestamp' is set
            if (timestamp == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'timestamp' when calling ThreadsApi->UpdateThreadReadForUser");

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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.PathParameters.Add("thread_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(threadId)); // path parameter
            localVarRequestOptions.PathParameters.Add("timestamp", MattermostClient.Net.Client.ClientUtils.ParameterToString(timestamp)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Object>("/api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/read/{timestamp}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateThreadReadForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Mark a thread that user is following read state to the timestamp Mark a thread that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="timestamp">The timestamp to which the thread&#39;s \&quot;last read\&quot; state will be reset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task UpdateThreadReadForUserAsync(string userId, string teamId, string threadId, string timestamp, System.Threading.CancellationToken cancellationToken = default)
        {
            await UpdateThreadReadForUserWithHttpInfoAsync(userId, teamId, threadId, timestamp, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Mark a thread that user is following read state to the timestamp Mark a thread that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="threadId">The ID of the thread to update</param>
        /// <param name="timestamp">The timestamp to which the thread&#39;s \&quot;last read\&quot; state will be reset.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> UpdateThreadReadForUserWithHttpInfoAsync(string userId, string teamId, string threadId, string timestamp, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->UpdateThreadReadForUser");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->UpdateThreadReadForUser");

            // verify the required parameter 'threadId' is set
            if (threadId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'threadId' when calling ThreadsApi->UpdateThreadReadForUser");

            // verify the required parameter 'timestamp' is set
            if (timestamp == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'timestamp' when calling ThreadsApi->UpdateThreadReadForUser");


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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.PathParameters.Add("thread_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(threadId)); // path parameter
            localVarRequestOptions.PathParameters.Add("timestamp", MattermostClient.Net.Client.ClientUtils.ParameterToString(timestamp)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/read/{timestamp}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateThreadReadForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Mark all threads that user is following as read Mark all threads that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <returns></returns>
        public void UpdateThreadsReadForUser(string userId, string teamId)
        {
            UpdateThreadsReadForUserWithHttpInfo(userId, teamId);
        }

        /// <summary>
        /// Mark all threads that user is following as read Mark all threads that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> UpdateThreadsReadForUserWithHttpInfo(string userId, string teamId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->UpdateThreadsReadForUser");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->UpdateThreadsReadForUser");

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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Object>("/api/v4/users/{user_id}/teams/{team_id}/threads/read", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateThreadsReadForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Mark all threads that user is following as read Mark all threads that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task UpdateThreadsReadForUserAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            await UpdateThreadsReadForUserWithHttpInfoAsync(userId, teamId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Mark all threads that user is following as read Mark all threads that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="teamId">The ID of the team in which the thread is.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> UpdateThreadsReadForUserWithHttpInfoAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ThreadsApi->UpdateThreadsReadForUser");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ThreadsApi->UpdateThreadsReadForUser");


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
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/api/v4/users/{user_id}/teams/{team_id}/threads/read", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateThreadsReadForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
