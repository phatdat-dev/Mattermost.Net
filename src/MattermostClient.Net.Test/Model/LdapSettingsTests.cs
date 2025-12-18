/*
 * Mattermost API
 *
 * The Mattermost Web Services API enables Mattermost clients and third-party applications to interact with Mattermost servers.  [Official JavaScript and Golang drivers](#/#official-drivers) are available to simplify API integration.  By using this API, you agree to our [terms of service](https://about.mattermost.com/default-terms/).  [Find out more about Mattermost](https://about.mattermost.com/) ## Contents ### Core Concepts * [Schema & Conventions](#/#schema- -conventions) * [Authentication](#/#authentication) * [Rate Limiting](#/#rate-limiting) * [Error Handling](#/#error-handling) * [WebSocket](#/#websocket)    * [Authentication](#/#authentication-1)    * [Websocket Events](#/#websocket-events)    * [Websocket API](#/#websocket-api)  ### Drivers * [Official Drivers](#/#official-drivers) * [Community-built Drivers](#/#community-built-drivers) ### Community * [Support](#/#support) * [Contributing](#/#contributing)  ## Schema & Conventions - All API access is through HTTP(S) requests at `your-mattermost-url/api/v4`. - All request and response bodies are `application/json`. - When using endpoints that require a user id, the string `me` can be used in place of the user id to indicate the action is to be taken for the logged in user. - For all endpoints that implement pagination via the `per_page` parameter:    - Maximum items per page: 200 (requests exceeding this will be silently truncated)    - Default value if a paged API requires a `per_page` parameter and it is not provided: 60  ## Authentication    There are multiple ways to authenticate against the Mattermost API.    All examples assume there is a Mattermost instance running at http://localhost:8065.    ### Session Token    Make an HTTP POST to `your-mattermost-url/api/v4/users/login` with a JSON   body indicating the user's `login_id`, `password` and optionally the MFA   `token`. The `login_id` can be an email, username or an AD/LDAP ID   depending on the system's configuration.    ```bash   curl -i -d '{\"login_id\":\"someone@nowhere.com\",\"password\":\"thisisabadpassword\"}' http://localhost:8065/api/v4/users/login   ```    NOTE: If you're running cURL on windows, you will have to change the single quotes to double quotes, and escape the inner double quotes with backslash, like below:     ```bash   curl -i -d \"{\\\"login_id\\\":\\\"someone@nowhere.com\\\",\\\"password\\\":\\\"thisisabadpassword\\\"}\" http://localhost:8065/api/v4/users/login   ```    If successful, the response will contain a `Token` header and a user object in the body.    ```http   HTTP/1.1 200 OK   Content-Type: application/json   Permissions-Policy:   Referrer-Policy: no-referrer   Token: ckh3t4knu3fzujt76o57f5jo4w   Vary: Origin   Vary: Accept-Encoding   X-Content-Type-Options: nosniff   X-Request-Id: bk3uzm335jr9tnoh4mcsybmmjr   X-Version-Id: 10.6.0.13685270376.215f100adf6ccda09afcaaa84ac4bfbd.true   Date: Fri, 28 Mar 2025 09:33:22 GMT   Content-Length: 796    {{user object as json}}   ```    Include the `Token` as part of the `Authorization` header on your future API requests with the `Bearer` method.    ```bash   curl -i -H 'Authorization: Bearer ckh3t4knu3fzujt76o57f5jo4w' http://localhost:8065/api/v4/users/me   ```   Alternatively, include the `Token` as your `MMAUTHTOKEN` cookie value on you future API requests:    ```bash   curl -i -H 'Cookie: MMAUTHTOKEN=ckh3t4knu3fzujt76o57f5jo4w' http://localhost:8065/api/v4/users/me   ```     You should now be able to access the API as the user you logged in as.     ### Personal Access Tokens    Using [personal access tokens](https://developers.mattermost.com/integrate/reference/personal-access-token/) is very similar to using a session token. The only real difference is that session tokens will expire, while personal access tokens will live until they are manually revoked by the user or an admin.    Just like session tokens, include the personal access token as part of the `Authorization` header in your requests using the `Bearer` method. Assuming our personal access token is `9xuqwrwgstrb3mzrxb83nb357a`, we could use it as shown below.    ```bash   curl -i -H 'Authorization: Bearer 9xuqwrwgstrb3mzrxb83nb357a' http://localhost:8065/api/v4/users/me   ```  ## Rate Limiting   Whenever you make an HTTP request to the Mattermost API you might notice   the following headers included in the response:    ```http   X-Ratelimit-Limit: 10   X-Ratelimit-Remaining: 9   X-Ratelimit-Reset: 1441983590   ```     These headers are telling you your current rate limit status.     | Header                  | Description                                                        |   |:- -- -- -- -- -- -- -- -- -- -- --|:- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --|   | X-Ratelimit-Limit      | The maximum number of requests you can make per second.            |   | X-Ratelimit-Remaining  | The number of requests remaining in the current window.            |   | X-Ratelimit-Reset      | The remaining UTC epoch seconds before the rate limit resets.      |    If you exceed your rate limit for a window you will receive the following error in the body of the response:    ```http   HTTP/1.1 429 Too Many Requests   Date: Tue, 10 Sep 2015 11:20:28 GMT   X-RateLimit-Limit: 10   X-RateLimit-Remaining: 0   X-RateLimit-Reset: 1    limit exceeded   ```  ## Error Handling    All errors will return an appropriate HTTP response code along with the   following JSON body:    ```json   {       \"id\": \"the.error.id\",       \"message\": \"Something went wrong\", // the reason for the error       \"request_id\": \"\", // the ID of the request       \"status_code\": 0, // the HTTP status code       \"is_oauth\": false // whether the error is OAuth specific   }    ```  ## WebSocket  In addition to the HTTP RESTful web service, Mattermost also offers a WebSocket event delivery system and some API functionality.   To connect to the WebSocket follow the standard opening handshake as [defined by the RFC specification](https://tools.ietf.org/html/rfc6455#section-1.3) to the `/api/v4/websocket` endpoint of Mattermost.   ### Authentication    The Mattermost WebSocket can be authenticated using [the standard API authentication methods](/#/#authentication) (by a cookie or with an explicit Authorization header) or through an authentication challenge. If you're authenticating from a browser and have logged in with the Mattermost API, your authentication cookie should already be set. This is how the Mattermost webapp authenticates with the WebSocket.    To authenticate with an authentication challenge, first connect the WebSocket and then send the following JSON over the connection:     ```json   {     \"seq\": 1,     \"action\": \"authentication_challenge\",     \"data\": {       \"token\": \"mattermosttokengoeshere\"     }   }   ```    If successful, you will receive a standard OK response over the WebSocket connection:     ```json   {     \"status\": \"OK\",     \"seq_reply\": 1   }   ```    Once successfully authenticated, the server will pass a `hello` WebSocket event containing server version over the connection.  ### Websocket Events    WebSocket events are primarily used to alert the client to changes in Mattermost, such as delivering new posts or alerting the client that another user is typing in a channel.    Events on the WebSocket will have the form:    ```json   {     \"event\": \"hello\",     \"data\": {       \"server_version\": \"3.6.0.1451.1c38da627ebb4e3635677db6939e9195\"     },     \"broadcast\":{       \"omit_users\": null,       \"user_id\": \"ay5sq51sebfh58ktrce5ijtcwy\",       \"channel_id\": \"\",       \"team_id\": \"\"     },     \"seq\": 0   }   ```    The `event` field indicates the event type, `data` contains any data relevant to the event and `broadcast` contains information about who the event was sent to. For example, the above example has `user_id` set to \"ay5sq51sebfh58ktrce5ijtcwy\" meaning that only the user with that ID received this event broadcast. The `omit_users` field can contain an array of user IDs that were specifically omitted from receiving the event.    The list of Mattermost WebSocket events are:    - added_to_team   - authentication_challenge   - channel_converted   - channel_created   - channel_deleted   - channel_member_updated   - channel_updated   - channel_viewed   - config_changed   - delete_team   - direct_added   - emoji_added   - ephemeral_message   - group_added   - hello   - leave_team   - license_changed   - memberrole_updated   - new_user   - plugin_disabled   - plugin_enabled   - plugin_statuses_changed   - post_deleted   - post_edited   - post_unread   - posted   - preference_changed   - preferences_changed   - preferences_deleted   - reaction_added   - reaction_removed   - response   - role_updated   - status_change   - typing   - update_team   - user_added   - user_removed   - user_role_updated   - user_updated   - dialog_opened   - thread_updated   - thread_follow_changed   - thread_read_changed  ### Websocket API    Mattermost has some basic support for WebSocket APIs. A connected WebSocket can make requests by sending the following over the connection:    ```json   {     \"action\": \"user_typing\",     \"seq\": 2,     \"data\": {       \"channel_id\": \"nhze199c4j87ped4wannrjdt9c\",       \"parent_id\": \"\"     }   }   ```    This is an example of making a `user_typing` request, with the purpose of alerting the server that the connected client has begun typing in a channel or thread. The `action` field indicates what is being requested, and performs a similar duty as the route in a HTTP API. The `data` field is used to add any additional data along with the request. The server supports binary websocket messages as well in case the client has such a requirement.    The `seq` or sequence number is set by the client and should be incremented with every use. It is used to distinguish responses to requests that come down the WebSocket. For example, a standard response to the above request would be:     ```json   {     \"status\": \"OK\",     \"seq_reply\": 2   }   ```    Notice `seq_reply` is 2, matching the `seq` of the original request. Using this a client can distinguish which request the response is meant for.    If there was any information to respond with, it would be encapsulated in a `data` field.    In the case of an error, the response would be:     ```json   {     \"status\": \"FAIL\",     \"seq_reply\": 2,     \"error\": {       \"id\": \"some.error.id.here\",       \"message\": \"Some error message here\"     }   }   ```     The list of WebSocket API actions is:    - user_typing   - get_statuses   - get_statuses_by_ids     To see how these actions work, please refer to either the [Golang WebSocket driver](https://github.com/mattermost/mattermost/blob/master/server/public/model/websocket_client.go) or our [JavaScript WebSocket driver](https://github.com/mattermost/mattermost/blob/master/webapp/platform/client/src/websocket.ts).  ## Drivers   The easiest way to interact with the Mattermost Web Service API is through   a language specific driver.    ### Official Drivers    * Mattermost JavaScript/TypeScript Driver     * [NPM](https://www.npmjs.com/package/@mattermost/client)     * [Source](https://github.com/mattermost/mattermost/tree/master/webapp/platform/client)    * [Mattermost Golang Driver](https://pkg.go.dev/github.com/mattermost/mattermost/server/public/model#Client4)    ### Community-built Drivers    For community-built drivers and API wrappers, see [our app directory](https://mattermost.com/marketplace-category/mattermost-developers-tools/).  ## Support Mattermost core committers work with the community to keep the API documentation up-to-date. If you have questions on API routes not listed in this reference, you can: - [Join the Mattermost community server](https://community.mattermost.com) to ask questions in the Developers channel - Contact us at feedback@mattermost.com  [Bug reports](https://github.com/mattermost/mattermost/issues) in the documentation or the API are also welcome, as are pull requests to fix the issues.  ## Contributing When you have answers to API questions not addressed in our documentation we ask you to consider making a pull request to improve our reference. Small and large changes are all welcome.  We also have [Help Wanted tickets](https://github.com/mattermost/mattermost/issues?q=is%3Aopen+is%3Aissue+label%3AArea%2FAPI) available for community members who would like to help others more easily use the APIs. We acknowledge everyone's contribution in the [release notes of our next version](https://docs.mattermost.com/administration/changelog.html#contributors).  The source code for this API reference is hosted at https://github.com/mattermost/mattermost/tree/master/api. 
 *
 * The version of the OpenAPI document: 4.0.0
 * Generated by: https://github.com/openapitools/openapi-generator.git
 */


