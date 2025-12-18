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
    public interface IContentFlaggingApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Get the system content flagging configuration
        /// </summary>
        /// <remarks>
        /// Returns the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ContentFlaggingConfig</returns>
        ContentFlaggingConfig ApiV4ContentFlaggingConfigGet();

        /// <summary>
        /// Get the system content flagging configuration
        /// </summary>
        /// <remarks>
        /// Returns the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of ContentFlaggingConfig</returns>
        ApiResponse<ContentFlaggingConfig> ApiV4ContentFlaggingConfigGetWithHttpInfo();
        /// <summary>
        /// Update the system content flagging configuration
        /// </summary>
        /// <remarks>
        /// Updates the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="contentFlaggingConfig"></param>
        /// <returns></returns>
        void ApiV4ContentFlaggingConfigPut(ContentFlaggingConfig contentFlaggingConfig);

        /// <summary>
        /// Update the system content flagging configuration
        /// </summary>
        /// <remarks>
        /// Updates the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="contentFlaggingConfig"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> ApiV4ContentFlaggingConfigPutWithHttpInfo(ContentFlaggingConfig contentFlaggingConfig);
        /// <summary>
        /// Get content flagging property fields
        /// </summary>
        /// <remarks>
        /// Returns the list of property fields that can be associated with content flagging reports. These fields are used for storing metadata about a post&#39;s flag. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Dictionary&lt;string, PropertyField&gt;</returns>
        Dictionary<string, PropertyField> ApiV4ContentFlaggingFieldsGet();

        /// <summary>
        /// Get content flagging property fields
        /// </summary>
        /// <remarks>
        /// Returns the list of property fields that can be associated with content flagging reports. These fields are used for storing metadata about a post&#39;s flag. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of Dictionary&lt;string, PropertyField&gt;</returns>
        ApiResponse<Dictionary<string, PropertyField>> ApiV4ContentFlaggingFieldsGetWithHttpInfo();
        /// <summary>
        /// Get content flagging configuration
        /// </summary>
        /// <remarks>
        /// Returns the configuration for content flagging, including the list of available reasons for flagging content. This data is used to gather details from the user when they flag content. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiV4ContentFlaggingFlagConfigGet200Response</returns>
        ApiV4ContentFlaggingFlagConfigGet200Response ApiV4ContentFlaggingFlagConfigGet();

        /// <summary>
        /// Get content flagging configuration
        /// </summary>
        /// <remarks>
        /// Returns the configuration for content flagging, including the list of available reasons for flagging content. This data is used to gather details from the user when they flag content. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of ApiV4ContentFlaggingFlagConfigGet200Response</returns>
        ApiResponse<ApiV4ContentFlaggingFlagConfigGet200Response> ApiV4ContentFlaggingFlagConfigGetWithHttpInfo();
        /// <summary>
        /// Assign a content reviewer to a flagged post
        /// </summary>
        /// <remarks>
        /// Assigns a content reviewer to a specific flagged post for review. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to assign a content reviewer to</param>
        /// <param name="contentReviewerId">The ID of the user to be assigned as the content reviewer for the post</param>
        /// <returns>StatusOK</returns>
        StatusOK ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPost(string postId, string contentReviewerId);

        /// <summary>
        /// Assign a content reviewer to a flagged post
        /// </summary>
        /// <remarks>
        /// Assigns a content reviewer to a specific flagged post for review. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to assign a content reviewer to</param>
        /// <param name="contentReviewerId">The ID of the user to be assigned as the content reviewer for the post</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPostWithHttpInfo(string postId, string contentReviewerId);
        /// <summary>
        /// Get content flagging property field values for a post
        /// </summary>
        /// <remarks>
        /// Returns the property field values associated with content flagging reports for a specific post. These values provide additional context about the flags on the post. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve property field values for</param>
        /// <returns>List&lt;PropertyValue&gt;</returns>
        List<PropertyValue> ApiV4ContentFlaggingPostPostIdFieldValuesGet(string postId);

        /// <summary>
        /// Get content flagging property field values for a post
        /// </summary>
        /// <remarks>
        /// Returns the property field values associated with content flagging reports for a specific post. These values provide additional context about the flags on the post. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve property field values for</param>
        /// <returns>ApiResponse of List&lt;PropertyValue&gt;</returns>
        ApiResponse<List<PropertyValue>> ApiV4ContentFlaggingPostPostIdFieldValuesGetWithHttpInfo(string postId);
        /// <summary>
        /// Flag a post
        /// </summary>
        /// <remarks>
        /// Flags a post with a reason and a comment. The user must have access to the channel to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be flagged</param>
        /// <param name="apiV4ContentFlaggingPostPostIdFlagPostRequest"></param>
        /// <returns>StatusOK</returns>
        StatusOK ApiV4ContentFlaggingPostPostIdFlagPost(string postId, ApiV4ContentFlaggingPostPostIdFlagPostRequest apiV4ContentFlaggingPostPostIdFlagPostRequest);

        /// <summary>
        /// Flag a post
        /// </summary>
        /// <remarks>
        /// Flags a post with a reason and a comment. The user must have access to the channel to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be flagged</param>
        /// <param name="apiV4ContentFlaggingPostPostIdFlagPostRequest"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> ApiV4ContentFlaggingPostPostIdFlagPostWithHttpInfo(string postId, ApiV4ContentFlaggingPostPostIdFlagPostRequest apiV4ContentFlaggingPostPostIdFlagPostRequest);
        /// <summary>
        /// Get a flagged post with all its content.
        /// </summary>
        /// <remarks>
        /// Returns the flagged post with all its data, even if it is soft-deleted. This endpoint is only accessible by content reviewers. A content reviewer can only fetch flagged posts from this API if the post is indeed flagged and they are a content reviewer of the post&#39;s team. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve</param>
        /// <returns>Post</returns>
        Post ApiV4ContentFlaggingPostPostIdGet(string postId);

        /// <summary>
        /// Get a flagged post with all its content.
        /// </summary>
        /// <remarks>
        /// Returns the flagged post with all its data, even if it is soft-deleted. This endpoint is only accessible by content reviewers. A content reviewer can only fetch flagged posts from this API if the post is indeed flagged and they are a content reviewer of the post&#39;s team. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve</param>
        /// <returns>ApiResponse of Post</returns>
        ApiResponse<Post> ApiV4ContentFlaggingPostPostIdGetWithHttpInfo(string postId);
        /// <summary>
        /// Keep a flagged post
        /// </summary>
        /// <remarks>
        /// Marks a flagged post as reviewed and keeps it in the system without any changes. This action is typically performed by content reviewers after they have reviewed the flagged content and determined that it does not violate any guidelines. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be kept</param>
        /// <returns>StatusOK</returns>
        StatusOK ApiV4ContentFlaggingPostPostIdKeepPut(string postId);

        /// <summary>
        /// Keep a flagged post
        /// </summary>
        /// <remarks>
        /// Marks a flagged post as reviewed and keeps it in the system without any changes. This action is typically performed by content reviewers after they have reviewed the flagged content and determined that it does not violate any guidelines. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be kept</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> ApiV4ContentFlaggingPostPostIdKeepPutWithHttpInfo(string postId);
        /// <summary>
        /// Remove a flagged post
        /// </summary>
        /// <remarks>
        /// Permanently removes a flagged post and all its associated contents from the system. This action is typically performed by content reviewers after they have reviewed the flagged content. This action is irreversible. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be removed</param>
        /// <returns>StatusOK</returns>
        StatusOK ApiV4ContentFlaggingPostPostIdRemovePut(string postId);

        /// <summary>
        /// Remove a flagged post
        /// </summary>
        /// <remarks>
        /// Permanently removes a flagged post and all its associated contents from the system. This action is typically performed by content reviewers after they have reviewed the flagged content. This action is irreversible. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be removed</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> ApiV4ContentFlaggingPostPostIdRemovePutWithHttpInfo(string postId);
        /// <summary>
        /// Search content reviewers in a team
        /// </summary>
        /// <remarks>
        /// Searches for content reviewers of a specific team based on a provided term. Only a content reviewer can access this endpoint.  An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to search for content reviewers for</param>
        /// <param name="term">The search term to filter content reviewers by</param>
        /// <returns>List&lt;User&gt;</returns>
        List<User> ApiV4ContentFlaggingTeamTeamIdReviewersSearchGet(string teamId, string term);

        /// <summary>
        /// Search content reviewers in a team
        /// </summary>
        /// <remarks>
        /// Searches for content reviewers of a specific team based on a provided term. Only a content reviewer can access this endpoint.  An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to search for content reviewers for</param>
        /// <param name="term">The search term to filter content reviewers by</param>
        /// <returns>ApiResponse of List&lt;User&gt;</returns>
        ApiResponse<List<User>> ApiV4ContentFlaggingTeamTeamIdReviewersSearchGetWithHttpInfo(string teamId, string term);
        /// <summary>
        /// Get content flagging status for a team
        /// </summary>
        /// <remarks>
        /// Returns the content flagging status for a specific team, indicating whether content flagging is enabled on the specified team or not. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to retrieve the content flagging status for</param>
        /// <returns>ApiV4ContentFlaggingTeamTeamIdStatusGet200Response</returns>
        ApiV4ContentFlaggingTeamTeamIdStatusGet200Response ApiV4ContentFlaggingTeamTeamIdStatusGet(string teamId);

        /// <summary>
        /// Get content flagging status for a team
        /// </summary>
        /// <remarks>
        /// Returns the content flagging status for a specific team, indicating whether content flagging is enabled on the specified team or not. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to retrieve the content flagging status for</param>
        /// <returns>ApiResponse of ApiV4ContentFlaggingTeamTeamIdStatusGet200Response</returns>
        ApiResponse<ApiV4ContentFlaggingTeamTeamIdStatusGet200Response> ApiV4ContentFlaggingTeamTeamIdStatusGetWithHttpInfo(string teamId);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IContentFlaggingApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Get the system content flagging configuration
        /// </summary>
        /// <remarks>
        /// Returns the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ContentFlaggingConfig</returns>
        System.Threading.Tasks.Task<ContentFlaggingConfig> ApiV4ContentFlaggingConfigGetAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get the system content flagging configuration
        /// </summary>
        /// <remarks>
        /// Returns the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ContentFlaggingConfig)</returns>
        System.Threading.Tasks.Task<ApiResponse<ContentFlaggingConfig>> ApiV4ContentFlaggingConfigGetWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update the system content flagging configuration
        /// </summary>
        /// <remarks>
        /// Updates the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="contentFlaggingConfig"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task ApiV4ContentFlaggingConfigPutAsync(ContentFlaggingConfig contentFlaggingConfig, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update the system content flagging configuration
        /// </summary>
        /// <remarks>
        /// Updates the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="contentFlaggingConfig"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> ApiV4ContentFlaggingConfigPutWithHttpInfoAsync(ContentFlaggingConfig contentFlaggingConfig, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get content flagging property fields
        /// </summary>
        /// <remarks>
        /// Returns the list of property fields that can be associated with content flagging reports. These fields are used for storing metadata about a post&#39;s flag. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dictionary&lt;string, PropertyField&gt;</returns>
        System.Threading.Tasks.Task<Dictionary<string, PropertyField>> ApiV4ContentFlaggingFieldsGetAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get content flagging property fields
        /// </summary>
        /// <remarks>
        /// Returns the list of property fields that can be associated with content flagging reports. These fields are used for storing metadata about a post&#39;s flag. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dictionary&lt;string, PropertyField&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<Dictionary<string, PropertyField>>> ApiV4ContentFlaggingFieldsGetWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get content flagging configuration
        /// </summary>
        /// <remarks>
        /// Returns the configuration for content flagging, including the list of available reasons for flagging content. This data is used to gather details from the user when they flag content. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiV4ContentFlaggingFlagConfigGet200Response</returns>
        System.Threading.Tasks.Task<ApiV4ContentFlaggingFlagConfigGet200Response> ApiV4ContentFlaggingFlagConfigGetAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get content flagging configuration
        /// </summary>
        /// <remarks>
        /// Returns the configuration for content flagging, including the list of available reasons for flagging content. This data is used to gather details from the user when they flag content. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ApiV4ContentFlaggingFlagConfigGet200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<ApiV4ContentFlaggingFlagConfigGet200Response>> ApiV4ContentFlaggingFlagConfigGetWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Assign a content reviewer to a flagged post
        /// </summary>
        /// <remarks>
        /// Assigns a content reviewer to a specific flagged post for review. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to assign a content reviewer to</param>
        /// <param name="contentReviewerId">The ID of the user to be assigned as the content reviewer for the post</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPostAsync(string postId, string contentReviewerId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Assign a content reviewer to a flagged post
        /// </summary>
        /// <remarks>
        /// Assigns a content reviewer to a specific flagged post for review. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to assign a content reviewer to</param>
        /// <param name="contentReviewerId">The ID of the user to be assigned as the content reviewer for the post</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPostWithHttpInfoAsync(string postId, string contentReviewerId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get content flagging property field values for a post
        /// </summary>
        /// <remarks>
        /// Returns the property field values associated with content flagging reports for a specific post. These values provide additional context about the flags on the post. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve property field values for</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PropertyValue&gt;</returns>
        System.Threading.Tasks.Task<List<PropertyValue>> ApiV4ContentFlaggingPostPostIdFieldValuesGetAsync(string postId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get content flagging property field values for a post
        /// </summary>
        /// <remarks>
        /// Returns the property field values associated with content flagging reports for a specific post. These values provide additional context about the flags on the post. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve property field values for</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PropertyValue&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<PropertyValue>>> ApiV4ContentFlaggingPostPostIdFieldValuesGetWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Flag a post
        /// </summary>
        /// <remarks>
        /// Flags a post with a reason and a comment. The user must have access to the channel to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be flagged</param>
        /// <param name="apiV4ContentFlaggingPostPostIdFlagPostRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> ApiV4ContentFlaggingPostPostIdFlagPostAsync(string postId, ApiV4ContentFlaggingPostPostIdFlagPostRequest apiV4ContentFlaggingPostPostIdFlagPostRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Flag a post
        /// </summary>
        /// <remarks>
        /// Flags a post with a reason and a comment. The user must have access to the channel to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be flagged</param>
        /// <param name="apiV4ContentFlaggingPostPostIdFlagPostRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> ApiV4ContentFlaggingPostPostIdFlagPostWithHttpInfoAsync(string postId, ApiV4ContentFlaggingPostPostIdFlagPostRequest apiV4ContentFlaggingPostPostIdFlagPostRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a flagged post with all its content.
        /// </summary>
        /// <remarks>
        /// Returns the flagged post with all its data, even if it is soft-deleted. This endpoint is only accessible by content reviewers. A content reviewer can only fetch flagged posts from this API if the post is indeed flagged and they are a content reviewer of the post&#39;s team. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        System.Threading.Tasks.Task<Post> ApiV4ContentFlaggingPostPostIdGetAsync(string postId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a flagged post with all its content.
        /// </summary>
        /// <remarks>
        /// Returns the flagged post with all its data, even if it is soft-deleted. This endpoint is only accessible by content reviewers. A content reviewer can only fetch flagged posts from this API if the post is indeed flagged and they are a content reviewer of the post&#39;s team. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        System.Threading.Tasks.Task<ApiResponse<Post>> ApiV4ContentFlaggingPostPostIdGetWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Keep a flagged post
        /// </summary>
        /// <remarks>
        /// Marks a flagged post as reviewed and keeps it in the system without any changes. This action is typically performed by content reviewers after they have reviewed the flagged content and determined that it does not violate any guidelines. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be kept</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> ApiV4ContentFlaggingPostPostIdKeepPutAsync(string postId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Keep a flagged post
        /// </summary>
        /// <remarks>
        /// Marks a flagged post as reviewed and keeps it in the system without any changes. This action is typically performed by content reviewers after they have reviewed the flagged content and determined that it does not violate any guidelines. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be kept</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> ApiV4ContentFlaggingPostPostIdKeepPutWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Remove a flagged post
        /// </summary>
        /// <remarks>
        /// Permanently removes a flagged post and all its associated contents from the system. This action is typically performed by content reviewers after they have reviewed the flagged content. This action is irreversible. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be removed</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> ApiV4ContentFlaggingPostPostIdRemovePutAsync(string postId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove a flagged post
        /// </summary>
        /// <remarks>
        /// Permanently removes a flagged post and all its associated contents from the system. This action is typically performed by content reviewers after they have reviewed the flagged content. This action is irreversible. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be removed</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> ApiV4ContentFlaggingPostPostIdRemovePutWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search content reviewers in a team
        /// </summary>
        /// <remarks>
        /// Searches for content reviewers of a specific team based on a provided term. Only a content reviewer can access this endpoint.  An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to search for content reviewers for</param>
        /// <param name="term">The search term to filter content reviewers by</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;User&gt;</returns>
        System.Threading.Tasks.Task<List<User>> ApiV4ContentFlaggingTeamTeamIdReviewersSearchGetAsync(string teamId, string term, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search content reviewers in a team
        /// </summary>
        /// <remarks>
        /// Searches for content reviewers of a specific team based on a provided term. Only a content reviewer can access this endpoint.  An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to search for content reviewers for</param>
        /// <param name="term">The search term to filter content reviewers by</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;User&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<User>>> ApiV4ContentFlaggingTeamTeamIdReviewersSearchGetWithHttpInfoAsync(string teamId, string term, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get content flagging status for a team
        /// </summary>
        /// <remarks>
        /// Returns the content flagging status for a specific team, indicating whether content flagging is enabled on the specified team or not. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to retrieve the content flagging status for</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiV4ContentFlaggingTeamTeamIdStatusGet200Response</returns>
        System.Threading.Tasks.Task<ApiV4ContentFlaggingTeamTeamIdStatusGet200Response> ApiV4ContentFlaggingTeamTeamIdStatusGetAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get content flagging status for a team
        /// </summary>
        /// <remarks>
        /// Returns the content flagging status for a specific team, indicating whether content flagging is enabled on the specified team or not. An enterprise advanced license is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to retrieve the content flagging status for</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ApiV4ContentFlaggingTeamTeamIdStatusGet200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<ApiV4ContentFlaggingTeamTeamIdStatusGet200Response>> ApiV4ContentFlaggingTeamTeamIdStatusGetWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IContentFlaggingApi : IContentFlaggingApiSync, IContentFlaggingApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class ContentFlaggingApi : IDisposable, IContentFlaggingApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentFlaggingApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public ContentFlaggingApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentFlaggingApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public ContentFlaggingApi(string basePath)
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
        /// Initializes a new instance of the <see cref="ContentFlaggingApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public ContentFlaggingApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="ContentFlaggingApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public ContentFlaggingApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentFlaggingApi"/> class.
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
        public ContentFlaggingApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ContentFlaggingApi"/> class using Configuration object.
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
        public ContentFlaggingApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ContentFlaggingApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public ContentFlaggingApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Get the system content flagging configuration Returns the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ContentFlaggingConfig</returns>
        public ContentFlaggingConfig ApiV4ContentFlaggingConfigGet()
        {
            MattermostClient.Net.Client.ApiResponse<ContentFlaggingConfig> localVarResponse = ApiV4ContentFlaggingConfigGetWithHttpInfo();
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the system content flagging configuration Returns the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of ContentFlaggingConfig</returns>
        public MattermostClient.Net.Client.ApiResponse<ContentFlaggingConfig> ApiV4ContentFlaggingConfigGetWithHttpInfo()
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
            var localVarResponse = this.Client.Get<ContentFlaggingConfig>("/api/v4/content_flagging/config", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingConfigGet", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the system content flagging configuration Returns the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ContentFlaggingConfig</returns>
        public async System.Threading.Tasks.Task<ContentFlaggingConfig> ApiV4ContentFlaggingConfigGetAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<ContentFlaggingConfig> localVarResponse = await ApiV4ContentFlaggingConfigGetWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the system content flagging configuration Returns the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ContentFlaggingConfig)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<ContentFlaggingConfig>> ApiV4ContentFlaggingConfigGetWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<ContentFlaggingConfig>("/api/v4/content_flagging/config", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingConfigGet", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update the system content flagging configuration Updates the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="contentFlaggingConfig"></param>
        /// <returns></returns>
        public void ApiV4ContentFlaggingConfigPut(ContentFlaggingConfig contentFlaggingConfig)
        {
            ApiV4ContentFlaggingConfigPutWithHttpInfo(contentFlaggingConfig);
        }

        /// <summary>
        /// Update the system content flagging configuration Updates the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="contentFlaggingConfig"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> ApiV4ContentFlaggingConfigPutWithHttpInfo(ContentFlaggingConfig contentFlaggingConfig)
        {
            // verify the required parameter 'contentFlaggingConfig' is set
            if (contentFlaggingConfig == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'contentFlaggingConfig' when calling ContentFlaggingApi->ApiV4ContentFlaggingConfigPut");

            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
            };

            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = contentFlaggingConfig;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Object>("/api/v4/content_flagging/config", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingConfigPut", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update the system content flagging configuration Updates the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="contentFlaggingConfig"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task ApiV4ContentFlaggingConfigPutAsync(ContentFlaggingConfig contentFlaggingConfig, System.Threading.CancellationToken cancellationToken = default)
        {
            await ApiV4ContentFlaggingConfigPutWithHttpInfoAsync(contentFlaggingConfig, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Update the system content flagging configuration Updates the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="contentFlaggingConfig"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> ApiV4ContentFlaggingConfigPutWithHttpInfoAsync(ContentFlaggingConfig contentFlaggingConfig, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'contentFlaggingConfig' is set
            if (contentFlaggingConfig == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'contentFlaggingConfig' when calling ContentFlaggingApi->ApiV4ContentFlaggingConfigPut");


            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
            };


            var localVarContentType = MattermostClient.Net.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = MattermostClient.Net.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = contentFlaggingConfig;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/api/v4/content_flagging/config", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingConfigPut", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get content flagging property fields Returns the list of property fields that can be associated with content flagging reports. These fields are used for storing metadata about a post&#39;s flag. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Dictionary&lt;string, PropertyField&gt;</returns>
        public Dictionary<string, PropertyField> ApiV4ContentFlaggingFieldsGet()
        {
            MattermostClient.Net.Client.ApiResponse<Dictionary<string, PropertyField>> localVarResponse = ApiV4ContentFlaggingFieldsGetWithHttpInfo();
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get content flagging property fields Returns the list of property fields that can be associated with content flagging reports. These fields are used for storing metadata about a post&#39;s flag. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of Dictionary&lt;string, PropertyField&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<Dictionary<string, PropertyField>> ApiV4ContentFlaggingFieldsGetWithHttpInfo()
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
            var localVarResponse = this.Client.Get<Dictionary<string, PropertyField>>("/api/v4/content_flagging/fields", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingFieldsGet", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get content flagging property fields Returns the list of property fields that can be associated with content flagging reports. These fields are used for storing metadata about a post&#39;s flag. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dictionary&lt;string, PropertyField&gt;</returns>
        public async System.Threading.Tasks.Task<Dictionary<string, PropertyField>> ApiV4ContentFlaggingFieldsGetAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Dictionary<string, PropertyField>> localVarResponse = await ApiV4ContentFlaggingFieldsGetWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get content flagging property fields Returns the list of property fields that can be associated with content flagging reports. These fields are used for storing metadata about a post&#39;s flag. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dictionary&lt;string, PropertyField&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Dictionary<string, PropertyField>>> ApiV4ContentFlaggingFieldsGetWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<Dictionary<string, PropertyField>>("/api/v4/content_flagging/fields", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingFieldsGet", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get content flagging configuration Returns the configuration for content flagging, including the list of available reasons for flagging content. This data is used to gather details from the user when they flag content. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiV4ContentFlaggingFlagConfigGet200Response</returns>
        public ApiV4ContentFlaggingFlagConfigGet200Response ApiV4ContentFlaggingFlagConfigGet()
        {
            MattermostClient.Net.Client.ApiResponse<ApiV4ContentFlaggingFlagConfigGet200Response> localVarResponse = ApiV4ContentFlaggingFlagConfigGetWithHttpInfo();
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get content flagging configuration Returns the configuration for content flagging, including the list of available reasons for flagging content. This data is used to gather details from the user when they flag content. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of ApiV4ContentFlaggingFlagConfigGet200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<ApiV4ContentFlaggingFlagConfigGet200Response> ApiV4ContentFlaggingFlagConfigGetWithHttpInfo()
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
            var localVarResponse = this.Client.Get<ApiV4ContentFlaggingFlagConfigGet200Response>("/api/v4/content_flagging/flag/config", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingFlagConfigGet", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get content flagging configuration Returns the configuration for content flagging, including the list of available reasons for flagging content. This data is used to gather details from the user when they flag content. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiV4ContentFlaggingFlagConfigGet200Response</returns>
        public async System.Threading.Tasks.Task<ApiV4ContentFlaggingFlagConfigGet200Response> ApiV4ContentFlaggingFlagConfigGetAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<ApiV4ContentFlaggingFlagConfigGet200Response> localVarResponse = await ApiV4ContentFlaggingFlagConfigGetWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get content flagging configuration Returns the configuration for content flagging, including the list of available reasons for flagging content. This data is used to gather details from the user when they flag content. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ApiV4ContentFlaggingFlagConfigGet200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<ApiV4ContentFlaggingFlagConfigGet200Response>> ApiV4ContentFlaggingFlagConfigGetWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<ApiV4ContentFlaggingFlagConfigGet200Response>("/api/v4/content_flagging/flag/config", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingFlagConfigGet", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Assign a content reviewer to a flagged post Assigns a content reviewer to a specific flagged post for review. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to assign a content reviewer to</param>
        /// <param name="contentReviewerId">The ID of the user to be assigned as the content reviewer for the post</param>
        /// <returns>StatusOK</returns>
        public StatusOK ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPost(string postId, string contentReviewerId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPostWithHttpInfo(postId, contentReviewerId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Assign a content reviewer to a flagged post Assigns a content reviewer to a specific flagged post for review. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to assign a content reviewer to</param>
        /// <param name="contentReviewerId">The ID of the user to be assigned as the content reviewer for the post</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPostWithHttpInfo(string postId, string contentReviewerId)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPost");

            // verify the required parameter 'contentReviewerId' is set
            if (contentReviewerId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'contentReviewerId' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPost");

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
            localVarRequestOptions.PathParameters.Add("content_reviewer_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(contentReviewerId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/content_flagging/post/{post_id}/assign/{content_reviewer_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Assign a content reviewer to a flagged post Assigns a content reviewer to a specific flagged post for review. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to assign a content reviewer to</param>
        /// <param name="contentReviewerId">The ID of the user to be assigned as the content reviewer for the post</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPostAsync(string postId, string contentReviewerId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPostWithHttpInfoAsync(postId, contentReviewerId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Assign a content reviewer to a flagged post Assigns a content reviewer to a specific flagged post for review. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to assign a content reviewer to</param>
        /// <param name="contentReviewerId">The ID of the user to be assigned as the content reviewer for the post</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPostWithHttpInfoAsync(string postId, string contentReviewerId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPost");

            // verify the required parameter 'contentReviewerId' is set
            if (contentReviewerId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'contentReviewerId' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPost");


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
            localVarRequestOptions.PathParameters.Add("content_reviewer_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(contentReviewerId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/content_flagging/post/{post_id}/assign/{content_reviewer_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get content flagging property field values for a post Returns the property field values associated with content flagging reports for a specific post. These values provide additional context about the flags on the post. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve property field values for</param>
        /// <returns>List&lt;PropertyValue&gt;</returns>
        public List<PropertyValue> ApiV4ContentFlaggingPostPostIdFieldValuesGet(string postId)
        {
            MattermostClient.Net.Client.ApiResponse<List<PropertyValue>> localVarResponse = ApiV4ContentFlaggingPostPostIdFieldValuesGetWithHttpInfo(postId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get content flagging property field values for a post Returns the property field values associated with content flagging reports for a specific post. These values provide additional context about the flags on the post. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve property field values for</param>
        /// <returns>ApiResponse of List&lt;PropertyValue&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<PropertyValue>> ApiV4ContentFlaggingPostPostIdFieldValuesGetWithHttpInfo(string postId)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdFieldValuesGet");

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
            var localVarResponse = this.Client.Get<List<PropertyValue>>("/api/v4/content_flagging/post/{post_id}/field_values", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingPostPostIdFieldValuesGet", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get content flagging property field values for a post Returns the property field values associated with content flagging reports for a specific post. These values provide additional context about the flags on the post. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve property field values for</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PropertyValue&gt;</returns>
        public async System.Threading.Tasks.Task<List<PropertyValue>> ApiV4ContentFlaggingPostPostIdFieldValuesGetAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<PropertyValue>> localVarResponse = await ApiV4ContentFlaggingPostPostIdFieldValuesGetWithHttpInfoAsync(postId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get content flagging property field values for a post Returns the property field values associated with content flagging reports for a specific post. These values provide additional context about the flags on the post. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve property field values for</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PropertyValue&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<PropertyValue>>> ApiV4ContentFlaggingPostPostIdFieldValuesGetWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdFieldValuesGet");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<PropertyValue>>("/api/v4/content_flagging/post/{post_id}/field_values", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingPostPostIdFieldValuesGet", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Flag a post Flags a post with a reason and a comment. The user must have access to the channel to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be flagged</param>
        /// <param name="apiV4ContentFlaggingPostPostIdFlagPostRequest"></param>
        /// <returns>StatusOK</returns>
        public StatusOK ApiV4ContentFlaggingPostPostIdFlagPost(string postId, ApiV4ContentFlaggingPostPostIdFlagPostRequest apiV4ContentFlaggingPostPostIdFlagPostRequest)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = ApiV4ContentFlaggingPostPostIdFlagPostWithHttpInfo(postId, apiV4ContentFlaggingPostPostIdFlagPostRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Flag a post Flags a post with a reason and a comment. The user must have access to the channel to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be flagged</param>
        /// <param name="apiV4ContentFlaggingPostPostIdFlagPostRequest"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> ApiV4ContentFlaggingPostPostIdFlagPostWithHttpInfo(string postId, ApiV4ContentFlaggingPostPostIdFlagPostRequest apiV4ContentFlaggingPostPostIdFlagPostRequest)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdFlagPost");

            // verify the required parameter 'apiV4ContentFlaggingPostPostIdFlagPostRequest' is set
            if (apiV4ContentFlaggingPostPostIdFlagPostRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'apiV4ContentFlaggingPostPostIdFlagPostRequest' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdFlagPost");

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
            localVarRequestOptions.Data = apiV4ContentFlaggingPostPostIdFlagPostRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/content_flagging/post/{post_id}/flag", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingPostPostIdFlagPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Flag a post Flags a post with a reason and a comment. The user must have access to the channel to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be flagged</param>
        /// <param name="apiV4ContentFlaggingPostPostIdFlagPostRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> ApiV4ContentFlaggingPostPostIdFlagPostAsync(string postId, ApiV4ContentFlaggingPostPostIdFlagPostRequest apiV4ContentFlaggingPostPostIdFlagPostRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await ApiV4ContentFlaggingPostPostIdFlagPostWithHttpInfoAsync(postId, apiV4ContentFlaggingPostPostIdFlagPostRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Flag a post Flags a post with a reason and a comment. The user must have access to the channel to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be flagged</param>
        /// <param name="apiV4ContentFlaggingPostPostIdFlagPostRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> ApiV4ContentFlaggingPostPostIdFlagPostWithHttpInfoAsync(string postId, ApiV4ContentFlaggingPostPostIdFlagPostRequest apiV4ContentFlaggingPostPostIdFlagPostRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdFlagPost");

            // verify the required parameter 'apiV4ContentFlaggingPostPostIdFlagPostRequest' is set
            if (apiV4ContentFlaggingPostPostIdFlagPostRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'apiV4ContentFlaggingPostPostIdFlagPostRequest' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdFlagPost");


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
            localVarRequestOptions.Data = apiV4ContentFlaggingPostPostIdFlagPostRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/content_flagging/post/{post_id}/flag", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingPostPostIdFlagPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a flagged post with all its content. Returns the flagged post with all its data, even if it is soft-deleted. This endpoint is only accessible by content reviewers. A content reviewer can only fetch flagged posts from this API if the post is indeed flagged and they are a content reviewer of the post&#39;s team. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve</param>
        /// <returns>Post</returns>
        public Post ApiV4ContentFlaggingPostPostIdGet(string postId)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = ApiV4ContentFlaggingPostPostIdGetWithHttpInfo(postId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a flagged post with all its content. Returns the flagged post with all its data, even if it is soft-deleted. This endpoint is only accessible by content reviewers. A content reviewer can only fetch flagged posts from this API if the post is indeed flagged and they are a content reviewer of the post&#39;s team. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve</param>
        /// <returns>ApiResponse of Post</returns>
        public MattermostClient.Net.Client.ApiResponse<Post> ApiV4ContentFlaggingPostPostIdGetWithHttpInfo(string postId)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdGet");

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
            var localVarResponse = this.Client.Get<Post>("/api/v4/content_flagging/post/{post_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingPostPostIdGet", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a flagged post with all its content. Returns the flagged post with all its data, even if it is soft-deleted. This endpoint is only accessible by content reviewers. A content reviewer can only fetch flagged posts from this API if the post is indeed flagged and they are a content reviewer of the post&#39;s team. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Post</returns>
        public async System.Threading.Tasks.Task<Post> ApiV4ContentFlaggingPostPostIdGetAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Post> localVarResponse = await ApiV4ContentFlaggingPostPostIdGetWithHttpInfoAsync(postId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a flagged post with all its content. Returns the flagged post with all its data, even if it is soft-deleted. This endpoint is only accessible by content reviewers. A content reviewer can only fetch flagged posts from this API if the post is indeed flagged and they are a content reviewer of the post&#39;s team. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to retrieve</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Post)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Post>> ApiV4ContentFlaggingPostPostIdGetWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdGet");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<Post>("/api/v4/content_flagging/post/{post_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingPostPostIdGet", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Keep a flagged post Marks a flagged post as reviewed and keeps it in the system without any changes. This action is typically performed by content reviewers after they have reviewed the flagged content and determined that it does not violate any guidelines. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be kept</param>
        /// <returns>StatusOK</returns>
        public StatusOK ApiV4ContentFlaggingPostPostIdKeepPut(string postId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = ApiV4ContentFlaggingPostPostIdKeepPutWithHttpInfo(postId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Keep a flagged post Marks a flagged post as reviewed and keeps it in the system without any changes. This action is typically performed by content reviewers after they have reviewed the flagged content and determined that it does not violate any guidelines. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be kept</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> ApiV4ContentFlaggingPostPostIdKeepPutWithHttpInfo(string postId)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdKeepPut");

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
            var localVarResponse = this.Client.Put<StatusOK>("/api/v4/content_flagging/post/{post_id}/keep", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingPostPostIdKeepPut", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Keep a flagged post Marks a flagged post as reviewed and keeps it in the system without any changes. This action is typically performed by content reviewers after they have reviewed the flagged content and determined that it does not violate any guidelines. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be kept</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> ApiV4ContentFlaggingPostPostIdKeepPutAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await ApiV4ContentFlaggingPostPostIdKeepPutWithHttpInfoAsync(postId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Keep a flagged post Marks a flagged post as reviewed and keeps it in the system without any changes. This action is typically performed by content reviewers after they have reviewed the flagged content and determined that it does not violate any guidelines. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be kept</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> ApiV4ContentFlaggingPostPostIdKeepPutWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdKeepPut");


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

            var localVarResponse = await this.AsynchronousClient.PutAsync<StatusOK>("/api/v4/content_flagging/post/{post_id}/keep", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingPostPostIdKeepPut", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Remove a flagged post Permanently removes a flagged post and all its associated contents from the system. This action is typically performed by content reviewers after they have reviewed the flagged content. This action is irreversible. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be removed</param>
        /// <returns>StatusOK</returns>
        public StatusOK ApiV4ContentFlaggingPostPostIdRemovePut(string postId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = ApiV4ContentFlaggingPostPostIdRemovePutWithHttpInfo(postId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove a flagged post Permanently removes a flagged post and all its associated contents from the system. This action is typically performed by content reviewers after they have reviewed the flagged content. This action is irreversible. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be removed</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> ApiV4ContentFlaggingPostPostIdRemovePutWithHttpInfo(string postId)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdRemovePut");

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
            var localVarResponse = this.Client.Put<StatusOK>("/api/v4/content_flagging/post/{post_id}/remove", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingPostPostIdRemovePut", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Remove a flagged post Permanently removes a flagged post and all its associated contents from the system. This action is typically performed by content reviewers after they have reviewed the flagged content. This action is irreversible. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be removed</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> ApiV4ContentFlaggingPostPostIdRemovePutAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await ApiV4ContentFlaggingPostPostIdRemovePutWithHttpInfoAsync(postId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove a flagged post Permanently removes a flagged post and all its associated contents from the system. This action is typically performed by content reviewers after they have reviewed the flagged content. This action is irreversible. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="postId">The ID of the post to be removed</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> ApiV4ContentFlaggingPostPostIdRemovePutWithHttpInfoAsync(string postId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'postId' is set
            if (postId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'postId' when calling ContentFlaggingApi->ApiV4ContentFlaggingPostPostIdRemovePut");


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

            var localVarResponse = await this.AsynchronousClient.PutAsync<StatusOK>("/api/v4/content_flagging/post/{post_id}/remove", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingPostPostIdRemovePut", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search content reviewers in a team Searches for content reviewers of a specific team based on a provided term. Only a content reviewer can access this endpoint.  An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to search for content reviewers for</param>
        /// <param name="term">The search term to filter content reviewers by</param>
        /// <returns>List&lt;User&gt;</returns>
        public List<User> ApiV4ContentFlaggingTeamTeamIdReviewersSearchGet(string teamId, string term)
        {
            MattermostClient.Net.Client.ApiResponse<List<User>> localVarResponse = ApiV4ContentFlaggingTeamTeamIdReviewersSearchGetWithHttpInfo(teamId, term);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search content reviewers in a team Searches for content reviewers of a specific team based on a provided term. Only a content reviewer can access this endpoint.  An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to search for content reviewers for</param>
        /// <param name="term">The search term to filter content reviewers by</param>
        /// <returns>ApiResponse of List&lt;User&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<User>> ApiV4ContentFlaggingTeamTeamIdReviewersSearchGetWithHttpInfo(string teamId, string term)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ContentFlaggingApi->ApiV4ContentFlaggingTeamTeamIdReviewersSearchGet");

            // verify the required parameter 'term' is set
            if (term == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'term' when calling ContentFlaggingApi->ApiV4ContentFlaggingTeamTeamIdReviewersSearchGet");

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
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "term", term));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<User>>("/api/v4/content_flagging/team/{team_id}/reviewers/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingTeamTeamIdReviewersSearchGet", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search content reviewers in a team Searches for content reviewers of a specific team based on a provided term. Only a content reviewer can access this endpoint.  An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to search for content reviewers for</param>
        /// <param name="term">The search term to filter content reviewers by</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;User&gt;</returns>
        public async System.Threading.Tasks.Task<List<User>> ApiV4ContentFlaggingTeamTeamIdReviewersSearchGetAsync(string teamId, string term, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<User>> localVarResponse = await ApiV4ContentFlaggingTeamTeamIdReviewersSearchGetWithHttpInfoAsync(teamId, term, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search content reviewers in a team Searches for content reviewers of a specific team based on a provided term. Only a content reviewer can access this endpoint.  An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to search for content reviewers for</param>
        /// <param name="term">The search term to filter content reviewers by</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;User&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<User>>> ApiV4ContentFlaggingTeamTeamIdReviewersSearchGetWithHttpInfoAsync(string teamId, string term, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ContentFlaggingApi->ApiV4ContentFlaggingTeamTeamIdReviewersSearchGet");

            // verify the required parameter 'term' is set
            if (term == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'term' when calling ContentFlaggingApi->ApiV4ContentFlaggingTeamTeamIdReviewersSearchGet");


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
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "term", term));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<User>>("/api/v4/content_flagging/team/{team_id}/reviewers/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingTeamTeamIdReviewersSearchGet", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get content flagging status for a team Returns the content flagging status for a specific team, indicating whether content flagging is enabled on the specified team or not. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to retrieve the content flagging status for</param>
        /// <returns>ApiV4ContentFlaggingTeamTeamIdStatusGet200Response</returns>
        public ApiV4ContentFlaggingTeamTeamIdStatusGet200Response ApiV4ContentFlaggingTeamTeamIdStatusGet(string teamId)
        {
            MattermostClient.Net.Client.ApiResponse<ApiV4ContentFlaggingTeamTeamIdStatusGet200Response> localVarResponse = ApiV4ContentFlaggingTeamTeamIdStatusGetWithHttpInfo(teamId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get content flagging status for a team Returns the content flagging status for a specific team, indicating whether content flagging is enabled on the specified team or not. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to retrieve the content flagging status for</param>
        /// <returns>ApiResponse of ApiV4ContentFlaggingTeamTeamIdStatusGet200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<ApiV4ContentFlaggingTeamTeamIdStatusGet200Response> ApiV4ContentFlaggingTeamTeamIdStatusGetWithHttpInfo(string teamId)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ContentFlaggingApi->ApiV4ContentFlaggingTeamTeamIdStatusGet");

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

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<ApiV4ContentFlaggingTeamTeamIdStatusGet200Response>("/api/v4/content_flagging/team/{team_id}/status", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingTeamTeamIdStatusGet", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get content flagging status for a team Returns the content flagging status for a specific team, indicating whether content flagging is enabled on the specified team or not. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to retrieve the content flagging status for</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiV4ContentFlaggingTeamTeamIdStatusGet200Response</returns>
        public async System.Threading.Tasks.Task<ApiV4ContentFlaggingTeamTeamIdStatusGet200Response> ApiV4ContentFlaggingTeamTeamIdStatusGetAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<ApiV4ContentFlaggingTeamTeamIdStatusGet200Response> localVarResponse = await ApiV4ContentFlaggingTeamTeamIdStatusGetWithHttpInfoAsync(teamId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get content flagging status for a team Returns the content flagging status for a specific team, indicating whether content flagging is enabled on the specified team or not. An enterprise advanced license is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">The ID of the team to retrieve the content flagging status for</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ApiV4ContentFlaggingTeamTeamIdStatusGet200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<ApiV4ContentFlaggingTeamTeamIdStatusGet200Response>> ApiV4ContentFlaggingTeamTeamIdStatusGetWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ContentFlaggingApi->ApiV4ContentFlaggingTeamTeamIdStatusGet");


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

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<ApiV4ContentFlaggingTeamTeamIdStatusGet200Response>("/api/v4/content_flagging/team/{team_id}/status", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ApiV4ContentFlaggingTeamTeamIdStatusGet", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
