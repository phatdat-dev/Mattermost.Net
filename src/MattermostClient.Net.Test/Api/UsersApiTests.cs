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
    ///  Class for testing UsersApi
    /// </summary>
    /// <remarks>
    /// This file is automatically generated by OpenAPI Generator (https://openapi-generator.tech).
    /// Please update the test case below to test the API endpoint.
    /// </remarks>
    public class UsersApiTests : IDisposable
    {
        private UsersApi instance;

        public UsersApiTests()
        {
            instance = new UsersApi();
        }

        public void Dispose()
        {
            // Cleanup when everything is done.
        }

        /// <summary>
        /// Test an instance of UsersApi
        /// </summary>
        [Fact]
        public void InstanceTest()
        {
            // TODO uncomment below to test 'IsType' UsersApi
            //Assert.IsType<UsersApi>(instance);
        }

        /// <summary>
        /// Test AttachDeviceExtraProps
        /// </summary>
        [Fact]
        public void AttachDeviceExtraPropsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //AttachDeviceExtraPropsRequest attachDeviceExtraPropsRequest = null;
            //var response = instance.AttachDeviceExtraProps(attachDeviceExtraPropsRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test AutocompleteUsers
        /// </summary>
        [Fact]
        public void AutocompleteUsersTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string name = null;
            //string? teamId = null;
            //string? channelId = null;
            //int? limit = null;
            //var response = instance.AutocompleteUsers(name, teamId, channelId, limit);
            //Assert.IsType<UserAutocomplete>(response);
        }

        /// <summary>
        /// Test CheckUserMfa
        /// </summary>
        [Fact]
        public void CheckUserMfaTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //CheckUserMfaRequest checkUserMfaRequest = null;
            //var response = instance.CheckUserMfa(checkUserMfaRequest);
            //Assert.IsType<CheckUserMfa200Response>(response);
        }

        /// <summary>
        /// Test ConvertBotToUser
        /// </summary>
        [Fact]
        public void ConvertBotToUserTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string botUserId = null;
            //ConvertBotToUserRequest convertBotToUserRequest = null;
            //bool? setSystemAdmin = null;
            //var response = instance.ConvertBotToUser(botUserId, convertBotToUserRequest, setSystemAdmin);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test ConvertUserToBot
        /// </summary>
        [Fact]
        public void ConvertUserToBotTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.ConvertUserToBot(userId);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test CreateUser
        /// </summary>
        [Fact]
        public void CreateUserTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //CreateUserRequest createUserRequest = null;
            //string? t = null;
            //string? iid = null;
            //var response = instance.CreateUser(createUserRequest, t, iid);
            //Assert.IsType<User>(response);
        }

        /// <summary>
        /// Test CreateUserAccessToken
        /// </summary>
        [Fact]
        public void CreateUserAccessTokenTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //CreateUserAccessTokenRequest createUserAccessTokenRequest = null;
            //var response = instance.CreateUserAccessToken(userId, createUserAccessTokenRequest);
            //Assert.IsType<UserAccessToken>(response);
        }

        /// <summary>
        /// Test DeleteUser
        /// </summary>
        [Fact]
        public void DeleteUserTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.DeleteUser(userId);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test DemoteUserToGuest
        /// </summary>
        [Fact]
        public void DemoteUserToGuestTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.DemoteUserToGuest(userId);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test DisableUserAccessToken
        /// </summary>
        [Fact]
        public void DisableUserAccessTokenTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //DisableUserAccessTokenRequest disableUserAccessTokenRequest = null;
            //var response = instance.DisableUserAccessToken(disableUserAccessTokenRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test EnableUserAccessToken
        /// </summary>
        [Fact]
        public void EnableUserAccessTokenTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //EnableUserAccessTokenRequest enableUserAccessTokenRequest = null;
            //var response = instance.EnableUserAccessToken(enableUserAccessTokenRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test GenerateMfaSecret
        /// </summary>
        [Fact]
        public void GenerateMfaSecretTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.GenerateMfaSecret(userId);
            //Assert.IsType<GenerateMfaSecret200Response>(response);
        }

        /// <summary>
        /// Test GetChannelMembersWithTeamDataForUser
        /// </summary>
        [Fact]
        public void GetChannelMembersWithTeamDataForUserTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //int? page = null;
            //int? perPage = null;
            //var response = instance.GetChannelMembersWithTeamDataForUser(userId, page, perPage);
            //Assert.IsType<List<ChannelMemberWithTeamData>>(response);
        }

        /// <summary>
        /// Test GetDefaultProfileImage
        /// </summary>
        [Fact]
        public void GetDefaultProfileImageTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //instance.GetDefaultProfileImage(userId);
        }

        /// <summary>
        /// Test GetKnownUsers
        /// </summary>
        [Fact]
        public void GetKnownUsersTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //var response = instance.GetKnownUsers();
            //Assert.IsType<List<string>>(response);
        }

        /// <summary>
        /// Test GetLoginType
        /// </summary>
        [Fact]
        public void GetLoginTypeTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //GetLoginTypeRequest getLoginTypeRequest = null;
            //var response = instance.GetLoginType(getLoginTypeRequest);
            //Assert.IsType<GetLoginType200Response>(response);
        }

        /// <summary>
        /// Test GetProfileImage
        /// </summary>
        [Fact]
        public void GetProfileImageTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //decimal? _ = null;
            //instance.GetProfileImage(userId, _);
        }

        /// <summary>
        /// Test GetServerLimits
        /// </summary>
        [Fact]
        public void GetServerLimitsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //var response = instance.GetServerLimits();
            //Assert.IsType<List<ServerLimits>>(response);
        }

        /// <summary>
        /// Test GetSessions
        /// </summary>
        [Fact]
        public void GetSessionsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.GetSessions(userId);
            //Assert.IsType<List<Session>>(response);
        }

        /// <summary>
        /// Test GetTotalUsersStats
        /// </summary>
        [Fact]
        public void GetTotalUsersStatsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //var response = instance.GetTotalUsersStats();
            //Assert.IsType<UsersStats>(response);
        }

        /// <summary>
        /// Test GetTotalUsersStatsFiltered
        /// </summary>
        [Fact]
        public void GetTotalUsersStatsFilteredTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string? inTeam = null;
            //string? inChannel = null;
            //bool? includeDeleted = null;
            //bool? includeBots = null;
            //string? roles = null;
            //string? channelRoles = null;
            //string? teamRoles = null;
            //var response = instance.GetTotalUsersStatsFiltered(inTeam, inChannel, includeDeleted, includeBots, roles, channelRoles, teamRoles);
            //Assert.IsType<UsersStats>(response);
        }

        /// <summary>
        /// Test GetUploadsForUser
        /// </summary>
        [Fact]
        public void GetUploadsForUserTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.GetUploadsForUser(userId);
            //Assert.IsType<List<UploadSession>>(response);
        }

        /// <summary>
        /// Test GetUser
        /// </summary>
        [Fact]
        public void GetUserTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.GetUser(userId);
            //Assert.IsType<User>(response);
        }

        /// <summary>
        /// Test GetUserAccessToken
        /// </summary>
        [Fact]
        public void GetUserAccessTokenTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string tokenId = null;
            //var response = instance.GetUserAccessToken(tokenId);
            //Assert.IsType<UserAccessTokenSanitized>(response);
        }

        /// <summary>
        /// Test GetUserAccessTokens
        /// </summary>
        [Fact]
        public void GetUserAccessTokensTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //int? page = null;
            //int? perPage = null;
            //var response = instance.GetUserAccessTokens(page, perPage);
            //Assert.IsType<List<UserAccessTokenSanitized>>(response);
        }

        /// <summary>
        /// Test GetUserAccessTokensForUser
        /// </summary>
        [Fact]
        public void GetUserAccessTokensForUserTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //int? page = null;
            //int? perPage = null;
            //var response = instance.GetUserAccessTokensForUser(userId, page, perPage);
            //Assert.IsType<List<UserAccessTokenSanitized>>(response);
        }

        /// <summary>
        /// Test GetUserAudits
        /// </summary>
        [Fact]
        public void GetUserAuditsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.GetUserAudits(userId);
            //Assert.IsType<List<Audit>>(response);
        }

        /// <summary>
        /// Test GetUserByEmail
        /// </summary>
        [Fact]
        public void GetUserByEmailTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string email = null;
            //var response = instance.GetUserByEmail(email);
            //Assert.IsType<User>(response);
        }

        /// <summary>
        /// Test GetUserByUsername
        /// </summary>
        [Fact]
        public void GetUserByUsernameTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string username = null;
            //var response = instance.GetUserByUsername(username);
            //Assert.IsType<User>(response);
        }

        /// <summary>
        /// Test GetUserTermsOfService
        /// </summary>
        [Fact]
        public void GetUserTermsOfServiceTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.GetUserTermsOfService(userId);
            //Assert.IsType<UserTermsOfService>(response);
        }

        /// <summary>
        /// Test GetUsers
        /// </summary>
        [Fact]
        public void GetUsersTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //int? page = null;
            //int? perPage = null;
            //string? inTeam = null;
            //string? notInTeam = null;
            //string? inChannel = null;
            //string? notInChannel = null;
            //string? inGroup = null;
            //bool? groupConstrained = null;
            //bool? withoutTeam = null;
            //bool? active = null;
            //bool? inactive = null;
            //string? role = null;
            //string? sort = null;
            //string? roles = null;
            //string? channelRoles = null;
            //string? teamRoles = null;
            //var response = instance.GetUsers(page, perPage, inTeam, notInTeam, inChannel, notInChannel, inGroup, groupConstrained, withoutTeam, active, inactive, role, sort, roles, channelRoles, teamRoles);
            //Assert.IsType<List<User>>(response);
        }

        /// <summary>
        /// Test GetUsersByGroupChannelIds
        /// </summary>
        [Fact]
        public void GetUsersByGroupChannelIdsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //List<string> requestBody = null;
            //var response = instance.GetUsersByGroupChannelIds(requestBody);
            //Assert.IsType<GetUsersByGroupChannelIds200Response>(response);
        }

        /// <summary>
        /// Test GetUsersByIds
        /// </summary>
        [Fact]
        public void GetUsersByIdsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //List<string> requestBody = null;
            //int? since = null;
            //var response = instance.GetUsersByIds(requestBody, since);
            //Assert.IsType<List<User>>(response);
        }

        /// <summary>
        /// Test GetUsersByUsernames
        /// </summary>
        [Fact]
        public void GetUsersByUsernamesTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //List<string> requestBody = null;
            //var response = instance.GetUsersByUsernames(requestBody);
            //Assert.IsType<List<User>>(response);
        }

        /// <summary>
        /// Test GetUsersWithInvalidEmails
        /// </summary>
        [Fact]
        public void GetUsersWithInvalidEmailsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //int? page = null;
            //int? perPage = null;
            //var response = instance.GetUsersWithInvalidEmails(page, perPage);
            //Assert.IsType<List<User>>(response);
        }

        /// <summary>
        /// Test Login
        /// </summary>
        [Fact]
        public void LoginTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //LoginRequest loginRequest = null;
            //var response = instance.Login(loginRequest);
            //Assert.IsType<User>(response);
        }

        /// <summary>
        /// Test LoginByCwsToken
        /// </summary>
        [Fact]
        public void LoginByCwsTokenTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //LoginByCwsTokenRequest loginByCwsTokenRequest = null;
            //instance.LoginByCwsToken(loginByCwsTokenRequest);
        }

        /// <summary>
        /// Test LoginIntune
        /// </summary>
        [Fact]
        public void LoginIntuneTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //IntuneLoginRequest intuneLoginRequest = null;
            //var response = instance.LoginIntune(intuneLoginRequest);
            //Assert.IsType<User>(response);
        }

        /// <summary>
        /// Test LoginSSOCodeExchange
        /// </summary>
        [Fact]
        public void LoginSSOCodeExchangeTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //LoginSSOCodeExchangeRequest loginSSOCodeExchangeRequest = null;
            //var response = instance.LoginSSOCodeExchange(loginSSOCodeExchangeRequest);
            //Assert.IsType<LoginSSOCodeExchange200Response>(response);
        }

        /// <summary>
        /// Test Logout
        /// </summary>
        [Fact]
        public void LogoutTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //var response = instance.Logout();
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test MigrateAuthToLdap
        /// </summary>
        [Fact]
        public void MigrateAuthToLdapTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //MigrateAuthToLdapRequest? migrateAuthToLdapRequest = null;
            //instance.MigrateAuthToLdap(migrateAuthToLdapRequest);
        }

        /// <summary>
        /// Test MigrateAuthToSaml
        /// </summary>
        [Fact]
        public void MigrateAuthToSamlTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //MigrateAuthToSamlRequest? migrateAuthToSamlRequest = null;
            //instance.MigrateAuthToSaml(migrateAuthToSamlRequest);
        }

        /// <summary>
        /// Test PatchUser
        /// </summary>
        [Fact]
        public void PatchUserTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //PatchUserRequest patchUserRequest = null;
            //var response = instance.PatchUser(userId, patchUserRequest);
            //Assert.IsType<User>(response);
        }

        /// <summary>
        /// Test PermanentDeleteAllUsers
        /// </summary>
        [Fact]
        public void PermanentDeleteAllUsersTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //instance.PermanentDeleteAllUsers();
        }

        /// <summary>
        /// Test PromoteGuestToUser
        /// </summary>
        [Fact]
        public void PromoteGuestToUserTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.PromoteGuestToUser(userId);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test PublishUserTyping
        /// </summary>
        [Fact]
        public void PublishUserTypingTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //PublishUserTypingRequest? publishUserTypingRequest = null;
            //instance.PublishUserTyping(userId, publishUserTypingRequest);
        }

        /// <summary>
        /// Test RegisterTermsOfServiceAction
        /// </summary>
        [Fact]
        public void RegisterTermsOfServiceActionTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //RegisterTermsOfServiceActionRequest registerTermsOfServiceActionRequest = null;
            //var response = instance.RegisterTermsOfServiceAction(userId, registerTermsOfServiceActionRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test ResetPassword
        /// </summary>
        [Fact]
        public void ResetPasswordTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //ResetPasswordRequest resetPasswordRequest = null;
            //var response = instance.ResetPassword(resetPasswordRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test ResetPasswordFailedAttempts
        /// </summary>
        [Fact]
        public void ResetPasswordFailedAttemptsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //instance.ResetPasswordFailedAttempts();
        }

        /// <summary>
        /// Test RevokeAllSessions
        /// </summary>
        [Fact]
        public void RevokeAllSessionsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.RevokeAllSessions(userId);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test RevokeSession
        /// </summary>
        [Fact]
        public void RevokeSessionTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //RevokeSessionRequest revokeSessionRequest = null;
            //var response = instance.RevokeSession(userId, revokeSessionRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test RevokeSessionsFromAllUsers
        /// </summary>
        [Fact]
        public void RevokeSessionsFromAllUsersTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //instance.RevokeSessionsFromAllUsers();
        }

        /// <summary>
        /// Test RevokeUserAccessToken
        /// </summary>
        [Fact]
        public void RevokeUserAccessTokenTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //RevokeUserAccessTokenRequest revokeUserAccessTokenRequest = null;
            //var response = instance.RevokeUserAccessToken(revokeUserAccessTokenRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test SearchUserAccessTokens
        /// </summary>
        [Fact]
        public void SearchUserAccessTokensTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //SearchUserAccessTokensRequest searchUserAccessTokensRequest = null;
            //var response = instance.SearchUserAccessTokens(searchUserAccessTokensRequest);
            //Assert.IsType<List<UserAccessTokenSanitized>>(response);
        }

        /// <summary>
        /// Test SearchUsers
        /// </summary>
        [Fact]
        public void SearchUsersTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //SearchUsersRequest searchUsersRequest = null;
            //var response = instance.SearchUsers(searchUsersRequest);
            //Assert.IsType<List<User>>(response);
        }

        /// <summary>
        /// Test SendPasswordResetEmail
        /// </summary>
        [Fact]
        public void SendPasswordResetEmailTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //SendPasswordResetEmailRequest sendPasswordResetEmailRequest = null;
            //var response = instance.SendPasswordResetEmail(sendPasswordResetEmailRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test SendVerificationEmail
        /// </summary>
        [Fact]
        public void SendVerificationEmailTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //SendVerificationEmailRequest sendVerificationEmailRequest = null;
            //var response = instance.SendVerificationEmail(sendVerificationEmailRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test SetDefaultProfileImage
        /// </summary>
        [Fact]
        public void SetDefaultProfileImageTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.SetDefaultProfileImage(userId);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test SetProfileImage
        /// </summary>
        [Fact]
        public void SetProfileImageTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //FileParameter image = null;
            //var response = instance.SetProfileImage(userId, image);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test SwitchAccountType
        /// </summary>
        [Fact]
        public void SwitchAccountTypeTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //SwitchAccountTypeRequest switchAccountTypeRequest = null;
            //var response = instance.SwitchAccountType(switchAccountTypeRequest);
            //Assert.IsType<SwitchAccountType200Response>(response);
        }

        /// <summary>
        /// Test UpdateUser
        /// </summary>
        [Fact]
        public void UpdateUserTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //UpdateUserRequest updateUserRequest = null;
            //var response = instance.UpdateUser(userId, updateUserRequest);
            //Assert.IsType<User>(response);
        }

        /// <summary>
        /// Test UpdateUserActive
        /// </summary>
        [Fact]
        public void UpdateUserActiveTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //UpdateUserActiveRequest updateUserActiveRequest = null;
            //var response = instance.UpdateUserActive(userId, updateUserActiveRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test UpdateUserAuth
        /// </summary>
        [Fact]
        public void UpdateUserAuthTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //UserAuthData userAuthData = null;
            //var response = instance.UpdateUserAuth(userId, userAuthData);
            //Assert.IsType<UserAuthData>(response);
        }

        /// <summary>
        /// Test UpdateUserMfa
        /// </summary>
        [Fact]
        public void UpdateUserMfaTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //UpdateUserMfaRequest updateUserMfaRequest = null;
            //var response = instance.UpdateUserMfa(userId, updateUserMfaRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test UpdateUserPassword
        /// </summary>
        [Fact]
        public void UpdateUserPasswordTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //UpdateUserPasswordRequest updateUserPasswordRequest = null;
            //var response = instance.UpdateUserPassword(userId, updateUserPasswordRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test UpdateUserRoles
        /// </summary>
        [Fact]
        public void UpdateUserRolesTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //UpdateUserRolesRequest updateUserRolesRequest = null;
            //var response = instance.UpdateUserRoles(userId, updateUserRolesRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test VerifyUserEmail
        /// </summary>
        [Fact]
        public void VerifyUserEmailTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //VerifyUserEmailRequest verifyUserEmailRequest = null;
            //var response = instance.VerifyUserEmail(verifyUserEmailRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test VerifyUserEmailWithoutToken
        /// </summary>
        [Fact]
        public void VerifyUserEmailWithoutTokenTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //var response = instance.VerifyUserEmailWithoutToken(userId);
            //Assert.IsType<User>(response);
        }
    }
}
