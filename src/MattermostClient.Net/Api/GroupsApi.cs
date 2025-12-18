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
    public interface IGroupsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Adds members to a custom group
        /// </summary>
        /// <remarks>
        /// Adds members to a custom group.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <param name="addGroupMembersRequest"></param>
        /// <returns>List&lt;GroupMember&gt;</returns>
        List<GroupMember> AddGroupMembers(string groupId, AddGroupMembersRequest addGroupMembersRequest);

        /// <summary>
        /// Adds members to a custom group
        /// </summary>
        /// <remarks>
        /// Adds members to a custom group.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <param name="addGroupMembersRequest"></param>
        /// <returns>ApiResponse of List&lt;GroupMember&gt;</returns>
        ApiResponse<List<GroupMember>> AddGroupMembersWithHttpInfo(string groupId, AddGroupMembersRequest addGroupMembersRequest);
        /// <summary>
        /// Create a custom group
        /// </summary>
        /// <remarks>
        /// Create a &#x60;custom&#x60; type group.  #### Permission Must have &#x60;create_custom_group&#x60; permission.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest">Group object and initial members.</param>
        /// <returns></returns>
        void CreateGroup(CreateGroupRequest createGroupRequest);

        /// <summary>
        /// Create a custom group
        /// </summary>
        /// <remarks>
        /// Create a &#x60;custom&#x60; type group.  #### Permission Must have &#x60;create_custom_group&#x60; permission.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest">Group object and initial members.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> CreateGroupWithHttpInfo(CreateGroupRequest createGroupRequest);
        /// <summary>
        /// Deletes a custom group
        /// </summary>
        /// <remarks>
        /// Soft deletes a custom group.  ##### Permissions Must have &#x60;custom_group_delete&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <returns>StatusOK</returns>
        StatusOK DeleteGroup(string groupId);

        /// <summary>
        /// Deletes a custom group
        /// </summary>
        /// <remarks>
        /// Soft deletes a custom group.  ##### Permissions Must have &#x60;custom_group_delete&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> DeleteGroupWithHttpInfo(string groupId);
        /// <summary>
        /// Removes members from a custom group
        /// </summary>
        /// <remarks>
        /// Soft deletes a custom group members.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group to delete.</param>
        /// <param name="deleteGroupMembersRequest"></param>
        /// <returns>List&lt;GroupMember&gt;</returns>
        List<GroupMember> DeleteGroupMembers(string groupId, DeleteGroupMembersRequest deleteGroupMembersRequest);

        /// <summary>
        /// Removes members from a custom group
        /// </summary>
        /// <remarks>
        /// Soft deletes a custom group members.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group to delete.</param>
        /// <param name="deleteGroupMembersRequest"></param>
        /// <returns>ApiResponse of List&lt;GroupMember&gt;</returns>
        ApiResponse<List<GroupMember>> DeleteGroupMembersWithHttpInfo(string groupId, DeleteGroupMembersRequest deleteGroupMembersRequest);
        /// <summary>
        /// Get a group
        /// </summary>
        /// <remarks>
        /// Get group from the provided group id string  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>Group</returns>
        Group GetGroup(string groupId);

        /// <summary>
        /// Get a group
        /// </summary>
        /// <remarks>
        /// Get group from the provided group id string  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>ApiResponse of Group</returns>
        ApiResponse<Group> GetGroupWithHttpInfo(string groupId);
        /// <summary>
        /// Get group stats
        /// </summary>
        /// <remarks>
        /// Retrieve the stats of a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.26 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>GetGroupStats200Response</returns>
        GetGroupStats200Response GetGroupStats(string groupId);

        /// <summary>
        /// Get group stats
        /// </summary>
        /// <remarks>
        /// Retrieve the stats of a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.26 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>ApiResponse of GetGroupStats200Response</returns>
        ApiResponse<GetGroupStats200Response> GetGroupStatsWithHttpInfo(string groupId);
        /// <summary>
        /// Get GroupSyncable from channel ID
        /// </summary>
        /// <remarks>
        /// Get the GroupSyncable object with group_id and channel_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>GroupSyncableChannel</returns>
        GroupSyncableChannel GetGroupSyncableForChannelId(string groupId, string channelId);

        /// <summary>
        /// Get GroupSyncable from channel ID
        /// </summary>
        /// <remarks>
        /// Get the GroupSyncable object with group_id and channel_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of GroupSyncableChannel</returns>
        ApiResponse<GroupSyncableChannel> GetGroupSyncableForChannelIdWithHttpInfo(string groupId, string channelId);
        /// <summary>
        /// Get GroupSyncable from Team ID
        /// </summary>
        /// <remarks>
        /// Get the GroupSyncable object with group_id and team_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>GroupSyncableTeam</returns>
        GroupSyncableTeam GetGroupSyncableForTeamId(string groupId, string teamId);

        /// <summary>
        /// Get GroupSyncable from Team ID
        /// </summary>
        /// <remarks>
        /// Get the GroupSyncable object with group_id and team_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of GroupSyncableTeam</returns>
        ApiResponse<GroupSyncableTeam> GetGroupSyncableForTeamIdWithHttpInfo(string groupId, string teamId);
        /// <summary>
        /// Get group channels
        /// </summary>
        /// <remarks>
        /// Retrieve the list of channels associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>List&lt;GroupSyncableChannels&gt;</returns>
        List<GroupSyncableChannels> GetGroupSyncablesChannels(string groupId);

        /// <summary>
        /// Get group channels
        /// </summary>
        /// <remarks>
        /// Retrieve the list of channels associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>ApiResponse of List&lt;GroupSyncableChannels&gt;</returns>
        ApiResponse<List<GroupSyncableChannels>> GetGroupSyncablesChannelsWithHttpInfo(string groupId);
        /// <summary>
        /// Get group teams
        /// </summary>
        /// <remarks>
        /// Retrieve the list of teams associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>List&lt;GroupSyncableTeams&gt;</returns>
        List<GroupSyncableTeams> GetGroupSyncablesTeams(string groupId);

        /// <summary>
        /// Get group teams
        /// </summary>
        /// <remarks>
        /// Retrieve the list of teams associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>ApiResponse of List&lt;GroupSyncableTeams&gt;</returns>
        ApiResponse<List<GroupSyncableTeams>> GetGroupSyncablesTeamsWithHttpInfo(string groupId);
        /// <summary>
        /// Get group users
        /// </summary>
        /// <remarks>
        /// Retrieve the list of users associated with a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <returns>GetGroupUsers200Response</returns>
        GetGroupUsers200Response GetGroupUsers(string groupId, int? page = default, int? perPage = default);

        /// <summary>
        /// Get group users
        /// </summary>
        /// <remarks>
        /// Retrieve the list of users associated with a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of GetGroupUsers200Response</returns>
        ApiResponse<GetGroupUsers200Response> GetGroupUsersWithHttpInfo(string groupId, int? page = default, int? perPage = default);
        /// <summary>
        /// Get groups
        /// </summary>
        /// <remarks>
        /// Retrieve a list of all groups not associated to a particular channel or team.  If you use &#x60;not_associated_to_team&#x60;, you must be a team admin for that particular team (permission to manage that team).  If you use &#x60;not_associated_to_channel&#x60;, you must be a channel admin for that particular channel (permission to manage that channel).  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="q">String to pattern match the &#x60;name&#x60; and &#x60;display_name&#x60; field. Will return all groups whose &#x60;name&#x60; and &#x60;display_name&#x60; field match any of the text. (optional)</param>
        /// <param name="includeMemberCount">Boolean which adds the &#x60;member_count&#x60; attribute to each group JSON object (optional)</param>
        /// <param name="notAssociatedToTeam">Team GUID which is used to return all the groups not associated to this team (optional)</param>
        /// <param name="notAssociatedToChannel">Group GUID which is used to return all the groups not associated to this channel (optional)</param>
        /// <param name="since">Only return groups that have been modified since the given Unix timestamp (in milliseconds). All modified groups, including deleted and created groups, will be returned. __Minimum server version__: 5.24  (optional)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <returns>List&lt;Group&gt;</returns>
        List<Group> GetGroups(int? page = default, int? perPage = default, string? q = default, bool? includeMemberCount = default, string? notAssociatedToTeam = default, string? notAssociatedToChannel = default, int? since = default, bool? filterAllowReference = default);

        /// <summary>
        /// Get groups
        /// </summary>
        /// <remarks>
        /// Retrieve a list of all groups not associated to a particular channel or team.  If you use &#x60;not_associated_to_team&#x60;, you must be a team admin for that particular team (permission to manage that team).  If you use &#x60;not_associated_to_channel&#x60;, you must be a channel admin for that particular channel (permission to manage that channel).  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="q">String to pattern match the &#x60;name&#x60; and &#x60;display_name&#x60; field. Will return all groups whose &#x60;name&#x60; and &#x60;display_name&#x60; field match any of the text. (optional)</param>
        /// <param name="includeMemberCount">Boolean which adds the &#x60;member_count&#x60; attribute to each group JSON object (optional)</param>
        /// <param name="notAssociatedToTeam">Team GUID which is used to return all the groups not associated to this team (optional)</param>
        /// <param name="notAssociatedToChannel">Group GUID which is used to return all the groups not associated to this channel (optional)</param>
        /// <param name="since">Only return groups that have been modified since the given Unix timestamp (in milliseconds). All modified groups, including deleted and created groups, will be returned. __Minimum server version__: 5.24  (optional)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        ApiResponse<List<Group>> GetGroupsWithHttpInfo(int? page = default, int? perPage = default, string? q = default, bool? includeMemberCount = default, string? notAssociatedToTeam = default, string? notAssociatedToChannel = default, int? since = default, bool? filterAllowReference = default);
        /// <summary>
        /// Get team groups by channels
        /// </summary>
        /// <remarks>
        /// Retrieve the set of groups associated with the channels in the given team grouped by channel.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="paginate">Boolean to determine whether the pagination should be applied or not (optional, default to false)</param>
        /// <returns>List&lt;Dictionary&lt;string, List&lt;GroupWithSchemeAdmin&gt;&gt;&gt;</returns>
        List<Dictionary<string, List<GroupWithSchemeAdmin>>> GetGroupsAssociatedToChannelsByTeam(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? paginate = default);

        /// <summary>
        /// Get team groups by channels
        /// </summary>
        /// <remarks>
        /// Retrieve the set of groups associated with the channels in the given team grouped by channel.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="paginate">Boolean to determine whether the pagination should be applied or not (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;Dictionary&lt;string, List&lt;GroupWithSchemeAdmin&gt;&gt;&gt;</returns>
        ApiResponse<List<Dictionary<string, List<GroupWithSchemeAdmin>>>> GetGroupsAssociatedToChannelsByTeamWithHttpInfo(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? paginate = default);
        /// <summary>
        /// Get channel groups
        /// </summary>
        /// <remarks>
        /// Retrieve the list of groups associated with a given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <returns>List&lt;Group&gt;</returns>
        List<Group> GetGroupsByChannel(string channelId, int? page = default, int? perPage = default, bool? filterAllowReference = default);

        /// <summary>
        /// Get channel groups
        /// </summary>
        /// <remarks>
        /// Retrieve the list of groups associated with a given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        ApiResponse<List<Group>> GetGroupsByChannelWithHttpInfo(string channelId, int? page = default, int? perPage = default, bool? filterAllowReference = default);
        /// <summary>
        /// Get groups by name
        /// </summary>
        /// <remarks>
        /// Get a list of groups based on a provided list of names.  ##### Permissions Requires an active session but no other permissions.  __Minimum server version__: 11.0 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of group names</param>
        /// <returns>List&lt;Group&gt;</returns>
        List<Group> GetGroupsByNames(List<string> requestBody);

        /// <summary>
        /// Get groups by name
        /// </summary>
        /// <remarks>
        /// Get a list of groups based on a provided list of names.  ##### Permissions Requires an active session but no other permissions.  __Minimum server version__: 11.0 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of group names</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        ApiResponse<List<Group>> GetGroupsByNamesWithHttpInfo(List<string> requestBody);
        /// <summary>
        /// Get team groups
        /// </summary>
        /// <remarks>
        /// Retrieve the list of groups associated with a given team.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="includeMemberCount">Boolean which adds a &#x60;member_count&#x60; field to each group object. (optional, default to false)</param>
        /// <param name="includeTimezones">Boolean which adds timezone information for group members. (optional, default to false)</param>
        /// <param name="includeTotalCount">Boolean which adds total count of groups in the response. (optional, default to false)</param>
        /// <param name="includeArchived">Boolean which includes archived groups in the response. (optional, default to false)</param>
        /// <param name="filterArchived">Boolean which filters out archived groups from the response. (optional, default to false)</param>
        /// <param name="filterParentTeamPermitted">Boolean which filters groups based on parent team permissions. (optional, default to false)</param>
        /// <param name="filterHasMember">User ID to filter groups that have this member. (optional)</param>
        /// <param name="includeMemberIds">Boolean which adds member IDs to the group objects. (optional, default to false)</param>
        /// <param name="onlySyncableSources">Boolean which includes groups from syncable sources. (optional, default to false)</param>
        /// <returns>List&lt;Group&gt;</returns>
        List<Group> GetGroupsByTeam(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? includeMemberCount = default, bool? includeTimezones = default, bool? includeTotalCount = default, bool? includeArchived = default, bool? filterArchived = default, bool? filterParentTeamPermitted = default, string? filterHasMember = default, bool? includeMemberIds = default, bool? onlySyncableSources = default);

        /// <summary>
        /// Get team groups
        /// </summary>
        /// <remarks>
        /// Retrieve the list of groups associated with a given team.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="includeMemberCount">Boolean which adds a &#x60;member_count&#x60; field to each group object. (optional, default to false)</param>
        /// <param name="includeTimezones">Boolean which adds timezone information for group members. (optional, default to false)</param>
        /// <param name="includeTotalCount">Boolean which adds total count of groups in the response. (optional, default to false)</param>
        /// <param name="includeArchived">Boolean which includes archived groups in the response. (optional, default to false)</param>
        /// <param name="filterArchived">Boolean which filters out archived groups from the response. (optional, default to false)</param>
        /// <param name="filterParentTeamPermitted">Boolean which filters groups based on parent team permissions. (optional, default to false)</param>
        /// <param name="filterHasMember">User ID to filter groups that have this member. (optional)</param>
        /// <param name="includeMemberIds">Boolean which adds member IDs to the group objects. (optional, default to false)</param>
        /// <param name="onlySyncableSources">Boolean which includes groups from syncable sources. (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        ApiResponse<List<Group>> GetGroupsByTeamWithHttpInfo(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? includeMemberCount = default, bool? includeTimezones = default, bool? includeTotalCount = default, bool? includeArchived = default, bool? filterArchived = default, bool? filterParentTeamPermitted = default, string? filterHasMember = default, bool? includeMemberIds = default, bool? onlySyncableSources = default);
        /// <summary>
        /// Get groups for a userId
        /// </summary>
        /// <remarks>
        /// Retrieve the list of groups associated to the user  __Minimum server version__: 5.24 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>List&lt;Group&gt;</returns>
        List<Group> GetGroupsByUserId(string userId);

        /// <summary>
        /// Get groups for a userId
        /// </summary>
        /// <remarks>
        /// Retrieve the list of groups associated to the user  __Minimum server version__: 5.24 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        ApiResponse<List<Group>> GetGroupsByUserIdWithHttpInfo(string userId);
        /// <summary>
        /// Link a channel to a group
        /// </summary>
        /// <remarks>
        /// Link a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>GroupSyncableChannel</returns>
        GroupSyncableChannel LinkGroupSyncableForChannel(string groupId, string channelId);

        /// <summary>
        /// Link a channel to a group
        /// </summary>
        /// <remarks>
        /// Link a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of GroupSyncableChannel</returns>
        ApiResponse<GroupSyncableChannel> LinkGroupSyncableForChannelWithHttpInfo(string groupId, string channelId);
        /// <summary>
        /// Link a team to a group
        /// </summary>
        /// <remarks>
        /// Link a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>GroupSyncableTeam</returns>
        GroupSyncableTeam LinkGroupSyncableForTeam(string groupId, string teamId);

        /// <summary>
        /// Link a team to a group
        /// </summary>
        /// <remarks>
        /// Link a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of GroupSyncableTeam</returns>
        ApiResponse<GroupSyncableTeam> LinkGroupSyncableForTeamWithHttpInfo(string groupId, string teamId);
        /// <summary>
        /// Patch a group
        /// </summary>
        /// <remarks>
        /// Partially update a group by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="patchGroupRequest">Group object that is to be updated</param>
        /// <returns>Group</returns>
        Group PatchGroup(string groupId, PatchGroupRequest patchGroupRequest);

        /// <summary>
        /// Patch a group
        /// </summary>
        /// <remarks>
        /// Partially update a group by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="patchGroupRequest">Group object that is to be updated</param>
        /// <returns>ApiResponse of Group</returns>
        ApiResponse<Group> PatchGroupWithHttpInfo(string groupId, PatchGroupRequest patchGroupRequest);
        /// <summary>
        /// Patch a GroupSyncable associated to Channel
        /// </summary>
        /// <remarks>
        /// Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <returns>GroupSyncableChannel</returns>
        GroupSyncableChannel PatchGroupSyncableForChannel(string groupId, string channelId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest);

        /// <summary>
        /// Patch a GroupSyncable associated to Channel
        /// </summary>
        /// <remarks>
        /// Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <returns>ApiResponse of GroupSyncableChannel</returns>
        ApiResponse<GroupSyncableChannel> PatchGroupSyncableForChannelWithHttpInfo(string groupId, string channelId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest);
        /// <summary>
        /// Patch a GroupSyncable associated to Team
        /// </summary>
        /// <remarks>
        /// Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <returns>GroupSyncableTeam</returns>
        GroupSyncableTeam PatchGroupSyncableForTeam(string groupId, string teamId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest);

        /// <summary>
        /// Patch a GroupSyncable associated to Team
        /// </summary>
        /// <remarks>
        /// Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <returns>ApiResponse of GroupSyncableTeam</returns>
        ApiResponse<GroupSyncableTeam> PatchGroupSyncableForTeamWithHttpInfo(string groupId, string teamId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest);
        /// <summary>
        /// Restore a previously deleted group.
        /// </summary>
        /// <remarks>
        /// Restores a previously deleted custom group, allowing it to be used normally. May not be used with LDAP groups. ##### Permissions Must have &#x60;restore_custom_group&#x60; permission for the given group. __Minimum server version__: 7.7 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK RestoreGroup(string groupId);

        /// <summary>
        /// Restore a previously deleted group.
        /// </summary>
        /// <remarks>
        /// Restores a previously deleted custom group, allowing it to be used normally. May not be used with LDAP groups. ##### Permissions Must have &#x60;restore_custom_group&#x60; permission for the given group. __Minimum server version__: 7.7 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> RestoreGroupWithHttpInfo(string groupId);
        /// <summary>
        /// Delete a link from a channel to a group
        /// </summary>
        /// <remarks>
        /// Delete a link from a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK UnlinkGroupSyncableForChannel(string groupId, string channelId);

        /// <summary>
        /// Delete a link from a channel to a group
        /// </summary>
        /// <remarks>
        /// Delete a link from a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> UnlinkGroupSyncableForChannelWithHttpInfo(string groupId, string channelId);
        /// <summary>
        /// Delete a link from a team to a group
        /// </summary>
        /// <remarks>
        /// Delete a link from a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK UnlinkGroupSyncableForTeam(string groupId, string teamId);

        /// <summary>
        /// Delete a link from a team to a group
        /// </summary>
        /// <remarks>
        /// Delete a link from a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> UnlinkGroupSyncableForTeamWithHttpInfo(string groupId, string teamId);
        /// <summary>
        /// Delete a link for LDAP group
        /// </summary>
        /// <remarks>
        /// ##### Permissions Must have &#x60;manage_system&#x60; permission. __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Group GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK UnlinkLdapGroup(string remoteId);

        /// <summary>
        /// Delete a link for LDAP group
        /// </summary>
        /// <remarks>
        /// ##### Permissions Must have &#x60;manage_system&#x60; permission. __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Group GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> UnlinkLdapGroupWithHttpInfo(string remoteId);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IGroupsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Adds members to a custom group
        /// </summary>
        /// <remarks>
        /// Adds members to a custom group.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <param name="addGroupMembersRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupMember&gt;</returns>
        System.Threading.Tasks.Task<List<GroupMember>> AddGroupMembersAsync(string groupId, AddGroupMembersRequest addGroupMembersRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds members to a custom group
        /// </summary>
        /// <remarks>
        /// Adds members to a custom group.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <param name="addGroupMembersRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupMember&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<GroupMember>>> AddGroupMembersWithHttpInfoAsync(string groupId, AddGroupMembersRequest addGroupMembersRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a custom group
        /// </summary>
        /// <remarks>
        /// Create a &#x60;custom&#x60; type group.  #### Permission Must have &#x60;create_custom_group&#x60; permission.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest">Group object and initial members.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task CreateGroupAsync(CreateGroupRequest createGroupRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a custom group
        /// </summary>
        /// <remarks>
        /// Create a &#x60;custom&#x60; type group.  #### Permission Must have &#x60;create_custom_group&#x60; permission.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest">Group object and initial members.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> CreateGroupWithHttpInfoAsync(CreateGroupRequest createGroupRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deletes a custom group
        /// </summary>
        /// <remarks>
        /// Soft deletes a custom group.  ##### Permissions Must have &#x60;custom_group_delete&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> DeleteGroupAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a custom group
        /// </summary>
        /// <remarks>
        /// Soft deletes a custom group.  ##### Permissions Must have &#x60;custom_group_delete&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> DeleteGroupWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Removes members from a custom group
        /// </summary>
        /// <remarks>
        /// Soft deletes a custom group members.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group to delete.</param>
        /// <param name="deleteGroupMembersRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupMember&gt;</returns>
        System.Threading.Tasks.Task<List<GroupMember>> DeleteGroupMembersAsync(string groupId, DeleteGroupMembersRequest deleteGroupMembersRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes members from a custom group
        /// </summary>
        /// <remarks>
        /// Soft deletes a custom group members.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group to delete.</param>
        /// <param name="deleteGroupMembersRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupMember&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<GroupMember>>> DeleteGroupMembersWithHttpInfoAsync(string groupId, DeleteGroupMembersRequest deleteGroupMembersRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a group
        /// </summary>
        /// <remarks>
        /// Get group from the provided group id string  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Group</returns>
        System.Threading.Tasks.Task<Group> GetGroupAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a group
        /// </summary>
        /// <remarks>
        /// Get group from the provided group id string  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Group)</returns>
        System.Threading.Tasks.Task<ApiResponse<Group>> GetGroupWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get group stats
        /// </summary>
        /// <remarks>
        /// Retrieve the stats of a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.26 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GetGroupStats200Response</returns>
        System.Threading.Tasks.Task<GetGroupStats200Response> GetGroupStatsAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get group stats
        /// </summary>
        /// <remarks>
        /// Retrieve the stats of a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.26 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GetGroupStats200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<GetGroupStats200Response>> GetGroupStatsWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get GroupSyncable from channel ID
        /// </summary>
        /// <remarks>
        /// Get the GroupSyncable object with group_id and channel_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupSyncableChannel</returns>
        System.Threading.Tasks.Task<GroupSyncableChannel> GetGroupSyncableForChannelIdAsync(string groupId, string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get GroupSyncable from channel ID
        /// </summary>
        /// <remarks>
        /// Get the GroupSyncable object with group_id and channel_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupSyncableChannel)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupSyncableChannel>> GetGroupSyncableForChannelIdWithHttpInfoAsync(string groupId, string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get GroupSyncable from Team ID
        /// </summary>
        /// <remarks>
        /// Get the GroupSyncable object with group_id and team_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupSyncableTeam</returns>
        System.Threading.Tasks.Task<GroupSyncableTeam> GetGroupSyncableForTeamIdAsync(string groupId, string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get GroupSyncable from Team ID
        /// </summary>
        /// <remarks>
        /// Get the GroupSyncable object with group_id and team_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupSyncableTeam)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupSyncableTeam>> GetGroupSyncableForTeamIdWithHttpInfoAsync(string groupId, string teamId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get group channels
        /// </summary>
        /// <remarks>
        /// Retrieve the list of channels associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupSyncableChannels&gt;</returns>
        System.Threading.Tasks.Task<List<GroupSyncableChannels>> GetGroupSyncablesChannelsAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get group channels
        /// </summary>
        /// <remarks>
        /// Retrieve the list of channels associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupSyncableChannels&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<GroupSyncableChannels>>> GetGroupSyncablesChannelsWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get group teams
        /// </summary>
        /// <remarks>
        /// Retrieve the list of teams associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupSyncableTeams&gt;</returns>
        System.Threading.Tasks.Task<List<GroupSyncableTeams>> GetGroupSyncablesTeamsAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get group teams
        /// </summary>
        /// <remarks>
        /// Retrieve the list of teams associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupSyncableTeams&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<GroupSyncableTeams>>> GetGroupSyncablesTeamsWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get group users
        /// </summary>
        /// <remarks>
        /// Retrieve the list of users associated with a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GetGroupUsers200Response</returns>
        System.Threading.Tasks.Task<GetGroupUsers200Response> GetGroupUsersAsync(string groupId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get group users
        /// </summary>
        /// <remarks>
        /// Retrieve the list of users associated with a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GetGroupUsers200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<GetGroupUsers200Response>> GetGroupUsersWithHttpInfoAsync(string groupId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get groups
        /// </summary>
        /// <remarks>
        /// Retrieve a list of all groups not associated to a particular channel or team.  If you use &#x60;not_associated_to_team&#x60;, you must be a team admin for that particular team (permission to manage that team).  If you use &#x60;not_associated_to_channel&#x60;, you must be a channel admin for that particular channel (permission to manage that channel).  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="q">String to pattern match the &#x60;name&#x60; and &#x60;display_name&#x60; field. Will return all groups whose &#x60;name&#x60; and &#x60;display_name&#x60; field match any of the text. (optional)</param>
        /// <param name="includeMemberCount">Boolean which adds the &#x60;member_count&#x60; attribute to each group JSON object (optional)</param>
        /// <param name="notAssociatedToTeam">Team GUID which is used to return all the groups not associated to this team (optional)</param>
        /// <param name="notAssociatedToChannel">Group GUID which is used to return all the groups not associated to this channel (optional)</param>
        /// <param name="since">Only return groups that have been modified since the given Unix timestamp (in milliseconds). All modified groups, including deleted and created groups, will be returned. __Minimum server version__: 5.24  (optional)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        System.Threading.Tasks.Task<List<Group>> GetGroupsAsync(int? page = default, int? perPage = default, string? q = default, bool? includeMemberCount = default, string? notAssociatedToTeam = default, string? notAssociatedToChannel = default, int? since = default, bool? filterAllowReference = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get groups
        /// </summary>
        /// <remarks>
        /// Retrieve a list of all groups not associated to a particular channel or team.  If you use &#x60;not_associated_to_team&#x60;, you must be a team admin for that particular team (permission to manage that team).  If you use &#x60;not_associated_to_channel&#x60;, you must be a channel admin for that particular channel (permission to manage that channel).  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="q">String to pattern match the &#x60;name&#x60; and &#x60;display_name&#x60; field. Will return all groups whose &#x60;name&#x60; and &#x60;display_name&#x60; field match any of the text. (optional)</param>
        /// <param name="includeMemberCount">Boolean which adds the &#x60;member_count&#x60; attribute to each group JSON object (optional)</param>
        /// <param name="notAssociatedToTeam">Team GUID which is used to return all the groups not associated to this team (optional)</param>
        /// <param name="notAssociatedToChannel">Group GUID which is used to return all the groups not associated to this channel (optional)</param>
        /// <param name="since">Only return groups that have been modified since the given Unix timestamp (in milliseconds). All modified groups, including deleted and created groups, will be returned. __Minimum server version__: 5.24  (optional)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Group>>> GetGroupsWithHttpInfoAsync(int? page = default, int? perPage = default, string? q = default, bool? includeMemberCount = default, string? notAssociatedToTeam = default, string? notAssociatedToChannel = default, int? since = default, bool? filterAllowReference = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get team groups by channels
        /// </summary>
        /// <remarks>
        /// Retrieve the set of groups associated with the channels in the given team grouped by channel.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="paginate">Boolean to determine whether the pagination should be applied or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Dictionary&lt;string, List&lt;GroupWithSchemeAdmin&gt;&gt;&gt;</returns>
        System.Threading.Tasks.Task<List<Dictionary<string, List<GroupWithSchemeAdmin>>>> GetGroupsAssociatedToChannelsByTeamAsync(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? paginate = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get team groups by channels
        /// </summary>
        /// <remarks>
        /// Retrieve the set of groups associated with the channels in the given team grouped by channel.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="paginate">Boolean to determine whether the pagination should be applied or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Dictionary&lt;string, List&lt;GroupWithSchemeAdmin&gt;&gt;&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Dictionary<string, List<GroupWithSchemeAdmin>>>>> GetGroupsAssociatedToChannelsByTeamWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? paginate = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get channel groups
        /// </summary>
        /// <remarks>
        /// Retrieve the list of groups associated with a given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        System.Threading.Tasks.Task<List<Group>> GetGroupsByChannelAsync(string channelId, int? page = default, int? perPage = default, bool? filterAllowReference = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get channel groups
        /// </summary>
        /// <remarks>
        /// Retrieve the list of groups associated with a given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Group>>> GetGroupsByChannelWithHttpInfoAsync(string channelId, int? page = default, int? perPage = default, bool? filterAllowReference = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get groups by name
        /// </summary>
        /// <remarks>
        /// Get a list of groups based on a provided list of names.  ##### Permissions Requires an active session but no other permissions.  __Minimum server version__: 11.0 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of group names</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        System.Threading.Tasks.Task<List<Group>> GetGroupsByNamesAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get groups by name
        /// </summary>
        /// <remarks>
        /// Get a list of groups based on a provided list of names.  ##### Permissions Requires an active session but no other permissions.  __Minimum server version__: 11.0 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of group names</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Group>>> GetGroupsByNamesWithHttpInfoAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get team groups
        /// </summary>
        /// <remarks>
        /// Retrieve the list of groups associated with a given team.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="includeMemberCount">Boolean which adds a &#x60;member_count&#x60; field to each group object. (optional, default to false)</param>
        /// <param name="includeTimezones">Boolean which adds timezone information for group members. (optional, default to false)</param>
        /// <param name="includeTotalCount">Boolean which adds total count of groups in the response. (optional, default to false)</param>
        /// <param name="includeArchived">Boolean which includes archived groups in the response. (optional, default to false)</param>
        /// <param name="filterArchived">Boolean which filters out archived groups from the response. (optional, default to false)</param>
        /// <param name="filterParentTeamPermitted">Boolean which filters groups based on parent team permissions. (optional, default to false)</param>
        /// <param name="filterHasMember">User ID to filter groups that have this member. (optional)</param>
        /// <param name="includeMemberIds">Boolean which adds member IDs to the group objects. (optional, default to false)</param>
        /// <param name="onlySyncableSources">Boolean which includes groups from syncable sources. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        System.Threading.Tasks.Task<List<Group>> GetGroupsByTeamAsync(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? includeMemberCount = default, bool? includeTimezones = default, bool? includeTotalCount = default, bool? includeArchived = default, bool? filterArchived = default, bool? filterParentTeamPermitted = default, string? filterHasMember = default, bool? includeMemberIds = default, bool? onlySyncableSources = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get team groups
        /// </summary>
        /// <remarks>
        /// Retrieve the list of groups associated with a given team.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="includeMemberCount">Boolean which adds a &#x60;member_count&#x60; field to each group object. (optional, default to false)</param>
        /// <param name="includeTimezones">Boolean which adds timezone information for group members. (optional, default to false)</param>
        /// <param name="includeTotalCount">Boolean which adds total count of groups in the response. (optional, default to false)</param>
        /// <param name="includeArchived">Boolean which includes archived groups in the response. (optional, default to false)</param>
        /// <param name="filterArchived">Boolean which filters out archived groups from the response. (optional, default to false)</param>
        /// <param name="filterParentTeamPermitted">Boolean which filters groups based on parent team permissions. (optional, default to false)</param>
        /// <param name="filterHasMember">User ID to filter groups that have this member. (optional)</param>
        /// <param name="includeMemberIds">Boolean which adds member IDs to the group objects. (optional, default to false)</param>
        /// <param name="onlySyncableSources">Boolean which includes groups from syncable sources. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Group>>> GetGroupsByTeamWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? includeMemberCount = default, bool? includeTimezones = default, bool? includeTotalCount = default, bool? includeArchived = default, bool? filterArchived = default, bool? filterParentTeamPermitted = default, string? filterHasMember = default, bool? includeMemberIds = default, bool? onlySyncableSources = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get groups for a userId
        /// </summary>
        /// <remarks>
        /// Retrieve the list of groups associated to the user  __Minimum server version__: 5.24 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        System.Threading.Tasks.Task<List<Group>> GetGroupsByUserIdAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get groups for a userId
        /// </summary>
        /// <remarks>
        /// Retrieve the list of groups associated to the user  __Minimum server version__: 5.24 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Group>>> GetGroupsByUserIdWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Link a channel to a group
        /// </summary>
        /// <remarks>
        /// Link a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupSyncableChannel</returns>
        System.Threading.Tasks.Task<GroupSyncableChannel> LinkGroupSyncableForChannelAsync(string groupId, string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Link a channel to a group
        /// </summary>
        /// <remarks>
        /// Link a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupSyncableChannel)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupSyncableChannel>> LinkGroupSyncableForChannelWithHttpInfoAsync(string groupId, string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Link a team to a group
        /// </summary>
        /// <remarks>
        /// Link a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupSyncableTeam</returns>
        System.Threading.Tasks.Task<GroupSyncableTeam> LinkGroupSyncableForTeamAsync(string groupId, string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Link a team to a group
        /// </summary>
        /// <remarks>
        /// Link a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupSyncableTeam)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupSyncableTeam>> LinkGroupSyncableForTeamWithHttpInfoAsync(string groupId, string teamId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch a group
        /// </summary>
        /// <remarks>
        /// Partially update a group by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="patchGroupRequest">Group object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Group</returns>
        System.Threading.Tasks.Task<Group> PatchGroupAsync(string groupId, PatchGroupRequest patchGroupRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Patch a group
        /// </summary>
        /// <remarks>
        /// Partially update a group by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="patchGroupRequest">Group object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Group)</returns>
        System.Threading.Tasks.Task<ApiResponse<Group>> PatchGroupWithHttpInfoAsync(string groupId, PatchGroupRequest patchGroupRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch a GroupSyncable associated to Channel
        /// </summary>
        /// <remarks>
        /// Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupSyncableChannel</returns>
        System.Threading.Tasks.Task<GroupSyncableChannel> PatchGroupSyncableForChannelAsync(string groupId, string channelId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Patch a GroupSyncable associated to Channel
        /// </summary>
        /// <remarks>
        /// Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupSyncableChannel)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupSyncableChannel>> PatchGroupSyncableForChannelWithHttpInfoAsync(string groupId, string channelId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch a GroupSyncable associated to Team
        /// </summary>
        /// <remarks>
        /// Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupSyncableTeam</returns>
        System.Threading.Tasks.Task<GroupSyncableTeam> PatchGroupSyncableForTeamAsync(string groupId, string teamId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Patch a GroupSyncable associated to Team
        /// </summary>
        /// <remarks>
        /// Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupSyncableTeam)</returns>
        System.Threading.Tasks.Task<ApiResponse<GroupSyncableTeam>> PatchGroupSyncableForTeamWithHttpInfoAsync(string groupId, string teamId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Restore a previously deleted group.
        /// </summary>
        /// <remarks>
        /// Restores a previously deleted custom group, allowing it to be used normally. May not be used with LDAP groups. ##### Permissions Must have &#x60;restore_custom_group&#x60; permission for the given group. __Minimum server version__: 7.7 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> RestoreGroupAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Restore a previously deleted group.
        /// </summary>
        /// <remarks>
        /// Restores a previously deleted custom group, allowing it to be used normally. May not be used with LDAP groups. ##### Permissions Must have &#x60;restore_custom_group&#x60; permission for the given group. __Minimum server version__: 7.7 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> RestoreGroupWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a link from a channel to a group
        /// </summary>
        /// <remarks>
        /// Delete a link from a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> UnlinkGroupSyncableForChannelAsync(string groupId, string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a link from a channel to a group
        /// </summary>
        /// <remarks>
        /// Delete a link from a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> UnlinkGroupSyncableForChannelWithHttpInfoAsync(string groupId, string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a link from a team to a group
        /// </summary>
        /// <remarks>
        /// Delete a link from a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> UnlinkGroupSyncableForTeamAsync(string groupId, string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a link from a team to a group
        /// </summary>
        /// <remarks>
        /// Delete a link from a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> UnlinkGroupSyncableForTeamWithHttpInfoAsync(string groupId, string teamId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a link for LDAP group
        /// </summary>
        /// <remarks>
        /// ##### Permissions Must have &#x60;manage_system&#x60; permission. __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> UnlinkLdapGroupAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a link for LDAP group
        /// </summary>
        /// <remarks>
        /// ##### Permissions Must have &#x60;manage_system&#x60; permission. __Minimum server version__: 5.11 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> UnlinkLdapGroupWithHttpInfoAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IGroupsApi : IGroupsApiSync, IGroupsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class GroupsApi : IDisposable, IGroupsApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public GroupsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public GroupsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="GroupsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public GroupsApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="GroupsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public GroupsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupsApi"/> class.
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
        public GroupsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="GroupsApi"/> class using Configuration object.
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
        public GroupsApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="GroupsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public GroupsApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Adds members to a custom group Adds members to a custom group.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <param name="addGroupMembersRequest"></param>
        /// <returns>List&lt;GroupMember&gt;</returns>
        public List<GroupMember> AddGroupMembers(string groupId, AddGroupMembersRequest addGroupMembersRequest)
        {
            MattermostClient.Net.Client.ApiResponse<List<GroupMember>> localVarResponse = AddGroupMembersWithHttpInfo(groupId, addGroupMembersRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Adds members to a custom group Adds members to a custom group.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <param name="addGroupMembersRequest"></param>
        /// <returns>ApiResponse of List&lt;GroupMember&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<GroupMember>> AddGroupMembersWithHttpInfo(string groupId, AddGroupMembersRequest addGroupMembersRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->AddGroupMembers");

            // verify the required parameter 'addGroupMembersRequest' is set
            if (addGroupMembersRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'addGroupMembersRequest' when calling GroupsApi->AddGroupMembers");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.Data = addGroupMembersRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<GroupMember>>("/api/v4/groups/{group_id}/members", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddGroupMembers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Adds members to a custom group Adds members to a custom group.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <param name="addGroupMembersRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupMember&gt;</returns>
        public async System.Threading.Tasks.Task<List<GroupMember>> AddGroupMembersAsync(string groupId, AddGroupMembersRequest addGroupMembersRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<GroupMember>> localVarResponse = await AddGroupMembersWithHttpInfoAsync(groupId, addGroupMembersRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Adds members to a custom group Adds members to a custom group.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <param name="addGroupMembersRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupMember&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<GroupMember>>> AddGroupMembersWithHttpInfoAsync(string groupId, AddGroupMembersRequest addGroupMembersRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->AddGroupMembers");

            // verify the required parameter 'addGroupMembersRequest' is set
            if (addGroupMembersRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'addGroupMembersRequest' when calling GroupsApi->AddGroupMembers");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.Data = addGroupMembersRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<GroupMember>>("/api/v4/groups/{group_id}/members", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddGroupMembers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a custom group Create a &#x60;custom&#x60; type group.  #### Permission Must have &#x60;create_custom_group&#x60; permission.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest">Group object and initial members.</param>
        /// <returns></returns>
        public void CreateGroup(CreateGroupRequest createGroupRequest)
        {
            CreateGroupWithHttpInfo(createGroupRequest);
        }

        /// <summary>
        /// Create a custom group Create a &#x60;custom&#x60; type group.  #### Permission Must have &#x60;create_custom_group&#x60; permission.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest">Group object and initial members.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> CreateGroupWithHttpInfo(CreateGroupRequest createGroupRequest)
        {
            // verify the required parameter 'createGroupRequest' is set
            if (createGroupRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createGroupRequest' when calling GroupsApi->CreateGroup");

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

            localVarRequestOptions.Data = createGroupRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/api/v4/groups", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a custom group Create a &#x60;custom&#x60; type group.  #### Permission Must have &#x60;create_custom_group&#x60; permission.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest">Group object and initial members.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task CreateGroupAsync(CreateGroupRequest createGroupRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            await CreateGroupWithHttpInfoAsync(createGroupRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Create a custom group Create a &#x60;custom&#x60; type group.  #### Permission Must have &#x60;create_custom_group&#x60; permission.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createGroupRequest">Group object and initial members.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> CreateGroupWithHttpInfoAsync(CreateGroupRequest createGroupRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'createGroupRequest' is set
            if (createGroupRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createGroupRequest' when calling GroupsApi->CreateGroup");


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

            localVarRequestOptions.Data = createGroupRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/api/v4/groups", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Deletes a custom group Soft deletes a custom group.  ##### Permissions Must have &#x60;custom_group_delete&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <returns>StatusOK</returns>
        public StatusOK DeleteGroup(string groupId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = DeleteGroupWithHttpInfo(groupId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Deletes a custom group Soft deletes a custom group.  ##### Permissions Must have &#x60;custom_group_delete&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> DeleteGroupWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroup");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/groups/{group_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Deletes a custom group Soft deletes a custom group.  ##### Permissions Must have &#x60;custom_group_delete&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> DeleteGroupAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await DeleteGroupWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Deletes a custom group Soft deletes a custom group.  ##### Permissions Must have &#x60;custom_group_delete&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> DeleteGroupWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroup");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/groups/{group_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Removes members from a custom group Soft deletes a custom group members.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group to delete.</param>
        /// <param name="deleteGroupMembersRequest"></param>
        /// <returns>List&lt;GroupMember&gt;</returns>
        public List<GroupMember> DeleteGroupMembers(string groupId, DeleteGroupMembersRequest deleteGroupMembersRequest)
        {
            MattermostClient.Net.Client.ApiResponse<List<GroupMember>> localVarResponse = DeleteGroupMembersWithHttpInfo(groupId, deleteGroupMembersRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Removes members from a custom group Soft deletes a custom group members.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group to delete.</param>
        /// <param name="deleteGroupMembersRequest"></param>
        /// <returns>ApiResponse of List&lt;GroupMember&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<GroupMember>> DeleteGroupMembersWithHttpInfo(string groupId, DeleteGroupMembersRequest deleteGroupMembersRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupMembers");

            // verify the required parameter 'deleteGroupMembersRequest' is set
            if (deleteGroupMembersRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'deleteGroupMembersRequest' when calling GroupsApi->DeleteGroupMembers");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.Data = deleteGroupMembersRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<List<GroupMember>>("/api/v4/groups/{group_id}/members", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupMembers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Removes members from a custom group Soft deletes a custom group members.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group to delete.</param>
        /// <param name="deleteGroupMembersRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupMember&gt;</returns>
        public async System.Threading.Tasks.Task<List<GroupMember>> DeleteGroupMembersAsync(string groupId, DeleteGroupMembersRequest deleteGroupMembersRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<GroupMember>> localVarResponse = await DeleteGroupMembersWithHttpInfoAsync(groupId, deleteGroupMembersRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Removes members from a custom group Soft deletes a custom group members.  ##### Permissions Must have &#x60;custom_group_manage_members&#x60; permission for the given group.  __Minimum server version__: 6.3 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">The ID of the group to delete.</param>
        /// <param name="deleteGroupMembersRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupMember&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<GroupMember>>> DeleteGroupMembersWithHttpInfoAsync(string groupId, DeleteGroupMembersRequest deleteGroupMembersRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->DeleteGroupMembers");

            // verify the required parameter 'deleteGroupMembersRequest' is set
            if (deleteGroupMembersRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'deleteGroupMembersRequest' when calling GroupsApi->DeleteGroupMembers");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.Data = deleteGroupMembersRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<List<GroupMember>>("/api/v4/groups/{group_id}/members", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteGroupMembers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a group Get group from the provided group id string  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>Group</returns>
        public Group GetGroup(string groupId)
        {
            MattermostClient.Net.Client.ApiResponse<Group> localVarResponse = GetGroupWithHttpInfo(groupId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a group Get group from the provided group id string  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>ApiResponse of Group</returns>
        public MattermostClient.Net.Client.ApiResponse<Group> GetGroupWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroup");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<Group>("/api/v4/groups/{group_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a group Get group from the provided group id string  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Group</returns>
        public async System.Threading.Tasks.Task<Group> GetGroupAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Group> localVarResponse = await GetGroupWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a group Get group from the provided group id string  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Group)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Group>> GetGroupWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroup");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<Group>("/api/v4/groups/{group_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get group stats Retrieve the stats of a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.26 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>GetGroupStats200Response</returns>
        public GetGroupStats200Response GetGroupStats(string groupId)
        {
            MattermostClient.Net.Client.ApiResponse<GetGroupStats200Response> localVarResponse = GetGroupStatsWithHttpInfo(groupId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get group stats Retrieve the stats of a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.26 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>ApiResponse of GetGroupStats200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<GetGroupStats200Response> GetGroupStatsWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupStats");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<GetGroupStats200Response>("/api/v4/groups/{group_id}/stats", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupStats", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get group stats Retrieve the stats of a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.26 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GetGroupStats200Response</returns>
        public async System.Threading.Tasks.Task<GetGroupStats200Response> GetGroupStatsAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<GetGroupStats200Response> localVarResponse = await GetGroupStatsWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get group stats Retrieve the stats of a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.26 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GetGroupStats200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<GetGroupStats200Response>> GetGroupStatsWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupStats");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<GetGroupStats200Response>("/api/v4/groups/{group_id}/stats", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupStats", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get GroupSyncable from channel ID Get the GroupSyncable object with group_id and channel_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>GroupSyncableChannel</returns>
        public GroupSyncableChannel GetGroupSyncableForChannelId(string groupId, string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<GroupSyncableChannel> localVarResponse = GetGroupSyncableForChannelIdWithHttpInfo(groupId, channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get GroupSyncable from channel ID Get the GroupSyncable object with group_id and channel_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of GroupSyncableChannel</returns>
        public MattermostClient.Net.Client.ApiResponse<GroupSyncableChannel> GetGroupSyncableForChannelIdWithHttpInfo(string groupId, string channelId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupSyncableForChannelId");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling GroupsApi->GetGroupSyncableForChannelId");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<GroupSyncableChannel>("/api/v4/groups/{group_id}/channels/{channel_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupSyncableForChannelId", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get GroupSyncable from channel ID Get the GroupSyncable object with group_id and channel_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupSyncableChannel</returns>
        public async System.Threading.Tasks.Task<GroupSyncableChannel> GetGroupSyncableForChannelIdAsync(string groupId, string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<GroupSyncableChannel> localVarResponse = await GetGroupSyncableForChannelIdWithHttpInfoAsync(groupId, channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get GroupSyncable from channel ID Get the GroupSyncable object with group_id and channel_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupSyncableChannel)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<GroupSyncableChannel>> GetGroupSyncableForChannelIdWithHttpInfoAsync(string groupId, string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupSyncableForChannelId");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling GroupsApi->GetGroupSyncableForChannelId");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<GroupSyncableChannel>("/api/v4/groups/{group_id}/channels/{channel_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupSyncableForChannelId", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get GroupSyncable from Team ID Get the GroupSyncable object with group_id and team_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>GroupSyncableTeam</returns>
        public GroupSyncableTeam GetGroupSyncableForTeamId(string groupId, string teamId)
        {
            MattermostClient.Net.Client.ApiResponse<GroupSyncableTeam> localVarResponse = GetGroupSyncableForTeamIdWithHttpInfo(groupId, teamId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get GroupSyncable from Team ID Get the GroupSyncable object with group_id and team_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of GroupSyncableTeam</returns>
        public MattermostClient.Net.Client.ApiResponse<GroupSyncableTeam> GetGroupSyncableForTeamIdWithHttpInfo(string groupId, string teamId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupSyncableForTeamId");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling GroupsApi->GetGroupSyncableForTeamId");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<GroupSyncableTeam>("/api/v4/groups/{group_id}/teams/{team_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupSyncableForTeamId", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get GroupSyncable from Team ID Get the GroupSyncable object with group_id and team_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupSyncableTeam</returns>
        public async System.Threading.Tasks.Task<GroupSyncableTeam> GetGroupSyncableForTeamIdAsync(string groupId, string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<GroupSyncableTeam> localVarResponse = await GetGroupSyncableForTeamIdWithHttpInfoAsync(groupId, teamId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get GroupSyncable from Team ID Get the GroupSyncable object with group_id and team_id from params ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupSyncableTeam)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<GroupSyncableTeam>> GetGroupSyncableForTeamIdWithHttpInfoAsync(string groupId, string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupSyncableForTeamId");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling GroupsApi->GetGroupSyncableForTeamId");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<GroupSyncableTeam>("/api/v4/groups/{group_id}/teams/{team_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupSyncableForTeamId", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get group channels Retrieve the list of channels associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>List&lt;GroupSyncableChannels&gt;</returns>
        public List<GroupSyncableChannels> GetGroupSyncablesChannels(string groupId)
        {
            MattermostClient.Net.Client.ApiResponse<List<GroupSyncableChannels>> localVarResponse = GetGroupSyncablesChannelsWithHttpInfo(groupId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get group channels Retrieve the list of channels associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>ApiResponse of List&lt;GroupSyncableChannels&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<GroupSyncableChannels>> GetGroupSyncablesChannelsWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupSyncablesChannels");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<GroupSyncableChannels>>("/api/v4/groups/{group_id}/channels", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupSyncablesChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get group channels Retrieve the list of channels associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupSyncableChannels&gt;</returns>
        public async System.Threading.Tasks.Task<List<GroupSyncableChannels>> GetGroupSyncablesChannelsAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<GroupSyncableChannels>> localVarResponse = await GetGroupSyncablesChannelsWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get group channels Retrieve the list of channels associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupSyncableChannels&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<GroupSyncableChannels>>> GetGroupSyncablesChannelsWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupSyncablesChannels");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<GroupSyncableChannels>>("/api/v4/groups/{group_id}/channels", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupSyncablesChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get group teams Retrieve the list of teams associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>List&lt;GroupSyncableTeams&gt;</returns>
        public List<GroupSyncableTeams> GetGroupSyncablesTeams(string groupId)
        {
            MattermostClient.Net.Client.ApiResponse<List<GroupSyncableTeams>> localVarResponse = GetGroupSyncablesTeamsWithHttpInfo(groupId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get group teams Retrieve the list of teams associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>ApiResponse of List&lt;GroupSyncableTeams&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<GroupSyncableTeams>> GetGroupSyncablesTeamsWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupSyncablesTeams");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<GroupSyncableTeams>>("/api/v4/groups/{group_id}/teams", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupSyncablesTeams", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get group teams Retrieve the list of teams associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;GroupSyncableTeams&gt;</returns>
        public async System.Threading.Tasks.Task<List<GroupSyncableTeams>> GetGroupSyncablesTeamsAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<GroupSyncableTeams>> localVarResponse = await GetGroupSyncablesTeamsWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get group teams Retrieve the list of teams associated to the group ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;GroupSyncableTeams&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<GroupSyncableTeams>>> GetGroupSyncablesTeamsWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupSyncablesTeams");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<GroupSyncableTeams>>("/api/v4/groups/{group_id}/teams", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupSyncablesTeams", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get group users Retrieve the list of users associated with a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <returns>GetGroupUsers200Response</returns>
        public GetGroupUsers200Response GetGroupUsers(string groupId, int? page = default, int? perPage = default)
        {
            MattermostClient.Net.Client.ApiResponse<GetGroupUsers200Response> localVarResponse = GetGroupUsersWithHttpInfo(groupId, page, perPage);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get group users Retrieve the list of users associated with a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <returns>ApiResponse of GetGroupUsers200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<GetGroupUsers200Response> GetGroupUsersWithHttpInfo(string groupId, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupUsers");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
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
            var localVarResponse = this.Client.Get<GetGroupUsers200Response>("/api/v4/groups/{group_id}/members", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupUsers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get group users Retrieve the list of users associated with a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GetGroupUsers200Response</returns>
        public async System.Threading.Tasks.Task<GetGroupUsers200Response> GetGroupUsersAsync(string groupId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<GetGroupUsers200Response> localVarResponse = await GetGroupUsersWithHttpInfoAsync(groupId, page, perPage, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get group users Retrieve the list of users associated with a given group.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GetGroupUsers200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<GetGroupUsers200Response>> GetGroupUsersWithHttpInfoAsync(string groupId, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->GetGroupUsers");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<GetGroupUsers200Response>("/api/v4/groups/{group_id}/members", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupUsers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get groups Retrieve a list of all groups not associated to a particular channel or team.  If you use &#x60;not_associated_to_team&#x60;, you must be a team admin for that particular team (permission to manage that team).  If you use &#x60;not_associated_to_channel&#x60;, you must be a channel admin for that particular channel (permission to manage that channel).  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="q">String to pattern match the &#x60;name&#x60; and &#x60;display_name&#x60; field. Will return all groups whose &#x60;name&#x60; and &#x60;display_name&#x60; field match any of the text. (optional)</param>
        /// <param name="includeMemberCount">Boolean which adds the &#x60;member_count&#x60; attribute to each group JSON object (optional)</param>
        /// <param name="notAssociatedToTeam">Team GUID which is used to return all the groups not associated to this team (optional)</param>
        /// <param name="notAssociatedToChannel">Group GUID which is used to return all the groups not associated to this channel (optional)</param>
        /// <param name="since">Only return groups that have been modified since the given Unix timestamp (in milliseconds). All modified groups, including deleted and created groups, will be returned. __Minimum server version__: 5.24  (optional)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <returns>List&lt;Group&gt;</returns>
        public List<Group> GetGroups(int? page = default, int? perPage = default, string? q = default, bool? includeMemberCount = default, string? notAssociatedToTeam = default, string? notAssociatedToChannel = default, int? since = default, bool? filterAllowReference = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Group>> localVarResponse = GetGroupsWithHttpInfo(page, perPage, q, includeMemberCount, notAssociatedToTeam, notAssociatedToChannel, since, filterAllowReference);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get groups Retrieve a list of all groups not associated to a particular channel or team.  If you use &#x60;not_associated_to_team&#x60;, you must be a team admin for that particular team (permission to manage that team).  If you use &#x60;not_associated_to_channel&#x60;, you must be a channel admin for that particular channel (permission to manage that channel).  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="q">String to pattern match the &#x60;name&#x60; and &#x60;display_name&#x60; field. Will return all groups whose &#x60;name&#x60; and &#x60;display_name&#x60; field match any of the text. (optional)</param>
        /// <param name="includeMemberCount">Boolean which adds the &#x60;member_count&#x60; attribute to each group JSON object (optional)</param>
        /// <param name="notAssociatedToTeam">Team GUID which is used to return all the groups not associated to this team (optional)</param>
        /// <param name="notAssociatedToChannel">Group GUID which is used to return all the groups not associated to this channel (optional)</param>
        /// <param name="since">Only return groups that have been modified since the given Unix timestamp (in milliseconds). All modified groups, including deleted and created groups, will be returned. __Minimum server version__: 5.24  (optional)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Group>> GetGroupsWithHttpInfo(int? page = default, int? perPage = default, string? q = default, bool? includeMemberCount = default, string? notAssociatedToTeam = default, string? notAssociatedToChannel = default, int? since = default, bool? filterAllowReference = default)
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
            if (q != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "q", q));
            }
            if (includeMemberCount != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_member_count", includeMemberCount));
            }
            if (notAssociatedToTeam != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "not_associated_to_team", notAssociatedToTeam));
            }
            if (notAssociatedToChannel != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "not_associated_to_channel", notAssociatedToChannel));
            }
            if (since != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "since", since));
            }
            if (filterAllowReference != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filter_allow_reference", filterAllowReference));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<Group>>("/api/v4/groups", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroups", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get groups Retrieve a list of all groups not associated to a particular channel or team.  If you use &#x60;not_associated_to_team&#x60;, you must be a team admin for that particular team (permission to manage that team).  If you use &#x60;not_associated_to_channel&#x60;, you must be a channel admin for that particular channel (permission to manage that channel).  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="q">String to pattern match the &#x60;name&#x60; and &#x60;display_name&#x60; field. Will return all groups whose &#x60;name&#x60; and &#x60;display_name&#x60; field match any of the text. (optional)</param>
        /// <param name="includeMemberCount">Boolean which adds the &#x60;member_count&#x60; attribute to each group JSON object (optional)</param>
        /// <param name="notAssociatedToTeam">Team GUID which is used to return all the groups not associated to this team (optional)</param>
        /// <param name="notAssociatedToChannel">Group GUID which is used to return all the groups not associated to this channel (optional)</param>
        /// <param name="since">Only return groups that have been modified since the given Unix timestamp (in milliseconds). All modified groups, including deleted and created groups, will be returned. __Minimum server version__: 5.24  (optional)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        public async System.Threading.Tasks.Task<List<Group>> GetGroupsAsync(int? page = default, int? perPage = default, string? q = default, bool? includeMemberCount = default, string? notAssociatedToTeam = default, string? notAssociatedToChannel = default, int? since = default, bool? filterAllowReference = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Group>> localVarResponse = await GetGroupsWithHttpInfoAsync(page, perPage, q, includeMemberCount, notAssociatedToTeam, notAssociatedToChannel, since, filterAllowReference, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get groups Retrieve a list of all groups not associated to a particular channel or team.  If you use &#x60;not_associated_to_team&#x60;, you must be a team admin for that particular team (permission to manage that team).  If you use &#x60;not_associated_to_channel&#x60;, you must be a channel admin for that particular channel (permission to manage that channel).  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="q">String to pattern match the &#x60;name&#x60; and &#x60;display_name&#x60; field. Will return all groups whose &#x60;name&#x60; and &#x60;display_name&#x60; field match any of the text. (optional)</param>
        /// <param name="includeMemberCount">Boolean which adds the &#x60;member_count&#x60; attribute to each group JSON object (optional)</param>
        /// <param name="notAssociatedToTeam">Team GUID which is used to return all the groups not associated to this team (optional)</param>
        /// <param name="notAssociatedToChannel">Group GUID which is used to return all the groups not associated to this channel (optional)</param>
        /// <param name="since">Only return groups that have been modified since the given Unix timestamp (in milliseconds). All modified groups, including deleted and created groups, will be returned. __Minimum server version__: 5.24  (optional)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Group>>> GetGroupsWithHttpInfoAsync(int? page = default, int? perPage = default, string? q = default, bool? includeMemberCount = default, string? notAssociatedToTeam = default, string? notAssociatedToChannel = default, int? since = default, bool? filterAllowReference = default, System.Threading.CancellationToken cancellationToken = default)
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
            if (q != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "q", q));
            }
            if (includeMemberCount != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_member_count", includeMemberCount));
            }
            if (notAssociatedToTeam != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "not_associated_to_team", notAssociatedToTeam));
            }
            if (notAssociatedToChannel != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "not_associated_to_channel", notAssociatedToChannel));
            }
            if (since != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "since", since));
            }
            if (filterAllowReference != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filter_allow_reference", filterAllowReference));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Group>>("/api/v4/groups", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroups", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get team groups by channels Retrieve the set of groups associated with the channels in the given team grouped by channel.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="paginate">Boolean to determine whether the pagination should be applied or not (optional, default to false)</param>
        /// <returns>List&lt;Dictionary&lt;string, List&lt;GroupWithSchemeAdmin&gt;&gt;&gt;</returns>
        public List<Dictionary<string, List<GroupWithSchemeAdmin>>> GetGroupsAssociatedToChannelsByTeam(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? paginate = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Dictionary<string, List<GroupWithSchemeAdmin>>>> localVarResponse = GetGroupsAssociatedToChannelsByTeamWithHttpInfo(teamId, page, perPage, filterAllowReference, paginate);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get team groups by channels Retrieve the set of groups associated with the channels in the given team grouped by channel.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="paginate">Boolean to determine whether the pagination should be applied or not (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;Dictionary&lt;string, List&lt;GroupWithSchemeAdmin&gt;&gt;&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Dictionary<string, List<GroupWithSchemeAdmin>>>> GetGroupsAssociatedToChannelsByTeamWithHttpInfo(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? paginate = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling GroupsApi->GetGroupsAssociatedToChannelsByTeam");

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
            if (filterAllowReference != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filter_allow_reference", filterAllowReference));
            }
            if (paginate != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "paginate", paginate));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<Dictionary<string, List<GroupWithSchemeAdmin>>>>("/api/v4/teams/{team_id}/groups_by_channels", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupsAssociatedToChannelsByTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get team groups by channels Retrieve the set of groups associated with the channels in the given team grouped by channel.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="paginate">Boolean to determine whether the pagination should be applied or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Dictionary&lt;string, List&lt;GroupWithSchemeAdmin&gt;&gt;&gt;</returns>
        public async System.Threading.Tasks.Task<List<Dictionary<string, List<GroupWithSchemeAdmin>>>> GetGroupsAssociatedToChannelsByTeamAsync(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? paginate = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Dictionary<string, List<GroupWithSchemeAdmin>>>> localVarResponse = await GetGroupsAssociatedToChannelsByTeamWithHttpInfoAsync(teamId, page, perPage, filterAllowReference, paginate, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get team groups by channels Retrieve the set of groups associated with the channels in the given team grouped by channel.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="paginate">Boolean to determine whether the pagination should be applied or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Dictionary&lt;string, List&lt;GroupWithSchemeAdmin&gt;&gt;&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Dictionary<string, List<GroupWithSchemeAdmin>>>>> GetGroupsAssociatedToChannelsByTeamWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? paginate = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling GroupsApi->GetGroupsAssociatedToChannelsByTeam");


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
            if (filterAllowReference != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filter_allow_reference", filterAllowReference));
            }
            if (paginate != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "paginate", paginate));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Dictionary<string, List<GroupWithSchemeAdmin>>>>("/api/v4/teams/{team_id}/groups_by_channels", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupsAssociatedToChannelsByTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channel groups Retrieve the list of groups associated with a given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <returns>List&lt;Group&gt;</returns>
        public List<Group> GetGroupsByChannel(string channelId, int? page = default, int? perPage = default, bool? filterAllowReference = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Group>> localVarResponse = GetGroupsByChannelWithHttpInfo(channelId, page, perPage, filterAllowReference);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channel groups Retrieve the list of groups associated with a given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Group>> GetGroupsByChannelWithHttpInfo(string channelId, int? page = default, int? perPage = default, bool? filterAllowReference = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling GroupsApi->GetGroupsByChannel");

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
            if (filterAllowReference != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filter_allow_reference", filterAllowReference));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<Group>>("/api/v4/channels/{channel_id}/groups", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupsByChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get channel groups Retrieve the list of groups associated with a given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        public async System.Threading.Tasks.Task<List<Group>> GetGroupsByChannelAsync(string channelId, int? page = default, int? perPage = default, bool? filterAllowReference = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Group>> localVarResponse = await GetGroupsByChannelWithHttpInfoAsync(channelId, page, perPage, filterAllowReference, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get channel groups Retrieve the list of groups associated with a given channel.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Group>>> GetGroupsByChannelWithHttpInfoAsync(string channelId, int? page = default, int? perPage = default, bool? filterAllowReference = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling GroupsApi->GetGroupsByChannel");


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
            if (filterAllowReference != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filter_allow_reference", filterAllowReference));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Group>>("/api/v4/channels/{channel_id}/groups", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupsByChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get groups by name Get a list of groups based on a provided list of names.  ##### Permissions Requires an active session but no other permissions.  __Minimum server version__: 11.0 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of group names</param>
        /// <returns>List&lt;Group&gt;</returns>
        public List<Group> GetGroupsByNames(List<string> requestBody)
        {
            MattermostClient.Net.Client.ApiResponse<List<Group>> localVarResponse = GetGroupsByNamesWithHttpInfo(requestBody);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get groups by name Get a list of groups based on a provided list of names.  ##### Permissions Requires an active session but no other permissions.  __Minimum server version__: 11.0 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of group names</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Group>> GetGroupsByNamesWithHttpInfo(List<string> requestBody)
        {
            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling GroupsApi->GetGroupsByNames");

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
            var localVarResponse = this.Client.Post<List<Group>>("/api/v4/groups/names", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupsByNames", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get groups by name Get a list of groups based on a provided list of names.  ##### Permissions Requires an active session but no other permissions.  __Minimum server version__: 11.0 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of group names</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        public async System.Threading.Tasks.Task<List<Group>> GetGroupsByNamesAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Group>> localVarResponse = await GetGroupsByNamesWithHttpInfoAsync(requestBody, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get groups by name Get a list of groups based on a provided list of names.  ##### Permissions Requires an active session but no other permissions.  __Minimum server version__: 11.0 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestBody">List of group names</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Group>>> GetGroupsByNamesWithHttpInfoAsync(List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling GroupsApi->GetGroupsByNames");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Group>>("/api/v4/groups/names", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupsByNames", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get team groups Retrieve the list of groups associated with a given team.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="includeMemberCount">Boolean which adds a &#x60;member_count&#x60; field to each group object. (optional, default to false)</param>
        /// <param name="includeTimezones">Boolean which adds timezone information for group members. (optional, default to false)</param>
        /// <param name="includeTotalCount">Boolean which adds total count of groups in the response. (optional, default to false)</param>
        /// <param name="includeArchived">Boolean which includes archived groups in the response. (optional, default to false)</param>
        /// <param name="filterArchived">Boolean which filters out archived groups from the response. (optional, default to false)</param>
        /// <param name="filterParentTeamPermitted">Boolean which filters groups based on parent team permissions. (optional, default to false)</param>
        /// <param name="filterHasMember">User ID to filter groups that have this member. (optional)</param>
        /// <param name="includeMemberIds">Boolean which adds member IDs to the group objects. (optional, default to false)</param>
        /// <param name="onlySyncableSources">Boolean which includes groups from syncable sources. (optional, default to false)</param>
        /// <returns>List&lt;Group&gt;</returns>
        public List<Group> GetGroupsByTeam(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? includeMemberCount = default, bool? includeTimezones = default, bool? includeTotalCount = default, bool? includeArchived = default, bool? filterArchived = default, bool? filterParentTeamPermitted = default, string? filterHasMember = default, bool? includeMemberIds = default, bool? onlySyncableSources = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Group>> localVarResponse = GetGroupsByTeamWithHttpInfo(teamId, page, perPage, filterAllowReference, includeMemberCount, includeTimezones, includeTotalCount, includeArchived, filterArchived, filterParentTeamPermitted, filterHasMember, includeMemberIds, onlySyncableSources);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get team groups Retrieve the list of groups associated with a given team.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="includeMemberCount">Boolean which adds a &#x60;member_count&#x60; field to each group object. (optional, default to false)</param>
        /// <param name="includeTimezones">Boolean which adds timezone information for group members. (optional, default to false)</param>
        /// <param name="includeTotalCount">Boolean which adds total count of groups in the response. (optional, default to false)</param>
        /// <param name="includeArchived">Boolean which includes archived groups in the response. (optional, default to false)</param>
        /// <param name="filterArchived">Boolean which filters out archived groups from the response. (optional, default to false)</param>
        /// <param name="filterParentTeamPermitted">Boolean which filters groups based on parent team permissions. (optional, default to false)</param>
        /// <param name="filterHasMember">User ID to filter groups that have this member. (optional)</param>
        /// <param name="includeMemberIds">Boolean which adds member IDs to the group objects. (optional, default to false)</param>
        /// <param name="onlySyncableSources">Boolean which includes groups from syncable sources. (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Group>> GetGroupsByTeamWithHttpInfo(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? includeMemberCount = default, bool? includeTimezones = default, bool? includeTotalCount = default, bool? includeArchived = default, bool? filterArchived = default, bool? filterParentTeamPermitted = default, string? filterHasMember = default, bool? includeMemberIds = default, bool? onlySyncableSources = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling GroupsApi->GetGroupsByTeam");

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
            if (filterAllowReference != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filter_allow_reference", filterAllowReference));
            }
            if (includeMemberCount != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_member_count", includeMemberCount));
            }
            if (includeTimezones != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_timezones", includeTimezones));
            }
            if (includeTotalCount != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_total_count", includeTotalCount));
            }
            if (includeArchived != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_archived", includeArchived));
            }
            if (filterArchived != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filter_archived", filterArchived));
            }
            if (filterParentTeamPermitted != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filter_parent_team_permitted", filterParentTeamPermitted));
            }
            if (filterHasMember != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filter_has_member", filterHasMember));
            }
            if (includeMemberIds != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_member_ids", includeMemberIds));
            }
            if (onlySyncableSources != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "only_syncable_sources", onlySyncableSources));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<Group>>("/api/v4/teams/{team_id}/groups", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupsByTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get team groups Retrieve the list of groups associated with a given team.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="includeMemberCount">Boolean which adds a &#x60;member_count&#x60; field to each group object. (optional, default to false)</param>
        /// <param name="includeTimezones">Boolean which adds timezone information for group members. (optional, default to false)</param>
        /// <param name="includeTotalCount">Boolean which adds total count of groups in the response. (optional, default to false)</param>
        /// <param name="includeArchived">Boolean which includes archived groups in the response. (optional, default to false)</param>
        /// <param name="filterArchived">Boolean which filters out archived groups from the response. (optional, default to false)</param>
        /// <param name="filterParentTeamPermitted">Boolean which filters groups based on parent team permissions. (optional, default to false)</param>
        /// <param name="filterHasMember">User ID to filter groups that have this member. (optional)</param>
        /// <param name="includeMemberIds">Boolean which adds member IDs to the group objects. (optional, default to false)</param>
        /// <param name="onlySyncableSources">Boolean which includes groups from syncable sources. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        public async System.Threading.Tasks.Task<List<Group>> GetGroupsByTeamAsync(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? includeMemberCount = default, bool? includeTimezones = default, bool? includeTotalCount = default, bool? includeArchived = default, bool? filterArchived = default, bool? filterParentTeamPermitted = default, string? filterHasMember = default, bool? includeMemberIds = default, bool? onlySyncableSources = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Group>> localVarResponse = await GetGroupsByTeamWithHttpInfoAsync(teamId, page, perPage, filterAllowReference, includeMemberCount, includeTimezones, includeTotalCount, includeArchived, filterArchived, filterParentTeamPermitted, filterHasMember, includeMemberIds, onlySyncableSources, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get team groups Retrieve the list of groups associated with a given team.  ##### Permissions Must have the &#x60;list_team_channels&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of groups per page. (optional, default to 60)</param>
        /// <param name="filterAllowReference">Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. (optional, default to false)</param>
        /// <param name="includeMemberCount">Boolean which adds a &#x60;member_count&#x60; field to each group object. (optional, default to false)</param>
        /// <param name="includeTimezones">Boolean which adds timezone information for group members. (optional, default to false)</param>
        /// <param name="includeTotalCount">Boolean which adds total count of groups in the response. (optional, default to false)</param>
        /// <param name="includeArchived">Boolean which includes archived groups in the response. (optional, default to false)</param>
        /// <param name="filterArchived">Boolean which filters out archived groups from the response. (optional, default to false)</param>
        /// <param name="filterParentTeamPermitted">Boolean which filters groups based on parent team permissions. (optional, default to false)</param>
        /// <param name="filterHasMember">User ID to filter groups that have this member. (optional)</param>
        /// <param name="includeMemberIds">Boolean which adds member IDs to the group objects. (optional, default to false)</param>
        /// <param name="onlySyncableSources">Boolean which includes groups from syncable sources. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Group>>> GetGroupsByTeamWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, bool? filterAllowReference = default, bool? includeMemberCount = default, bool? includeTimezones = default, bool? includeTotalCount = default, bool? includeArchived = default, bool? filterArchived = default, bool? filterParentTeamPermitted = default, string? filterHasMember = default, bool? includeMemberIds = default, bool? onlySyncableSources = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling GroupsApi->GetGroupsByTeam");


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
            if (filterAllowReference != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filter_allow_reference", filterAllowReference));
            }
            if (includeMemberCount != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_member_count", includeMemberCount));
            }
            if (includeTimezones != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_timezones", includeTimezones));
            }
            if (includeTotalCount != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_total_count", includeTotalCount));
            }
            if (includeArchived != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_archived", includeArchived));
            }
            if (filterArchived != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filter_archived", filterArchived));
            }
            if (filterParentTeamPermitted != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filter_parent_team_permitted", filterParentTeamPermitted));
            }
            if (filterHasMember != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "filter_has_member", filterHasMember));
            }
            if (includeMemberIds != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_member_ids", includeMemberIds));
            }
            if (onlySyncableSources != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "only_syncable_sources", onlySyncableSources));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Group>>("/api/v4/teams/{team_id}/groups", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupsByTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get groups for a userId Retrieve the list of groups associated to the user  __Minimum server version__: 5.24 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>List&lt;Group&gt;</returns>
        public List<Group> GetGroupsByUserId(string userId)
        {
            MattermostClient.Net.Client.ApiResponse<List<Group>> localVarResponse = GetGroupsByUserIdWithHttpInfo(userId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get groups for a userId Retrieve the list of groups associated to the user  __Minimum server version__: 5.24 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of List&lt;Group&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Group>> GetGroupsByUserIdWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->GetGroupsByUserId");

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
            var localVarResponse = this.Client.Get<List<Group>>("/api/v4/users/{user_id}/groups", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupsByUserId", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get groups for a userId Retrieve the list of groups associated to the user  __Minimum server version__: 5.24 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Group&gt;</returns>
        public async System.Threading.Tasks.Task<List<Group>> GetGroupsByUserIdAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Group>> localVarResponse = await GetGroupsByUserIdWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get groups for a userId Retrieve the list of groups associated to the user  __Minimum server version__: 5.24 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Group&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Group>>> GetGroupsByUserIdWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling GroupsApi->GetGroupsByUserId");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Group>>("/api/v4/users/{user_id}/groups", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetGroupsByUserId", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Link a channel to a group Link a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>GroupSyncableChannel</returns>
        public GroupSyncableChannel LinkGroupSyncableForChannel(string groupId, string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<GroupSyncableChannel> localVarResponse = LinkGroupSyncableForChannelWithHttpInfo(groupId, channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Link a channel to a group Link a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of GroupSyncableChannel</returns>
        public MattermostClient.Net.Client.ApiResponse<GroupSyncableChannel> LinkGroupSyncableForChannelWithHttpInfo(string groupId, string channelId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->LinkGroupSyncableForChannel");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling GroupsApi->LinkGroupSyncableForChannel");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<GroupSyncableChannel>("/api/v4/groups/{group_id}/channels/{channel_id}/link", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("LinkGroupSyncableForChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Link a channel to a group Link a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupSyncableChannel</returns>
        public async System.Threading.Tasks.Task<GroupSyncableChannel> LinkGroupSyncableForChannelAsync(string groupId, string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<GroupSyncableChannel> localVarResponse = await LinkGroupSyncableForChannelWithHttpInfoAsync(groupId, channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Link a channel to a group Link a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupSyncableChannel)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<GroupSyncableChannel>> LinkGroupSyncableForChannelWithHttpInfoAsync(string groupId, string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->LinkGroupSyncableForChannel");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling GroupsApi->LinkGroupSyncableForChannel");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<GroupSyncableChannel>("/api/v4/groups/{group_id}/channels/{channel_id}/link", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("LinkGroupSyncableForChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Link a team to a group Link a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>GroupSyncableTeam</returns>
        public GroupSyncableTeam LinkGroupSyncableForTeam(string groupId, string teamId)
        {
            MattermostClient.Net.Client.ApiResponse<GroupSyncableTeam> localVarResponse = LinkGroupSyncableForTeamWithHttpInfo(groupId, teamId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Link a team to a group Link a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of GroupSyncableTeam</returns>
        public MattermostClient.Net.Client.ApiResponse<GroupSyncableTeam> LinkGroupSyncableForTeamWithHttpInfo(string groupId, string teamId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->LinkGroupSyncableForTeam");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling GroupsApi->LinkGroupSyncableForTeam");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<GroupSyncableTeam>("/api/v4/groups/{group_id}/teams/{team_id}/link", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("LinkGroupSyncableForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Link a team to a group Link a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupSyncableTeam</returns>
        public async System.Threading.Tasks.Task<GroupSyncableTeam> LinkGroupSyncableForTeamAsync(string groupId, string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<GroupSyncableTeam> localVarResponse = await LinkGroupSyncableForTeamWithHttpInfoAsync(groupId, teamId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Link a team to a group Link a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupSyncableTeam)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<GroupSyncableTeam>> LinkGroupSyncableForTeamWithHttpInfoAsync(string groupId, string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->LinkGroupSyncableForTeam");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling GroupsApi->LinkGroupSyncableForTeam");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<GroupSyncableTeam>("/api/v4/groups/{group_id}/teams/{team_id}/link", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("LinkGroupSyncableForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a group Partially update a group by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="patchGroupRequest">Group object that is to be updated</param>
        /// <returns>Group</returns>
        public Group PatchGroup(string groupId, PatchGroupRequest patchGroupRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Group> localVarResponse = PatchGroupWithHttpInfo(groupId, patchGroupRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a group Partially update a group by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="patchGroupRequest">Group object that is to be updated</param>
        /// <returns>ApiResponse of Group</returns>
        public MattermostClient.Net.Client.ApiResponse<Group> PatchGroupWithHttpInfo(string groupId, PatchGroupRequest patchGroupRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->PatchGroup");

            // verify the required parameter 'patchGroupRequest' is set
            if (patchGroupRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchGroupRequest' when calling GroupsApi->PatchGroup");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.Data = patchGroupRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Group>("/api/v4/groups/{group_id}/patch", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a group Partially update a group by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="patchGroupRequest">Group object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Group</returns>
        public async System.Threading.Tasks.Task<Group> PatchGroupAsync(string groupId, PatchGroupRequest patchGroupRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Group> localVarResponse = await PatchGroupWithHttpInfoAsync(groupId, patchGroupRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a group Partially update a group by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="patchGroupRequest">Group object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Group)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Group>> PatchGroupWithHttpInfoAsync(string groupId, PatchGroupRequest patchGroupRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->PatchGroup");

            // verify the required parameter 'patchGroupRequest' is set
            if (patchGroupRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchGroupRequest' when calling GroupsApi->PatchGroup");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.Data = patchGroupRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Group>("/api/v4/groups/{group_id}/patch", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a GroupSyncable associated to Channel Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <returns>GroupSyncableChannel</returns>
        public GroupSyncableChannel PatchGroupSyncableForChannel(string groupId, string channelId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest)
        {
            MattermostClient.Net.Client.ApiResponse<GroupSyncableChannel> localVarResponse = PatchGroupSyncableForChannelWithHttpInfo(groupId, channelId, patchGroupSyncableForTeamRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a GroupSyncable associated to Channel Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <returns>ApiResponse of GroupSyncableChannel</returns>
        public MattermostClient.Net.Client.ApiResponse<GroupSyncableChannel> PatchGroupSyncableForChannelWithHttpInfo(string groupId, string channelId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->PatchGroupSyncableForChannel");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling GroupsApi->PatchGroupSyncableForChannel");

            // verify the required parameter 'patchGroupSyncableForTeamRequest' is set
            if (patchGroupSyncableForTeamRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchGroupSyncableForTeamRequest' when calling GroupsApi->PatchGroupSyncableForChannel");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = patchGroupSyncableForTeamRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<GroupSyncableChannel>("/api/v4/groups/{group_id}/channels/{channel_id}/patch", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchGroupSyncableForChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a GroupSyncable associated to Channel Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupSyncableChannel</returns>
        public async System.Threading.Tasks.Task<GroupSyncableChannel> PatchGroupSyncableForChannelAsync(string groupId, string channelId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<GroupSyncableChannel> localVarResponse = await PatchGroupSyncableForChannelWithHttpInfoAsync(groupId, channelId, patchGroupSyncableForTeamRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a GroupSyncable associated to Channel Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupSyncableChannel)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<GroupSyncableChannel>> PatchGroupSyncableForChannelWithHttpInfoAsync(string groupId, string channelId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->PatchGroupSyncableForChannel");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling GroupsApi->PatchGroupSyncableForChannel");

            // verify the required parameter 'patchGroupSyncableForTeamRequest' is set
            if (patchGroupSyncableForTeamRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchGroupSyncableForTeamRequest' when calling GroupsApi->PatchGroupSyncableForChannel");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter
            localVarRequestOptions.Data = patchGroupSyncableForTeamRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<GroupSyncableChannel>("/api/v4/groups/{group_id}/channels/{channel_id}/patch", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchGroupSyncableForChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a GroupSyncable associated to Team Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <returns>GroupSyncableTeam</returns>
        public GroupSyncableTeam PatchGroupSyncableForTeam(string groupId, string teamId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest)
        {
            MattermostClient.Net.Client.ApiResponse<GroupSyncableTeam> localVarResponse = PatchGroupSyncableForTeamWithHttpInfo(groupId, teamId, patchGroupSyncableForTeamRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a GroupSyncable associated to Team Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <returns>ApiResponse of GroupSyncableTeam</returns>
        public MattermostClient.Net.Client.ApiResponse<GroupSyncableTeam> PatchGroupSyncableForTeamWithHttpInfo(string groupId, string teamId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->PatchGroupSyncableForTeam");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling GroupsApi->PatchGroupSyncableForTeam");

            // verify the required parameter 'patchGroupSyncableForTeamRequest' is set
            if (patchGroupSyncableForTeamRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchGroupSyncableForTeamRequest' when calling GroupsApi->PatchGroupSyncableForTeam");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.Data = patchGroupSyncableForTeamRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<GroupSyncableTeam>("/api/v4/groups/{group_id}/teams/{team_id}/patch", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchGroupSyncableForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a GroupSyncable associated to Team Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GroupSyncableTeam</returns>
        public async System.Threading.Tasks.Task<GroupSyncableTeam> PatchGroupSyncableForTeamAsync(string groupId, string teamId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<GroupSyncableTeam> localVarResponse = await PatchGroupSyncableForTeamWithHttpInfoAsync(groupId, teamId, patchGroupSyncableForTeamRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a GroupSyncable associated to Team Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchGroupSyncableForTeamRequest">GroupSyncable object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GroupSyncableTeam)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<GroupSyncableTeam>> PatchGroupSyncableForTeamWithHttpInfoAsync(string groupId, string teamId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->PatchGroupSyncableForTeam");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling GroupsApi->PatchGroupSyncableForTeam");

            // verify the required parameter 'patchGroupSyncableForTeamRequest' is set
            if (patchGroupSyncableForTeamRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchGroupSyncableForTeamRequest' when calling GroupsApi->PatchGroupSyncableForTeam");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter
            localVarRequestOptions.Data = patchGroupSyncableForTeamRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<GroupSyncableTeam>("/api/v4/groups/{group_id}/teams/{team_id}/patch", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchGroupSyncableForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restore a previously deleted group. Restores a previously deleted custom group, allowing it to be used normally. May not be used with LDAP groups. ##### Permissions Must have &#x60;restore_custom_group&#x60; permission for the given group. __Minimum server version__: 7.7 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK RestoreGroup(string groupId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = RestoreGroupWithHttpInfo(groupId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Restore a previously deleted group. Restores a previously deleted custom group, allowing it to be used normally. May not be used with LDAP groups. ##### Permissions Must have &#x60;restore_custom_group&#x60; permission for the given group. __Minimum server version__: 7.7 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> RestoreGroupWithHttpInfo(string groupId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->RestoreGroup");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/groups/{group_id}/restore", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestoreGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restore a previously deleted group. Restores a previously deleted custom group, allowing it to be used normally. May not be used with LDAP groups. ##### Permissions Must have &#x60;restore_custom_group&#x60; permission for the given group. __Minimum server version__: 7.7 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> RestoreGroupAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await RestoreGroupWithHttpInfoAsync(groupId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Restore a previously deleted group. Restores a previously deleted custom group, allowing it to be used normally. May not be used with LDAP groups. ##### Permissions Must have &#x60;restore_custom_group&#x60; permission for the given group. __Minimum server version__: 7.7 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> RestoreGroupWithHttpInfoAsync(string groupId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->RestoreGroup");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/groups/{group_id}/restore", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestoreGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a link from a channel to a group Delete a link from a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK UnlinkGroupSyncableForChannel(string groupId, string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = UnlinkGroupSyncableForChannelWithHttpInfo(groupId, channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a link from a channel to a group Delete a link from a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> UnlinkGroupSyncableForChannelWithHttpInfo(string groupId, string channelId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UnlinkGroupSyncableForChannel");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling GroupsApi->UnlinkGroupSyncableForChannel");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/groups/{group_id}/channels/{channel_id}/link", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnlinkGroupSyncableForChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a link from a channel to a group Delete a link from a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> UnlinkGroupSyncableForChannelAsync(string groupId, string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await UnlinkGroupSyncableForChannelWithHttpInfoAsync(groupId, channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a link from a channel to a group Delete a link from a channel to a group ##### Permissions If the channel is private, you must have &#x60;manage_private_channel_members&#x60; permission. Otherwise, you must have the &#x60;manage_public_channel_members&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="channelId">Channel GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> UnlinkGroupSyncableForChannelWithHttpInfoAsync(string groupId, string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UnlinkGroupSyncableForChannel");

            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling GroupsApi->UnlinkGroupSyncableForChannel");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("channel_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(channelId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/groups/{group_id}/channels/{channel_id}/link", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnlinkGroupSyncableForChannel", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a link from a team to a group Delete a link from a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK UnlinkGroupSyncableForTeam(string groupId, string teamId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = UnlinkGroupSyncableForTeamWithHttpInfo(groupId, teamId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a link from a team to a group Delete a link from a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> UnlinkGroupSyncableForTeamWithHttpInfo(string groupId, string teamId)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UnlinkGroupSyncableForTeam");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling GroupsApi->UnlinkGroupSyncableForTeam");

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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/groups/{group_id}/teams/{team_id}/link", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnlinkGroupSyncableForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a link from a team to a group Delete a link from a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> UnlinkGroupSyncableForTeamAsync(string groupId, string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await UnlinkGroupSyncableForTeamWithHttpInfoAsync(groupId, teamId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a link from a team to a group Delete a link from a team to a group ##### Permissions Must have &#x60;manage_team&#x60; permission.  __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="groupId">Group GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> UnlinkGroupSyncableForTeamWithHttpInfoAsync(string groupId, string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'groupId' is set
            if (groupId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupId' when calling GroupsApi->UnlinkGroupSyncableForTeam");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling GroupsApi->UnlinkGroupSyncableForTeam");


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

            localVarRequestOptions.PathParameters.Add("group_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(groupId)); // path parameter
            localVarRequestOptions.PathParameters.Add("team_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(teamId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/groups/{group_id}/teams/{team_id}/link", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnlinkGroupSyncableForTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a link for LDAP group ##### Permissions Must have &#x60;manage_system&#x60; permission. __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Group GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK UnlinkLdapGroup(string remoteId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = UnlinkLdapGroupWithHttpInfo(remoteId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a link for LDAP group ##### Permissions Must have &#x60;manage_system&#x60; permission. __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Group GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> UnlinkLdapGroupWithHttpInfo(string remoteId)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling GroupsApi->UnlinkLdapGroup");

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

            localVarRequestOptions.PathParameters.Add("remote_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(remoteId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/ldap/groups/{remote_id}/link", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnlinkLdapGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a link for LDAP group ##### Permissions Must have &#x60;manage_system&#x60; permission. __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> UnlinkLdapGroupAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await UnlinkLdapGroupWithHttpInfoAsync(remoteId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a link for LDAP group ##### Permissions Must have &#x60;manage_system&#x60; permission. __Minimum server version__: 5.11 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="remoteId">Group GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> UnlinkLdapGroupWithHttpInfoAsync(string remoteId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'remoteId' is set
            if (remoteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'remoteId' when calling GroupsApi->UnlinkLdapGroup");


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

            localVarRequestOptions.PathParameters.Add("remote_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(remoteId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/ldap/groups/{remote_id}/link", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UnlinkLdapGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
