/*
 * Mattermost API
 *
 * The Mattermost Web Services API enables Mattermost clients and third-party applications to interact with Mattermost servers.  [Official JavaScript and Golang drivers](#/#official-drivers) are available to simplify API integration.  By using this API, you agree to our [terms of service](https://about.mattermost.com/default-terms/).  [Find out more about Mattermost](https://about.mattermost.com/) ## Contents ### Core Concepts * [Schema & Conventions](#/#schema- -conventions) * [Authentication](#/#authentication) * [Rate Limiting](#/#rate-limiting) * [Error Handling](#/#error-handling) * [WebSocket](#/#websocket)    * [Authentication](#/#authentication-1)    * [Websocket Events](#/#websocket-events)    * [Websocket API](#/#websocket-api)  ### Drivers * [Official Drivers](#/#official-drivers) * [Community-built Drivers](#/#community-built-drivers) ### Community * [Support](#/#support) * [Contributing](#/#contributing)  ## Schema & Conventions - All API access is through HTTP(S) requests at `your-mattermost-url/api/v4`. - All request and response bodies are `application/json`. - When using endpoints that require a user id, the string `me` can be used in place of the user id to indicate the action is to be taken for the logged in user. - For all endpoints that implement pagination via the `per_page` parameter:    - Maximum items per page: 200 (requests exceeding this will be silently truncated)    - Default value if a paged API requires a `per_page` parameter and it is not provided: 60  ## Authentication    There are multiple ways to authenticate against the Mattermost API.    All examples assume there is a Mattermost instance running at http://localhost:8065.    ### Session Token    Make an HTTP POST to `your-mattermost-url/api/v4/users/login` with a JSON   body indicating the user's `login_id`, `password` and optionally the MFA   `token`. The `login_id` can be an email, username or an AD/LDAP ID   depending on the system's configuration.    ```bash   curl -i -d '{\"login_id\":\"someone@nowhere.com\",\"password\":\"thisisabadpassword\"}' http://localhost:8065/api/v4/users/login   ```    NOTE: If you're running cURL on windows, you will have to change the single quotes to double quotes, and escape the inner double quotes with backslash, like below:     ```bash   curl -i -d \"{\\\"login_id\\\":\\\"someone@nowhere.com\\\",\\\"password\\\":\\\"thisisabadpassword\\\"}\" http://localhost:8065/api/v4/users/login   ```    If successful, the response will contain a `Token` header and a user object in the body.    ```http   HTTP/1.1 200 OK   Content-Type: application/json   Permissions-Policy:   Referrer-Policy: no-referrer   Token: ckh3t4knu3fzujt76o57f5jo4w   Vary: Origin   Vary: Accept-Encoding   X-Content-Type-Options: nosniff   X-Request-Id: bk3uzm335jr9tnoh4mcsybmmjr   X-Version-Id: 10.6.0.13685270376.215f100adf6ccda09afcaaa84ac4bfbd.true   Date: Fri, 28 Mar 2025 09:33:22 GMT   Content-Length: 796    {{user object as json}}   ```    Include the `Token` as part of the `Authorization` header on your future API requests with the `Bearer` method.    ```bash   curl -i -H 'Authorization: Bearer ckh3t4knu3fzujt76o57f5jo4w' http://localhost:8065/api/v4/users/me   ```   Alternatively, include the `Token` as your `MMAUTHTOKEN` cookie value on you future API requests:    ```bash   curl -i -H 'Cookie: MMAUTHTOKEN=ckh3t4knu3fzujt76o57f5jo4w' http://localhost:8065/api/v4/users/me   ```     You should now be able to access the API as the user you logged in as.     ### Personal Access Tokens    Using [personal access tokens](https://developers.mattermost.com/integrate/reference/personal-access-token/) is very similar to using a session token. The only real difference is that session tokens will expire, while personal access tokens will live until they are manually revoked by the user or an admin.    Just like session tokens, include the personal access token as part of the `Authorization` header in your requests using the `Bearer` method. Assuming our personal access token is `9xuqwrwgstrb3mzrxb83nb357a`, we could use it as shown below.    ```bash   curl -i -H 'Authorization: Bearer 9xuqwrwgstrb3mzrxb83nb357a' http://localhost:8065/api/v4/users/me   ```  ## Rate Limiting   Whenever you make an HTTP request to the Mattermost API you might notice   the following headers included in the response:    ```http   X-Ratelimit-Limit: 10   X-Ratelimit-Remaining: 9   X-Ratelimit-Reset: 1441983590   ```     These headers are telling you your current rate limit status.     | Header                  | Description                                                        |   |:- -- -- -- -- -- -- -- -- -- -- --|:- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --|   | X-Ratelimit-Limit      | The maximum number of requests you can make per second.            |   | X-Ratelimit-Remaining  | The number of requests remaining in the current window.            |   | X-Ratelimit-Reset      | The remaining UTC epoch seconds before the rate limit resets.      |    If you exceed your rate limit for a window you will receive the following error in the body of the response:    ```http   HTTP/1.1 429 Too Many Requests   Date: Tue, 10 Sep 2015 11:20:28 GMT   X-RateLimit-Limit: 10   X-RateLimit-Remaining: 0   X-RateLimit-Reset: 1    limit exceeded   ```  ## Error Handling    All errors will return an appropriate HTTP response code along with the   following JSON body:    ```json   {       \"id\": \"the.error.id\",       \"message\": \"Something went wrong\", // the reason for the error       \"request_id\": \"\", // the ID of the request       \"status_code\": 0, // the HTTP status code       \"is_oauth\": false // whether the error is OAuth specific   }    ```  ## WebSocket  In addition to the HTTP RESTful web service, Mattermost also offers a WebSocket event delivery system and some API functionality.   To connect to the WebSocket follow the standard opening handshake as [defined by the RFC specification](https://tools.ietf.org/html/rfc6455#section-1.3) to the `/api/v4/websocket` endpoint of Mattermost.   ### Authentication    The Mattermost WebSocket can be authenticated using [the standard API authentication methods](/#/#authentication) (by a cookie or with an explicit Authorization header) or through an authentication challenge. If you're authenticating from a browser and have logged in with the Mattermost API, your authentication cookie should already be set. This is how the Mattermost webapp authenticates with the WebSocket.    To authenticate with an authentication challenge, first connect the WebSocket and then send the following JSON over the connection:     ```json   {     \"seq\": 1,     \"action\": \"authentication_challenge\",     \"data\": {       \"token\": \"mattermosttokengoeshere\"     }   }   ```    If successful, you will receive a standard OK response over the WebSocket connection:     ```json   {     \"status\": \"OK\",     \"seq_reply\": 1   }   ```    Once successfully authenticated, the server will pass a `hello` WebSocket event containing server version over the connection.  ### Websocket Events    WebSocket events are primarily used to alert the client to changes in Mattermost, such as delivering new posts or alerting the client that another user is typing in a channel.    Events on the WebSocket will have the form:    ```json   {     \"event\": \"hello\",     \"data\": {       \"server_version\": \"3.6.0.1451.1c38da627ebb4e3635677db6939e9195\"     },     \"broadcast\":{       \"omit_users\": null,       \"user_id\": \"ay5sq51sebfh58ktrce5ijtcwy\",       \"channel_id\": \"\",       \"team_id\": \"\"     },     \"seq\": 0   }   ```    The `event` field indicates the event type, `data` contains any data relevant to the event and `broadcast` contains information about who the event was sent to. For example, the above example has `user_id` set to \"ay5sq51sebfh58ktrce5ijtcwy\" meaning that only the user with that ID received this event broadcast. The `omit_users` field can contain an array of user IDs that were specifically omitted from receiving the event.    The list of Mattermost WebSocket events are:    - added_to_team   - authentication_challenge   - channel_converted   - channel_created   - channel_deleted   - channel_member_updated   - channel_updated   - channel_viewed   - config_changed   - delete_team   - direct_added   - emoji_added   - ephemeral_message   - group_added   - hello   - leave_team   - license_changed   - memberrole_updated   - new_user   - plugin_disabled   - plugin_enabled   - plugin_statuses_changed   - post_deleted   - post_edited   - post_unread   - posted   - preference_changed   - preferences_changed   - preferences_deleted   - reaction_added   - reaction_removed   - response   - role_updated   - status_change   - typing   - update_team   - user_added   - user_removed   - user_role_updated   - user_updated   - dialog_opened   - thread_updated   - thread_follow_changed   - thread_read_changed  ### Websocket API    Mattermost has some basic support for WebSocket APIs. A connected WebSocket can make requests by sending the following over the connection:    ```json   {     \"action\": \"user_typing\",     \"seq\": 2,     \"data\": {       \"channel_id\": \"nhze199c4j87ped4wannrjdt9c\",       \"parent_id\": \"\"     }   }   ```    This is an example of making a `user_typing` request, with the purpose of alerting the server that the connected client has begun typing in a channel or thread. The `action` field indicates what is being requested, and performs a similar duty as the route in a HTTP API. The `data` field is used to add any additional data along with the request. The server supports binary websocket messages as well in case the client has such a requirement.    The `seq` or sequence number is set by the client and should be incremented with every use. It is used to distinguish responses to requests that come down the WebSocket. For example, a standard response to the above request would be:     ```json   {     \"status\": \"OK\",     \"seq_reply\": 2   }   ```    Notice `seq_reply` is 2, matching the `seq` of the original request. Using this a client can distinguish which request the response is meant for.    If there was any information to respond with, it would be encapsulated in a `data` field.    In the case of an error, the response would be:     ```json   {     \"status\": \"FAIL\",     \"seq_reply\": 2,     \"error\": {       \"id\": \"some.error.id.here\",       \"message\": \"Some error message here\"     }   }   ```     The list of WebSocket API actions is:    - user_typing   - get_statuses   - get_statuses_by_ids     To see how these actions work, please refer to either the [Golang WebSocket driver](https://github.com/mattermost/mattermost/blob/master/server/public/model/websocket_client.go) or our [JavaScript WebSocket driver](https://github.com/mattermost/mattermost/blob/master/webapp/platform/client/src/websocket.ts).  ## Drivers   The easiest way to interact with the Mattermost Web Service API is through   a language specific driver.    ### Official Drivers    * Mattermost JavaScript/TypeScript Driver     * [NPM](https://www.npmjs.com/package/@mattermost/client)     * [Source](https://github.com/mattermost/mattermost/tree/master/webapp/platform/client)    * [Mattermost Golang Driver](https://pkg.go.dev/github.com/mattermost/mattermost/server/public/model#Client4)    ### Community-built Drivers    For community-built drivers and API wrappers, see [our app directory](https://mattermost.com/marketplace-category/mattermost-developers-tools/).  ## Support Mattermost core committers work with the community to keep the API documentation up-to-date. If you have questions on API routes not listed in this reference, you can: - [Join the Mattermost community server](https://community.mattermost.com) to ask questions in the Developers channel - Contact us at feedback@mattermost.com  [Bug reports](https://github.com/mattermost/mattermost/issues) in the documentation or the API are also welcome, as are pull requests to fix the issues.  ## Contributing When you have answers to API questions not addressed in our documentation we ask you to consider making a pull request to improve our reference. Small and large changes are all welcome.  We also have [Help Wanted tickets](https://github.com/mattermost/mattermost/issues?q=is%3Aopen+is%3Aissue+label%3AArea%2FAPI) available for community members who would like to help others more easily use the APIs. We acknowledge everyone's contribution in the [release notes of our next version](https://docs.mattermost.com/administration/changelog.html#contributors).  The source code for this API reference is hosted at https://github.com/mattermost/mattermost/tree/master/api. 
 *
 * The version of the OpenAPI document: 4.0.0
 * Generated by: https://github.com/openapitools/openapi-generator.git
 */

