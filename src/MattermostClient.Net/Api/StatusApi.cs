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
    public interface IStatusApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Get user status
        /// </summary>
        /// <remarks>
        /// Get user status by id from the server. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <returns>Status</returns>
        Status GetUserStatus(string userId);

        /// <summary>
        /// Get user status
        /// </summary>
        /// <remarks>
        /// Get user status by id from the server. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <returns>ApiResponse of Status</returns>
        ApiResponse<Status> GetUserStatusWithHttpInfo(string userId);
        /// <summary>
        /// Get user statuses by id
        /// </summary>
        /// <remarks>
        /// Get a list of user statuses by id from the server. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of user ids to fetch</param>
        /// <returns>List&lt;Status&gt;</returns>
        List<Status> GetUsersStatusesByIds(List<string> requestBody);

        /// <summary>
        /// Get user statuses by id
        /// </summary>
        /// <remarks>
        /// Get a list of user statuses by id from the server. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of user ids to fetch</param>
        /// <returns>ApiResponse of List&lt;Status&gt;</returns>
        ApiResponse<List<Status>> GetUsersStatusesByIdsWithHttpInfo(List<string> requestBody);
        /// <summary>
        /// Delete user&#39;s recent custom status
        /// </summary>
        /// <remarks>
        /// Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <returns></returns>
        void PostUserRecentCustomStatusDelete(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest);

        /// <summary>
        /// Delete user&#39;s recent custom status
        /// </summary>
        /// <remarks>
        /// Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> PostUserRecentCustomStatusDeleteWithHttpInfo(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest);
        /// <summary>
        /// Delete user&#39;s recent custom status
        /// </summary>
        /// <remarks>
        /// Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <returns></returns>
        void RemoveRecentCustomStatus(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest);

        /// <summary>
        /// Delete user&#39;s recent custom status
        /// </summary>
        /// <remarks>
        /// Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> RemoveRecentCustomStatusWithHttpInfo(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest);
        /// <summary>
        /// Unsets user custom status
        /// </summary>
        /// <remarks>
        /// Unsets a user&#39;s custom status by updating the user&#39;s props and updates the user ##### Permissions Must be logged in as the user whose custom status is being removed. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <returns></returns>
        void UnsetUserCustomStatus(string userId);

        /// <summary>
        /// Unsets user custom status
        /// </summary>
        /// <remarks>
        /// Unsets a user&#39;s custom status by updating the user&#39;s props and updates the user ##### Permissions Must be logged in as the user whose custom status is being removed. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> UnsetUserCustomStatusWithHttpInfo(string userId);
        /// <summary>
        /// Update user custom status
        /// </summary>
        /// <remarks>
        /// Updates a user&#39;s custom status by setting the value in the user&#39;s props and updates the user. Also save the given custom status to the recent custom statuses in the user&#39;s props ##### Permissions Must be logged in as the user whose custom status is being updated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserCustomStatusRequest">Custom status object that is to be updated</param>
        /// <returns></returns>
        void UpdateUserCustomStatus(string userId, UpdateUserCustomStatusRequest updateUserCustomStatusRequest);

        /// <summary>
        /// Update user custom status
        /// </summary>
        /// <remarks>
        /// Updates a user&#39;s custom status by setting the value in the user&#39;s props and updates the user. Also save the given custom status to the recent custom statuses in the user&#39;s props ##### Permissions Must be logged in as the user whose custom status is being updated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserCustomStatusRequest">Custom status object that is to be updated</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> UpdateUserCustomStatusWithHttpInfo(string userId, UpdateUserCustomStatusRequest updateUserCustomStatusRequest);
        /// <summary>
        /// Update user status
        /// </summary>
        /// <remarks>
        /// Manually set a user&#39;s status. When setting a user&#39;s status, the status will remain that value until set \&quot;online\&quot; again, which will return the status to being automatically updated based on user activity. ##### Permissions Must have &#x60;edit_other_users&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserStatusRequest">Status object that is to be updated</param>
        /// <returns>Status</returns>
        Status UpdateUserStatus(string userId, UpdateUserStatusRequest updateUserStatusRequest);

        /// <summary>
        /// Update user status
        /// </summary>
        /// <remarks>
        /// Manually set a user&#39;s status. When setting a user&#39;s status, the status will remain that value until set \&quot;online\&quot; again, which will return the status to being automatically updated based on user activity. ##### Permissions Must have &#x60;edit_other_users&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserStatusRequest">Status object that is to be updated</param>
        /// <returns>ApiResponse of Status</returns>
        ApiResponse<Status> UpdateUserStatusWithHttpInfo(string userId, UpdateUserStatusRequest updateUserStatusRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IStatusApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Get user status
        /// </summary>
        /// <remarks>
        /// Get user status by id from the server. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Status</returns>
        System.Threading.Tasks.Task<Status> GetUserStatusAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get user status
        /// </summary>
        /// <remarks>
        /// Get user status by id from the server. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Status)</returns>
        System.Threading.Tasks.Task<ApiResponse<Status>> GetUserStatusWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get user statuses by id
        /// </summary>
        /// <remarks>
        /// Get a list of user statuses by id from the server. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of user ids to fetch</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Status&gt;</returns>
        System.Threading.Tasks.Task<List<Status>> GetUsersStatusesByIdsAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get user statuses by id
        /// </summary>
        /// <remarks>
        /// Get a list of user statuses by id from the server. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of user ids to fetch</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Status&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Status>>> GetUsersStatusesByIdsWithHttpInfoAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete user&#39;s recent custom status
        /// </summary>
        /// <remarks>
        /// Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task PostUserRecentCustomStatusDeleteAsync(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete user&#39;s recent custom status
        /// </summary>
        /// <remarks>
        /// Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> PostUserRecentCustomStatusDeleteWithHttpInfoAsync(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete user&#39;s recent custom status
        /// </summary>
        /// <remarks>
        /// Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task RemoveRecentCustomStatusAsync(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete user&#39;s recent custom status
        /// </summary>
        /// <remarks>
        /// Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> RemoveRecentCustomStatusWithHttpInfoAsync(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Unsets user custom status
        /// </summary>
        /// <remarks>
        /// Unsets a user&#39;s custom status by updating the user&#39;s props and updates the user ##### Permissions Must be logged in as the user whose custom status is being removed. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task UnsetUserCustomStatusAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Unsets user custom status
        /// </summary>
        /// <remarks>
        /// Unsets a user&#39;s custom status by updating the user&#39;s props and updates the user ##### Permissions Must be logged in as the user whose custom status is being removed. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> UnsetUserCustomStatusWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update user custom status
        /// </summary>
        /// <remarks>
        /// Updates a user&#39;s custom status by setting the value in the user&#39;s props and updates the user. Also save the given custom status to the recent custom statuses in the user&#39;s props ##### Permissions Must be logged in as the user whose custom status is being updated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserCustomStatusRequest">Custom status object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task UpdateUserCustomStatusAsync(string userId, UpdateUserCustomStatusRequest updateUserCustomStatusRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update user custom status
        /// </summary>
        /// <remarks>
        /// Updates a user&#39;s custom status by setting the value in the user&#39;s props and updates the user. Also save the given custom status to the recent custom statuses in the user&#39;s props ##### Permissions Must be logged in as the user whose custom status is being updated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserCustomStatusRequest">Custom status object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> UpdateUserCustomStatusWithHttpInfoAsync(string userId, UpdateUserCustomStatusRequest updateUserCustomStatusRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update user status
        /// </summary>
        /// <remarks>
        /// Manually set a user&#39;s status. When setting a user&#39;s status, the status will remain that value until set \&quot;online\&quot; again, which will return the status to being automatically updated based on user activity. ##### Permissions Must have &#x60;edit_other_users&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserStatusRequest">Status object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Status</returns>
        System.Threading.Tasks.Task<Status> UpdateUserStatusAsync(string userId, UpdateUserStatusRequest updateUserStatusRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update user status
        /// </summary>
        /// <remarks>
        /// Manually set a user&#39;s status. When setting a user&#39;s status, the status will remain that value until set \&quot;online\&quot; again, which will return the status to being automatically updated based on user activity. ##### Permissions Must have &#x60;edit_other_users&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserStatusRequest">Status object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Status)</returns>
        System.Threading.Tasks.Task<ApiResponse<Status>> UpdateUserStatusWithHttpInfoAsync(string userId, UpdateUserStatusRequest updateUserStatusRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IStatusApi : IStatusApiSync, IStatusApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class StatusApi : IDisposable, IStatusApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="StatusApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public StatusApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StatusApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public StatusApi(string basePath)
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
        /// Initializes a new instance of the <see cref="StatusApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public StatusApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="StatusApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public StatusApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StatusApi"/> class.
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
        public StatusApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="StatusApi"/> class using Configuration object.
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
        public StatusApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="StatusApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public StatusApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Get user status Get user status by id from the server. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <returns>Status</returns>
        public Status GetUserStatus(string userId)
        {
            MattermostClient.Net.Client.ApiResponse<Status> localVarResponse = GetUserStatusWithHttpInfo(userId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get user status Get user status by id from the server. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <returns>ApiResponse of Status</returns>
        public MattermostClient.Net.Client.ApiResponse<Status> GetUserStatusWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling StatusApi->GetUserStatus");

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
            var localVarResponse = this.Client.Get<Status>("/api/v4/users/{user_id}/status", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserStatus", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get user status Get user status by id from the server. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Status</returns>
        public async System.Threading.Tasks.Task<Status> GetUserStatusAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Status> localVarResponse = await GetUserStatusWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get user status Get user status by id from the server. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Status)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Status>> GetUserStatusWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling StatusApi->GetUserStatus");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<Status>("/api/v4/users/{user_id}/status", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserStatus", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get user statuses by id Get a list of user statuses by id from the server. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of user ids to fetch</param>
        /// <returns>List&lt;Status&gt;</returns>
        public List<Status> GetUsersStatusesByIds(List<string> requestBody)
        {
            MattermostClient.Net.Client.ApiResponse<List<Status>> localVarResponse = GetUsersStatusesByIdsWithHttpInfo(requestBody);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get user statuses by id Get a list of user statuses by id from the server. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of user ids to fetch</param>
        /// <returns>ApiResponse of List&lt;Status&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Status>> GetUsersStatusesByIdsWithHttpInfo(List<string> requestBody)
        {
            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling StatusApi->GetUsersStatusesByIds");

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

            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Status>>("/api/v4/users/status/ids", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUsersStatusesByIds", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get user statuses by id Get a list of user statuses by id from the server. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of user ids to fetch</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Status&gt;</returns>
        public async System.Threading.Tasks.Task<List<Status>> GetUsersStatusesByIdsAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Status>> localVarResponse = await GetUsersStatusesByIdsWithHttpInfoAsync(requestBody, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get user statuses by id Get a list of user statuses by id from the server. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of user ids to fetch</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Status&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Status>>> GetUsersStatusesByIdsWithHttpInfoAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling StatusApi->GetUsersStatusesByIds");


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

            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Status>>("/api/v4/users/status/ids", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUsersStatusesByIds", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete user&#39;s recent custom status Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <returns></returns>
        public void PostUserRecentCustomStatusDelete(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest)
        {
            PostUserRecentCustomStatusDeleteWithHttpInfo(userId, removeRecentCustomStatusRequest);
        }

        /// <summary>
        /// Delete user&#39;s recent custom status Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> PostUserRecentCustomStatusDeleteWithHttpInfo(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling StatusApi->PostUserRecentCustomStatusDelete");

            // verify the required parameter 'removeRecentCustomStatusRequest' is set
            if (removeRecentCustomStatusRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'removeRecentCustomStatusRequest' when calling StatusApi->PostUserRecentCustomStatusDelete");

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

            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = removeRecentCustomStatusRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/api/v4/users/{user_id}/status/custom/recent/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PostUserRecentCustomStatusDelete", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete user&#39;s recent custom status Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task PostUserRecentCustomStatusDeleteAsync(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            await PostUserRecentCustomStatusDeleteWithHttpInfoAsync(userId, removeRecentCustomStatusRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Delete user&#39;s recent custom status Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> PostUserRecentCustomStatusDeleteWithHttpInfoAsync(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling StatusApi->PostUserRecentCustomStatusDelete");

            // verify the required parameter 'removeRecentCustomStatusRequest' is set
            if (removeRecentCustomStatusRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'removeRecentCustomStatusRequest' when calling StatusApi->PostUserRecentCustomStatusDelete");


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

            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = removeRecentCustomStatusRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/api/v4/users/{user_id}/status/custom/recent/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PostUserRecentCustomStatusDelete", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete user&#39;s recent custom status Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <returns></returns>
        public void RemoveRecentCustomStatus(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest)
        {
            RemoveRecentCustomStatusWithHttpInfo(userId, removeRecentCustomStatusRequest);
        }

        /// <summary>
        /// Delete user&#39;s recent custom status Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> RemoveRecentCustomStatusWithHttpInfo(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling StatusApi->RemoveRecentCustomStatus");

            // verify the required parameter 'removeRecentCustomStatusRequest' is set
            if (removeRecentCustomStatusRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'removeRecentCustomStatusRequest' when calling StatusApi->RemoveRecentCustomStatus");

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

            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = removeRecentCustomStatusRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<Object>("/api/v4/users/{user_id}/status/custom/recent", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveRecentCustomStatus", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete user&#39;s recent custom status Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task RemoveRecentCustomStatusAsync(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            await RemoveRecentCustomStatusWithHttpInfoAsync(userId, removeRecentCustomStatusRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Delete user&#39;s recent custom status Deletes a user&#39;s recent custom status by removing the specific status from the recentCustomStatuses in the user&#39;s props and updates the user. ##### Permissions Must be logged in as the user whose recent custom status is being deleted. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="removeRecentCustomStatusRequest">Custom Status object that is to be removed from the recent custom statuses.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> RemoveRecentCustomStatusWithHttpInfoAsync(string userId, RemoveRecentCustomStatusRequest removeRecentCustomStatusRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling StatusApi->RemoveRecentCustomStatus");

            // verify the required parameter 'removeRecentCustomStatusRequest' is set
            if (removeRecentCustomStatusRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'removeRecentCustomStatusRequest' when calling StatusApi->RemoveRecentCustomStatus");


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

            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = removeRecentCustomStatusRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<Object>("/api/v4/users/{user_id}/status/custom/recent", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveRecentCustomStatus", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Unsets user custom status Unsets a user&#39;s custom status by updating the user&#39;s props and updates the user ##### Permissions Must be logged in as the user whose custom status is being removed. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <returns></returns>
        public void UnsetUserCustomStatus(string userId)
        {
            UnsetUserCustomStatusWithHttpInfo(userId);
        }

        /// <summary>
        /// Unsets user custom status Unsets a user&#39;s custom status by updating the user&#39;s props and updates the user ##### Permissions Must be logged in as the user whose custom status is being removed. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> UnsetUserCustomStatusWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling StatusApi->UnsetUserCustomStatus");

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
            var localVarResponse = this.Client.Delete<Object>("/api/v4/users/{user_id}/status/custom", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnsetUserCustomStatus", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Unsets user custom status Unsets a user&#39;s custom status by updating the user&#39;s props and updates the user ##### Permissions Must be logged in as the user whose custom status is being removed. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task UnsetUserCustomStatusAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            await UnsetUserCustomStatusWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Unsets user custom status Unsets a user&#39;s custom status by updating the user&#39;s props and updates the user ##### Permissions Must be logged in as the user whose custom status is being removed. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> UnsetUserCustomStatusWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling StatusApi->UnsetUserCustomStatus");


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

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<Object>("/api/v4/users/{user_id}/status/custom", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnsetUserCustomStatus", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update user custom status Updates a user&#39;s custom status by setting the value in the user&#39;s props and updates the user. Also save the given custom status to the recent custom statuses in the user&#39;s props ##### Permissions Must be logged in as the user whose custom status is being updated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserCustomStatusRequest">Custom status object that is to be updated</param>
        /// <returns></returns>
        public void UpdateUserCustomStatus(string userId, UpdateUserCustomStatusRequest updateUserCustomStatusRequest)
        {
            UpdateUserCustomStatusWithHttpInfo(userId, updateUserCustomStatusRequest);
        }

        /// <summary>
        /// Update user custom status Updates a user&#39;s custom status by setting the value in the user&#39;s props and updates the user. Also save the given custom status to the recent custom statuses in the user&#39;s props ##### Permissions Must be logged in as the user whose custom status is being updated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserCustomStatusRequest">Custom status object that is to be updated</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> UpdateUserCustomStatusWithHttpInfo(string userId, UpdateUserCustomStatusRequest updateUserCustomStatusRequest)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling StatusApi->UpdateUserCustomStatus");

            // verify the required parameter 'updateUserCustomStatusRequest' is set
            if (updateUserCustomStatusRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateUserCustomStatusRequest' when calling StatusApi->UpdateUserCustomStatus");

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

            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateUserCustomStatusRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Object>("/api/v4/users/{user_id}/status/custom", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateUserCustomStatus", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update user custom status Updates a user&#39;s custom status by setting the value in the user&#39;s props and updates the user. Also save the given custom status to the recent custom statuses in the user&#39;s props ##### Permissions Must be logged in as the user whose custom status is being updated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserCustomStatusRequest">Custom status object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task UpdateUserCustomStatusAsync(string userId, UpdateUserCustomStatusRequest updateUserCustomStatusRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            await UpdateUserCustomStatusWithHttpInfoAsync(userId, updateUserCustomStatusRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Update user custom status Updates a user&#39;s custom status by setting the value in the user&#39;s props and updates the user. Also save the given custom status to the recent custom statuses in the user&#39;s props ##### Permissions Must be logged in as the user whose custom status is being updated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserCustomStatusRequest">Custom status object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> UpdateUserCustomStatusWithHttpInfoAsync(string userId, UpdateUserCustomStatusRequest updateUserCustomStatusRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling StatusApi->UpdateUserCustomStatus");

            // verify the required parameter 'updateUserCustomStatusRequest' is set
            if (updateUserCustomStatusRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateUserCustomStatusRequest' when calling StatusApi->UpdateUserCustomStatus");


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

            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateUserCustomStatusRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/api/v4/users/{user_id}/status/custom", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateUserCustomStatus", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update user status Manually set a user&#39;s status. When setting a user&#39;s status, the status will remain that value until set \&quot;online\&quot; again, which will return the status to being automatically updated based on user activity. ##### Permissions Must have &#x60;edit_other_users&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserStatusRequest">Status object that is to be updated</param>
        /// <returns>Status</returns>
        public Status UpdateUserStatus(string userId, UpdateUserStatusRequest updateUserStatusRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Status> localVarResponse = UpdateUserStatusWithHttpInfo(userId, updateUserStatusRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update user status Manually set a user&#39;s status. When setting a user&#39;s status, the status will remain that value until set \&quot;online\&quot; again, which will return the status to being automatically updated based on user activity. ##### Permissions Must have &#x60;edit_other_users&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserStatusRequest">Status object that is to be updated</param>
        /// <returns>ApiResponse of Status</returns>
        public MattermostClient.Net.Client.ApiResponse<Status> UpdateUserStatusWithHttpInfo(string userId, UpdateUserStatusRequest updateUserStatusRequest)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling StatusApi->UpdateUserStatus");

            // verify the required parameter 'updateUserStatusRequest' is set
            if (updateUserStatusRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateUserStatusRequest' when calling StatusApi->UpdateUserStatus");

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

            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateUserStatusRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Status>("/api/v4/users/{user_id}/status", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateUserStatus", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update user status Manually set a user&#39;s status. When setting a user&#39;s status, the status will remain that value until set \&quot;online\&quot; again, which will return the status to being automatically updated based on user activity. ##### Permissions Must have &#x60;edit_other_users&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserStatusRequest">Status object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Status</returns>
        public async System.Threading.Tasks.Task<Status> UpdateUserStatusAsync(string userId, UpdateUserStatusRequest updateUserStatusRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Status> localVarResponse = await UpdateUserStatusWithHttpInfoAsync(userId, updateUserStatusRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update user status Manually set a user&#39;s status. When setting a user&#39;s status, the status will remain that value until set \&quot;online\&quot; again, which will return the status to being automatically updated based on user activity. ##### Permissions Must have &#x60;edit_other_users&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID</param>
        /// <param name="updateUserStatusRequest">Status object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Status)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Status>> UpdateUserStatusWithHttpInfoAsync(string userId, UpdateUserStatusRequest updateUserStatusRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling StatusApi->UpdateUserStatus");

            // verify the required parameter 'updateUserStatusRequest' is set
            if (updateUserStatusRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateUserStatusRequest' when calling StatusApi->UpdateUserStatus");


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

            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateUserStatusRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Status>("/api/v4/users/{user_id}/status", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateUserStatus", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
