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
    public interface ITeamsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Add user to team
        /// </summary>
        /// <remarks>
        /// Add user to the team by user_id. ##### Permissions Must be authenticated and team be open to add self. For adding another user, authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="addTeamMemberRequest"></param>
        /// <returns>TeamMember</returns>
        TeamMember AddTeamMember(string teamId, AddTeamMemberRequest addTeamMemberRequest);

        /// <summary>
        /// Add user to team
        /// </summary>
        /// <remarks>
        /// Add user to the team by user_id. ##### Permissions Must be authenticated and team be open to add self. For adding another user, authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="addTeamMemberRequest"></param>
        /// <returns>ApiResponse of TeamMember</returns>
        ApiResponse<TeamMember> AddTeamMemberWithHttpInfo(string teamId, AddTeamMemberRequest addTeamMemberRequest);
        /// <summary>
        /// Add user to team from invite
        /// </summary>
        /// <remarks>
        /// Using either an invite id or hash/data pair from an email invite link, add a user to a team. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="token">Token id from the invitation</param>
        /// <returns>TeamMember</returns>
        TeamMember AddTeamMemberFromInvite(string token);

        /// <summary>
        /// Add user to team from invite
        /// </summary>
        /// <remarks>
        /// Using either an invite id or hash/data pair from an email invite link, add a user to a team. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="token">Token id from the invitation</param>
        /// <returns>ApiResponse of TeamMember</returns>
        ApiResponse<TeamMember> AddTeamMemberFromInviteWithHttpInfo(string token);
        /// <summary>
        /// Add multiple users to team
        /// </summary>
        /// <remarks>
        /// Add a number of users to the team by user_id. ##### Permissions Must be authenticated. Authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="teamMember"></param>
        /// <param name="graceful">Instead of aborting the operation if a user cannot be added, return an arrray that will contain both the success and added members and the ones with error, in form of &#x60;[{\&quot;member\&quot;: {...}, \&quot;user_id\&quot;, \&quot;...\&quot;, \&quot;error\&quot;: {...}}]&#x60; (optional)</param>
        /// <returns>List&lt;TeamMember&gt;</returns>
        List<TeamMember> AddTeamMembers(string teamId, List<TeamMember> teamMember, bool? graceful = default);

        /// <summary>
        /// Add multiple users to team
        /// </summary>
        /// <remarks>
        /// Add a number of users to the team by user_id. ##### Permissions Must be authenticated. Authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="teamMember"></param>
        /// <param name="graceful">Instead of aborting the operation if a user cannot be added, return an arrray that will contain both the success and added members and the ones with error, in form of &#x60;[{\&quot;member\&quot;: {...}, \&quot;user_id\&quot;, \&quot;...\&quot;, \&quot;error\&quot;: {...}}]&#x60; (optional)</param>
        /// <returns>ApiResponse of List&lt;TeamMember&gt;</returns>
        ApiResponse<List<TeamMember>> AddTeamMembersWithHttpInfo(string teamId, List<TeamMember> teamMember, bool? graceful = default);
        /// <summary>
        /// Create a team
        /// </summary>
        /// <remarks>
        /// Create a new team on the system. ##### Permissions Must be authenticated and have the &#x60;create_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createTeamRequest">Team that is to be created</param>
        /// <returns>Team</returns>
        Team CreateTeam(CreateTeamRequest createTeamRequest);

        /// <summary>
        /// Create a team
        /// </summary>
        /// <remarks>
        /// Create a new team on the system. ##### Permissions Must be authenticated and have the &#x60;create_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createTeamRequest">Team that is to be created</param>
        /// <returns>ApiResponse of Team</returns>
        ApiResponse<Team> CreateTeamWithHttpInfo(CreateTeamRequest createTeamRequest);
        /// <summary>
        /// Get teams
        /// </summary>
        /// <remarks>
        /// For regular users only returns open teams. Users with the \&quot;manage_system\&quot; permission will return teams regardless of type. The result is based on query string parameters - page and per_page. ##### Permissions Must be authenticated. \&quot;manage_system\&quot; permission is required to show all teams. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <param name="includeTotalCount">Appends a total count of returned teams inside the response object - ex: &#x60;{ \&quot;teams\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, teams which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <returns>List&lt;Team&gt;</returns>
        List<Team> GetAllTeams(int? page = default, int? perPage = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default);

        /// <summary>
        /// Get teams
        /// </summary>
        /// <remarks>
        /// For regular users only returns open teams. Users with the \&quot;manage_system\&quot; permission will return teams regardless of type. The result is based on query string parameters - page and per_page. ##### Permissions Must be authenticated. \&quot;manage_system\&quot; permission is required to show all teams. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <param name="includeTotalCount">Appends a total count of returned teams inside the response object - ex: &#x60;{ \&quot;teams\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, teams which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;Team&gt;</returns>
        ApiResponse<List<Team>> GetAllTeamsWithHttpInfo(int? page = default, int? perPage = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default);
        /// <summary>
        /// Get a team
        /// </summary>
        /// <remarks>
        /// Get a team on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>Team</returns>
        Team GetTeam(string teamId);

        /// <summary>
        /// Get a team
        /// </summary>
        /// <remarks>
        /// Get a team on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of Team</returns>
        ApiResponse<Team> GetTeamWithHttpInfo(string teamId);
        /// <summary>
        /// Get a team by name
        /// </summary>
        /// <remarks>
        /// Get a team based on provided name string ##### Permissions Must be authenticated, team type is open and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <returns>Team</returns>
        Team GetTeamByName(string name);

        /// <summary>
        /// Get a team by name
        /// </summary>
        /// <remarks>
        /// Get a team based on provided name string ##### Permissions Must be authenticated, team type is open and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <returns>ApiResponse of Team</returns>
        ApiResponse<Team> GetTeamByNameWithHttpInfo(string name);
        /// <summary>
        /// Get the team icon
        /// </summary>
        /// <remarks>
        /// Get the team icon of the team.  __Minimum server version__: 4.9  ##### Permissions User must be authenticated. In addition, team must be open or the user must have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns></returns>
        void GetTeamIcon(string teamId);

        /// <summary>
        /// Get the team icon
        /// </summary>
        /// <remarks>
        /// Get the team icon of the team.  __Minimum server version__: 4.9  ##### Permissions User must be authenticated. In addition, team must be open or the user must have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> GetTeamIconWithHttpInfo(string teamId);
        /// <summary>
        /// Get invite info for a team
        /// </summary>
        /// <remarks>
        /// Get the &#x60;name&#x60;, &#x60;display_name&#x60;, &#x60;description&#x60; and &#x60;id&#x60; for a team from the invite id.  __Minimum server version__: 4.0  ##### Permissions No authentication required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="inviteId">Invite id for a team</param>
        /// <returns>GetTeamInviteInfo200Response</returns>
        GetTeamInviteInfo200Response GetTeamInviteInfo(string inviteId);

        /// <summary>
        /// Get invite info for a team
        /// </summary>
        /// <remarks>
        /// Get the &#x60;name&#x60;, &#x60;display_name&#x60;, &#x60;description&#x60; and &#x60;id&#x60; for a team from the invite id.  __Minimum server version__: 4.0  ##### Permissions No authentication required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="inviteId">Invite id for a team</param>
        /// <returns>ApiResponse of GetTeamInviteInfo200Response</returns>
        ApiResponse<GetTeamInviteInfo200Response> GetTeamInviteInfoWithHttpInfo(string inviteId);
        /// <summary>
        /// Get a team member
        /// </summary>
        /// <remarks>
        /// Get a team member on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>TeamMember</returns>
        TeamMember GetTeamMember(string teamId, string userId);

        /// <summary>
        /// Get a team member
        /// </summary>
        /// <remarks>
        /// Get a team member on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of TeamMember</returns>
        ApiResponse<TeamMember> GetTeamMemberWithHttpInfo(string teamId, string userId);
        /// <summary>
        /// Get team members
        /// </summary>
        /// <remarks>
        /// Get a page team members list based on query string parameters - team id, page and per page. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="sort">To sort by Username, set to &#39;Username&#39;, otherwise sort is by &#39;UserID&#39; (optional, default to &quot;&quot;)</param>
        /// <param name="excludeDeletedUsers">Excludes deleted users from the results (optional, default to false)</param>
        /// <returns>List&lt;TeamMember&gt;</returns>
        List<TeamMember> GetTeamMembers(string teamId, int? page = default, int? perPage = default, string? sort = default, bool? excludeDeletedUsers = default);

        /// <summary>
        /// Get team members
        /// </summary>
        /// <remarks>
        /// Get a page team members list based on query string parameters - team id, page and per page. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="sort">To sort by Username, set to &#39;Username&#39;, otherwise sort is by &#39;UserID&#39; (optional, default to &quot;&quot;)</param>
        /// <param name="excludeDeletedUsers">Excludes deleted users from the results (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;TeamMember&gt;</returns>
        ApiResponse<List<TeamMember>> GetTeamMembersWithHttpInfo(string teamId, int? page = default, int? perPage = default, string? sort = default, bool? excludeDeletedUsers = default);
        /// <summary>
        /// Get team members by ids
        /// </summary>
        /// <remarks>
        /// Get a list of team members based on a provided array of user ids. ##### Permissions Must have &#x60;view_team&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user ids</param>
        /// <returns>List&lt;TeamMember&gt;</returns>
        List<TeamMember> GetTeamMembersByIds(string teamId, List<string> requestBody);

        /// <summary>
        /// Get team members by ids
        /// </summary>
        /// <remarks>
        /// Get a list of team members based on a provided array of user ids. ##### Permissions Must have &#x60;view_team&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user ids</param>
        /// <returns>ApiResponse of List&lt;TeamMember&gt;</returns>
        ApiResponse<List<TeamMember>> GetTeamMembersByIdsWithHttpInfo(string teamId, List<string> requestBody);
        /// <summary>
        /// Get team members for a user
        /// </summary>
        /// <remarks>
        /// Get a list of team members for a user. Useful for getting the ids of teams the user is on and the roles they have in those teams. ##### Permissions Must be logged in as the user or have the &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>List&lt;TeamMember&gt;</returns>
        List<TeamMember> GetTeamMembersForUser(string userId);

        /// <summary>
        /// Get team members for a user
        /// </summary>
        /// <remarks>
        /// Get a list of team members for a user. Useful for getting the ids of teams the user is on and the roles they have in those teams. ##### Permissions Must be logged in as the user or have the &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of List&lt;TeamMember&gt;</returns>
        ApiResponse<List<TeamMember>> GetTeamMembersForUserWithHttpInfo(string userId);
        /// <summary>
        /// Get a team stats
        /// </summary>
        /// <remarks>
        /// Get a team stats on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>TeamStats</returns>
        TeamStats GetTeamStats(string teamId);

        /// <summary>
        /// Get a team stats
        /// </summary>
        /// <remarks>
        /// Get a team stats on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of TeamStats</returns>
        ApiResponse<TeamStats> GetTeamStatsWithHttpInfo(string teamId);
        /// <summary>
        /// Get unreads for a team
        /// </summary>
        /// <remarks>
        /// Get the unread mention and message counts for a team for the specified user. ##### Permissions Must be the user or have &#x60;edit_other_users&#x60; permission and have &#x60;view_team&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>TeamUnread</returns>
        TeamUnread GetTeamUnread(string userId, string teamId);

        /// <summary>
        /// Get unreads for a team
        /// </summary>
        /// <remarks>
        /// Get the unread mention and message counts for a team for the specified user. ##### Permissions Must be the user or have &#x60;edit_other_users&#x60; permission and have &#x60;view_team&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of TeamUnread</returns>
        ApiResponse<TeamUnread> GetTeamUnreadWithHttpInfo(string userId, string teamId);
        /// <summary>
        /// Get a user&#39;s teams
        /// </summary>
        /// <remarks>
        /// Get a list of teams that a user is on. ##### Permissions Must be authenticated as the user or have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>List&lt;Team&gt;</returns>
        List<Team> GetTeamsForUser(string userId);

        /// <summary>
        /// Get a user&#39;s teams
        /// </summary>
        /// <remarks>
        /// Get a list of teams that a user is on. ##### Permissions Must be authenticated as the user or have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of List&lt;Team&gt;</returns>
        ApiResponse<List<Team>> GetTeamsForUserWithHttpInfo(string userId);
        /// <summary>
        /// Get team unreads for a user
        /// </summary>
        /// <remarks>
        /// Get the count for unread messages and mentions in the teams the user is a member of. ##### Permissions Must be logged in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="excludeTeam">Optional team id to be excluded from the results</param>
        /// <param name="includeCollapsedThreads">Boolean to determine whether the collapsed threads should be included or not (optional, default to false)</param>
        /// <returns>List&lt;TeamUnread&gt;</returns>
        List<TeamUnread> GetTeamsUnreadForUser(string userId, string excludeTeam, bool? includeCollapsedThreads = default);

        /// <summary>
        /// Get team unreads for a user
        /// </summary>
        /// <remarks>
        /// Get the count for unread messages and mentions in the teams the user is a member of. ##### Permissions Must be logged in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="excludeTeam">Optional team id to be excluded from the results</param>
        /// <param name="includeCollapsedThreads">Boolean to determine whether the collapsed threads should be included or not (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;TeamUnread&gt;</returns>
        ApiResponse<List<TeamUnread>> GetTeamsUnreadForUserWithHttpInfo(string userId, string excludeTeam, bool? includeCollapsedThreads = default);
        /// <summary>
        /// Import a Team from other application
        /// </summary>
        /// <remarks>
        /// Import a team into a existing team. Import users, channels, posts, hooks. ##### Permissions Must have &#x60;permission_import_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="file">A file to be uploaded in zip format.</param>
        /// <param name="filesize">The size of the zip file to be imported.</param>
        /// <param name="importFrom">String that defines from which application the team was exported to be imported into Mattermost.</param>
        /// <returns>ImportTeam200Response</returns>
        ImportTeam200Response ImportTeam(string teamId, FileParameter file, int filesize, string importFrom);

        /// <summary>
        /// Import a Team from other application
        /// </summary>
        /// <remarks>
        /// Import a team into a existing team. Import users, channels, posts, hooks. ##### Permissions Must have &#x60;permission_import_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="file">A file to be uploaded in zip format.</param>
        /// <param name="filesize">The size of the zip file to be imported.</param>
        /// <param name="importFrom">String that defines from which application the team was exported to be imported into Mattermost.</param>
        /// <returns>ApiResponse of ImportTeam200Response</returns>
        ApiResponse<ImportTeam200Response> ImportTeamWithHttpInfo(string teamId, FileParameter file, int filesize, string importFrom);
        /// <summary>
        /// Invalidate active email invitations
        /// </summary>
        /// <remarks>
        /// Invalidate active email invitations that have not been accepted by the user. ##### Permissions Must have &#x60;sysconsole_write_authentication&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>StatusOK</returns>
        StatusOK InvalidateEmailInvites();

        /// <summary>
        /// Invalidate active email invitations
        /// </summary>
        /// <remarks>
        /// Invalidate active email invitations that have not been accepted by the user. ##### Permissions Must have &#x60;sysconsole_write_authentication&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> InvalidateEmailInvitesWithHttpInfo();
        /// <summary>
        /// Invite guests to the team by email
        /// </summary>
        /// <remarks>
        /// Invite guests to existing team channels usign the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset.  __Minimum server version__: 5.16  ##### Permissions Must have &#x60;invite_guest&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="inviteGuestsToTeamRequest">Guests invite information</param>
        /// <param name="graceful">If true, returns an array with both successful invites and errors instead of aborting on first error. (optional)</param>
        /// <param name="guestMagicLink">If true, invites guests with magic link (passwordless) authentication. Requires guest magic link feature to be enabled. (optional)</param>
        /// <returns>StatusOK</returns>
        StatusOK InviteGuestsToTeam(string teamId, InviteGuestsToTeamRequest inviteGuestsToTeamRequest, bool? graceful = default, bool? guestMagicLink = default);

        /// <summary>
        /// Invite guests to the team by email
        /// </summary>
        /// <remarks>
        /// Invite guests to existing team channels usign the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset.  __Minimum server version__: 5.16  ##### Permissions Must have &#x60;invite_guest&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="inviteGuestsToTeamRequest">Guests invite information</param>
        /// <param name="graceful">If true, returns an array with both successful invites and errors instead of aborting on first error. (optional)</param>
        /// <param name="guestMagicLink">If true, invites guests with magic link (passwordless) authentication. Requires guest magic link feature to be enabled. (optional)</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> InviteGuestsToTeamWithHttpInfo(string teamId, InviteGuestsToTeamRequest inviteGuestsToTeamRequest, bool? graceful = default, bool? guestMagicLink = default);
        /// <summary>
        /// Invite users to the team by email
        /// </summary>
        /// <remarks>
        /// Invite users to the existing team using the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset. ##### Permissions Must have &#x60;invite_user&#x60; and &#x60;add_user_to_team&#x60; permissions for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user&#39;s email</param>
        /// <returns>StatusOK</returns>
        StatusOK InviteUsersToTeam(string teamId, List<string> requestBody);

        /// <summary>
        /// Invite users to the team by email
        /// </summary>
        /// <remarks>
        /// Invite users to the existing team using the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset. ##### Permissions Must have &#x60;invite_user&#x60; and &#x60;add_user_to_team&#x60; permissions for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user&#39;s email</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> InviteUsersToTeamWithHttpInfo(string teamId, List<string> requestBody);
        /// <summary>
        /// Patch a team
        /// </summary>
        /// <remarks>
        /// Partially update a team by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchTeamRequest">Team object that is to be updated</param>
        /// <returns>Team</returns>
        Team PatchTeam(string teamId, PatchTeamRequest patchTeamRequest);

        /// <summary>
        /// Patch a team
        /// </summary>
        /// <remarks>
        /// Partially update a team by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchTeamRequest">Team object that is to be updated</param>
        /// <returns>ApiResponse of Team</returns>
        ApiResponse<Team> PatchTeamWithHttpInfo(string teamId, PatchTeamRequest patchTeamRequest);
        /// <summary>
        /// Regenerate the Invite ID from a Team
        /// </summary>
        /// <remarks>
        /// Regenerates the invite ID used in invite links of a team ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>Team</returns>
        Team RegenerateTeamInviteId(string teamId);

        /// <summary>
        /// Regenerate the Invite ID from a Team
        /// </summary>
        /// <remarks>
        /// Regenerates the invite ID used in invite links of a team ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of Team</returns>
        ApiResponse<Team> RegenerateTeamInviteIdWithHttpInfo(string teamId);
        /// <summary>
        /// Remove the team icon
        /// </summary>
        /// <remarks>
        /// Remove the team icon for the team.  __Minimum server version__: 4.10  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK RemoveTeamIcon(string teamId);

        /// <summary>
        /// Remove the team icon
        /// </summary>
        /// <remarks>
        /// Remove the team icon for the team.  __Minimum server version__: 4.10  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> RemoveTeamIconWithHttpInfo(string teamId);
        /// <summary>
        /// Remove user from team
        /// </summary>
        /// <remarks>
        /// Delete the team member object for a user, effectively removing them from a team. ##### Permissions Must be logged in as the user or have the &#x60;remove_user_from_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK RemoveTeamMember(string teamId, string userId);

        /// <summary>
        /// Remove user from team
        /// </summary>
        /// <remarks>
        /// Delete the team member object for a user, effectively removing them from a team. ##### Permissions Must be logged in as the user or have the &#x60;remove_user_from_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> RemoveTeamMemberWithHttpInfo(string teamId, string userId);
        /// <summary>
        /// Restore a team
        /// </summary>
        /// <remarks>
        /// Restore a team that was previously soft deleted.  __Minimum server version__: 5.24  ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>Team</returns>
        Team RestoreTeam(string teamId);

        /// <summary>
        /// Restore a team
        /// </summary>
        /// <remarks>
        /// Restore a team that was previously soft deleted.  __Minimum server version__: 5.24  ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of Team</returns>
        ApiResponse<Team> RestoreTeamWithHttpInfo(string teamId);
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
        /// Search teams
        /// </summary>
        /// <remarks>
        /// Search teams based on search term and options provided in the request body.  ##### Permissions Logged in user only shows open teams Logged in user with \&quot;manage_system\&quot; permission shows all teams 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTeamsRequest">Search criteria</param>
        /// <returns>SearchTeams200Response</returns>
        SearchTeams200Response SearchTeams(SearchTeamsRequest searchTeamsRequest);

        /// <summary>
        /// Search teams
        /// </summary>
        /// <remarks>
        /// Search teams based on search term and options provided in the request body.  ##### Permissions Logged in user only shows open teams Logged in user with \&quot;manage_system\&quot; permission shows all teams 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTeamsRequest">Search criteria</param>
        /// <returns>ApiResponse of SearchTeams200Response</returns>
        ApiResponse<SearchTeams200Response> SearchTeamsWithHttpInfo(SearchTeamsRequest searchTeamsRequest);
        /// <summary>
        /// Sets the team icon
        /// </summary>
        /// <remarks>
        /// Sets the team icon for the team.  __Minimum server version__: 4.9  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="image">The image to be uploaded</param>
        /// <returns>StatusOK</returns>
        StatusOK SetTeamIcon(string teamId, FileParameter image);

        /// <summary>
        /// Sets the team icon
        /// </summary>
        /// <remarks>
        /// Sets the team icon for the team.  __Minimum server version__: 4.9  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="image">The image to be uploaded</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> SetTeamIconWithHttpInfo(string teamId, FileParameter image);
        /// <summary>
        /// Delete a team
        /// </summary>
        /// <remarks>
        /// Soft deletes a team, by marking the team as deleted in the database. Soft deleted teams will not be accessible in the user interface.  Optionally use the permanent query parameter to hard delete the team for compliance reasons. As of server version 5.0, to use this feature &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="permanent">Permanently delete the team, to be used for compliance reasons only. As of server version 5.0, &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. (optional, default to false)</param>
        /// <returns>StatusOK</returns>
        StatusOK SoftDeleteTeam(string teamId, bool? permanent = default);

        /// <summary>
        /// Delete a team
        /// </summary>
        /// <remarks>
        /// Soft deletes a team, by marking the team as deleted in the database. Soft deleted teams will not be accessible in the user interface.  Optionally use the permanent query parameter to hard delete the team for compliance reasons. As of server version 5.0, to use this feature &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="permanent">Permanently delete the team, to be used for compliance reasons only. As of server version 5.0, &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. (optional, default to false)</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> SoftDeleteTeamWithHttpInfo(string teamId, bool? permanent = default);
        /// <summary>
        /// Check if team exists
        /// </summary>
        /// <remarks>
        /// Check if the team exists based on a team name. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <returns>TeamExists</returns>
        TeamExists TeamExists(string name);

        /// <summary>
        /// Check if team exists
        /// </summary>
        /// <remarks>
        /// Check if the team exists based on a team name. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <returns>ApiResponse of TeamExists</returns>
        ApiResponse<TeamExists> TeamExistsWithHttpInfo(string name);
        /// <summary>
        /// Team members minus group members.
        /// </summary>
        /// <remarks>
        /// Get the set of users who are members of the team minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given team.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <returns></returns>
        void TeamMembersMinusGroupMembers(string teamId, string groupIds, int? page = default, int? perPage = default);

        /// <summary>
        /// Team members minus group members.
        /// </summary>
        /// <remarks>
        /// Get the set of users who are members of the team minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given team.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> TeamMembersMinusGroupMembersWithHttpInfo(string teamId, string groupIds, int? page = default, int? perPage = default);
        /// <summary>
        /// Update a team
        /// </summary>
        /// <remarks>
        /// Update a team by providing the team object. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamRequest">Team to update</param>
        /// <returns>Team</returns>
        Team UpdateTeam(string teamId, UpdateTeamRequest updateTeamRequest);

        /// <summary>
        /// Update a team
        /// </summary>
        /// <remarks>
        /// Update a team by providing the team object. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamRequest">Team to update</param>
        /// <returns>ApiResponse of Team</returns>
        ApiResponse<Team> UpdateTeamWithHttpInfo(string teamId, UpdateTeamRequest updateTeamRequest);
        /// <summary>
        /// Update a team member roles
        /// </summary>
        /// <remarks>
        /// Update a team member roles. Valid team roles are \&quot;team_user\&quot;, \&quot;team_admin\&quot; or both of them. Overwrites any previously assigned team roles. ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited team roles to assign to the user</param>
        /// <returns>StatusOK</returns>
        StatusOK UpdateTeamMemberRoles(string teamId, string userId, UpdateUserRolesRequest updateUserRolesRequest);

        /// <summary>
        /// Update a team member roles
        /// </summary>
        /// <remarks>
        /// Update a team member roles. Valid team roles are \&quot;team_user\&quot;, \&quot;team_admin\&quot; or both of them. Overwrites any previously assigned team roles. ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited team roles to assign to the user</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> UpdateTeamMemberRolesWithHttpInfo(string teamId, string userId, UpdateUserRolesRequest updateUserRolesRequest);
        /// <summary>
        /// Update the scheme-derived roles of a team member.
        /// </summary>
        /// <remarks>
        /// Update a team member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary team member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a team admin.  __Minimum server version__: 5.0  ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <returns>StatusOK</returns>
        StatusOK UpdateTeamMemberSchemeRoles(string teamId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest);

        /// <summary>
        /// Update the scheme-derived roles of a team member.
        /// </summary>
        /// <remarks>
        /// Update a team member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary team member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a team admin.  __Minimum server version__: 5.0  ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> UpdateTeamMemberSchemeRolesWithHttpInfo(string teamId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest);
        /// <summary>
        /// Update teams&#39;s privacy
        /// </summary>
        /// <remarks>
        /// Updates team&#39;s privacy allowing changing a team from Public (open) to Private (invitation only) and back.  __Minimum server version__: 5.24  ##### Permissions &#x60;manage_team&#x60; permission for the team of the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamPrivacyRequest"></param>
        /// <returns>Team</returns>
        Team UpdateTeamPrivacy(string teamId, UpdateTeamPrivacyRequest updateTeamPrivacyRequest);

        /// <summary>
        /// Update teams&#39;s privacy
        /// </summary>
        /// <remarks>
        /// Updates team&#39;s privacy allowing changing a team from Public (open) to Private (invitation only) and back.  __Minimum server version__: 5.24  ##### Permissions &#x60;manage_team&#x60; permission for the team of the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamPrivacyRequest"></param>
        /// <returns>ApiResponse of Team</returns>
        ApiResponse<Team> UpdateTeamPrivacyWithHttpInfo(string teamId, UpdateTeamPrivacyRequest updateTeamPrivacyRequest);
        /// <summary>
        /// Set a team&#39;s scheme
        /// </summary>
        /// <remarks>
        /// Set a team&#39;s scheme, more specifically sets the scheme_id value of a team record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.0 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK UpdateTeamScheme(string teamId, UpdateTeamSchemeRequest updateTeamSchemeRequest);

        /// <summary>
        /// Set a team&#39;s scheme
        /// </summary>
        /// <remarks>
        /// Set a team&#39;s scheme, more specifically sets the scheme_id value of a team record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.0 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> UpdateTeamSchemeWithHttpInfo(string teamId, UpdateTeamSchemeRequest updateTeamSchemeRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ITeamsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Add user to team
        /// </summary>
        /// <remarks>
        /// Add user to the team by user_id. ##### Permissions Must be authenticated and team be open to add self. For adding another user, authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="addTeamMemberRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TeamMember</returns>
        System.Threading.Tasks.Task<TeamMember> AddTeamMemberAsync(string teamId, AddTeamMemberRequest addTeamMemberRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Add user to team
        /// </summary>
        /// <remarks>
        /// Add user to the team by user_id. ##### Permissions Must be authenticated and team be open to add self. For adding another user, authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="addTeamMemberRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TeamMember)</returns>
        System.Threading.Tasks.Task<ApiResponse<TeamMember>> AddTeamMemberWithHttpInfoAsync(string teamId, AddTeamMemberRequest addTeamMemberRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add user to team from invite
        /// </summary>
        /// <remarks>
        /// Using either an invite id or hash/data pair from an email invite link, add a user to a team. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="token">Token id from the invitation</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TeamMember</returns>
        System.Threading.Tasks.Task<TeamMember> AddTeamMemberFromInviteAsync(string token, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Add user to team from invite
        /// </summary>
        /// <remarks>
        /// Using either an invite id or hash/data pair from an email invite link, add a user to a team. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="token">Token id from the invitation</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TeamMember)</returns>
        System.Threading.Tasks.Task<ApiResponse<TeamMember>> AddTeamMemberFromInviteWithHttpInfoAsync(string token, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add multiple users to team
        /// </summary>
        /// <remarks>
        /// Add a number of users to the team by user_id. ##### Permissions Must be authenticated. Authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="teamMember"></param>
        /// <param name="graceful">Instead of aborting the operation if a user cannot be added, return an arrray that will contain both the success and added members and the ones with error, in form of &#x60;[{\&quot;member\&quot;: {...}, \&quot;user_id\&quot;, \&quot;...\&quot;, \&quot;error\&quot;: {...}}]&#x60; (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;TeamMember&gt;</returns>
        System.Threading.Tasks.Task<List<TeamMember>> AddTeamMembersAsync(string teamId, List<TeamMember> teamMember, bool? graceful = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Add multiple users to team
        /// </summary>
        /// <remarks>
        /// Add a number of users to the team by user_id. ##### Permissions Must be authenticated. Authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="teamMember"></param>
        /// <param name="graceful">Instead of aborting the operation if a user cannot be added, return an arrray that will contain both the success and added members and the ones with error, in form of &#x60;[{\&quot;member\&quot;: {...}, \&quot;user_id\&quot;, \&quot;...\&quot;, \&quot;error\&quot;: {...}}]&#x60; (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;TeamMember&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<TeamMember>>> AddTeamMembersWithHttpInfoAsync(string teamId, List<TeamMember> teamMember, bool? graceful = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a team
        /// </summary>
        /// <remarks>
        /// Create a new team on the system. ##### Permissions Must be authenticated and have the &#x60;create_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createTeamRequest">Team that is to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        System.Threading.Tasks.Task<Team> CreateTeamAsync(CreateTeamRequest createTeamRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a team
        /// </summary>
        /// <remarks>
        /// Create a new team on the system. ##### Permissions Must be authenticated and have the &#x60;create_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createTeamRequest">Team that is to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        System.Threading.Tasks.Task<ApiResponse<Team>> CreateTeamWithHttpInfoAsync(CreateTeamRequest createTeamRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get teams
        /// </summary>
        /// <remarks>
        /// For regular users only returns open teams. Users with the \&quot;manage_system\&quot; permission will return teams regardless of type. The result is based on query string parameters - page and per_page. ##### Permissions Must be authenticated. \&quot;manage_system\&quot; permission is required to show all teams. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <param name="includeTotalCount">Appends a total count of returned teams inside the response object - ex: &#x60;{ \&quot;teams\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, teams which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Team&gt;</returns>
        System.Threading.Tasks.Task<List<Team>> GetAllTeamsAsync(int? page = default, int? perPage = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get teams
        /// </summary>
        /// <remarks>
        /// For regular users only returns open teams. Users with the \&quot;manage_system\&quot; permission will return teams regardless of type. The result is based on query string parameters - page and per_page. ##### Permissions Must be authenticated. \&quot;manage_system\&quot; permission is required to show all teams. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <param name="includeTotalCount">Appends a total count of returned teams inside the response object - ex: &#x60;{ \&quot;teams\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, teams which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Team&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Team>>> GetAllTeamsWithHttpInfoAsync(int? page = default, int? perPage = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a team
        /// </summary>
        /// <remarks>
        /// Get a team on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        System.Threading.Tasks.Task<Team> GetTeamAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a team
        /// </summary>
        /// <remarks>
        /// Get a team on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        System.Threading.Tasks.Task<ApiResponse<Team>> GetTeamWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a team by name
        /// </summary>
        /// <remarks>
        /// Get a team based on provided name string ##### Permissions Must be authenticated, team type is open and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        System.Threading.Tasks.Task<Team> GetTeamByNameAsync(string name, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a team by name
        /// </summary>
        /// <remarks>
        /// Get a team based on provided name string ##### Permissions Must be authenticated, team type is open and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        System.Threading.Tasks.Task<ApiResponse<Team>> GetTeamByNameWithHttpInfoAsync(string name, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get the team icon
        /// </summary>
        /// <remarks>
        /// Get the team icon of the team.  __Minimum server version__: 4.9  ##### Permissions User must be authenticated. In addition, team must be open or the user must have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task GetTeamIconAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get the team icon
        /// </summary>
        /// <remarks>
        /// Get the team icon of the team.  __Minimum server version__: 4.9  ##### Permissions User must be authenticated. In addition, team must be open or the user must have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> GetTeamIconWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get invite info for a team
        /// </summary>
        /// <remarks>
        /// Get the &#x60;name&#x60;, &#x60;display_name&#x60;, &#x60;description&#x60; and &#x60;id&#x60; for a team from the invite id.  __Minimum server version__: 4.0  ##### Permissions No authentication required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="inviteId">Invite id for a team</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GetTeamInviteInfo200Response</returns>
        System.Threading.Tasks.Task<GetTeamInviteInfo200Response> GetTeamInviteInfoAsync(string inviteId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get invite info for a team
        /// </summary>
        /// <remarks>
        /// Get the &#x60;name&#x60;, &#x60;display_name&#x60;, &#x60;description&#x60; and &#x60;id&#x60; for a team from the invite id.  __Minimum server version__: 4.0  ##### Permissions No authentication required. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="inviteId">Invite id for a team</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GetTeamInviteInfo200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<GetTeamInviteInfo200Response>> GetTeamInviteInfoWithHttpInfoAsync(string inviteId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a team member
        /// </summary>
        /// <remarks>
        /// Get a team member on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TeamMember</returns>
        System.Threading.Tasks.Task<TeamMember> GetTeamMemberAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a team member
        /// </summary>
        /// <remarks>
        /// Get a team member on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TeamMember)</returns>
        System.Threading.Tasks.Task<ApiResponse<TeamMember>> GetTeamMemberWithHttpInfoAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get team members
        /// </summary>
        /// <remarks>
        /// Get a page team members list based on query string parameters - team id, page and per page. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="sort">To sort by Username, set to &#39;Username&#39;, otherwise sort is by &#39;UserID&#39; (optional, default to &quot;&quot;)</param>
        /// <param name="excludeDeletedUsers">Excludes deleted users from the results (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;TeamMember&gt;</returns>
        System.Threading.Tasks.Task<List<TeamMember>> GetTeamMembersAsync(string teamId, int? page = default, int? perPage = default, string? sort = default, bool? excludeDeletedUsers = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get team members
        /// </summary>
        /// <remarks>
        /// Get a page team members list based on query string parameters - team id, page and per page. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="sort">To sort by Username, set to &#39;Username&#39;, otherwise sort is by &#39;UserID&#39; (optional, default to &quot;&quot;)</param>
        /// <param name="excludeDeletedUsers">Excludes deleted users from the results (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;TeamMember&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<TeamMember>>> GetTeamMembersWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, string? sort = default, bool? excludeDeletedUsers = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get team members by ids
        /// </summary>
        /// <remarks>
        /// Get a list of team members based on a provided array of user ids. ##### Permissions Must have &#x60;view_team&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user ids</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;TeamMember&gt;</returns>
        System.Threading.Tasks.Task<List<TeamMember>> GetTeamMembersByIdsAsync(string teamId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get team members by ids
        /// </summary>
        /// <remarks>
        /// Get a list of team members based on a provided array of user ids. ##### Permissions Must have &#x60;view_team&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user ids</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;TeamMember&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<TeamMember>>> GetTeamMembersByIdsWithHttpInfoAsync(string teamId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get team members for a user
        /// </summary>
        /// <remarks>
        /// Get a list of team members for a user. Useful for getting the ids of teams the user is on and the roles they have in those teams. ##### Permissions Must be logged in as the user or have the &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;TeamMember&gt;</returns>
        System.Threading.Tasks.Task<List<TeamMember>> GetTeamMembersForUserAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get team members for a user
        /// </summary>
        /// <remarks>
        /// Get a list of team members for a user. Useful for getting the ids of teams the user is on and the roles they have in those teams. ##### Permissions Must be logged in as the user or have the &#x60;edit_other_users&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;TeamMember&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<TeamMember>>> GetTeamMembersForUserWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a team stats
        /// </summary>
        /// <remarks>
        /// Get a team stats on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TeamStats</returns>
        System.Threading.Tasks.Task<TeamStats> GetTeamStatsAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a team stats
        /// </summary>
        /// <remarks>
        /// Get a team stats on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TeamStats)</returns>
        System.Threading.Tasks.Task<ApiResponse<TeamStats>> GetTeamStatsWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get unreads for a team
        /// </summary>
        /// <remarks>
        /// Get the unread mention and message counts for a team for the specified user. ##### Permissions Must be the user or have &#x60;edit_other_users&#x60; permission and have &#x60;view_team&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TeamUnread</returns>
        System.Threading.Tasks.Task<TeamUnread> GetTeamUnreadAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get unreads for a team
        /// </summary>
        /// <remarks>
        /// Get the unread mention and message counts for a team for the specified user. ##### Permissions Must be the user or have &#x60;edit_other_users&#x60; permission and have &#x60;view_team&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TeamUnread)</returns>
        System.Threading.Tasks.Task<ApiResponse<TeamUnread>> GetTeamUnreadWithHttpInfoAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a user&#39;s teams
        /// </summary>
        /// <remarks>
        /// Get a list of teams that a user is on. ##### Permissions Must be authenticated as the user or have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Team&gt;</returns>
        System.Threading.Tasks.Task<List<Team>> GetTeamsForUserAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a user&#39;s teams
        /// </summary>
        /// <remarks>
        /// Get a list of teams that a user is on. ##### Permissions Must be authenticated as the user or have the &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Team&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Team>>> GetTeamsForUserWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get team unreads for a user
        /// </summary>
        /// <remarks>
        /// Get the count for unread messages and mentions in the teams the user is a member of. ##### Permissions Must be logged in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="excludeTeam">Optional team id to be excluded from the results</param>
        /// <param name="includeCollapsedThreads">Boolean to determine whether the collapsed threads should be included or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;TeamUnread&gt;</returns>
        System.Threading.Tasks.Task<List<TeamUnread>> GetTeamsUnreadForUserAsync(string userId, string excludeTeam, bool? includeCollapsedThreads = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get team unreads for a user
        /// </summary>
        /// <remarks>
        /// Get the count for unread messages and mentions in the teams the user is a member of. ##### Permissions Must be logged in. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="excludeTeam">Optional team id to be excluded from the results</param>
        /// <param name="includeCollapsedThreads">Boolean to determine whether the collapsed threads should be included or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;TeamUnread&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<TeamUnread>>> GetTeamsUnreadForUserWithHttpInfoAsync(string userId, string excludeTeam, bool? includeCollapsedThreads = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import a Team from other application
        /// </summary>
        /// <remarks>
        /// Import a team into a existing team. Import users, channels, posts, hooks. ##### Permissions Must have &#x60;permission_import_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="file">A file to be uploaded in zip format.</param>
        /// <param name="filesize">The size of the zip file to be imported.</param>
        /// <param name="importFrom">String that defines from which application the team was exported to be imported into Mattermost.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ImportTeam200Response</returns>
        System.Threading.Tasks.Task<ImportTeam200Response> ImportTeamAsync(string teamId, FileParameter file, int filesize, string importFrom, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Import a Team from other application
        /// </summary>
        /// <remarks>
        /// Import a team into a existing team. Import users, channels, posts, hooks. ##### Permissions Must have &#x60;permission_import_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="file">A file to be uploaded in zip format.</param>
        /// <param name="filesize">The size of the zip file to be imported.</param>
        /// <param name="importFrom">String that defines from which application the team was exported to be imported into Mattermost.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ImportTeam200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<ImportTeam200Response>> ImportTeamWithHttpInfoAsync(string teamId, FileParameter file, int filesize, string importFrom, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Invalidate active email invitations
        /// </summary>
        /// <remarks>
        /// Invalidate active email invitations that have not been accepted by the user. ##### Permissions Must have &#x60;sysconsole_write_authentication&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> InvalidateEmailInvitesAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Invalidate active email invitations
        /// </summary>
        /// <remarks>
        /// Invalidate active email invitations that have not been accepted by the user. ##### Permissions Must have &#x60;sysconsole_write_authentication&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> InvalidateEmailInvitesWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Invite guests to the team by email
        /// </summary>
        /// <remarks>
        /// Invite guests to existing team channels usign the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset.  __Minimum server version__: 5.16  ##### Permissions Must have &#x60;invite_guest&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="inviteGuestsToTeamRequest">Guests invite information</param>
        /// <param name="graceful">If true, returns an array with both successful invites and errors instead of aborting on first error. (optional)</param>
        /// <param name="guestMagicLink">If true, invites guests with magic link (passwordless) authentication. Requires guest magic link feature to be enabled. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> InviteGuestsToTeamAsync(string teamId, InviteGuestsToTeamRequest inviteGuestsToTeamRequest, bool? graceful = default, bool? guestMagicLink = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Invite guests to the team by email
        /// </summary>
        /// <remarks>
        /// Invite guests to existing team channels usign the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset.  __Minimum server version__: 5.16  ##### Permissions Must have &#x60;invite_guest&#x60; permission for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="inviteGuestsToTeamRequest">Guests invite information</param>
        /// <param name="graceful">If true, returns an array with both successful invites and errors instead of aborting on first error. (optional)</param>
        /// <param name="guestMagicLink">If true, invites guests with magic link (passwordless) authentication. Requires guest magic link feature to be enabled. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> InviteGuestsToTeamWithHttpInfoAsync(string teamId, InviteGuestsToTeamRequest inviteGuestsToTeamRequest, bool? graceful = default, bool? guestMagicLink = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Invite users to the team by email
        /// </summary>
        /// <remarks>
        /// Invite users to the existing team using the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset. ##### Permissions Must have &#x60;invite_user&#x60; and &#x60;add_user_to_team&#x60; permissions for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user&#39;s email</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> InviteUsersToTeamAsync(string teamId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Invite users to the team by email
        /// </summary>
        /// <remarks>
        /// Invite users to the existing team using the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset. ##### Permissions Must have &#x60;invite_user&#x60; and &#x60;add_user_to_team&#x60; permissions for the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user&#39;s email</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> InviteUsersToTeamWithHttpInfoAsync(string teamId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch a team
        /// </summary>
        /// <remarks>
        /// Partially update a team by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchTeamRequest">Team object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        System.Threading.Tasks.Task<Team> PatchTeamAsync(string teamId, PatchTeamRequest patchTeamRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Patch a team
        /// </summary>
        /// <remarks>
        /// Partially update a team by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchTeamRequest">Team object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        System.Threading.Tasks.Task<ApiResponse<Team>> PatchTeamWithHttpInfoAsync(string teamId, PatchTeamRequest patchTeamRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Regenerate the Invite ID from a Team
        /// </summary>
        /// <remarks>
        /// Regenerates the invite ID used in invite links of a team ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        System.Threading.Tasks.Task<Team> RegenerateTeamInviteIdAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Regenerate the Invite ID from a Team
        /// </summary>
        /// <remarks>
        /// Regenerates the invite ID used in invite links of a team ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        System.Threading.Tasks.Task<ApiResponse<Team>> RegenerateTeamInviteIdWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Remove the team icon
        /// </summary>
        /// <remarks>
        /// Remove the team icon for the team.  __Minimum server version__: 4.10  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> RemoveTeamIconAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove the team icon
        /// </summary>
        /// <remarks>
        /// Remove the team icon for the team.  __Minimum server version__: 4.10  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> RemoveTeamIconWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Remove user from team
        /// </summary>
        /// <remarks>
        /// Delete the team member object for a user, effectively removing them from a team. ##### Permissions Must be logged in as the user or have the &#x60;remove_user_from_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> RemoveTeamMemberAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove user from team
        /// </summary>
        /// <remarks>
        /// Delete the team member object for a user, effectively removing them from a team. ##### Permissions Must be logged in as the user or have the &#x60;remove_user_from_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> RemoveTeamMemberWithHttpInfoAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Restore a team
        /// </summary>
        /// <remarks>
        /// Restore a team that was previously soft deleted.  __Minimum server version__: 5.24  ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        System.Threading.Tasks.Task<Team> RestoreTeamAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Restore a team
        /// </summary>
        /// <remarks>
        /// Restore a team that was previously soft deleted.  __Minimum server version__: 5.24  ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        System.Threading.Tasks.Task<ApiResponse<Team>> RestoreTeamWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);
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
        /// Search teams
        /// </summary>
        /// <remarks>
        /// Search teams based on search term and options provided in the request body.  ##### Permissions Logged in user only shows open teams Logged in user with \&quot;manage_system\&quot; permission shows all teams 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTeamsRequest">Search criteria</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchTeams200Response</returns>
        System.Threading.Tasks.Task<SearchTeams200Response> SearchTeamsAsync(SearchTeamsRequest searchTeamsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search teams
        /// </summary>
        /// <remarks>
        /// Search teams based on search term and options provided in the request body.  ##### Permissions Logged in user only shows open teams Logged in user with \&quot;manage_system\&quot; permission shows all teams 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTeamsRequest">Search criteria</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchTeams200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<SearchTeams200Response>> SearchTeamsWithHttpInfoAsync(SearchTeamsRequest searchTeamsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Sets the team icon
        /// </summary>
        /// <remarks>
        /// Sets the team icon for the team.  __Minimum server version__: 4.9  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="image">The image to be uploaded</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> SetTeamIconAsync(string teamId, FileParameter image, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Sets the team icon
        /// </summary>
        /// <remarks>
        /// Sets the team icon for the team.  __Minimum server version__: 4.9  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="image">The image to be uploaded</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> SetTeamIconWithHttpInfoAsync(string teamId, FileParameter image, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a team
        /// </summary>
        /// <remarks>
        /// Soft deletes a team, by marking the team as deleted in the database. Soft deleted teams will not be accessible in the user interface.  Optionally use the permanent query parameter to hard delete the team for compliance reasons. As of server version 5.0, to use this feature &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="permanent">Permanently delete the team, to be used for compliance reasons only. As of server version 5.0, &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> SoftDeleteTeamAsync(string teamId, bool? permanent = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a team
        /// </summary>
        /// <remarks>
        /// Soft deletes a team, by marking the team as deleted in the database. Soft deleted teams will not be accessible in the user interface.  Optionally use the permanent query parameter to hard delete the team for compliance reasons. As of server version 5.0, to use this feature &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="permanent">Permanently delete the team, to be used for compliance reasons only. As of server version 5.0, &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> SoftDeleteTeamWithHttpInfoAsync(string teamId, bool? permanent = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check if team exists
        /// </summary>
        /// <remarks>
        /// Check if the team exists based on a team name. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TeamExists</returns>
        System.Threading.Tasks.Task<TeamExists> TeamExistsAsync(string name, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Check if team exists
        /// </summary>
        /// <remarks>
        /// Check if the team exists based on a team name. ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TeamExists)</returns>
        System.Threading.Tasks.Task<ApiResponse<TeamExists>> TeamExistsWithHttpInfoAsync(string name, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Team members minus group members.
        /// </summary>
        /// <remarks>
        /// Get the set of users who are members of the team minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given team.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task TeamMembersMinusGroupMembersAsync(string teamId, string groupIds, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Team members minus group members.
        /// </summary>
        /// <remarks>
        /// Get the set of users who are members of the team minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given team.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> TeamMembersMinusGroupMembersWithHttpInfoAsync(string teamId, string groupIds, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a team
        /// </summary>
        /// <remarks>
        /// Update a team by providing the team object. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamRequest">Team to update</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        System.Threading.Tasks.Task<Team> UpdateTeamAsync(string teamId, UpdateTeamRequest updateTeamRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update a team
        /// </summary>
        /// <remarks>
        /// Update a team by providing the team object. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamRequest">Team to update</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        System.Threading.Tasks.Task<ApiResponse<Team>> UpdateTeamWithHttpInfoAsync(string teamId, UpdateTeamRequest updateTeamRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a team member roles
        /// </summary>
        /// <remarks>
        /// Update a team member roles. Valid team roles are \&quot;team_user\&quot;, \&quot;team_admin\&quot; or both of them. Overwrites any previously assigned team roles. ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited team roles to assign to the user</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> UpdateTeamMemberRolesAsync(string teamId, string userId, UpdateUserRolesRequest updateUserRolesRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update a team member roles
        /// </summary>
        /// <remarks>
        /// Update a team member roles. Valid team roles are \&quot;team_user\&quot;, \&quot;team_admin\&quot; or both of them. Overwrites any previously assigned team roles. ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited team roles to assign to the user</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> UpdateTeamMemberRolesWithHttpInfoAsync(string teamId, string userId, UpdateUserRolesRequest updateUserRolesRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update the scheme-derived roles of a team member.
        /// </summary>
        /// <remarks>
        /// Update a team member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary team member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a team admin.  __Minimum server version__: 5.0  ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> UpdateTeamMemberSchemeRolesAsync(string teamId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update the scheme-derived roles of a team member.
        /// </summary>
        /// <remarks>
        /// Update a team member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary team member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a team admin.  __Minimum server version__: 5.0  ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> UpdateTeamMemberSchemeRolesWithHttpInfoAsync(string teamId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update teams&#39;s privacy
        /// </summary>
        /// <remarks>
        /// Updates team&#39;s privacy allowing changing a team from Public (open) to Private (invitation only) and back.  __Minimum server version__: 5.24  ##### Permissions &#x60;manage_team&#x60; permission for the team of the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamPrivacyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        System.Threading.Tasks.Task<Team> UpdateTeamPrivacyAsync(string teamId, UpdateTeamPrivacyRequest updateTeamPrivacyRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update teams&#39;s privacy
        /// </summary>
        /// <remarks>
        /// Updates team&#39;s privacy allowing changing a team from Public (open) to Private (invitation only) and back.  __Minimum server version__: 5.24  ##### Permissions &#x60;manage_team&#x60; permission for the team of the team. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamPrivacyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        System.Threading.Tasks.Task<ApiResponse<Team>> UpdateTeamPrivacyWithHttpInfoAsync(string teamId, UpdateTeamPrivacyRequest updateTeamPrivacyRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set a team&#39;s scheme
        /// </summary>
        /// <remarks>
        /// Set a team&#39;s scheme, more specifically sets the scheme_id value of a team record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.0 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> UpdateTeamSchemeAsync(string teamId, UpdateTeamSchemeRequest updateTeamSchemeRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Set a team&#39;s scheme
        /// </summary>
        /// <remarks>
        /// Set a team&#39;s scheme, more specifically sets the scheme_id value of a team record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.0 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> UpdateTeamSchemeWithHttpInfoAsync(string teamId, UpdateTeamSchemeRequest updateTeamSchemeRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ITeamsApi : ITeamsApiSync, ITeamsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class TeamsApi : IDisposable, ITeamsApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="TeamsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public TeamsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TeamsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public TeamsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="TeamsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public TeamsApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="TeamsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public TeamsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TeamsApi"/> class.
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
        public TeamsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="TeamsApi"/> class using Configuration object.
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
        public TeamsApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="TeamsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public TeamsApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Add user to team Add user to the team by user_id. ##### Permissions Must be authenticated and team be open to add self. For adding another user, authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="addTeamMemberRequest"></param>
        /// <returns>TeamMember</returns>
        public TeamMember AddTeamMember(string teamId, AddTeamMemberRequest addTeamMemberRequest)
        {
            MattermostClient.Net.Client.ApiResponse<TeamMember> localVarResponse = AddTeamMemberWithHttpInfo(teamId, addTeamMemberRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add user to team Add user to the team by user_id. ##### Permissions Must be authenticated and team be open to add self. For adding another user, authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="addTeamMemberRequest"></param>
        /// <returns>ApiResponse of TeamMember</returns>
        public MattermostClient.Net.Client.ApiResponse<TeamMember> AddTeamMemberWithHttpInfo(string teamId, AddTeamMemberRequest addTeamMemberRequest)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->AddTeamMember");

            // verify the required parameter 'addTeamMemberRequest' is set
            if (addTeamMemberRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'addTeamMemberRequest' when calling TeamsApi->AddTeamMember");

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
            localVarRequestOptions.Data = addTeamMemberRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<TeamMember>("/api/v4/teams/{team_id}/members", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddTeamMember", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Add user to team Add user to the team by user_id. ##### Permissions Must be authenticated and team be open to add self. For adding another user, authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="addTeamMemberRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TeamMember</returns>
        public async System.Threading.Tasks.Task<TeamMember> AddTeamMemberAsync(string teamId, AddTeamMemberRequest addTeamMemberRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<TeamMember> localVarResponse = await AddTeamMemberWithHttpInfoAsync(teamId, addTeamMemberRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add user to team Add user to the team by user_id. ##### Permissions Must be authenticated and team be open to add self. For adding another user, authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="addTeamMemberRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TeamMember)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<TeamMember>> AddTeamMemberWithHttpInfoAsync(string teamId, AddTeamMemberRequest addTeamMemberRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->AddTeamMember");

            // verify the required parameter 'addTeamMemberRequest' is set
            if (addTeamMemberRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'addTeamMemberRequest' when calling TeamsApi->AddTeamMember");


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
            localVarRequestOptions.Data = addTeamMemberRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<TeamMember>("/api/v4/teams/{team_id}/members", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddTeamMember", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Add user to team from invite Using either an invite id or hash/data pair from an email invite link, add a user to a team. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="token">Token id from the invitation</param>
        /// <returns>TeamMember</returns>
        public TeamMember AddTeamMemberFromInvite(string token)
        {
            MattermostClient.Net.Client.ApiResponse<TeamMember> localVarResponse = AddTeamMemberFromInviteWithHttpInfo(token);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add user to team from invite Using either an invite id or hash/data pair from an email invite link, add a user to a team. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="token">Token id from the invitation</param>
        /// <returns>ApiResponse of TeamMember</returns>
        public MattermostClient.Net.Client.ApiResponse<TeamMember> AddTeamMemberFromInviteWithHttpInfo(string token)
        {
            // verify the required parameter 'token' is set
            if (token == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'token' when calling TeamsApi->AddTeamMemberFromInvite");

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

            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "token", token));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<TeamMember>("/api/v4/teams/members/invite", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddTeamMemberFromInvite", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Add user to team from invite Using either an invite id or hash/data pair from an email invite link, add a user to a team. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="token">Token id from the invitation</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TeamMember</returns>
        public async System.Threading.Tasks.Task<TeamMember> AddTeamMemberFromInviteAsync(string token, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<TeamMember> localVarResponse = await AddTeamMemberFromInviteWithHttpInfoAsync(token, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add user to team from invite Using either an invite id or hash/data pair from an email invite link, add a user to a team. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="token">Token id from the invitation</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TeamMember)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<TeamMember>> AddTeamMemberFromInviteWithHttpInfoAsync(string token, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'token' is set
            if (token == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'token' when calling TeamsApi->AddTeamMemberFromInvite");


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

            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "token", token));

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<TeamMember>("/api/v4/teams/members/invite", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddTeamMemberFromInvite", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Add multiple users to team Add a number of users to the team by user_id. ##### Permissions Must be authenticated. Authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="teamMember"></param>
        /// <param name="graceful">Instead of aborting the operation if a user cannot be added, return an arrray that will contain both the success and added members and the ones with error, in form of &#x60;[{\&quot;member\&quot;: {...}, \&quot;user_id\&quot;, \&quot;...\&quot;, \&quot;error\&quot;: {...}}]&#x60; (optional)</param>
        /// <returns>List&lt;TeamMember&gt;</returns>
        public List<TeamMember> AddTeamMembers(string teamId, List<TeamMember> teamMember, bool? graceful = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<TeamMember>> localVarResponse = AddTeamMembersWithHttpInfo(teamId, teamMember, graceful);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add multiple users to team Add a number of users to the team by user_id. ##### Permissions Must be authenticated. Authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="teamMember"></param>
        /// <param name="graceful">Instead of aborting the operation if a user cannot be added, return an arrray that will contain both the success and added members and the ones with error, in form of &#x60;[{\&quot;member\&quot;: {...}, \&quot;user_id\&quot;, \&quot;...\&quot;, \&quot;error\&quot;: {...}}]&#x60; (optional)</param>
        /// <returns>ApiResponse of List&lt;TeamMember&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<TeamMember>> AddTeamMembersWithHttpInfo(string teamId, List<TeamMember> teamMember, bool? graceful = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->AddTeamMembers");

            // verify the required parameter 'teamMember' is set
            if (teamMember == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamMember' when calling TeamsApi->AddTeamMembers");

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
            if (graceful != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "graceful", graceful));
            }
            localVarRequestOptions.Data = teamMember;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<TeamMember>>("/api/v4/teams/{team_id}/members/batch", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddTeamMembers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Add multiple users to team Add a number of users to the team by user_id. ##### Permissions Must be authenticated. Authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="teamMember"></param>
        /// <param name="graceful">Instead of aborting the operation if a user cannot be added, return an arrray that will contain both the success and added members and the ones with error, in form of &#x60;[{\&quot;member\&quot;: {...}, \&quot;user_id\&quot;, \&quot;...\&quot;, \&quot;error\&quot;: {...}}]&#x60; (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;TeamMember&gt;</returns>
        public async System.Threading.Tasks.Task<List<TeamMember>> AddTeamMembersAsync(string teamId, List<TeamMember> teamMember, bool? graceful = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<TeamMember>> localVarResponse = await AddTeamMembersWithHttpInfoAsync(teamId, teamMember, graceful, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add multiple users to team Add a number of users to the team by user_id. ##### Permissions Must be authenticated. Authenticated user must have the &#x60;add_user_to_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="teamMember"></param>
        /// <param name="graceful">Instead of aborting the operation if a user cannot be added, return an arrray that will contain both the success and added members and the ones with error, in form of &#x60;[{\&quot;member\&quot;: {...}, \&quot;user_id\&quot;, \&quot;...\&quot;, \&quot;error\&quot;: {...}}]&#x60; (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;TeamMember&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<TeamMember>>> AddTeamMembersWithHttpInfoAsync(string teamId, List<TeamMember> teamMember, bool? graceful = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->AddTeamMembers");

            // verify the required parameter 'teamMember' is set
            if (teamMember == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamMember' when calling TeamsApi->AddTeamMembers");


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
            if (graceful != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "graceful", graceful));
            }
            localVarRequestOptions.Data = teamMember;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<TeamMember>>("/api/v4/teams/{team_id}/members/batch", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddTeamMembers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a team Create a new team on the system. ##### Permissions Must be authenticated and have the &#x60;create_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createTeamRequest">Team that is to be created</param>
        /// <returns>Team</returns>
        public Team CreateTeam(CreateTeamRequest createTeamRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = CreateTeamWithHttpInfo(createTeamRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a team Create a new team on the system. ##### Permissions Must be authenticated and have the &#x60;create_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createTeamRequest">Team that is to be created</param>
        /// <returns>ApiResponse of Team</returns>
        public MattermostClient.Net.Client.ApiResponse<Team> CreateTeamWithHttpInfo(CreateTeamRequest createTeamRequest)
        {
            // verify the required parameter 'createTeamRequest' is set
            if (createTeamRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createTeamRequest' when calling TeamsApi->CreateTeam");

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

            localVarRequestOptions.Data = createTeamRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Team>("/api/v4/teams", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a team Create a new team on the system. ##### Permissions Must be authenticated and have the &#x60;create_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createTeamRequest">Team that is to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        public async System.Threading.Tasks.Task<Team> CreateTeamAsync(CreateTeamRequest createTeamRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = await CreateTeamWithHttpInfoAsync(createTeamRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a team Create a new team on the system. ##### Permissions Must be authenticated and have the &#x60;create_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createTeamRequest">Team that is to be created</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Team>> CreateTeamWithHttpInfoAsync(CreateTeamRequest createTeamRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'createTeamRequest' is set
            if (createTeamRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'createTeamRequest' when calling TeamsApi->CreateTeam");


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

            localVarRequestOptions.Data = createTeamRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Team>("/api/v4/teams", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get teams For regular users only returns open teams. Users with the \&quot;manage_system\&quot; permission will return teams regardless of type. The result is based on query string parameters - page and per_page. ##### Permissions Must be authenticated. \&quot;manage_system\&quot; permission is required to show all teams. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <param name="includeTotalCount">Appends a total count of returned teams inside the response object - ex: &#x60;{ \&quot;teams\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, teams which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <returns>List&lt;Team&gt;</returns>
        public List<Team> GetAllTeams(int? page = default, int? perPage = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Team>> localVarResponse = GetAllTeamsWithHttpInfo(page, perPage, includeTotalCount, excludePolicyConstrained);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get teams For regular users only returns open teams. Users with the \&quot;manage_system\&quot; permission will return teams regardless of type. The result is based on query string parameters - page and per_page. ##### Permissions Must be authenticated. \&quot;manage_system\&quot; permission is required to show all teams. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <param name="includeTotalCount">Appends a total count of returned teams inside the response object - ex: &#x60;{ \&quot;teams\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, teams which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;Team&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Team>> GetAllTeamsWithHttpInfo(int? page = default, int? perPage = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default)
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
            var localVarResponse = this.Client.Get<List<Team>>("/api/v4/teams", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAllTeams", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get teams For regular users only returns open teams. Users with the \&quot;manage_system\&quot; permission will return teams regardless of type. The result is based on query string parameters - page and per_page. ##### Permissions Must be authenticated. \&quot;manage_system\&quot; permission is required to show all teams. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <param name="includeTotalCount">Appends a total count of returned teams inside the response object - ex: &#x60;{ \&quot;teams\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, teams which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Team&gt;</returns>
        public async System.Threading.Tasks.Task<List<Team>> GetAllTeamsAsync(int? page = default, int? perPage = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Team>> localVarResponse = await GetAllTeamsWithHttpInfoAsync(page, perPage, includeTotalCount, excludePolicyConstrained, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get teams For regular users only returns open teams. Users with the \&quot;manage_system\&quot; permission will return teams regardless of type. The result is based on query string parameters - page and per_page. ##### Permissions Must be authenticated. \&quot;manage_system\&quot; permission is required to show all teams. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of teams per page. (optional, default to 60)</param>
        /// <param name="includeTotalCount">Appends a total count of returned teams inside the response object - ex: &#x60;{ \&quot;teams\&quot;: [], \&quot;total_count\&quot; : 0 }&#x60;.       (optional, default to false)</param>
        /// <param name="excludePolicyConstrained">If set to true, teams which are part of a data retention policy will be excluded. The &#x60;sysconsole_read_compliance&#x60; permission is required to use this parameter. __Minimum server version__: 5.35 (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Team&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Team>>> GetAllTeamsWithHttpInfoAsync(int? page = default, int? perPage = default, bool? includeTotalCount = default, bool? excludePolicyConstrained = default, System.Threading.CancellationToken cancellationToken = default)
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Team>>("/api/v4/teams", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetAllTeams", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a team Get a team on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>Team</returns>
        public Team GetTeam(string teamId)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = GetTeamWithHttpInfo(teamId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a team Get a team on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of Team</returns>
        public MattermostClient.Net.Client.ApiResponse<Team> GetTeamWithHttpInfo(string teamId)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->GetTeam");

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
            var localVarResponse = this.Client.Get<Team>("/api/v4/teams/{team_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a team Get a team on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        public async System.Threading.Tasks.Task<Team> GetTeamAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = await GetTeamWithHttpInfoAsync(teamId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a team Get a team on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Team>> GetTeamWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->GetTeam");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<Team>("/api/v4/teams/{team_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a team by name Get a team based on provided name string ##### Permissions Must be authenticated, team type is open and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <returns>Team</returns>
        public Team GetTeamByName(string name)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = GetTeamByNameWithHttpInfo(name);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a team by name Get a team based on provided name string ##### Permissions Must be authenticated, team type is open and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <returns>ApiResponse of Team</returns>
        public MattermostClient.Net.Client.ApiResponse<Team> GetTeamByNameWithHttpInfo(string name)
        {
            // verify the required parameter 'name' is set
            if (name == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'name' when calling TeamsApi->GetTeamByName");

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

            localVarRequestOptions.PathParameters.Add("name", MattermostClient.Net.Client.ClientUtils.ParameterToString(name)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<Team>("/api/v4/teams/name/{name}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamByName", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a team by name Get a team based on provided name string ##### Permissions Must be authenticated, team type is open and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        public async System.Threading.Tasks.Task<Team> GetTeamByNameAsync(string name, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = await GetTeamByNameWithHttpInfoAsync(name, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a team by name Get a team based on provided name string ##### Permissions Must be authenticated, team type is open and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Team>> GetTeamByNameWithHttpInfoAsync(string name, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'name' is set
            if (name == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'name' when calling TeamsApi->GetTeamByName");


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

            localVarRequestOptions.PathParameters.Add("name", MattermostClient.Net.Client.ClientUtils.ParameterToString(name)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<Team>("/api/v4/teams/name/{name}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamByName", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the team icon Get the team icon of the team.  __Minimum server version__: 4.9  ##### Permissions User must be authenticated. In addition, team must be open or the user must have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns></returns>
        public void GetTeamIcon(string teamId)
        {
            GetTeamIconWithHttpInfo(teamId);
        }

        /// <summary>
        /// Get the team icon Get the team icon of the team.  __Minimum server version__: 4.9  ##### Permissions User must be authenticated. In addition, team must be open or the user must have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> GetTeamIconWithHttpInfo(string teamId)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->GetTeamIcon");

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
            var localVarResponse = this.Client.Get<Object>("/api/v4/teams/{team_id}/image", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamIcon", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the team icon Get the team icon of the team.  __Minimum server version__: 4.9  ##### Permissions User must be authenticated. In addition, team must be open or the user must have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task GetTeamIconAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            await GetTeamIconWithHttpInfoAsync(teamId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Get the team icon Get the team icon of the team.  __Minimum server version__: 4.9  ##### Permissions User must be authenticated. In addition, team must be open or the user must have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> GetTeamIconWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->GetTeamIcon");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<Object>("/api/v4/teams/{team_id}/image", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamIcon", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get invite info for a team Get the &#x60;name&#x60;, &#x60;display_name&#x60;, &#x60;description&#x60; and &#x60;id&#x60; for a team from the invite id.  __Minimum server version__: 4.0  ##### Permissions No authentication required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="inviteId">Invite id for a team</param>
        /// <returns>GetTeamInviteInfo200Response</returns>
        public GetTeamInviteInfo200Response GetTeamInviteInfo(string inviteId)
        {
            MattermostClient.Net.Client.ApiResponse<GetTeamInviteInfo200Response> localVarResponse = GetTeamInviteInfoWithHttpInfo(inviteId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get invite info for a team Get the &#x60;name&#x60;, &#x60;display_name&#x60;, &#x60;description&#x60; and &#x60;id&#x60; for a team from the invite id.  __Minimum server version__: 4.0  ##### Permissions No authentication required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="inviteId">Invite id for a team</param>
        /// <returns>ApiResponse of GetTeamInviteInfo200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<GetTeamInviteInfo200Response> GetTeamInviteInfoWithHttpInfo(string inviteId)
        {
            // verify the required parameter 'inviteId' is set
            if (inviteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'inviteId' when calling TeamsApi->GetTeamInviteInfo");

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

            localVarRequestOptions.PathParameters.Add("invite_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(inviteId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<GetTeamInviteInfo200Response>("/api/v4/teams/invite/{invite_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamInviteInfo", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get invite info for a team Get the &#x60;name&#x60;, &#x60;display_name&#x60;, &#x60;description&#x60; and &#x60;id&#x60; for a team from the invite id.  __Minimum server version__: 4.0  ##### Permissions No authentication required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="inviteId">Invite id for a team</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GetTeamInviteInfo200Response</returns>
        public async System.Threading.Tasks.Task<GetTeamInviteInfo200Response> GetTeamInviteInfoAsync(string inviteId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<GetTeamInviteInfo200Response> localVarResponse = await GetTeamInviteInfoWithHttpInfoAsync(inviteId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get invite info for a team Get the &#x60;name&#x60;, &#x60;display_name&#x60;, &#x60;description&#x60; and &#x60;id&#x60; for a team from the invite id.  __Minimum server version__: 4.0  ##### Permissions No authentication required. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="inviteId">Invite id for a team</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GetTeamInviteInfo200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<GetTeamInviteInfo200Response>> GetTeamInviteInfoWithHttpInfoAsync(string inviteId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'inviteId' is set
            if (inviteId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'inviteId' when calling TeamsApi->GetTeamInviteInfo");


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

            localVarRequestOptions.PathParameters.Add("invite_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(inviteId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<GetTeamInviteInfo200Response>("/api/v4/teams/invite/{invite_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamInviteInfo", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a team member Get a team member on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>TeamMember</returns>
        public TeamMember GetTeamMember(string teamId, string userId)
        {
            MattermostClient.Net.Client.ApiResponse<TeamMember> localVarResponse = GetTeamMemberWithHttpInfo(teamId, userId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a team member Get a team member on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of TeamMember</returns>
        public MattermostClient.Net.Client.ApiResponse<TeamMember> GetTeamMemberWithHttpInfo(string teamId, string userId)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->GetTeamMember");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->GetTeamMember");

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
            var localVarResponse = this.Client.Get<TeamMember>("/api/v4/teams/{team_id}/members/{user_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamMember", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a team member Get a team member on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TeamMember</returns>
        public async System.Threading.Tasks.Task<TeamMember> GetTeamMemberAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<TeamMember> localVarResponse = await GetTeamMemberWithHttpInfoAsync(teamId, userId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a team member Get a team member on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TeamMember)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<TeamMember>> GetTeamMemberWithHttpInfoAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->GetTeamMember");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->GetTeamMember");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<TeamMember>("/api/v4/teams/{team_id}/members/{user_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamMember", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get team members Get a page team members list based on query string parameters - team id, page and per page. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="sort">To sort by Username, set to &#39;Username&#39;, otherwise sort is by &#39;UserID&#39; (optional, default to &quot;&quot;)</param>
        /// <param name="excludeDeletedUsers">Excludes deleted users from the results (optional, default to false)</param>
        /// <returns>List&lt;TeamMember&gt;</returns>
        public List<TeamMember> GetTeamMembers(string teamId, int? page = default, int? perPage = default, string? sort = default, bool? excludeDeletedUsers = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<TeamMember>> localVarResponse = GetTeamMembersWithHttpInfo(teamId, page, perPage, sort, excludeDeletedUsers);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get team members Get a page team members list based on query string parameters - team id, page and per page. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="sort">To sort by Username, set to &#39;Username&#39;, otherwise sort is by &#39;UserID&#39; (optional, default to &quot;&quot;)</param>
        /// <param name="excludeDeletedUsers">Excludes deleted users from the results (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;TeamMember&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<TeamMember>> GetTeamMembersWithHttpInfo(string teamId, int? page = default, int? perPage = default, string? sort = default, bool? excludeDeletedUsers = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->GetTeamMembers");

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
            if (sort != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "sort", sort));
            }
            if (excludeDeletedUsers != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_deleted_users", excludeDeletedUsers));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<TeamMember>>("/api/v4/teams/{team_id}/members", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamMembers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get team members Get a page team members list based on query string parameters - team id, page and per page. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="sort">To sort by Username, set to &#39;Username&#39;, otherwise sort is by &#39;UserID&#39; (optional, default to &quot;&quot;)</param>
        /// <param name="excludeDeletedUsers">Excludes deleted users from the results (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;TeamMember&gt;</returns>
        public async System.Threading.Tasks.Task<List<TeamMember>> GetTeamMembersAsync(string teamId, int? page = default, int? perPage = default, string? sort = default, bool? excludeDeletedUsers = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<TeamMember>> localVarResponse = await GetTeamMembersWithHttpInfoAsync(teamId, page, perPage, sort, excludeDeletedUsers, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get team members Get a page team members list based on query string parameters - team id, page and per page. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 60)</param>
        /// <param name="sort">To sort by Username, set to &#39;Username&#39;, otherwise sort is by &#39;UserID&#39; (optional, default to &quot;&quot;)</param>
        /// <param name="excludeDeletedUsers">Excludes deleted users from the results (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;TeamMember&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<TeamMember>>> GetTeamMembersWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, string? sort = default, bool? excludeDeletedUsers = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->GetTeamMembers");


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
            if (sort != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "sort", sort));
            }
            if (excludeDeletedUsers != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_deleted_users", excludeDeletedUsers));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<TeamMember>>("/api/v4/teams/{team_id}/members", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamMembers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get team members by ids Get a list of team members based on a provided array of user ids. ##### Permissions Must have &#x60;view_team&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user ids</param>
        /// <returns>List&lt;TeamMember&gt;</returns>
        public List<TeamMember> GetTeamMembersByIds(string teamId, List<string> requestBody)
        {
            MattermostClient.Net.Client.ApiResponse<List<TeamMember>> localVarResponse = GetTeamMembersByIdsWithHttpInfo(teamId, requestBody);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get team members by ids Get a list of team members based on a provided array of user ids. ##### Permissions Must have &#x60;view_team&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user ids</param>
        /// <returns>ApiResponse of List&lt;TeamMember&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<TeamMember>> GetTeamMembersByIdsWithHttpInfo(string teamId, List<string> requestBody)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->GetTeamMembersByIds");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling TeamsApi->GetTeamMembersByIds");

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
            var localVarResponse = this.Client.Post<List<TeamMember>>("/api/v4/teams/{team_id}/members/ids", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamMembersByIds", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get team members by ids Get a list of team members based on a provided array of user ids. ##### Permissions Must have &#x60;view_team&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user ids</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;TeamMember&gt;</returns>
        public async System.Threading.Tasks.Task<List<TeamMember>> GetTeamMembersByIdsAsync(string teamId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<TeamMember>> localVarResponse = await GetTeamMembersByIdsWithHttpInfoAsync(teamId, requestBody, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get team members by ids Get a list of team members based on a provided array of user ids. ##### Permissions Must have &#x60;view_team&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user ids</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;TeamMember&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<TeamMember>>> GetTeamMembersByIdsWithHttpInfoAsync(string teamId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->GetTeamMembersByIds");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling TeamsApi->GetTeamMembersByIds");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<TeamMember>>("/api/v4/teams/{team_id}/members/ids", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamMembersByIds", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get team members for a user Get a list of team members for a user. Useful for getting the ids of teams the user is on and the roles they have in those teams. ##### Permissions Must be logged in as the user or have the &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>List&lt;TeamMember&gt;</returns>
        public List<TeamMember> GetTeamMembersForUser(string userId)
        {
            MattermostClient.Net.Client.ApiResponse<List<TeamMember>> localVarResponse = GetTeamMembersForUserWithHttpInfo(userId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get team members for a user Get a list of team members for a user. Useful for getting the ids of teams the user is on and the roles they have in those teams. ##### Permissions Must be logged in as the user or have the &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of List&lt;TeamMember&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<TeamMember>> GetTeamMembersForUserWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->GetTeamMembersForUser");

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
            var localVarResponse = this.Client.Get<List<TeamMember>>("/api/v4/users/{user_id}/teams/members", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamMembersForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get team members for a user Get a list of team members for a user. Useful for getting the ids of teams the user is on and the roles they have in those teams. ##### Permissions Must be logged in as the user or have the &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;TeamMember&gt;</returns>
        public async System.Threading.Tasks.Task<List<TeamMember>> GetTeamMembersForUserAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<TeamMember>> localVarResponse = await GetTeamMembersForUserWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get team members for a user Get a list of team members for a user. Useful for getting the ids of teams the user is on and the roles they have in those teams. ##### Permissions Must be logged in as the user or have the &#x60;edit_other_users&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;TeamMember&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<TeamMember>>> GetTeamMembersForUserWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->GetTeamMembersForUser");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<TeamMember>>("/api/v4/users/{user_id}/teams/members", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamMembersForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a team stats Get a team stats on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>TeamStats</returns>
        public TeamStats GetTeamStats(string teamId)
        {
            MattermostClient.Net.Client.ApiResponse<TeamStats> localVarResponse = GetTeamStatsWithHttpInfo(teamId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a team stats Get a team stats on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of TeamStats</returns>
        public MattermostClient.Net.Client.ApiResponse<TeamStats> GetTeamStatsWithHttpInfo(string teamId)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->GetTeamStats");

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
            var localVarResponse = this.Client.Get<TeamStats>("/api/v4/teams/{team_id}/stats", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamStats", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a team stats Get a team stats on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TeamStats</returns>
        public async System.Threading.Tasks.Task<TeamStats> GetTeamStatsAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<TeamStats> localVarResponse = await GetTeamStatsWithHttpInfoAsync(teamId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a team stats Get a team stats on the system. ##### Permissions Must be authenticated and have the &#x60;view_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TeamStats)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<TeamStats>> GetTeamStatsWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->GetTeamStats");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<TeamStats>("/api/v4/teams/{team_id}/stats", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamStats", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get unreads for a team Get the unread mention and message counts for a team for the specified user. ##### Permissions Must be the user or have &#x60;edit_other_users&#x60; permission and have &#x60;view_team&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>TeamUnread</returns>
        public TeamUnread GetTeamUnread(string userId, string teamId)
        {
            MattermostClient.Net.Client.ApiResponse<TeamUnread> localVarResponse = GetTeamUnreadWithHttpInfo(userId, teamId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get unreads for a team Get the unread mention and message counts for a team for the specified user. ##### Permissions Must be the user or have &#x60;edit_other_users&#x60; permission and have &#x60;view_team&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of TeamUnread</returns>
        public MattermostClient.Net.Client.ApiResponse<TeamUnread> GetTeamUnreadWithHttpInfo(string userId, string teamId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->GetTeamUnread");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->GetTeamUnread");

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
            var localVarResponse = this.Client.Get<TeamUnread>("/api/v4/users/{user_id}/teams/{team_id}/unread", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamUnread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get unreads for a team Get the unread mention and message counts for a team for the specified user. ##### Permissions Must be the user or have &#x60;edit_other_users&#x60; permission and have &#x60;view_team&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TeamUnread</returns>
        public async System.Threading.Tasks.Task<TeamUnread> GetTeamUnreadAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<TeamUnread> localVarResponse = await GetTeamUnreadWithHttpInfoAsync(userId, teamId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get unreads for a team Get the unread mention and message counts for a team for the specified user. ##### Permissions Must be the user or have &#x60;edit_other_users&#x60; permission and have &#x60;view_team&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TeamUnread)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<TeamUnread>> GetTeamUnreadWithHttpInfoAsync(string userId, string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->GetTeamUnread");

            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->GetTeamUnread");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<TeamUnread>("/api/v4/users/{user_id}/teams/{team_id}/unread", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamUnread", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a user&#39;s teams Get a list of teams that a user is on. ##### Permissions Must be authenticated as the user or have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>List&lt;Team&gt;</returns>
        public List<Team> GetTeamsForUser(string userId)
        {
            MattermostClient.Net.Client.ApiResponse<List<Team>> localVarResponse = GetTeamsForUserWithHttpInfo(userId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a user&#39;s teams Get a list of teams that a user is on. ##### Permissions Must be authenticated as the user or have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of List&lt;Team&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<Team>> GetTeamsForUserWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->GetTeamsForUser");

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
            var localVarResponse = this.Client.Get<List<Team>>("/api/v4/users/{user_id}/teams", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamsForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a user&#39;s teams Get a list of teams that a user is on. ##### Permissions Must be authenticated as the user or have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Team&gt;</returns>
        public async System.Threading.Tasks.Task<List<Team>> GetTeamsForUserAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<Team>> localVarResponse = await GetTeamsForUserWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a user&#39;s teams Get a list of teams that a user is on. ##### Permissions Must be authenticated as the user or have the &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Team&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<Team>>> GetTeamsForUserWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->GetTeamsForUser");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<Team>>("/api/v4/users/{user_id}/teams", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamsForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get team unreads for a user Get the count for unread messages and mentions in the teams the user is a member of. ##### Permissions Must be logged in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="excludeTeam">Optional team id to be excluded from the results</param>
        /// <param name="includeCollapsedThreads">Boolean to determine whether the collapsed threads should be included or not (optional, default to false)</param>
        /// <returns>List&lt;TeamUnread&gt;</returns>
        public List<TeamUnread> GetTeamsUnreadForUser(string userId, string excludeTeam, bool? includeCollapsedThreads = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<TeamUnread>> localVarResponse = GetTeamsUnreadForUserWithHttpInfo(userId, excludeTeam, includeCollapsedThreads);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get team unreads for a user Get the count for unread messages and mentions in the teams the user is a member of. ##### Permissions Must be logged in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="excludeTeam">Optional team id to be excluded from the results</param>
        /// <param name="includeCollapsedThreads">Boolean to determine whether the collapsed threads should be included or not (optional, default to false)</param>
        /// <returns>ApiResponse of List&lt;TeamUnread&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<TeamUnread>> GetTeamsUnreadForUserWithHttpInfo(string userId, string excludeTeam, bool? includeCollapsedThreads = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->GetTeamsUnreadForUser");

            // verify the required parameter 'excludeTeam' is set
            if (excludeTeam == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'excludeTeam' when calling TeamsApi->GetTeamsUnreadForUser");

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
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_team", excludeTeam));
            if (includeCollapsedThreads != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_collapsed_threads", includeCollapsedThreads));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<TeamUnread>>("/api/v4/users/{user_id}/teams/unread", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamsUnreadForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get team unreads for a user Get the count for unread messages and mentions in the teams the user is a member of. ##### Permissions Must be logged in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="excludeTeam">Optional team id to be excluded from the results</param>
        /// <param name="includeCollapsedThreads">Boolean to determine whether the collapsed threads should be included or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;TeamUnread&gt;</returns>
        public async System.Threading.Tasks.Task<List<TeamUnread>> GetTeamsUnreadForUserAsync(string userId, string excludeTeam, bool? includeCollapsedThreads = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<TeamUnread>> localVarResponse = await GetTeamsUnreadForUserWithHttpInfoAsync(userId, excludeTeam, includeCollapsedThreads, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get team unreads for a user Get the count for unread messages and mentions in the teams the user is a member of. ##### Permissions Must be logged in. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="excludeTeam">Optional team id to be excluded from the results</param>
        /// <param name="includeCollapsedThreads">Boolean to determine whether the collapsed threads should be included or not (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;TeamUnread&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<TeamUnread>>> GetTeamsUnreadForUserWithHttpInfoAsync(string userId, string excludeTeam, bool? includeCollapsedThreads = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->GetTeamsUnreadForUser");

            // verify the required parameter 'excludeTeam' is set
            if (excludeTeam == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'excludeTeam' when calling TeamsApi->GetTeamsUnreadForUser");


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
            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "exclude_team", excludeTeam));
            if (includeCollapsedThreads != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "include_collapsed_threads", includeCollapsedThreads));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<TeamUnread>>("/api/v4/users/{user_id}/teams/unread", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetTeamsUnreadForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Import a Team from other application Import a team into a existing team. Import users, channels, posts, hooks. ##### Permissions Must have &#x60;permission_import_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="file">A file to be uploaded in zip format.</param>
        /// <param name="filesize">The size of the zip file to be imported.</param>
        /// <param name="importFrom">String that defines from which application the team was exported to be imported into Mattermost.</param>
        /// <returns>ImportTeam200Response</returns>
        public ImportTeam200Response ImportTeam(string teamId, FileParameter file, int filesize, string importFrom)
        {
            MattermostClient.Net.Client.ApiResponse<ImportTeam200Response> localVarResponse = ImportTeamWithHttpInfo(teamId, file, filesize, importFrom);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Import a Team from other application Import a team into a existing team. Import users, channels, posts, hooks. ##### Permissions Must have &#x60;permission_import_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="file">A file to be uploaded in zip format.</param>
        /// <param name="filesize">The size of the zip file to be imported.</param>
        /// <param name="importFrom">String that defines from which application the team was exported to be imported into Mattermost.</param>
        /// <returns>ApiResponse of ImportTeam200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<ImportTeam200Response> ImportTeamWithHttpInfo(string teamId, FileParameter file, int filesize, string importFrom)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->ImportTeam");

            // verify the required parameter 'file' is set
            if (file == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'file' when calling TeamsApi->ImportTeam");

            // verify the required parameter 'importFrom' is set
            if (importFrom == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'importFrom' when calling TeamsApi->ImportTeam");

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
            localVarRequestOptions.FileParameters.Add("file", file);
            localVarRequestOptions.FormParameters.Add("filesize", MattermostClient.Net.Client.ClientUtils.ParameterToString(filesize)); // form parameter
            localVarRequestOptions.FormParameters.Add("importFrom", MattermostClient.Net.Client.ClientUtils.ParameterToString(importFrom)); // form parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<ImportTeam200Response>("/api/v4/teams/{team_id}/import", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ImportTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Import a Team from other application Import a team into a existing team. Import users, channels, posts, hooks. ##### Permissions Must have &#x60;permission_import_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="file">A file to be uploaded in zip format.</param>
        /// <param name="filesize">The size of the zip file to be imported.</param>
        /// <param name="importFrom">String that defines from which application the team was exported to be imported into Mattermost.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ImportTeam200Response</returns>
        public async System.Threading.Tasks.Task<ImportTeam200Response> ImportTeamAsync(string teamId, FileParameter file, int filesize, string importFrom, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<ImportTeam200Response> localVarResponse = await ImportTeamWithHttpInfoAsync(teamId, file, filesize, importFrom, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Import a Team from other application Import a team into a existing team. Import users, channels, posts, hooks. ##### Permissions Must have &#x60;permission_import_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="file">A file to be uploaded in zip format.</param>
        /// <param name="filesize">The size of the zip file to be imported.</param>
        /// <param name="importFrom">String that defines from which application the team was exported to be imported into Mattermost.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ImportTeam200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<ImportTeam200Response>> ImportTeamWithHttpInfoAsync(string teamId, FileParameter file, int filesize, string importFrom, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->ImportTeam");

            // verify the required parameter 'file' is set
            if (file == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'file' when calling TeamsApi->ImportTeam");

            // verify the required parameter 'importFrom' is set
            if (importFrom == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'importFrom' when calling TeamsApi->ImportTeam");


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
            localVarRequestOptions.FileParameters.Add("file", file);
            localVarRequestOptions.FormParameters.Add("filesize", MattermostClient.Net.Client.ClientUtils.ParameterToString(filesize)); // form parameter
            localVarRequestOptions.FormParameters.Add("importFrom", MattermostClient.Net.Client.ClientUtils.ParameterToString(importFrom)); // form parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ImportTeam200Response>("/api/v4/teams/{team_id}/import", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ImportTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Invalidate active email invitations Invalidate active email invitations that have not been accepted by the user. ##### Permissions Must have &#x60;sysconsole_write_authentication&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>StatusOK</returns>
        public StatusOK InvalidateEmailInvites()
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = InvalidateEmailInvitesWithHttpInfo();
            return localVarResponse.Data;
        }

        /// <summary>
        /// Invalidate active email invitations Invalidate active email invitations that have not been accepted by the user. ##### Permissions Must have &#x60;sysconsole_write_authentication&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> InvalidateEmailInvitesWithHttpInfo()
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
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/teams/invites/email", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("InvalidateEmailInvites", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Invalidate active email invitations Invalidate active email invitations that have not been accepted by the user. ##### Permissions Must have &#x60;sysconsole_write_authentication&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> InvalidateEmailInvitesAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await InvalidateEmailInvitesWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Invalidate active email invitations Invalidate active email invitations that have not been accepted by the user. ##### Permissions Must have &#x60;sysconsole_write_authentication&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> InvalidateEmailInvitesWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/teams/invites/email", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("InvalidateEmailInvites", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Invite guests to the team by email Invite guests to existing team channels usign the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset.  __Minimum server version__: 5.16  ##### Permissions Must have &#x60;invite_guest&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="inviteGuestsToTeamRequest">Guests invite information</param>
        /// <param name="graceful">If true, returns an array with both successful invites and errors instead of aborting on first error. (optional)</param>
        /// <param name="guestMagicLink">If true, invites guests with magic link (passwordless) authentication. Requires guest magic link feature to be enabled. (optional)</param>
        /// <returns>StatusOK</returns>
        public StatusOK InviteGuestsToTeam(string teamId, InviteGuestsToTeamRequest inviteGuestsToTeamRequest, bool? graceful = default, bool? guestMagicLink = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = InviteGuestsToTeamWithHttpInfo(teamId, inviteGuestsToTeamRequest, graceful, guestMagicLink);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Invite guests to the team by email Invite guests to existing team channels usign the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset.  __Minimum server version__: 5.16  ##### Permissions Must have &#x60;invite_guest&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="inviteGuestsToTeamRequest">Guests invite information</param>
        /// <param name="graceful">If true, returns an array with both successful invites and errors instead of aborting on first error. (optional)</param>
        /// <param name="guestMagicLink">If true, invites guests with magic link (passwordless) authentication. Requires guest magic link feature to be enabled. (optional)</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> InviteGuestsToTeamWithHttpInfo(string teamId, InviteGuestsToTeamRequest inviteGuestsToTeamRequest, bool? graceful = default, bool? guestMagicLink = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->InviteGuestsToTeam");

            // verify the required parameter 'inviteGuestsToTeamRequest' is set
            if (inviteGuestsToTeamRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'inviteGuestsToTeamRequest' when calling TeamsApi->InviteGuestsToTeam");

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
            if (graceful != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "graceful", graceful));
            }
            if (guestMagicLink != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "guest_magic_link", guestMagicLink));
            }
            localVarRequestOptions.Data = inviteGuestsToTeamRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/teams/{team_id}/invite-guests/email", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("InviteGuestsToTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Invite guests to the team by email Invite guests to existing team channels usign the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset.  __Minimum server version__: 5.16  ##### Permissions Must have &#x60;invite_guest&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="inviteGuestsToTeamRequest">Guests invite information</param>
        /// <param name="graceful">If true, returns an array with both successful invites and errors instead of aborting on first error. (optional)</param>
        /// <param name="guestMagicLink">If true, invites guests with magic link (passwordless) authentication. Requires guest magic link feature to be enabled. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> InviteGuestsToTeamAsync(string teamId, InviteGuestsToTeamRequest inviteGuestsToTeamRequest, bool? graceful = default, bool? guestMagicLink = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await InviteGuestsToTeamWithHttpInfoAsync(teamId, inviteGuestsToTeamRequest, graceful, guestMagicLink, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Invite guests to the team by email Invite guests to existing team channels usign the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset.  __Minimum server version__: 5.16  ##### Permissions Must have &#x60;invite_guest&#x60; permission for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="inviteGuestsToTeamRequest">Guests invite information</param>
        /// <param name="graceful">If true, returns an array with both successful invites and errors instead of aborting on first error. (optional)</param>
        /// <param name="guestMagicLink">If true, invites guests with magic link (passwordless) authentication. Requires guest magic link feature to be enabled. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> InviteGuestsToTeamWithHttpInfoAsync(string teamId, InviteGuestsToTeamRequest inviteGuestsToTeamRequest, bool? graceful = default, bool? guestMagicLink = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->InviteGuestsToTeam");

            // verify the required parameter 'inviteGuestsToTeamRequest' is set
            if (inviteGuestsToTeamRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'inviteGuestsToTeamRequest' when calling TeamsApi->InviteGuestsToTeam");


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
            if (graceful != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "graceful", graceful));
            }
            if (guestMagicLink != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "guest_magic_link", guestMagicLink));
            }
            localVarRequestOptions.Data = inviteGuestsToTeamRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/teams/{team_id}/invite-guests/email", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("InviteGuestsToTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Invite users to the team by email Invite users to the existing team using the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset. ##### Permissions Must have &#x60;invite_user&#x60; and &#x60;add_user_to_team&#x60; permissions for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user&#39;s email</param>
        /// <returns>StatusOK</returns>
        public StatusOK InviteUsersToTeam(string teamId, List<string> requestBody)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = InviteUsersToTeamWithHttpInfo(teamId, requestBody);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Invite users to the team by email Invite users to the existing team using the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset. ##### Permissions Must have &#x60;invite_user&#x60; and &#x60;add_user_to_team&#x60; permissions for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user&#39;s email</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> InviteUsersToTeamWithHttpInfo(string teamId, List<string> requestBody)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->InviteUsersToTeam");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling TeamsApi->InviteUsersToTeam");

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
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/teams/{team_id}/invite/email", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("InviteUsersToTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Invite users to the team by email Invite users to the existing team using the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset. ##### Permissions Must have &#x60;invite_user&#x60; and &#x60;add_user_to_team&#x60; permissions for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user&#39;s email</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> InviteUsersToTeamAsync(string teamId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await InviteUsersToTeamWithHttpInfoAsync(teamId, requestBody, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Invite users to the team by email Invite users to the existing team using the user&#39;s email.  The number of emails that can be sent is rate limited to 20 per hour with a burst of 20 emails. If the rate limit exceeds, the error message contains details on when to retry and when the timer will be reset. ##### Permissions Must have &#x60;invite_user&#x60; and &#x60;add_user_to_team&#x60; permissions for the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="requestBody">List of user&#39;s email</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> InviteUsersToTeamWithHttpInfoAsync(string teamId, List<string> requestBody, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->InviteUsersToTeam");

            // verify the required parameter 'requestBody' is set
            if (requestBody == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'requestBody' when calling TeamsApi->InviteUsersToTeam");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/teams/{team_id}/invite/email", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("InviteUsersToTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a team Partially update a team by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchTeamRequest">Team object that is to be updated</param>
        /// <returns>Team</returns>
        public Team PatchTeam(string teamId, PatchTeamRequest patchTeamRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = PatchTeamWithHttpInfo(teamId, patchTeamRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a team Partially update a team by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchTeamRequest">Team object that is to be updated</param>
        /// <returns>ApiResponse of Team</returns>
        public MattermostClient.Net.Client.ApiResponse<Team> PatchTeamWithHttpInfo(string teamId, PatchTeamRequest patchTeamRequest)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->PatchTeam");

            // verify the required parameter 'patchTeamRequest' is set
            if (patchTeamRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchTeamRequest' when calling TeamsApi->PatchTeam");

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
            localVarRequestOptions.Data = patchTeamRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Team>("/api/v4/teams/{team_id}/patch", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a team Partially update a team by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchTeamRequest">Team object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        public async System.Threading.Tasks.Task<Team> PatchTeamAsync(string teamId, PatchTeamRequest patchTeamRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = await PatchTeamWithHttpInfoAsync(teamId, patchTeamRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a team Partially update a team by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="patchTeamRequest">Team object that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Team>> PatchTeamWithHttpInfoAsync(string teamId, PatchTeamRequest patchTeamRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->PatchTeam");

            // verify the required parameter 'patchTeamRequest' is set
            if (patchTeamRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchTeamRequest' when calling TeamsApi->PatchTeam");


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
            localVarRequestOptions.Data = patchTeamRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Team>("/api/v4/teams/{team_id}/patch", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Regenerate the Invite ID from a Team Regenerates the invite ID used in invite links of a team ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>Team</returns>
        public Team RegenerateTeamInviteId(string teamId)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = RegenerateTeamInviteIdWithHttpInfo(teamId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Regenerate the Invite ID from a Team Regenerates the invite ID used in invite links of a team ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of Team</returns>
        public MattermostClient.Net.Client.ApiResponse<Team> RegenerateTeamInviteIdWithHttpInfo(string teamId)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->RegenerateTeamInviteId");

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
            var localVarResponse = this.Client.Post<Team>("/api/v4/teams/{team_id}/regenerate_invite_id", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RegenerateTeamInviteId", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Regenerate the Invite ID from a Team Regenerates the invite ID used in invite links of a team ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        public async System.Threading.Tasks.Task<Team> RegenerateTeamInviteIdAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = await RegenerateTeamInviteIdWithHttpInfoAsync(teamId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Regenerate the Invite ID from a Team Regenerates the invite ID used in invite links of a team ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Team>> RegenerateTeamInviteIdWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->RegenerateTeamInviteId");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<Team>("/api/v4/teams/{team_id}/regenerate_invite_id", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RegenerateTeamInviteId", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Remove the team icon Remove the team icon for the team.  __Minimum server version__: 4.10  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK RemoveTeamIcon(string teamId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = RemoveTeamIconWithHttpInfo(teamId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove the team icon Remove the team icon for the team.  __Minimum server version__: 4.10  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> RemoveTeamIconWithHttpInfo(string teamId)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->RemoveTeamIcon");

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
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/teams/{team_id}/image", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveTeamIcon", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Remove the team icon Remove the team icon for the team.  __Minimum server version__: 4.10  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> RemoveTeamIconAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await RemoveTeamIconWithHttpInfoAsync(teamId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove the team icon Remove the team icon for the team.  __Minimum server version__: 4.10  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> RemoveTeamIconWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->RemoveTeamIcon");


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

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/teams/{team_id}/image", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveTeamIcon", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Remove user from team Delete the team member object for a user, effectively removing them from a team. ##### Permissions Must be logged in as the user or have the &#x60;remove_user_from_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK RemoveTeamMember(string teamId, string userId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = RemoveTeamMemberWithHttpInfo(teamId, userId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove user from team Delete the team member object for a user, effectively removing them from a team. ##### Permissions Must be logged in as the user or have the &#x60;remove_user_from_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> RemoveTeamMemberWithHttpInfo(string teamId, string userId)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->RemoveTeamMember");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->RemoveTeamMember");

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
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/teams/{team_id}/members/{user_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveTeamMember", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Remove user from team Delete the team member object for a user, effectively removing them from a team. ##### Permissions Must be logged in as the user or have the &#x60;remove_user_from_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> RemoveTeamMemberAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await RemoveTeamMemberWithHttpInfoAsync(teamId, userId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove user from team Delete the team member object for a user, effectively removing them from a team. ##### Permissions Must be logged in as the user or have the &#x60;remove_user_from_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> RemoveTeamMemberWithHttpInfoAsync(string teamId, string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->RemoveTeamMember");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->RemoveTeamMember");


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

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/teams/{team_id}/members/{user_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RemoveTeamMember", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restore a team Restore a team that was previously soft deleted.  __Minimum server version__: 5.24  ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>Team</returns>
        public Team RestoreTeam(string teamId)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = RestoreTeamWithHttpInfo(teamId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Restore a team Restore a team that was previously soft deleted.  __Minimum server version__: 5.24  ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <returns>ApiResponse of Team</returns>
        public MattermostClient.Net.Client.ApiResponse<Team> RestoreTeamWithHttpInfo(string teamId)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->RestoreTeam");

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
            var localVarResponse = this.Client.Post<Team>("/api/v4/teams/{team_id}/restore", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestoreTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restore a team Restore a team that was previously soft deleted.  __Minimum server version__: 5.24  ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        public async System.Threading.Tasks.Task<Team> RestoreTeamAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = await RestoreTeamWithHttpInfoAsync(teamId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Restore a team Restore a team that was previously soft deleted.  __Minimum server version__: 5.24  ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Team>> RestoreTeamWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->RestoreTeam");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<Team>("/api/v4/teams/{team_id}/restore", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestoreTeam", localVarResponse);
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
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->SearchFiles");

            // verify the required parameter 'terms' is set
            if (terms == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'terms' when calling TeamsApi->SearchFiles");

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
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->SearchFiles");

            // verify the required parameter 'terms' is set
            if (terms == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'terms' when calling TeamsApi->SearchFiles");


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
        /// Search teams Search teams based on search term and options provided in the request body.  ##### Permissions Logged in user only shows open teams Logged in user with \&quot;manage_system\&quot; permission shows all teams 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTeamsRequest">Search criteria</param>
        /// <returns>SearchTeams200Response</returns>
        public SearchTeams200Response SearchTeams(SearchTeamsRequest searchTeamsRequest)
        {
            MattermostClient.Net.Client.ApiResponse<SearchTeams200Response> localVarResponse = SearchTeamsWithHttpInfo(searchTeamsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search teams Search teams based on search term and options provided in the request body.  ##### Permissions Logged in user only shows open teams Logged in user with \&quot;manage_system\&quot; permission shows all teams 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTeamsRequest">Search criteria</param>
        /// <returns>ApiResponse of SearchTeams200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<SearchTeams200Response> SearchTeamsWithHttpInfo(SearchTeamsRequest searchTeamsRequest)
        {
            // verify the required parameter 'searchTeamsRequest' is set
            if (searchTeamsRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'searchTeamsRequest' when calling TeamsApi->SearchTeams");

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

            localVarRequestOptions.Data = searchTeamsRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<SearchTeams200Response>("/api/v4/teams/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchTeams", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search teams Search teams based on search term and options provided in the request body.  ##### Permissions Logged in user only shows open teams Logged in user with \&quot;manage_system\&quot; permission shows all teams 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTeamsRequest">Search criteria</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchTeams200Response</returns>
        public async System.Threading.Tasks.Task<SearchTeams200Response> SearchTeamsAsync(SearchTeamsRequest searchTeamsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<SearchTeams200Response> localVarResponse = await SearchTeamsWithHttpInfoAsync(searchTeamsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search teams Search teams based on search term and options provided in the request body.  ##### Permissions Logged in user only shows open teams Logged in user with \&quot;manage_system\&quot; permission shows all teams 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchTeamsRequest">Search criteria</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchTeams200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<SearchTeams200Response>> SearchTeamsWithHttpInfoAsync(SearchTeamsRequest searchTeamsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchTeamsRequest' is set
            if (searchTeamsRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'searchTeamsRequest' when calling TeamsApi->SearchTeams");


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

            localVarRequestOptions.Data = searchTeamsRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<SearchTeams200Response>("/api/v4/teams/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchTeams", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Sets the team icon Sets the team icon for the team.  __Minimum server version__: 4.9  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="image">The image to be uploaded</param>
        /// <returns>StatusOK</returns>
        public StatusOK SetTeamIcon(string teamId, FileParameter image)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = SetTeamIconWithHttpInfo(teamId, image);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Sets the team icon Sets the team icon for the team.  __Minimum server version__: 4.9  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="image">The image to be uploaded</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> SetTeamIconWithHttpInfo(string teamId, FileParameter image)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->SetTeamIcon");

            // verify the required parameter 'image' is set
            if (image == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'image' when calling TeamsApi->SetTeamIcon");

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
            localVarRequestOptions.FileParameters.Add("image", image);

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<StatusOK>("/api/v4/teams/{team_id}/image", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetTeamIcon", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Sets the team icon Sets the team icon for the team.  __Minimum server version__: 4.9  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="image">The image to be uploaded</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> SetTeamIconAsync(string teamId, FileParameter image, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await SetTeamIconWithHttpInfoAsync(teamId, image, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Sets the team icon Sets the team icon for the team.  __Minimum server version__: 4.9  ##### Permissions Must be authenticated and have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="image">The image to be uploaded</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> SetTeamIconWithHttpInfoAsync(string teamId, FileParameter image, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->SetTeamIcon");

            // verify the required parameter 'image' is set
            if (image == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'image' when calling TeamsApi->SetTeamIcon");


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
            localVarRequestOptions.FileParameters.Add("image", image);

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<StatusOK>("/api/v4/teams/{team_id}/image", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetTeamIcon", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a team Soft deletes a team, by marking the team as deleted in the database. Soft deleted teams will not be accessible in the user interface.  Optionally use the permanent query parameter to hard delete the team for compliance reasons. As of server version 5.0, to use this feature &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="permanent">Permanently delete the team, to be used for compliance reasons only. As of server version 5.0, &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. (optional, default to false)</param>
        /// <returns>StatusOK</returns>
        public StatusOK SoftDeleteTeam(string teamId, bool? permanent = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = SoftDeleteTeamWithHttpInfo(teamId, permanent);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a team Soft deletes a team, by marking the team as deleted in the database. Soft deleted teams will not be accessible in the user interface.  Optionally use the permanent query parameter to hard delete the team for compliance reasons. As of server version 5.0, to use this feature &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="permanent">Permanently delete the team, to be used for compliance reasons only. As of server version 5.0, &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. (optional, default to false)</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> SoftDeleteTeamWithHttpInfo(string teamId, bool? permanent = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->SoftDeleteTeam");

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
            if (permanent != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "permanent", permanent));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/teams/{team_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SoftDeleteTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a team Soft deletes a team, by marking the team as deleted in the database. Soft deleted teams will not be accessible in the user interface.  Optionally use the permanent query parameter to hard delete the team for compliance reasons. As of server version 5.0, to use this feature &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="permanent">Permanently delete the team, to be used for compliance reasons only. As of server version 5.0, &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> SoftDeleteTeamAsync(string teamId, bool? permanent = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await SoftDeleteTeamWithHttpInfoAsync(teamId, permanent, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a team Soft deletes a team, by marking the team as deleted in the database. Soft deleted teams will not be accessible in the user interface.  Optionally use the permanent query parameter to hard delete the team for compliance reasons. As of server version 5.0, to use this feature &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="permanent">Permanently delete the team, to be used for compliance reasons only. As of server version 5.0, &#x60;ServiceSettings.EnableAPITeamDeletion&#x60; must be set to &#x60;true&#x60; in the server&#39;s configuration. (optional, default to false)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> SoftDeleteTeamWithHttpInfoAsync(string teamId, bool? permanent = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->SoftDeleteTeam");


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
            if (permanent != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "permanent", permanent));
            }

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/teams/{team_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SoftDeleteTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Check if team exists Check if the team exists based on a team name. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <returns>TeamExists</returns>
        public TeamExists TeamExists(string name)
        {
            MattermostClient.Net.Client.ApiResponse<TeamExists> localVarResponse = TeamExistsWithHttpInfo(name);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Check if team exists Check if the team exists based on a team name. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <returns>ApiResponse of TeamExists</returns>
        public MattermostClient.Net.Client.ApiResponse<TeamExists> TeamExistsWithHttpInfo(string name)
        {
            // verify the required parameter 'name' is set
            if (name == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'name' when calling TeamsApi->TeamExists");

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

            localVarRequestOptions.PathParameters.Add("name", MattermostClient.Net.Client.ClientUtils.ParameterToString(name)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<TeamExists>("/api/v4/teams/name/{name}/exists", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("TeamExists", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Check if team exists Check if the team exists based on a team name. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TeamExists</returns>
        public async System.Threading.Tasks.Task<TeamExists> TeamExistsAsync(string name, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<TeamExists> localVarResponse = await TeamExistsWithHttpInfoAsync(name, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Check if team exists Check if the team exists based on a team name. ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">Team Name</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TeamExists)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<TeamExists>> TeamExistsWithHttpInfoAsync(string name, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'name' is set
            if (name == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'name' when calling TeamsApi->TeamExists");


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

            localVarRequestOptions.PathParameters.Add("name", MattermostClient.Net.Client.ClientUtils.ParameterToString(name)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<TeamExists>("/api/v4/teams/name/{name}/exists", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("TeamExists", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Team members minus group members. Get the set of users who are members of the team minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given team.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <returns></returns>
        public void TeamMembersMinusGroupMembers(string teamId, string groupIds, int? page = default, int? perPage = default)
        {
            TeamMembersMinusGroupMembersWithHttpInfo(teamId, groupIds, page, perPage);
        }

        /// <summary>
        /// Team members minus group members. Get the set of users who are members of the team minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given team.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> TeamMembersMinusGroupMembersWithHttpInfo(string teamId, string groupIds, int? page = default, int? perPage = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->TeamMembersMinusGroupMembers");

            // verify the required parameter 'groupIds' is set
            if (groupIds == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupIds' when calling TeamsApi->TeamMembersMinusGroupMembers");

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
            var localVarResponse = this.Client.Get<Object>("/api/v4/teams/{team_id}/members_minus_group_members", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("TeamMembersMinusGroupMembers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Team members minus group members. Get the set of users who are members of the team minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given team.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task TeamMembersMinusGroupMembersAsync(string teamId, string groupIds, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            await TeamMembersMinusGroupMembersWithHttpInfoAsync(teamId, groupIds, page, perPage, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Team members minus group members. Get the set of users who are members of the team minus the set of users who are members of the given groups. Each user object contains an array of group objects representing the group memberships for that user. Each user object contains the boolean fields &#x60;scheme_guest&#x60;, &#x60;scheme_user&#x60;, and &#x60;scheme_admin&#x60; representing the roles that user has for the given team.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.14 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="groupIds">A comma-separated list of group ids.</param>
        /// <param name="page">The page to select. (optional, default to 0)</param>
        /// <param name="perPage">The number of users per page. (optional, default to 0)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> TeamMembersMinusGroupMembersWithHttpInfoAsync(string teamId, string groupIds, int? page = default, int? perPage = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->TeamMembersMinusGroupMembers");

            // verify the required parameter 'groupIds' is set
            if (groupIds == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'groupIds' when calling TeamsApi->TeamMembersMinusGroupMembers");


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

            var localVarResponse = await this.AsynchronousClient.GetAsync<Object>("/api/v4/teams/{team_id}/members_minus_group_members", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("TeamMembersMinusGroupMembers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a team Update a team by providing the team object. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamRequest">Team to update</param>
        /// <returns>Team</returns>
        public Team UpdateTeam(string teamId, UpdateTeamRequest updateTeamRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = UpdateTeamWithHttpInfo(teamId, updateTeamRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a team Update a team by providing the team object. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamRequest">Team to update</param>
        /// <returns>ApiResponse of Team</returns>
        public MattermostClient.Net.Client.ApiResponse<Team> UpdateTeamWithHttpInfo(string teamId, UpdateTeamRequest updateTeamRequest)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->UpdateTeam");

            // verify the required parameter 'updateTeamRequest' is set
            if (updateTeamRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateTeamRequest' when calling TeamsApi->UpdateTeam");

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
            localVarRequestOptions.Data = updateTeamRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Team>("/api/v4/teams/{team_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a team Update a team by providing the team object. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamRequest">Team to update</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        public async System.Threading.Tasks.Task<Team> UpdateTeamAsync(string teamId, UpdateTeamRequest updateTeamRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = await UpdateTeamWithHttpInfoAsync(teamId, updateTeamRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a team Update a team by providing the team object. The fields that can be updated are defined in the request body, all other provided fields will be ignored. ##### Permissions Must have the &#x60;manage_team&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamRequest">Team to update</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Team>> UpdateTeamWithHttpInfoAsync(string teamId, UpdateTeamRequest updateTeamRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->UpdateTeam");

            // verify the required parameter 'updateTeamRequest' is set
            if (updateTeamRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateTeamRequest' when calling TeamsApi->UpdateTeam");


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
            localVarRequestOptions.Data = updateTeamRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Team>("/api/v4/teams/{team_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateTeam", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a team member roles Update a team member roles. Valid team roles are \&quot;team_user\&quot;, \&quot;team_admin\&quot; or both of them. Overwrites any previously assigned team roles. ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited team roles to assign to the user</param>
        /// <returns>StatusOK</returns>
        public StatusOK UpdateTeamMemberRoles(string teamId, string userId, UpdateUserRolesRequest updateUserRolesRequest)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = UpdateTeamMemberRolesWithHttpInfo(teamId, userId, updateUserRolesRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a team member roles Update a team member roles. Valid team roles are \&quot;team_user\&quot;, \&quot;team_admin\&quot; or both of them. Overwrites any previously assigned team roles. ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited team roles to assign to the user</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> UpdateTeamMemberRolesWithHttpInfo(string teamId, string userId, UpdateUserRolesRequest updateUserRolesRequest)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->UpdateTeamMemberRoles");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->UpdateTeamMemberRoles");

            // verify the required parameter 'updateUserRolesRequest' is set
            if (updateUserRolesRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateUserRolesRequest' when calling TeamsApi->UpdateTeamMemberRoles");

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
            localVarRequestOptions.Data = updateUserRolesRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<StatusOK>("/api/v4/teams/{team_id}/members/{user_id}/roles", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateTeamMemberRoles", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a team member roles Update a team member roles. Valid team roles are \&quot;team_user\&quot;, \&quot;team_admin\&quot; or both of them. Overwrites any previously assigned team roles. ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited team roles to assign to the user</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> UpdateTeamMemberRolesAsync(string teamId, string userId, UpdateUserRolesRequest updateUserRolesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await UpdateTeamMemberRolesWithHttpInfoAsync(teamId, userId, updateUserRolesRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a team member roles Update a team member roles. Valid team roles are \&quot;team_user\&quot;, \&quot;team_admin\&quot; or both of them. Overwrites any previously assigned team roles. ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateUserRolesRequest">Space-delimited team roles to assign to the user</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> UpdateTeamMemberRolesWithHttpInfoAsync(string teamId, string userId, UpdateUserRolesRequest updateUserRolesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->UpdateTeamMemberRoles");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->UpdateTeamMemberRoles");

            // verify the required parameter 'updateUserRolesRequest' is set
            if (updateUserRolesRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateUserRolesRequest' when calling TeamsApi->UpdateTeamMemberRoles");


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
            localVarRequestOptions.Data = updateUserRolesRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<StatusOK>("/api/v4/teams/{team_id}/members/{user_id}/roles", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateTeamMemberRoles", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update the scheme-derived roles of a team member. Update a team member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary team member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a team admin.  __Minimum server version__: 5.0  ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <returns>StatusOK</returns>
        public StatusOK UpdateTeamMemberSchemeRoles(string teamId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = UpdateTeamMemberSchemeRolesWithHttpInfo(teamId, userId, updateTeamMemberSchemeRolesRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update the scheme-derived roles of a team member. Update a team member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary team member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a team admin.  __Minimum server version__: 5.0  ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> UpdateTeamMemberSchemeRolesWithHttpInfo(string teamId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->UpdateTeamMemberSchemeRoles");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->UpdateTeamMemberSchemeRoles");

            // verify the required parameter 'updateTeamMemberSchemeRolesRequest' is set
            if (updateTeamMemberSchemeRolesRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateTeamMemberSchemeRolesRequest' when calling TeamsApi->UpdateTeamMemberSchemeRoles");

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
            localVarRequestOptions.Data = updateTeamMemberSchemeRolesRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<StatusOK>("/api/v4/teams/{team_id}/members/{user_id}/schemeRoles", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateTeamMemberSchemeRoles", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update the scheme-derived roles of a team member. Update a team member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary team member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a team admin.  __Minimum server version__: 5.0  ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> UpdateTeamMemberSchemeRolesAsync(string teamId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await UpdateTeamMemberSchemeRolesWithHttpInfoAsync(teamId, userId, updateTeamMemberSchemeRolesRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update the scheme-derived roles of a team member. Update a team member&#39;s scheme_admin/scheme_user properties. Typically this should either be &#x60;scheme_admin&#x3D;false, scheme_user&#x3D;true&#x60; for ordinary team member, or &#x60;scheme_admin&#x3D;true, scheme_user&#x3D;true&#x60; for a team admin.  __Minimum server version__: 5.0  ##### Permissions Must be authenticated and have the &#x60;manage_team_roles&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="userId">User GUID</param>
        /// <param name="updateTeamMemberSchemeRolesRequest">Scheme properties.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> UpdateTeamMemberSchemeRolesWithHttpInfoAsync(string teamId, string userId, UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->UpdateTeamMemberSchemeRoles");

            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling TeamsApi->UpdateTeamMemberSchemeRoles");

            // verify the required parameter 'updateTeamMemberSchemeRolesRequest' is set
            if (updateTeamMemberSchemeRolesRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateTeamMemberSchemeRolesRequest' when calling TeamsApi->UpdateTeamMemberSchemeRoles");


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
            localVarRequestOptions.Data = updateTeamMemberSchemeRolesRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<StatusOK>("/api/v4/teams/{team_id}/members/{user_id}/schemeRoles", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateTeamMemberSchemeRoles", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update teams&#39;s privacy Updates team&#39;s privacy allowing changing a team from Public (open) to Private (invitation only) and back.  __Minimum server version__: 5.24  ##### Permissions &#x60;manage_team&#x60; permission for the team of the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamPrivacyRequest"></param>
        /// <returns>Team</returns>
        public Team UpdateTeamPrivacy(string teamId, UpdateTeamPrivacyRequest updateTeamPrivacyRequest)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = UpdateTeamPrivacyWithHttpInfo(teamId, updateTeamPrivacyRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update teams&#39;s privacy Updates team&#39;s privacy allowing changing a team from Public (open) to Private (invitation only) and back.  __Minimum server version__: 5.24  ##### Permissions &#x60;manage_team&#x60; permission for the team of the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamPrivacyRequest"></param>
        /// <returns>ApiResponse of Team</returns>
        public MattermostClient.Net.Client.ApiResponse<Team> UpdateTeamPrivacyWithHttpInfo(string teamId, UpdateTeamPrivacyRequest updateTeamPrivacyRequest)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->UpdateTeamPrivacy");

            // verify the required parameter 'updateTeamPrivacyRequest' is set
            if (updateTeamPrivacyRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateTeamPrivacyRequest' when calling TeamsApi->UpdateTeamPrivacy");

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
            localVarRequestOptions.Data = updateTeamPrivacyRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Team>("/api/v4/teams/{team_id}/privacy", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateTeamPrivacy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update teams&#39;s privacy Updates team&#39;s privacy allowing changing a team from Public (open) to Private (invitation only) and back.  __Minimum server version__: 5.24  ##### Permissions &#x60;manage_team&#x60; permission for the team of the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamPrivacyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Team</returns>
        public async System.Threading.Tasks.Task<Team> UpdateTeamPrivacyAsync(string teamId, UpdateTeamPrivacyRequest updateTeamPrivacyRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<Team> localVarResponse = await UpdateTeamPrivacyWithHttpInfoAsync(teamId, updateTeamPrivacyRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update teams&#39;s privacy Updates team&#39;s privacy allowing changing a team from Public (open) to Private (invitation only) and back.  __Minimum server version__: 5.24  ##### Permissions &#x60;manage_team&#x60; permission for the team of the team. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamPrivacyRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Team)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Team>> UpdateTeamPrivacyWithHttpInfoAsync(string teamId, UpdateTeamPrivacyRequest updateTeamPrivacyRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->UpdateTeamPrivacy");

            // verify the required parameter 'updateTeamPrivacyRequest' is set
            if (updateTeamPrivacyRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateTeamPrivacyRequest' when calling TeamsApi->UpdateTeamPrivacy");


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
            localVarRequestOptions.Data = updateTeamPrivacyRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Team>("/api/v4/teams/{team_id}/privacy", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateTeamPrivacy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set a team&#39;s scheme Set a team&#39;s scheme, more specifically sets the scheme_id value of a team record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.0 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK UpdateTeamScheme(string teamId, UpdateTeamSchemeRequest updateTeamSchemeRequest)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = UpdateTeamSchemeWithHttpInfo(teamId, updateTeamSchemeRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set a team&#39;s scheme Set a team&#39;s scheme, more specifically sets the scheme_id value of a team record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.0 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> UpdateTeamSchemeWithHttpInfo(string teamId, UpdateTeamSchemeRequest updateTeamSchemeRequest)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->UpdateTeamScheme");

            // verify the required parameter 'updateTeamSchemeRequest' is set
            if (updateTeamSchemeRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateTeamSchemeRequest' when calling TeamsApi->UpdateTeamScheme");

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
            localVarRequestOptions.Data = updateTeamSchemeRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<StatusOK>("/api/v4/teams/{team_id}/scheme", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateTeamScheme", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set a team&#39;s scheme Set a team&#39;s scheme, more specifically sets the scheme_id value of a team record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.0 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> UpdateTeamSchemeAsync(string teamId, UpdateTeamSchemeRequest updateTeamSchemeRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await UpdateTeamSchemeWithHttpInfoAsync(teamId, updateTeamSchemeRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set a team&#39;s scheme Set a team&#39;s scheme, more specifically sets the scheme_id value of a team record.  ##### Permissions Must have &#x60;manage_system&#x60; permission.  __Minimum server version__: 5.0 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">Team GUID</param>
        /// <param name="updateTeamSchemeRequest">Scheme GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> UpdateTeamSchemeWithHttpInfoAsync(string teamId, UpdateTeamSchemeRequest updateTeamSchemeRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling TeamsApi->UpdateTeamScheme");

            // verify the required parameter 'updateTeamSchemeRequest' is set
            if (updateTeamSchemeRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'updateTeamSchemeRequest' when calling TeamsApi->UpdateTeamScheme");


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
            localVarRequestOptions.Data = updateTeamSchemeRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<StatusOK>("/api/v4/teams/{team_id}/scheme", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateTeamScheme", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