using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using Xunit;

using MattermostClient.Net.Client;
using MattermostClient.Net.Api;
// uncomment below to import models
//using MattermostClient.Net.Model;

namespace MattermostClient.Net.Test.Api
{
    /// <summary>
    ///  Class for testing TeamsApi
    /// </summary>
    /// <remarks>
    /// This file is automatically generated by OpenAPI Generator (https://openapi-generator.tech).
    /// Please update the test case below to test the API endpoint.
    /// </remarks>
    public class TeamsApiTests : IDisposable
    {
        private TeamsApi instance;

        public TeamsApiTests()
        {
            instance = new TeamsApi();
        }

        public void Dispose()
        {
            // Cleanup when everything is done.
        }

        /// <summary>
        /// Test an instance of TeamsApi
        /// </summary>
        [Fact]
        public void InstanceTest()
        {
            // TODO uncomment below to test 'IsType' TeamsApi
            //Assert.IsType<TeamsApi>(instance);
        }

        /// <summary>
        /// Test AddTeamMember
        /// </summary>
        [Fact]
        public void AddTeamMemberTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //AddTeamMemberRequest addTeamMemberRequest = null;
            //var response = instance.AddTeamMember(teamId, addTeamMemberRequest);
            //Assert.IsType<TeamMember>(response);
        }