using Xunit;

using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using MattermostClient.Net.Model;
using MattermostClient.Net.Client;
using System.Reflection;
using Newtonsoft.Json;

namespace MattermostClient.Net.Test.Model
{
    /// <summary>
    ///  Class for testing LdapSettings
    /// </summary>
    /// <remarks>
    /// This file is automatically generated by OpenAPI Generator (https://openapi-generator.tech).
    /// Please update the test case below to test the model.
    /// </remarks>
    public class LdapSettingsTests : IDisposable
    {
        // TODO uncomment below to declare an instance variable for LdapSettings
        //private LdapSettings instance;

        public LdapSettingsTests()
        {
            // TODO uncomment below to create an instance of LdapSettings
            //instance = new LdapSettings();
        }

        public void Dispose()
        {
            // Cleanup when everything is done.
        }

        /// <summary>
        /// Test an instance of LdapSettings
        /// </summary>
        [Fact]
        public void LdapSettingsInstanceTest()
        {
            // TODO uncomment below to test "IsType" LdapSettings
            //Assert.IsType<LdapSettings>(instance);
        }

        /// <summary>
        /// Test the property 'Enable'
        /// </summary>
        [Fact]
        public void EnableTest()
        {
            // TODO unit test for the property 'Enable'
        }

        /// <summary>
        /// Test the property 'EnableSync'
        /// </summary>
        [Fact]
        public void EnableSyncTest()
        {
            // TODO unit test for the property 'EnableSync'
        }

