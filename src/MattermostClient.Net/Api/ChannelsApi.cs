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
    public interface IChannelsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Add user(s) to channel
        /// </summary>
        /// <remarks>
        /// Add a user(s) to a channel by creating a channel member object(s).
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID</param>
        /// <param name="addChannelMemberRequest"></param>
        /// <returns>ChannelMember</returns>
        ChannelMember AddChannelMember(string channelId, AddChannelMemberRequest addChannelMemberRequest);

        /// <summary>
        /// Add user(s) to channel
        /// </summary>
        /// <remarks>
        /// Add a user(s) to a channel by creating a channel member object(s).
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID</param>
        /// <param name="addChannelMemberRequest"></param>
        /// <returns>ApiResponse of ChannelMember</returns>
        ApiResponse<ChannelMember> AddChannelMemberWithHttpInfo(string channelId, AddChannelMemberRequest addChannelMemberRequest);
        /// <summary>
        /// Autocomplete channels
        /// </summary>
        /// <remarks>
        /// Autocomplete public channels on a team based on the search term provided in the request URL.  __Minimum server version__: 4.7  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <returns>List&lt;Channel&gt;</returns>
        List<Channel> AutocompleteChannelsForTeam(string teamId, string name);

        /// <summary>
        /// Autocomplete channels
        /// </summary>
        /// <remarks>
        /// Autocomplete public channels on a team based on the search term provided in the request URL.  __Minimum server version__: 4.7  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        ApiResponse<List<Channel>> AutocompleteChannelsForTeamWithHttpInfo(string teamId, string name);
        /// <summary>
        /// Autocomplete channels for search
        /// </summary>
        /// <remarks>
        /// Autocomplete your channels on a team based on the search term provided in the request URL.  __Minimum server version__: 5.4  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <returns>List&lt;Channel&gt;</returns>
        List<Channel> AutocompleteChannelsForTeamForSearch(string teamId, string name);

        /// <summary>
        /// Autocomplete channels for search
        /// </summary>
        /// <remarks>
        /// Autocomplete your channels on a team based on the search term provided in the request URL.  __Minimum server version__: 5.4  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        ApiResponse<List<Channel>> AutocompleteChannelsForTeamForSearchWithHttpInfo(string teamId, string name);
        /// <summary>
        /// Channel members minus group members.
        /// </summary>
        /// <remarks>
        /// Get the set of users who are members of the channel minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <returns></returns>
        void ChannelMembersMinusGroupMembers(string channelId, string groupIds, int? page = default, int? perPage = default);

        /// <summary>
        /// Channel members minus group members.
        /// </summary>
        /// <remarks>
        /// Get the set of users who are members of the channel minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> ChannelMembersMinusGroupMembersWithHttpInfo(string channelId, string groupIds, int? page = default, int? perPage = default);
        /// <summary>
        /// Create a channel
        /// </summary>
        /// <remarks>
        /// Create a new channel. ##### Permissions If creating a public channel, &#x60;create_public_channel&#x60; permission is required. If creating a private channel, &#x60;create_private_channel&#x60; permission is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createChannelRequest">Channel object to be created</param>
        /// <returns>Channel</returns>
        Channel CreateChannel(CreateChannelRequest createChannelRequest);

        /// <summary>
        /// Create a channel
        /// </summary>
        /// <remarks>
        /// Create a new channel. ##### Permissions If creating a public channel, &#x60;create_public_channel&#x60; permission is required. If creating a private channel, &#x60;create_private_channel&#x60; permission is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createChannelRequest">Channel object to be created</param>
        /// <returns>ApiResponse of Channel</returns>
        ApiResponse<Channel> CreateChannelWithHttpInfo(CreateChannelRequest createChannelRequest);
        /// <summary>
        /// Create a direct message channel
        /// </summary>
        /// <remarks>
        /// Create a new direct message channel between two users. ##### Permissions Must be one of the two users and have &#x60;create_direct_channel&#x60; permission. Having the &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">The two user ids to be in the direct message</param>
        /// <returns>Channel</returns>
        Channel CreateDirectChannel(List<string> requestBody);

        /// <summary>
        /// Create a direct message channel
        /// </summary>
        /// <remarks>
        /// Create a new direct message channel between two users. ##### Permissions Must be one of the two users and have &#x60;create_direct_channel&#x60; permission. Having the &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">The two user ids to be in the direct message</param>
        /// <returns>ApiResponse of Channel</returns>
        ApiResponse<Channel> CreateDirectChannelWithHttpInfo(List<string> requestBody);
        /// <summary>
        /// Create a group message channel
        /// </summary>
        /// <remarks>
        /// Create a new group message channel to group of users. If the logged in user&#39;s id is not included in the list, it will be appended to the end. ##### Permissions Must have &#x60;create_group_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">User ids to be in the group message channel.</param>
        /// <returns>Channel</returns>
        Channel CreateGroupChannel(List<string> requestBody);

        /// <summary>
        /// Create a group message channel
        /// </summary>
        /// <remarks>
        /// Create a new group message channel to group of users. If the logged in user&#39;s id is not included in the list, it will be appended to the end. ##### Permissions Must have &#x60;create_group_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">User ids to be in the group message channel.</param>
        /// <returns>ApiResponse of Channel</returns>
        ApiResponse<Channel> CreateGroupChannelWithHttpInfo(List<string> requestBody);
        /// <summary>
        /// Create user&#39;s sidebar category
        /// </summary>
        /// <remarks>
        /// Create a custom sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <returns>SidebarCategory</returns>
        SidebarCategory CreateSidebarCategoryForTeamForUser(string teamId, string userId, SidebarCategory sidebarCategory);

        /// <summary>
        /// Create user&#39;s sidebar category
        /// </summary>
        /// <remarks>
        /// Create a custom sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <returns>ApiResponse of SidebarCategory</returns>
        ApiResponse<SidebarCategory> CreateSidebarCategoryForTeamForUserWithHttpInfo(string teamId, string userId, SidebarCategory sidebarCategory);
        /// <summary>
        /// Delete a channel
        /// </summary>
        /// <remarks>
        /// Archives a channel. This will set the &#x60;deleteAt&#x60; to the current timestamp in the database. Soft deleted channels may not be accessible in the user interface. They can be viewed and unarchived in the **System Console &gt; User Management &gt; Channels** based on your license. Direct and group message channels cannot be deleted.  As of server version 5.28, optionally use the &#x60;permanent&#x3D;true&#x60; query parameter to permanently delete the channel for compliance reasons. To use this feature &#x60;ServiceSettings.EnableAPIChannelDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration.  If you permanently delete a channel this action is not recoverable outside of a database backup.  ##### Permissions &#x60;delete_public_channel&#x60; permission if the channel is public, &#x60;delete_private_channel&#x60; permission if the channel is private, or have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK DeleteChannel(string channelId);

        /// <summary>
        /// Delete a channel
        /// </summary>
        /// <remarks>
        /// Archives a channel. This will set the &#x60;deleteAt&#x60; to the current timestamp in the database. Soft deleted channels may not be accessible in the user interface. They can be viewed and unarchived in the **System Console &gt; User Management &gt; Channels** based on your license. Direct and group message channels cannot be deleted.  As of server version 5.28, optionally use the &#x60;permanent&#x3D;true&#x60; query parameter to permanently delete the channel for compliance reasons. To use this feature &#x60;ServiceSettings.EnableAPIChannelDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration.  If you permanently delete a channel this action is not recoverable outside of a database backup.  ##### Permissions &#x60;delete_public_channel&#x60; permission if the channel is public, &#x60;delete_private_channel&#x60; permission if the channel is private, or have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> DeleteChannelWithHttpInfo(string channelId);
        /// <summary>
        /// Get a list of all channels
        /// </summary>
        /// <remarks>
        /// ##### Permissions &#x60;manage_system&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notAssociatedToGroup">A group id to exclude channels that are associated with that group via GroupChannel records. This can also be left blank with &#x60;not_associated_to_group&#x3D;&#x60;. (optional)</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 0)</param>
        /// <param name="excludeDefaultChannels">Whether to exclude default channels (ex Town Square, Off-Topic) from the results. (optional, default to false)</param>
        /// <param name="includeDeleted">Include channels that have been archived. This correlates to the &#x60;DeleteAt&#x60; flag being set in the database. (optional, default to false)</param>
        /// <param name="includeTotalCount">Appends a total count of returned channels inside the response object - ex: &#x60;{ \&quot;channels\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, channels which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <returns>List&lt;ChannelWithTeamData&gt;</returns>
        List<ChannelWithTeamData> GetAllChannels(string? notAssociatedToGroup = default, int? page = default, int? perPage = default, bool? excludeDefaultChannels = default, bool? includeDeleted = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default);

        /// <summary>
        /// Get a list of all channels
        /// </summary>
        /// <remarks>
        /// ##### Permissions &#x60;manage_system&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notAssociatedToGroup">A group id to exclude channels that are associated with that group via GroupChannel records. This can also be left blank with &#x60;not_associated_to_group&#x3D;&#x60;. (optional)</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 0)</param>
        /// <param name="excludeDefaultChannels">Whether to exclude default channels (ex Town Square, Off-Topic) from the results. (optional, default to false)</param>
        /// <param name="includeDeleted">Include channels that have been archived. This correlates to the &#x60;DeleteAt&#x60; flag being set in the database. (optional, default to false)</param>
        /// <param name="includeTotalCount">Appends a total count of returned channels inside the response object - ex: &#x60;{ \&quot;channels\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, channels which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;ChannelWithTeamData&gt;</returns>
        ApiResponse<List<ChannelWithTeamData>> GetAllChannelsWithHttpInfo(string? notAssociatedToGroup = default, int? page = default, int? perPage = default, bool? excludeDefaultChannels = default, bool? includeDeleted = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default);
        /// <summary>
        /// Get a channel
        /// </summary>
        /// <remarks>
        /// Get channel from the provided channel id string. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>Channel</returns>
        Channel GetChannel(string channelId);

        /// <summary>
        /// Get a channel
        /// </summary>
        /// <remarks>
        /// Get channel from the provided channel id string. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of Channel</returns>
        ApiResponse<Channel> GetChannelWithHttpInfo(string channelId);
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
        /// Get a channel by name
        /// </summary>
        /// <remarks>
        /// Gets channel from the provided team id and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <returns>Channel</returns>
        Channel GetChannelByName(string teamId, string channelName, bool? includeDeleted = default);

        /// <summary>
        /// Get a channel by name
        /// </summary>
        /// <remarks>
        /// Gets channel from the provided team id and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <returns>ApiResponse of Channel</returns>
        ApiResponse<Channel> GetChannelByNameWithHttpInfo(string teamId, string channelName, bool? includeDeleted = default);
        /// <summary>
        /// Get a channel by name and team name
        /// </summary>
        /// <remarks>
        /// Gets a channel from the provided team name and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamName">Team Name</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <returns>Channel</returns>
        Channel GetChannelByNameForTeamName(string teamName, string channelName, bool? includeDeleted = default);

        /// <summary>
        /// Get a channel by name and team name
        /// </summary>
        /// <remarks>
        /// Gets a channel from the provided team name and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamName">Team Name</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <returns>ApiResponse of Channel</returns>
        ApiResponse<Channel> GetChannelByNameForTeamNameWithHttpInfo(string teamName, string channelName, bool? includeDeleted = default);
        /// <summary>
        /// Get channel member
        /// </summary>
        /// <remarks>
        /// Get a channel member. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>ChannelMember</returns>
        ChannelMember GetChannelMember(string channelId, string userId);

        /// <summary>
        /// Get channel member
        /// </summary>
        /// <remarks>
        /// Get a channel member. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of ChannelMember</returns>
        ApiResponse<ChannelMember> GetChannelMemberWithHttpInfo(string channelId, string userId);
        /// <summary>
        /// Channel members counts for each group that has atleast one member in the channel
        /// </summary>
        /// <remarks>
        /// Returns a set of ChannelMemberCountByGroup objects which contain a &#x60;group_id&#x60;, &#x60;channel_member_count&#x60; and a &#x60;channel_member_timezones_count&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the given channel. __Minimum server version__: 5.24 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="includeTimezones">Defines if member timezone counts should be returned or not (optional, default to false)</param>
        /// <returns></returns>
        void GetChannelMemberCountsByGroup(string channelId, bool? includeTimezones = default);

        /// <summary>
        /// Channel members counts for each group that has atleast one member in the channel
        /// </summary>
        /// <remarks>
        /// Returns a set of ChannelMemberCountByGroup objects which contain a &#x60;group_id&#x60;, &#x60;channel_member_count&#x60; and a &#x60;channel_member_timezones_count&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the given channel. __Minimum server version__: 5.24 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="includeTimezones">Defines if member timezone counts should be returned or not (optional, default to false)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> GetChannelMemberCountsByGroupWithHttpInfo(string channelId, bool? includeTimezones = default);
        /// <summary>
        /// Get channel members
        /// </summary>
        /// <remarks>
        /// Get a page of members for a channel. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of members per page. (optional, default to 60)</param>
        /// <returns>List&lt;ChannelMember&gt;</returns>
        List<ChannelMember> GetChannelMembers(string channelId, int? page = default, int? perPage = default);

        /// <summary>
        /// Get channel members
        /// </summary>
        /// <remarks>
        /// Get a page of members for a channel. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of members per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;ChannelMember&gt;</returns>
        ApiResponse<List<ChannelMember>> GetChannelMembersWithHttpInfo(string channelId, int? page = default, int? perPage = default);
        /// <summary>
        /// Get channel members by ids
        /// </summary>
        /// <remarks>
        /// Get a list of channel members based on the provided user ids. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="requestBody">List of user ids.</param>
        /// <returns>List&lt;ChannelMember&gt;</returns>
        List<ChannelMember> GetChannelMembersByIds(string channelId, List<string> requestBody);

        /// <summary>
        /// Get channel members by ids
        /// </summary>
        /// <remarks>
        /// Get a list of channel members based on the provided user ids. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="requestBody">List of user ids.</param>
        /// <returns>ApiResponse of List&lt;ChannelMember&gt;</returns>
        ApiResponse<List<ChannelMember>> GetChannelMembersByIdsWithHttpInfo(string channelId, List<string> requestBody);
        /// <summary>
        /// Get channel memberships and roles for a user
        /// </summary>
        /// <remarks>
        /// Get all channel memberships and associated membership roles (i.e. &#x60;channel_user&#x60;, &#x60;channel_admin&#x60;) for a user on a specific team. ##### Permissions Logged in as the user and &#x60;view_team&#x60; permission for the team. Having &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>List&lt;ChannelMember&gt;</returns>
        List<ChannelMember> GetChannelMembersForUser(string userId, string teamId);

        /// <summary>
        /// Get channel memberships and roles for a user
        /// </summary>
        /// <remarks>
        /// Get all channel memberships and associated membership roles (i.e. &#x60;channel_user&#x60;, &#x60;channel_admin&#x60;) for a user on a specific team. ##### Permissions Logged in as the user and &#x60;view_team&#x60; permission for the team. Having &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of List&lt;ChannelMember&gt;</returns>
        ApiResponse<List<ChannelMember>> GetChannelMembersForUserWithHttpInfo(string userId, string teamId);
        /// <summary>
        /// Get timezones in a channel
        /// </summary>
        /// <remarks>
        /// Get a list of timezones for the users who are in this channel.  __Minimum server version__: 5.6  ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>List&lt;string&gt;</returns>
        List<string> GetChannelMembersTimezones(string channelId);

        /// <summary>
        /// Get timezones in a channel
        /// </summary>
        /// <remarks>
        /// Get a list of timezones for the users who are in this channel.  __Minimum server version__: 5.6  ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        ApiResponse<List<string>> GetChannelMembersTimezonesWithHttpInfo(string channelId);
        /// <summary>
        /// Get information about channel&#39;s moderation.
        /// </summary>
        /// <remarks>
        /// ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>List&lt;ChannelModeration&gt;</returns>
        List<ChannelModeration> GetChannelModerations(string channelId);

        /// <summary>
        /// Get information about channel&#39;s moderation.
        /// </summary>
        /// <remarks>
        /// ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of List&lt;ChannelModeration&gt;</returns>
        ApiResponse<List<ChannelModeration>> GetChannelModerationsWithHttpInfo(string channelId);
        /// <summary>
        /// Get channel statistics
        /// </summary>
        /// <remarks>
        /// Get statistics for a channel. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ChannelStats</returns>
        ChannelStats GetChannelStats(string channelId);

        /// <summary>
        /// Get channel statistics
        /// </summary>
        /// <remarks>
        /// Get statistics for a channel. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of ChannelStats</returns>
        ApiResponse<ChannelStats> GetChannelStatsWithHttpInfo(string channelId);
        /// <summary>
        /// Get unread messages
        /// </summary>
        /// <remarks>
        /// Get the total unread messages and mentions for a channel for a user. ##### Permissions Must be logged in as user and have the &#x60;read_channel&#x60; permission, or have &#x60;edit_other_usrs&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ChannelUnread</returns>
        ChannelUnread GetChannelUnread(string userId, string channelId);

        /// <summary>
        /// Get unread messages
        /// </summary>
        /// <remarks>
        /// Get the total unread messages and mentions for a channel for a user. ##### Permissions Must be logged in as user and have the &#x60;read_channel&#x60; permission, or have &#x60;edit_other_usrs&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of ChannelUnread</returns>
        ApiResponse<ChannelUnread> GetChannelUnreadWithHttpInfo(string userId, string channelId);
        /// <summary>
        /// Get channels for user
        /// </summary>
        /// <remarks>
        /// Get all the channels on a team for a user. ##### Permissions Logged in as the user, or have &#x60;edit_other_users&#x60; permission, and &#x60;view_team&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <returns>List&lt;Channel&gt;</returns>
        List<Channel> GetChannelsForTeamForUser(string userId, string teamId, bool? includeDeleted = default, int? lastDeleteAt = default);

        /// <summary>
        /// Get channels for user
        /// </summary>
        /// <remarks>
        /// Get all the channels on a team for a user. ##### Permissions Logged in as the user, or have &#x60;edit_other_users&#x60; permission, and &#x60;view_team&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        ApiResponse<List<Channel>> GetChannelsForTeamForUserWithHttpInfo(string userId, string teamId, bool? includeDeleted = default, int? lastDeleteAt = default);
        /// <summary>
        /// Get all channels from all teams
        /// </summary>
        /// <remarks>
        /// Get all channels from all teams that a user is a member of.  __Minimum server version__: 6.1  ##### Permissions  Logged in as the user, or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <returns>List&lt;Channel&gt;</returns>
        List<Channel> GetChannelsForUser(string userId, int? lastDeleteAt = default, bool? includeDeleted = default);

        /// <summary>
        /// Get all channels from all teams
        /// </summary>
        /// <remarks>
        /// Get all channels from all teams that a user is a member of.  __Minimum server version__: 6.1  ##### Permissions  Logged in as the user, or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        ApiResponse<List<Channel>> GetChannelsForUserWithHttpInfo(string userId, int? lastDeleteAt = default, bool? includeDeleted = default);
        /// <summary>
        /// Get deleted channels
        /// </summary>
        /// <remarks>
        /// Get a page of deleted channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 3.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <returns>List&lt;Channel&gt;</returns>
        List<Channel> GetDeletedChannelsForTeam(string teamId, int? page = default, int? perPage = default);

        /// <summary>
        /// Get deleted channels
        /// </summary>
        /// <remarks>
        /// Get a page of deleted channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 3.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        ApiResponse<List<Channel>> GetDeletedChannelsForTeamWithHttpInfo(string teamId, int? page = default, int? perPage = default);
        /// <summary>
        /// Get common teams for members of a Group Message.
        /// </summary>
        /// <remarks>
        /// Gets all the common teams for all active members of a Group Message channel. Returns empty list of no common teams are found.  __Minimum server version__: 9.1  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>List&lt;Team&gt;</returns>
        List<Team> GetGroupMessageMembersCommonTeams(string channelId);

        /// <summary>
        /// Get common teams for members of a Group Message.
        /// </summary>
        /// <remarks>
        /// Gets all the common teams for all active members of a Group Message channel. Returns empty list of no common teams are found.  __Minimum server version__: 9.1  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of List&lt;Team&gt;</returns>
        ApiResponse<List<Team>> GetGroupMessageMembersCommonTeamsWithHttpInfo(string channelId);
        /// <summary>
        /// Get a channel&#39;s pinned posts
        /// </summary>
        /// <remarks>
        /// Get a list of pinned posts for channel.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>PostList</returns>
        PostList GetPinnedPosts(string channelId);

        /// <summary>
        /// Get a channel&#39;s pinned posts
        /// </summary>
        /// <remarks>
        /// Get a list of pinned posts for channel.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of PostList</returns>
        ApiResponse<PostList> GetPinnedPostsWithHttpInfo(string channelId);
        /// <summary>
        /// Get private channels
        /// </summary>
        /// <remarks>
        /// Get a page of private channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of private channels per page. (optional, default to 60)</param>
        /// <returns>List&lt;Channel&gt;</returns>
        List<Channel> GetPrivateChannelsForTeam(string teamId, int? page = default, int? perPage = default);

        /// <summary>
        /// Get private channels
        /// </summary>
        /// <remarks>
        /// Get a page of private channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of private channels per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        ApiResponse<List<Channel>> GetPrivateChannelsForTeamWithHttpInfo(string teamId, int? page = default, int? perPage = default);
        /// <summary>
        /// Get a list of channels by ids
        /// </summary>
        /// <remarks>
        /// Get a list of public channels on a team by id. ##### Permissions &#x60;view_team&#x60; for the team the channels are on. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of channel ids.</param>
        /// <returns>List&lt;Channel&gt;</returns>
        List<Channel> GetPublicChannelsByIdsForTeam(string teamId, List<string> requestBody);

        /// <summary>
        /// Get a list of channels by ids
        /// </summary>
        /// <remarks>
        /// Get a list of public channels on a team by id. ##### Permissions &#x60;view_team&#x60; for the team the channels are on. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of channel ids.</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        ApiResponse<List<Channel>> GetPublicChannelsByIdsForTeamWithHttpInfo(string teamId, List<string> requestBody);
        /// <summary>
        /// Get public channels
        /// </summary>
        /// <remarks>
        /// Get a page of public channels on a team based on query string parameters - page and per_page. ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <returns>List&lt;Channel&gt;</returns>
        List<Channel> GetPublicChannelsForTeam(string teamId, int? page = default, int? perPage = default);

        /// <summary>
        /// Get public channels
        /// </summary>
        /// <remarks>
        /// Get a page of public channels on a team based on query string parameters - page and per_page. ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        ApiResponse<List<Channel>> GetPublicChannelsForTeamWithHttpInfo(string teamId, int? page = default, int? perPage = default);
        /// <summary>
        /// Get user&#39;s sidebar categories
        /// </summary>
        /// <remarks>
        /// Get a list of sidebar categories that will appear in the user&#39;s sidebar on the given team, including a list of channel IDs in each category. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>List&lt;OrderedSidebarCategories&gt;</returns>
        List<OrderedSidebarCategories> GetSidebarCategoriesForTeamForUser(string teamId, string userId);

        /// <summary>
        /// Get user&#39;s sidebar categories
        /// </summary>
        /// <remarks>
        /// Get a list of sidebar categories that will appear in the user&#39;s sidebar on the given team, including a list of channel IDs in each category. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of List&lt;OrderedSidebarCategories&gt;</returns>
        ApiResponse<List<OrderedSidebarCategories>> GetSidebarCategoriesForTeamForUserWithHttpInfo(string teamId, string userId);
        /// <summary>
        /// Get sidebar category
        /// </summary>
        /// <remarks>
        /// Returns a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <returns>SidebarCategory</returns>
        SidebarCategory GetSidebarCategoryForTeamForUser(string teamId, string userId, string categoryId);

        /// <summary>
        /// Get sidebar category
        /// </summary>
        /// <remarks>
        /// Returns a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <returns>ApiResponse of SidebarCategory</returns>
        ApiResponse<SidebarCategory> GetSidebarCategoryForTeamForUserWithHttpInfo(string teamId, string userId, string categoryId);
        /// <summary>
        /// Get user&#39;s sidebar category order
        /// </summary>
        /// <remarks>
        /// Returns the order of the sidebar categories for a user on the given team as an array of IDs. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>List&lt;string&gt;</returns>
        List<string> GetSidebarCategoryOrderForTeamForUser(string teamId, string userId);

        /// <summary>
        /// Get user&#39;s sidebar category order
        /// </summary>
        /// <remarks>
        /// Returns the order of the sidebar categories for a user on the given team as an array of IDs. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        ApiResponse<List<string>> GetSidebarCategoryOrderForTeamForUserWithHttpInfo(string teamId, string userId);
        /// <summary>
        /// Move a channel
        /// </summary>
        /// <remarks>
        /// Move a channel to another team.  __Minimum server version__: 5.26  ##### Permissions  Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="moveChannelRequest"></param>
        /// <returns>Channel</returns>
        Channel MoveChannel(string channelId, MoveChannelRequest moveChannelRequest);

        /// <summary>
        /// Move a channel
        /// </summary>
        /// <remarks>
        /// Move a channel to another team.  __Minimum server version__: 5.26  ##### Permissions  Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="moveChannelRequest"></param>
        /// <returns>ApiResponse of Channel</returns>
        ApiResponse<Channel> MoveChannelWithHttpInfo(string channelId, MoveChannelRequest moveChannelRequest);
        /// <summary>
        /// Patch a channel
        /// </summary>
        /// <remarks>
        /// Partially update a channel by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchChannelRequest">Channel object to be updated</param>
        /// <returns>Channel</returns>
        Channel PatchChannel(string channelId, PatchChannelRequest patchChannelRequest);

        /// <summary>
        /// Patch a channel
        /// </summary>
        /// <remarks>
        /// Partially update a channel by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchChannelRequest">Channel object to be updated</param>
        /// <returns>ApiResponse of Channel</returns>
        ApiResponse<Channel> PatchChannelWithHttpInfo(string channelId, PatchChannelRequest patchChannelRequest);
        /// <summary>
        /// Update a channel&#39;s moderation settings.
        /// </summary>
        /// <remarks>
        /// ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="channelModerationPatch"></param>
        /// <returns>List&lt;ChannelModeration&gt;</returns>
        List<ChannelModeration> PatchChannelModerations(string channelId, ChannelModerationPatch channelModerationPatch);

        /// <summary>
        /// Update a channel&#39;s moderation settings.
        /// </summary>
        /// <remarks>
        /// ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="channelModerationPatch"></param>
        /// <returns>ApiResponse of List&lt;ChannelModeration&gt;</returns>
        ApiResponse<List<ChannelModeration>> PatchChannelModerationsWithHttpInfo(string channelId, ChannelModerationPatch channelModerationPatch);
        /// <summary>
        /// Delete sidebar category
        /// </summary>
        /// <remarks>
        /// Deletes a single sidebar category for the user on the given team. Only custom categories can be deleted. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <returns>SidebarCategory</returns>
        SidebarCategory RemoveSidebarCategoryForTeamForUser(string teamId, string userId, string categoryId);

        /// <summary>
        /// Delete sidebar category
        /// </summary>
        /// <remarks>
        /// Deletes a single sidebar category for the user on the given team. Only custom categories can be deleted. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <returns>ApiResponse of SidebarCategory</returns>
        ApiResponse<SidebarCategory> RemoveSidebarCategoryForTeamForUserWithHttpInfo(string teamId, string userId, string categoryId);
        /// <summary>
        /// Remove user from channel
        /// </summary>
        /// <remarks>
        /// Delete a channel member, effectively removing them from a channel.  In server version 5.3 and later, channel members can only be deleted from public or private channels. ##### Permissions &#x60;manage_public_channel_members&#x60; permission if the channel is public. &#x60;manage_private_channel_members&#x60; permission if the channel is private. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK RemoveUserFromChannel(string channelId, string userId);

        /// <summary>
        /// Remove user from channel
        /// </summary>
        /// <remarks>
        /// Delete a channel member, effectively removing them from a channel.  In server version 5.3 and later, channel members can only be deleted from public or private channels. ##### Permissions &#x60;manage_public_channel_members&#x60; permission if the channel is public. &#x60;manage_private_channel_members&#x60; permission if the channel is private. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> RemoveUserFromChannelWithHttpInfo(string channelId, string userId);
        /// <summary>
        /// Restore a channel
        /// </summary>
        /// <remarks>
        /// Restore channel from the provided channel id string.  __Minimum server version__: 3.10  ##### Permissions &#x60;manage_team&#x60; permission for the team of the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>Channel</returns>
        Channel RestoreChannel(string channelId);

        /// <summary>
        /// Restore a channel
        /// </summary>
        /// <remarks>
        /// Restore channel from the provided channel id string.  __Minimum server version__: 3.10  ##### Permissions &#x60;manage_team&#x60; permission for the team of the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of Channel</returns>
        ApiResponse<Channel> RestoreChannelWithHttpInfo(string channelId);
        /// <summary>
        /// Search all private and open type channels across all teams
        /// </summary>
        /// <remarks>
        /// Returns all private and open type channels where &#39;term&#39; matches on the name, display name, or purpose of the channel.  Configured &#39;default&#39; channels (ex Town Square and Off-Topic) can be excluded from the results with the &#x60;exclude_default_channels&#x60; boolean parameter.  Channels that are associated (via GroupChannel records) to a given group can be excluded from the results with the &#x60;not_associated_to_group&#x60; parameter and a group id string. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAllChannelsRequest">The search terms and logic to use in the search.</param>
        /// <param name="systemConsole">Is the request from system_console. If this is set to true, it filters channels by the logged in user.  (optional, default to true)</param>
        /// <returns>SearchAllChannels200Response</returns>
        SearchAllChannels200Response SearchAllChannels(SearchAllChannelsRequest searchAllChannelsRequest, bool? systemConsole = default);

        /// <summary>
        /// Search all private and open type channels across all teams
        /// </summary>
        /// <remarks>
        /// Returns all private and open type channels where &#39;term&#39; matches on the name, display name, or purpose of the channel.  Configured &#39;default&#39; channels (ex Town Square and Off-Topic) can be excluded from the results with the &#x60;exclude_default_channels&#x60; boolean parameter.  Channels that are associated (via GroupChannel records) to a given group can be excluded from the results with the &#x60;not_associated_to_group&#x60; parameter and a group id string. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAllChannelsRequest">The search terms and logic to use in the search.</param>
        /// <param name="systemConsole">Is the request from system_console. If this is set to true, it filters channels by the logged in user.  (optional, default to true)</param>
        /// <returns>ApiResponse of SearchAllChannels200Response</returns>
        ApiResponse<SearchAllChannels200Response> SearchAllChannelsWithHttpInfo(SearchAllChannelsRequest searchAllChannelsRequest, bool? systemConsole = default);
        /// <summary>
        /// Search channels
        /// </summary>
        /// <remarks>
        /// Search public channels on a team based on the search term provided in the request body. ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  In server version 5.16 and later, a user without the &#x60;list_team_channels&#x60; permission will be able to use this endpoint, with the search results limited to the channels that the user is a member of. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchChannelsRequest">Search criteria</param>
        /// <returns>List&lt;Channel&gt;</returns>
        List<Channel> SearchChannels(string teamId, SearchChannelsRequest searchChannelsRequest);

        /// <summary>
        /// Search channels
        /// </summary>
        /// <remarks>
        /// Search public channels on a team based on the search term provided in the request body. ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  In server version 5.16 and later, a user without the &#x60;list_team_channels&#x60; permission will be able to use this endpoint, with the search results limited to the channels that the user is a member of. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchChannelsRequest">Search criteria</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        ApiResponse<List<Channel>> SearchChannelsWithHttpInfo(string teamId, SearchChannelsRequest searchChannelsRequest);
        /// <summary>
        /// Search Group Channels
        /// </summary>
        /// <remarks>
        /// Get a list of group channels for a user which members&#39; usernames match the search term.  __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchGroupChannelsRequest">Search criteria</param>
        /// <returns>List&lt;Channel&gt;</returns>
        List<Channel> SearchGroupChannels(SearchGroupChannelsRequest searchGroupChannelsRequest);

        /// <summary>
        /// Search Group Channels
        /// </summary>
        /// <remarks>
        /// Get a list of group channels for a user which members&#39; usernames match the search term.  __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchGroupChannelsRequest">Search criteria</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        ApiResponse<List<Channel>> SearchGroupChannelsWithHttpInfo(SearchGroupChannelsRequest searchGroupChannelsRequest);
        /// <summary>
        /// Update a channel
        /// </summary>
        /// <remarks>
        /// Update a channel. The fields that can be updated are listed as parameters. Omitted fields will be treated as blanks. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelRequest">Channel object to be updated</param>
        /// <returns>Channel</returns>
        Channel UpdateChannel(string channelId, UpdateChannelRequest updateChannelRequest);

        /// <summary>
        /// Update a channel
        /// </summary>
        /// <remarks>
        /// Update a channel. The fields that can be updated are listed as parameters. Omitted fields will be treated as blanks. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelRequest">Channel object to be updated</param>
        /// <returns>ApiResponse of Channel</returns>
        ApiResponse<Channel> UpdateChannelWithHttpInfo(string channelId, UpdateChannelRequest updateChannelRequest);
        /// <summary>
        /// Update the scheme-derived roles of a channel member.
        /// </summary>
        /// <remarks>
        /// Update a channel member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary channel member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a channel admin. __Minimum server version__: 5.0 ##### Permissions Must be authenticated and have the &#x60;manage_channel_roles&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <returns>StatusOK</returns>
        StatusOK UpdateChannelMemberSchemeRoles(string channelId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest);

        /// <summary>
        /// Update the scheme-derived roles of a channel member.
        /// </summary>
        /// <remarks>
        /// Update a channel member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary channel member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a channel admin. __Minimum server version__: 5.0 ##### Permissions Must be authenticated and have the &#x60;manage_channel_roles&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> UpdateChannelMemberSchemeRolesWithHttpInfo(string channelId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest);
        /// <summary>
        /// Update channel notifications
        /// </summary>
        /// <remarks>
        /// Update a user&#39;s notification properties for a channel. Only the provided fields are updated. ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="channelNotifyProps"></param>
        /// <returns>StatusOK</returns>
        StatusOK UpdateChannelNotifyProps(string channelId, string userId, ChannelNotifyProps channelNotifyProps);

        /// <summary>
        /// Update channel notifications
        /// </summary>
        /// <remarks>
        /// Update a user&#39;s notification properties for a channel. Only the provided fields are updated. ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="channelNotifyProps"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> UpdateChannelNotifyPropsWithHttpInfo(string channelId, string userId, ChannelNotifyProps channelNotifyProps);
        /// <summary>
        /// Update channel&#39;s privacy
        /// </summary>
        /// <remarks>
        /// Updates channel&#39;s privacy allowing changing a channel from Public to Private and back.  __Minimum server version__: 5.16  ##### Permissions &#x60;manage_team&#x60; permission for the channels team on version &lt; 5.28. &#x60;convert_public_channel_to_private&#x60; permission for the channel if updating privacy to &#39;P&#39; on version &gt;&#x3D; 5.28. &#x60;convert_private_channel_to_public&#x60; permission for the channel if updating privacy to &#39;O&#39; on version &gt;&#x3D; 5.28. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelPrivacyRequest"></param>
        /// <returns>Channel</returns>
        Channel UpdateChannelPrivacy(string channelId, UpdateChannelPrivacyRequest updateChannelPrivacyRequest);

        /// <summary>
        /// Update channel&#39;s privacy
        /// </summary>
        /// <remarks>
        /// Updates channel&#39;s privacy allowing changing a channel from Public to Private and back.  __Minimum server version__: 5.16  ##### Permissions &#x60;manage_team&#x60; permission for the channels team on version &lt; 5.28. &#x60;convert_public_channel_to_private&#x60; permission for the channel if updating privacy to &#39;P&#39; on version &gt;&#x3D; 5.28. &#x60;convert_private_channel_to_public&#x60; permission for the channel if updating privacy to &#39;O&#39; on version &gt;&#x3D; 5.28. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelPrivacyRequest"></param>
        /// <returns>ApiResponse of Channel</returns>
        ApiResponse<Channel> UpdateChannelPrivacyWithHttpInfo(string channelId, UpdateChannelPrivacyRequest updateChannelPrivacyRequest);
        /// <summary>
        /// Update channel roles
        /// </summary>
        /// <remarks>
        /// Update a user&#39;s roles for a channel. ##### Permissions Must have &#x60;manage_channel_roles&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited channel roles to assign to the user</param>
        /// <returns>StatusOK</returns>
        StatusOK UpdateChannelRoles(string channelId, string userId, UpdateUserRolesRequest updateUserRolesRequest);

        /// <summary>
        /// Update channel roles
        /// </summary>
        /// <remarks>
        /// Update a user&#39;s roles for a channel. ##### Permissions Must have &#x60;manage_channel_roles&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited channel roles to assign to the user</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> UpdateChannelRolesWithHttpInfo(string channelId, string userId, UpdateUserRolesRequest updateUserRolesRequest);
        /// <summary>
        /// Set a channel&#39;s scheme
        /// </summary>
        /// <remarks>
        /// Set a channel&#39;s scheme, more specifically sets the scheme_id value of a channel record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 4.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK UpdateChannelScheme(string channelId, UpdateTeamSchemeRequest updateTeamSchemeRequest);

        /// <summary>
        /// Set a channel&#39;s scheme
        /// </summary>
        /// <remarks>
        /// Set a channel&#39;s scheme, more specifically sets the scheme_id value of a channel record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 4.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> UpdateChannelSchemeWithHttpInfo(string channelId, UpdateTeamSchemeRequest updateTeamSchemeRequest);
        /// <summary>
        /// Update user&#39;s sidebar categories
        /// </summary>
        /// <remarks>
        /// Update any number of sidebar categories for the user on the given team. This can be used to reorder the channels in these categories. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <returns>SidebarCategory</returns>
        SidebarCategory UpdateSidebarCategoriesForTeamForUser(string teamId, string userId, List<SidebarCategory> sidebarCategory);

        /// <summary>
        /// Update user&#39;s sidebar categories
        /// </summary>
        /// <remarks>
        /// Update any number of sidebar categories for the user on the given team. This can be used to reorder the channels in these categories. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <returns>ApiResponse of SidebarCategory</returns>
        ApiResponse<SidebarCategory> UpdateSidebarCategoriesForTeamForUserWithHttpInfo(string teamId, string userId, List<SidebarCategory> sidebarCategory);
        /// <summary>
        /// Update sidebar category
        /// </summary>
        /// <remarks>
        /// Updates a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <returns>SidebarCategory</returns>
        SidebarCategory UpdateSidebarCategoryForTeamForUser(string teamId, string userId, string categoryId, SidebarCategory sidebarCategory);

        /// <summary>
        /// Update sidebar category
        /// </summary>
        /// <remarks>
        /// Updates a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <returns>ApiResponse of SidebarCategory</returns>
        ApiResponse<SidebarCategory> UpdateSidebarCategoryForTeamForUserWithHttpInfo(string teamId, string userId, string categoryId, SidebarCategory sidebarCategory);
        /// <summary>
        /// Update user&#39;s sidebar category order
        /// </summary>
        /// <remarks>
        /// Updates the order of the sidebar categories for a user on the given team. The provided array must include the IDs of all categories on the team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="requestBody"></param>
        /// <returns>List&lt;string&gt;</returns>
        List<string> UpdateSidebarCategoryOrderForTeamForUser(string teamId, string userId, List<string> requestBody);

        /// <summary>
        /// Update user&#39;s sidebar category order
        /// </summary>
        /// <remarks>
        /// Updates the order of the sidebar categories for a user on the given team. The provided array must include the IDs of all categories on the team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="requestBody"></param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        ApiResponse<List<string>> UpdateSidebarCategoryOrderForTeamForUserWithHttpInfo(string teamId, string userId, List<string> requestBody);
        /// <summary>
        /// View channel
        /// </summary>
        /// <remarks>
        /// Perform all the actions involved in viewing a channel. This includes marking channels as read, clearing push notifications, and updating the active channel. ##### Permissions Must be logged in as user or have &#x60;edit_other_users&#x60; permission.  __Response only includes &#x60;last_viewed_at_times&#x60; in Mattermost server 4.3 and newer.__ 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID to perform the view action for</param>
        /// <param name="viewChannelRequest">Paremeters affecting how and which channels to view</param>
        /// <returns>ViewChannel200Response</returns>
        ViewChannel200Response ViewChannel(string userId, ViewChannelRequest viewChannelRequest);

        /// <summary>
        /// View channel
        /// </summary>
        /// <remarks>
        /// Perform all the actions involved in viewing a channel. This includes marking channels as read, clearing push notifications, and updating the active channel. ##### Permissions Must be logged in as user or have &#x60;edit_other_users&#x60; permission.  __Response only includes &#x60;last_viewed_at_times&#x60; in Mattermost server 4.3 and newer.__ 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID to perform the view action for</param>
        /// <param name="viewChannelRequest">Paremeters affecting how and which channels to view</param>
        /// <returns>ApiResponse of ViewChannel200Response</returns>
        ApiResponse<ViewChannel200Response> ViewChannelWithHttpInfo(string userId, ViewChannelRequest viewChannelRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IChannelsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Add user(s) to channel
        /// </summary>
        /// <remarks>
        /// Add a user(s) to a channel by creating a channel member object(s).
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID</param>
        /// <param name="addChannelMemberRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ChannelMember</returns>
        System.Threading.Tasks.Task<ChannelMember> AddChannelMemberAsync(string channelId, AddChannelMemberRequest addChannelMemberRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Add user(s) to channel
        /// </summary>
        /// <remarks>
        /// Add a user(s) to a channel by creating a channel member object(s).
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID</param>
        /// <param name="addChannelMemberRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ChannelMember)</returns>
        System.Threading.Tasks.Task<ApiResponse<ChannelMember>> AddChannelMemberWithHttpInfoAsync(string channelId, AddChannelMemberRequest addChannelMemberRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Autocomplete channels
        /// </summary>
        /// <remarks>
        /// Autocomplete public channels on a team based on the search term provided in the request URL.  __Minimum server version__: 4.7  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        System.Threading.Tasks.Task<List<Channel>> AutocompleteChannelsForTeamAsync(string teamId, string name, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Autocomplete channels
        /// </summary>
        /// <remarks>
        /// Autocomplete public channels on a team based on the search term provided in the request URL.  __Minimum server version__: 4.7  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Channel>>> AutocompleteChannelsForTeamWithHttpInfoAsync(string teamId, string name, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Autocomplete channels for search
        /// </summary>
        /// <remarks>
        /// Autocomplete your channels on a team based on the search term provided in the request URL.  __Minimum server version__: 5.4  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        System.Threading.Tasks.Task<List<Channel>> AutocompleteChannelsForTeamForSearchAsync(string teamId, string name, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Autocomplete channels for search
        /// </summary>
        /// <remarks>
        /// Autocomplete your channels on a team based on the search term provided in the request URL.  __Minimum server version__: 5.4  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Channel>>> AutocompleteChannelsForTeamForSearchWithHttpInfoAsync(string teamId, string name, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Channel members minus group members.
        /// </summary>
        /// <remarks>
        /// Get the set of users who are members of the channel minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task ChannelMembersMinusGroupMembersAsync(string channelId, string groupIds, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Channel members minus group members.
        /// </summary>
        /// <remarks>
        /// Get the set of users who are members of the channel minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> ChannelMembersMinusGroupMembersWithHttpInfoAsync(string channelId, string groupIds, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a channel
        /// </summary>
        /// <remarks>
        /// Create a new channel. ##### Permissions If creating a public channel, &#x60;create_public_channel&#x60; permission is required. If creating a private channel, &#x60;create_private_channel&#x60; permission is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createChannelRequest">Channel object to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        System.Threading.Tasks.Task<Channel> CreateChannelAsync(CreateChannelRequest createChannelRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a channel
        /// </summary>
        /// <remarks>
        /// Create a new channel. ##### Permissions If creating a public channel, &#x60;create_public_channel&#x60; permission is required. If creating a private channel, &#x60;create_private_channel&#x60; permission is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createChannelRequest">Channel object to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        System.Threading.Tasks.Task<ApiResponse<Channel>> CreateChannelWithHttpInfoAsync(CreateChannelRequest createChannelRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a direct message channel
        /// </summary>
        /// <remarks>
        /// Create a new direct message channel between two users. ##### Permissions Must be one of the two users and have &#x60;create_direct_channel&#x60; permission. Having the &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">The two user ids to be in the direct message</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        System.Threading.Tasks.Task<Channel> CreateDirectChannelAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a direct message channel
        /// </summary>
        /// <remarks>
        /// Create a new direct message channel between two users. ##### Permissions Must be one of the two users and have &#x60;create_direct_channel&#x60; permission. Having the &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">The two user ids to be in the direct message</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        System.Threading.Tasks.Task<ApiResponse<Channel>> CreateDirectChannelWithHttpInfoAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a group message channel
        /// </summary>
        /// <remarks>
        /// Create a new group message channel to group of users. If the logged in user&#39;s id is not included in the list, it will be appended to the end. ##### Permissions Must have &#x60;create_group_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">User ids to be in the group message channel.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        System.Threading.Tasks.Task<Channel> CreateGroupChannelAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a group message channel
        /// </summary>
        /// <remarks>
        /// Create a new group message channel to group of users. If the logged in user&#39;s id is not included in the list, it will be appended to the end. ##### Permissions Must have &#x60;create_group_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">User ids to be in the group message channel.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        System.Threading.Tasks.Task<ApiResponse<Channel>> CreateGroupChannelWithHttpInfoAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create user&#39;s sidebar category
        /// </summary>
        /// <remarks>
        /// Create a custom sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SidebarCategory</returns>
        System.Threading.Tasks.Task<SidebarCategory> CreateSidebarCategoryForTeamForUserAsync(string teamId, string userId, SidebarCategory sidebarCategory, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create user&#39;s sidebar category
        /// </summary>
        /// <remarks>
        /// Create a custom sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SidebarCategory)</returns>
        System.Threading.Tasks.Task<ApiResponse<SidebarCategory>> CreateSidebarCategoryForTeamForUserWithHttpInfoAsync(string teamId, string userId, SidebarCategory sidebarCategory, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a channel
        /// </summary>
        /// <remarks>
        /// Archives a channel. This will set the &#x60;deleteAt&#x60; to the current timestamp in the database. Soft deleted channels may not be accessible in the user interface. They can be viewed and unarchived in the **System Console &gt; User Management &gt; Channels** based on your license. Direct and group message channels cannot be deleted.  As of server version 5.28, optionally use the &#x60;permanent&#x3D;true&#x60; query parameter to permanently delete the channel for compliance reasons. To use this feature &#x60;ServiceSettings.EnableAPIChannelDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration.  If you permanently delete a channel this action is not recoverable outside of a database backup.  ##### Permissions &#x60;delete_public_channel&#x60; permission if the channel is public, &#x60;delete_private_channel&#x60; permission if the channel is private, or have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> DeleteChannelAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a channel
        /// </summary>
        /// <remarks>
        /// Archives a channel. This will set the &#x60;deleteAt&#x60; to the current timestamp in the database. Soft deleted channels may not be accessible in the user interface. They can be viewed and unarchived in the **System Console &gt; User Management &gt; Channels** based on your license. Direct and group message channels cannot be deleted.  As of server version 5.28, optionally use the &#x60;permanent&#x3D;true&#x60; query parameter to permanently delete the channel for compliance reasons. To use this feature &#x60;ServiceSettings.EnableAPIChannelDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration.  If you permanently delete a channel this action is not recoverable outside of a database backup.  ##### Permissions &#x60;delete_public_channel&#x60; permission if the channel is public, &#x60;delete_private_channel&#x60; permission if the channel is private, or have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> DeleteChannelWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a list of all channels
        /// </summary>
        /// <remarks>
        /// ##### Permissions &#x60;manage_system&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notAssociatedToGroup">A group id to exclude channels that are associated with that group via GroupChannel records. This can also be left blank with &#x60;not_associated_to_group&#x3D;&#x60;. (optional)</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 0)</param>
        /// <param name="excludeDefaultChannels">Whether to exclude default channels (ex Town Square, Off-Topic) from the results. (optional, default to false)</param>
        /// <param name="includeDeleted">Include channels that have been archived. This correlates to the &#x60;DeleteAt&#x60; flag being set in the database. (optional, default to false)</param>
        /// <param name="includeTotalCount">Appends a total count of returned channels inside the response object - ex: &#x60;{ \&quot;channels\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, channels which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelWithTeamData&gt;</returns>
        System.Threading.Tasks.Task<List<ChannelWithTeamData>> GetAllChannelsAsync(string? notAssociatedToGroup = default, int? page = default, int? perPage = default, bool? excludeDefaultChannels = default, bool? includeDeleted = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a list of all channels
        /// </summary>
        /// <remarks>
        /// ##### Permissions &#x60;manage_system&#x60; 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notAssociatedToGroup">A group id to exclude channels that are associated with that group via GroupChannel records. This can also be left blank with &#x60;not_associated_to_group&#x3D;&#x60;. (optional)</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 0)</param>
        /// <param name="excludeDefaultChannels">Whether to exclude default channels (ex Town Square, Off-Topic) from the results. (optional, default to false)</param>
        /// <param name="includeDeleted">Include channels that have been archived. This correlates to the &#x60;DeleteAt&#x60; flag being set in the database. (optional, default to false)</param>
        /// <param name="includeTotalCount">Appends a total count of returned channels inside the response object - ex: &#x60;{ \&quot;channels\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, channels which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelWithTeamData&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ChannelWithTeamData>>> GetAllChannelsWithHttpInfoAsync(string? notAssociatedToGroup = default, int? page = default, int? perPage = default, bool? excludeDefaultChannels = default, bool? includeDeleted = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a channel
        /// </summary>
        /// <remarks>
        /// Get channel from the provided channel id string. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        System.Threading.Tasks.Task<Channel> GetChannelAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a channel
        /// </summary>
        /// <remarks>
        /// Get channel from the provided channel id string. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        System.Threading.Tasks.Task<ApiResponse<Channel>> GetChannelWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);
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
        /// Get a channel by name
        /// </summary>
        /// <remarks>
        /// Gets channel from the provided team id and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        System.Threading.Tasks.Task<Channel> GetChannelByNameAsync(string teamId, string channelName, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a channel by name
        /// </summary>
        /// <remarks>
        /// Gets channel from the provided team id and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        System.Threading.Tasks.Task<ApiResponse<Channel>> GetChannelByNameWithHttpInfoAsync(string teamId, string channelName, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a channel by name and team name
        /// </summary>
        /// <remarks>
        /// Gets a channel from the provided team name and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamName">Team Name</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        System.Threading.Tasks.Task<Channel> GetChannelByNameForTeamNameAsync(string teamName, string channelName, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a channel by name and team name
        /// </summary>
        /// <remarks>
        /// Gets a channel from the provided team name and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamName">Team Name</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        System.Threading.Tasks.Task<ApiResponse<Channel>> GetChannelByNameForTeamNameWithHttpInfoAsync(string teamName, string channelName, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get channel member
        /// </summary>
        /// <remarks>
        /// Get a channel member. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ChannelMember</returns>
        System.Threading.Tasks.Task<ChannelMember> GetChannelMemberAsync(string channelId, string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get channel member
        /// </summary>
        /// <remarks>
        /// Get a channel member. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ChannelMember)</returns>
        System.Threading.Tasks.Task<ApiResponse<ChannelMember>> GetChannelMemberWithHttpInfoAsync(string channelId, string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Channel members counts for each group that has atleast one member in the channel
        /// </summary>
        /// <remarks>
        /// Returns a set of ChannelMemberCountByGroup objects which contain a &#x60;group_id&#x60;, &#x60;channel_member_count&#x60; and a &#x60;channel_member_timezones_count&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the given channel. __Minimum server version__: 5.24 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="includeTimezones">Defines if member timezone counts should be returned or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task GetChannelMemberCountsByGroupAsync(string channelId, bool? includeTimezones = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Channel members counts for each group that has atleast one member in the channel
        /// </summary>
        /// <remarks>
        /// Returns a set of ChannelMemberCountByGroup objects which contain a &#x60;group_id&#x60;, &#x60;channel_member_count&#x60; and a &#x60;channel_member_timezones_count&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the given channel. __Minimum server version__: 5.24 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="includeTimezones">Defines if member timezone counts should be returned or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> GetChannelMemberCountsByGroupWithHttpInfoAsync(string channelId, bool? includeTimezones = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get channel members
        /// </summary>
        /// <remarks>
        /// Get a page of members for a channel. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of members per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelMember&gt;</returns>
        System.Threading.Tasks.Task<List<ChannelMember>> GetChannelMembersAsync(string channelId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get channel members
        /// </summary>
        /// <remarks>
        /// Get a page of members for a channel. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of members per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelMember&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ChannelMember>>> GetChannelMembersWithHttpInfoAsync(string channelId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get channel members by ids
        /// </summary>
        /// <remarks>
        /// Get a list of channel members based on the provided user ids. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="requestBody">List of user ids.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelMember&gt;</returns>
        System.Threading.Tasks.Task<List<ChannelMember>> GetChannelMembersByIdsAsync(string channelId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get channel members by ids
        /// </summary>
        /// <remarks>
        /// Get a list of channel members based on the provided user ids. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="requestBody">List of user ids.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelMember&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ChannelMember>>> GetChannelMembersByIdsWithHttpInfoAsync(string channelId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get channel memberships and roles for a user
        /// </summary>
        /// <remarks>
        /// Get all channel memberships and associated membership roles (i.e. &#x60;channel_user&#x60;, &#x60;channel_admin&#x60;) for a user on a specific team. ##### Permissions Logged in as the user and &#x60;view_team&#x60; permission for the team. Having &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelMember&gt;</returns>
        System.Threading.Tasks.Task<List<ChannelMember>> GetChannelMembersForUserAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get channel memberships and roles for a user
        /// </summary>
        /// <remarks>
        /// Get all channel memberships and associated membership roles (i.e. &#x60;channel_user&#x60;, &#x60;channel_admin&#x60;) for a user on a specific team. ##### Permissions Logged in as the user and &#x60;view_team&#x60; permission for the team. Having &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelMember&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ChannelMember>>> GetChannelMembersForUserWithHttpInfoAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get timezones in a channel
        /// </summary>
        /// <remarks>
        /// Get a list of timezones for the users who are in this channel.  __Minimum server version__: 5.6  ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        System.Threading.Tasks.Task<List<string>> GetChannelMembersTimezonesAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get timezones in a channel
        /// </summary>
        /// <remarks>
        /// Get a list of timezones for the users who are in this channel.  __Minimum server version__: 5.6  ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<string>>> GetChannelMembersTimezonesWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get information about channel&#39;s moderation.
        /// </summary>
        /// <remarks>
        /// ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelModeration&gt;</returns>
        System.Threading.Tasks.Task<List<ChannelModeration>> GetChannelModerationsAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get information about channel&#39;s moderation.
        /// </summary>
        /// <remarks>
        /// ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelModeration&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ChannelModeration>>> GetChannelModerationsWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get channel statistics
        /// </summary>
        /// <remarks>
        /// Get statistics for a channel. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ChannelStats</returns>
        System.Threading.Tasks.Task<ChannelStats> GetChannelStatsAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get channel statistics
        /// </summary>
        /// <remarks>
        /// Get statistics for a channel. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ChannelStats)</returns>
        System.Threading.Tasks.Task<ApiResponse<ChannelStats>> GetChannelStatsWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get unread messages
        /// </summary>
        /// <remarks>
        /// Get the total unread messages and mentions for a channel for a user. ##### Permissions Must be logged in as user and have the &#x60;read_channel&#x60; permission, or have &#x60;edit_other_usrs&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ChannelUnread</returns>
        System.Threading.Tasks.Task<ChannelUnread> GetChannelUnreadAsync(string userId, string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get unread messages
        /// </summary>
        /// <remarks>
        /// Get the total unread messages and mentions for a channel for a user. ##### Permissions Must be logged in as user and have the &#x60;read_channel&#x60; permission, or have &#x60;edit_other_usrs&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ChannelUnread)</returns>
        System.Threading.Tasks.Task<ApiResponse<ChannelUnread>> GetChannelUnreadWithHttpInfoAsync(string userId, string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get channels for user
        /// </summary>
        /// <remarks>
        /// Get all the channels on a team for a user. ##### Permissions Logged in as the user, or have &#x60;edit_other_users&#x60; permission, and &#x60;view_team&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        System.Threading.Tasks.Task<List<Channel>> GetChannelsForTeamForUserAsync(string userId, string teamId, bool? includeDeleted = default, int? lastDeleteAt = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get channels for user
        /// </summary>
        /// <remarks>
        /// Get all the channels on a team for a user. ##### Permissions Logged in as the user, or have &#x60;edit_other_users&#x60; permission, and &#x60;view_team&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Channel>>> GetChannelsForTeamForUserWithHttpInfoAsync(string userId, string teamId, bool? includeDeleted = default, int? lastDeleteAt = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get all channels from all teams
        /// </summary>
        /// <remarks>
        /// Get all channels from all teams that a user is a member of.  __Minimum server version__: 6.1  ##### Permissions  Logged in as the user, or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        System.Threading.Tasks.Task<List<Channel>> GetChannelsForUserAsync(string userId, int? lastDeleteAt = default, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get all channels from all teams
        /// </summary>
        /// <remarks>
        /// Get all channels from all teams that a user is a member of.  __Minimum server version__: 6.1  ##### Permissions  Logged in as the user, or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Channel>>> GetChannelsForUserWithHttpInfoAsync(string userId, int? lastDeleteAt = default, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get deleted channels
        /// </summary>
        /// <remarks>
        /// Get a page of deleted channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 3.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        System.Threading.Tasks.Task<List<Channel>> GetDeletedChannelsForTeamAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get deleted channels
        /// </summary>
        /// <remarks>
        /// Get a page of deleted channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 3.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Channel>>> GetDeletedChannelsForTeamWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get common teams for members of a Group Message.
        /// </summary>
        /// <remarks>
        /// Gets all the common teams for all active members of a Group Message channel. Returns empty list of no common teams are found.  __Minimum server version__: 9.1  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Team&gt;</returns>
        System.Threading.Tasks.Task<List<Team>> GetGroupMessageMembersCommonTeamsAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get common teams for members of a Group Message.
        /// </summary>
        /// <remarks>
        /// Gets all the common teams for all active members of a Group Message channel. Returns empty list of no common teams are found.  __Minimum server version__: 9.1  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Team&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Team>>> GetGroupMessageMembersCommonTeamsWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a channel&#39;s pinned posts
        /// </summary>
        /// <remarks>
        /// Get a list of pinned posts for channel.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PostList</returns>
        System.Threading.Tasks.Task<PostList> GetPinnedPostsAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a channel&#39;s pinned posts
        /// </summary>
        /// <remarks>
        /// Get a list of pinned posts for channel.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PostList)</returns>
        System.Threading.Tasks.Task<ApiResponse<PostList>> GetPinnedPostsWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get private channels
        /// </summary>
        /// <remarks>
        /// Get a page of private channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of private channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        System.Threading.Tasks.Task<List<Channel>> GetPrivateChannelsForTeamAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get private channels
        /// </summary>
        /// <remarks>
        /// Get a page of private channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of private channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Channel>>> GetPrivateChannelsForTeamWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a list of channels by ids
        /// </summary>
        /// <remarks>
        /// Get a list of public channels on a team by id. ##### Permissions &#x60;view_team&#x60; for the team the channels are on. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of channel ids.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        System.Threading.Tasks.Task<List<Channel>> GetPublicChannelsByIdsForTeamAsync(string teamId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a list of channels by ids
        /// </summary>
        /// <remarks>
        /// Get a list of public channels on a team by id. ##### Permissions &#x60;view_team&#x60; for the team the channels are on. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of channel ids.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Channel>>> GetPublicChannelsByIdsForTeamWithHttpInfoAsync(string teamId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get public channels
        /// </summary>
        /// <remarks>
        /// Get a page of public channels on a team based on query string parameters - page and per_page. ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        System.Threading.Tasks.Task<List<Channel>> GetPublicChannelsForTeamAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get public channels
        /// </summary>
        /// <remarks>
        /// Get a page of public channels on a team based on query string parameters - page and per_page. ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Channel>>> GetPublicChannelsForTeamWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get user&#39;s sidebar categories
        /// </summary>
        /// <remarks>
        /// Get a list of sidebar categories that will appear in the user&#39;s sidebar on the given team, including a list of channel IDs in each category. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;OrderedSidebarCategories&gt;</returns>
        System.Threading.Tasks.Task<List<OrderedSidebarCategories>> GetSidebarCategoriesForTeamForUserAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get user&#39;s sidebar categories
        /// </summary>
        /// <remarks>
        /// Get a list of sidebar categories that will appear in the user&#39;s sidebar on the given team, including a list of channel IDs in each category. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;OrderedSidebarCategories&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<OrderedSidebarCategories>>> GetSidebarCategoriesForTeamForUserWithHttpInfoAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get sidebar category
        /// </summary>
        /// <remarks>
        /// Returns a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SidebarCategory</returns>
        System.Threading.Tasks.Task<SidebarCategory> GetSidebarCategoryForTeamForUserAsync(string teamId, string userId, string categoryId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get sidebar category
        /// </summary>
        /// <remarks>
        /// Returns a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SidebarCategory)</returns>
        System.Threading.Tasks.Task<ApiResponse<SidebarCategory>> GetSidebarCategoryForTeamForUserWithHttpInfoAsync(string teamId, string userId, string categoryId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get user&#39;s sidebar category order
        /// </summary>
        /// <remarks>
        /// Returns the order of the sidebar categories for a user on the given team as an array of IDs. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        System.Threading.Tasks.Task<List<string>> GetSidebarCategoryOrderForTeamForUserAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get user&#39;s sidebar category order
        /// </summary>
        /// <remarks>
        /// Returns the order of the sidebar categories for a user on the given team as an array of IDs. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<string>>> GetSidebarCategoryOrderForTeamForUserWithHttpInfoAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Move a channel
        /// </summary>
        /// <remarks>
        /// Move a channel to another team.  __Minimum server version__: 5.26  ##### Permissions  Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="moveChannelRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        System.Threading.Tasks.Task<Channel> MoveChannelAsync(string channelId, MoveChannelRequest moveChannelRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Move a channel
        /// </summary>
        /// <remarks>
        /// Move a channel to another team.  __Minimum server version__: 5.26  ##### Permissions  Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="moveChannelRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        System.Threading.Tasks.Task<ApiResponse<Channel>> MoveChannelWithHttpInfoAsync(string channelId, MoveChannelRequest moveChannelRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch a channel
        /// </summary>
        /// <remarks>
        /// Partially update a channel by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchChannelRequest">Channel object to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        System.Threading.Tasks.Task<Channel> PatchChannelAsync(string channelId, PatchChannelRequest patchChannelRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Patch a channel
        /// </summary>
        /// <remarks>
        /// Partially update a channel by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchChannelRequest">Channel object to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        System.Threading.Tasks.Task<ApiResponse<Channel>> PatchChannelWithHttpInfoAsync(string channelId, PatchChannelRequest patchChannelRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a channel&#39;s moderation settings.
        /// </summary>
        /// <remarks>
        /// ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="channelModerationPatch"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelModeration&gt;</returns>
        System.Threading.Tasks.Task<List<ChannelModeration>> PatchChannelModerationsAsync(string channelId, ChannelModerationPatch channelModerationPatch, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update a channel&#39;s moderation settings.
        /// </summary>
        /// <remarks>
        /// ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="channelModerationPatch"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelModeration&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ChannelModeration>>> PatchChannelModerationsWithHttpInfoAsync(string channelId, ChannelModerationPatch channelModerationPatch, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete sidebar category
        /// </summary>
        /// <remarks>
        /// Deletes a single sidebar category for the user on the given team. Only custom categories can be deleted. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SidebarCategory</returns>
        System.Threading.Tasks.Task<SidebarCategory> RemoveSidebarCategoryForTeamForUserAsync(string teamId, string userId, string categoryId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete sidebar category
        /// </summary>
        /// <remarks>
        /// Deletes a single sidebar category for the user on the given team. Only custom categories can be deleted. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SidebarCategory)</returns>
        System.Threading.Tasks.Task<ApiResponse<SidebarCategory>> RemoveSidebarCategoryForTeamForUserWithHttpInfoAsync(string teamId, string userId, string categoryId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Remove user from channel
        /// </summary>
        /// <remarks>
        /// Delete a channel member, effectively removing them from a channel.  In server version 5.3 and later, channel members can only be deleted from public or private channels. ##### Permissions &#x60;manage_public_channel_members&#x60; permission if the channel is public. &#x60;manage_private_channel_members&#x60; permission if the channel is private. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> RemoveUserFromChannelAsync(string channelId, string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove user from channel
        /// </summary>
        /// <remarks>
        /// Delete a channel member, effectively removing them from a channel.  In server version 5.3 and later, channel members can only be deleted from public or private channels. ##### Permissions &#x60;manage_public_channel_members&#x60; permission if the channel is public. &#x60;manage_private_channel_members&#x60; permission if the channel is private. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> RemoveUserFromChannelWithHttpInfoAsync(string channelId, string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Restore a channel
        /// </summary>
        /// <remarks>
        /// Restore channel from the provided channel id string.  __Minimum server version__: 3.10  ##### Permissions &#x60;manage_team&#x60; permission for the team of the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        System.Threading.Tasks.Task<Channel> RestoreChannelAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Restore a channel
        /// </summary>
        /// <remarks>
        /// Restore channel from the provided channel id string.  __Minimum server version__: 3.10  ##### Permissions &#x60;manage_team&#x60; permission for the team of the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        System.Threading.Tasks.Task<ApiResponse<Channel>> RestoreChannelWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search all private and open type channels across all teams
        /// </summary>
        /// <remarks>
        /// Returns all private and open type channels where &#39;term&#39; matches on the name, display name, or purpose of the channel.  Configured &#39;default&#39; channels (ex Town Square and Off-Topic) can be excluded from the results with the &#x60;exclude_default_channels&#x60; boolean parameter.  Channels that are associated (via GroupChannel records) to a given group can be excluded from the results with the &#x60;not_associated_to_group&#x60; parameter and a group id string. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAllChannelsRequest">The search terms and logic to use in the search.</param>
        /// <param name="systemConsole">Is the request from system_console. If this is set to true, it filters channels by the logged in user.  (optional, default to true)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchAllChannels200Response</returns>
        System.Threading.Tasks.Task<SearchAllChannels200Response> SearchAllChannelsAsync(SearchAllChannelsRequest searchAllChannelsRequest, bool? systemConsole = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search all private and open type channels across all teams
        /// </summary>
        /// <remarks>
        /// Returns all private and open type channels where &#39;term&#39; matches on the name, display name, or purpose of the channel.  Configured &#39;default&#39; channels (ex Town Square and Off-Topic) can be excluded from the results with the &#x60;exclude_default_channels&#x60; boolean parameter.  Channels that are associated (via GroupChannel records) to a given group can be excluded from the results with the &#x60;not_associated_to_group&#x60; parameter and a group id string. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAllChannelsRequest">The search terms and logic to use in the search.</param>
        /// <param name="systemConsole">Is the request from system_console. If this is set to true, it filters channels by the logged in user.  (optional, default to true)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchAllChannels200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<SearchAllChannels200Response>> SearchAllChannelsWithHttpInfoAsync(SearchAllChannelsRequest searchAllChannelsRequest, bool? systemConsole = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search channels
        /// </summary>
        /// <remarks>
        /// Search public channels on a team based on the search term provided in the request body. ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  In server version 5.16 and later, a user without the &#x60;list_team_channels&#x60; permission will be able to use this endpoint, with the search results limited to the channels that the user is a member of. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchChannelsRequest">Search criteria</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        System.Threading.Tasks.Task<List<Channel>> SearchChannelsAsync(string teamId, SearchChannelsRequest searchChannelsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search channels
        /// </summary>
        /// <remarks>
        /// Search public channels on a team based on the search term provided in the request body. ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  In server version 5.16 and later, a user without the &#x60;list_team_channels&#x60; permission will be able to use this endpoint, with the search results limited to the channels that the user is a member of. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchChannelsRequest">Search criteria</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Channel>>> SearchChannelsWithHttpInfoAsync(string teamId, SearchChannelsRequest searchChannelsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search Group Channels
        /// </summary>
        /// <remarks>
        /// Get a list of group channels for a user which members&#39; usernames match the search term.  __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchGroupChannelsRequest">Search criteria</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        System.Threading.Tasks.Task<List<Channel>> SearchGroupChannelsAsync(SearchGroupChannelsRequest searchGroupChannelsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search Group Channels
        /// </summary>
        /// <remarks>
        /// Get a list of group channels for a user which members&#39; usernames match the search term.  __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchGroupChannelsRequest">Search criteria</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Channel>>> SearchGroupChannelsWithHttpInfoAsync(SearchGroupChannelsRequest searchGroupChannelsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a channel
        /// </summary>
        /// <remarks>
        /// Update a channel. The fields that can be updated are listed as parameters. Omitted fields will be treated as blanks. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelRequest">Channel object to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        System.Threading.Tasks.Task<Channel> UpdateChannelAsync(string channelId, UpdateChannelRequest updateChannelRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update a channel
        /// </summary>
        /// <remarks>
        /// Update a channel. The fields that can be updated are listed as parameters. Omitted fields will be treated as blanks. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelRequest">Channel object to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        System.Threading.Tasks.Task<ApiResponse<Channel>> UpdateChannelWithHttpInfoAsync(string channelId, UpdateChannelRequest updateChannelRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update the scheme-derived roles of a channel member.
        /// </summary>
        /// <remarks>
        /// Update a channel member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary channel member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a channel admin. __Minimum server version__: 5.0 ##### Permissions Must be authenticated and have the &#x60;manage_channel_roles&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> UpdateChannelMemberSchemeRolesAsync(string channelId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update the scheme-derived roles of a channel member.
        /// </summary>
        /// <remarks>
        /// Update a channel member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary channel member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a channel admin. __Minimum server version__: 5.0 ##### Permissions Must be authenticated and have the &#x60;manage_channel_roles&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> UpdateChannelMemberSchemeRolesWithHttpInfoAsync(string channelId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update channel notifications
        /// </summary>
        /// <remarks>
        /// Update a user&#39;s notification properties for a channel. Only the provided fields are updated. ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="channelNotifyProps"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> UpdateChannelNotifyPropsAsync(string channelId, string userId, ChannelNotifyProps channelNotifyProps, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update channel notifications
        /// </summary>
        /// <remarks>
        /// Update a user&#39;s notification properties for a channel. Only the provided fields are updated. ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="channelNotifyProps"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> UpdateChannelNotifyPropsWithHttpInfoAsync(string channelId, string userId, ChannelNotifyProps channelNotifyProps, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update channel&#39;s privacy
        /// </summary>
        /// <remarks>
        /// Updates channel&#39;s privacy allowing changing a channel from Public to Private and back.  __Minimum server version__: 5.16  ##### Permissions &#x60;manage_team&#x60; permission for the channels team on version &lt; 5.28. &#x60;convert_public_channel_to_private&#x60; permission for the channel if updating privacy to &#39;P&#39; on version &gt;&#x3D; 5.28. &#x60;convert_private_channel_to_public&#x60; permission for the channel if updating privacy to &#39;O&#39; on version &gt;&#x3D; 5.28. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelPrivacyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        System.Threading.Tasks.Task<Channel> UpdateChannelPrivacyAsync(string channelId, UpdateChannelPrivacyRequest updateChannelPrivacyRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update channel&#39;s privacy
        /// </summary>
        /// <remarks>
        /// Updates channel&#39;s privacy allowing changing a channel from Public to Private and back.  __Minimum server version__: 5.16  ##### Permissions &#x60;manage_team&#x60; permission for the channels team on version &lt; 5.28. &#x60;convert_public_channel_to_private&#x60; permission for the channel if updating privacy to &#39;P&#39; on version &gt;&#x3D; 5.28. &#x60;convert_private_channel_to_public&#x60; permission for the channel if updating privacy to &#39;O&#39; on version &gt;&#x3D; 5.28. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelPrivacyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        System.Threading.Tasks.Task<ApiResponse<Channel>> UpdateChannelPrivacyWithHttpInfoAsync(string channelId, UpdateChannelPrivacyRequest updateChannelPrivacyRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update channel roles
        /// </summary>
        /// <remarks>
        /// Update a user&#39;s roles for a channel. ##### Permissions Must have &#x60;manage_channel_roles&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited channel roles to assign to the user</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> UpdateChannelRolesAsync(string channelId, string userId, UpdateUserRolesRequest updateUserRolesRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update channel roles
        /// </summary>
        /// <remarks>
        /// Update a user&#39;s roles for a channel. ##### Permissions Must have &#x60;manage_channel_roles&#x60; permission for the channel. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited channel roles to assign to the user</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> UpdateChannelRolesWithHttpInfoAsync(string channelId, string userId, UpdateUserRolesRequest updateUserRolesRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set a channel&#39;s scheme
        /// </summary>
        /// <remarks>
        /// Set a channel&#39;s scheme, more specifically sets the scheme_id value of a channel record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 4.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> UpdateChannelSchemeAsync(string channelId, UpdateTeamSchemeRequest updateTeamSchemeRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Set a channel&#39;s scheme
        /// </summary>
        /// <remarks>
        /// Set a channel&#39;s scheme, more specifically sets the scheme_id value of a channel record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 4.10 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> UpdateChannelSchemeWithHttpInfoAsync(string channelId, UpdateTeamSchemeRequest updateTeamSchemeRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update user&#39;s sidebar categories
        /// </summary>
        /// <remarks>
        /// Update any number of sidebar categories for the user on the given team. This can be used to reorder the channels in these categories. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SidebarCategory</returns>
        System.Threading.Tasks.Task<SidebarCategory> UpdateSidebarCategoriesForTeamForUserAsync(string teamId, string userId, List<SidebarCategory> sidebarCategory, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update user&#39;s sidebar categories
        /// </summary>
        /// <remarks>
        /// Update any number of sidebar categories for the user on the given team. This can be used to reorder the channels in these categories. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SidebarCategory)</returns>
        System.Threading.Tasks.Task<ApiResponse<SidebarCategory>> UpdateSidebarCategoriesForTeamForUserWithHttpInfoAsync(string teamId, string userId, List<SidebarCategory> sidebarCategory, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update sidebar category
        /// </summary>
        /// <remarks>
        /// Updates a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SidebarCategory</returns>
        System.Threading.Tasks.Task<SidebarCategory> UpdateSidebarCategoryForTeamForUserAsync(string teamId, string userId, string categoryId, SidebarCategory sidebarCategory, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update sidebar category
        /// </summary>
        /// <remarks>
        /// Updates a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SidebarCategory)</returns>
        System.Threading.Tasks.Task<ApiResponse<SidebarCategory>> UpdateSidebarCategoryForTeamForUserWithHttpInfoAsync(string teamId, string userId, string categoryId, SidebarCategory sidebarCategory, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update user&#39;s sidebar category order
        /// </summary>
        /// <remarks>
        /// Updates the order of the sidebar categories for a user on the given team. The provided array must include the IDs of all categories on the team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        System.Threading.Tasks.Task<List<string>> UpdateSidebarCategoryOrderForTeamForUserAsync(string teamId, string userId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update user&#39;s sidebar category order
        /// </summary>
        /// <remarks>
        /// Updates the order of the sidebar categories for a user on the given team. The provided array must include the IDs of all categories on the team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<string>>> UpdateSidebarCategoryOrderForTeamForUserWithHttpInfoAsync(string teamId, string userId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// View channel
        /// </summary>
        /// <remarks>
        /// Perform all the actions involved in viewing a channel. This includes marking channels as read, clearing push notifications, and updating the active channel. ##### Permissions Must be logged in as user or have &#x60;edit_other_users&#x60; permission.  __Response only includes &#x60;last_viewed_at_times&#x60; in Mattermost server 4.3 and newer.__ 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID to perform the view action for</param>
        /// <param name="viewChannelRequest">Paremeters affecting how and which channels to view</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ViewChannel200Response</returns>
        System.Threading.Tasks.Task<ViewChannel200Response> ViewChannelAsync(string userId, ViewChannelRequest viewChannelRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// View channel
        /// </summary>
        /// <remarks>
        /// Perform all the actions involved in viewing a channel. This includes marking channels as read, clearing push notifications, and updating the active channel. ##### Permissions Must be logged in as user or have &#x60;edit_other_users&#x60; permission.  __Response only includes &#x60;last_viewed_at_times&#x60; in Mattermost server 4.3 and newer.__ 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID to perform the view action for</param>
        /// <param name="viewChannelRequest">Paremeters affecting how and which channels to view</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ViewChannel200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<ViewChannel200Response>> ViewChannelWithHttpInfoAsync(string userId, ViewChannelRequest viewChannelRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IChannelsApi : IChannelsApiSync, IChannelsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class ChannelsApi : IDisposable, IChannelsApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChannelsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public ChannelsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChannelsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public ChannelsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="ChannelsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public ChannelsApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="ChannelsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public ChannelsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChannelsApi"/> class.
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
        public ChannelsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ChannelsApi"/> class using Configuration object.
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
        public ChannelsApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ChannelsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public ChannelsApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Add user(s) to channel Add a user(s) to a channel by creating a channel member object(s).
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID</param>
        /// <param name="addChannelMemberRequest"></param>
        /// <returns>ChannelMember</returns>
        public ChannelMember AddChannelMember(string channelId, AddChannelMemberRequest addChannelMemberRequest)
        {
            MattermostClient.Net.Client.ApiResponse<ChannelMember> localVarResponse = AddChannelMemberWithHttpInfo(channelId, addChannelMemberRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add user(s) to channel Add a user(s) to a channel by creating a channel member object(s).
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID</param>
        /// <param name="addChannelMemberRequest"></param>
        /// <returns>ApiResponse of ChannelMember</returns>
        public MattermostClient.Net.Client.ApiResponse<ChannelMember> AddChannelMemberWithHttpInfo(string channelId, AddChannelMemberRequest addChannelMemberRequest)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->AddChannelMember");

            // verify the required parameter 'addChannelMemberRequest' is set
            if (addChannelMemberRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'addChannelMemberRequest' when calling ChannelsApi->AddChannelMember");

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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = addChannelMemberRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<ChannelMember>("/api/v4/channels/{channel_id}/members", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddChannelMember", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Add user(s) to channel Add a user(s) to a channel by creating a channel member object(s).
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID</param>
        /// <param name="addChannelMemberRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ChannelMember</returns>
        public async System.Threading.Tasks.Task<ChannelMember> AddChannelMemberAsync(string channelId, AddChannelMemberRequest addChannelMemberRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<ChannelMember> localVarResponse = await AddChannelMemberWithHttpInfoAsync(channelId, addChannelMemberRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add user(s) to channel Add a user(s) to a channel by creating a channel member object(s).
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">The channel ID</param>
        /// <param name="addChannelMemberRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ChannelMember)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<ChannelMember>> AddChannelMemberWithHttpInfoAsync(string channelId, AddChannelMemberRequest addChannelMemberRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->AddChannelMember");

            // verify the required parameter 'addChannelMemberRequest' is set
            if (addChannelMemberRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'addChannelMemberRequest' when calling ChannelsApi->AddChannelMember");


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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = addChannelMemberRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ChannelMember>("/api/v4/channels/{channel_id}/members", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddChannelMember", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Autocomplete channels Autocomplete public channels on a team based on the search term provided in the request URL.  __Minimum server version__: 4.7  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <returns>List&lt;Channel&gt;</returns>
        public List<Channel> AutocompleteChannelsForTeam(string teamId, string name)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = AutocompleteChannelsForTeamWithHttpInfo(teamId, name);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Autocomplete channels Autocomplete public channels on a team based on the search term provided in the request URL.  __Minimum server version__: 4.7  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Channel>> AutocompleteChannelsForTeamWithHttpInfo(string teamId, string name)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->AutocompleteChannelsForTeam");

            // verify the required parameter 'name' is set
            if (name == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'name' when calling ChannelsApi->AutocompleteChannelsForTeam");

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
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "name", name));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<Channel>>("/api/v4/teams/{team_id}/channels/autocomplete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AutocompleteChannelsForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Autocomplete channels Autocomplete public channels on a team based on the search term provided in the request URL.  __Minimum server version__: 4.7  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        public async System.Threading.Tasks.Task<List<Channel>> AutocompleteChannelsForTeamAsync(string teamId, string name, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = await AutocompleteChannelsForTeamWithHttpInfoAsync(teamId, name, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Autocomplete channels Autocomplete public channels on a team based on the search term provided in the request URL.  __Minimum server version__: 4.7  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Channel>>> AutocompleteChannelsForTeamWithHttpInfoAsync(string teamId, string name, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->AutocompleteChannelsForTeam");

            // verify the required parameter 'name' is set
            if (name == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'name' when calling ChannelsApi->AutocompleteChannelsForTeam");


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
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "name", name));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Channel>>("/api/v4/teams/{team_id}/channels/autocomplete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AutocompleteChannelsForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Autocomplete channels for search Autocomplete your channels on a team based on the search term provided in the request URL.  __Minimum server version__: 5.4  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <returns>List&lt;Channel&gt;</returns>
        public List<Channel> AutocompleteChannelsForTeamForSearch(string teamId, string name)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = AutocompleteChannelsForTeamForSearchWithHttpInfo(teamId, name);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Autocomplete channels for search Autocomplete your channels on a team based on the search term provided in the request URL.  __Minimum server version__: 5.4  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Channel>> AutocompleteChannelsForTeamForSearchWithHttpInfo(string teamId, string name)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->AutocompleteChannelsForTeamForSearch");

            // verify the required parameter 'name' is set
            if (name == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'name' when calling ChannelsApi->AutocompleteChannelsForTeamForSearch");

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
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "name", name));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<Channel>>("/api/v4/teams/{team_id}/channels/search_autocomplete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AutocompleteChannelsForTeamForSearch", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Autocomplete channels for search Autocomplete your channels on a team based on the search term provided in the request URL.  __Minimum server version__: 5.4  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        public async System.Threading.Tasks.Task<List<Channel>> AutocompleteChannelsForTeamForSearchAsync(string teamId, string name, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = await AutocompleteChannelsForTeamForSearchWithHttpInfoAsync(teamId, name, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Autocomplete channels for search Autocomplete your channels on a team based on the search term provided in the request URL.  __Minimum server version__: 5.4  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="name">Name or display name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Channel>>> AutocompleteChannelsForTeamForSearchWithHttpInfoAsync(string teamId, string name, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->AutocompleteChannelsForTeamForSearch");

            // verify the required parameter 'name' is set
            if (name == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'name' when calling ChannelsApi->AutocompleteChannelsForTeamForSearch");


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
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "name", name));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Channel>>("/api/v4/teams/{team_id}/channels/search_autocomplete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AutocompleteChannelsForTeamForSearch", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Channel members minus group members. Get the set of users who are members of the channel minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <returns></returns>
        public void ChannelMembersMinusGroupMembers(string channelId, string groupIds, int? page = default, int? perPage = default)
        {
            ChannelMembersMinusGroupMembersWithHttpInfo(channelId, groupIds, page, perPage);
        }

        /// <summary>
        /// Channel members minus group members. Get the set of users who are members of the channel minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> ChannelMembersMinusGroupMembersWithHttpInfo(string channelId, string groupIds, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->ChannelMembersMinusGroupMembers");

            // verify the required parameter 'groupIds' is set
            if (groupIds == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupIds' when calling ChannelsApi->ChannelMembersMinusGroupMembers");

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
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "group_ids", groupIds));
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
            var localVarResponse = this.Client.Get<Object>("/api/v4/channels/{channel_id}/members_minus_group_members", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ChannelMembersMinusGroupMembers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Channel members minus group members. Get the set of users who are members of the channel minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task ChannelMembersMinusGroupMembersAsync(string channelId, string groupIds, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            await ChannelMembersMinusGroupMembersWithHttpInfoAsync(channelId, groupIds, page, perPage, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Channel members minus group members. Get the set of users who are members of the channel minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> ChannelMembersMinusGroupMembersWithHttpInfoAsync(string channelId, string groupIds, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->ChannelMembersMinusGroupMembers");

            // verify the required parameter 'groupIds' is set
            if (groupIds == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupIds' when calling ChannelsApi->ChannelMembersMinusGroupMembers");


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
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "group_ids", groupIds));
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<Object>("/api/v4/channels/{channel_id}/members_minus_group_members", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ChannelMembersMinusGroupMembers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a channel Create a new channel. ##### Permissions If creating a public channel, &#x60;create_public_channel&#x60; permission is required. If creating a private channel, &#x60;create_private_channel&#x60; permission is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createChannelRequest">Channel object to be created</param>
        /// <returns>Channel</returns>
        public Channel CreateChannel(CreateChannelRequest createChannelRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = CreateChannelWithHttpInfo(createChannelRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a channel Create a new channel. ##### Permissions If creating a public channel, &#x60;create_public_channel&#x60; permission is required. If creating a private channel, &#x60;create_private_channel&#x60; permission is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createChannelRequest">Channel object to be created</param>
        /// <returns>ApiResponse of Channel</returns>
        public MattermostClient.Net.Client.ApiResponse<Channel> CreateChannelWithHttpInfo(CreateChannelRequest createChannelRequest)
        {
            // verify the required parameter 'createChannelRequest' is set
            if (createChannelRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createChannelRequest' when calling ChannelsApi->CreateChannel");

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

            localVarRequestOptions.Data = createChannelRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Channel>("/api/v4/channels", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a channel Create a new channel. ##### Permissions If creating a public channel, &#x60;create_public_channel&#x60; permission is required. If creating a private channel, &#x60;create_private_channel&#x60; permission is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createChannelRequest">Channel object to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        public async System.Threading.Tasks.Task<Channel> CreateChannelAsync(CreateChannelRequest createChannelRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = await CreateChannelWithHttpInfoAsync(createChannelRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a channel Create a new channel. ##### Permissions If creating a public channel, &#x60;create_public_channel&#x60; permission is required. If creating a private channel, &#x60;create_private_channel&#x60; permission is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createChannelRequest">Channel object to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Channel>> CreateChannelWithHttpInfoAsync(CreateChannelRequest createChannelRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'createChannelRequest' is set
            if (createChannelRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createChannelRequest' when calling ChannelsApi->CreateChannel");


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

            localVarRequestOptions.Data = createChannelRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Channel>("/api/v4/channels", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a direct message channel Create a new direct message channel between two users. ##### Permissions Must be one of the two users and have &#x60;create_direct_channel&#x60; permission. Having the &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">The two user ids to be in the direct message</param>
        /// <returns>Channel</returns>
        public Channel CreateDirectChannel(List<string> requestBody)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = CreateDirectChannelWithHttpInfo(requestBody);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a direct message channel Create a new direct message channel between two users. ##### Permissions Must be one of the two users and have &#x60;create_direct_channel&#x60; permission. Having the &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">The two user ids to be in the direct message</param>
        /// <returns>ApiResponse of Channel</returns>
        public MattermostClient.Net.Client.ApiResponse<Channel> CreateDirectChannelWithHttpInfo(List<string> requestBody)
        {
            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling ChannelsApi->CreateDirectChannel");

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
            var localVarResponse = this.Client.Post<Channel>("/api/v4/channels/direct", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateDirectChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a direct message channel Create a new direct message channel between two users. ##### Permissions Must be one of the two users and have &#x60;create_direct_channel&#x60; permission. Having the &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">The two user ids to be in the direct message</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        public async System.Threading.Tasks.Task<Channel> CreateDirectChannelAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = await CreateDirectChannelWithHttpInfoAsync(requestBody, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a direct message channel Create a new direct message channel between two users. ##### Permissions Must be one of the two users and have &#x60;create_direct_channel&#x60; permission. Having the &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">The two user ids to be in the direct message</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Channel>> CreateDirectChannelWithHttpInfoAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling ChannelsApi->CreateDirectChannel");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<Channel>("/api/v4/channels/direct", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateDirectChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a group message channel Create a new group message channel to group of users. If the logged in user&#39;s id is not included in the list, it will be appended to the end. ##### Permissions Must have &#x60;create_group_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">User ids to be in the group message channel.</param>
        /// <returns>Channel</returns>
        public Channel CreateGroupChannel(List<string> requestBody)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = CreateGroupChannelWithHttpInfo(requestBody);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a group message channel Create a new group message channel to group of users. If the logged in user&#39;s id is not included in the list, it will be appended to the end. ##### Permissions Must have &#x60;create_group_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">User ids to be in the group message channel.</param>
        /// <returns>ApiResponse of Channel</returns>
        public MattermostClient.Net.Client.ApiResponse<Channel> CreateGroupChannelWithHttpInfo(List<string> requestBody)
        {
            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling ChannelsApi->CreateGroupChannel");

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
            var localVarResponse = this.Client.Post<Channel>("/api/v4/channels/group", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroupChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a group message channel Create a new group message channel to group of users. If the logged in user&#39;s id is not included in the list, it will be appended to the end. ##### Permissions Must have &#x60;create_group_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">User ids to be in the group message channel.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        public async System.Threading.Tasks.Task<Channel> CreateGroupChannelAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = await CreateGroupChannelWithHttpInfoAsync(requestBody, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a group message channel Create a new group message channel to group of users. If the logged in user&#39;s id is not included in the list, it will be appended to the end. ##### Permissions Must have &#x60;create_group_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">User ids to be in the group message channel.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Channel>> CreateGroupChannelWithHttpInfoAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling ChannelsApi->CreateGroupChannel");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<Channel>("/api/v4/channels/group", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroupChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create user&#39;s sidebar category Create a custom sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <returns>SidebarCategory</returns>
        public SidebarCategory CreateSidebarCategoryForTeamForUser(string teamId, string userId, SidebarCategory sidebarCategory)
        {
            MattermostClient.Net.Client.ApiResponse<SidebarCategory> localVarResponse = CreateSidebarCategoryForTeamForUserWithHttpInfo(teamId, userId, sidebarCategory);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create user&#39;s sidebar category Create a custom sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <returns>ApiResponse of SidebarCategory</returns>
        public MattermostClient.Net.Client.ApiResponse<SidebarCategory> CreateSidebarCategoryForTeamForUserWithHttpInfo(string teamId, string userId, SidebarCategory sidebarCategory)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->CreateSidebarCategoryForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->CreateSidebarCategoryForTeamForUser");

            // verify the required parameter 'sidebarCategory' is set
            if (sidebarCategory == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'sidebarCategory' when calling ChannelsApi->CreateSidebarCategoryForTeamForUser");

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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = sidebarCategory;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<SidebarCategory>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateSidebarCategoryForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create user&#39;s sidebar category Create a custom sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SidebarCategory</returns>
        public async System.Threading.Tasks.Task<SidebarCategory> CreateSidebarCategoryForTeamForUserAsync(string teamId, string userId, SidebarCategory sidebarCategory, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<SidebarCategory> localVarResponse = await CreateSidebarCategoryForTeamForUserWithHttpInfoAsync(teamId, userId, sidebarCategory, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create user&#39;s sidebar category Create a custom sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SidebarCategory)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<SidebarCategory>> CreateSidebarCategoryForTeamForUserWithHttpInfoAsync(string teamId, string userId, SidebarCategory sidebarCategory, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->CreateSidebarCategoryForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->CreateSidebarCategoryForTeamForUser");

            // verify the required parameter 'sidebarCategory' is set
            if (sidebarCategory == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'sidebarCategory' when calling ChannelsApi->CreateSidebarCategoryForTeamForUser");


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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = sidebarCategory;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<SidebarCategory>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateSidebarCategoryForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a channel Archives a channel. This will set the &#x60;deleteAt&#x60; to the current timestamp in the database. Soft deleted channels may not be accessible in the user interface. They can be viewed and unarchived in the **System Console &gt; User Management &gt; Channels** based on your license. Direct and group message channels cannot be deleted.  As of server version 5.28, optionally use the &#x60;permanent&#x3D;true&#x60; query parameter to permanently delete the channel for compliance reasons. To use this feature &#x60;ServiceSettings.EnableAPIChannelDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration.  If you permanently delete a channel this action is not recoverable outside of a database backup.  ##### Permissions &#x60;delete_public_channel&#x60; permission if the channel is public, &#x60;delete_private_channel&#x60; permission if the channel is private, or have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK DeleteChannel(string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = DeleteChannelWithHttpInfo(channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a channel Archives a channel. This will set the &#x60;deleteAt&#x60; to the current timestamp in the database. Soft deleted channels may not be accessible in the user interface. They can be viewed and unarchived in the **System Console &gt; User Management &gt; Channels** based on your license. Direct and group message channels cannot be deleted.  As of server version 5.28, optionally use the &#x60;permanent&#x3D;true&#x60; query parameter to permanently delete the channel for compliance reasons. To use this feature &#x60;ServiceSettings.EnableAPIChannelDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration.  If you permanently delete a channel this action is not recoverable outside of a database backup.  ##### Permissions &#x60;delete_public_channel&#x60; permission if the channel is public, &#x60;delete_private_channel&#x60; permission if the channel is private, or have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> DeleteChannelWithHttpInfo(string channelId)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->DeleteChannel");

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
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/channels/{channel_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a channel Archives a channel. This will set the &#x60;deleteAt&#x60; to the current timestamp in the database. Soft deleted channels may not be accessible in the user interface. They can be viewed and unarchived in the **System Console &gt; User Management &gt; Channels** based on your license. Direct and group message channels cannot be deleted.  As of server version 5.28, optionally use the &#x60;permanent&#x3D;true&#x60; query parameter to permanently delete the channel for compliance reasons. To use this feature &#x60;ServiceSettings.EnableAPIChannelDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration.  If you permanently delete a channel this action is not recoverable outside of a database backup.  ##### Permissions &#x60;delete_public_channel&#x60; permission if the channel is public, &#x60;delete_private_channel&#x60; permission if the channel is private, or have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> DeleteChannelAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await DeleteChannelWithHttpInfoAsync(channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a channel Archives a channel. This will set the &#x60;deleteAt&#x60; to the current timestamp in the database. Soft deleted channels may not be accessible in the user interface. They can be viewed and unarchived in the **System Console &gt; User Management &gt; Channels** based on your license. Direct and group message channels cannot be deleted.  As of server version 5.28, optionally use the &#x60;permanent&#x3D;true&#x60; query parameter to permanently delete the channel for compliance reasons. To use this feature &#x60;ServiceSettings.EnableAPIChannelDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration.  If you permanently delete a channel this action is not recoverable outside of a database backup.  ##### Permissions &#x60;delete_public_channel&#x60; permission if the channel is public, &#x60;delete_private_channel&#x60; permission if the channel is private, or have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> DeleteChannelWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->DeleteChannel");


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

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/channels/{channel_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a list of all channels ##### Permissions &#x60;manage_system&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notAssociatedToGroup">A group id to exclude channels that are associated with that group via GroupChannel records. This can also be left blank with &#x60;not_associated_to_group&#x3D;&#x60;. (optional)</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 0)</param>
        /// <param name="excludeDefaultChannels">Whether to exclude default channels (ex Town Square, Off-Topic) from the results. (optional, default to false)</param>
        /// <param name="includeDeleted">Include channels that have been archived. This correlates to the &#x60;DeleteAt&#x60; flag being set in the database. (optional, default to false)</param>
        /// <param name="includeTotalCount">Appends a total count of returned channels inside the response object - ex: &#x60;{ \&quot;channels\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, channels which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <returns>List&lt;ChannelWithTeamData&gt;</returns>
        public List<ChannelWithTeamData> GetAllChannels(string? notAssociatedToGroup = default, int? page = default, int? perPage = default, bool? excludeDefaultChannels = default, bool? includeDeleted = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelWithTeamData>> localVarResponse = GetAllChannelsWithHttpInfo(notAssociatedToGroup, page, perPage, excludeDefaultChannels, includeDeleted, includeTotalCount, excludePolicyConstrained);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of all channels ##### Permissions &#x60;manage_system&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notAssociatedToGroup">A group id to exclude channels that are associated with that group via GroupChannel records. This can also be left blank with &#x60;not_associated_to_group&#x3D;&#x60;. (optional)</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 0)</param>
        /// <param name="excludeDefaultChannels">Whether to exclude default channels (ex Town Square, Off-Topic) from the results. (optional, default to false)</param>
        /// <param name="includeDeleted">Include channels that have been archived. This correlates to the &#x60;DeleteAt&#x60; flag being set in the database. (optional, default to false)</param>
        /// <param name="includeTotalCount">Appends a total count of returned channels inside the response object - ex: &#x60;{ \&quot;channels\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, channels which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;ChannelWithTeamData&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<ChannelWithTeamData>> GetAllChannelsWithHttpInfo(string? notAssociatedToGroup = default, int? page = default, int? perPage = default, bool? excludeDefaultChannels = default, bool? includeDeleted = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default)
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

            if (notAssociatedToGroup != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "not_associated_to_group", notAssociatedToGroup));
            }
            if (page != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "page", page));
            }
            if (perPage != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "per_page", perPage));
            }
            if (excludeDefaultChannels != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_default_channels", excludeDefaultChannels));
            }
            if (includeDeleted != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_deleted", includeDeleted));
            }
            if (includeTotalCount != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_total_count", includeTotalCount));
            }
            if (excludePolicyConstrained != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_policy_constrained", excludePolicyConstrained));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<ChannelWithTeamData>>("/api/v4/channels", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAllChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a list of all channels ##### Permissions &#x60;manage_system&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notAssociatedToGroup">A group id to exclude channels that are associated with that group via GroupChannel records. This can also be left blank with &#x60;not_associated_to_group&#x3D;&#x60;. (optional)</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 0)</param>
        /// <param name="excludeDefaultChannels">Whether to exclude default channels (ex Town Square, Off-Topic) from the results. (optional, default to false)</param>
        /// <param name="includeDeleted">Include channels that have been archived. This correlates to the &#x60;DeleteAt&#x60; flag being set in the database. (optional, default to false)</param>
        /// <param name="includeTotalCount">Appends a total count of returned channels inside the response object - ex: &#x60;{ \&quot;channels\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, channels which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelWithTeamData&gt;</returns>
        public async System.Threading.Tasks.Task<List<ChannelWithTeamData>> GetAllChannelsAsync(string? notAssociatedToGroup = default, int? page = default, int? perPage = default, bool? excludeDefaultChannels = default, bool? includeDeleted = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelWithTeamData>> localVarResponse = await GetAllChannelsWithHttpInfoAsync(notAssociatedToGroup, page, perPage, excludeDefaultChannels, includeDeleted, includeTotalCount, excludePolicyConstrained, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of all channels ##### Permissions &#x60;manage_system&#x60; 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="notAssociatedToGroup">A group id to exclude channels that are associated with that group via GroupChannel records. This can also be left blank with &#x60;not_associated_to_group&#x3D;&#x60;. (optional)</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of channels per page. (optional, default to 0)</param>
        /// <param name="excludeDefaultChannels">Whether to exclude default channels (ex Town Square, Off-Topic) from the results. (optional, default to false)</param>
        /// <param name="includeDeleted">Include channels that have been archived. This correlates to the &#x60;DeleteAt&#x60; flag being set in the database. (optional, default to false)</param>
        /// <param name="includeTotalCount">Appends a total count of returned channels inside the response object - ex: &#x60;{ \&quot;channels\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, channels which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelWithTeamData&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<ChannelWithTeamData>>> GetAllChannelsWithHttpInfoAsync(string? notAssociatedToGroup = default, int? page = default, int? perPage = default, bool? excludeDefaultChannels = default, bool? includeDeleted = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default, System.Threading.CancellationToken cancellationToken = default)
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

            if (notAssociatedToGroup != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "not_associated_to_group", notAssociatedToGroup));
            }
            if (page != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "page", page));
            }
            if (perPage != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "per_page", perPage));
            }
            if (excludeDefaultChannels != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_default_channels", excludeDefaultChannels));
            }
            if (includeDeleted != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_deleted", includeDeleted));
            }
            if (includeTotalCount != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_total_count", includeTotalCount));
            }
            if (excludePolicyConstrained != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_policy_constrained", excludePolicyConstrained));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<ChannelWithTeamData>>("/api/v4/channels", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAllChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a channel Get channel from the provided channel id string. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>Channel</returns>
        public Channel GetChannel(string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = GetChannelWithHttpInfo(channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a channel Get channel from the provided channel id string. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of Channel</returns>
        public MattermostClient.Net.Client.ApiResponse<Channel> GetChannelWithHttpInfo(string channelId)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannel");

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
            var localVarResponse = this.Client.Get<Channel>("/api/v4/channels/{channel_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a channel Get channel from the provided channel id string. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        public async System.Threading.Tasks.Task<Channel> GetChannelAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = await GetChannelWithHttpInfoAsync(channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a channel Get channel from the provided channel id string. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Channel>> GetChannelWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannel");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<Channel>("/api/v4/channels/{channel_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannel", localVarResponse);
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
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelAccessControlAttributes");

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
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelAccessControlAttributes");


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
        /// Get a channel by name Gets channel from the provided team id and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <returns>Channel</returns>
        public Channel GetChannelByName(string teamId, string channelName, bool? includeDeleted = default)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = GetChannelByNameWithHttpInfo(teamId, channelName, includeDeleted);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a channel by name Gets channel from the provided team id and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <returns>ApiResponse of Channel</returns>
        public MattermostClient.Net.Client.ApiResponse<Channel> GetChannelByNameWithHttpInfo(string teamId, string channelName, bool? includeDeleted = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetChannelByName");

            // verify the required parameter 'channelName' is set
            if (channelName == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelName' when calling ChannelsApi->GetChannelByName");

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
            localVarRequestOptions.PathParameters.Add("channel_name", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelName)); // path parameter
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
            var localVarResponse = this.Client.Get<Channel>("/api/v4/teams/{team_id}/channels/name/{channel_name}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelByName", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a channel by name Gets channel from the provided team id and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        public async System.Threading.Tasks.Task<Channel> GetChannelByNameAsync(string teamId, string channelName, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = await GetChannelByNameWithHttpInfoAsync(teamId, channelName, includeDeleted, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a channel by name Gets channel from the provided team id and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Channel>> GetChannelByNameWithHttpInfoAsync(string teamId, string channelName, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetChannelByName");

            // verify the required parameter 'channelName' is set
            if (channelName == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelName' when calling ChannelsApi->GetChannelByName");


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
            localVarRequestOptions.PathParameters.Add("channel_name", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelName)); // path parameter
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<Channel>("/api/v4/teams/{team_id}/channels/name/{channel_name}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelByName", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a channel by name and team name Gets a channel from the provided team name and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamName">Team Name</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <returns>Channel</returns>
        public Channel GetChannelByNameForTeamName(string teamName, string channelName, bool? includeDeleted = default)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = GetChannelByNameForTeamNameWithHttpInfo(teamName, channelName, includeDeleted);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a channel by name and team name Gets a channel from the provided team name and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamName">Team Name</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <returns>ApiResponse of Channel</returns>
        public MattermostClient.Net.Client.ApiResponse<Channel> GetChannelByNameForTeamNameWithHttpInfo(string teamName, string channelName, bool? includeDeleted = default)
        {
            // verify the required parameter 'teamName' is set
            if (teamName == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamName' when calling ChannelsApi->GetChannelByNameForTeamName");

            // verify the required parameter 'channelName' is set
            if (channelName == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelName' when calling ChannelsApi->GetChannelByNameForTeamName");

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

            localVarRequestOptions.PathParameters.Add("team_name", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamName)); // path parameter
            localVarRequestOptions.PathParameters.Add("channel_name", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelName)); // path parameter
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
            var localVarResponse = this.Client.Get<Channel>("/api/v4/teams/name/{team_name}/channels/name/{channel_name}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelByNameForTeamName", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a channel by name and team name Gets a channel from the provided team name and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamName">Team Name</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        public async System.Threading.Tasks.Task<Channel> GetChannelByNameForTeamNameAsync(string teamName, string channelName, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = await GetChannelByNameForTeamNameWithHttpInfoAsync(teamName, channelName, includeDeleted, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a channel by name and team name Gets a channel from the provided team name and channel name strings. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamName">Team Name</param>
        /// <param name="channelName">Channel Name</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (Mattermost Server 5.26.0+) (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Channel>> GetChannelByNameForTeamNameWithHttpInfoAsync(string teamName, string channelName, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamName' is set
            if (teamName == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamName' when calling ChannelsApi->GetChannelByNameForTeamName");

            // verify the required parameter 'channelName' is set
            if (channelName == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelName' when calling ChannelsApi->GetChannelByNameForTeamName");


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

            localVarRequestOptions.PathParameters.Add("team_name", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamName)); // path parameter
            localVarRequestOptions.PathParameters.Add("channel_name", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelName)); // path parameter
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<Channel>("/api/v4/teams/name/{team_name}/channels/name/{channel_name}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelByNameForTeamName", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channel member Get a channel member. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>ChannelMember</returns>
        public ChannelMember GetChannelMember(string channelId, string userId)
        {
            MattermostClient.Net.Client.ApiResponse<ChannelMember> localVarResponse = GetChannelMemberWithHttpInfo(channelId, userId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channel member Get a channel member. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of ChannelMember</returns>
        public MattermostClient.Net.Client.ApiResponse<ChannelMember> GetChannelMemberWithHttpInfo(string channelId, string userId)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelMember");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetChannelMember");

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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<ChannelMember>("/api/v4/channels/{channel_id}/members/{user_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelMember", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channel member Get a channel member. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ChannelMember</returns>
        public async System.Threading.Tasks.Task<ChannelMember> GetChannelMemberAsync(string channelId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<ChannelMember> localVarResponse = await GetChannelMemberWithHttpInfoAsync(channelId, userId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channel member Get a channel member. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ChannelMember)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<ChannelMember>> GetChannelMemberWithHttpInfoAsync(string channelId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelMember");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetChannelMember");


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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<ChannelMember>("/api/v4/channels/{channel_id}/members/{user_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelMember", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Channel members counts for each group that has atleast one member in the channel Returns a set of ChannelMemberCountByGroup objects which contain a &#x60;group_id&#x60;, &#x60;channel_member_count&#x60; and a &#x60;channel_member_timezones_count&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the given channel. __Minimum server version__: 5.24 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="includeTimezones">Defines if member timezone counts should be returned or not (optional, default to false)</param>
        /// <returns></returns>
        public void GetChannelMemberCountsByGroup(string channelId, bool? includeTimezones = default)
        {
            GetChannelMemberCountsByGroupWithHttpInfo(channelId, includeTimezones);
        }

        /// <summary>
        /// Channel members counts for each group that has atleast one member in the channel Returns a set of ChannelMemberCountByGroup objects which contain a &#x60;group_id&#x60;, &#x60;channel_member_count&#x60; and a &#x60;channel_member_timezones_count&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the given channel. __Minimum server version__: 5.24 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="includeTimezones">Defines if member timezone counts should be returned or not (optional, default to false)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> GetChannelMemberCountsByGroupWithHttpInfo(string channelId, bool? includeTimezones = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelMemberCountsByGroup");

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
            if (includeTimezones != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_timezones", includeTimezones));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<Object>("/api/v4/channels/{channel_id}/member_counts_by_group", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelMemberCountsByGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Channel members counts for each group that has atleast one member in the channel Returns a set of ChannelMemberCountByGroup objects which contain a &#x60;group_id&#x60;, &#x60;channel_member_count&#x60; and a &#x60;channel_member_timezones_count&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the given channel. __Minimum server version__: 5.24 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="includeTimezones">Defines if member timezone counts should be returned or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task GetChannelMemberCountsByGroupAsync(string channelId, bool? includeTimezones = default, System.Threading.CancellationToken cancellationToken = default)
        {
            await GetChannelMemberCountsByGroupWithHttpInfoAsync(channelId, includeTimezones, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Channel members counts for each group that has atleast one member in the channel Returns a set of ChannelMemberCountByGroup objects which contain a &#x60;group_id&#x60;, &#x60;channel_member_count&#x60; and a &#x60;channel_member_timezones_count&#x60;. ##### Permissions Must have &#x60;read_channel&#x60; permission for the given channel. __Minimum server version__: 5.24 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="includeTimezones">Defines if member timezone counts should be returned or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> GetChannelMemberCountsByGroupWithHttpInfoAsync(string channelId, bool? includeTimezones = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelMemberCountsByGroup");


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
            if (includeTimezones != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_timezones", includeTimezones));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<Object>("/api/v4/channels/{channel_id}/member_counts_by_group", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelMemberCountsByGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channel members Get a page of members for a channel. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of members per page. (optional, default to 60)</param>
        /// <returns>List&lt;ChannelMember&gt;</returns>
        public List<ChannelMember> GetChannelMembers(string channelId, int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelMember>> localVarResponse = GetChannelMembersWithHttpInfo(channelId, page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channel members Get a page of members for a channel. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of members per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;ChannelMember&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<ChannelMember>> GetChannelMembersWithHttpInfo(string channelId, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelMembers");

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

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<ChannelMember>>("/api/v4/channels/{channel_id}/members", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelMembers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channel members Get a page of members for a channel. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of members per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelMember&gt;</returns>
        public async System.Threading.Tasks.Task<List<ChannelMember>> GetChannelMembersAsync(string channelId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelMember>> localVarResponse = await GetChannelMembersWithHttpInfoAsync(channelId, page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channel members Get a page of members for a channel. ##### Permissions &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of members per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelMember&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<ChannelMember>>> GetChannelMembersWithHttpInfoAsync(string channelId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelMembers");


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

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<ChannelMember>>("/api/v4/channels/{channel_id}/members", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelMembers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channel members by ids Get a list of channel members based on the provided user ids. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="requestBody">List of user ids.</param>
        /// <returns>List&lt;ChannelMember&gt;</returns>
        public List<ChannelMember> GetChannelMembersByIds(string channelId, List<string> requestBody)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelMember>> localVarResponse = GetChannelMembersByIdsWithHttpInfo(channelId, requestBody);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channel members by ids Get a list of channel members based on the provided user ids. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="requestBody">List of user ids.</param>
        /// <returns>ApiResponse of List&lt;ChannelMember&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<ChannelMember>> GetChannelMembersByIdsWithHttpInfo(string channelId, List<string> requestBody)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelMembersByIds");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling ChannelsApi->GetChannelMembersByIds");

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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<ChannelMember>>("/api/v4/channels/{channel_id}/members/ids", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelMembersByIds", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channel members by ids Get a list of channel members based on the provided user ids. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="requestBody">List of user ids.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelMember&gt;</returns>
        public async System.Threading.Tasks.Task<List<ChannelMember>> GetChannelMembersByIdsAsync(string channelId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelMember>> localVarResponse = await GetChannelMembersByIdsWithHttpInfoAsync(channelId, requestBody, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channel members by ids Get a list of channel members based on the provided user ids. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="requestBody">List of user ids.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelMember&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<ChannelMember>>> GetChannelMembersByIdsWithHttpInfoAsync(string channelId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelMembersByIds");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling ChannelsApi->GetChannelMembersByIds");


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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<ChannelMember>>("/api/v4/channels/{channel_id}/members/ids", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelMembersByIds", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channel memberships and roles for a user Get all channel memberships and associated membership roles (i.e. &#x60;channel_user&#x60;, &#x60;channel_admin&#x60;) for a user on a specific team. ##### Permissions Logged in as the user and &#x60;view_team&#x60; permission for the team. Having &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>List&lt;ChannelMember&gt;</returns>
        public List<ChannelMember> GetChannelMembersForUser(string userId, string teamId)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelMember>> localVarResponse = GetChannelMembersForUserWithHttpInfo(userId, teamId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channel memberships and roles for a user Get all channel memberships and associated membership roles (i.e. &#x60;channel_user&#x60;, &#x60;channel_admin&#x60;) for a user on a specific team. ##### Permissions Logged in as the user and &#x60;view_team&#x60; permission for the team. Having &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of List&lt;ChannelMember&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<ChannelMember>> GetChannelMembersForUserWithHttpInfo(string userId, string teamId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetChannelMembersForUser");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetChannelMembersForUser");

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
            var localVarResponse = this.Client.Get<List<ChannelMember>>("/api/v4/users/{user_id}/teams/{team_id}/channels/members", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelMembersForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channel memberships and roles for a user Get all channel memberships and associated membership roles (i.e. &#x60;channel_user&#x60;, &#x60;channel_admin&#x60;) for a user on a specific team. ##### Permissions Logged in as the user and &#x60;view_team&#x60; permission for the team. Having &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelMember&gt;</returns>
        public async System.Threading.Tasks.Task<List<ChannelMember>> GetChannelMembersForUserAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelMember>> localVarResponse = await GetChannelMembersForUserWithHttpInfoAsync(userId, teamId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channel memberships and roles for a user Get all channel memberships and associated membership roles (i.e. &#x60;channel_user&#x60;, &#x60;channel_admin&#x60;) for a user on a specific team. ##### Permissions Logged in as the user and &#x60;view_team&#x60; permission for the team. Having &#x60;manage_system&#x60; permission voids the previous requirements. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelMember&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<ChannelMember>>> GetChannelMembersForUserWithHttpInfoAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetChannelMembersForUser");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetChannelMembersForUser");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<ChannelMember>>("/api/v4/users/{user_id}/teams/{team_id}/channels/members", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelMembersForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get timezones in a channel Get a list of timezones for the users who are in this channel.  __Minimum server version__: 5.6  ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>List&lt;string&gt;</returns>
        public List<string> GetChannelMembersTimezones(string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<List<string>> localVarResponse = GetChannelMembersTimezonesWithHttpInfo(channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get timezones in a channel Get a list of timezones for the users who are in this channel.  __Minimum server version__: 5.6  ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<string>> GetChannelMembersTimezonesWithHttpInfo(string channelId)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelMembersTimezones");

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
            var localVarResponse = this.Client.Get<List<string>>("/api/v4/channels/{channel_id}/timezones", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelMembersTimezones", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get timezones in a channel Get a list of timezones for the users who are in this channel.  __Minimum server version__: 5.6  ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        public async System.Threading.Tasks.Task<List<string>> GetChannelMembersTimezonesAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<string>> localVarResponse = await GetChannelMembersTimezonesWithHttpInfoAsync(channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get timezones in a channel Get a list of timezones for the users who are in this channel.  __Minimum server version__: 5.6  ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<string>>> GetChannelMembersTimezonesWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelMembersTimezones");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<string>>("/api/v4/channels/{channel_id}/timezones", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelMembersTimezones", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get information about channel&#39;s moderation. ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>List&lt;ChannelModeration&gt;</returns>
        public List<ChannelModeration> GetChannelModerations(string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelModeration>> localVarResponse = GetChannelModerationsWithHttpInfo(channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get information about channel&#39;s moderation. ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of List&lt;ChannelModeration&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<ChannelModeration>> GetChannelModerationsWithHttpInfo(string channelId)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelModerations");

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
            var localVarResponse = this.Client.Get<List<ChannelModeration>>("/api/v4/channels/{channel_id}/moderations", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelModerations", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get information about channel&#39;s moderation. ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelModeration&gt;</returns>
        public async System.Threading.Tasks.Task<List<ChannelModeration>> GetChannelModerationsAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelModeration>> localVarResponse = await GetChannelModerationsWithHttpInfoAsync(channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get information about channel&#39;s moderation. ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelModeration&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<ChannelModeration>>> GetChannelModerationsWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelModerations");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<ChannelModeration>>("/api/v4/channels/{channel_id}/moderations", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelModerations", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channel statistics Get statistics for a channel. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ChannelStats</returns>
        public ChannelStats GetChannelStats(string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<ChannelStats> localVarResponse = GetChannelStatsWithHttpInfo(channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channel statistics Get statistics for a channel. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of ChannelStats</returns>
        public MattermostClient.Net.Client.ApiResponse<ChannelStats> GetChannelStatsWithHttpInfo(string channelId)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelStats");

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
            var localVarResponse = this.Client.Get<ChannelStats>("/api/v4/channels/{channel_id}/stats", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelStats", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channel statistics Get statistics for a channel. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ChannelStats</returns>
        public async System.Threading.Tasks.Task<ChannelStats> GetChannelStatsAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<ChannelStats> localVarResponse = await GetChannelStatsWithHttpInfoAsync(channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channel statistics Get statistics for a channel. ##### Permissions Must have the &#x60;read_channel&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ChannelStats)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<ChannelStats>> GetChannelStatsWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelStats");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<ChannelStats>("/api/v4/channels/{channel_id}/stats", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelStats", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get unread messages Get the total unread messages and mentions for a channel for a user. ##### Permissions Must be logged in as user and have the &#x60;read_channel&#x60; permission, or have &#x60;edit_other_usrs&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ChannelUnread</returns>
        public ChannelUnread GetChannelUnread(string userId, string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<ChannelUnread> localVarResponse = GetChannelUnreadWithHttpInfo(userId, channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get unread messages Get the total unread messages and mentions for a channel for a user. ##### Permissions Must be logged in as user and have the &#x60;read_channel&#x60; permission, or have &#x60;edit_other_usrs&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of ChannelUnread</returns>
        public MattermostClient.Net.Client.ApiResponse<ChannelUnread> GetChannelUnreadWithHttpInfo(string userId, string channelId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetChannelUnread");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelUnread");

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

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<ChannelUnread>("/api/v4/users/{user_id}/channels/{channel_id}/unread", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelUnread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get unread messages Get the total unread messages and mentions for a channel for a user. ##### Permissions Must be logged in as user and have the &#x60;read_channel&#x60; permission, or have &#x60;edit_other_usrs&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ChannelUnread</returns>
        public async System.Threading.Tasks.Task<ChannelUnread> GetChannelUnreadAsync(string userId, string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<ChannelUnread> localVarResponse = await GetChannelUnreadWithHttpInfoAsync(userId, channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get unread messages Get the total unread messages and mentions for a channel for a user. ##### Permissions Must be logged in as user and have the &#x60;read_channel&#x60; permission, or have &#x60;edit_other_usrs&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ChannelUnread)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<ChannelUnread>> GetChannelUnreadWithHttpInfoAsync(string userId, string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetChannelUnread");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetChannelUnread");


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

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<ChannelUnread>("/api/v4/users/{user_id}/channels/{channel_id}/unread", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelUnread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channels for user Get all the channels on a team for a user. ##### Permissions Logged in as the user, or have &#x60;edit_other_users&#x60; permission, and &#x60;view_team&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <returns>List&lt;Channel&gt;</returns>
        public List<Channel> GetChannelsForTeamForUser(string userId, string teamId, bool? includeDeleted = default, int? lastDeleteAt = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = GetChannelsForTeamForUserWithHttpInfo(userId, teamId, includeDeleted, lastDeleteAt);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channels for user Get all the channels on a team for a user. ##### Permissions Logged in as the user, or have &#x60;edit_other_users&#x60; permission, and &#x60;view_team&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Channel>> GetChannelsForTeamForUserWithHttpInfo(string userId, string teamId, bool? includeDeleted = default, int? lastDeleteAt = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetChannelsForTeamForUser");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetChannelsForTeamForUser");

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
            if (includeDeleted != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_deleted", includeDeleted));
            }
            if (lastDeleteAt != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "last_delete_at", lastDeleteAt));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<Channel>>("/api/v4/users/{user_id}/teams/{team_id}/channels", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelsForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channels for user Get all the channels on a team for a user. ##### Permissions Logged in as the user, or have &#x60;edit_other_users&#x60; permission, and &#x60;view_team&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        public async System.Threading.Tasks.Task<List<Channel>> GetChannelsForTeamForUserAsync(string userId, string teamId, bool? includeDeleted = default, int? lastDeleteAt = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = await GetChannelsForTeamForUserWithHttpInfoAsync(userId, teamId, includeDeleted, lastDeleteAt, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channels for user Get all the channels on a team for a user. ##### Permissions Logged in as the user, or have &#x60;edit_other_users&#x60; permission, and &#x60;view_team&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Channel>>> GetChannelsForTeamForUserWithHttpInfoAsync(string userId, string teamId, bool? includeDeleted = default, int? lastDeleteAt = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetChannelsForTeamForUser");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetChannelsForTeamForUser");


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
            if (includeDeleted != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_deleted", includeDeleted));
            }
            if (lastDeleteAt != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "last_delete_at", lastDeleteAt));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Channel>>("/api/v4/users/{user_id}/teams/{team_id}/channels", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelsForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get all channels from all teams Get all channels from all teams that a user is a member of.  __Minimum server version__: 6.1  ##### Permissions  Logged in as the user, or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <returns>List&lt;Channel&gt;</returns>
        public List<Channel> GetChannelsForUser(string userId, int? lastDeleteAt = default, bool? includeDeleted = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = GetChannelsForUserWithHttpInfo(userId, lastDeleteAt, includeDeleted);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get all channels from all teams Get all channels from all teams that a user is a member of.  __Minimum server version__: 6.1  ##### Permissions  Logged in as the user, or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Channel>> GetChannelsForUserWithHttpInfo(string userId, int? lastDeleteAt = default, bool? includeDeleted = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetChannelsForUser");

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
            if (lastDeleteAt != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "last_delete_at", lastDeleteAt));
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
            var localVarResponse = this.Client.Get<List<Channel>>("/api/v4/users/{user_id}/channels", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelsForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get all channels from all teams Get all channels from all teams that a user is a member of.  __Minimum server version__: 6.1  ##### Permissions  Logged in as the user, or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        public async System.Threading.Tasks.Task<List<Channel>> GetChannelsForUserAsync(string userId, int? lastDeleteAt = default, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = await GetChannelsForUserWithHttpInfoAsync(userId, lastDeleteAt, includeDeleted, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get all channels from all teams Get all channels from all teams that a user is a member of.  __Minimum server version__: 6.1  ##### Permissions  Logged in as the user, or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">The ID of the user. This can also be \&quot;me\&quot; which will point to the current user.</param>
        /// <param name="lastDeleteAt">Filters the deleted channels by this time in epoch format. Does not have any effect if include_deleted is set to false. (optional, default to 0)</param>
        /// <param name="includeDeleted">Defines if deleted channels should be returned or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Channel>>> GetChannelsForUserWithHttpInfoAsync(string userId, int? lastDeleteAt = default, bool? includeDeleted = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetChannelsForUser");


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
            if (lastDeleteAt != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "last_delete_at", lastDeleteAt));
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Channel>>("/api/v4/users/{user_id}/channels", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannelsForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get deleted channels Get a page of deleted channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 3.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <returns>List&lt;Channel&gt;</returns>
        public List<Channel> GetDeletedChannelsForTeam(string teamId, int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = GetDeletedChannelsForTeamWithHttpInfo(teamId, page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get deleted channels Get a page of deleted channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 3.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Channel>> GetDeletedChannelsForTeamWithHttpInfo(string teamId, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetDeletedChannelsForTeam");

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
            var localVarResponse = this.Client.Get<List<Channel>>("/api/v4/teams/{team_id}/channels/deleted", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetDeletedChannelsForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get deleted channels Get a page of deleted channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 3.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        public async System.Threading.Tasks.Task<List<Channel>> GetDeletedChannelsForTeamAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = await GetDeletedChannelsForTeamWithHttpInfoAsync(teamId, page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get deleted channels Get a page of deleted channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 3.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Channel>>> GetDeletedChannelsForTeamWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetDeletedChannelsForTeam");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Channel>>("/api/v4/teams/{team_id}/channels/deleted", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetDeletedChannelsForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get common teams for members of a Group Message. Gets all the common teams for all active members of a Group Message channel. Returns empty list of no common teams are found.  __Minimum server version__: 9.1  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>List&lt;Team&gt;</returns>
        public List<Team> GetGroupMessageMembersCommonTeams(string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<List<Team>> localVarResponse = GetGroupMessageMembersCommonTeamsWithHttpInfo(channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get common teams for members of a Group Message. Gets all the common teams for all active members of a Group Message channel. Returns empty list of no common teams are found.  __Minimum server version__: 9.1  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of List&lt;Team&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Team>> GetGroupMessageMembersCommonTeamsWithHttpInfo(string channelId)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetGroupMessageMembersCommonTeams");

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
            var localVarResponse = this.Client.Get<List<Team>>("/api/v4/channels/{channel_id}/common_teams", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupMessageMembersCommonTeams", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get common teams for members of a Group Message. Gets all the common teams for all active members of a Group Message channel. Returns empty list of no common teams are found.  __Minimum server version__: 9.1  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Team&gt;</returns>
        public async System.Threading.Tasks.Task<List<Team>> GetGroupMessageMembersCommonTeamsAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Team>> localVarResponse = await GetGroupMessageMembersCommonTeamsWithHttpInfoAsync(channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get common teams for members of a Group Message. Gets all the common teams for all active members of a Group Message channel. Returns empty list of no common teams are found.  __Minimum server version__: 9.1  ##### Permissions Must be authenticated and have the &#x60;read_channel&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Team&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Team>>> GetGroupMessageMembersCommonTeamsWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetGroupMessageMembersCommonTeams");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Team>>("/api/v4/channels/{channel_id}/common_teams", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupMessageMembersCommonTeams", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a channel&#39;s pinned posts Get a list of pinned posts for channel.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>PostList</returns>
        public PostList GetPinnedPosts(string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<PostList> localVarResponse = GetPinnedPostsWithHttpInfo(channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a channel&#39;s pinned posts Get a list of pinned posts for channel.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of PostList</returns>
        public MattermostClient.Net.Client.ApiResponse<PostList> GetPinnedPostsWithHttpInfo(string channelId)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetPinnedPosts");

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
            var localVarResponse = this.Client.Get<PostList>("/api/v4/channels/{channel_id}/pinned", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPinnedPosts", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a channel&#39;s pinned posts Get a list of pinned posts for channel.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PostList</returns>
        public async System.Threading.Tasks.Task<PostList> GetPinnedPostsAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<PostList> localVarResponse = await GetPinnedPostsWithHttpInfoAsync(channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a channel&#39;s pinned posts Get a list of pinned posts for channel.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PostList)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<PostList>> GetPinnedPostsWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->GetPinnedPosts");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<PostList>("/api/v4/channels/{channel_id}/pinned", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPinnedPosts", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get private channels Get a page of private channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of private channels per page. (optional, default to 60)</param>
        /// <returns>List&lt;Channel&gt;</returns>
        public List<Channel> GetPrivateChannelsForTeam(string teamId, int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = GetPrivateChannelsForTeamWithHttpInfo(teamId, page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get private channels Get a page of private channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of private channels per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Channel>> GetPrivateChannelsForTeamWithHttpInfo(string teamId, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetPrivateChannelsForTeam");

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
            var localVarResponse = this.Client.Get<List<Channel>>("/api/v4/teams/{team_id}/channels/private", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPrivateChannelsForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get private channels Get a page of private channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of private channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        public async System.Threading.Tasks.Task<List<Channel>> GetPrivateChannelsForTeamAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = await GetPrivateChannelsForTeamWithHttpInfoAsync(teamId, page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get private channels Get a page of private channels on a team based on query string parameters - team_id, page and per_page.  __Minimum server version__: 5.26  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of private channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Channel>>> GetPrivateChannelsForTeamWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetPrivateChannelsForTeam");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Channel>>("/api/v4/teams/{team_id}/channels/private", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPrivateChannelsForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a list of channels by ids Get a list of public channels on a team by id. ##### Permissions &#x60;view_team&#x60; for the team the channels are on. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of channel ids.</param>
        /// <returns>List&lt;Channel&gt;</returns>
        public List<Channel> GetPublicChannelsByIdsForTeam(string teamId, List<string> requestBody)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = GetPublicChannelsByIdsForTeamWithHttpInfo(teamId, requestBody);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of channels by ids Get a list of public channels on a team by id. ##### Permissions &#x60;view_team&#x60; for the team the channels are on. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of channel ids.</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Channel>> GetPublicChannelsByIdsForTeamWithHttpInfo(string teamId, List<string> requestBody)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetPublicChannelsByIdsForTeam");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling ChannelsApi->GetPublicChannelsByIdsForTeam");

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
            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Channel>>("/api/v4/teams/{team_id}/channels/ids", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPublicChannelsByIdsForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a list of channels by ids Get a list of public channels on a team by id. ##### Permissions &#x60;view_team&#x60; for the team the channels are on. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of channel ids.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        public async System.Threading.Tasks.Task<List<Channel>> GetPublicChannelsByIdsForTeamAsync(string teamId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = await GetPublicChannelsByIdsForTeamWithHttpInfoAsync(teamId, requestBody, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of channels by ids Get a list of public channels on a team by id. ##### Permissions &#x60;view_team&#x60; for the team the channels are on. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of channel ids.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Channel>>> GetPublicChannelsByIdsForTeamWithHttpInfoAsync(string teamId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetPublicChannelsByIdsForTeam");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling ChannelsApi->GetPublicChannelsByIdsForTeam");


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
            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Channel>>("/api/v4/teams/{team_id}/channels/ids", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPublicChannelsByIdsForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get public channels Get a page of public channels on a team based on query string parameters - page and per_page. ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <returns>List&lt;Channel&gt;</returns>
        public List<Channel> GetPublicChannelsForTeam(string teamId, int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = GetPublicChannelsForTeamWithHttpInfo(teamId, page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get public channels Get a page of public channels on a team based on query string parameters - page and per_page. ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Channel>> GetPublicChannelsForTeamWithHttpInfo(string teamId, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetPublicChannelsForTeam");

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
            var localVarResponse = this.Client.Get<List<Channel>>("/api/v4/teams/{team_id}/channels", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPublicChannelsForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get public channels Get a page of public channels on a team based on query string parameters - page and per_page. ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        public async System.Threading.Tasks.Task<List<Channel>> GetPublicChannelsForTeamAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = await GetPublicChannelsForTeamWithHttpInfoAsync(teamId, page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get public channels Get a page of public channels on a team based on query string parameters - page and per_page. ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of public channels per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Channel>>> GetPublicChannelsForTeamWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetPublicChannelsForTeam");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Channel>>("/api/v4/teams/{team_id}/channels", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPublicChannelsForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get user&#39;s sidebar categories Get a list of sidebar categories that will appear in the user&#39;s sidebar on the given team, including a list of channel IDs in each category. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>List&lt;OrderedSidebarCategories&gt;</returns>
        public List<OrderedSidebarCategories> GetSidebarCategoriesForTeamForUser(string teamId, string userId)
        {
            MattermostClient.Net.Client.ApiResponse<List<OrderedSidebarCategories>> localVarResponse = GetSidebarCategoriesForTeamForUserWithHttpInfo(teamId, userId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get user&#39;s sidebar categories Get a list of sidebar categories that will appear in the user&#39;s sidebar on the given team, including a list of channel IDs in each category. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of List&lt;OrderedSidebarCategories&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<OrderedSidebarCategories>> GetSidebarCategoriesForTeamForUserWithHttpInfo(string teamId, string userId)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetSidebarCategoriesForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetSidebarCategoriesForTeamForUser");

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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<OrderedSidebarCategories>>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSidebarCategoriesForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get user&#39;s sidebar categories Get a list of sidebar categories that will appear in the user&#39;s sidebar on the given team, including a list of channel IDs in each category. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;OrderedSidebarCategories&gt;</returns>
        public async System.Threading.Tasks.Task<List<OrderedSidebarCategories>> GetSidebarCategoriesForTeamForUserAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<OrderedSidebarCategories>> localVarResponse = await GetSidebarCategoriesForTeamForUserWithHttpInfoAsync(teamId, userId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get user&#39;s sidebar categories Get a list of sidebar categories that will appear in the user&#39;s sidebar on the given team, including a list of channel IDs in each category. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;OrderedSidebarCategories&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<OrderedSidebarCategories>>> GetSidebarCategoriesForTeamForUserWithHttpInfoAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetSidebarCategoriesForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetSidebarCategoriesForTeamForUser");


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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<OrderedSidebarCategories>>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSidebarCategoriesForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get sidebar category Returns a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <returns>SidebarCategory</returns>
        public SidebarCategory GetSidebarCategoryForTeamForUser(string teamId, string userId, string categoryId)
        {
            MattermostClient.Net.Client.ApiResponse<SidebarCategory> localVarResponse = GetSidebarCategoryForTeamForUserWithHttpInfo(teamId, userId, categoryId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get sidebar category Returns a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <returns>ApiResponse of SidebarCategory</returns>
        public MattermostClient.Net.Client.ApiResponse<SidebarCategory> GetSidebarCategoryForTeamForUserWithHttpInfo(string teamId, string userId, string categoryId)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetSidebarCategoryForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetSidebarCategoryForTeamForUser");

            // verify the required parameter 'categoryId' is set
            if (categoryId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'categoryId' when calling ChannelsApi->GetSidebarCategoryForTeamForUser");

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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("category_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(categoryId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<SidebarCategory>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories/{category_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSidebarCategoryForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get sidebar category Returns a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SidebarCategory</returns>
        public async System.Threading.Tasks.Task<SidebarCategory> GetSidebarCategoryForTeamForUserAsync(string teamId, string userId, string categoryId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<SidebarCategory> localVarResponse = await GetSidebarCategoryForTeamForUserWithHttpInfoAsync(teamId, userId, categoryId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get sidebar category Returns a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SidebarCategory)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<SidebarCategory>> GetSidebarCategoryForTeamForUserWithHttpInfoAsync(string teamId, string userId, string categoryId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetSidebarCategoryForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetSidebarCategoryForTeamForUser");

            // verify the required parameter 'categoryId' is set
            if (categoryId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'categoryId' when calling ChannelsApi->GetSidebarCategoryForTeamForUser");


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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("category_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(categoryId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<SidebarCategory>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories/{category_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSidebarCategoryForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get user&#39;s sidebar category order Returns the order of the sidebar categories for a user on the given team as an array of IDs. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>List&lt;string&gt;</returns>
        public List<string> GetSidebarCategoryOrderForTeamForUser(string teamId, string userId)
        {
            MattermostClient.Net.Client.ApiResponse<List<string>> localVarResponse = GetSidebarCategoryOrderForTeamForUserWithHttpInfo(teamId, userId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get user&#39;s sidebar category order Returns the order of the sidebar categories for a user on the given team as an array of IDs. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<string>> GetSidebarCategoryOrderForTeamForUserWithHttpInfo(string teamId, string userId)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetSidebarCategoryOrderForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetSidebarCategoryOrderForTeamForUser");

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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<string>>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories/order", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSidebarCategoryOrderForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get user&#39;s sidebar category order Returns the order of the sidebar categories for a user on the given team as an array of IDs. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        public async System.Threading.Tasks.Task<List<string>> GetSidebarCategoryOrderForTeamForUserAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<string>> localVarResponse = await GetSidebarCategoryOrderForTeamForUserWithHttpInfoAsync(teamId, userId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get user&#39;s sidebar category order Returns the order of the sidebar categories for a user on the given team as an array of IDs. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<string>>> GetSidebarCategoryOrderForTeamForUserWithHttpInfoAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->GetSidebarCategoryOrderForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->GetSidebarCategoryOrderForTeamForUser");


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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<string>>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories/order", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSidebarCategoryOrderForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Move a channel Move a channel to another team.  __Minimum server version__: 5.26  ##### Permissions  Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="moveChannelRequest"></param>
        /// <returns>Channel</returns>
        public Channel MoveChannel(string channelId, MoveChannelRequest moveChannelRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = MoveChannelWithHttpInfo(channelId, moveChannelRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Move a channel Move a channel to another team.  __Minimum server version__: 5.26  ##### Permissions  Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="moveChannelRequest"></param>
        /// <returns>ApiResponse of Channel</returns>
        public MattermostClient.Net.Client.ApiResponse<Channel> MoveChannelWithHttpInfo(string channelId, MoveChannelRequest moveChannelRequest)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->MoveChannel");

            // verify the required parameter 'moveChannelRequest' is set
            if (moveChannelRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'moveChannelRequest' when calling ChannelsApi->MoveChannel");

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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = moveChannelRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Channel>("/api/v4/channels/{channel_id}/move", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("MoveChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Move a channel Move a channel to another team.  __Minimum server version__: 5.26  ##### Permissions  Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="moveChannelRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        public async System.Threading.Tasks.Task<Channel> MoveChannelAsync(string channelId, MoveChannelRequest moveChannelRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = await MoveChannelWithHttpInfoAsync(channelId, moveChannelRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Move a channel Move a channel to another team.  __Minimum server version__: 5.26  ##### Permissions  Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="moveChannelRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Channel>> MoveChannelWithHttpInfoAsync(string channelId, MoveChannelRequest moveChannelRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->MoveChannel");

            // verify the required parameter 'moveChannelRequest' is set
            if (moveChannelRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'moveChannelRequest' when calling ChannelsApi->MoveChannel");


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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = moveChannelRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Channel>("/api/v4/channels/{channel_id}/move", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("MoveChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a channel Partially update a channel by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchChannelRequest">Channel object to be updated</param>
        /// <returns>Channel</returns>
        public Channel PatchChannel(string channelId, PatchChannelRequest patchChannelRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = PatchChannelWithHttpInfo(channelId, patchChannelRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a channel Partially update a channel by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchChannelRequest">Channel object to be updated</param>
        /// <returns>ApiResponse of Channel</returns>
        public MattermostClient.Net.Client.ApiResponse<Channel> PatchChannelWithHttpInfo(string channelId, PatchChannelRequest patchChannelRequest)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->PatchChannel");

            // verify the required parameter 'patchChannelRequest' is set
            if (patchChannelRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchChannelRequest' when calling ChannelsApi->PatchChannel");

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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = patchChannelRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Channel>("/api/v4/channels/{channel_id}/patch", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a channel Partially update a channel by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchChannelRequest">Channel object to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        public async System.Threading.Tasks.Task<Channel> PatchChannelAsync(string channelId, PatchChannelRequest patchChannelRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = await PatchChannelWithHttpInfoAsync(channelId, patchChannelRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a channel Partially update a channel by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchChannelRequest">Channel object to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Channel>> PatchChannelWithHttpInfoAsync(string channelId, PatchChannelRequest patchChannelRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->PatchChannel");

            // verify the required parameter 'patchChannelRequest' is set
            if (patchChannelRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchChannelRequest' when calling ChannelsApi->PatchChannel");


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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = patchChannelRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Channel>("/api/v4/channels/{channel_id}/patch", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a channel&#39;s moderation settings. ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="channelModerationPatch"></param>
        /// <returns>List&lt;ChannelModeration&gt;</returns>
        public List<ChannelModeration> PatchChannelModerations(string channelId, ChannelModerationPatch channelModerationPatch)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelModeration>> localVarResponse = PatchChannelModerationsWithHttpInfo(channelId, channelModerationPatch);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a channel&#39;s moderation settings. ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="channelModerationPatch"></param>
        /// <returns>ApiResponse of List&lt;ChannelModeration&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<ChannelModeration>> PatchChannelModerationsWithHttpInfo(string channelId, ChannelModerationPatch channelModerationPatch)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->PatchChannelModerations");

            // verify the required parameter 'channelModerationPatch' is set
            if (channelModerationPatch == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelModerationPatch' when calling ChannelsApi->PatchChannelModerations");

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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = channelModerationPatch;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<List<ChannelModeration>>("/api/v4/channels/{channel_id}/moderations/patch", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchChannelModerations", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a channel&#39;s moderation settings. ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="channelModerationPatch"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ChannelModeration&gt;</returns>
        public async System.Threading.Tasks.Task<List<ChannelModeration>> PatchChannelModerationsAsync(string channelId, ChannelModerationPatch channelModerationPatch, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<ChannelModeration>> localVarResponse = await PatchChannelModerationsWithHttpInfoAsync(channelId, channelModerationPatch, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a channel&#39;s moderation settings. ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.22 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="channelModerationPatch"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ChannelModeration&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<ChannelModeration>>> PatchChannelModerationsWithHttpInfoAsync(string channelId, ChannelModerationPatch channelModerationPatch, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->PatchChannelModerations");

            // verify the required parameter 'channelModerationPatch' is set
            if (channelModerationPatch == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelModerationPatch' when calling ChannelsApi->PatchChannelModerations");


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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = channelModerationPatch;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<List<ChannelModeration>>("/api/v4/channels/{channel_id}/moderations/patch", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchChannelModerations", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete sidebar category Deletes a single sidebar category for the user on the given team. Only custom categories can be deleted. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <returns>SidebarCategory</returns>
        public SidebarCategory RemoveSidebarCategoryForTeamForUser(string teamId, string userId, string categoryId)
        {
            MattermostClient.Net.Client.ApiResponse<SidebarCategory> localVarResponse = RemoveSidebarCategoryForTeamForUserWithHttpInfo(teamId, userId, categoryId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete sidebar category Deletes a single sidebar category for the user on the given team. Only custom categories can be deleted. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <returns>ApiResponse of SidebarCategory</returns>
        public MattermostClient.Net.Client.ApiResponse<SidebarCategory> RemoveSidebarCategoryForTeamForUserWithHttpInfo(string teamId, string userId, string categoryId)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->RemoveSidebarCategoryForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->RemoveSidebarCategoryForTeamForUser");

            // verify the required parameter 'categoryId' is set
            if (categoryId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'categoryId' when calling ChannelsApi->RemoveSidebarCategoryForTeamForUser");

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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("category_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(categoryId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<SidebarCategory>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories/{category_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveSidebarCategoryForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete sidebar category Deletes a single sidebar category for the user on the given team. Only custom categories can be deleted. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SidebarCategory</returns>
        public async System.Threading.Tasks.Task<SidebarCategory> RemoveSidebarCategoryForTeamForUserAsync(string teamId, string userId, string categoryId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<SidebarCategory> localVarResponse = await RemoveSidebarCategoryForTeamForUserWithHttpInfoAsync(teamId, userId, categoryId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete sidebar category Deletes a single sidebar category for the user on the given team. Only custom categories can be deleted. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SidebarCategory)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<SidebarCategory>> RemoveSidebarCategoryForTeamForUserWithHttpInfoAsync(string teamId, string userId, string categoryId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->RemoveSidebarCategoryForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->RemoveSidebarCategoryForTeamForUser");

            // verify the required parameter 'categoryId' is set
            if (categoryId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'categoryId' when calling ChannelsApi->RemoveSidebarCategoryForTeamForUser");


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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("category_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(categoryId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<SidebarCategory>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories/{category_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveSidebarCategoryForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Remove user from channel Delete a channel member, effectively removing them from a channel.  In server version 5.3 and later, channel members can only be deleted from public or private channels. ##### Permissions &#x60;manage_public_channel_members&#x60; permission if the channel is public. &#x60;manage_private_channel_members&#x60; permission if the channel is private. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK RemoveUserFromChannel(string channelId, string userId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = RemoveUserFromChannelWithHttpInfo(channelId, userId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove user from channel Delete a channel member, effectively removing them from a channel.  In server version 5.3 and later, channel members can only be deleted from public or private channels. ##### Permissions &#x60;manage_public_channel_members&#x60; permission if the channel is public. &#x60;manage_private_channel_members&#x60; permission if the channel is private. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> RemoveUserFromChannelWithHttpInfo(string channelId, string userId)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->RemoveUserFromChannel");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->RemoveUserFromChannel");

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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/channels/{channel_id}/members/{user_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveUserFromChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Remove user from channel Delete a channel member, effectively removing them from a channel.  In server version 5.3 and later, channel members can only be deleted from public or private channels. ##### Permissions &#x60;manage_public_channel_members&#x60; permission if the channel is public. &#x60;manage_private_channel_members&#x60; permission if the channel is private. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> RemoveUserFromChannelAsync(string channelId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await RemoveUserFromChannelWithHttpInfoAsync(channelId, userId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove user from channel Delete a channel member, effectively removing them from a channel.  In server version 5.3 and later, channel members can only be deleted from public or private channels. ##### Permissions &#x60;manage_public_channel_members&#x60; permission if the channel is public. &#x60;manage_private_channel_members&#x60; permission if the channel is private. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> RemoveUserFromChannelWithHttpInfoAsync(string channelId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->RemoveUserFromChannel");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->RemoveUserFromChannel");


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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/channels/{channel_id}/members/{user_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveUserFromChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restore a channel Restore channel from the provided channel id string.  __Minimum server version__: 3.10  ##### Permissions &#x60;manage_team&#x60; permission for the team of the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>Channel</returns>
        public Channel RestoreChannel(string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = RestoreChannelWithHttpInfo(channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Restore a channel Restore channel from the provided channel id string.  __Minimum server version__: 3.10  ##### Permissions &#x60;manage_team&#x60; permission for the team of the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of Channel</returns>
        public MattermostClient.Net.Client.ApiResponse<Channel> RestoreChannelWithHttpInfo(string channelId)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->RestoreChannel");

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
            var localVarResponse = this.Client.Post<Channel>("/api/v4/channels/{channel_id}/restore", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestoreChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restore a channel Restore channel from the provided channel id string.  __Minimum server version__: 3.10  ##### Permissions &#x60;manage_team&#x60; permission for the team of the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        public async System.Threading.Tasks.Task<Channel> RestoreChannelAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = await RestoreChannelWithHttpInfoAsync(channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Restore a channel Restore channel from the provided channel id string.  __Minimum server version__: 3.10  ##### Permissions &#x60;manage_team&#x60; permission for the team of the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Channel>> RestoreChannelWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->RestoreChannel");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<Channel>("/api/v4/channels/{channel_id}/restore", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestoreChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search all private and open type channels across all teams Returns all private and open type channels where &#39;term&#39; matches on the name, display name, or purpose of the channel.  Configured &#39;default&#39; channels (ex Town Square and Off-Topic) can be excluded from the results with the &#x60;exclude_default_channels&#x60; boolean parameter.  Channels that are associated (via GroupChannel records) to a given group can be excluded from the results with the &#x60;not_associated_to_group&#x60; parameter and a group id string. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAllChannelsRequest">The search terms and logic to use in the search.</param>
        /// <param name="systemConsole">Is the request from system_console. If this is set to true, it filters channels by the logged in user.  (optional, default to true)</param>
        /// <returns>SearchAllChannels200Response</returns>
        public SearchAllChannels200Response SearchAllChannels(SearchAllChannelsRequest searchAllChannelsRequest, bool? systemConsole = default)
        {
            MattermostClient.Net.Client.ApiResponse<SearchAllChannels200Response> localVarResponse = SearchAllChannelsWithHttpInfo(searchAllChannelsRequest, systemConsole);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search all private and open type channels across all teams Returns all private and open type channels where &#39;term&#39; matches on the name, display name, or purpose of the channel.  Configured &#39;default&#39; channels (ex Town Square and Off-Topic) can be excluded from the results with the &#x60;exclude_default_channels&#x60; boolean parameter.  Channels that are associated (via GroupChannel records) to a given group can be excluded from the results with the &#x60;not_associated_to_group&#x60; parameter and a group id string. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAllChannelsRequest">The search terms and logic to use in the search.</param>
        /// <param name="systemConsole">Is the request from system_console. If this is set to true, it filters channels by the logged in user.  (optional, default to true)</param>
        /// <returns>ApiResponse of SearchAllChannels200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<SearchAllChannels200Response> SearchAllChannelsWithHttpInfo(SearchAllChannelsRequest searchAllChannelsRequest, bool? systemConsole = default)
        {
            // verify the required parameter 'searchAllChannelsRequest' is set
            if (searchAllChannelsRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'searchAllChannelsRequest' when calling ChannelsApi->SearchAllChannels");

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

            if (systemConsole != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "system_console", systemConsole));
            }
            localVarRequestOptions.Data = searchAllChannelsRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<SearchAllChannels200Response>("/api/v4/channels/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchAllChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search all private and open type channels across all teams Returns all private and open type channels where &#39;term&#39; matches on the name, display name, or purpose of the channel.  Configured &#39;default&#39; channels (ex Town Square and Off-Topic) can be excluded from the results with the &#x60;exclude_default_channels&#x60; boolean parameter.  Channels that are associated (via GroupChannel records) to a given group can be excluded from the results with the &#x60;not_associated_to_group&#x60; parameter and a group id string. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAllChannelsRequest">The search terms and logic to use in the search.</param>
        /// <param name="systemConsole">Is the request from system_console. If this is set to true, it filters channels by the logged in user.  (optional, default to true)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchAllChannels200Response</returns>
        public async System.Threading.Tasks.Task<SearchAllChannels200Response> SearchAllChannelsAsync(SearchAllChannelsRequest searchAllChannelsRequest, bool? systemConsole = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<SearchAllChannels200Response> localVarResponse = await SearchAllChannelsWithHttpInfoAsync(searchAllChannelsRequest, systemConsole, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search all private and open type channels across all teams Returns all private and open type channels where &#39;term&#39; matches on the name, display name, or purpose of the channel.  Configured &#39;default&#39; channels (ex Town Square and Off-Topic) can be excluded from the results with the &#x60;exclude_default_channels&#x60; boolean parameter.  Channels that are associated (via GroupChannel records) to a given group can be excluded from the results with the &#x60;not_associated_to_group&#x60; parameter and a group id string. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAllChannelsRequest">The search terms and logic to use in the search.</param>
        /// <param name="systemConsole">Is the request from system_console. If this is set to true, it filters channels by the logged in user.  (optional, default to true)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchAllChannels200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<SearchAllChannels200Response>> SearchAllChannelsWithHttpInfoAsync(SearchAllChannelsRequest searchAllChannelsRequest, bool? systemConsole = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchAllChannelsRequest' is set
            if (searchAllChannelsRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'searchAllChannelsRequest' when calling ChannelsApi->SearchAllChannels");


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

            if (systemConsole != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "system_console", systemConsole));
            }
            localVarRequestOptions.Data = searchAllChannelsRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<SearchAllChannels200Response>("/api/v4/channels/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchAllChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search channels Search public channels on a team based on the search term provided in the request body. ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  In server version 5.16 and later, a user without the &#x60;list_team_channels&#x60; permission will be able to use this endpoint, with the search results limited to the channels that the user is a member of. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchChannelsRequest">Search criteria</param>
        /// <returns>List&lt;Channel&gt;</returns>
        public List<Channel> SearchChannels(string teamId, SearchChannelsRequest searchChannelsRequest)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = SearchChannelsWithHttpInfo(teamId, searchChannelsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search channels Search public channels on a team based on the search term provided in the request body. ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  In server version 5.16 and later, a user without the &#x60;list_team_channels&#x60; permission will be able to use this endpoint, with the search results limited to the channels that the user is a member of. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchChannelsRequest">Search criteria</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Channel>> SearchChannelsWithHttpInfo(string teamId, SearchChannelsRequest searchChannelsRequest)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->SearchChannels");

            // verify the required parameter 'searchChannelsRequest' is set
            if (searchChannelsRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'searchChannelsRequest' when calling ChannelsApi->SearchChannels");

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
            localVarRequestOptions.Data = searchChannelsRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Channel>>("/api/v4/teams/{team_id}/channels/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search channels Search public channels on a team based on the search term provided in the request body. ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  In server version 5.16 and later, a user without the &#x60;list_team_channels&#x60; permission will be able to use this endpoint, with the search results limited to the channels that the user is a member of. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchChannelsRequest">Search criteria</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        public async System.Threading.Tasks.Task<List<Channel>> SearchChannelsAsync(string teamId, SearchChannelsRequest searchChannelsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = await SearchChannelsWithHttpInfoAsync(teamId, searchChannelsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search channels Search public channels on a team based on the search term provided in the request body. ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  In server version 5.16 and later, a user without the &#x60;list_team_channels&#x60; permission will be able to use this endpoint, with the search results limited to the channels that the user is a member of. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="searchChannelsRequest">Search criteria</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Channel>>> SearchChannelsWithHttpInfoAsync(string teamId, SearchChannelsRequest searchChannelsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->SearchChannels");

            // verify the required parameter 'searchChannelsRequest' is set
            if (searchChannelsRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'searchChannelsRequest' when calling ChannelsApi->SearchChannels");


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
            localVarRequestOptions.Data = searchChannelsRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Channel>>("/api/v4/teams/{team_id}/channels/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search Group Channels Get a list of group channels for a user which members&#39; usernames match the search term.  __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchGroupChannelsRequest">Search criteria</param>
        /// <returns>List&lt;Channel&gt;</returns>
        public List<Channel> SearchGroupChannels(SearchGroupChannelsRequest searchGroupChannelsRequest)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = SearchGroupChannelsWithHttpInfo(searchGroupChannelsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search Group Channels Get a list of group channels for a user which members&#39; usernames match the search term.  __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchGroupChannelsRequest">Search criteria</param>
        /// <returns>ApiResponse of List&lt;Channel&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Channel>> SearchGroupChannelsWithHttpInfo(SearchGroupChannelsRequest searchGroupChannelsRequest)
        {
            // verify the required parameter 'searchGroupChannelsRequest' is set
            if (searchGroupChannelsRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'searchGroupChannelsRequest' when calling ChannelsApi->SearchGroupChannels");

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

            localVarRequestOptions.Data = searchGroupChannelsRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Channel>>("/api/v4/channels/group/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchGroupChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search Group Channels Get a list of group channels for a user which members&#39; usernames match the search term.  __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchGroupChannelsRequest">Search criteria</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Channel&gt;</returns>
        public async System.Threading.Tasks.Task<List<Channel>> SearchGroupChannelsAsync(SearchGroupChannelsRequest searchGroupChannelsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Channel>> localVarResponse = await SearchGroupChannelsWithHttpInfoAsync(searchGroupChannelsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search Group Channels Get a list of group channels for a user which members&#39; usernames match the search term.  __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchGroupChannelsRequest">Search criteria</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Channel&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Channel>>> SearchGroupChannelsWithHttpInfoAsync(SearchGroupChannelsRequest searchGroupChannelsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchGroupChannelsRequest' is set
            if (searchGroupChannelsRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'searchGroupChannelsRequest' when calling ChannelsApi->SearchGroupChannels");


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

            localVarRequestOptions.Data = searchGroupChannelsRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Channel>>("/api/v4/channels/group/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchGroupChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a channel Update a channel. The fields that can be updated are listed as parameters. Omitted fields will be treated as blanks. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelRequest">Channel object to be updated</param>
        /// <returns>Channel</returns>
        public Channel UpdateChannel(string channelId, UpdateChannelRequest updateChannelRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = UpdateChannelWithHttpInfo(channelId, updateChannelRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a channel Update a channel. The fields that can be updated are listed as parameters. Omitted fields will be treated as blanks. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelRequest">Channel object to be updated</param>
        /// <returns>ApiResponse of Channel</returns>
        public MattermostClient.Net.Client.ApiResponse<Channel> UpdateChannelWithHttpInfo(string channelId, UpdateChannelRequest updateChannelRequest)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->UpdateChannel");

            // verify the required parameter 'updateChannelRequest' is set
            if (updateChannelRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateChannelRequest' when calling ChannelsApi->UpdateChannel");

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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = updateChannelRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Channel>("/api/v4/channels/{channel_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a channel Update a channel. The fields that can be updated are listed as parameters. Omitted fields will be treated as blanks. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelRequest">Channel object to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        public async System.Threading.Tasks.Task<Channel> UpdateChannelAsync(string channelId, UpdateChannelRequest updateChannelRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = await UpdateChannelWithHttpInfoAsync(channelId, updateChannelRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a channel Update a channel. The fields that can be updated are listed as parameters. Omitted fields will be treated as blanks. ##### Permissions If updating a public channel, &#x60;manage_public_channel_members&#x60; permission is required. If updating a private channel, &#x60;manage_private_channel_members&#x60; permission is required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelRequest">Channel object to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Channel>> UpdateChannelWithHttpInfoAsync(string channelId, UpdateChannelRequest updateChannelRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->UpdateChannel");

            // verify the required parameter 'updateChannelRequest' is set
            if (updateChannelRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateChannelRequest' when calling ChannelsApi->UpdateChannel");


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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = updateChannelRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Channel>("/api/v4/channels/{channel_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update the scheme-derived roles of a channel member. Update a channel member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary channel member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a channel admin. __Minimum server version__: 5.0 ##### Permissions Must be authenticated and have the &#x60;manage_channel_roles&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <returns>StatusOK</returns>
        public StatusOK UpdateChannelMemberSchemeRoles(string channelId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = UpdateChannelMemberSchemeRolesWithHttpInfo(channelId, userId, updateTeamMemberSchemeRolesRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update the scheme-derived roles of a channel member. Update a channel member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary channel member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a channel admin. __Minimum server version__: 5.0 ##### Permissions Must be authenticated and have the &#x60;manage_channel_roles&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> UpdateChannelMemberSchemeRolesWithHttpInfo(string channelId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->UpdateChannelMemberSchemeRoles");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->UpdateChannelMemberSchemeRoles");

            // verify the required parameter 'updateTeamMemberSchemeRolesRequest' is set
            if (updateTeamMemberSchemeRolesRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateTeamMemberSchemeRolesRequest' when calling ChannelsApi->UpdateChannelMemberSchemeRoles");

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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateTeamMemberSchemeRolesRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<StatusOK>("/api/v4/channels/{channel_id}/members/{user_id}/schemeRoles", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateChannelMemberSchemeRoles", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update the scheme-derived roles of a channel member. Update a channel member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary channel member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a channel admin. __Minimum server version__: 5.0 ##### Permissions Must be authenticated and have the &#x60;manage_channel_roles&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> UpdateChannelMemberSchemeRolesAsync(string channelId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await UpdateChannelMemberSchemeRolesWithHttpInfoAsync(channelId, userId, updateTeamMemberSchemeRolesRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update the scheme-derived roles of a channel member. Update a channel member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary channel member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a channel admin. __Minimum server version__: 5.0 ##### Permissions Must be authenticated and have the &#x60;manage_channel_roles&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> UpdateChannelMemberSchemeRolesWithHttpInfoAsync(string channelId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->UpdateChannelMemberSchemeRoles");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->UpdateChannelMemberSchemeRoles");

            // verify the required parameter 'updateTeamMemberSchemeRolesRequest' is set
            if (updateTeamMemberSchemeRolesRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateTeamMemberSchemeRolesRequest' when calling ChannelsApi->UpdateChannelMemberSchemeRoles");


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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateTeamMemberSchemeRolesRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<StatusOK>("/api/v4/channels/{channel_id}/members/{user_id}/schemeRoles", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateChannelMemberSchemeRoles", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update channel notifications Update a user&#39;s notification properties for a channel. Only the provided fields are updated. ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="channelNotifyProps"></param>
        /// <returns>StatusOK</returns>
        public StatusOK UpdateChannelNotifyProps(string channelId, string userId, ChannelNotifyProps channelNotifyProps)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = UpdateChannelNotifyPropsWithHttpInfo(channelId, userId, channelNotifyProps);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update channel notifications Update a user&#39;s notification properties for a channel. Only the provided fields are updated. ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="channelNotifyProps"></param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> UpdateChannelNotifyPropsWithHttpInfo(string channelId, string userId, ChannelNotifyProps channelNotifyProps)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->UpdateChannelNotifyProps");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->UpdateChannelNotifyProps");

            // verify the required parameter 'channelNotifyProps' is set
            if (channelNotifyProps == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelNotifyProps' when calling ChannelsApi->UpdateChannelNotifyProps");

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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = channelNotifyProps;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<StatusOK>("/api/v4/channels/{channel_id}/members/{user_id}/notify_props", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateChannelNotifyProps", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update channel notifications Update a user&#39;s notification properties for a channel. Only the provided fields are updated. ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="channelNotifyProps"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> UpdateChannelNotifyPropsAsync(string channelId, string userId, ChannelNotifyProps channelNotifyProps, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await UpdateChannelNotifyPropsWithHttpInfoAsync(channelId, userId, channelNotifyProps, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update channel notifications Update a user&#39;s notification properties for a channel. Only the provided fields are updated. ##### Permissions Must be logged in as the user or have &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="channelNotifyProps"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> UpdateChannelNotifyPropsWithHttpInfoAsync(string channelId, string userId, ChannelNotifyProps channelNotifyProps, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->UpdateChannelNotifyProps");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->UpdateChannelNotifyProps");

            // verify the required parameter 'channelNotifyProps' is set
            if (channelNotifyProps == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelNotifyProps' when calling ChannelsApi->UpdateChannelNotifyProps");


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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = channelNotifyProps;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<StatusOK>("/api/v4/channels/{channel_id}/members/{user_id}/notify_props", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateChannelNotifyProps", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update channel&#39;s privacy Updates channel&#39;s privacy allowing changing a channel from Public to Private and back.  __Minimum server version__: 5.16  ##### Permissions &#x60;manage_team&#x60; permission for the channels team on version &lt; 5.28. &#x60;convert_public_channel_to_private&#x60; permission for the channel if updating privacy to &#39;P&#39; on version &gt;&#x3D; 5.28. &#x60;convert_private_channel_to_public&#x60; permission for the channel if updating privacy to &#39;O&#39; on version &gt;&#x3D; 5.28. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelPrivacyRequest"></param>
        /// <returns>Channel</returns>
        public Channel UpdateChannelPrivacy(string channelId, UpdateChannelPrivacyRequest updateChannelPrivacyRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = UpdateChannelPrivacyWithHttpInfo(channelId, updateChannelPrivacyRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update channel&#39;s privacy Updates channel&#39;s privacy allowing changing a channel from Public to Private and back.  __Minimum server version__: 5.16  ##### Permissions &#x60;manage_team&#x60; permission for the channels team on version &lt; 5.28. &#x60;convert_public_channel_to_private&#x60; permission for the channel if updating privacy to &#39;P&#39; on version &gt;&#x3D; 5.28. &#x60;convert_private_channel_to_public&#x60; permission for the channel if updating privacy to &#39;O&#39; on version &gt;&#x3D; 5.28. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelPrivacyRequest"></param>
        /// <returns>ApiResponse of Channel</returns>
        public MattermostClient.Net.Client.ApiResponse<Channel> UpdateChannelPrivacyWithHttpInfo(string channelId, UpdateChannelPrivacyRequest updateChannelPrivacyRequest)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->UpdateChannelPrivacy");

            // verify the required parameter 'updateChannelPrivacyRequest' is set
            if (updateChannelPrivacyRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateChannelPrivacyRequest' when calling ChannelsApi->UpdateChannelPrivacy");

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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = updateChannelPrivacyRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Channel>("/api/v4/channels/{channel_id}/privacy", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateChannelPrivacy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update channel&#39;s privacy Updates channel&#39;s privacy allowing changing a channel from Public to Private and back.  __Minimum server version__: 5.16  ##### Permissions &#x60;manage_team&#x60; permission for the channels team on version &lt; 5.28. &#x60;convert_public_channel_to_private&#x60; permission for the channel if updating privacy to &#39;P&#39; on version &gt;&#x3D; 5.28. &#x60;convert_private_channel_to_public&#x60; permission for the channel if updating privacy to &#39;O&#39; on version &gt;&#x3D; 5.28. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelPrivacyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Channel</returns>
        public async System.Threading.Tasks.Task<Channel> UpdateChannelPrivacyAsync(string channelId, UpdateChannelPrivacyRequest updateChannelPrivacyRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Channel> localVarResponse = await UpdateChannelPrivacyWithHttpInfoAsync(channelId, updateChannelPrivacyRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update channel&#39;s privacy Updates channel&#39;s privacy allowing changing a channel from Public to Private and back.  __Minimum server version__: 5.16  ##### Permissions &#x60;manage_team&#x60; permission for the channels team on version &lt; 5.28. &#x60;convert_public_channel_to_private&#x60; permission for the channel if updating privacy to &#39;P&#39; on version &gt;&#x3D; 5.28. &#x60;convert_private_channel_to_public&#x60; permission for the channel if updating privacy to &#39;O&#39; on version &gt;&#x3D; 5.28. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateChannelPrivacyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Channel)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Channel>> UpdateChannelPrivacyWithHttpInfoAsync(string channelId, UpdateChannelPrivacyRequest updateChannelPrivacyRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->UpdateChannelPrivacy");

            // verify the required parameter 'updateChannelPrivacyRequest' is set
            if (updateChannelPrivacyRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateChannelPrivacyRequest' when calling ChannelsApi->UpdateChannelPrivacy");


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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = updateChannelPrivacyRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Channel>("/api/v4/channels/{channel_id}/privacy", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateChannelPrivacy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update channel roles Update a user&#39;s roles for a channel. ##### Permissions Must have &#x60;manage_channel_roles&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited channel roles to assign to the user</param>
        /// <returns>StatusOK</returns>
        public StatusOK UpdateChannelRoles(string channelId, string userId, UpdateUserRolesRequest updateUserRolesRequest)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = UpdateChannelRolesWithHttpInfo(channelId, userId, updateUserRolesRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update channel roles Update a user&#39;s roles for a channel. ##### Permissions Must have &#x60;manage_channel_roles&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited channel roles to assign to the user</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> UpdateChannelRolesWithHttpInfo(string channelId, string userId, UpdateUserRolesRequest updateUserRolesRequest)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->UpdateChannelRoles");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->UpdateChannelRoles");

            // verify the required parameter 'updateUserRolesRequest' is set
            if (updateUserRolesRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateUserRolesRequest' when calling ChannelsApi->UpdateChannelRoles");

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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateUserRolesRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<StatusOK>("/api/v4/channels/{channel_id}/members/{user_id}/roles", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateChannelRoles", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update channel roles Update a user&#39;s roles for a channel. ##### Permissions Must have &#x60;manage_channel_roles&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited channel roles to assign to the user</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> UpdateChannelRolesAsync(string channelId, string userId, UpdateUserRolesRequest updateUserRolesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await UpdateChannelRolesWithHttpInfoAsync(channelId, userId, updateUserRolesRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update channel roles Update a user&#39;s roles for a channel. ##### Permissions Must have &#x60;manage_channel_roles&#x60; permission for the channel. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited channel roles to assign to the user</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> UpdateChannelRolesWithHttpInfoAsync(string channelId, string userId, UpdateUserRolesRequest updateUserRolesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->UpdateChannelRoles");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->UpdateChannelRoles");

            // verify the required parameter 'updateUserRolesRequest' is set
            if (updateUserRolesRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateUserRolesRequest' when calling ChannelsApi->UpdateChannelRoles");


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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = updateUserRolesRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<StatusOK>("/api/v4/channels/{channel_id}/members/{user_id}/roles", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateChannelRoles", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set a channel&#39;s scheme Set a channel&#39;s scheme, more specifically sets the scheme_id value of a channel record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 4.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK UpdateChannelScheme(string channelId, UpdateTeamSchemeRequest updateTeamSchemeRequest)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = UpdateChannelSchemeWithHttpInfo(channelId, updateTeamSchemeRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set a channel&#39;s scheme Set a channel&#39;s scheme, more specifically sets the scheme_id value of a channel record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 4.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> UpdateChannelSchemeWithHttpInfo(string channelId, UpdateTeamSchemeRequest updateTeamSchemeRequest)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->UpdateChannelScheme");

            // verify the required parameter 'updateTeamSchemeRequest' is set
            if (updateTeamSchemeRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateTeamSchemeRequest' when calling ChannelsApi->UpdateChannelScheme");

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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = updateTeamSchemeRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<StatusOK>("/api/v4/channels/{channel_id}/scheme", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateChannelScheme", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set a channel&#39;s scheme Set a channel&#39;s scheme, more specifically sets the scheme_id value of a channel record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 4.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> UpdateChannelSchemeAsync(string channelId, UpdateTeamSchemeRequest updateTeamSchemeRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await UpdateChannelSchemeWithHttpInfoAsync(channelId, updateTeamSchemeRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set a channel&#39;s scheme Set a channel&#39;s scheme, more specifically sets the scheme_id value of a channel record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 4.10 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> UpdateChannelSchemeWithHttpInfoAsync(string channelId, UpdateTeamSchemeRequest updateTeamSchemeRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling ChannelsApi->UpdateChannelScheme");

            // verify the required parameter 'updateTeamSchemeRequest' is set
            if (updateTeamSchemeRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateTeamSchemeRequest' when calling ChannelsApi->UpdateChannelScheme");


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

            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = updateTeamSchemeRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<StatusOK>("/api/v4/channels/{channel_id}/scheme", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateChannelScheme", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update user&#39;s sidebar categories Update any number of sidebar categories for the user on the given team. This can be used to reorder the channels in these categories. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <returns>SidebarCategory</returns>
        public SidebarCategory UpdateSidebarCategoriesForTeamForUser(string teamId, string userId, List<SidebarCategory> sidebarCategory)
        {
            MattermostClient.Net.Client.ApiResponse<SidebarCategory> localVarResponse = UpdateSidebarCategoriesForTeamForUserWithHttpInfo(teamId, userId, sidebarCategory);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update user&#39;s sidebar categories Update any number of sidebar categories for the user on the given team. This can be used to reorder the channels in these categories. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <returns>ApiResponse of SidebarCategory</returns>
        public MattermostClient.Net.Client.ApiResponse<SidebarCategory> UpdateSidebarCategoriesForTeamForUserWithHttpInfo(string teamId, string userId, List<SidebarCategory> sidebarCategory)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->UpdateSidebarCategoriesForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->UpdateSidebarCategoriesForTeamForUser");

            // verify the required parameter 'sidebarCategory' is set
            if (sidebarCategory == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'sidebarCategory' when calling ChannelsApi->UpdateSidebarCategoriesForTeamForUser");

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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = sidebarCategory;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<SidebarCategory>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateSidebarCategoriesForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update user&#39;s sidebar categories Update any number of sidebar categories for the user on the given team. This can be used to reorder the channels in these categories. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SidebarCategory</returns>
        public async System.Threading.Tasks.Task<SidebarCategory> UpdateSidebarCategoriesForTeamForUserAsync(string teamId, string userId, List<SidebarCategory> sidebarCategory, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<SidebarCategory> localVarResponse = await UpdateSidebarCategoriesForTeamForUserWithHttpInfoAsync(teamId, userId, sidebarCategory, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update user&#39;s sidebar categories Update any number of sidebar categories for the user on the given team. This can be used to reorder the channels in these categories. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SidebarCategory)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<SidebarCategory>> UpdateSidebarCategoriesForTeamForUserWithHttpInfoAsync(string teamId, string userId, List<SidebarCategory> sidebarCategory, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->UpdateSidebarCategoriesForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->UpdateSidebarCategoriesForTeamForUser");

            // verify the required parameter 'sidebarCategory' is set
            if (sidebarCategory == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'sidebarCategory' when calling ChannelsApi->UpdateSidebarCategoriesForTeamForUser");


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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = sidebarCategory;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<SidebarCategory>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateSidebarCategoriesForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update sidebar category Updates a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <returns>SidebarCategory</returns>
        public SidebarCategory UpdateSidebarCategoryForTeamForUser(string teamId, string userId, string categoryId, SidebarCategory sidebarCategory)
        {
            MattermostClient.Net.Client.ApiResponse<SidebarCategory> localVarResponse = UpdateSidebarCategoryForTeamForUserWithHttpInfo(teamId, userId, categoryId, sidebarCategory);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update sidebar category Updates a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <returns>ApiResponse of SidebarCategory</returns>
        public MattermostClient.Net.Client.ApiResponse<SidebarCategory> UpdateSidebarCategoryForTeamForUserWithHttpInfo(string teamId, string userId, string categoryId, SidebarCategory sidebarCategory)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->UpdateSidebarCategoryForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->UpdateSidebarCategoryForTeamForUser");

            // verify the required parameter 'categoryId' is set
            if (categoryId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'categoryId' when calling ChannelsApi->UpdateSidebarCategoryForTeamForUser");

            // verify the required parameter 'sidebarCategory' is set
            if (sidebarCategory == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'sidebarCategory' when calling ChannelsApi->UpdateSidebarCategoryForTeamForUser");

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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("category_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(categoryId)); // path parameter
            localVarRequestOptions.Data = sidebarCategory;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<SidebarCategory>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories/{category_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateSidebarCategoryForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update sidebar category Updates a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SidebarCategory</returns>
        public async System.Threading.Tasks.Task<SidebarCategory> UpdateSidebarCategoryForTeamForUserAsync(string teamId, string userId, string categoryId, SidebarCategory sidebarCategory, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<SidebarCategory> localVarResponse = await UpdateSidebarCategoryForTeamForUserWithHttpInfoAsync(teamId, userId, categoryId, sidebarCategory, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update sidebar category Updates a single sidebar category for the user on the given team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="categoryId">Category GUID</param>
        /// <param name="sidebarCategory"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SidebarCategory)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<SidebarCategory>> UpdateSidebarCategoryForTeamForUserWithHttpInfoAsync(string teamId, string userId, string categoryId, SidebarCategory sidebarCategory, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->UpdateSidebarCategoryForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->UpdateSidebarCategoryForTeamForUser");

            // verify the required parameter 'categoryId' is set
            if (categoryId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'categoryId' when calling ChannelsApi->UpdateSidebarCategoryForTeamForUser");

            // verify the required parameter 'sidebarCategory' is set
            if (sidebarCategory == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'sidebarCategory' when calling ChannelsApi->UpdateSidebarCategoryForTeamForUser");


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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.PathParameters.Add("category_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(categoryId)); // path parameter
            localVarRequestOptions.Data = sidebarCategory;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<SidebarCategory>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories/{category_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateSidebarCategoryForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update user&#39;s sidebar category order Updates the order of the sidebar categories for a user on the given team. The provided array must include the IDs of all categories on the team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="requestBody"></param>
        /// <returns>List&lt;string&gt;</returns>
        public List<string> UpdateSidebarCategoryOrderForTeamForUser(string teamId, string userId, List<string> requestBody)
        {
            MattermostClient.Net.Client.ApiResponse<List<string>> localVarResponse = UpdateSidebarCategoryOrderForTeamForUserWithHttpInfo(teamId, userId, requestBody);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update user&#39;s sidebar category order Updates the order of the sidebar categories for a user on the given team. The provided array must include the IDs of all categories on the team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="requestBody"></param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<string>> UpdateSidebarCategoryOrderForTeamForUserWithHttpInfo(string teamId, string userId, List<string> requestBody)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->UpdateSidebarCategoryOrderForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->UpdateSidebarCategoryOrderForTeamForUser");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling ChannelsApi->UpdateSidebarCategoryOrderForTeamForUser");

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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<List<string>>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories/order", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateSidebarCategoryOrderForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update user&#39;s sidebar category order Updates the order of the sidebar categories for a user on the given team. The provided array must include the IDs of all categories on the team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        public async System.Threading.Tasks.Task<List<string>> UpdateSidebarCategoryOrderForTeamForUserAsync(string teamId, string userId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<string>> localVarResponse = await UpdateSidebarCategoryOrderForTeamForUserWithHttpInfoAsync(teamId, userId, requestBody, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update user&#39;s sidebar category order Updates the order of the sidebar categories for a user on the given team. The provided array must include the IDs of all categories on the team. __Minimum server version__: 5.26 ##### Permissions Must be authenticated and have the &#x60;list_team_channels&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="requestBody"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<string>>> UpdateSidebarCategoryOrderForTeamForUserWithHttpInfoAsync(string teamId, string userId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling ChannelsApi->UpdateSidebarCategoryOrderForTeamForUser");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->UpdateSidebarCategoryOrderForTeamForUser");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling ChannelsApi->UpdateSidebarCategoryOrderForTeamForUser");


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
            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = requestBody;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<List<string>>("/api/v4/users/{user_id}/teams/{team_id}/channels/categories/order", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateSidebarCategoryOrderForTeamForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// View channel Perform all the actions involved in viewing a channel. This includes marking channels as read, clearing push notifications, and updating the active channel. ##### Permissions Must be logged in as user or have &#x60;edit_other_users&#x60; permission.  __Response only includes &#x60;last_viewed_at_times&#x60; in Mattermost server 4.3 and newer.__ 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID to perform the view action for</param>
        /// <param name="viewChannelRequest">Paremeters affecting how and which channels to view</param>
        /// <returns>ViewChannel200Response</returns>
        public ViewChannel200Response ViewChannel(string userId, ViewChannelRequest viewChannelRequest)
        {
            MattermostClient.Net.Client.ApiResponse<ViewChannel200Response> localVarResponse = ViewChannelWithHttpInfo(userId, viewChannelRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// View channel Perform all the actions involved in viewing a channel. This includes marking channels as read, clearing push notifications, and updating the active channel. ##### Permissions Must be logged in as user or have &#x60;edit_other_users&#x60; permission.  __Response only includes &#x60;last_viewed_at_times&#x60; in Mattermost server 4.3 and newer.__ 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID to perform the view action for</param>
        /// <param name="viewChannelRequest">Paremeters affecting how and which channels to view</param>
        /// <returns>ApiResponse of ViewChannel200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<ViewChannel200Response> ViewChannelWithHttpInfo(string userId, ViewChannelRequest viewChannelRequest)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->ViewChannel");

            // verify the required parameter 'viewChannelRequest' is set
            if (viewChannelRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'viewChannelRequest' when calling ChannelsApi->ViewChannel");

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
            localVarRequestOptions.Data = viewChannelRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<ViewChannel200Response>("/api/v4/channels/members/{user_id}/view", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ViewChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// View channel Perform all the actions involved in viewing a channel. This includes marking channels as read, clearing push notifications, and updating the active channel. ##### Permissions Must be logged in as user or have &#x60;edit_other_users&#x60; permission.  __Response only includes &#x60;last_viewed_at_times&#x60; in Mattermost server 4.3 and newer.__ 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID to perform the view action for</param>
        /// <param name="viewChannelRequest">Paremeters affecting how and which channels to view</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ViewChannel200Response</returns>
        public async System.Threading.Tasks.Task<ViewChannel200Response> ViewChannelAsync(string userId, ViewChannelRequest viewChannelRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<ViewChannel200Response> localVarResponse = await ViewChannelWithHttpInfoAsync(userId, viewChannelRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// View channel Perform all the actions involved in viewing a channel. This includes marking channels as read, clearing push notifications, and updating the active channel. ##### Permissions Must be logged in as user or have &#x60;edit_other_users&#x60; permission.  __Response only includes &#x60;last_viewed_at_times&#x60; in Mattermost server 4.3 and newer.__ 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User ID to perform the view action for</param>
        /// <param name="viewChannelRequest">Paremeters affecting how and which channels to view</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ViewChannel200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<ViewChannel200Response>> ViewChannelWithHttpInfoAsync(string userId, ViewChannelRequest viewChannelRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling ChannelsApi->ViewChannel");

            // verify the required parameter 'viewChannelRequest' is set
            if (viewChannelRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'viewChannelRequest' when calling ChannelsApi->ViewChannel");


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
            localVarRequestOptions.Data = viewChannelRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ViewChannel200Response>("/api/v4/channels/members/{user_id}/view", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ViewChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
