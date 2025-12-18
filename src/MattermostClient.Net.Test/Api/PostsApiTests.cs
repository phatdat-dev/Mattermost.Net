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
    ///  Class for testing PostsApi
    /// </summary>
    /// <remarks>
    /// This file is automatically generated by OpenAPI Generator (https://openapi-generator.tech).
    /// Please update the test case below to test the API endpoint.
    /// </remarks>
    public class PostsApiTests : IDisposable
    {
        private PostsApi instance;

        public PostsApiTests()
        {
            instance = new PostsApi();
        }

        public void Dispose()
        {
            // Cleanup when everything is done.
        }

        /// <summary>
        /// Test an instance of PostsApi
        /// </summary>
        [Fact]
        public void InstanceTest()
        {
            // TODO uncomment below to test 'IsType' PostsApi
            //Assert.IsType<PostsApi>(instance);
        }

        /// <summary>
        /// Test BurnPost
        /// </summary>
        [Fact]
        public void BurnPostTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string postId = null;
            //var response = instance.BurnPost(postId);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test CreatePost
        /// </summary>
        [Fact]
        public void CreatePostTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //CreatePostRequest createPostRequest = null;
            //bool? setOnline = null;
            //var response = instance.CreatePost(createPostRequest, setOnline);
            //Assert.IsType<Post>(response);
        }

        /// <summary>
        /// Test CreatePostEphemeral
        /// </summary>
        [Fact]
        public void CreatePostEphemeralTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //CreatePostEphemeralRequest createPostEphemeralRequest = null;
            //var response = instance.CreatePostEphemeral(createPostEphemeralRequest);
            //Assert.IsType<Post>(response);
        }

        /// <summary>
        /// Test DeleteAcknowledgementForPost
        /// </summary>
        [Fact]
        public void DeleteAcknowledgementForPostTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //string postId = null;
            //var response = instance.DeleteAcknowledgementForPost(userId, postId);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test DeletePost
        /// </summary>
        [Fact]
        public void DeletePostTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string postId = null;
            //var response = instance.DeletePost(postId);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test DoPostAction
        /// </summary>
        [Fact]
        public void DoPostActionTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string postId = null;
            //string actionId = null;
            //var response = instance.DoPostAction(postId, actionId);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test GetFileInfosForPost
        /// </summary>
        [Fact]
        public void GetFileInfosForPostTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string postId = null;
            //bool? includeDeleted = null;
            //var response = instance.GetFileInfosForPost(postId, includeDeleted);
            //Assert.IsType<List<FileInfo>>(response);
        }

        /// <summary>
        /// Test GetFlaggedPostsForUser
        /// </summary>
        [Fact]
        public void GetFlaggedPostsForUserTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //string? teamId = null;
            //string? channelId = null;
            //int? page = null;
            //int? perPage = null;
            //var response = instance.GetFlaggedPostsForUser(userId, teamId, channelId, page, perPage);
            //Assert.IsType<List<PostList>>(response);
        }

        /// <summary>
        /// Test GetPost
        /// </summary>
        [Fact]
        public void GetPostTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string postId = null;
            //bool? includeDeleted = null;
            //var response = instance.GetPost(postId, includeDeleted);
            //Assert.IsType<Post>(response);
        }

        /// <summary>
        /// Test GetPostThread
        /// </summary>
        [Fact]
        public void GetPostThreadTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string postId = null;
            //int? perPage = null;
            //string? fromPost = null;
            //int? fromCreateAt = null;
            //int? fromUpdateAt = null;
            //string? direction = null;
            //bool? skipFetchThreads = null;
            //bool? collapsedThreads = null;
            //bool? collapsedThreadsExtended = null;
            //bool? updatesOnly = null;
            //var response = instance.GetPostThread(postId, perPage, fromPost, fromCreateAt, fromUpdateAt, direction, skipFetchThreads, collapsedThreads, collapsedThreadsExtended, updatesOnly);
            //Assert.IsType<PostList>(response);
        }

        /// <summary>
        /// Test GetPostsAroundLastUnread
        /// </summary>
        [Fact]
        public void GetPostsAroundLastUnreadTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //string channelId = null;
            //int? limitBefore = null;
            //int? limitAfter = null;
            //bool? skipFetchThreads = null;
            //bool? collapsedThreads = null;
            //bool? collapsedThreadsExtended = null;
            //var response = instance.GetPostsAroundLastUnread(userId, channelId, limitBefore, limitAfter, skipFetchThreads, collapsedThreads, collapsedThreadsExtended);
            //Assert.IsType<PostList>(response);
        }

        /// <summary>
        /// Test GetPostsByIds
        /// </summary>
        [Fact]
        public void GetPostsByIdsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //List<string> requestBody = null;
            //var response = instance.GetPostsByIds(requestBody);
            //Assert.IsType<List<Post>>(response);
        }

        /// <summary>
        /// Test GetPostsForChannel
        /// </summary>
        [Fact]
        public void GetPostsForChannelTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string channelId = null;
            //int? page = null;
            //int? perPage = null;
            //int? since = null;
            //string? before = null;
            //string? after = null;
            //bool? includeDeleted = null;
            //var response = instance.GetPostsForChannel(channelId, page, perPage, since, before, after, includeDeleted);
            //Assert.IsType<PostList>(response);
        }

        /// <summary>
        /// Test MoveThread
        /// </summary>
        [Fact]
        public void MoveThreadTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string postId = null;
            //MoveThreadRequest moveThreadRequest = null;
            //var response = instance.MoveThread(postId, moveThreadRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test PatchPost
        /// </summary>
        [Fact]
        public void PatchPostTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string postId = null;
            //PatchPostRequest patchPostRequest = null;
            //var response = instance.PatchPost(postId, patchPostRequest);
            //Assert.IsType<Post>(response);
        }

        /// <summary>
        /// Test PinPost
        /// </summary>
        [Fact]
        public void PinPostTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string postId = null;
            //var response = instance.PinPost(postId);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test RestorePostVersion
        /// </summary>
        [Fact]
        public void RestorePostVersionTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string postId = null;
            //string restoreVersionId = null;
            //var response = instance.RestorePostVersion(postId, restoreVersionId);
            //Assert.IsType<Post>(response);
        }

        /// <summary>
        /// Test RevealPost
        /// </summary>
        [Fact]
        public void RevealPostTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string postId = null;
            //var response = instance.RevealPost(postId);
            //Assert.IsType<Post>(response);
        }

        /// <summary>
        /// Test RewriteMessage
        /// </summary>
        [Fact]
        public void RewriteMessageTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //RewriteMessageRequest rewriteMessageRequest = null;
            //var response = instance.RewriteMessage(rewriteMessageRequest);
            //Assert.IsType<RewriteMessage200Response>(response);
        }

        /// <summary>
        /// Test SaveAcknowledgementForPost
        /// </summary>
        [Fact]
        public void SaveAcknowledgementForPostTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //string postId = null;
            //var response = instance.SaveAcknowledgementForPost(userId, postId);
            //Assert.IsType<PostAcknowledgement>(response);
        }

        /// <summary>
        /// Test SearchPosts
        /// </summary>
        [Fact]
        public void SearchPostsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string teamId = null;
            //SearchPostsRequest searchPostsRequest = null;
            //var response = instance.SearchPosts(teamId, searchPostsRequest);
            //Assert.IsType<PostListWithSearchMatches>(response);
        }

        /// <summary>
        /// Test SetPostReminder
        /// </summary>
        [Fact]
        public void SetPostReminderTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //string postId = null;
            //SetPostReminderRequest setPostReminderRequest = null;
            //var response = instance.SetPostReminder(userId, postId, setPostReminderRequest);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test SetPostUnread
        /// </summary>
        [Fact]
        public void SetPostUnreadTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string userId = null;
            //string postId = null;
            //var response = instance.SetPostUnread(userId, postId);
            //Assert.IsType<ChannelUnreadAt>(response);
        }

        /// <summary>
        /// Test UnpinPost
        /// </summary>
        [Fact]
        public void UnpinPostTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string postId = null;
            //var response = instance.UnpinPost(postId);
            //Assert.IsType<StatusOK>(response);
        }

        /// <summary>
        /// Test UpdatePost
        /// </summary>
        [Fact]
        public void UpdatePostTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //string postId = null;
            //UpdatePostRequest updatePostRequest = null;
            //var response = instance.UpdatePost(postId, updatePostRequest);
            //Assert.IsType<Post>(response);
        }
    }
}