        /// <summary>
        /// Test the property 'LdapServer'
        /// </summary>
        [Fact]
        public void LdapServerTest()
        {
            // TODO unit test for the property 'LdapServer'
        }

        /// <summary>
        /// Test the property 'LdapPort'
        /// </summary>
        [Fact]
        public void LdapPortTest()
        {
            // TODO unit test for the property 'LdapPort'
        }

        /// <summary>
        /// Test the property 'ConnectionSecurity'
        /// </summary>
        [Fact]
        public void ConnectionSecurityTest()
        {
            // TODO unit test for the property 'ConnectionSecurity'
        }

        /// <summary>
        /// Test the property 'BaseDN'
        /// </summary>
        [Fact]
        public void BaseDNTest()
        {
            // TODO unit test for the property 'BaseDN'
        }

        /// <summary>
        /// Test the property 'BindUsername'
        /// </summary>
        [Fact]
        public void BindUsernameTest()
        {
            // TODO unit test for the property 'BindUsername'
        }

        /// <summary>
        /// Test the property 'BindPassword'
        /// </summary>
        [Fact]
        public void BindPasswordTest()
        {
            // TODO unit test for the property 'BindPassword'
        }

        /// <summary>
        /// Test the property 'MaximumLoginAttempts'
        /// </summary>
        [Fact]
        public void MaximumLoginAttemptsTest()
        {
            // TODO unit test for the property 'MaximumLoginAttempts'
        }

