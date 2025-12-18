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
    public interface IReportsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Get posts for reporting and compliance purposes using cursor-based pagination
        /// </summary>
        /// <remarks>
        /// Get posts from a specific channel for reporting, compliance, and auditing purposes. This endpoint uses cursor-based pagination to efficiently retrieve large datasets. The cursor is an opaque, base64-encoded token that contains all pagination state. Clients should treat the cursor as an opaque string and pass it back unchanged. When a cursor is provided, query parameters from the initial request are embedded in the cursor and take precedence over request body parameters. ##### Permissions Requires &#x60;manage_system&#x60; permission (system admin only). ##### License Requires an Enterprise license (or higher). ##### Features - Cursor-based pagination for efficient large dataset retrieval - Support for both create_at and update_at time fields - Ascending or descending sort order - Time range filtering with optional end_time - Include/exclude deleted posts - Exclude system posts (any type starting with \&quot;system_\&quot;) - Optional metadata enrichment (file info, reactions, emojis, priority, acknowledgements) 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPostsForReportingRequest"></param>
        /// <returns>GetPostsForReporting200Response</returns>
        GetPostsForReporting200Response GetPostsForReporting(GetPostsForReportingRequest getPostsForReportingRequest);

        /// <summary>
        /// Get posts for reporting and compliance purposes using cursor-based pagination
        /// </summary>
        /// <remarks>
        /// Get posts from a specific channel for reporting, compliance, and auditing purposes. This endpoint uses cursor-based pagination to efficiently retrieve large datasets. The cursor is an opaque, base64-encoded token that contains all pagination state. Clients should treat the cursor as an opaque string and pass it back unchanged. When a cursor is provided, query parameters from the initial request are embedded in the cursor and take precedence over request body parameters. ##### Permissions Requires &#x60;manage_system&#x60; permission (system admin only). ##### License Requires an Enterprise license (or higher). ##### Features - Cursor-based pagination for efficient large dataset retrieval - Support for both create_at and update_at time fields - Ascending or descending sort order - Time range filtering with optional end_time - Include/exclude deleted posts - Exclude system posts (any type starting with \&quot;system_\&quot;) - Optional metadata enrichment (file info, reactions, emojis, priority, acknowledgements) 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPostsForReportingRequest"></param>
        /// <returns>ApiResponse of GetPostsForReporting200Response</returns>
        ApiResponse<GetPostsForReporting200Response> GetPostsForReportingWithHttpInfo(GetPostsForReportingRequest getPostsForReportingRequest);
        /// <summary>
        /// Gets the full count of users that match the filter.
        /// </summary>
        /// <remarks>
        /// Get the full count of users admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <returns>decimal</returns>
        decimal GetUserCountForReporting(string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default);

        /// <summary>
        /// Gets the full count of users that match the filter.
        /// </summary>
        /// <remarks>
        /// Get the full count of users admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <returns>ApiResponse of decimal</returns>
        ApiResponse<decimal> GetUserCountForReportingWithHttpInfo(string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default);
        /// <summary>
        /// Get a list of paged and sorted users for admin reporting purposes
        /// </summary>
        /// <remarks>
        /// Get a list of paged users for admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="sortColumn">The column to sort the users by. Must be one of (\&quot;CreateAt\&quot;, \&quot;Username\&quot;, \&quot;FirstName\&quot;, \&quot;LastName\&quot;, \&quot;Nickname\&quot;, \&quot;Email\&quot;) or the API will return an error. (optional, default to &quot;Username&quot;)</param>
        /// <param name="direction">The direction to accept paging values from. Will return values ahead of the cursor if \&quot;prev\&quot;, and below the cursor if \&quot;next\&quot;. Default is \&quot;next\&quot;. (optional, default to &quot;next&quot;)</param>
        /// <param name="sortDirection">The sorting direction. Must be one of (\&quot;asc\&quot;, \&quot;desc\&quot;). Will default to &#39;asc&#39; if not specified or the input is invalid. (optional, default to &quot;asc&quot;)</param>
        /// <param name="pageSize">The maximum number of users to return. (optional, default to 50)</param>
        /// <param name="fromColumnValue">The value of the sorted column corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="fromId">The value of the user id corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <returns>List&lt;UserReport&gt;</returns>
        List<UserReport> GetUsersForReporting(string? sortColumn = default, string? direction = default, string? sortDirection = default, int? pageSize = default, string? fromColumnValue = default, string? fromId = default, string? dateRange = default, string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default);

        /// <summary>
        /// Get a list of paged and sorted users for admin reporting purposes
        /// </summary>
        /// <remarks>
        /// Get a list of paged users for admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="sortColumn">The column to sort the users by. Must be one of (\&quot;CreateAt\&quot;, \&quot;Username\&quot;, \&quot;FirstName\&quot;, \&quot;LastName\&quot;, \&quot;Nickname\&quot;, \&quot;Email\&quot;) or the API will return an error. (optional, default to &quot;Username&quot;)</param>
        /// <param name="direction">The direction to accept paging values from. Will return values ahead of the cursor if \&quot;prev\&quot;, and below the cursor if \&quot;next\&quot;. Default is \&quot;next\&quot;. (optional, default to &quot;next&quot;)</param>
        /// <param name="sortDirection">The sorting direction. Must be one of (\&quot;asc\&quot;, \&quot;desc\&quot;). Will default to &#39;asc&#39; if not specified or the input is invalid. (optional, default to &quot;asc&quot;)</param>
        /// <param name="pageSize">The maximum number of users to return. (optional, default to 50)</param>
        /// <param name="fromColumnValue">The value of the sorted column corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="fromId">The value of the user id corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <returns>ApiResponse of List&lt;UserReport&gt;</returns>
        ApiResponse<List<UserReport>> GetUsersForReportingWithHttpInfo(string? sortColumn = default, string? direction = default, string? sortDirection = default, int? pageSize = default, string? fromColumnValue = default, string? fromId = default, string? dateRange = default, string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default);
        /// <summary>
        /// Starts a job to export the users to a report file.
        /// </summary>
        /// <remarks>
        /// Starts a job to export the users to a report file. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <returns>List&lt;UserReport&gt;</returns>
        List<UserReport> StartBatchUsersExport(string? dateRange = default);

        /// <summary>
        /// Starts a job to export the users to a report file.
        /// </summary>
        /// <remarks>
        /// Starts a job to export the users to a report file. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <returns>ApiResponse of List&lt;UserReport&gt;</returns>
        ApiResponse<List<UserReport>> StartBatchUsersExportWithHttpInfo(string? dateRange = default);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IReportsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Get posts for reporting and compliance purposes using cursor-based pagination
        /// </summary>
        /// <remarks>
        /// Get posts from a specific channel for reporting, compliance, and auditing purposes. This endpoint uses cursor-based pagination to efficiently retrieve large datasets. The cursor is an opaque, base64-encoded token that contains all pagination state. Clients should treat the cursor as an opaque string and pass it back unchanged. When a cursor is provided, query parameters from the initial request are embedded in the cursor and take precedence over request body parameters. ##### Permissions Requires &#x60;manage_system&#x60; permission (system admin only). ##### License Requires an Enterprise license (or higher). ##### Features - Cursor-based pagination for efficient large dataset retrieval - Support for both create_at and update_at time fields - Ascending or descending sort order - Time range filtering with optional end_time - Include/exclude deleted posts - Exclude system posts (any type starting with \&quot;system_\&quot;) - Optional metadata enrichment (file info, reactions, emojis, priority, acknowledgements) 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPostsForReportingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GetPostsForReporting200Response</returns>
        System.Threading.Tasks.Task<GetPostsForReporting200Response> GetPostsForReportingAsync(GetPostsForReportingRequest getPostsForReportingRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get posts for reporting and compliance purposes using cursor-based pagination
        /// </summary>
        /// <remarks>
        /// Get posts from a specific channel for reporting, compliance, and auditing purposes. This endpoint uses cursor-based pagination to efficiently retrieve large datasets. The cursor is an opaque, base64-encoded token that contains all pagination state. Clients should treat the cursor as an opaque string and pass it back unchanged. When a cursor is provided, query parameters from the initial request are embedded in the cursor and take precedence over request body parameters. ##### Permissions Requires &#x60;manage_system&#x60; permission (system admin only). ##### License Requires an Enterprise license (or higher). ##### Features - Cursor-based pagination for efficient large dataset retrieval - Support for both create_at and update_at time fields - Ascending or descending sort order - Time range filtering with optional end_time - Include/exclude deleted posts - Exclude system posts (any type starting with \&quot;system_\&quot;) - Optional metadata enrichment (file info, reactions, emojis, priority, acknowledgements) 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPostsForReportingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GetPostsForReporting200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<GetPostsForReporting200Response>> GetPostsForReportingWithHttpInfoAsync(GetPostsForReportingRequest getPostsForReportingRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Gets the full count of users that match the filter.
        /// </summary>
        /// <remarks>
        /// Get the full count of users admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of decimal</returns>
        System.Threading.Tasks.Task<decimal> GetUserCountForReportingAsync(string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the full count of users that match the filter.
        /// </summary>
        /// <remarks>
        /// Get the full count of users admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (decimal)</returns>
        System.Threading.Tasks.Task<ApiResponse<decimal>> GetUserCountForReportingWithHttpInfoAsync(string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a list of paged and sorted users for admin reporting purposes
        /// </summary>
        /// <remarks>
        /// Get a list of paged users for admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="sortColumn">The column to sort the users by. Must be one of (\&quot;CreateAt\&quot;, \&quot;Username\&quot;, \&quot;FirstName\&quot;, \&quot;LastName\&quot;, \&quot;Nickname\&quot;, \&quot;Email\&quot;) or the API will return an error. (optional, default to &quot;Username&quot;)</param>
        /// <param name="direction">The direction to accept paging values from. Will return values ahead of the cursor if \&quot;prev\&quot;, and below the cursor if \&quot;next\&quot;. Default is \&quot;next\&quot;. (optional, default to &quot;next&quot;)</param>
        /// <param name="sortDirection">The sorting direction. Must be one of (\&quot;asc\&quot;, \&quot;desc\&quot;). Will default to &#39;asc&#39; if not specified or the input is invalid. (optional, default to &quot;asc&quot;)</param>
        /// <param name="pageSize">The maximum number of users to return. (optional, default to 50)</param>
        /// <param name="fromColumnValue">The value of the sorted column corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="fromId">The value of the user id corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;UserReport&gt;</returns>
        System.Threading.Tasks.Task<List<UserReport>> GetUsersForReportingAsync(string? sortColumn = default, string? direction = default, string? sortDirection = default, int? pageSize = default, string? fromColumnValue = default, string? fromId = default, string? dateRange = default, string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a list of paged and sorted users for admin reporting purposes
        /// </summary>
        /// <remarks>
        /// Get a list of paged users for admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="sortColumn">The column to sort the users by. Must be one of (\&quot;CreateAt\&quot;, \&quot;Username\&quot;, \&quot;FirstName\&quot;, \&quot;LastName\&quot;, \&quot;Nickname\&quot;, \&quot;Email\&quot;) or the API will return an error. (optional, default to &quot;Username&quot;)</param>
        /// <param name="direction">The direction to accept paging values from. Will return values ahead of the cursor if \&quot;prev\&quot;, and below the cursor if \&quot;next\&quot;. Default is \&quot;next\&quot;. (optional, default to &quot;next&quot;)</param>
        /// <param name="sortDirection">The sorting direction. Must be one of (\&quot;asc\&quot;, \&quot;desc\&quot;). Will default to &#39;asc&#39; if not specified or the input is invalid. (optional, default to &quot;asc&quot;)</param>
        /// <param name="pageSize">The maximum number of users to return. (optional, default to 50)</param>
        /// <param name="fromColumnValue">The value of the sorted column corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="fromId">The value of the user id corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;UserReport&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<UserReport>>> GetUsersForReportingWithHttpInfoAsync(string? sortColumn = default, string? direction = default, string? sortDirection = default, int? pageSize = default, string? fromColumnValue = default, string? fromId = default, string? dateRange = default, string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Starts a job to export the users to a report file.
        /// </summary>
        /// <remarks>
        /// Starts a job to export the users to a report file. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;UserReport&gt;</returns>
        System.Threading.Tasks.Task<List<UserReport>> StartBatchUsersExportAsync(string? dateRange = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Starts a job to export the users to a report file.
        /// </summary>
        /// <remarks>
        /// Starts a job to export the users to a report file. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;UserReport&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<UserReport>>> StartBatchUsersExportWithHttpInfoAsync(string? dateRange = default, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IReportsApi : IReportsApiSync, IReportsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class ReportsApi : IDisposable, IReportsApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public ReportsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public ReportsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="ReportsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public ReportsApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="ReportsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public ReportsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportsApi"/> class.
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
        public ReportsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ReportsApi"/> class using Configuration object.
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
        public ReportsApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ReportsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public ReportsApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Get posts for reporting and compliance purposes using cursor-based pagination Get posts from a specific channel for reporting, compliance, and auditing purposes. This endpoint uses cursor-based pagination to efficiently retrieve large datasets. The cursor is an opaque, base64-encoded token that contains all pagination state. Clients should treat the cursor as an opaque string and pass it back unchanged. When a cursor is provided, query parameters from the initial request are embedded in the cursor and take precedence over request body parameters. ##### Permissions Requires &#x60;manage_system&#x60; permission (system admin only). ##### License Requires an Enterprise license (or higher). ##### Features - Cursor-based pagination for efficient large dataset retrieval - Support for both create_at and update_at time fields - Ascending or descending sort order - Time range filtering with optional end_time - Include/exclude deleted posts - Exclude system posts (any type starting with \&quot;system_\&quot;) - Optional metadata enrichment (file info, reactions, emojis, priority, acknowledgements) 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPostsForReportingRequest"></param>
        /// <returns>GetPostsForReporting200Response</returns>
        public GetPostsForReporting200Response GetPostsForReporting(GetPostsForReportingRequest getPostsForReportingRequest)
        {
            MattermostClient.Net.Client.ApiResponse<GetPostsForReporting200Response> localVarResponse = GetPostsForReportingWithHttpInfo(getPostsForReportingRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get posts for reporting and compliance purposes using cursor-based pagination Get posts from a specific channel for reporting, compliance, and auditing purposes. This endpoint uses cursor-based pagination to efficiently retrieve large datasets. The cursor is an opaque, base64-encoded token that contains all pagination state. Clients should treat the cursor as an opaque string and pass it back unchanged. When a cursor is provided, query parameters from the initial request are embedded in the cursor and take precedence over request body parameters. ##### Permissions Requires &#x60;manage_system&#x60; permission (system admin only). ##### License Requires an Enterprise license (or higher). ##### Features - Cursor-based pagination for efficient large dataset retrieval - Support for both create_at and update_at time fields - Ascending or descending sort order - Time range filtering with optional end_time - Include/exclude deleted posts - Exclude system posts (any type starting with \&quot;system_\&quot;) - Optional metadata enrichment (file info, reactions, emojis, priority, acknowledgements) 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPostsForReportingRequest"></param>
        /// <returns>ApiResponse of GetPostsForReporting200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<GetPostsForReporting200Response> GetPostsForReportingWithHttpInfo(GetPostsForReportingRequest getPostsForReportingRequest)
        {
            // verify the required parameter 'getPostsForReportingRequest' is set
            if (getPostsForReportingRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'getPostsForReportingRequest' when calling ReportsApi->GetPostsForReporting");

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

            localVarRequestOptions.Data = getPostsForReportingRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<GetPostsForReporting200Response>("/api/v4/reports/posts", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPostsForReporting", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get posts for reporting and compliance purposes using cursor-based pagination Get posts from a specific channel for reporting, compliance, and auditing purposes. This endpoint uses cursor-based pagination to efficiently retrieve large datasets. The cursor is an opaque, base64-encoded token that contains all pagination state. Clients should treat the cursor as an opaque string and pass it back unchanged. When a cursor is provided, query parameters from the initial request are embedded in the cursor and take precedence over request body parameters. ##### Permissions Requires &#x60;manage_system&#x60; permission (system admin only). ##### License Requires an Enterprise license (or higher). ##### Features - Cursor-based pagination for efficient large dataset retrieval - Support for both create_at and update_at time fields - Ascending or descending sort order - Time range filtering with optional end_time - Include/exclude deleted posts - Exclude system posts (any type starting with \&quot;system_\&quot;) - Optional metadata enrichment (file info, reactions, emojis, priority, acknowledgements) 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPostsForReportingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GetPostsForReporting200Response</returns>
        public async System.Threading.Tasks.Task<GetPostsForReporting200Response> GetPostsForReportingAsync(GetPostsForReportingRequest getPostsForReportingRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<GetPostsForReporting200Response> localVarResponse = await GetPostsForReportingWithHttpInfoAsync(getPostsForReportingRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get posts for reporting and compliance purposes using cursor-based pagination Get posts from a specific channel for reporting, compliance, and auditing purposes. This endpoint uses cursor-based pagination to efficiently retrieve large datasets. The cursor is an opaque, base64-encoded token that contains all pagination state. Clients should treat the cursor as an opaque string and pass it back unchanged. When a cursor is provided, query parameters from the initial request are embedded in the cursor and take precedence over request body parameters. ##### Permissions Requires &#x60;manage_system&#x60; permission (system admin only). ##### License Requires an Enterprise license (or higher). ##### Features - Cursor-based pagination for efficient large dataset retrieval - Support for both create_at and update_at time fields - Ascending or descending sort order - Time range filtering with optional end_time - Include/exclude deleted posts - Exclude system posts (any type starting with \&quot;system_\&quot;) - Optional metadata enrichment (file info, reactions, emojis, priority, acknowledgements) 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPostsForReportingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GetPostsForReporting200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<GetPostsForReporting200Response>> GetPostsForReportingWithHttpInfoAsync(GetPostsForReportingRequest getPostsForReportingRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'getPostsForReportingRequest' is set
            if (getPostsForReportingRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'getPostsForReportingRequest' when calling ReportsApi->GetPostsForReporting");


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

            localVarRequestOptions.Data = getPostsForReportingRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<GetPostsForReporting200Response>("/api/v4/reports/posts", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPostsForReporting", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Gets the full count of users that match the filter. Get the full count of users admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <returns>decimal</returns>
        public decimal GetUserCountForReporting(string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default)
        {
            MattermostClient.Net.Client.ApiResponse<decimal> localVarResponse = GetUserCountForReportingWithHttpInfo(roleFilter, teamFilter, hasNoTeam, hideActive, hideInactive, searchTerm);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Gets the full count of users that match the filter. Get the full count of users admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <returns>ApiResponse of decimal</returns>
        public MattermostClient.Net.Client.ApiResponse<decimal> GetUserCountForReportingWithHttpInfo(string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default)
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

            if (roleFilter != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "role_filter", roleFilter));
            }
            if (teamFilter != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_filter", teamFilter));
            }
            if (hasNoTeam != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "has_no_team", hasNoTeam));
            }
            if (hideActive != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "hide_active", hideActive));
            }
            if (hideInactive != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "hide_inactive", hideInactive));
            }
            if (searchTerm != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "search_term", searchTerm));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<decimal>("/api/v4/reports/users/count", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserCountForReporting", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Gets the full count of users that match the filter. Get the full count of users admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of decimal</returns>
        public async System.Threading.Tasks.Task<decimal> GetUserCountForReportingAsync(string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<decimal> localVarResponse = await GetUserCountForReportingWithHttpInfoAsync(roleFilter, teamFilter, hasNoTeam, hideActive, hideInactive, searchTerm, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Gets the full count of users that match the filter. Get the full count of users admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (decimal)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<decimal>> GetUserCountForReportingWithHttpInfoAsync(string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (roleFilter != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "role_filter", roleFilter));
            }
            if (teamFilter != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_filter", teamFilter));
            }
            if (hasNoTeam != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "has_no_team", hasNoTeam));
            }
            if (hideActive != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "hide_active", hideActive));
            }
            if (hideInactive != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "hide_inactive", hideInactive));
            }
            if (searchTerm != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "search_term", searchTerm));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<decimal>("/api/v4/reports/users/count", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUserCountForReporting", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a list of paged and sorted users for admin reporting purposes Get a list of paged users for admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="sortColumn">The column to sort the users by. Must be one of (\&quot;CreateAt\&quot;, \&quot;Username\&quot;, \&quot;FirstName\&quot;, \&quot;LastName\&quot;, \&quot;Nickname\&quot;, \&quot;Email\&quot;) or the API will return an error. (optional, default to &quot;Username&quot;)</param>
        /// <param name="direction">The direction to accept paging values from. Will return values ahead of the cursor if \&quot;prev\&quot;, and below the cursor if \&quot;next\&quot;. Default is \&quot;next\&quot;. (optional, default to &quot;next&quot;)</param>
        /// <param name="sortDirection">The sorting direction. Must be one of (\&quot;asc\&quot;, \&quot;desc\&quot;). Will default to &#39;asc&#39; if not specified or the input is invalid. (optional, default to &quot;asc&quot;)</param>
        /// <param name="pageSize">The maximum number of users to return. (optional, default to 50)</param>
        /// <param name="fromColumnValue">The value of the sorted column corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="fromId">The value of the user id corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <returns>List&lt;UserReport&gt;</returns>
        public List<UserReport> GetUsersForReporting(string? sortColumn = default, string? direction = default, string? sortDirection = default, int? pageSize = default, string? fromColumnValue = default, string? fromId = default, string? dateRange = default, string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<UserReport>> localVarResponse = GetUsersForReportingWithHttpInfo(sortColumn, direction, sortDirection, pageSize, fromColumnValue, fromId, dateRange, roleFilter, teamFilter, hasNoTeam, hideActive, hideInactive, searchTerm);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of paged and sorted users for admin reporting purposes Get a list of paged users for admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="sortColumn">The column to sort the users by. Must be one of (\&quot;CreateAt\&quot;, \&quot;Username\&quot;, \&quot;FirstName\&quot;, \&quot;LastName\&quot;, \&quot;Nickname\&quot;, \&quot;Email\&quot;) or the API will return an error. (optional, default to &quot;Username&quot;)</param>
        /// <param name="direction">The direction to accept paging values from. Will return values ahead of the cursor if \&quot;prev\&quot;, and below the cursor if \&quot;next\&quot;. Default is \&quot;next\&quot;. (optional, default to &quot;next&quot;)</param>
        /// <param name="sortDirection">The sorting direction. Must be one of (\&quot;asc\&quot;, \&quot;desc\&quot;). Will default to &#39;asc&#39; if not specified or the input is invalid. (optional, default to &quot;asc&quot;)</param>
        /// <param name="pageSize">The maximum number of users to return. (optional, default to 50)</param>
        /// <param name="fromColumnValue">The value of the sorted column corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="fromId">The value of the user id corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <returns>ApiResponse of List&lt;UserReport&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<UserReport>> GetUsersForReportingWithHttpInfo(string? sortColumn = default, string? direction = default, string? sortDirection = default, int? pageSize = default, string? fromColumnValue = default, string? fromId = default, string? dateRange = default, string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default)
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

            if (sortColumn != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "sort_column", sortColumn));
            }
            if (direction != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "direction", direction));
            }
            if (sortDirection != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "sort_direction", sortDirection));
            }
            if (pageSize != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "page_size", pageSize));
            }
            if (fromColumnValue != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "from_column_value", fromColumnValue));
            }
            if (fromId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "from_id", fromId));
            }
            if (dateRange != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "date_range", dateRange));
            }
            if (roleFilter != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "role_filter", roleFilter));
            }
            if (teamFilter != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_filter", teamFilter));
            }
            if (hasNoTeam != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "has_no_team", hasNoTeam));
            }
            if (hideActive != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "hide_active", hideActive));
            }
            if (hideInactive != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "hide_inactive", hideInactive));
            }
            if (searchTerm != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "search_term", searchTerm));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<UserReport>>("/api/v4/reports/users", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUsersForReporting", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a list of paged and sorted users for admin reporting purposes Get a list of paged users for admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="sortColumn">The column to sort the users by. Must be one of (\&quot;CreateAt\&quot;, \&quot;Username\&quot;, \&quot;FirstName\&quot;, \&quot;LastName\&quot;, \&quot;Nickname\&quot;, \&quot;Email\&quot;) or the API will return an error. (optional, default to &quot;Username&quot;)</param>
        /// <param name="direction">The direction to accept paging values from. Will return values ahead of the cursor if \&quot;prev\&quot;, and below the cursor if \&quot;next\&quot;. Default is \&quot;next\&quot;. (optional, default to &quot;next&quot;)</param>
        /// <param name="sortDirection">The sorting direction. Must be one of (\&quot;asc\&quot;, \&quot;desc\&quot;). Will default to &#39;asc&#39; if not specified or the input is invalid. (optional, default to &quot;asc&quot;)</param>
        /// <param name="pageSize">The maximum number of users to return. (optional, default to 50)</param>
        /// <param name="fromColumnValue">The value of the sorted column corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="fromId">The value of the user id corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;UserReport&gt;</returns>
        public async System.Threading.Tasks.Task<List<UserReport>> GetUsersForReportingAsync(string? sortColumn = default, string? direction = default, string? sortDirection = default, int? pageSize = default, string? fromColumnValue = default, string? fromId = default, string? dateRange = default, string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<UserReport>> localVarResponse = await GetUsersForReportingWithHttpInfoAsync(sortColumn, direction, sortDirection, pageSize, fromColumnValue, fromId, dateRange, roleFilter, teamFilter, hasNoTeam, hideActive, hideInactive, searchTerm, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of paged and sorted users for admin reporting purposes Get a list of paged users for admin reporting purposes, based on provided parameters. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="sortColumn">The column to sort the users by. Must be one of (\&quot;CreateAt\&quot;, \&quot;Username\&quot;, \&quot;FirstName\&quot;, \&quot;LastName\&quot;, \&quot;Nickname\&quot;, \&quot;Email\&quot;) or the API will return an error. (optional, default to &quot;Username&quot;)</param>
        /// <param name="direction">The direction to accept paging values from. Will return values ahead of the cursor if \&quot;prev\&quot;, and below the cursor if \&quot;next\&quot;. Default is \&quot;next\&quot;. (optional, default to &quot;next&quot;)</param>
        /// <param name="sortDirection">The sorting direction. Must be one of (\&quot;asc\&quot;, \&quot;desc\&quot;). Will default to &#39;asc&#39; if not specified or the input is invalid. (optional, default to &quot;asc&quot;)</param>
        /// <param name="pageSize">The maximum number of users to return. (optional, default to 50)</param>
        /// <param name="fromColumnValue">The value of the sorted column corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="fromId">The value of the user id corresponding to the cursor to read from. Should be blank for the first page asked for. (optional)</param>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <param name="roleFilter">Filter users by their role. (optional)</param>
        /// <param name="teamFilter">Filter users by a specified team ID. (optional)</param>
        /// <param name="hasNoTeam">If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. (optional)</param>
        /// <param name="hideActive">If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; (optional)</param>
        /// <param name="hideInactive">If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; (optional)</param>
        /// <param name="searchTerm">A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;UserReport&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<UserReport>>> GetUsersForReportingWithHttpInfoAsync(string? sortColumn = default, string? direction = default, string? sortDirection = default, int? pageSize = default, string? fromColumnValue = default, string? fromId = default, string? dateRange = default, string? roleFilter = default, string? teamFilter = default, bool? hasNoTeam = default, bool? hideActive = default, bool? hideInactive = default, string? searchTerm = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (sortColumn != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "sort_column", sortColumn));
            }
            if (direction != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "direction", direction));
            }
            if (sortDirection != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "sort_direction", sortDirection));
            }
            if (pageSize != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "page_size", pageSize));
            }
            if (fromColumnValue != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "from_column_value", fromColumnValue));
            }
            if (fromId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "from_id", fromId));
            }
            if (dateRange != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "date_range", dateRange));
            }
            if (roleFilter != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "role_filter", roleFilter));
            }
            if (teamFilter != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_filter", teamFilter));
            }
            if (hasNoTeam != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "has_no_team", hasNoTeam));
            }
            if (hideActive != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "hide_active", hideActive));
            }
            if (hideInactive != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "hide_inactive", hideInactive));
            }
            if (searchTerm != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "search_term", searchTerm));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<UserReport>>("/api/v4/reports/users", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetUsersForReporting", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Starts a job to export the users to a report file. Starts a job to export the users to a report file. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <returns>List&lt;UserReport&gt;</returns>
        public List<UserReport> StartBatchUsersExport(string? dateRange = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<UserReport>> localVarResponse = StartBatchUsersExportWithHttpInfo(dateRange);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Starts a job to export the users to a report file. Starts a job to export the users to a report file. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <returns>ApiResponse of List&lt;UserReport&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<UserReport>> StartBatchUsersExportWithHttpInfo(string? dateRange = default)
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

            if (dateRange != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "date_range", dateRange));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<UserReport>>("/api/v4/reports/users/export", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("StartBatchUsersExport", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Starts a job to export the users to a report file. Starts a job to export the users to a report file. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;UserReport&gt;</returns>
        public async System.Threading.Tasks.Task<List<UserReport>> StartBatchUsersExportAsync(string? dateRange = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<UserReport>> localVarResponse = await StartBatchUsersExportWithHttpInfoAsync(dateRange, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Starts a job to export the users to a report file. Starts a job to export the users to a report file. ##### Permissions Requires &#x60;sysconsole_read_user_management_users&#x60;. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dateRange">The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. (optional, default to &quot;alltime&quot;)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;UserReport&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<UserReport>>> StartBatchUsersExportWithHttpInfoAsync(string? dateRange = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (dateRange != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "date_range", dateRange));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<UserReport>>("/api/v4/reports/users/export", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("StartBatchUsersExport", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
