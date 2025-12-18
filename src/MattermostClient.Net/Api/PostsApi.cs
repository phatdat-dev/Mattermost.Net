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
    public interface IPostsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Burn a burn-on-read post
        /// </summary>
        /// <remarks>
        /// Burn a burn-on-read post. This endpoint allows a user to burn a post that was created with burn-on-read functionality. If the user is the author of the post, the post will be permanently deleted. If the user is not the author, the post will be expired for that user by updating their read receipt expiration time. If the user has not revealed the post yet, an error will be returned. If the post is already expired for the user, this is a no-op. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to burn</param>
        /// <returns>StatusOK</returns>
        StatusOK BurnPost(string postId);

        /// <summary>
        /// Burn a burn-on-read post
        /// </summary>
        /// <remarks>
        /// Burn a burn-on-read post. This endpoint allows a user to burn a post that was created with burn-on-read functionality. If the user is the author of the post, the post will be permanently deleted. If the user is not the author, the post will be expired for that user by updating their read receipt expiration time. If the user has not revealed the post yet, an error will be returned. If the post is already expired for the user, this is a no-op. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to burn</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> BurnPostWithHttpInfo(string postId);
        /// <summary>
        /// Create a post
        /// </summary>
        /// <remarks>
        /// Create a new post in a channel. To create the post as a comment on another post, provide &#x60;root_id&#x60;. ##### Permissions Must have &#x60;create_post&#x60; permission for the channel the post is being created in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostRequest">Post object to create</param>
        /// <param name="setOnline">Whether to set the user status as online or not. (optional)</param>
        /// <returns>Post</returns>
        Post CreatePost(CreatePostRequest createPostRequest, bool? setOnline = default);

        /// <summary>
        /// Create a post
        /// </summary>
        /// <remarks>
        /// Create a new post in a channel. To create the post as a comment on another post, provide &#x60;root_id&#x60;. ##### Permissions Must have &#x60;create_post&#x60; permission for the channel the post is being created in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostRequest">Post object to create</param>
        /// <param name="setOnline">Whether to set the user status as online or not. (optional)</param>
        /// <returns>ApiResponse of Post</returns>
        ApiResponse<Post> CreatePostWithHttpInfo(CreatePostRequest createPostRequest, bool? setOnline = default);
        /// <summary>
        /// Create a ephemeral post
        /// </summary>
        /// <remarks>
        /// Create a new ephemeral post in a channel. ##### Permissions Must have &#x60;create_post_ephemeral&#x60; permission (currently only given to system admin) 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostEphemeralRequest">Ephemeral Post object to send</param>
        /// <returns>Post</returns>
        Post CreatePostEphemeral(CreatePostEphemeralRequest createPostEphemeralRequest);

        /// <summary>
        /// Create a ephemeral post
        /// </summary>
        /// <remarks>
        /// Create a new ephemeral post in a channel. ##### Permissions Must have &#x60;create_post_ephemeral&#x60; permission (currently only given to system admin) 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostEphemeralRequest">Ephemeral Post object to send</param>
        /// <returns>ApiResponse of Post</returns>
        ApiResponse<Post> CreatePostEphemeralWithHttpInfo(CreatePostEphemeralRequest createPostEphemeralRequest);
        /// <summary>
        /// Delete a post acknowledgement
        /// </summary>
        /// <remarks>
        /// Delete an acknowledgement form a post that you had previously acknowledged. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.&lt;br/&gt; The post must have been acknowledged in the previous 5 minutes.  __Minimum server version__: 7.7 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK DeleteAcknowledgementForPost(string userId, string postId);

        /// <summary>
        /// Delete a post acknowledgement
        /// </summary>
        /// <remarks>
        /// Delete an acknowledgement form a post that you had previously acknowledged. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.&lt;br/&gt; The post must have been acknowledged in the previous 5 minutes.  __Minimum server version__: 7.7 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> DeleteAcknowledgementForPostWithHttpInfo(string userId, string postId);
        /// <summary>
        /// Delete a post
        /// </summary>
        /// <remarks>
        /// Soft deletes a post, by marking the post as deleted in the database. Soft deleted posts will not be returned in post queries. ##### Permissions Must be logged in as the user or have &#x60;delete_others_posts&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to delete</param>
        /// <returns>StatusOK</returns>
        StatusOK DeletePost(string postId);

        /// <summary>
        /// Delete a post
        /// </summary>
        /// <remarks>
        /// Soft deletes a post, by marking the post as deleted in the database. Soft deleted posts will not be returned in post queries. ##### Permissions Must be logged in as the user or have &#x60;delete_others_posts&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to delete</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> DeletePostWithHttpInfo(string postId);
        /// <summary>
        /// Perform a post action
        /// </summary>
        /// <remarks>
        /// Perform a post action, which allows users to interact with integrations through posts. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="actionId">Action GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK DoPostAction(string postId, string actionId);

        /// <summary>
        /// Perform a post action
        /// </summary>
        /// <remarks>
        /// Perform a post action, which allows users to interact with integrations through posts. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="actionId">Action GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> DoPostActionWithHttpInfo(string postId, string actionId);
        /// <summary>
        /// Get file info for post
        /// </summary>
        /// <remarks>
        /// Gets a list of file information objects for the files attached to a post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <returns>List&lt;FileInfo&gt;</returns>
        List<FileInfo> GetFileInfosForPost(string postId, bool? includeDeleted = default);

        /// <summary>
        /// Get file info for post
        /// </summary>
        /// <remarks>
        /// Gets a list of file information objects for the files attached to a post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;FileInfo&gt;</returns>
        ApiResponse<List<FileInfo>> GetFileInfosForPostWithHttpInfo(string postId, bool? includeDeleted = default);
        /// <summary>
        /// Get a list of flagged posts
        /// </summary>
        /// <remarks>
        /// Get a page of flagged posts of a user provided user id string. Selects from a channel, team, or all flagged posts by a user. Will only return posts from channels in which the user is member. ##### Permissions Must be user or have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="teamId">Team ID (optional)</param>
        /// <param name="channelId">Channel ID (optional)</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <returns>List&lt;PostList&gt;</returns>
        List<PostList> GetFlaggedPostsForUser(string userId, string? teamId = default, string? channelId = default, int? page = default, int? perPage = default);

        /// <summary>
        /// Get a list of flagged posts
        /// </summary>
        /// <remarks>
        /// Get a page of flagged posts of a user provided user id string. Selects from a channel, team, or all flagged posts by a user. Will only return posts from channels in which the user is member. ##### Permissions Must be user or have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="teamId">Team ID (optional)</param>
        /// <param name="channelId">Channel ID (optional)</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;PostList&gt;</returns>
        ApiResponse<List<PostList>> GetFlaggedPostsForUserWithHttpInfo(string userId, string? teamId = default, string? channelId = default, int? page = default, int? perPage = default);
        /// <summary>
        /// Get a post
        /// </summary>
        /// <remarks>
        /// Get a single post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to get</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <returns>Post</returns>
        Post GetPost(string postId, bool? includeDeleted = default);

        /// <summary>
        /// Get a post
        /// </summary>
        /// <remarks>
        /// Get a single post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to get</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <returns>ApiResponse of Post</returns>
        ApiResponse<Post> GetPostWithHttpInfo(string postId, bool? includeDeleted = default);
        /// <summary>
        /// Get a thread
        /// </summary>
        /// <remarks>
        /// Get a post and the rest of the posts in the same thread. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of a post in the thread</param>
        /// <param name="perPage">The number of posts per page (optional, default to 0)</param>
        /// <param name="fromPost">The post_id to return the next page of posts from (optional, default to &quot;&quot;)</param>
        /// <param name="fromCreateAt">The create_at timestamp to return the next page of posts from (optional, default to 0)</param>
        /// <param name="fromUpdateAt">The update_at timestamp to return the next page of posts from. You cannot set this flag with direction&#x3D;down. (optional, default to 0)</param>
        /// <param name="direction">The direction to return the posts. Either up or down. (optional, default to &quot;&quot;)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <param name="updatesOnly">This flag is used to make the API work with the updateAt value. If you set this flag, you must set a value for fromUpdateAt. (optional, default to false)</param>
        /// <returns>PostList</returns>
        PostList GetPostThread(string postId, int? perPage = default, string? fromPost = default, int? fromCreateAt = default, int? fromUpdateAt = default, string? direction = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default, bool? updatesOnly = default);

        /// <summary>
        /// Get a thread
        /// </summary>
        /// <remarks>
        /// Get a post and the rest of the posts in the same thread. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of a post in the thread</param>
        /// <param name="perPage">The number of posts per page (optional, default to 0)</param>
        /// <param name="fromPost">The post_id to return the next page of posts from (optional, default to &quot;&quot;)</param>
        /// <param name="fromCreateAt">The create_at timestamp to return the next page of posts from (optional, default to 0)</param>
        /// <param name="fromUpdateAt">The update_at timestamp to return the next page of posts from. You cannot set this flag with direction&#x3D;down. (optional, default to 0)</param>
        /// <param name="direction">The direction to return the posts. Either up or down. (optional, default to &quot;&quot;)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <param name="updatesOnly">This flag is used to make the API work with the updateAt value. If you set this flag, you must set a value for fromUpdateAt. (optional, default to false)</param>
        /// <returns>ApiResponse of PostList</returns>
        ApiResponse<PostList> GetPostThreadWithHttpInfo(string postId, int? perPage = default, string? fromPost = default, int? fromCreateAt = default, int? fromUpdateAt = default, string? direction = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default, bool? updatesOnly = default);
        /// <summary>
        /// Get posts around oldest unread
        /// </summary>
        /// <remarks>
        /// Get the oldest unread post in the channel for the given user as well as the posts around it. The returned list is sorted in descending order (most recent post first). ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission, and must have &#x60;read_channel&#x60; permission for the channel. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="limitBefore">Number of posts before the oldest unread posts. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="limitAfter">Number of posts after and including the oldest unread post. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <returns>PostList</returns>
        PostList GetPostsAroundLastUnread(string userId, string channelId, int? limitBefore = default, int? limitAfter = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default);

        /// <summary>
        /// Get posts around oldest unread
        /// </summary>
        /// <remarks>
        /// Get the oldest unread post in the channel for the given user as well as the posts around it. The returned list is sorted in descending order (most recent post first). ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission, and must have &#x60;read_channel&#x60; permission for the channel. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="limitBefore">Number of posts before the oldest unread posts. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="limitAfter">Number of posts after and including the oldest unread post. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <returns>ApiResponse of PostList</returns>
        ApiResponse<PostList> GetPostsAroundLastUnreadWithHttpInfo(string userId, string channelId, int? limitBefore = default, int? limitAfter = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default);
        /// <summary>
        /// Get posts by a list of ids
        /// </summary>
        /// <remarks>
        /// Fetch a list of posts based on the provided postIDs ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of post ids</param>
        /// <returns>List&lt;Post&gt;</returns>
        List<Post> GetPostsByIds(List<string> requestBody);

        /// <summary>
        /// Get posts by a list of ids
        /// </summary>
        /// <remarks>
        /// Fetch a list of posts based on the provided postIDs ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of post ids</param>
        /// <returns>ApiResponse of List&lt;Post&gt;</returns>
        ApiResponse<List<Post>> GetPostsByIdsWithHttpInfo(List<string> requestBody);
        /// <summary>
        /// Get posts for a channel
        /// </summary>
        /// <remarks>
        /// Get a page of posts in a channel. Use the query parameters to modify the behaviour of this endpoint. The parameter &#x60;since&#x60; must not be used with any of &#x60;before&#x60;, &#x60;after&#x60;, &#x60;page&#x60;, and &#x60;per_page&#x60; parameters. If &#x60;since&#x60; is used, it will always return all posts modified since that time, ordered by their create time limited till 1000. A caveat with this parameter is that there is no guarantee that the returned posts will be consecutive. It is left to the clients to maintain state and fill any missing holes in the post order. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <param name="since">Provide a non-zero value in Unix time milliseconds to select posts modified after that time (optional)</param>
        /// <param name="before">A post id to select the posts that came before this one (optional)</param>
        /// <param name="after">A post id to select the posts that came after this one (optional)</param>
        /// <param name="includeDeleted">Whether to include deleted posts or not. Must have system admin permissions. (optional, default to false)</param>
        /// <returns>PostList</returns>
        PostList GetPostsForChannel(string channelId, int? page = default, int? perPage = default, int? since = default, string? before = default, string? after = default, bool? includeDeleted = default);

        /// <summary>
        /// Get posts for a channel
        /// </summary>
        /// <remarks>
        /// Get a page of posts in a channel. Use the query parameters to modify the behaviour of this endpoint. The parameter &#x60;since&#x60; must not be used with any of &#x60;before&#x60;, &#x60;after&#x60;, &#x60;page&#x60;, and &#x60;per_page&#x60; parameters. If &#x60;since&#x60; is used, it will always return all posts modified since that time, ordered by their create time limited till 1000. A caveat with this parameter is that there is no guarantee that the returned posts will be consecutive. It is left to the clients to maintain state and fill any missing holes in the post order. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <param name="since">Provide a non-zero value in Unix time milliseconds to select posts modified after that time (optional)</param>
        /// <param name="before">A post id to select the posts that came before this one (optional)</param>
        /// <param name="after">A post id to select the posts that came after this one (optional)</param>
        /// <param name="includeDeleted">Whether to include deleted posts or not. Must have system admin permissions. (optional, default to false)</param>
        /// <returns>ApiResponse of PostList</returns>
        ApiResponse<PostList> GetPostsForChannelWithHttpInfo(string channelId, int? page = default, int? perPage = default, int? since = default, string? before = default, string? after = default, bool? includeDeleted = default);
        /// <summary>
        /// Move a post (and any posts within that post&#39;s thread)
        /// </summary>
        /// <remarks>
        /// Move a post/thread to another channel. THIS IS A BETA FEATURE. The API is subject to change without notice. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;write_post&#x60; permission for the channel the post is being moved to.  __Minimum server version__: 9.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to move</param>
        /// <param name="moveThreadRequest">The channel identifier of where the post/thread is to be moved</param>
        /// <returns>StatusOK</returns>
        StatusOK MoveThread(string postId, MoveThreadRequest moveThreadRequest);

        /// <summary>
        /// Move a post (and any posts within that post&#39;s thread)
        /// </summary>
        /// <remarks>
        /// Move a post/thread to another channel. THIS IS A BETA FEATURE. The API is subject to change without notice. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;write_post&#x60; permission for the channel the post is being moved to.  __Minimum server version__: 9.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to move</param>
        /// <param name="moveThreadRequest">The channel identifier of where the post/thread is to be moved</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> MoveThreadWithHttpInfo(string postId, MoveThreadRequest moveThreadRequest);
        /// <summary>
        /// Patch a post
        /// </summary>
        /// <remarks>
        /// Partially update a post by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;edit_post&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="patchPostRequest">Post object that is to be updated</param>
        /// <returns>Post</returns>
        Post PatchPost(string postId, PatchPostRequest patchPostRequest);

        /// <summary>
        /// Patch a post
        /// </summary>
        /// <remarks>
        /// Partially update a post by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;edit_post&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="patchPostRequest">Post object that is to be updated</param>
        /// <returns>ApiResponse of Post</returns>
        ApiResponse<Post> PatchPostWithHttpInfo(string postId, PatchPostRequest patchPostRequest);
        /// <summary>
        /// Pin a post to the channel
        /// </summary>
        /// <remarks>
        /// Pin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK PinPost(string postId);

        /// <summary>
        /// Pin a post to the channel
        /// </summary>
        /// <remarks>
        /// Pin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> PinPostWithHttpInfo(string postId);
        /// <summary>
        /// Restores a past version of a post
        /// </summary>
        /// <remarks>
        /// Restores the post with &#x60;post_id&#x60; to its past version having the ID &#x60;restore_version_id&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;edit_post&#x60; permission for the channel the post is being moved to. Must be the author of the post being restored.  __Minimum server version__: 10.5 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to restore</param>
        /// <param name="restoreVersionId">The identifier of the past version of post to restore to</param>
        /// <returns>Post</returns>
        Post RestorePostVersion(string postId, string restoreVersionId);

        /// <summary>
        /// Restores a past version of a post
        /// </summary>
        /// <remarks>
        /// Restores the post with &#x60;post_id&#x60; to its past version having the ID &#x60;restore_version_id&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;edit_post&#x60; permission for the channel the post is being moved to. Must be the author of the post being restored.  __Minimum server version__: 10.5 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to restore</param>
        /// <param name="restoreVersionId">The identifier of the past version of post to restore to</param>
        /// <returns>ApiResponse of Post</returns>
        ApiResponse<Post> RestorePostVersionWithHttpInfo(string postId, string restoreVersionId);
        /// <summary>
        /// Reveal a burn-on-read post
        /// </summary>
        /// <remarks>
        /// Reveal a burn-on-read post. This endpoint allows a user to reveal a post that was created with burn-on-read functionality. Once revealed, the post content becomes visible to the user. If the post is already revealed and not expired, this is a no-op. If the post has expired, an error will be returned. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in.&lt;br/&gt; Cannot reveal your own post. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to reveal</param>
        /// <returns>Post</returns>
        Post RevealPost(string postId);

        /// <summary>
        /// Reveal a burn-on-read post
        /// </summary>
        /// <remarks>
        /// Reveal a burn-on-read post. This endpoint allows a user to reveal a post that was created with burn-on-read functionality. Once revealed, the post content becomes visible to the user. If the post is already revealed and not expired, this is a no-op. If the post has expired, an error will be returned. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in.&lt;br/&gt; Cannot reveal your own post. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to reveal</param>
        /// <returns>ApiResponse of Post</returns>
        ApiResponse<Post> RevealPostWithHttpInfo(string postId);
        /// <summary>
        /// Rewrite a message using AI
        /// </summary>
        /// <remarks>
        /// Rewrite a message using AI based on the specified action. The message will be processed by an AI agent and returned in a rewritten form. ##### Permissions Must be authenticated. __Minimum server version__: 11.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="rewriteMessageRequest">Rewrite request object</param>
        /// <returns>RewriteMessage200Response</returns>
        RewriteMessage200Response RewriteMessage(RewriteMessageRequest rewriteMessageRequest);

        /// <summary>
        /// Rewrite a message using AI
        /// </summary>
        /// <remarks>
        /// Rewrite a message using AI based on the specified action. The message will be processed by an AI agent and returned in a rewritten form. ##### Permissions Must be authenticated. __Minimum server version__: 11.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="rewriteMessageRequest">Rewrite request object</param>
        /// <returns>ApiResponse of RewriteMessage200Response</returns>
        ApiResponse<RewriteMessage200Response> RewriteMessageWithHttpInfo(RewriteMessageRequest rewriteMessageRequest);
        /// <summary>
        /// Acknowledge a post
        /// </summary>
        /// <remarks>
        /// Acknowledge a post that has a request for acknowledgements. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.  __Minimum server version__: 7.7 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <returns>PostAcknowledgement</returns>
        PostAcknowledgement SaveAcknowledgementForPost(string userId, string postId);

        /// <summary>
        /// Acknowledge a post
        /// </summary>
        /// <remarks>
        /// Acknowledge a post that has a request for acknowledgements. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.  __Minimum server version__: 7.7 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <returns>ApiResponse of PostAcknowledgement</returns>
        ApiResponse<PostAcknowledgement> SaveAcknowledgementForPostWithHttpInfo(string userId, string postId);
        /// <summary>
        /// Search for team posts
        /// </summary>
        /// <remarks>
        /// Search posts in the team and from the provided terms string. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchPostsRequest">The search terms and logic to use in the search.</param>
        /// <returns>PostListWithSearchMatches</returns>
        PostListWithSearchMatches SearchPosts(string teamId, SearchPostsRequest searchPostsRequest);

        /// <summary>
        /// Search for team posts
        /// </summary>
        /// <remarks>
        /// Search posts in the team and from the provided terms string. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchPostsRequest">The search terms and logic to use in the search.</param>
        /// <returns>ApiResponse of PostListWithSearchMatches</returns>
        ApiResponse<PostListWithSearchMatches> SearchPostsWithHttpInfo(string teamId, SearchPostsRequest searchPostsRequest);
        /// <summary>
        /// Set a post reminder
        /// </summary>
        /// <remarks>
        /// Set a reminder for the user for the post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.  __Minimum server version__: 7.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="setPostReminderRequest">Target time for the reminder</param>
        /// <returns>StatusOK</returns>
        StatusOK SetPostReminder(string userId, string postId, SetPostReminderRequest setPostReminderRequest);

        /// <summary>
        /// Set a post reminder
        /// </summary>
        /// <remarks>
        /// Set a reminder for the user for the post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.  __Minimum server version__: 7.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="setPostReminderRequest">Target time for the reminder</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> SetPostReminderWithHttpInfo(string userId, string postId, SetPostReminderRequest setPostReminderRequest);
        /// <summary>
        /// Mark as unread from a post.
        /// </summary>
        /// <remarks>
        /// Mark a channel as being unread from a given post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the post for himself.  __Minimum server version__: 5.18 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <returns>ChannelUnreadAt</returns>
        ChannelUnreadAt SetPostUnread(string userId, string postId);

        /// <summary>
        /// Mark as unread from a post.
        /// </summary>
        /// <remarks>
        /// Mark a channel as being unread from a given post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the post for himself.  __Minimum server version__: 5.18 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <returns>ApiResponse of ChannelUnreadAt</returns>
        ApiResponse<ChannelUnreadAt> SetPostUnreadWithHttpInfo(string userId, string postId);
        /// <summary>
        /// Unpin a post to the channel
        /// </summary>
        /// <remarks>
        /// Unpin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK UnpinPost(string postId);

        /// <summary>
        /// Unpin a post to the channel
        /// </summary>
        /// <remarks>
        /// Unpin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> UnpinPostWithHttpInfo(string postId);
        /// <summary>
        /// Update a post
        /// </summary>
        /// <remarks>
        /// Update a post. Only the fields listed below are updatable, omitted fields will be treated as blank. ##### Permissions Must have &#x60;edit_post&#x60; permission for the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to update</param>
        /// <param name="updatePostRequest">Post object that is to be updated</param>
        /// <returns>Post</returns>
        Post UpdatePost(string postId, UpdatePostRequest updatePostRequest);

        /// <summary>
        /// Update a post
        /// </summary>
        /// <remarks>
        /// Update a post. Only the fields listed below are updatable, omitted fields will be treated as blank. ##### Permissions Must have &#x60;edit_post&#x60; permission for the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to update</param>
        /// <param name="updatePostRequest">Post object that is to be updated</param>
        /// <returns>ApiResponse of Post</returns>
        ApiResponse<Post> UpdatePostWithHttpInfo(string postId, UpdatePostRequest updatePostRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IPostsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Burn a burn-on-read post
        /// </summary>
        /// <remarks>
        /// Burn a burn-on-read post. This endpoint allows a user to burn a post that was created with burn-on-read functionality. If the user is the author of the post, the post will be permanently deleted. If the user is not the author, the post will be expired for that user by updating their read receipt expiration time. If the user has not revealed the post yet, an error will be returned. If the post is already expired for the user, this is a no-op. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to burn</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> BurnPostAsync(string postId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Burn a burn-on-read post
        /// </summary>
        /// <remarks>
        /// Burn a burn-on-read post. This endpoint allows a user to burn a post that was created with burn-on-read functionality. If the user is the author of the post, the post will be permanently deleted. If the user is not the author, the post will be expired for that user by updating their read receipt expiration time. If the user has not revealed the post yet, an error will be returned. If the post is already expired for the user, this is a no-op. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to burn</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> BurnPostWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a post
        /// </summary>
        /// <remarks>
        /// Create a new post in a channel. To create the post as a comment on another post, provide &#x60;root_id&#x60;. ##### Permissions Must have &#x60;create_post&#x60; permission for the channel the post is being created in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostRequest">Post object to create</param>
        /// <param name="setOnline">Whether to set the user status as online or not. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        System.Threading.Tasks.Task<Post> CreatePostAsync(CreatePostRequest createPostRequest, bool? setOnline = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a post
        /// </summary>
        /// <remarks>
        /// Create a new post in a channel. To create the post as a comment on another post, provide &#x60;root_id&#x60;. ##### Permissions Must have &#x60;create_post&#x60; permission for the channel the post is being created in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostRequest">Post object to create</param>
        /// <param name="setOnline">Whether to set the user status as online or not. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        System.Threading.Tasks.Task<ApiResponse<Post>> CreatePostWithHttpInfoAsync(CreatePostRequest createPostRequest, bool? setOnline = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a ephemeral post
        /// </summary>
        /// <remarks>
        /// Create a new ephemeral post in a channel. ##### Permissions Must have &#x60;create_post_ephemeral&#x60; permission (currently only given to system admin) 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostEphemeralRequest">Ephemeral Post object to send</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        System.Threading.Tasks.Task<Post> CreatePostEphemeralAsync(CreatePostEphemeralRequest createPostEphemeralRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a ephemeral post
        /// </summary>
        /// <remarks>
        /// Create a new ephemeral post in a channel. ##### Permissions Must have &#x60;create_post_ephemeral&#x60; permission (currently only given to system admin) 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostEphemeralRequest">Ephemeral Post object to send</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        System.Threading.Tasks.Task<ApiResponse<Post>> CreatePostEphemeralWithHttpInfoAsync(CreatePostEphemeralRequest createPostEphemeralRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a post acknowledgement
        /// </summary>
        /// <remarks>
        /// Delete an acknowledgement form a post that you had previously acknowledged. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.&lt;br/&gt; The post must have been acknowledged in the previous 5 minutes.  __Minimum server version__: 7.7 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> DeleteAcknowledgementForPostAsync(string userId, string postId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a post acknowledgement
        /// </summary>
        /// <remarks>
        /// Delete an acknowledgement form a post that you had previously acknowledged. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.&lt;br/&gt; The post must have been acknowledged in the previous 5 minutes.  __Minimum server version__: 7.7 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> DeleteAcknowledgementForPostWithHttpInfoAsync(string userId, string postId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a post
        /// </summary>
        /// <remarks>
        /// Soft deletes a post, by marking the post as deleted in the database. Soft deleted posts will not be returned in post queries. ##### Permissions Must be logged in as the user or have &#x60;delete_others_posts&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to delete</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> DeletePostAsync(string postId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a post
        /// </summary>
        /// <remarks>
        /// Soft deletes a post, by marking the post as deleted in the database. Soft deleted posts will not be returned in post queries. ##### Permissions Must be logged in as the user or have &#x60;delete_others_posts&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to delete</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> DeletePostWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Perform a post action
        /// </summary>
        /// <remarks>
        /// Perform a post action, which allows users to interact with integrations through posts. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="actionId">Action GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> DoPostActionAsync(string postId, string actionId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Perform a post action
        /// </summary>
        /// <remarks>
        /// Perform a post action, which allows users to interact with integrations through posts. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="actionId">Action GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> DoPostActionWithHttpInfoAsync(string postId, string actionId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get file info for post
        /// </summary>
        /// <remarks>
        /// Gets a list of file information objects for the files attached to a post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;FileInfo&gt;</returns>
        System.Threading.Tasks.Task<List<FileInfo>> GetFileInfosForPostAsync(string postId, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get file info for post
        /// </summary>
        /// <remarks>
        /// Gets a list of file information objects for the files attached to a post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;FileInfo&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<FileInfo>>> GetFileInfosForPostWithHttpInfoAsync(string postId, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a list of flagged posts
        /// </summary>
        /// <remarks>
        /// Get a page of flagged posts of a user provided user id string. Selects from a channel, team, or all flagged posts by a user. Will only return posts from channels in which the user is member. ##### Permissions Must be user or have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="teamId">Team ID (optional)</param>
        /// <param name="channelId">Channel ID (optional)</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PostList&gt;</returns>
        System.Threading.Tasks.Task<List<PostList>> GetFlaggedPostsForUserAsync(string userId, string? teamId = default, string? channelId = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a list of flagged posts
        /// </summary>
        /// <remarks>
        /// Get a page of flagged posts of a user provided user id string. Selects from a channel, team, or all flagged posts by a user. Will only return posts from channels in which the user is member. ##### Permissions Must be user or have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="teamId">Team ID (optional)</param>
        /// <param name="channelId">Channel ID (optional)</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PostList&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<PostList>>> GetFlaggedPostsForUserWithHttpInfoAsync(string userId, string? teamId = default, string? channelId = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a post
        /// </summary>
        /// <remarks>
        /// Get a single post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to get</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        System.Threading.Tasks.Task<Post> GetPostAsync(string postId, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a post
        /// </summary>
        /// <remarks>
        /// Get a single post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to get</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        System.Threading.Tasks.Task<ApiResponse<Post>> GetPostWithHttpInfoAsync(string postId, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a thread
        /// </summary>
        /// <remarks>
        /// Get a post and the rest of the posts in the same thread. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of a post in the thread</param>
        /// <param name="perPage">The number of posts per page (optional, default to 0)</param>
        /// <param name="fromPost">The post_id to return the next page of posts from (optional, default to &quot;&quot;)</param>
        /// <param name="fromCreateAt">The create_at timestamp to return the next page of posts from (optional, default to 0)</param>
        /// <param name="fromUpdateAt">The update_at timestamp to return the next page of posts from. You cannot set this flag with direction&#x3D;down. (optional, default to 0)</param>
        /// <param name="direction">The direction to return the posts. Either up or down. (optional, default to &quot;&quot;)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <param name="updatesOnly">This flag is used to make the API work with the updateAt value. If you set this flag, you must set a value for fromUpdateAt. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PostList</returns>
        System.Threading.Tasks.Task<PostList> GetPostThreadAsync(string postId, int? perPage = default, string? fromPost = default, int? fromCreateAt = default, int? fromUpdateAt = default, string? direction = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default, bool? updatesOnly = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a thread
        /// </summary>
        /// <remarks>
        /// Get a post and the rest of the posts in the same thread. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of a post in the thread</param>
        /// <param name="perPage">The number of posts per page (optional, default to 0)</param>
        /// <param name="fromPost">The post_id to return the next page of posts from (optional, default to &quot;&quot;)</param>
        /// <param name="fromCreateAt">The create_at timestamp to return the next page of posts from (optional, default to 0)</param>
        /// <param name="fromUpdateAt">The update_at timestamp to return the next page of posts from. You cannot set this flag with direction&#x3D;down. (optional, default to 0)</param>
        /// <param name="direction">The direction to return the posts. Either up or down. (optional, default to &quot;&quot;)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <param name="updatesOnly">This flag is used to make the API work with the updateAt value. If you set this flag, you must set a value for fromUpdateAt. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PostList)</returns>
        System.Threading.Tasks.Task<ApiResponse<PostList>> GetPostThreadWithHttpInfoAsync(string postId, int? perPage = default, string? fromPost = default, int? fromCreateAt = default, int? fromUpdateAt = default, string? direction = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default, bool? updatesOnly = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get posts around oldest unread
        /// </summary>
        /// <remarks>
        /// Get the oldest unread post in the channel for the given user as well as the posts around it. The returned list is sorted in descending order (most recent post first). ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission, and must have &#x60;read_channel&#x60; permission for the channel. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="limitBefore">Number of posts before the oldest unread posts. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="limitAfter">Number of posts after and including the oldest unread post. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PostList</returns>
        System.Threading.Tasks.Task<PostList> GetPostsAroundLastUnreadAsync(string userId, string channelId, int? limitBefore = default, int? limitAfter = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get posts around oldest unread
        /// </summary>
        /// <remarks>
        /// Get the oldest unread post in the channel for the given user as well as the posts around it. The returned list is sorted in descending order (most recent post first). ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission, and must have &#x60;read_channel&#x60; permission for the channel. __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="limitBefore">Number of posts before the oldest unread posts. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="limitAfter">Number of posts after and including the oldest unread post. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PostList)</returns>
        System.Threading.Tasks.Task<ApiResponse<PostList>> GetPostsAroundLastUnreadWithHttpInfoAsync(string userId, string channelId, int? limitBefore = default, int? limitAfter = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get posts by a list of ids
        /// </summary>
        /// <remarks>
        /// Fetch a list of posts based on the provided postIDs ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of post ids</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Post&gt;</returns>
        System.Threading.Tasks.Task<List<Post>> GetPostsByIdsAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get posts by a list of ids
        /// </summary>
        /// <remarks>
        /// Fetch a list of posts based on the provided postIDs ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of post ids</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Post&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Post>>> GetPostsByIdsWithHttpInfoAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get posts for a channel
        /// </summary>
        /// <remarks>
        /// Get a page of posts in a channel. Use the query parameters to modify the behaviour of this endpoint. The parameter &#x60;since&#x60; must not be used with any of &#x60;before&#x60;, &#x60;after&#x60;, &#x60;page&#x60;, and &#x60;per_page&#x60; parameters. If &#x60;since&#x60; is used, it will always return all posts modified since that time, ordered by their create time limited till 1000. A caveat with this parameter is that there is no guarantee that the returned posts will be consecutive. It is left to the clients to maintain state and fill any missing holes in the post order. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <param name="since">Provide a non-zero value in Unix time milliseconds to select posts modified after that time (optional)</param>
        /// <param name="before">A post id to select the posts that came before this one (optional)</param>
        /// <param name="after">A post id to select the posts that came after this one (optional)</param>
        /// <param name="includeDeleted">Whether to include deleted posts or not. Must have system admin permissions. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PostList</returns>
        System.Threading.Tasks.Task<PostList> GetPostsForChannelAsync(string channelId, int? page = default, int? perPage = default, int? since = default, string? before = default, string? after = default, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get posts for a channel
        /// </summary>
        /// <remarks>
        /// Get a page of posts in a channel. Use the query parameters to modify the behaviour of this endpoint. The parameter &#x60;since&#x60; must not be used with any of &#x60;before&#x60;, &#x60;after&#x60;, &#x60;page&#x60;, and &#x60;per_page&#x60; parameters. If &#x60;since&#x60; is used, it will always return all posts modified since that time, ordered by their create time limited till 1000. A caveat with this parameter is that there is no guarantee that the returned posts will be consecutive. It is left to the clients to maintain state and fill any missing holes in the post order. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <param name="since">Provide a non-zero value in Unix time milliseconds to select posts modified after that time (optional)</param>
        /// <param name="before">A post id to select the posts that came before this one (optional)</param>
        /// <param name="after">A post id to select the posts that came after this one (optional)</param>
        /// <param name="includeDeleted">Whether to include deleted posts or not. Must have system admin permissions. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PostList)</returns>
        System.Threading.Tasks.Task<ApiResponse<PostList>> GetPostsForChannelWithHttpInfoAsync(string channelId, int? page = default, int? perPage = default, int? since = default, string? before = default, string? after = default, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Move a post (and any posts within that post&#39;s thread)
        /// </summary>
        /// <remarks>
        /// Move a post/thread to another channel. THIS IS A BETA FEATURE. The API is subject to change without notice. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;write_post&#x60; permission for the channel the post is being moved to.  __Minimum server version__: 9.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to move</param>
        /// <param name="moveThreadRequest">The channel identifier of where the post/thread is to be moved</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> MoveThreadAsync(string postId, MoveThreadRequest moveThreadRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Move a post (and any posts within that post&#39;s thread)
        /// </summary>
        /// <remarks>
        /// Move a post/thread to another channel. THIS IS A BETA FEATURE. The API is subject to change without notice. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;write_post&#x60; permission for the channel the post is being moved to.  __Minimum server version__: 9.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to move</param>
        /// <param name="moveThreadRequest">The channel identifier of where the post/thread is to be moved</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> MoveThreadWithHttpInfoAsync(string postId, MoveThreadRequest moveThreadRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch a post
        /// </summary>
        /// <remarks>
        /// Partially update a post by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;edit_post&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="patchPostRequest">Post object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        System.Threading.Tasks.Task<Post> PatchPostAsync(string postId, PatchPostRequest patchPostRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Patch a post
        /// </summary>
        /// <remarks>
        /// Partially update a post by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;edit_post&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="patchPostRequest">Post object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        System.Threading.Tasks.Task<ApiResponse<Post>> PatchPostWithHttpInfoAsync(string postId, PatchPostRequest patchPostRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Pin a post to the channel
        /// </summary>
        /// <remarks>
        /// Pin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> PinPostAsync(string postId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Pin a post to the channel
        /// </summary>
        /// <remarks>
        /// Pin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> PinPostWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Restores a past version of a post
        /// </summary>
        /// <remarks>
        /// Restores the post with &#x60;post_id&#x60; to its past version having the ID &#x60;restore_version_id&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;edit_post&#x60; permission for the channel the post is being moved to. Must be the author of the post being restored.  __Minimum server version__: 10.5 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to restore</param>
        /// <param name="restoreVersionId">The identifier of the past version of post to restore to</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        System.Threading.Tasks.Task<Post> RestorePostVersionAsync(string postId, string restoreVersionId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Restores a past version of a post
        /// </summary>
        /// <remarks>
        /// Restores the post with &#x60;post_id&#x60; to its past version having the ID &#x60;restore_version_id&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;edit_post&#x60; permission for the channel the post is being moved to. Must be the author of the post being restored.  __Minimum server version__: 10.5 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to restore</param>
        /// <param name="restoreVersionId">The identifier of the past version of post to restore to</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        System.Threading.Tasks.Task<ApiResponse<Post>> RestorePostVersionWithHttpInfoAsync(string postId, string restoreVersionId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Reveal a burn-on-read post
        /// </summary>
        /// <remarks>
        /// Reveal a burn-on-read post. This endpoint allows a user to reveal a post that was created with burn-on-read functionality. Once revealed, the post content becomes visible to the user. If the post is already revealed and not expired, this is a no-op. If the post has expired, an error will be returned. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in.&lt;br/&gt; Cannot reveal your own post. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to reveal</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        System.Threading.Tasks.Task<Post> RevealPostAsync(string postId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Reveal a burn-on-read post
        /// </summary>
        /// <remarks>
        /// Reveal a burn-on-read post. This endpoint allows a user to reveal a post that was created with burn-on-read functionality. Once revealed, the post content becomes visible to the user. If the post is already revealed and not expired, this is a no-op. If the post has expired, an error will be returned. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in.&lt;br/&gt; Cannot reveal your own post. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to reveal</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        System.Threading.Tasks.Task<ApiResponse<Post>> RevealPostWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Rewrite a message using AI
        /// </summary>
        /// <remarks>
        /// Rewrite a message using AI based on the specified action. The message will be processed by an AI agent and returned in a rewritten form. ##### Permissions Must be authenticated. __Minimum server version__: 11.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="rewriteMessageRequest">Rewrite request object</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RewriteMessage200Response</returns>
        System.Threading.Tasks.Task<RewriteMessage200Response> RewriteMessageAsync(RewriteMessageRequest rewriteMessageRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Rewrite a message using AI
        /// </summary>
        /// <remarks>
        /// Rewrite a message using AI based on the specified action. The message will be processed by an AI agent and returned in a rewritten form. ##### Permissions Must be authenticated. __Minimum server version__: 11.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="rewriteMessageRequest">Rewrite request object</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RewriteMessage200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<RewriteMessage200Response>> RewriteMessageWithHttpInfoAsync(RewriteMessageRequest rewriteMessageRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Acknowledge a post
        /// </summary>
        /// <remarks>
        /// Acknowledge a post that has a request for acknowledgements. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.  __Minimum server version__: 7.7 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PostAcknowledgement</returns>
        System.Threading.Tasks.Task<PostAcknowledgement> SaveAcknowledgementForPostAsync(string userId, string postId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Acknowledge a post
        /// </summary>
        /// <remarks>
        /// Acknowledge a post that has a request for acknowledgements. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.  __Minimum server version__: 7.7 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PostAcknowledgement)</returns>
        System.Threading.Tasks.Task<ApiResponse<PostAcknowledgement>> SaveAcknowledgementForPostWithHttpInfoAsync(string userId, string postId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search for team posts
        /// </summary>
        /// <remarks>
        /// Search posts in the team and from the provided terms string. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchPostsRequest">The search terms and logic to use in the search.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PostListWithSearchMatches</returns>
        System.Threading.Tasks.Task<PostListWithSearchMatches> SearchPostsAsync(string teamId, SearchPostsRequest searchPostsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search for team posts
        /// </summary>
        /// <remarks>
        /// Search posts in the team and from the provided terms string. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchPostsRequest">The search terms and logic to use in the search.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PostListWithSearchMatches)</returns>
        System.Threading.Tasks.Task<ApiResponse<PostListWithSearchMatches>> SearchPostsWithHttpInfoAsync(string teamId, SearchPostsRequest searchPostsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set a post reminder
        /// </summary>
        /// <remarks>
        /// Set a reminder for the user for the post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.  __Minimum server version__: 7.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="setPostReminderRequest">Target time for the reminder</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> SetPostReminderAsync(string userId, string postId, SetPostReminderRequest setPostReminderRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Set a post reminder
        /// </summary>
        /// <remarks>
        /// Set a reminder for the user for the post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.  __Minimum server version__: 7.2 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="setPostReminderRequest">Target time for the reminder</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> SetPostReminderWithHttpInfoAsync(string userId, string postId, SetPostReminderRequest setPostReminderRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Mark as unread from a post.
        /// </summary>
        /// <remarks>
        /// Mark a channel as being unread from a given post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the post for himself.  __Minimum server version__: 5.18 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ChannelUnreadAt</returns>
        System.Threading.Tasks.Task<ChannelUnreadAt> SetPostUnreadAsync(string userId, string postId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Mark as unread from a post.
        /// </summary>
        /// <remarks>
        /// Mark a channel as being unread from a given post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the post for himself.  __Minimum server version__: 5.18 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ChannelUnreadAt)</returns>
        System.Threading.Tasks.Task<ApiResponse<ChannelUnreadAt>> SetPostUnreadWithHttpInfoAsync(string userId, string postId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Unpin a post to the channel
        /// </summary>
        /// <remarks>
        /// Unpin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> UnpinPostAsync(string postId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Unpin a post to the channel
        /// </summary>
        /// <remarks>
        /// Unpin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> UnpinPostWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a post
        /// </summary>
        /// <remarks>
        /// Update a post. Only the fields listed below are updatable, omitted fields will be treated as blank. ##### Permissions Must have &#x60;edit_post&#x60; permission for the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to update</param>
        /// <param name="updatePostRequest">Post object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        System.Threading.Tasks.Task<Post> UpdatePostAsync(string postId, UpdatePostRequest updatePostRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update a post
        /// </summary>
        /// <remarks>
        /// Update a post. Only the fields listed below are updatable, omitted fields will be treated as blank. ##### Permissions Must have &#x60;edit_post&#x60; permission for the channel the post is in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to update</param>
        /// <param name="updatePostRequest">Post object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        System.Threading.Tasks.Task<ApiResponse<Post>> UpdatePostWithHttpInfoAsync(string postId, UpdatePostRequest updatePostRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IPostsApi : IPostsApiSync, IPostsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class PostsApi : IDisposable, IPostsApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="PostsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public PostsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PostsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public PostsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="PostsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public PostsApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="PostsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public PostsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PostsApi"/> class.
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
        public PostsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="PostsApi"/> class using Configuration object.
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
        public PostsApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="PostsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public PostsApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Burn a burn-on-read post Burn a burn-on-read post. This endpoint allows a user to burn a post that was created with burn-on-read functionality. If the user is the author of the post, the post will be permanently deleted. If the user is not the author, the post will be expired for that user by updating their read receipt expiration time. If the user has not revealed the post yet, an error will be returned. If the post is already expired for the user, this is a no-op. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to burn</param>
        /// <returns>StatusOK</returns>
        public StatusOK BurnPost(string postId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = BurnPostWithHttpInfo(postId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Burn a burn-on-read post Burn a burn-on-read post. This endpoint allows a user to burn a post that was created with burn-on-read functionality. If the user is the author of the post, the post will be permanently deleted. If the user is not the author, the post will be expired for that user by updating their read receipt expiration time. If the user has not revealed the post yet, an error will be returned. If the post is already expired for the user, this is a no-op. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to burn</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> BurnPostWithHttpInfo(string postId)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->BurnPost");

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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/posts/{post_id}/burn", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BurnPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Burn a burn-on-read post Burn a burn-on-read post. This endpoint allows a user to burn a post that was created with burn-on-read functionality. If the user is the author of the post, the post will be permanently deleted. If the user is not the author, the post will be expired for that user by updating their read receipt expiration time. If the user has not revealed the post yet, an error will be returned. If the post is already expired for the user, this is a no-op. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to burn</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> BurnPostAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await BurnPostWithHttpInfoAsync(postId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Burn a burn-on-read post Burn a burn-on-read post. This endpoint allows a user to burn a post that was created with burn-on-read functionality. If the user is the author of the post, the post will be permanently deleted. If the user is not the author, the post will be expired for that user by updating their read receipt expiration time. If the user has not revealed the post yet, an error will be returned. If the post is already expired for the user, this is a no-op. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to burn</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> BurnPostWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->BurnPost");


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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/posts/{post_id}/burn", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BurnPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a post Create a new post in a channel. To create the post as a comment on another post, provide &#x60;root_id&#x60;. ##### Permissions Must have &#x60;create_post&#x60; permission for the channel the post is being created in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostRequest">Post object to create</param>
        /// <param name="setOnline">Whether to set the user status as online or not. (optional)</param>
        /// <returns>Post</returns>
        public Post CreatePost(CreatePostRequest createPostRequest, bool? setOnline = default)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = CreatePostWithHttpInfo(createPostRequest, setOnline);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a post Create a new post in a channel. To create the post as a comment on another post, provide &#x60;root_id&#x60;. ##### Permissions Must have &#x60;create_post&#x60; permission for the channel the post is being created in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostRequest">Post object to create</param>
        /// <param name="setOnline">Whether to set the user status as online or not. (optional)</param>
        /// <returns>ApiResponse of Post</returns>
        public MattermostClient.Net.Client.ApiResponse<Post> CreatePostWithHttpInfo(CreatePostRequest createPostRequest, bool? setOnline = default)
        {
            // verify the required parameter 'createPostRequest' is set
            if (createPostRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createPostRequest' when calling PostsApi->CreatePost");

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

            if (setOnline != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "set_online", setOnline));
            }
            localVarRequestOptions.Data = createPostRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Post>("/api/v4/posts", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreatePost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a post Create a new post in a channel. To create the post as a comment on another post, provide &#x60;root_id&#x60;. ##### Permissions Must have &#x60;create_post&#x60; permission for the channel the post is being created in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostRequest">Post object to create</param>
        /// <param name="setOnline">Whether to set the user status as online or not. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        public async System.Threading.Tasks.Task<Post> CreatePostAsync(CreatePostRequest createPostRequest, bool? setOnline = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = await CreatePostWithHttpInfoAsync(createPostRequest, setOnline, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a post Create a new post in a channel. To create the post as a comment on another post, provide &#x60;root_id&#x60;. ##### Permissions Must have &#x60;create_post&#x60; permission for the channel the post is being created in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostRequest">Post object to create</param>
        /// <param name="setOnline">Whether to set the user status as online or not. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Post>> CreatePostWithHttpInfoAsync(CreatePostRequest createPostRequest, bool? setOnline = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'createPostRequest' is set
            if (createPostRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createPostRequest' when calling PostsApi->CreatePost");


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

            if (setOnline != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "set_online", setOnline));
            }
            localVarRequestOptions.Data = createPostRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Post>("/api/v4/posts", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreatePost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a ephemeral post Create a new ephemeral post in a channel. ##### Permissions Must have &#x60;create_post_ephemeral&#x60; permission (currently only given to system admin) 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostEphemeralRequest">Ephemeral Post object to send</param>
        /// <returns>Post</returns>
        public Post CreatePostEphemeral(CreatePostEphemeralRequest createPostEphemeralRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = CreatePostEphemeralWithHttpInfo(createPostEphemeralRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a ephemeral post Create a new ephemeral post in a channel. ##### Permissions Must have &#x60;create_post_ephemeral&#x60; permission (currently only given to system admin) 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostEphemeralRequest">Ephemeral Post object to send</param>
        /// <returns>ApiResponse of Post</returns>
        public MattermostClient.Net.Client.ApiResponse<Post> CreatePostEphemeralWithHttpInfo(CreatePostEphemeralRequest createPostEphemeralRequest)
        {
            // verify the required parameter 'createPostEphemeralRequest' is set
            if (createPostEphemeralRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createPostEphemeralRequest' when calling PostsApi->CreatePostEphemeral");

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

            localVarRequestOptions.Data = createPostEphemeralRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Post>("/api/v4/posts/ephemeral", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreatePostEphemeral", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a ephemeral post Create a new ephemeral post in a channel. ##### Permissions Must have &#x60;create_post_ephemeral&#x60; permission (currently only given to system admin) 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostEphemeralRequest">Ephemeral Post object to send</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        public async System.Threading.Tasks.Task<Post> CreatePostEphemeralAsync(CreatePostEphemeralRequest createPostEphemeralRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = await CreatePostEphemeralWithHttpInfoAsync(createPostEphemeralRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a ephemeral post Create a new ephemeral post in a channel. ##### Permissions Must have &#x60;create_post_ephemeral&#x60; permission (currently only given to system admin) 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPostEphemeralRequest">Ephemeral Post object to send</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Post>> CreatePostEphemeralWithHttpInfoAsync(CreatePostEphemeralRequest createPostEphemeralRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'createPostEphemeralRequest' is set
            if (createPostEphemeralRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createPostEphemeralRequest' when calling PostsApi->CreatePostEphemeral");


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

            localVarRequestOptions.Data = createPostEphemeralRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Post>("/api/v4/posts/ephemeral", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreatePostEphemeral", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a post acknowledgement Delete an acknowledgement form a post that you had previously acknowledged. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.&lt;br/&gt; The post must have been acknowledged in the previous 5 minutes.  __Minimum server version__: 7.7 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK DeleteAcknowledgementForPost(string userId, string postId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = DeleteAcknowledgementForPostWithHttpInfo(userId, postId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a post acknowledgement Delete an acknowledgement form a post that you had previously acknowledged. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.&lt;br/&gt; The post must have been acknowledged in the previous 5 minutes.  __Minimum server version__: 7.7 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> DeleteAcknowledgementForPostWithHttpInfo(string userId, string postId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling PostsApi->DeleteAcknowledgementForPost");

            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->DeleteAcknowledgementForPost");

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
            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/users/{user_id}/posts/{post_id}/ack", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteAcknowledgementForPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a post acknowledgement Delete an acknowledgement form a post that you had previously acknowledged. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.&lt;br/&gt; The post must have been acknowledged in the previous 5 minutes.  __Minimum server version__: 7.7 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> DeleteAcknowledgementForPostAsync(string userId, string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await DeleteAcknowledgementForPostWithHttpInfoAsync(userId, postId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a post acknowledgement Delete an acknowledgement form a post that you had previously acknowledged. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.&lt;br/&gt; The post must have been acknowledged in the previous 5 minutes.  __Minimum server version__: 7.7 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> DeleteAcknowledgementForPostWithHttpInfoAsync(string userId, string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling PostsApi->DeleteAcknowledgementForPost");

            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->DeleteAcknowledgementForPost");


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
            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/users/{user_id}/posts/{post_id}/ack", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteAcknowledgementForPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a post Soft deletes a post, by marking the post as deleted in the database. Soft deleted posts will not be returned in post queries. ##### Permissions Must be logged in as the user or have &#x60;delete_others_posts&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to delete</param>
        /// <returns>StatusOK</returns>
        public StatusOK DeletePost(string postId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = DeletePostWithHttpInfo(postId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a post Soft deletes a post, by marking the post as deleted in the database. Soft deleted posts will not be returned in post queries. ##### Permissions Must be logged in as the user or have &#x60;delete_others_posts&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to delete</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> DeletePostWithHttpInfo(string postId)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->DeletePost");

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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/posts/{post_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeletePost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a post Soft deletes a post, by marking the post as deleted in the database. Soft deleted posts will not be returned in post queries. ##### Permissions Must be logged in as the user or have &#x60;delete_others_posts&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to delete</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> DeletePostAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await DeletePostWithHttpInfoAsync(postId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a post Soft deletes a post, by marking the post as deleted in the database. Soft deleted posts will not be returned in post queries. ##### Permissions Must be logged in as the user or have &#x60;delete_others_posts&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to delete</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> DeletePostWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->DeletePost");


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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/posts/{post_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeletePost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Perform a post action Perform a post action, which allows users to interact with integrations through posts. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="actionId">Action GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK DoPostAction(string postId, string actionId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = DoPostActionWithHttpInfo(postId, actionId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Perform a post action Perform a post action, which allows users to interact with integrations through posts. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="actionId">Action GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> DoPostActionWithHttpInfo(string postId, string actionId)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->DoPostAction");

            // verify the required parameter 'actionId' is set
            if (actionId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'actionId' when calling PostsApi->DoPostAction");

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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
            localVarRequestOptions.PathParameters.Add("action_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(actionId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/posts/{post_id}/actions/{action_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DoPostAction", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Perform a post action Perform a post action, which allows users to interact with integrations through posts. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="actionId">Action GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> DoPostActionAsync(string postId, string actionId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await DoPostActionWithHttpInfoAsync(postId, actionId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Perform a post action Perform a post action, which allows users to interact with integrations through posts. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="actionId">Action GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> DoPostActionWithHttpInfoAsync(string postId, string actionId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->DoPostAction");

            // verify the required parameter 'actionId' is set
            if (actionId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'actionId' when calling PostsApi->DoPostAction");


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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
            localVarRequestOptions.PathParameters.Add("action_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(actionId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/posts/{post_id}/actions/{action_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DoPostAction", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get file info for post Gets a list of file information objects for the files attached to a post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <returns>List&lt;FileInfo&gt;</returns>
        public List<FileInfo> GetFileInfosForPost(string postId, bool? includeDeleted = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<FileInfo>> localVarResponse = GetFileInfosForPostWithHttpInfo(postId, includeDeleted);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get file info for post Gets a list of file information objects for the files attached to a post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;FileInfo&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<FileInfo>> GetFileInfosForPostWithHttpInfo(string postId, bool? includeDeleted = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->GetFileInfosForPost");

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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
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
            var localVarResponse = this.Client.Get<List<FileInfo>>("/api/v4/posts/{post_id}/files/info", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileInfosForPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get file info for post Gets a list of file information objects for the files attached to a post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;FileInfo&gt;</returns>
        public async System.Threading.Tasks.Task<List<FileInfo>> GetFileInfosForPostAsync(string postId, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<FileInfo>> localVarResponse = await GetFileInfosForPostWithHttpInfoAsync(postId, includeDeleted, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get file info for post Gets a list of file information objects for the files attached to a post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;FileInfo&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<FileInfo>>> GetFileInfosForPostWithHttpInfoAsync(string postId, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->GetFileInfosForPost");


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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<FileInfo>>("/api/v4/posts/{post_id}/files/info", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileInfosForPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a list of flagged posts Get a page of flagged posts of a user provided user id string. Selects from a channel, team, or all flagged posts by a user. Will only return posts from channels in which the user is member. ##### Permissions Must be user or have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="teamId">Team ID (optional)</param>
        /// <param name="channelId">Channel ID (optional)</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <returns>List&lt;PostList&gt;</returns>
        public List<PostList> GetFlaggedPostsForUser(string userId, string? teamId = default, string? channelId = default, int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<PostList>> localVarResponse = GetFlaggedPostsForUserWithHttpInfo(userId, teamId, channelId, page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of flagged posts Get a page of flagged posts of a user provided user id string. Selects from a channel, team, or all flagged posts by a user. Will only return posts from channels in which the user is member. ##### Permissions Must be user or have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="teamId">Team ID (optional)</param>
        /// <param name="channelId">Channel ID (optional)</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;PostList&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<PostList>> GetFlaggedPostsForUserWithHttpInfo(string userId, string? teamId = default, string? channelId = default, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling PostsApi->GetFlaggedPostsForUser");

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
            if (teamId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_id", teamId));
            }
            if (channelId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "channel_id", channelId));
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
            var localVarResponse = this.Client.Get<List<PostList>>("/api/v4/users/{user_id}/posts/flagged", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFlaggedPostsForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a list of flagged posts Get a page of flagged posts of a user provided user id string. Selects from a channel, team, or all flagged posts by a user. Will only return posts from channels in which the user is member. ##### Permissions Must be user or have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="teamId">Team ID (optional)</param>
        /// <param name="channelId">Channel ID (optional)</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PostList&gt;</returns>
        public async System.Threading.Tasks.Task<List<PostList>> GetFlaggedPostsForUserAsync(string userId, string? teamId = default, string? channelId = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<PostList>> localVarResponse = await GetFlaggedPostsForUserWithHttpInfoAsync(userId, teamId, channelId, page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of flagged posts Get a page of flagged posts of a user provided user id string. Selects from a channel, team, or all flagged posts by a user. Will only return posts from channels in which the user is member. ##### Permissions Must be user or have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="teamId">Team ID (optional)</param>
        /// <param name="channelId">Channel ID (optional)</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PostList&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<PostList>>> GetFlaggedPostsForUserWithHttpInfoAsync(string userId, string? teamId = default, string? channelId = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling PostsApi->GetFlaggedPostsForUser");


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
            if (teamId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_id", teamId));
            }
            if (channelId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "channel_id", channelId));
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<PostList>>("/api/v4/users/{user_id}/posts/flagged", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFlaggedPostsForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a post Get a single post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to get</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <returns>Post</returns>
        public Post GetPost(string postId, bool? includeDeleted = default)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = GetPostWithHttpInfo(postId, includeDeleted);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a post Get a single post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to get</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <returns>ApiResponse of Post</returns>
        public MattermostClient.Net.Client.ApiResponse<Post> GetPostWithHttpInfo(string postId, bool? includeDeleted = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->GetPost");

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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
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
            var localVarResponse = this.Client.Get<Post>("/api/v4/posts/{post_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a post Get a single post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to get</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        public async System.Threading.Tasks.Task<Post> GetPostAsync(string postId, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = await GetPostWithHttpInfoAsync(postId, includeDeleted, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a post Get a single post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to get</param>
        /// <param name="includeDeleted">Defines if result should include deleted posts, must have &#39;manage_system&#39; (admin) permission. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Post>> GetPostWithHttpInfoAsync(string postId, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->GetPost");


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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<Post>("/api/v4/posts/{post_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a thread Get a post and the rest of the posts in the same thread. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of a post in the thread</param>
        /// <param name="perPage">The number of posts per page (optional, default to 0)</param>
        /// <param name="fromPost">The post_id to return the next page of posts from (optional, default to &quot;&quot;)</param>
        /// <param name="fromCreateAt">The create_at timestamp to return the next page of posts from (optional, default to 0)</param>
        /// <param name="fromUpdateAt">The update_at timestamp to return the next page of posts from. You cannot set this flag with direction&#x3D;down. (optional, default to 0)</param>
        /// <param name="direction">The direction to return the posts. Either up or down. (optional, default to &quot;&quot;)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <param name="updatesOnly">This flag is used to make the API work with the updateAt value. If you set this flag, you must set a value for fromUpdateAt. (optional, default to false)</param>
        /// <returns>PostList</returns>
        public PostList GetPostThread(string postId, int? perPage = default, string? fromPost = default, int? fromCreateAt = default, int? fromUpdateAt = default, string? direction = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default, bool? updatesOnly = default)
        {
            MattermostClient.Net.Client.ApiResponse<PostList> localVarResponse = GetPostThreadWithHttpInfo(postId, perPage, fromPost, fromCreateAt, fromUpdateAt, direction, skipFetchThreads, collapsedThreads, collapsedThreadsExtended, updatesOnly);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a thread Get a post and the rest of the posts in the same thread. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of a post in the thread</param>
        /// <param name="perPage">The number of posts per page (optional, default to 0)</param>
        /// <param name="fromPost">The post_id to return the next page of posts from (optional, default to &quot;&quot;)</param>
        /// <param name="fromCreateAt">The create_at timestamp to return the next page of posts from (optional, default to 0)</param>
        /// <param name="fromUpdateAt">The update_at timestamp to return the next page of posts from. You cannot set this flag with direction&#x3D;down. (optional, default to 0)</param>
        /// <param name="direction">The direction to return the posts. Either up or down. (optional, default to &quot;&quot;)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <param name="updatesOnly">This flag is used to make the API work with the updateAt value. If you set this flag, you must set a value for fromUpdateAt. (optional, default to false)</param>
        /// <returns>ApiResponse of PostList</returns>
        public MattermostClient.Net.Client.ApiResponse<PostList> GetPostThreadWithHttpInfo(string postId, int? perPage = default, string? fromPost = default, int? fromCreateAt = default, int? fromUpdateAt = default, string? direction = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default, bool? updatesOnly = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->GetPostThread");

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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
            if (perPage != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "perPage", perPage));
            }
            if (fromPost != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "fromPost", fromPost));
            }
            if (fromCreateAt != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "fromCreateAt", fromCreateAt));
            }
            if (fromUpdateAt != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "fromUpdateAt", fromUpdateAt));
            }
            if (direction != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "direction", direction));
            }
            if (skipFetchThreads != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "skipFetchThreads", skipFetchThreads));
            }
            if (collapsedThreads != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "collapsedThreads", collapsedThreads));
            }
            if (collapsedThreadsExtended != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "collapsedThreadsExtended", collapsedThreadsExtended));
            }
            if (updatesOnly != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "updatesOnly", updatesOnly));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<PostList>("/api/v4/posts/{post_id}/thread", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPostThread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a thread Get a post and the rest of the posts in the same thread. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of a post in the thread</param>
        /// <param name="perPage">The number of posts per page (optional, default to 0)</param>
        /// <param name="fromPost">The post_id to return the next page of posts from (optional, default to &quot;&quot;)</param>
        /// <param name="fromCreateAt">The create_at timestamp to return the next page of posts from (optional, default to 0)</param>
        /// <param name="fromUpdateAt">The update_at timestamp to return the next page of posts from. You cannot set this flag with direction&#x3D;down. (optional, default to 0)</param>
        /// <param name="direction">The direction to return the posts. Either up or down. (optional, default to &quot;&quot;)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <param name="updatesOnly">This flag is used to make the API work with the updateAt value. If you set this flag, you must set a value for fromUpdateAt. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PostList</returns>
        public async System.Threading.Tasks.Task<PostList> GetPostThreadAsync(string postId, int? perPage = default, string? fromPost = default, int? fromCreateAt = default, int? fromUpdateAt = default, string? direction = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default, bool? updatesOnly = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<PostList> localVarResponse = await GetPostThreadWithHttpInfoAsync(postId, perPage, fromPost, fromCreateAt, fromUpdateAt, direction, skipFetchThreads, collapsedThreads, collapsedThreadsExtended, updatesOnly, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a thread Get a post and the rest of the posts in the same thread. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of a post in the thread</param>
        /// <param name="perPage">The number of posts per page (optional, default to 0)</param>
        /// <param name="fromPost">The post_id to return the next page of posts from (optional, default to &quot;&quot;)</param>
        /// <param name="fromCreateAt">The create_at timestamp to return the next page of posts from (optional, default to 0)</param>
        /// <param name="fromUpdateAt">The update_at timestamp to return the next page of posts from. You cannot set this flag with direction&#x3D;down. (optional, default to 0)</param>
        /// <param name="direction">The direction to return the posts. Either up or down. (optional, default to &quot;&quot;)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <param name="updatesOnly">This flag is used to make the API work with the updateAt value. If you set this flag, you must set a value for fromUpdateAt. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PostList)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<PostList>> GetPostThreadWithHttpInfoAsync(string postId, int? perPage = default, string? fromPost = default, int? fromCreateAt = default, int? fromUpdateAt = default, string? direction = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default, bool? updatesOnly = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->GetPostThread");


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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
            if (perPage != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "perPage", perPage));
            }
            if (fromPost != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "fromPost", fromPost));
            }
            if (fromCreateAt != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "fromCreateAt", fromCreateAt));
            }
            if (fromUpdateAt != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "fromUpdateAt", fromUpdateAt));
            }
            if (direction != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "direction", direction));
            }
            if (skipFetchThreads != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "skipFetchThreads", skipFetchThreads));
            }
            if (collapsedThreads != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "collapsedThreads", collapsedThreads));
            }
            if (collapsedThreadsExtended != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "collapsedThreadsExtended", collapsedThreadsExtended));
            }
            if (updatesOnly != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "updatesOnly", updatesOnly));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<PostList>("/api/v4/posts/{post_id}/thread", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPostThread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get posts around oldest unread Get the oldest unread post in the channel for the given user as well as the posts around it. The returned list is sorted in descending order (most recent post first). ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission, and must have &#x60;read_channel&#x60; permission for the channel. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="limitBefore">Number of posts before the oldest unread posts. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="limitAfter">Number of posts after and including the oldest unread post. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <returns>PostList</returns>
        public PostList GetPostsAroundLastUnread(string userId, string channelId, int? limitBefore = default, int? limitAfter = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default)
        {
            MattermostClient.Net.Client.ApiResponse<PostList> localVarResponse = GetPostsAroundLastUnreadWithHttpInfo(userId, channelId, limitBefore, limitAfter, skipFetchThreads, collapsedThreads, collapsedThreadsExtended);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get posts around oldest unread Get the oldest unread post in the channel for the given user as well as the posts around it. The returned list is sorted in descending order (most recent post first). ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission, and must have &#x60;read_channel&#x60; permission for the channel. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="limitBefore">Number of posts before the oldest unread posts. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="limitAfter">Number of posts after and including the oldest unread post. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <returns>ApiResponse of PostList</returns>
        public MattermostClient.Net.Client.ApiResponse<PostList> GetPostsAroundLastUnreadWithHttpInfo(string userId, string channelId, int? limitBefore = default, int? limitAfter = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling PostsApi->GetPostsAroundLastUnread");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling PostsApi->GetPostsAroundLastUnread");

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
            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            if (limitBefore != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "limit_before", limitBefore));
            }
            if (limitAfter != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "limit_after", limitAfter));
            }
            if (skipFetchThreads != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "skipFetchThreads", skipFetchThreads));
            }
            if (collapsedThreads != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "collapsedThreads", collapsedThreads));
            }
            if (collapsedThreadsExtended != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "collapsedThreadsExtended", collapsedThreadsExtended));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<PostList>("/api/v4/users/{user_id}/channels/{channel_id}/posts/unread", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPostsAroundLastUnread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get posts around oldest unread Get the oldest unread post in the channel for the given user as well as the posts around it. The returned list is sorted in descending order (most recent post first). ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission, and must have &#x60;read_channel&#x60; permission for the channel. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="limitBefore">Number of posts before the oldest unread posts. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="limitAfter">Number of posts after and including the oldest unread post. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PostList</returns>
        public async System.Threading.Tasks.Task<PostList> GetPostsAroundLastUnreadAsync(string userId, string channelId, int? limitBefore = default, int? limitAfter = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<PostList> localVarResponse = await GetPostsAroundLastUnreadWithHttpInfoAsync(userId, channelId, limitBefore, limitAfter, skipFetchThreads, collapsedThreads, collapsedThreadsExtended, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get posts around oldest unread Get the oldest unread post in the channel for the given user as well as the posts around it. The returned list is sorted in descending order (most recent post first). ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission, and must have &#x60;read_channel&#x60; permission for the channel. __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">ID of the user</param>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="limitBefore">Number of posts before the oldest unread posts. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="limitAfter">Number of posts after and including the oldest unread post. Maximum is 200 posts if limit is set greater than that. (optional, default to 60)</param>
        /// <param name="skipFetchThreads">Whether to skip fetching threads or not (optional, default to false)</param>
        /// <param name="collapsedThreads">Whether the client uses CRT or not (optional, default to false)</param>
        /// <param name="collapsedThreadsExtended">Whether to return the associated users as part of the response or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PostList)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<PostList>> GetPostsAroundLastUnreadWithHttpInfoAsync(string userId, string channelId, int? limitBefore = default, int? limitAfter = default, bool? skipFetchThreads = default, bool? collapsedThreads = default, bool? collapsedThreadsExtended = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling PostsApi->GetPostsAroundLastUnread");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling PostsApi->GetPostsAroundLastUnread");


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
            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            if (limitBefore != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "limit_before", limitBefore));
            }
            if (limitAfter != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "limit_after", limitAfter));
            }
            if (skipFetchThreads != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "skipFetchThreads", skipFetchThreads));
            }
            if (collapsedThreads != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "collapsedThreads", collapsedThreads));
            }
            if (collapsedThreadsExtended != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "collapsedThreadsExtended", collapsedThreadsExtended));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<PostList>("/api/v4/users/{user_id}/channels/{channel_id}/posts/unread", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPostsAroundLastUnread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get posts by a list of ids Fetch a list of posts based on the provided postIDs ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of post ids</param>
        /// <returns>List&lt;Post&gt;</returns>
        public List<Post> GetPostsByIds(List<string> requestBody)
        {
            MattermostClient.Net.Client.ApiResponse<List<Post>> localVarResponse = GetPostsByIdsWithHttpInfo(requestBody);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get posts by a list of ids Fetch a list of posts based on the provided postIDs ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of post ids</param>
        /// <returns>ApiResponse of List&lt;Post&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Post>> GetPostsByIdsWithHttpInfo(List<string> requestBody)
        {
            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling PostsApi->GetPostsByIds");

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
            var localVarResponse = this.Client.Post<List<Post>>("/api/v4/posts/ids", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPostsByIds", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get posts by a list of ids Fetch a list of posts based on the provided postIDs ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of post ids</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Post&gt;</returns>
        public async System.Threading.Tasks.Task<List<Post>> GetPostsByIdsAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Post>> localVarResponse = await GetPostsByIdsWithHttpInfoAsync(requestBody, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get posts by a list of ids Fetch a list of posts based on the provided postIDs ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of post ids</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Post&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Post>>> GetPostsByIdsWithHttpInfoAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling PostsApi->GetPostsByIds");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Post>>("/api/v4/posts/ids", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPostsByIds", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get posts for a channel Get a page of posts in a channel. Use the query parameters to modify the behaviour of this endpoint. The parameter &#x60;since&#x60; must not be used with any of &#x60;before&#x60;, &#x60;after&#x60;, &#x60;page&#x60;, and &#x60;per_page&#x60; parameters. If &#x60;since&#x60; is used, it will always return all posts modified since that time, ordered by their create time limited till 1000. A caveat with this parameter is that there is no guarantee that the returned posts will be consecutive. It is left to the clients to maintain state and fill any missing holes in the post order. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <param name="since">Provide a non-zero value in Unix time milliseconds to select posts modified after that time (optional)</param>
        /// <param name="before">A post id to select the posts that came before this one (optional)</param>
        /// <param name="after">A post id to select the posts that came after this one (optional)</param>
        /// <param name="includeDeleted">Whether to include deleted posts or not. Must have system admin permissions. (optional, default to false)</param>
        /// <returns>PostList</returns>
        public PostList GetPostsForChannel(string channelId, int? page = default, int? perPage = default, int? since = default, string? before = default, string? after = default, bool? includeDeleted = default)
        {
            MattermostClient.Net.Client.ApiResponse<PostList> localVarResponse = GetPostsForChannelWithHttpInfo(channelId, page, perPage, since, before, after, includeDeleted);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get posts for a channel Get a page of posts in a channel. Use the query parameters to modify the behaviour of this endpoint. The parameter &#x60;since&#x60; must not be used with any of &#x60;before&#x60;, &#x60;after&#x60;, &#x60;page&#x60;, and &#x60;per_page&#x60; parameters. If &#x60;since&#x60; is used, it will always return all posts modified since that time, ordered by their create time limited till 1000. A caveat with this parameter is that there is no guarantee that the returned posts will be consecutive. It is left to the clients to maintain state and fill any missing holes in the post order. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <param name="since">Provide a non-zero value in Unix time milliseconds to select posts modified after that time (optional)</param>
        /// <param name="before">A post id to select the posts that came before this one (optional)</param>
        /// <param name="after">A post id to select the posts that came after this one (optional)</param>
        /// <param name="includeDeleted">Whether to include deleted posts or not. Must have system admin permissions. (optional, default to false)</param>
        /// <returns>ApiResponse of PostList</returns>
        public MattermostClient.Net.Client.ApiResponse<PostList> GetPostsForChannelWithHttpInfo(string channelId, int? page = default, int? perPage = default, int? since = default, string? before = default, string? after = default, bool? includeDeleted = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling PostsApi->GetPostsForChannel");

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
            if (page != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "page", page));
            }
            if (perPage != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "per_page", perPage));
            }
            if (since != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "since", since));
            }
            if (before != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "before", before));
            }
            if (after != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "after", after));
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
            var localVarResponse = this.Client.Get<PostList>("/api/v4/channels/{channel_id}/posts", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPostsForChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get posts for a channel Get a page of posts in a channel. Use the query parameters to modify the behaviour of this endpoint. The parameter &#x60;since&#x60; must not be used with any of &#x60;before&#x60;, &#x60;after&#x60;, &#x60;page&#x60;, and &#x60;per_page&#x60; parameters. If &#x60;since&#x60; is used, it will always return all posts modified since that time, ordered by their create time limited till 1000. A caveat with this parameter is that there is no guarantee that the returned posts will be consecutive. It is left to the clients to maintain state and fill any missing holes in the post order. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <param name="since">Provide a non-zero value in Unix time milliseconds to select posts modified after that time (optional)</param>
        /// <param name="before">A post id to select the posts that came before this one (optional)</param>
        /// <param name="after">A post id to select the posts that came after this one (optional)</param>
        /// <param name="includeDeleted">Whether to include deleted posts or not. Must have system admin permissions. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PostList</returns>
        public async System.Threading.Tasks.Task<PostList> GetPostsForChannelAsync(string channelId, int? page = default, int? perPage = default, int? since = default, string? before = default, string? after = default, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<PostList> localVarResponse = await GetPostsForChannelWithHttpInfoAsync(channelId, page, perPage, since, before, after, includeDeleted, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get posts for a channel Get a page of posts in a channel. Use the query parameters to modify the behaviour of this endpoint. The parameter &#x60;since&#x60; must not be used with any of &#x60;before&#x60;, &#x60;after&#x60;, &#x60;page&#x60;, and &#x60;per_page&#x60; parameters. If &#x60;since&#x60; is used, it will always return all posts modified since that time, ordered by their create time limited till 1000. A caveat with this parameter is that there is no guarantee that the returned posts will be consecutive. It is left to the clients to maintain state and fill any missing holes in the post order. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID to get the posts for</param>
        /// <param name="page">The page to select (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page (optional, default to 60)</param>
        /// <param name="since">Provide a non-zero value in Unix time milliseconds to select posts modified after that time (optional)</param>
        /// <param name="before">A post id to select the posts that came before this one (optional)</param>
        /// <param name="after">A post id to select the posts that came after this one (optional)</param>
        /// <param name="includeDeleted">Whether to include deleted posts or not. Must have system admin permissions. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PostList)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<PostList>> GetPostsForChannelWithHttpInfoAsync(string channelId, int? page = default, int? perPage = default, int? since = default, string? before = default, string? after = default, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling PostsApi->GetPostsForChannel");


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
            if (page != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "page", page));
            }
            if (perPage != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "per_page", perPage));
            }
            if (since != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "since", since));
            }
            if (before != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "before", before));
            }
            if (after != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "after", after));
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<PostList>("/api/v4/channels/{channel_id}/posts", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPostsForChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Move a post (and any posts within that post&#39;s thread) Move a post/thread to another channel. THIS IS A BETA FEATURE. The API is subject to change without notice. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;write_post&#x60; permission for the channel the post is being moved to.  __Minimum server version__: 9.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to move</param>
        /// <param name="moveThreadRequest">The channel identifier of where the post/thread is to be moved</param>
        /// <returns>StatusOK</returns>
        public StatusOK MoveThread(string postId, MoveThreadRequest moveThreadRequest)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = MoveThreadWithHttpInfo(postId, moveThreadRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Move a post (and any posts within that post&#39;s thread) Move a post/thread to another channel. THIS IS A BETA FEATURE. The API is subject to change without notice. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;write_post&#x60; permission for the channel the post is being moved to.  __Minimum server version__: 9.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to move</param>
        /// <param name="moveThreadRequest">The channel identifier of where the post/thread is to be moved</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> MoveThreadWithHttpInfo(string postId, MoveThreadRequest moveThreadRequest)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->MoveThread");

            // verify the required parameter 'moveThreadRequest' is set
            if (moveThreadRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'moveThreadRequest' when calling PostsApi->MoveThread");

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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
            localVarRequestOptions.Data = moveThreadRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/posts/{post_id}/move", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("MoveThread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Move a post (and any posts within that post&#39;s thread) Move a post/thread to another channel. THIS IS A BETA FEATURE. The API is subject to change without notice. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;write_post&#x60; permission for the channel the post is being moved to.  __Minimum server version__: 9.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to move</param>
        /// <param name="moveThreadRequest">The channel identifier of where the post/thread is to be moved</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> MoveThreadAsync(string postId, MoveThreadRequest moveThreadRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await MoveThreadWithHttpInfoAsync(postId, moveThreadRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Move a post (and any posts within that post&#39;s thread) Move a post/thread to another channel. THIS IS A BETA FEATURE. The API is subject to change without notice. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;write_post&#x60; permission for the channel the post is being moved to.  __Minimum server version__: 9.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to move</param>
        /// <param name="moveThreadRequest">The channel identifier of where the post/thread is to be moved</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> MoveThreadWithHttpInfoAsync(string postId, MoveThreadRequest moveThreadRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->MoveThread");

            // verify the required parameter 'moveThreadRequest' is set
            if (moveThreadRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'moveThreadRequest' when calling PostsApi->MoveThread");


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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
            localVarRequestOptions.Data = moveThreadRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/posts/{post_id}/move", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("MoveThread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a post Partially update a post by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;edit_post&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="patchPostRequest">Post object that is to be updated</param>
        /// <returns>Post</returns>
        public Post PatchPost(string postId, PatchPostRequest patchPostRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = PatchPostWithHttpInfo(postId, patchPostRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a post Partially update a post by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;edit_post&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="patchPostRequest">Post object that is to be updated</param>
        /// <returns>ApiResponse of Post</returns>
        public MattermostClient.Net.Client.ApiResponse<Post> PatchPostWithHttpInfo(string postId, PatchPostRequest patchPostRequest)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->PatchPost");

            // verify the required parameter 'patchPostRequest' is set
            if (patchPostRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchPostRequest' when calling PostsApi->PatchPost");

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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
            localVarRequestOptions.Data = patchPostRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Post>("/api/v4/posts/{post_id}/patch", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a post Partially update a post by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;edit_post&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="patchPostRequest">Post object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        public async System.Threading.Tasks.Task<Post> PatchPostAsync(string postId, PatchPostRequest patchPostRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = await PatchPostWithHttpInfoAsync(postId, patchPostRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a post Partially update a post by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;edit_post&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="patchPostRequest">Post object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Post>> PatchPostWithHttpInfoAsync(string postId, PatchPostRequest patchPostRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->PatchPost");

            // verify the required parameter 'patchPostRequest' is set
            if (patchPostRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchPostRequest' when calling PostsApi->PatchPost");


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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
            localVarRequestOptions.Data = patchPostRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Post>("/api/v4/posts/{post_id}/patch", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Pin a post to the channel Pin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK PinPost(string postId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = PinPostWithHttpInfo(postId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Pin a post to the channel Pin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> PinPostWithHttpInfo(string postId)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->PinPost");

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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/posts/{post_id}/pin", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PinPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Pin a post to the channel Pin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> PinPostAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await PinPostWithHttpInfoAsync(postId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Pin a post to the channel Pin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> PinPostWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->PinPost");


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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/posts/{post_id}/pin", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PinPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restores a past version of a post Restores the post with &#x60;post_id&#x60; to its past version having the ID &#x60;restore_version_id&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;edit_post&#x60; permission for the channel the post is being moved to. Must be the author of the post being restored.  __Minimum server version__: 10.5 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to restore</param>
        /// <param name="restoreVersionId">The identifier of the past version of post to restore to</param>
        /// <returns>Post</returns>
        public Post RestorePostVersion(string postId, string restoreVersionId)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = RestorePostVersionWithHttpInfo(postId, restoreVersionId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Restores a past version of a post Restores the post with &#x60;post_id&#x60; to its past version having the ID &#x60;restore_version_id&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;edit_post&#x60; permission for the channel the post is being moved to. Must be the author of the post being restored.  __Minimum server version__: 10.5 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to restore</param>
        /// <param name="restoreVersionId">The identifier of the past version of post to restore to</param>
        /// <returns>ApiResponse of Post</returns>
        public MattermostClient.Net.Client.ApiResponse<Post> RestorePostVersionWithHttpInfo(string postId, string restoreVersionId)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->RestorePostVersion");

            // verify the required parameter 'restoreVersionId' is set
            if (restoreVersionId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'restoreVersionId' when calling PostsApi->RestorePostVersion");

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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
            localVarRequestOptions.PathParameters.Add("restore_version_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(restoreVersionId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Post>("/api/v4/posts/{post_id}/restore/{restore_version_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestorePostVersion", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restores a past version of a post Restores the post with &#x60;post_id&#x60; to its past version having the ID &#x60;restore_version_id&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;edit_post&#x60; permission for the channel the post is being moved to. Must be the author of the post being restored.  __Minimum server version__: 10.5 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to restore</param>
        /// <param name="restoreVersionId">The identifier of the past version of post to restore to</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        public async System.Threading.Tasks.Task<Post> RestorePostVersionAsync(string postId, string restoreVersionId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = await RestorePostVersionWithHttpInfoAsync(postId, restoreVersionId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Restores a past version of a post Restores the post with &#x60;post_id&#x60; to its past version having the ID &#x60;restore_version_id&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in. Must have &#x60;edit_post&#x60; permission for the channel the post is being moved to. Must be the author of the post being restored.  __Minimum server version__: 10.5 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to restore</param>
        /// <param name="restoreVersionId">The identifier of the past version of post to restore to</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Post>> RestorePostVersionWithHttpInfoAsync(string postId, string restoreVersionId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->RestorePostVersion");

            // verify the required parameter 'restoreVersionId' is set
            if (restoreVersionId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'restoreVersionId' when calling PostsApi->RestorePostVersion");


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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
            localVarRequestOptions.PathParameters.Add("restore_version_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(restoreVersionId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Post>("/api/v4/posts/{post_id}/restore/{restore_version_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestorePostVersion", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Reveal a burn-on-read post Reveal a burn-on-read post. This endpoint allows a user to reveal a post that was created with burn-on-read functionality. Once revealed, the post content becomes visible to the user. If the post is already revealed and not expired, this is a no-op. If the post has expired, an error will be returned. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in.&lt;br/&gt; Cannot reveal your own post. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to reveal</param>
        /// <returns>Post</returns>
        public Post RevealPost(string postId)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = RevealPostWithHttpInfo(postId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Reveal a burn-on-read post Reveal a burn-on-read post. This endpoint allows a user to reveal a post that was created with burn-on-read functionality. Once revealed, the post content becomes visible to the user. If the post is already revealed and not expired, this is a no-op. If the post has expired, an error will be returned. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in.&lt;br/&gt; Cannot reveal your own post. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to reveal</param>
        /// <returns>ApiResponse of Post</returns>
        public MattermostClient.Net.Client.ApiResponse<Post> RevealPostWithHttpInfo(string postId)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->RevealPost");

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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<Post>("/api/v4/posts/{post_id}/reveal", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RevealPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Reveal a burn-on-read post Reveal a burn-on-read post. This endpoint allows a user to reveal a post that was created with burn-on-read functionality. Once revealed, the post content becomes visible to the user. If the post is already revealed and not expired, this is a no-op. If the post has expired, an error will be returned. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in.&lt;br/&gt; Cannot reveal your own post. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to reveal</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        public async System.Threading.Tasks.Task<Post> RevealPostAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = await RevealPostWithHttpInfoAsync(postId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Reveal a burn-on-read post Reveal a burn-on-read post. This endpoint allows a user to reveal a post that was created with burn-on-read functionality. Once revealed, the post content becomes visible to the user. If the post is already revealed and not expired, this is a no-op. If the post has expired, an error will be returned. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be a member of the channel the post is in.&lt;br/&gt; Cannot reveal your own post. ##### Feature Flag Requires &#x60;BurnOnRead&#x60; feature flag and Enterprise Advanced license. __Minimum server version__: 11.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The identifier of the post to reveal</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Post>> RevealPostWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->RevealPost");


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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<Post>("/api/v4/posts/{post_id}/reveal", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RevealPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Rewrite a message using AI Rewrite a message using AI based on the specified action. The message will be processed by an AI agent and returned in a rewritten form. ##### Permissions Must be authenticated. __Minimum server version__: 11.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="rewriteMessageRequest">Rewrite request object</param>
        /// <returns>RewriteMessage200Response</returns>
        public RewriteMessage200Response RewriteMessage(RewriteMessageRequest rewriteMessageRequest)
        {
            MattermostClient.Net.Client.ApiResponse<RewriteMessage200Response> localVarResponse = RewriteMessageWithHttpInfo(rewriteMessageRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Rewrite a message using AI Rewrite a message using AI based on the specified action. The message will be processed by an AI agent and returned in a rewritten form. ##### Permissions Must be authenticated. __Minimum server version__: 11.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="rewriteMessageRequest">Rewrite request object</param>
        /// <returns>ApiResponse of RewriteMessage200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<RewriteMessage200Response> RewriteMessageWithHttpInfo(RewriteMessageRequest rewriteMessageRequest)
        {
            // verify the required parameter 'rewriteMessageRequest' is set
            if (rewriteMessageRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'rewriteMessageRequest' when calling PostsApi->RewriteMessage");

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

            localVarRequestOptions.Data = rewriteMessageRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<RewriteMessage200Response>("/api/v4/posts/rewrite", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RewriteMessage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Rewrite a message using AI Rewrite a message using AI based on the specified action. The message will be processed by an AI agent and returned in a rewritten form. ##### Permissions Must be authenticated. __Minimum server version__: 11.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="rewriteMessageRequest">Rewrite request object</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of RewriteMessage200Response</returns>
        public async System.Threading.Tasks.Task<RewriteMessage200Response> RewriteMessageAsync(RewriteMessageRequest rewriteMessageRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<RewriteMessage200Response> localVarResponse = await RewriteMessageWithHttpInfoAsync(rewriteMessageRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Rewrite a message using AI Rewrite a message using AI based on the specified action. The message will be processed by an AI agent and returned in a rewritten form. ##### Permissions Must be authenticated. __Minimum server version__: 11.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="rewriteMessageRequest">Rewrite request object</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (RewriteMessage200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<RewriteMessage200Response>> RewriteMessageWithHttpInfoAsync(RewriteMessageRequest rewriteMessageRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'rewriteMessageRequest' is set
            if (rewriteMessageRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'rewriteMessageRequest' when calling PostsApi->RewriteMessage");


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

            localVarRequestOptions.Data = rewriteMessageRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<RewriteMessage200Response>("/api/v4/posts/rewrite", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RewriteMessage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Acknowledge a post Acknowledge a post that has a request for acknowledgements. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.  __Minimum server version__: 7.7 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <returns>PostAcknowledgement</returns>
        public PostAcknowledgement SaveAcknowledgementForPost(string userId, string postId)
        {
            MattermostClient.Net.Client.ApiResponse<PostAcknowledgement> localVarResponse = SaveAcknowledgementForPostWithHttpInfo(userId, postId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Acknowledge a post Acknowledge a post that has a request for acknowledgements. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.  __Minimum server version__: 7.7 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <returns>ApiResponse of PostAcknowledgement</returns>
        public MattermostClient.Net.Client.ApiResponse<PostAcknowledgement> SaveAcknowledgementForPostWithHttpInfo(string userId, string postId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling PostsApi->SaveAcknowledgementForPost");

            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->SaveAcknowledgementForPost");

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
            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<PostAcknowledgement>("/api/v4/users/{user_id}/posts/{post_id}/ack", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SaveAcknowledgementForPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Acknowledge a post Acknowledge a post that has a request for acknowledgements. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.  __Minimum server version__: 7.7 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PostAcknowledgement</returns>
        public async System.Threading.Tasks.Task<PostAcknowledgement> SaveAcknowledgementForPostAsync(string userId, string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<PostAcknowledgement> localVarResponse = await SaveAcknowledgementForPostWithHttpInfoAsync(userId, postId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Acknowledge a post Acknowledge a post that has a request for acknowledgements. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.&lt;br/&gt; Must be logged in as the user or have &#x60;edit_other_users&#x60; permission.  __Minimum server version__: 7.7 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PostAcknowledgement)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<PostAcknowledgement>> SaveAcknowledgementForPostWithHttpInfoAsync(string userId, string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling PostsApi->SaveAcknowledgementForPost");

            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->SaveAcknowledgementForPost");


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
            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<PostAcknowledgement>("/api/v4/users/{user_id}/posts/{post_id}/ack", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SaveAcknowledgementForPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search for team posts Search posts in the team and from the provided terms string. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchPostsRequest">The search terms and logic to use in the search.</param>
        /// <returns>PostListWithSearchMatches</returns>
        public PostListWithSearchMatches SearchPosts(string teamId, SearchPostsRequest searchPostsRequest)
        {
            MattermostClient.Net.Client.ApiResponse<PostListWithSearchMatches> localVarResponse = SearchPostsWithHttpInfo(teamId, searchPostsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search for team posts Search posts in the team and from the provided terms string. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchPostsRequest">The search terms and logic to use in the search.</param>
        /// <returns>ApiResponse of PostListWithSearchMatches</returns>
        public MattermostClient.Net.Client.ApiResponse<PostListWithSearchMatches> SearchPostsWithHttpInfo(string teamId, SearchPostsRequest searchPostsRequest)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling PostsApi->SearchPosts");

            // verify the required parameter 'searchPostsRequest' is set
            if (searchPostsRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'searchPostsRequest' when calling PostsApi->SearchPosts");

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

            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.Data = searchPostsRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<PostListWithSearchMatches>("/api/v4/teams/{team_id}/posts/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchPosts", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search for team posts Search posts in the team and from the provided terms string. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchPostsRequest">The search terms and logic to use in the search.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PostListWithSearchMatches</returns>
        public async System.Threading.Tasks.Task<PostListWithSearchMatches> SearchPostsAsync(string teamId, SearchPostsRequest searchPostsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<PostListWithSearchMatches> localVarResponse = await SearchPostsWithHttpInfoAsync(teamId, searchPostsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search for team posts Search posts in the team and from the provided terms string. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchPostsRequest">The search terms and logic to use in the search.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PostListWithSearchMatches)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<PostListWithSearchMatches>> SearchPostsWithHttpInfoAsync(string teamId, SearchPostsRequest searchPostsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling PostsApi->SearchPosts");

            // verify the required parameter 'searchPostsRequest' is set
            if (searchPostsRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'searchPostsRequest' when calling PostsApi->SearchPosts");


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

            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.Data = searchPostsRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<PostListWithSearchMatches>("/api/v4/teams/{team_id}/posts/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchPosts", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set a post reminder Set a reminder for the user for the post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.  __Minimum server version__: 7.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="setPostReminderRequest">Target time for the reminder</param>
        /// <returns>StatusOK</returns>
        public StatusOK SetPostReminder(string userId, string postId, SetPostReminderRequest setPostReminderRequest)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = SetPostReminderWithHttpInfo(userId, postId, setPostReminderRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set a post reminder Set a reminder for the user for the post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.  __Minimum server version__: 7.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="setPostReminderRequest">Target time for the reminder</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> SetPostReminderWithHttpInfo(string userId, string postId, SetPostReminderRequest setPostReminderRequest)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling PostsApi->SetPostReminder");

            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->SetPostReminder");

            // verify the required parameter 'setPostReminderRequest' is set
            if (setPostReminderRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'setPostReminderRequest' when calling PostsApi->SetPostReminder");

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
            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
            localVarRequestOptions.Data = setPostReminderRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/users/{user_id}/posts/{post_id}/reminder", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetPostReminder", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set a post reminder Set a reminder for the user for the post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.  __Minimum server version__: 7.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="setPostReminderRequest">Target time for the reminder</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> SetPostReminderAsync(string userId, string postId, SetPostReminderRequest setPostReminderRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await SetPostReminderWithHttpInfoAsync(userId, postId, setPostReminderRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set a post reminder Set a reminder for the user for the post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in.  __Minimum server version__: 7.2 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="setPostReminderRequest">Target time for the reminder</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> SetPostReminderWithHttpInfoAsync(string userId, string postId, SetPostReminderRequest setPostReminderRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling PostsApi->SetPostReminder");

            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->SetPostReminder");

            // verify the required parameter 'setPostReminderRequest' is set
            if (setPostReminderRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'setPostReminderRequest' when calling PostsApi->SetPostReminder");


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
            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
            localVarRequestOptions.Data = setPostReminderRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/users/{user_id}/posts/{post_id}/reminder", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetPostReminder", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Mark as unread from a post. Mark a channel as being unread from a given post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the post for himself.  __Minimum server version__: 5.18 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <returns>ChannelUnreadAt</returns>
        public ChannelUnreadAt SetPostUnread(string userId, string postId)
        {
            MattermostClient.Net.Client.ApiResponse<ChannelUnreadAt> localVarResponse = SetPostUnreadWithHttpInfo(userId, postId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Mark as unread from a post. Mark a channel as being unread from a given post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the post for himself.  __Minimum server version__: 5.18 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <returns>ApiResponse of ChannelUnreadAt</returns>
        public MattermostClient.Net.Client.ApiResponse<ChannelUnreadAt> SetPostUnreadWithHttpInfo(string userId, string postId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling PostsApi->SetPostUnread");

            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->SetPostUnread");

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
            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<ChannelUnreadAt>("/api/v4/users/{user_id}/posts/{post_id}/set_unread", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetPostUnread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Mark as unread from a post. Mark a channel as being unread from a given post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the post for himself.  __Minimum server version__: 5.18 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ChannelUnreadAt</returns>
        public async System.Threading.Tasks.Task<ChannelUnreadAt> SetPostUnreadAsync(string userId, string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<ChannelUnreadAt> localVarResponse = await SetPostUnreadWithHttpInfoAsync(userId, postId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Mark as unread from a post. Mark a channel as being unread from a given post. ##### Permissions Must have &#x60;read_channel&#x60; permission for the channel the post is in or if the channel is public, have the &#x60;read_public_channels&#x60; permission for the team. Must have &#x60;edit_other_users&#x60; permission if the user is not the one marking the post for himself.  __Minimum server version__: 5.18 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ChannelUnreadAt)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<ChannelUnreadAt>> SetPostUnreadWithHttpInfoAsync(string userId, string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling PostsApi->SetPostUnread");

            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->SetPostUnread");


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
            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ChannelUnreadAt>("/api/v4/users/{user_id}/posts/{post_id}/set_unread", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetPostUnread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Unpin a post to the channel Unpin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK UnpinPost(string postId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = UnpinPostWithHttpInfo(postId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Unpin a post to the channel Unpin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> UnpinPostWithHttpInfo(string postId)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->UnpinPost");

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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/posts/{post_id}/unpin", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnpinPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Unpin a post to the channel Unpin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> UnpinPostAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await UnpinPostWithHttpInfoAsync(postId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Unpin a post to the channel Unpin a post to a channel it is in based from the provided post id string. ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission to the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">Post GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> UnpinPostWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->UnpinPost");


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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/posts/{post_id}/unpin", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnpinPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a post Update a post. Only the fields listed below are updatable, omitted fields will be treated as blank. ##### Permissions Must have &#x60;edit_post&#x60; permission for the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to update</param>
        /// <param name="updatePostRequest">Post object that is to be updated</param>
        /// <returns>Post</returns>
        public Post UpdatePost(string postId, UpdatePostRequest updatePostRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = UpdatePostWithHttpInfo(postId, updatePostRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a post Update a post. Only the fields listed below are updatable, omitted fields will be treated as blank. ##### Permissions Must have &#x60;edit_post&#x60; permission for the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to update</param>
        /// <param name="updatePostRequest">Post object that is to be updated</param>
        /// <returns>ApiResponse of Post</returns>
        public MattermostClient.Net.Client.ApiResponse<Post> UpdatePostWithHttpInfo(string postId, UpdatePostRequest updatePostRequest)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->UpdatePost");

            // verify the required parameter 'updatePostRequest' is set
            if (updatePostRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updatePostRequest' when calling PostsApi->UpdatePost");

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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
            localVarRequestOptions.Data = updatePostRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Post>("/api/v4/posts/{post_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdatePost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a post Update a post. Only the fields listed below are updatable, omitted fields will be treated as blank. ##### Permissions Must have &#x60;edit_post&#x60; permission for the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to update</param>
        /// <param name="updatePostRequest">Post object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        public async System.Threading.Tasks.Task<Post> UpdatePostAsync(string postId, UpdatePostRequest updatePostRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = await UpdatePostWithHttpInfoAsync(postId, updatePostRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a post Update a post. Only the fields listed below are updatable, omitted fields will be treated as blank. ##### Permissions Must have &#x60;edit_post&#x60; permission for the channel the post is in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">ID of the post to update</param>
        /// <param name="updatePostRequest">Post object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Post>> UpdatePostWithHttpInfoAsync(string postId, UpdatePostRequest updatePostRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling PostsApi->UpdatePost");

            // verify the required parameter 'updatePostRequest' is set
            if (updatePostRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updatePostRequest' when calling PostsApi->UpdatePost");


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

            localVarRequestOptions.PathParameters.Add("post_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(postId)); // path parameter
            localVarRequestOptions.Data = updatePostRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Post>("/api/v4/posts/{post_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdatePost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