        /// <summary>
        /// Test the property 'UserFilter'
        /// </summary>
        [Fact]
        public void UserFilterTest()
        {
            // TODO unit test for the property 'UserFilter'
        }

        /// <summary>
        /// Test the property 'GroupFilter'
        /// </summary>
        [Fact]
        public void GroupFilterTest()
        {
            // TODO unit test for the property 'GroupFilter'
        }

        /// <summary>
        /// Test the property 'GuestFilter'
        /// </summary>
        [Fact]
        public void GuestFilterTest()
        {
            // TODO unit test for the property 'GuestFilter'
        }

        /// <summary>
        /// Test the property 'EnableAdminFilter'
        /// </summary>
        [Fact]
        public void EnableAdminFilterTest()
        {
            // TODO unit test for the property 'EnableAdminFilter'
        }

        /// <summary>
        /// Test the property 'AdminFilter'
        /// </summary>
        [Fact]
        public void AdminFilterTest()
        {
            // TODO unit test for the property 'AdminFilter'
        }

        /// <summary>
        /// Test the property 'GroupDisplayNameAttribute'
        /// </summary>
        [Fact]
        public void GroupDisplayNameAttributeTest()
        {
            // TODO unit test for the property 'GroupDisplayNameAttribute'
        }

        /// <summary>
        /// Test the property 'GroupIdAttribute'
        /// </summary>
        [Fact]
        public void GroupIdAttributeTest()
        {
            // TODO unit test for the property 'GroupIdAttribute'
        }

