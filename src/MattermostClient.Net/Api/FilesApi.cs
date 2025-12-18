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
    public interface IFilesApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Get a file
        /// </summary>
        /// <remarks>
        /// Gets a file that has been uploaded previously. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <returns></returns>
        void GetFile(string fileId);

        /// <summary>
        /// Get a file
        /// </summary>
        /// <remarks>
        /// Gets a file that has been uploaded previously. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> GetFileWithHttpInfo(string fileId);
        /// <summary>
        /// Get metadata for a file
        /// </summary>
        /// <remarks>
        /// Gets a file&#39;s info. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file info to get</param>
        /// <returns>FileInfo</returns>
        FileInfo GetFileInfo(string fileId);

        /// <summary>
        /// Get metadata for a file
        /// </summary>
        /// <remarks>
        /// Gets a file&#39;s info. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file info to get</param>
        /// <returns>ApiResponse of FileInfo</returns>
        ApiResponse<FileInfo> GetFileInfoWithHttpInfo(string fileId);
        /// <summary>
        /// Get a public file link
        /// </summary>
        /// <remarks>
        /// Gets a public link for a file that can be accessed without logging into Mattermost. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get a link for</param>
        /// <returns>GetFileLink200Response</returns>
        GetFileLink200Response GetFileLink(string fileId);

        /// <summary>
        /// Get a public file link
        /// </summary>
        /// <remarks>
        /// Gets a public link for a file that can be accessed without logging into Mattermost. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get a link for</param>
        /// <returns>ApiResponse of GetFileLink200Response</returns>
        ApiResponse<GetFileLink200Response> GetFileLinkWithHttpInfo(string fileId);
        /// <summary>
        /// Get a file&#39;s preview
        /// </summary>
        /// <remarks>
        /// Gets a file&#39;s preview. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <returns></returns>
        void GetFilePreview(string fileId);

        /// <summary>
        /// Get a file&#39;s preview
        /// </summary>
        /// <remarks>
        /// Gets a file&#39;s preview. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> GetFilePreviewWithHttpInfo(string fileId);
        /// <summary>
        /// Get a public file
        /// </summary>
        /// <remarks>
        /// ##### Permissions No permissions required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="h">File hash</param>
        /// <returns></returns>
        void GetFilePublic(string fileId, string h);

        /// <summary>
        /// Get a public file
        /// </summary>
        /// <remarks>
        /// ##### Permissions No permissions required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="h">File hash</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> GetFilePublicWithHttpInfo(string fileId, string h);
        /// <summary>
        /// Get a file&#39;s thumbnail
        /// </summary>
        /// <remarks>
        /// Gets a file&#39;s thumbnail. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <returns></returns>
        void GetFileThumbnail(string fileId);

        /// <summary>
        /// Get a file&#39;s thumbnail
        /// </summary>
        /// <remarks>
        /// Gets a file&#39;s thumbnail. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> GetFileThumbnailWithHttpInfo(string fileId);
        /// <summary>
        /// Search files in a team
        /// </summary>
        /// <remarks>
        /// Search for files in a team based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 5.34 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="terms">The search terms as inputed by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <returns>FileInfoList</returns>
        FileInfoList SearchFiles(string teamId, string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default);

        /// <summary>
        /// Search files in a team
        /// </summary>
        /// <remarks>
        /// Search for files in a team based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 5.34 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="terms">The search terms as inputed by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <returns>ApiResponse of FileInfoList</returns>
        ApiResponse<FileInfoList> SearchFilesWithHttpInfo(string teamId, string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default);
        /// <summary>
        /// Search files across the teams of the current user
        /// </summary>
        /// <remarks>
        /// Search for files in the teams of the current user based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 10.2 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="terms">The search terms as entered by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <returns>FileInfoList</returns>
        FileInfoList SearchFiles_0(string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default);

        /// <summary>
        /// Search files across the teams of the current user
        /// </summary>
        /// <remarks>
        /// Search for files in the teams of the current user based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 10.2 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="terms">The search terms as entered by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <returns>ApiResponse of FileInfoList</returns>
        ApiResponse<FileInfoList> SearchFiles_0WithHttpInfo(string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default);
        /// <summary>
        /// Upload a file
        /// </summary>
        /// <remarks>
        /// Uploads a file that can later be attached to a post.  This request can either be a multipart/form-data request with a channel_id, files and optional client_ids defined in the FormData, or it can be a request with the channel_id and filename defined as query parameters with the contents of a single file in the body of the request.  Only multipart/form-data requests are supported by server versions up to and including 4.7. Server versions 4.8 and higher support both types of requests.  __Minimum server version__: 9.4 Starting with server version 9.4 when uploading a file for a channel bookmark, the bookmark&#x3D;true query parameter should be included in the query string  ##### Permissions Must have &#x60;upload_file&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="filename">The name of the file to be uploaded (optional)</param>
        /// <param name="files">A file to be uploaded (optional)</param>
        /// <param name="channelId2">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="clientIds">A unique identifier for the file that will be returned in the response (optional)</param>
        /// <returns>UploadFile201Response</returns>
        UploadFile201Response UploadFile(string? channelId = default, string? filename = default, FileParameter? files = default, string? channelId2 = default, string? clientIds = default);

        /// <summary>
        /// Upload a file
        /// </summary>
        /// <remarks>
        /// Uploads a file that can later be attached to a post.  This request can either be a multipart/form-data request with a channel_id, files and optional client_ids defined in the FormData, or it can be a request with the channel_id and filename defined as query parameters with the contents of a single file in the body of the request.  Only multipart/form-data requests are supported by server versions up to and including 4.7. Server versions 4.8 and higher support both types of requests.  __Minimum server version__: 9.4 Starting with server version 9.4 when uploading a file for a channel bookmark, the bookmark&#x3D;true query parameter should be included in the query string  ##### Permissions Must have &#x60;upload_file&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="filename">The name of the file to be uploaded (optional)</param>
        /// <param name="files">A file to be uploaded (optional)</param>
        /// <param name="channelId2">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="clientIds">A unique identifier for the file that will be returned in the response (optional)</param>
        /// <returns>ApiResponse of UploadFile201Response</returns>
        ApiResponse<UploadFile201Response> UploadFileWithHttpInfo(string? channelId = default, string? filename = default, FileParameter? files = default, string? channelId2 = default, string? clientIds = default);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IFilesApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Get a file
        /// </summary>
        /// <remarks>
        /// Gets a file that has been uploaded previously. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task GetFileAsync(string fileId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a file
        /// </summary>
        /// <remarks>
        /// Gets a file that has been uploaded previously. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> GetFileWithHttpInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get metadata for a file
        /// </summary>
        /// <remarks>
        /// Gets a file&#39;s info. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file info to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileInfo</returns>
        System.Threading.Tasks.Task<FileInfo> GetFileInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get metadata for a file
        /// </summary>
        /// <remarks>
        /// Gets a file&#39;s info. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file info to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileInfo)</returns>
        System.Threading.Tasks.Task<ApiResponse<FileInfo>> GetFileInfoWithHttpInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a public file link
        /// </summary>
        /// <remarks>
        /// Gets a public link for a file that can be accessed without logging into Mattermost. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get a link for</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GetFileLink200Response</returns>
        System.Threading.Tasks.Task<GetFileLink200Response> GetFileLinkAsync(string fileId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a public file link
        /// </summary>
        /// <remarks>
        /// Gets a public link for a file that can be accessed without logging into Mattermost. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get a link for</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GetFileLink200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<GetFileLink200Response>> GetFileLinkWithHttpInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a file&#39;s preview
        /// </summary>
        /// <remarks>
        /// Gets a file&#39;s preview. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task GetFilePreviewAsync(string fileId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a file&#39;s preview
        /// </summary>
        /// <remarks>
        /// Gets a file&#39;s preview. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> GetFilePreviewWithHttpInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a public file
        /// </summary>
        /// <remarks>
        /// ##### Permissions No permissions required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="h">File hash</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task GetFilePublicAsync(string fileId, string h, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a public file
        /// </summary>
        /// <remarks>
        /// ##### Permissions No permissions required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="h">File hash</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> GetFilePublicWithHttpInfoAsync(string fileId, string h, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a file&#39;s thumbnail
        /// </summary>
        /// <remarks>
        /// Gets a file&#39;s thumbnail. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task GetFileThumbnailAsync(string fileId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a file&#39;s thumbnail
        /// </summary>
        /// <remarks>
        /// Gets a file&#39;s thumbnail. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> GetFileThumbnailWithHttpInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search files in a team
        /// </summary>
        /// <remarks>
        /// Search for files in a team based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 5.34 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="terms">The search terms as inputed by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileInfoList</returns>
        System.Threading.Tasks.Task<FileInfoList> SearchFilesAsync(string teamId, string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search files in a team
        /// </summary>
        /// <remarks>
        /// Search for files in a team based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 5.34 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="terms">The search terms as inputed by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileInfoList)</returns>
        System.Threading.Tasks.Task<ApiResponse<FileInfoList>> SearchFilesWithHttpInfoAsync(string teamId, string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search files across the teams of the current user
        /// </summary>
        /// <remarks>
        /// Search for files in the teams of the current user based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 10.2 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="terms">The search terms as entered by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileInfoList</returns>
        System.Threading.Tasks.Task<FileInfoList> SearchFiles_0Async(string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search files across the teams of the current user
        /// </summary>
        /// <remarks>
        /// Search for files in the teams of the current user based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 10.2 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="terms">The search terms as entered by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileInfoList)</returns>
        System.Threading.Tasks.Task<ApiResponse<FileInfoList>> SearchFiles_0WithHttpInfoAsync(string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload a file
        /// </summary>
        /// <remarks>
        /// Uploads a file that can later be attached to a post.  This request can either be a multipart/form-data request with a channel_id, files and optional client_ids defined in the FormData, or it can be a request with the channel_id and filename defined as query parameters with the contents of a single file in the body of the request.  Only multipart/form-data requests are supported by server versions up to and including 4.7. Server versions 4.8 and higher support both types of requests.  __Minimum server version__: 9.4 Starting with server version 9.4 when uploading a file for a channel bookmark, the bookmark&#x3D;true query parameter should be included in the query string  ##### Permissions Must have &#x60;upload_file&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="filename">The name of the file to be uploaded (optional)</param>
        /// <param name="files">A file to be uploaded (optional)</param>
        /// <param name="channelId2">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="clientIds">A unique identifier for the file that will be returned in the response (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UploadFile201Response</returns>
        System.Threading.Tasks.Task<UploadFile201Response> UploadFileAsync(string? channelId = default, string? filename = default, FileParameter? files = default, string? channelId2 = default, string? clientIds = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload a file
        /// </summary>
        /// <remarks>
        /// Uploads a file that can later be attached to a post.  This request can either be a multipart/form-data request with a channel_id, files and optional client_ids defined in the FormData, or it can be a request with the channel_id and filename defined as query parameters with the contents of a single file in the body of the request.  Only multipart/form-data requests are supported by server versions up to and including 4.7. Server versions 4.8 and higher support both types of requests.  __Minimum server version__: 9.4 Starting with server version 9.4 when uploading a file for a channel bookmark, the bookmark&#x3D;true query parameter should be included in the query string  ##### Permissions Must have &#x60;upload_file&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="filename">The name of the file to be uploaded (optional)</param>
        /// <param name="files">A file to be uploaded (optional)</param>
        /// <param name="channelId2">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="clientIds">A unique identifier for the file that will be returned in the response (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UploadFile201Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<UploadFile201Response>> UploadFileWithHttpInfoAsync(string? channelId = default, string? filename = default, FileParameter? files = default, string? channelId2 = default, string? clientIds = default, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IFilesApi : IFilesApiSync, IFilesApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class FilesApi : IDisposable, IFilesApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="FilesApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public FilesApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FilesApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public FilesApi(string basePath)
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
        /// Initializes a new instance of the <see cref="FilesApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public FilesApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="FilesApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public FilesApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FilesApi"/> class.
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
        public FilesApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="FilesApi"/> class using Configuration object.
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
        public FilesApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="FilesApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public FilesApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Get a file Gets a file that has been uploaded previously. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <returns></returns>
        public void GetFile(string fileId)
        {
            GetFileWithHttpInfo(fileId);
        }

        /// <summary>
        /// Get a file Gets a file that has been uploaded previously. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> GetFileWithHttpInfo(string fileId)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFile");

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

            localVarRequestOptions.PathParameters.Add("file_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fileId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<Object>("/api/v4/files/{file_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFile", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a file Gets a file that has been uploaded previously. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task GetFileAsync(string fileId, System.Threading.CancellationToken cancellationToken = default)
        {
            await GetFileWithHttpInfoAsync(fileId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Get a file Gets a file that has been uploaded previously. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> GetFileWithHttpInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFile");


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

            localVarRequestOptions.PathParameters.Add("file_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fileId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<Object>("/api/v4/files/{file_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFile", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get metadata for a file Gets a file&#39;s info. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file info to get</param>
        /// <returns>FileInfo</returns>
        public FileInfo GetFileInfo(string fileId)
        {
            MattermostClient.Net.Client.ApiResponse<FileInfo> localVarResponse = GetFileInfoWithHttpInfo(fileId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get metadata for a file Gets a file&#39;s info. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file info to get</param>
        /// <returns>ApiResponse of FileInfo</returns>
        public MattermostClient.Net.Client.ApiResponse<FileInfo> GetFileInfoWithHttpInfo(string fileId)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFileInfo");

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

            localVarRequestOptions.PathParameters.Add("file_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fileId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<FileInfo>("/api/v4/files/{file_id}/info", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileInfo", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get metadata for a file Gets a file&#39;s info. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file info to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileInfo</returns>
        public async System.Threading.Tasks.Task<FileInfo> GetFileInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<FileInfo> localVarResponse = await GetFileInfoWithHttpInfoAsync(fileId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get metadata for a file Gets a file&#39;s info. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file info to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileInfo)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<FileInfo>> GetFileInfoWithHttpInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFileInfo");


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

            localVarRequestOptions.PathParameters.Add("file_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fileId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<FileInfo>("/api/v4/files/{file_id}/info", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileInfo", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a public file link Gets a public link for a file that can be accessed without logging into Mattermost. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get a link for</param>
        /// <returns>GetFileLink200Response</returns>
        public GetFileLink200Response GetFileLink(string fileId)
        {
            MattermostClient.Net.Client.ApiResponse<GetFileLink200Response> localVarResponse = GetFileLinkWithHttpInfo(fileId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a public file link Gets a public link for a file that can be accessed without logging into Mattermost. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get a link for</param>
        /// <returns>ApiResponse of GetFileLink200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<GetFileLink200Response> GetFileLinkWithHttpInfo(string fileId)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFileLink");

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

            localVarRequestOptions.PathParameters.Add("file_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fileId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<GetFileLink200Response>("/api/v4/files/{file_id}/link", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileLink", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a public file link Gets a public link for a file that can be accessed without logging into Mattermost. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get a link for</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GetFileLink200Response</returns>
        public async System.Threading.Tasks.Task<GetFileLink200Response> GetFileLinkAsync(string fileId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<GetFileLink200Response> localVarResponse = await GetFileLinkWithHttpInfoAsync(fileId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a public file link Gets a public link for a file that can be accessed without logging into Mattermost. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get a link for</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GetFileLink200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<GetFileLink200Response>> GetFileLinkWithHttpInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFileLink");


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

            localVarRequestOptions.PathParameters.Add("file_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fileId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<GetFileLink200Response>("/api/v4/files/{file_id}/link", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileLink", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a file&#39;s preview Gets a file&#39;s preview. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <returns></returns>
        public void GetFilePreview(string fileId)
        {
            GetFilePreviewWithHttpInfo(fileId);
        }

        /// <summary>
        /// Get a file&#39;s preview Gets a file&#39;s preview. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> GetFilePreviewWithHttpInfo(string fileId)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFilePreview");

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

            localVarRequestOptions.PathParameters.Add("file_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fileId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<Object>("/api/v4/files/{file_id}/preview", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFilePreview", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a file&#39;s preview Gets a file&#39;s preview. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task GetFilePreviewAsync(string fileId, System.Threading.CancellationToken cancellationToken = default)
        {
            await GetFilePreviewWithHttpInfoAsync(fileId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Get a file&#39;s preview Gets a file&#39;s preview. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> GetFilePreviewWithHttpInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFilePreview");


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

            localVarRequestOptions.PathParameters.Add("file_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fileId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<Object>("/api/v4/files/{file_id}/preview", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFilePreview", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a public file ##### Permissions No permissions required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="h">File hash</param>
        /// <returns></returns>
        public void GetFilePublic(string fileId, string h)
        {
            GetFilePublicWithHttpInfo(fileId, h);
        }

        /// <summary>
        /// Get a public file ##### Permissions No permissions required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="h">File hash</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> GetFilePublicWithHttpInfo(string fileId, string h)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFilePublic");

            // verify the required parameter 'h' is set
            if (h == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'h' when calling FilesApi->GetFilePublic");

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

            localVarRequestOptions.PathParameters.Add("file_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fileId)); // path parameter
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "h", h));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<Object>("/files/{file_id}/public", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFilePublic", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a public file ##### Permissions No permissions required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="h">File hash</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task GetFilePublicAsync(string fileId, string h, System.Threading.CancellationToken cancellationToken = default)
        {
            await GetFilePublicWithHttpInfoAsync(fileId, h, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Get a public file ##### Permissions No permissions required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="h">File hash</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> GetFilePublicWithHttpInfoAsync(string fileId, string h, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFilePublic");

            // verify the required parameter 'h' is set
            if (h == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'h' when calling FilesApi->GetFilePublic");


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

            localVarRequestOptions.PathParameters.Add("file_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fileId)); // path parameter
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "h", h));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<Object>("/files/{file_id}/public", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFilePublic", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a file&#39;s thumbnail Gets a file&#39;s thumbnail. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <returns></returns>
        public void GetFileThumbnail(string fileId)
        {
            GetFileThumbnailWithHttpInfo(fileId);
        }

        /// <summary>
        /// Get a file&#39;s thumbnail Gets a file&#39;s thumbnail. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> GetFileThumbnailWithHttpInfo(string fileId)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFileThumbnail");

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

            localVarRequestOptions.PathParameters.Add("file_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fileId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<Object>("/api/v4/files/{file_id}/thumbnail", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileThumbnail", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a file&#39;s thumbnail Gets a file&#39;s thumbnail. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task GetFileThumbnailAsync(string fileId, System.Threading.CancellationToken cancellationToken = default)
        {
            await GetFileThumbnailWithHttpInfoAsync(fileId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Get a file&#39;s thumbnail Gets a file&#39;s thumbnail. ##### Permissions Must have &#x60;read_channel&#x60; permission or be uploader of the file. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fileId">The ID of the file to get</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> GetFileThumbnailWithHttpInfoAsync(string fileId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fileId' is set
            if (fileId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fileId' when calling FilesApi->GetFileThumbnail");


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

            localVarRequestOptions.PathParameters.Add("file_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fileId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<Object>("/api/v4/files/{file_id}/thumbnail", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetFileThumbnail", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search files in a team Search for files in a team based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 5.34 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="terms">The search terms as inputed by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <returns>FileInfoList</returns>
        public FileInfoList SearchFiles(string teamId, string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<FileInfoList> localVarResponse = SearchFilesWithHttpInfo(teamId, terms, isOrSearch, timeZoneOffset, includeDeletedChannels, page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search files in a team Search for files in a team based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 5.34 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="terms">The search terms as inputed by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <returns>ApiResponse of FileInfoList</returns>
        public MattermostClient.Net.Client.ApiResponse<FileInfoList> SearchFilesWithHttpInfo(string teamId, string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling FilesApi->SearchFiles");

            // verify the required parameter 'terms' is set
            if (terms == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'terms' when calling FilesApi->SearchFiles");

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

            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.FormParameters.Add("terms", MattermostClient.Net.Client.ClientUtils.ParameterToString(terms)); // form parameter
            localVarRequestOptions.FormParameters.Add("is_or_search", MattermostClient.Net.Client.ClientUtils.ParameterToString(isOrSearch)); // form parameter
            if (timeZoneOffset != null)
            {
                localVarRequestOptions.FormParameters.Add("time_zone_offset", MattermostClient.Net.Client.ClientUtils.ParameterToString(timeZoneOffset)); // form parameter
            }
            if (includeDeletedChannels != null)
            {
                localVarRequestOptions.FormParameters.Add("include_deleted_channels", MattermostClient.Net.Client.ClientUtils.ParameterToString(includeDeletedChannels)); // form parameter
            }
            if (page != null)
            {
                localVarRequestOptions.FormParameters.Add("page", MattermostClient.Net.Client.ClientUtils.ParameterToString(page)); // form parameter
            }
            if (perPage != null)
            {
                localVarRequestOptions.FormParameters.Add("per_page", MattermostClient.Net.Client.ClientUtils.ParameterToString(perPage)); // form parameter
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<FileInfoList>("/api/v4/teams/{team_id}/files/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchFiles", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search files in a team Search for files in a team based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 5.34 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="terms">The search terms as inputed by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileInfoList</returns>
        public async System.Threading.Tasks.Task<FileInfoList> SearchFilesAsync(string teamId, string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<FileInfoList> localVarResponse = await SearchFilesWithHttpInfoAsync(teamId, terms, isOrSearch, timeZoneOffset, includeDeletedChannels, page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search files in a team Search for files in a team based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 5.34 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="terms">The search terms as inputed by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileInfoList)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<FileInfoList>> SearchFilesWithHttpInfoAsync(string teamId, string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling FilesApi->SearchFiles");

            // verify the required parameter 'terms' is set
            if (terms == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'terms' when calling FilesApi->SearchFiles");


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

            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.FormParameters.Add("terms", MattermostClient.Net.Client.ClientUtils.ParameterToString(terms)); // form parameter
            localVarRequestOptions.FormParameters.Add("is_or_search", MattermostClient.Net.Client.ClientUtils.ParameterToString(isOrSearch)); // form parameter
            if (timeZoneOffset != null)
            {
                localVarRequestOptions.FormParameters.Add("time_zone_offset", MattermostClient.Net.Client.ClientUtils.ParameterToString(timeZoneOffset)); // form parameter
            }
            if (includeDeletedChannels != null)
            {
                localVarRequestOptions.FormParameters.Add("include_deleted_channels", MattermostClient.Net.Client.ClientUtils.ParameterToString(includeDeletedChannels)); // form parameter
            }
            if (page != null)
            {
                localVarRequestOptions.FormParameters.Add("page", MattermostClient.Net.Client.ClientUtils.ParameterToString(page)); // form parameter
            }
            if (perPage != null)
            {
                localVarRequestOptions.FormParameters.Add("per_page", MattermostClient.Net.Client.ClientUtils.ParameterToString(perPage)); // form parameter
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<FileInfoList>("/api/v4/teams/{team_id}/files/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchFiles", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search files across the teams of the current user Search for files in the teams of the current user based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 10.2 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="terms">The search terms as entered by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <returns>FileInfoList</returns>
        public FileInfoList SearchFiles_0(string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<FileInfoList> localVarResponse = SearchFiles_0WithHttpInfo(terms, isOrSearch, timeZoneOffset, includeDeletedChannels, page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search files across the teams of the current user Search for files in the teams of the current user based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 10.2 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="terms">The search terms as entered by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <returns>ApiResponse of FileInfoList</returns>
        public MattermostClient.Net.Client.ApiResponse<FileInfoList> SearchFiles_0WithHttpInfo(string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'terms' is set
            if (terms == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'terms' when calling FilesApi->SearchFiles_0");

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

            localVarRequestOptions.FormParameters.Add("terms", MattermostClient.Net.Client.ClientUtils.ParameterToString(terms)); // form parameter
            localVarRequestOptions.FormParameters.Add("is_or_search", MattermostClient.Net.Client.ClientUtils.ParameterToString(isOrSearch)); // form parameter
            if (timeZoneOffset != null)
            {
                localVarRequestOptions.FormParameters.Add("time_zone_offset", MattermostClient.Net.Client.ClientUtils.ParameterToString(timeZoneOffset)); // form parameter
            }
            if (includeDeletedChannels != null)
            {
                localVarRequestOptions.FormParameters.Add("include_deleted_channels", MattermostClient.Net.Client.ClientUtils.ParameterToString(includeDeletedChannels)); // form parameter
            }
            if (page != null)
            {
                localVarRequestOptions.FormParameters.Add("page", MattermostClient.Net.Client.ClientUtils.ParameterToString(page)); // form parameter
            }
            if (perPage != null)
            {
                localVarRequestOptions.FormParameters.Add("per_page", MattermostClient.Net.Client.ClientUtils.ParameterToString(perPage)); // form parameter
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<FileInfoList>("/api/v4/files/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchFiles_0", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search files across the teams of the current user Search for files in the teams of the current user based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 10.2 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="terms">The search terms as entered by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of FileInfoList</returns>
        public async System.Threading.Tasks.Task<FileInfoList> SearchFiles_0Async(string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<FileInfoList> localVarResponse = await SearchFiles_0WithHttpInfoAsync(terms, isOrSearch, timeZoneOffset, includeDeletedChannels, page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search files across the teams of the current user Search for files in the teams of the current user based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 10.2 ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="terms">The search terms as entered by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;.</param>
        /// <param name="isOrSearch">Set to true if an Or search should be performed vs an And search.</param>
        /// <param name="timeZoneOffset">Offset from UTC of user timezone for date searches. (optional, default to 0)</param>
        /// <param name="includeDeletedChannels">Set to true if deleted channels should be included in the search. (archived channels) (optional)</param>
        /// <param name="page">The page to select. (Only works with Elasticsearch) (optional, default to 0)</param>
        /// <param name="perPage">The number of posts per page. (Only works with Elasticsearch) (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (FileInfoList)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<FileInfoList>> SearchFiles_0WithHttpInfoAsync(string terms, bool isOrSearch, int? timeZoneOffset = default, bool? includeDeletedChannels = default, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'terms' is set
            if (terms == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'terms' when calling FilesApi->SearchFiles_0");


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

            localVarRequestOptions.FormParameters.Add("terms", MattermostClient.Net.Client.ClientUtils.ParameterToString(terms)); // form parameter
            localVarRequestOptions.FormParameters.Add("is_or_search", MattermostClient.Net.Client.ClientUtils.ParameterToString(isOrSearch)); // form parameter
            if (timeZoneOffset != null)
            {
                localVarRequestOptions.FormParameters.Add("time_zone_offset", MattermostClient.Net.Client.ClientUtils.ParameterToString(timeZoneOffset)); // form parameter
            }
            if (includeDeletedChannels != null)
            {
                localVarRequestOptions.FormParameters.Add("include_deleted_channels", MattermostClient.Net.Client.ClientUtils.ParameterToString(includeDeletedChannels)); // form parameter
            }
            if (page != null)
            {
                localVarRequestOptions.FormParameters.Add("page", MattermostClient.Net.Client.ClientUtils.ParameterToString(page)); // form parameter
            }
            if (perPage != null)
            {
                localVarRequestOptions.FormParameters.Add("per_page", MattermostClient.Net.Client.ClientUtils.ParameterToString(perPage)); // form parameter
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<FileInfoList>("/api/v4/files/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchFiles_0", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Upload a file Uploads a file that can later be attached to a post.  This request can either be a multipart/form-data request with a channel_id, files and optional client_ids defined in the FormData, or it can be a request with the channel_id and filename defined as query parameters with the contents of a single file in the body of the request.  Only multipart/form-data requests are supported by server versions up to and including 4.7. Server versions 4.8 and higher support both types of requests.  __Minimum server version__: 9.4 Starting with server version 9.4 when uploading a file for a channel bookmark, the bookmark&#x3D;true query parameter should be included in the query string  ##### Permissions Must have &#x60;upload_file&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="filename">The name of the file to be uploaded (optional)</param>
        /// <param name="files">A file to be uploaded (optional)</param>
        /// <param name="channelId2">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="clientIds">A unique identifier for the file that will be returned in the response (optional)</param>
        /// <returns>UploadFile201Response</returns>
        public UploadFile201Response UploadFile(string? channelId = default, string? filename = default, FileParameter? files = default, string? channelId2 = default, string? clientIds = default)
        {
            MattermostClient.Net.Client.ApiResponse<UploadFile201Response> localVarResponse = UploadFileWithHttpInfo(channelId, filename, files, channelId2, clientIds);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Upload a file Uploads a file that can later be attached to a post.  This request can either be a multipart/form-data request with a channel_id, files and optional client_ids defined in the FormData, or it can be a request with the channel_id and filename defined as query parameters with the contents of a single file in the body of the request.  Only multipart/form-data requests are supported by server versions up to and including 4.7. Server versions 4.8 and higher support both types of requests.  __Minimum server version__: 9.4 Starting with server version 9.4 when uploading a file for a channel bookmark, the bookmark&#x3D;true query parameter should be included in the query string  ##### Permissions Must have &#x60;upload_file&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="filename">The name of the file to be uploaded (optional)</param>
        /// <param name="files">A file to be uploaded (optional)</param>
        /// <param name="channelId2">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="clientIds">A unique identifier for the file that will be returned in the response (optional)</param>
        /// <returns>ApiResponse of UploadFile201Response</returns>
        public MattermostClient.Net.Client.ApiResponse<UploadFile201Response> UploadFileWithHttpInfo(string? channelId = default, string? filename = default, FileParameter? files = default, string? channelId2 = default, string? clientIds = default)
        {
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

            if (channelId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "channel_id", channelId));
            }
            if (filename != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filename", filename));
            }
            if (files != null)
            {
                localVarRequestOptions.FileParameters.Add("files", files);
            }
            if (channelId2 != null)
            {
                localVarRequestOptions.FormParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId2)); // form parameter
            }
            if (clientIds != null)
            {
                localVarRequestOptions.FormParameters.Add("client_ids", MattermostClient.Net.Client.ClientUtils.ParameterToString(clientIds)); // form parameter
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<UploadFile201Response>("/api/v4/files", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UploadFile", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Upload a file Uploads a file that can later be attached to a post.  This request can either be a multipart/form-data request with a channel_id, files and optional client_ids defined in the FormData, or it can be a request with the channel_id and filename defined as query parameters with the contents of a single file in the body of the request.  Only multipart/form-data requests are supported by server versions up to and including 4.7. Server versions 4.8 and higher support both types of requests.  __Minimum server version__: 9.4 Starting with server version 9.4 when uploading a file for a channel bookmark, the bookmark&#x3D;true query parameter should be included in the query string  ##### Permissions Must have &#x60;upload_file&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="filename">The name of the file to be uploaded (optional)</param>
        /// <param name="files">A file to be uploaded (optional)</param>
        /// <param name="channelId2">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="clientIds">A unique identifier for the file that will be returned in the response (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of UploadFile201Response</returns>
        public async System.Threading.Tasks.Task<UploadFile201Response> UploadFileAsync(string? channelId = default, string? filename = default, FileParameter? files = default, string? channelId2 = default, string? clientIds = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<UploadFile201Response> localVarResponse = await UploadFileWithHttpInfoAsync(channelId, filename, files, channelId2, clientIds, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Upload a file Uploads a file that can later be attached to a post.  This request can either be a multipart/form-data request with a channel_id, files and optional client_ids defined in the FormData, or it can be a request with the channel_id and filename defined as query parameters with the contents of a single file in the body of the request.  Only multipart/form-data requests are supported by server versions up to and including 4.7. Server versions 4.8 and higher support both types of requests.  __Minimum server version__: 9.4 Starting with server version 9.4 when uploading a file for a channel bookmark, the bookmark&#x3D;true query parameter should be included in the query string  ##### Permissions Must have &#x60;upload_file&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="filename">The name of the file to be uploaded (optional)</param>
        /// <param name="files">A file to be uploaded (optional)</param>
        /// <param name="channelId2">The ID of the channel that this file will be uploaded to (optional)</param>
        /// <param name="clientIds">A unique identifier for the file that will be returned in the response (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (UploadFile201Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<UploadFile201Response>> UploadFileWithHttpInfoAsync(string? channelId = default, string? filename = default, FileParameter? files = default, string? channelId2 = default, string? clientIds = default, System.Threading.CancellationToken cancellationToken = default)
        {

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

            if (channelId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "channel_id", channelId));
            }
            if (filename != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filename", filename));
            }
            if (files != null)
            {
                localVarRequestOptions.FileParameters.Add("files", files);
            }
            if (channelId2 != null)
            {
                localVarRequestOptions.FormParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId2)); // form parameter
            }
            if (clientIds != null)
            {
                localVarRequestOptions.FormParameters.Add("client_ids", MattermostClient.Net.Client.ClientUtils.ParameterToString(clientIds)); // form parameter
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<UploadFile201Response>("/api/v4/files", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UploadFile", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