        /// <summary>
        /// Test AddTeamMemberFromInvite
        /// </summary>
        [Fact]
        public void AddTeamMemberFromInviteTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string token = null;
            //var response = instance.AddTeamMemberFromInvite(token);
            //Assert.IsType<TeamMember>(response);
        }

        /// <summary>
        /// Test AddTeamMembers
        /// </summary>
        [Fact]
        public void AddTeamMembersTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //List<TeamMember> teamMember = null;
            //bool? graceful = null;
            //var response = instance.AddTeamMembers(teamId, teamMember, graceful);
            //Assert.IsType<List<TeamMember>>(response);
        }

        /// <summary>
        /// Test CreateTeam
        /// </summary>
        [Fact]
        public void CreateTeamTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //CreateTeamRequest createTeamRequest = null;
            //var response = instance.CreateTeam(createTeamRequest);
            //Assert.IsType<Team>(response);
        }

        /// <summary>
        /// Test GetAllTeams
        /// </summary>
        [Fact]
        public void GetAllTeamsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //int? page = null;
            //int? perPage = null;
            //bool? includeTotalCount = null;
            //bool? excludePolicyConstrained = null;
            //var response = instance.GetAllTeams(page, perPage, includeTotalCount, excludePolicyConstrained);
            //Assert.IsType<List<Team>>(response);
        }

        /// <summary>
        /// Test GetTeam
        /// </summary>
        [Fact]
        public void GetTeamTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //var response = instance.GetTeam(teamId);
            //Assert.IsType<Team>(response);
        }

        /// <summary>
        /// Test GetTeamByName
        /// </summary>
        [Fact]
        public void GetTeamByNameTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string name = null;
            //var response = instance.GetTeamByName(name);
            //Assert.IsType<Team>(response);
        }

        /// <summary>
        /// Test GetTeamIcon
        /// </summary>
        [Fact]
        public void GetTeamIconTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //instance.GetTeamIcon(teamId);
        }

        /// <summary>
        /// Test GetTeamInviteInfo
        /// </summary>
        [Fact]
        public void GetTeamInviteInfoTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string inviteId = null;
            //var response = instance.GetTeamInviteInfo(inviteId);
            //Assert.IsType<GetTeamInviteInfo200Response>(response);
        }

        /// <summary>
        /// Test GetTeamMember
        /// </summary>
        [Fact]
        public void GetTeamMemberTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //string userId = null;
            //var response = instance.GetTeamMember(teamId, userId);
            //Assert.IsType<TeamMember>(response);
        }

        /// <summary>
        /// Test GetTeamMembers
        /// </summary>
        [Fact]
        public void GetTeamMembersTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //int? page = null;
            //int? perPage = null;
            //string? sort = null;
            //bool? excludeDeletedUsers = null;
            //var response = instance.GetTeamMembers(teamId, page, perPage, sort, excludeDeletedUsers);
            //Assert.IsType<List<TeamMember>>(response);
        }

        /// <summary>
        /// Test GetTeamMembersByIds
        /// </summary>
        [Fact]
        public void GetTeamMembersByIdsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //List<string> requestBody = null;
            //var response = instance.GetTeamMembersByIds(teamId, requestBody);
            //Assert.IsType<List<TeamMember>>(response);
        }

        /// <summary>
        /// Test GetTeamMembersForUser
        /// </summary>
        [Fact]
        public void GetTeamMembersForUserTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.GetTeamMembersForUser(userId);
            //Assert.IsType<List<TeamMember>>(response);
        }

        /// <summary>
        /// Test GetTeamStats
        /// </summary>
        [Fact]
        public void GetTeamStatsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //var response = instance.GetTeamStats(teamId);
            //Assert.IsType<TeamStats>(response);
        }

        /// <summary>
        /// Test GetTeamUnread
        /// </summary>
        [Fact]
        public void GetTeamUnreadTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //string teamId = null;
            //var response = instance.GetTeamUnread(userId, teamId);
            //Assert.IsType<TeamUnread>(response);
        }

        /// <summary>
        /// Test GetTeamsForUser
        /// </summary>
        [Fact]
        public void GetTeamsForUserTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.GetTeamsForUser(userId);
            //Assert.IsType<List<Team>>(response);
        }

        /// <summary>
        /// Test GetTeamsUnreadForUser
        /// </summary>
        [Fact]
        public void GetTeamsUnreadForUserTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //string excludeTeam = null;
            //bool? includeCollapsedThreads = null;
            //var response = instance.GetTeamsUnreadForUser(userId, excludeTeam, includeCollapsedThreads);
            //Assert.IsType<List<TeamUnread>>(response);
        }

        /// <summary>
        /// Test ImportTeam
        /// </summary>
        [Fact]
        public void ImportTeamTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //FileParameter file = null;
            //int filesize = null;
            //string importFrom = null;
            //var response = instance.ImportTeam(teamId, file, filesize, importFrom);
            //Assert.IsType<ImportTeam200Response>(response);
        }

        /// <summary>
        /// Test InvalidateEmailInvites
        /// </summary>
        [Fact]
        public void InvalidateEmailInvitesTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //var response = instance.InvalidateEmailInvites();
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test InviteGuestsToTeam
        /// </summary>
        [Fact]
        public void InviteGuestsToTeamTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //InviteGuestsToTeamRequest inviteGuestsToTeamRequest = null;
            //bool? graceful = null;
            //bool? guestMagicLink = null;
            //var response = instance.InviteGuestsToTeam(teamId, inviteGuestsToTeamRequest, graceful, guestMagicLink);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test InviteUsersToTeam
        /// </summary>
        [Fact]
        public void InviteUsersToTeamTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //List<string> requestBody = null;
            //var response = instance.InviteUsersToTeam(teamId, requestBody);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test PatchTeam
        /// </summary>
        [Fact]
        public void PatchTeamTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //PatchTeamRequest patchTeamRequest = null;
            //var response = instance.PatchTeam(teamId, patchTeamRequest);
            //Assert.IsType<Team>(response);
        }

        /// <summary>
        /// Test RegenerateTeamInviteId
        /// </summary>
        [Fact]
        public void RegenerateTeamInviteIdTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //var response = instance.RegenerateTeamInviteId(teamId);
            //Assert.IsType<Team>(response);
        }

        /// <summary>
        /// Test RemoveTeamIcon
        /// </summary>
        [Fact]
        public void RemoveTeamIconTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //var response = instance.RemoveTeamIcon(teamId);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test RemoveTeamMember
        /// </summary>
        [Fact]
        public void RemoveTeamMemberTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //string userId = null;
            //var response = instance.RemoveTeamMember(teamId, userId);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test RestoreTeam
        /// </summary>
        [Fact]
        public void RestoreTeamTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //var response = instance.RestoreTeam(teamId);
            //Assert.IsType<Team>(response);
        }

        /// <summary>
        /// Test SearchFiles
        /// </summary>
        [Fact]
        public void SearchFilesTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //string terms = null;
            //bool isOrSearch = null;
            //int? timeZoneOffset = null;
            //bool? includeDeletedChannels = null;
            //int? page = null;
            //int? perPage = null;
            //var response = instance.SearchFiles(teamId, terms, isOrSearch, timeZoneOffset, includeDeletedChannels, page, perPage);
            //Assert.IsType<FileInfoList>(response);
        }

        /// <summary>
        /// Test SearchTeams
        /// </summary>
        [Fact]
        public void SearchTeamsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //SearchTeamsRequest searchTeamsRequest = null;
            //var response = instance.SearchTeams(searchTeamsRequest);
            //Assert.IsType<SearchTeams200Response>(response);
        }

        /// <summary>
        /// Test SetTeamIcon
        /// </summary>
        [Fact]
        public void SetTeamIconTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //FileParameter image = null;
            //var response = instance.SetTeamIcon(teamId, image);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test SoftDeleteTeam
        /// </summary>
        [Fact]
        public void SoftDeleteTeamTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //bool? permanent = null;
            //var response = instance.SoftDeleteTeam(teamId, permanent);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test TeamExists
        /// </summary>
        [Fact]
        public void TeamExistsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string name = null;
            //var response = instance.TeamExists(name);
            //Assert.IsType<TeamExists>(response);
        }

        /// <summary>
        /// Test TeamMembersMinusGroupMembers
        /// </summary>
        [Fact]
        public void TeamMembersMinusGroupMembersTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //string groupIds = null;
            //int? page = null;
            //int? perPage = null;
            //instance.TeamMembersMinusGroupMembers(teamId, groupIds, page, perPage);
        }

        /// <summary>
        /// Test UpdateTeam
        /// </summary>
        [Fact]
        public void UpdateTeamTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //UpdateTeamRequest updateTeamRequest = null;
            //var response = instance.UpdateTeam(teamId, updateTeamRequest);
            //Assert.IsType<Team>(response);
        }

        /// <summary>
        /// Test UpdateTeamMemberRoles
        /// </summary>
        [Fact]
        public void UpdateTeamMemberRolesTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //string userId = null;
            //UpdateUserRolesRequest updateUserRolesRequest = null;
            //var response = instance.UpdateTeamMemberRoles(teamId, userId, updateUserRolesRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test UpdateTeamMemberSchemeRoles
        /// </summary>
        [Fact]
        public void UpdateTeamMemberSchemeRolesTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //string userId = null;
            //UpdateTeamMemberSchemeRolesRequest updateTeamMemberSchemeRolesRequest = null;
            //var response = instance.UpdateTeamMemberSchemeRoles(teamId, userId, updateTeamMemberSchemeRolesRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test UpdateTeamPrivacy
        /// </summary>
        [Fact]
        public void UpdateTeamPrivacyTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //UpdateTeamPrivacyRequest updateTeamPrivacyRequest = null;
            //var response = instance.UpdateTeamPrivacy(teamId, updateTeamPrivacyRequest);
            //Assert.IsType<Team>(response);
        }

        /// <summary>
        /// Test UpdateTeamScheme
        /// </summary>
        [Fact]
        public void UpdateTeamSchemeTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //UpdateTeamSchemeRequest updateTeamSchemeRequest = null;
            //var response = instance.UpdateTeamScheme(teamId, updateTeamSchemeRequest);
            //Assert.IsType<StatusOK>(response);
        }
    }
}