        /// <summary>
        /// Test the property 'FirstNameAttribute'
        /// </summary>
        [Fact]
        public void FirstNameAttributeTest()
        {
            // TODO unit test for the property 'FirstNameAttribute'
        }

        /// <summary>
        /// Test the property 'LastNameAttribute'
        /// </summary>
        [Fact]
        public void LastNameAttributeTest()
        {
            // TODO unit test for the property 'LastNameAttribute'
        }

        /// <summary>
        /// Test the property 'EmailAttribute'
        /// </summary>
        [Fact]
        public void EmailAttributeTest()
        {
            // TODO unit test for the property 'EmailAttribute'
        }

        /// <summary>
        /// Test the property 'UsernameAttribute'
        /// </summary>
        [Fact]
        public void UsernameAttributeTest()
        {
            // TODO unit test for the property 'UsernameAttribute'
        }

        /// <summary>
        /// Test the property 'NicknameAttribute'
        /// </summary>
        [Fact]
        public void NicknameAttributeTest()
        {
            // TODO unit test for the property 'NicknameAttribute'
        }

        /// <summary>
        /// Test the property 'IdAttribute'
        /// </summary>
        [Fact]
        public void IdAttributeTest()
        {
            // TODO unit test for the property 'IdAttribute'
        }

        /// <summary>
        /// Test the property 'PositionAttribute'
        /// </summary>
        [Fact]
        public void PositionAttributeTest()
        {
            // TODO unit test for the property 'PositionAttribute'
        }

        /// <summary>
        /// Test the property 'LoginIdAttribute'
        /// </summary>
        [Fact]
        public void LoginIdAttributeTest()
        {
            // TODO unit test for the property 'LoginIdAttribute'
        }

        /// <summary>
        /// Test the property 'PictureAttribute'
        /// </summary>
        [Fact]
        public void PictureAttributeTest()
        {
            // TODO unit test for the property 'PictureAttribute'
        }

        /// <summary>
        /// Test the property 'SyncIntervalMinutes'
        /// </summary>
        [Fact]
        public void SyncIntervalMinutesTest()
        {
            // TODO unit test for the property 'SyncIntervalMinutes'
        }

        /// <summary>
        /// Test the property 'SkipCertificateVerification'
        /// </summary>
        [Fact]
        public void SkipCertificateVerificationTest()
        {
            // TODO unit test for the property 'SkipCertificateVerification'
        }

        /// <summary>
        /// Test the property 'PublicCertificateFile'
        /// </summary>
        [Fact]
        public void PublicCertificateFileTest()
        {
            // TODO unit test for the property 'PublicCertificateFile'
        }

        /// <summary>
        /// Test the property 'PrivateKeyFile'
        /// </summary>
        [Fact]
        public void PrivateKeyFileTest()
        {
            // TODO unit test for the property 'PrivateKeyFile'
        }

        /// <summary>
        /// Test the property 'QueryTimeout'
        /// </summary>
        [Fact]
        public void QueryTimeoutTest()
        {
            // TODO unit test for the property 'QueryTimeout'
        }

        /// <summary>
        /// Test the property 'MaxPageSize'
        /// </summary>
        [Fact]
        public void MaxPageSizeTest()
        {
            // TODO unit test for the property 'MaxPageSize'
        }

        /// <summary>
        /// Test the property 'LoginFieldName'
        /// </summary>
        [Fact]
        public void LoginFieldNameTest()
        {
            // TODO unit test for the property 'LoginFieldName'
        }

        /// <summary>
        /// Test the property 'LoginButtonColor'
        /// </summary>
        [Fact]
        public void LoginButtonColorTest()
        {
            // TODO unit test for the property 'LoginButtonColor'
        }

        /// <summary>
        /// Test the property 'LoginButtonBorderColor'
        /// </summary>
        [Fact]
        public void LoginButtonBorderColorTest()
        {
            // TODO unit test for the property 'LoginButtonBorderColor'
        }

        /// <summary>
        /// Test the property 'LoginButtonTextColor'
        /// </summary>
        [Fact]
        public void LoginButtonTextColorTest()
        {
            // TODO unit test for the property 'LoginButtonTextColor'
        }
    }
}
