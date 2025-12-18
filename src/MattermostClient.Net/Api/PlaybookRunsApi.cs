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
    public interface IPlaybookRunsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Add an item to a playbook run&#39;s checklist
        /// </summary>
        /// <remarks>
        /// The most common pattern to add a new item is to only send its title as the request payload. By default, it is an open item, with no assignee and no slash command.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="addChecklistItemRequest">Checklist item payload. (optional)</param>
        /// <returns></returns>
        void AddChecklistItem(string id, int checklist, AddChecklistItemRequest? addChecklistItemRequest = default);

        /// <summary>
        /// Add an item to a playbook run&#39;s checklist
        /// </summary>
        /// <remarks>
        /// The most common pattern to add a new item is to only send its title as the request payload. By default, it is an open item, with no assignee and no slash command.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="addChecklistItemRequest">Checklist item payload. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> AddChecklistItemWithHttpInfo(string id, int checklist, AddChecklistItemRequest? addChecklistItemRequest = default);
        /// <summary>
        /// Update playbook run owner
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose owner will be changed.</param>
        /// <param name="changeOwnerRequest">Payload to change the playbook run&#39;s owner. (optional)</param>
        /// <returns></returns>
        void ChangeOwner(string id, ChangeOwnerRequest? changeOwnerRequest = default);

        /// <summary>
        /// Update playbook run owner
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose owner will be changed.</param>
        /// <param name="changeOwnerRequest">Payload to change the playbook run&#39;s owner. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> ChangeOwnerWithHttpInfo(string id, ChangeOwnerRequest? changeOwnerRequest = default);
        /// <summary>
        /// Create a new playbook run
        /// </summary>
        /// <remarks>
        /// Create a new playbook run in a team, using a playbook as template, with a specific name and a specific owner.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPlaybookRunFromPostRequest">Playbook run payload. (optional)</param>
        /// <returns>PlaybookRun</returns>
        PlaybookRun CreatePlaybookRunFromPost(CreatePlaybookRunFromPostRequest? createPlaybookRunFromPostRequest = default);

        /// <summary>
        /// Create a new playbook run
        /// </summary>
        /// <remarks>
        /// Create a new playbook run in a team, using a playbook as template, with a specific name and a specific owner.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPlaybookRunFromPostRequest">Playbook run payload. (optional)</param>
        /// <returns>ApiResponse of PlaybookRun</returns>
        ApiResponse<PlaybookRun> CreatePlaybookRunFromPostWithHttpInfo(CreatePlaybookRunFromPostRequest? createPlaybookRunFromPostRequest = default);
        /// <summary>
        /// End a playbook run
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to end.</param>
        /// <returns></returns>
        void EndPlaybookRun(string id);

        /// <summary>
        /// End a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to end.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> EndPlaybookRunWithHttpInfo(string id);
        /// <summary>
        /// Finish a playbook
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to finish.</param>
        /// <returns></returns>
        void Finish(string id);

        /// <summary>
        /// Finish a playbook
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to finish.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> FinishWithHttpInfo(string id);
        /// <summary>
        /// Get playbook run channels
        /// </summary>
        /// <remarks>
        /// Get all channels associated with a playbook run, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team, or owner ID.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="sort">Field to sort the returned channels by, according to their playbook run. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs associated to the channels. (optional, default to desc)</param>
        /// <param name="status">The returned list will contain only the channels whose playbook run has this status. (optional, default to all)</param>
        /// <param name="ownerUserId">The returned list will contain only the channels whose playbook run is commanded by this user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the channels associated to a playbook run whose name contains the search term. (optional)</param>
        /// <param name="participantId">The returned list will contain only the channels associated to a playbook run for which the given user is a participant. (optional)</param>
        /// <returns>List&lt;string&gt;</returns>
        List<string> GetChannels(string teamId, string? sort = default, string? direction = default, string? status = default, string? ownerUserId = default, string? searchTerm = default, string? participantId = default);

        /// <summary>
        /// Get playbook run channels
        /// </summary>
        /// <remarks>
        /// Get all channels associated with a playbook run, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team, or owner ID.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="sort">Field to sort the returned channels by, according to their playbook run. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs associated to the channels. (optional, default to desc)</param>
        /// <param name="status">The returned list will contain only the channels whose playbook run has this status. (optional, default to all)</param>
        /// <param name="ownerUserId">The returned list will contain only the channels whose playbook run is commanded by this user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the channels associated to a playbook run whose name contains the search term. (optional)</param>
        /// <param name="participantId">The returned list will contain only the channels associated to a playbook run for which the given user is a participant. (optional)</param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        ApiResponse<List<string>> GetChannelsWithHttpInfo(string teamId, string? sort = default, string? direction = default, string? status = default, string? ownerUserId = default, string? searchTerm = default, string? participantId = default);
        /// <summary>
        /// Get all owners
        /// </summary>
        /// <remarks>
        /// Get the owners of all playbook runs, filtered by team.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <returns>List&lt;OwnerInfo&gt;</returns>
        List<OwnerInfo> GetOwners(string teamId);

        /// <summary>
        /// Get all owners
        /// </summary>
        /// <remarks>
        /// Get the owners of all playbook runs, filtered by team.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <returns>ApiResponse of List&lt;OwnerInfo&gt;</returns>
        ApiResponse<List<OwnerInfo>> GetOwnersWithHttpInfo(string teamId);
        /// <summary>
        /// Get a playbook run
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <returns>PlaybookRun</returns>
        PlaybookRun GetPlaybookRun(string id);

        /// <summary>
        /// Get a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <returns>ApiResponse of PlaybookRun</returns>
        ApiResponse<PlaybookRun> GetPlaybookRunWithHttpInfo(string id);
        /// <summary>
        /// Find playbook run by channel ID
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">ID of the channel associated to the playbook run to retrieve.</param>
        /// <returns>PlaybookRun</returns>
        PlaybookRun GetPlaybookRunByChannelId(string channelId);

        /// <summary>
        /// Find playbook run by channel ID
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">ID of the channel associated to the playbook run to retrieve.</param>
        /// <returns>ApiResponse of PlaybookRun</returns>
        ApiResponse<PlaybookRun> GetPlaybookRunByChannelIdWithHttpInfo(string channelId);
        /// <summary>
        /// Get playbook run metadata
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose metadata will be retrieved.</param>
        /// <returns>PlaybookRunMetadata</returns>
        PlaybookRunMetadata GetPlaybookRunMetadata(string id);

        /// <summary>
        /// Get playbook run metadata
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose metadata will be retrieved.</param>
        /// <returns>ApiResponse of PlaybookRunMetadata</returns>
        ApiResponse<PlaybookRunMetadata> GetPlaybookRunMetadataWithHttpInfo(string id);
        /// <summary>
        /// Get property fields for a playbook run
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property fields from.</param>
        /// <param name="updatedSince">Filter results to only include property fields updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <returns>List&lt;PropertyField&gt;</returns>
        List<PropertyField> GetRunPropertyFields(string id, long? updatedSince = default);

        /// <summary>
        /// Get property fields for a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property fields from.</param>
        /// <param name="updatedSince">Filter results to only include property fields updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <returns>ApiResponse of List&lt;PropertyField&gt;</returns>
        ApiResponse<List<PropertyField>> GetRunPropertyFieldsWithHttpInfo(string id, long? updatedSince = default);
        /// <summary>
        /// Get property values for a playbook run
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property values from.</param>
        /// <param name="updatedSince">Filter results to only include property values updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <returns>List&lt;PropertyValue&gt;</returns>
        List<PropertyValue> GetRunPropertyValues(string id, long? updatedSince = default);

        /// <summary>
        /// Get property values for a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property values from.</param>
        /// <param name="updatedSince">Filter results to only include property values updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <returns>ApiResponse of List&lt;PropertyValue&gt;</returns>
        ApiResponse<List<PropertyValue>> GetRunPropertyValuesWithHttpInfo(string id, long? updatedSince = default);
        /// <summary>
        /// Delete an item of a playbook run&#39;s checklist
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <returns></returns>
        void ItemDelete(string id, int checklist, int item);

        /// <summary>
        /// Delete an item of a playbook run&#39;s checklist
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> ItemDeleteWithHttpInfo(string id, int checklist, int item);
        /// <summary>
        /// Update an item of a playbook run&#39;s checklist
        /// </summary>
        /// <remarks>
        /// Update the title and the slash command of an item in one of the playbook run&#39;s checklists.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemRenameRequest">Update checklist item payload. (optional)</param>
        /// <returns></returns>
        void ItemRename(string id, int checklist, int item, ItemRenameRequest? itemRenameRequest = default);

        /// <summary>
        /// Update an item of a playbook run&#39;s checklist
        /// </summary>
        /// <remarks>
        /// Update the title and the slash command of an item in one of the playbook run&#39;s checklists.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemRenameRequest">Update checklist item payload. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> ItemRenameWithHttpInfo(string id, int checklist, int item, ItemRenameRequest? itemRenameRequest = default);
        /// <summary>
        /// Run an item&#39;s slash command
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will be executed.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will be executed.</param>
        /// <param name="item">Zero-based index of the item whose slash command will be executed.</param>
        /// <returns>TriggerIdReturn</returns>
        TriggerIdReturn ItemRun(string id, int checklist, int item);

        /// <summary>
        /// Run an item&#39;s slash command
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will be executed.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will be executed.</param>
        /// <param name="item">Zero-based index of the item whose slash command will be executed.</param>
        /// <returns>ApiResponse of TriggerIdReturn</returns>
        ApiResponse<TriggerIdReturn> ItemRunWithHttpInfo(string id, int checklist, int item);
        /// <summary>
        /// Update the assignee of an item
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will get a new assignee.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will get a new assignee.</param>
        /// <param name="item">Zero-based index of the item that will get a new assignee.</param>
        /// <param name="itemSetAssigneeRequest">User ID of the new assignee. (optional)</param>
        /// <returns></returns>
        void ItemSetAssignee(string id, int checklist, int item, ItemSetAssigneeRequest? itemSetAssigneeRequest = default);

        /// <summary>
        /// Update the assignee of an item
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will get a new assignee.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will get a new assignee.</param>
        /// <param name="item">Zero-based index of the item that will get a new assignee.</param>
        /// <param name="itemSetAssigneeRequest">User ID of the new assignee. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> ItemSetAssigneeWithHttpInfo(string id, int checklist, int item, ItemSetAssigneeRequest? itemSetAssigneeRequest = default);
        /// <summary>
        /// Update the state of an item
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemSetStateRequest">Update checklist item&#39;s state payload. (optional)</param>
        /// <returns></returns>
        void ItemSetState(string id, int checklist, int item, ItemSetStateRequest? itemSetStateRequest = default);

        /// <summary>
        /// Update the state of an item
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemSetStateRequest">Update checklist item&#39;s state payload. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> ItemSetStateWithHttpInfo(string id, int checklist, int item, ItemSetStateRequest? itemSetStateRequest = default);
        /// <summary>
        /// List all playbook runs
        /// </summary>
        /// <remarks>
        /// Retrieve a paged list of playbook runs, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team or owner ID.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="page">Zero-based index of the page to request. (optional, default to 0)</param>
        /// <param name="perPage">Number of playbook runs to return per page. (optional, default to 1000)</param>
        /// <param name="sort">Field to sort the returned playbook runs by. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs. (optional, default to desc)</param>
        /// <param name="statuses">The returned list will contain only the playbook runs with the specified statuses. (optional)</param>
        /// <param name="ownerUserId">The returned list will contain only the playbook runs commanded by this user. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="participantId">The returned list will contain only the playbook runs for which the given user is a participant. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the playbook runs whose name contains the search term. (optional)</param>
        /// <param name="channelId">The returned list will contain only the playbook runs associated with this channel ID. (optional)</param>
        /// <param name="omitEnded">When set to true, only active runs (with EndAt &#x3D; 0) are returned. When false or omitted, both active and ended runs are returned. (optional, default to false)</param>
        /// <param name="since">Return only PlaybookRuns created/modified since the given timestamp (in milliseconds). (optional)</param>
        /// <returns>PlaybookRunList</returns>
        PlaybookRunList ListPlaybookRuns(string teamId, int? page = default, int? perPage = default, string? sort = default, string? direction = default, List<string>? statuses = default, string? ownerUserId = default, string? participantId = default, string? searchTerm = default, string? channelId = default, bool? omitEnded = default, long? since = default);

        /// <summary>
        /// List all playbook runs
        /// </summary>
        /// <remarks>
        /// Retrieve a paged list of playbook runs, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team or owner ID.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="page">Zero-based index of the page to request. (optional, default to 0)</param>
        /// <param name="perPage">Number of playbook runs to return per page. (optional, default to 1000)</param>
        /// <param name="sort">Field to sort the returned playbook runs by. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs. (optional, default to desc)</param>
        /// <param name="statuses">The returned list will contain only the playbook runs with the specified statuses. (optional)</param>
        /// <param name="ownerUserId">The returned list will contain only the playbook runs commanded by this user. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="participantId">The returned list will contain only the playbook runs for which the given user is a participant. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the playbook runs whose name contains the search term. (optional)</param>
        /// <param name="channelId">The returned list will contain only the playbook runs associated with this channel ID. (optional)</param>
        /// <param name="omitEnded">When set to true, only active runs (with EndAt &#x3D; 0) are returned. When false or omitted, both active and ended runs are returned. (optional, default to false)</param>
        /// <param name="since">Return only PlaybookRuns created/modified since the given timestamp (in milliseconds). (optional)</param>
        /// <returns>ApiResponse of PlaybookRunList</returns>
        ApiResponse<PlaybookRunList> ListPlaybookRunsWithHttpInfo(string teamId, int? page = default, int? perPage = default, string? sort = default, string? direction = default, List<string>? statuses = default, string? ownerUserId = default, string? participantId = default, string? searchTerm = default, string? channelId = default, bool? omitEnded = default, long? since = default);
        /// <summary>
        /// Reorder an item in a playbook run&#39;s checklist
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="reoderChecklistItemRequest">Reorder checklist item payload. (optional)</param>
        /// <returns></returns>
        void ReoderChecklistItem(string id, int checklist, ReoderChecklistItemRequest? reoderChecklistItemRequest = default);

        /// <summary>
        /// Reorder an item in a playbook run&#39;s checklist
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="reoderChecklistItemRequest">Reorder checklist item payload. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> ReoderChecklistItemWithHttpInfo(string id, int checklist, ReoderChecklistItemRequest? reoderChecklistItemRequest = default);
        /// <summary>
        /// Restart a playbook run
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to restart.</param>
        /// <returns></returns>
        void RestartPlaybookRun(string id);

        /// <summary>
        /// Restart a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to restart.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> RestartPlaybookRunWithHttpInfo(string id);
        /// <summary>
        /// Set a property value for a playbook run
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to set property value for.</param>
        /// <param name="fieldId">ID of the property field to set value for.</param>
        /// <param name="propertyValueRequest">Property value payload (optional)</param>
        /// <returns>PropertyValue</returns>
        PropertyValue SetRunPropertyValue(string id, string fieldId, PropertyValueRequest? propertyValueRequest = default);

        /// <summary>
        /// Set a property value for a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to set property value for.</param>
        /// <param name="fieldId">ID of the property field to set value for.</param>
        /// <param name="propertyValueRequest">Property value payload (optional)</param>
        /// <returns>ApiResponse of PropertyValue</returns>
        ApiResponse<PropertyValue> SetRunPropertyValueWithHttpInfo(string id, string fieldId, PropertyValueRequest? propertyValueRequest = default);
        /// <summary>
        /// Update a playbook run&#39;s status
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to update.</param>
        /// <param name="statusRequest">Payload to change the playbook run&#39;s status update message. (optional)</param>
        /// <returns></returns>
        void Status(string id, StatusRequest? statusRequest = default);

        /// <summary>
        /// Update a playbook run&#39;s status
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to update.</param>
        /// <param name="statusRequest">Payload to change the playbook run&#39;s status update message. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> StatusWithHttpInfo(string id, StatusRequest? statusRequest = default);
        /// <summary>
        /// Update a playbook run
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <param name="updatePlaybookRunRequest">Playbook run update payload. (optional)</param>
        /// <returns></returns>
        void UpdatePlaybookRun(string id, UpdatePlaybookRunRequest? updatePlaybookRunRequest = default);

        /// <summary>
        /// Update a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <param name="updatePlaybookRunRequest">Playbook run update payload. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> UpdatePlaybookRunWithHttpInfo(string id, UpdatePlaybookRunRequest? updatePlaybookRunRequest = default);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IPlaybookRunsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Add an item to a playbook run&#39;s checklist
        /// </summary>
        /// <remarks>
        /// The most common pattern to add a new item is to only send its title as the request payload. By default, it is an open item, with no assignee and no slash command.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="addChecklistItemRequest">Checklist item payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task AddChecklistItemAsync(string id, int checklist, AddChecklistItemRequest? addChecklistItemRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Add an item to a playbook run&#39;s checklist
        /// </summary>
        /// <remarks>
        /// The most common pattern to add a new item is to only send its title as the request payload. By default, it is an open item, with no assignee and no slash command.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="addChecklistItemRequest">Checklist item payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> AddChecklistItemWithHttpInfoAsync(string id, int checklist, AddChecklistItemRequest? addChecklistItemRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update playbook run owner
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose owner will be changed.</param>
        /// <param name="changeOwnerRequest">Payload to change the playbook run&#39;s owner. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task ChangeOwnerAsync(string id, ChangeOwnerRequest? changeOwnerRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update playbook run owner
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose owner will be changed.</param>
        /// <param name="changeOwnerRequest">Payload to change the playbook run&#39;s owner. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> ChangeOwnerWithHttpInfoAsync(string id, ChangeOwnerRequest? changeOwnerRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a new playbook run
        /// </summary>
        /// <remarks>
        /// Create a new playbook run in a team, using a playbook as template, with a specific name and a specific owner.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPlaybookRunFromPostRequest">Playbook run payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PlaybookRun</returns>
        System.Threading.Tasks.Task<PlaybookRun> CreatePlaybookRunFromPostAsync(CreatePlaybookRunFromPostRequest? createPlaybookRunFromPostRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a new playbook run
        /// </summary>
        /// <remarks>
        /// Create a new playbook run in a team, using a playbook as template, with a specific name and a specific owner.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPlaybookRunFromPostRequest">Playbook run payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PlaybookRun)</returns>
        System.Threading.Tasks.Task<ApiResponse<PlaybookRun>> CreatePlaybookRunFromPostWithHttpInfoAsync(CreatePlaybookRunFromPostRequest? createPlaybookRunFromPostRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// End a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to end.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task EndPlaybookRunAsync(string id, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// End a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to end.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> EndPlaybookRunWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Finish a playbook
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to finish.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task FinishAsync(string id, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Finish a playbook
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to finish.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> FinishWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get playbook run channels
        /// </summary>
        /// <remarks>
        /// Get all channels associated with a playbook run, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team, or owner ID.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="sort">Field to sort the returned channels by, according to their playbook run. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs associated to the channels. (optional, default to desc)</param>
        /// <param name="status">The returned list will contain only the channels whose playbook run has this status. (optional, default to all)</param>
        /// <param name="ownerUserId">The returned list will contain only the channels whose playbook run is commanded by this user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the channels associated to a playbook run whose name contains the search term. (optional)</param>
        /// <param name="participantId">The returned list will contain only the channels associated to a playbook run for which the given user is a participant. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        System.Threading.Tasks.Task<List<string>> GetChannelsAsync(string teamId, string? sort = default, string? direction = default, string? status = default, string? ownerUserId = default, string? searchTerm = default, string? participantId = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get playbook run channels
        /// </summary>
        /// <remarks>
        /// Get all channels associated with a playbook run, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team, or owner ID.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="sort">Field to sort the returned channels by, according to their playbook run. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs associated to the channels. (optional, default to desc)</param>
        /// <param name="status">The returned list will contain only the channels whose playbook run has this status. (optional, default to all)</param>
        /// <param name="ownerUserId">The returned list will contain only the channels whose playbook run is commanded by this user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the channels associated to a playbook run whose name contains the search term. (optional)</param>
        /// <param name="participantId">The returned list will contain only the channels associated to a playbook run for which the given user is a participant. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<string>>> GetChannelsWithHttpInfoAsync(string teamId, string? sort = default, string? direction = default, string? status = default, string? ownerUserId = default, string? searchTerm = default, string? participantId = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get all owners
        /// </summary>
        /// <remarks>
        /// Get the owners of all playbook runs, filtered by team.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;OwnerInfo&gt;</returns>
        System.Threading.Tasks.Task<List<OwnerInfo>> GetOwnersAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get all owners
        /// </summary>
        /// <remarks>
        /// Get the owners of all playbook runs, filtered by team.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;OwnerInfo&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<OwnerInfo>>> GetOwnersWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PlaybookRun</returns>
        System.Threading.Tasks.Task<PlaybookRun> GetPlaybookRunAsync(string id, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PlaybookRun)</returns>
        System.Threading.Tasks.Task<ApiResponse<PlaybookRun>> GetPlaybookRunWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Find playbook run by channel ID
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">ID of the channel associated to the playbook run to retrieve.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PlaybookRun</returns>
        System.Threading.Tasks.Task<PlaybookRun> GetPlaybookRunByChannelIdAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Find playbook run by channel ID
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">ID of the channel associated to the playbook run to retrieve.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PlaybookRun)</returns>
        System.Threading.Tasks.Task<ApiResponse<PlaybookRun>> GetPlaybookRunByChannelIdWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get playbook run metadata
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose metadata will be retrieved.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PlaybookRunMetadata</returns>
        System.Threading.Tasks.Task<PlaybookRunMetadata> GetPlaybookRunMetadataAsync(string id, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get playbook run metadata
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose metadata will be retrieved.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PlaybookRunMetadata)</returns>
        System.Threading.Tasks.Task<ApiResponse<PlaybookRunMetadata>> GetPlaybookRunMetadataWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get property fields for a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property fields from.</param>
        /// <param name="updatedSince">Filter results to only include property fields updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PropertyField&gt;</returns>
        System.Threading.Tasks.Task<List<PropertyField>> GetRunPropertyFieldsAsync(string id, long? updatedSince = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get property fields for a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property fields from.</param>
        /// <param name="updatedSince">Filter results to only include property fields updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PropertyField&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<PropertyField>>> GetRunPropertyFieldsWithHttpInfoAsync(string id, long? updatedSince = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get property values for a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property values from.</param>
        /// <param name="updatedSince">Filter results to only include property values updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PropertyValue&gt;</returns>
        System.Threading.Tasks.Task<List<PropertyValue>> GetRunPropertyValuesAsync(string id, long? updatedSince = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get property values for a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property values from.</param>
        /// <param name="updatedSince">Filter results to only include property values updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PropertyValue&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<PropertyValue>>> GetRunPropertyValuesWithHttpInfoAsync(string id, long? updatedSince = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete an item of a playbook run&#39;s checklist
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task ItemDeleteAsync(string id, int checklist, int item, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete an item of a playbook run&#39;s checklist
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> ItemDeleteWithHttpInfoAsync(string id, int checklist, int item, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an item of a playbook run&#39;s checklist
        /// </summary>
        /// <remarks>
        /// Update the title and the slash command of an item in one of the playbook run&#39;s checklists.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemRenameRequest">Update checklist item payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task ItemRenameAsync(string id, int checklist, int item, ItemRenameRequest? itemRenameRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update an item of a playbook run&#39;s checklist
        /// </summary>
        /// <remarks>
        /// Update the title and the slash command of an item in one of the playbook run&#39;s checklists.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemRenameRequest">Update checklist item payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> ItemRenameWithHttpInfoAsync(string id, int checklist, int item, ItemRenameRequest? itemRenameRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Run an item&#39;s slash command
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will be executed.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will be executed.</param>
        /// <param name="item">Zero-based index of the item whose slash command will be executed.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TriggerIdReturn</returns>
        System.Threading.Tasks.Task<TriggerIdReturn> ItemRunAsync(string id, int checklist, int item, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Run an item&#39;s slash command
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will be executed.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will be executed.</param>
        /// <param name="item">Zero-based index of the item whose slash command will be executed.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TriggerIdReturn)</returns>
        System.Threading.Tasks.Task<ApiResponse<TriggerIdReturn>> ItemRunWithHttpInfoAsync(string id, int checklist, int item, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update the assignee of an item
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will get a new assignee.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will get a new assignee.</param>
        /// <param name="item">Zero-based index of the item that will get a new assignee.</param>
        /// <param name="itemSetAssigneeRequest">User ID of the new assignee. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task ItemSetAssigneeAsync(string id, int checklist, int item, ItemSetAssigneeRequest? itemSetAssigneeRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update the assignee of an item
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will get a new assignee.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will get a new assignee.</param>
        /// <param name="item">Zero-based index of the item that will get a new assignee.</param>
        /// <param name="itemSetAssigneeRequest">User ID of the new assignee. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> ItemSetAssigneeWithHttpInfoAsync(string id, int checklist, int item, ItemSetAssigneeRequest? itemSetAssigneeRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update the state of an item
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemSetStateRequest">Update checklist item&#39;s state payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task ItemSetStateAsync(string id, int checklist, int item, ItemSetStateRequest? itemSetStateRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update the state of an item
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemSetStateRequest">Update checklist item&#39;s state payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> ItemSetStateWithHttpInfoAsync(string id, int checklist, int item, ItemSetStateRequest? itemSetStateRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List all playbook runs
        /// </summary>
        /// <remarks>
        /// Retrieve a paged list of playbook runs, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team or owner ID.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="page">Zero-based index of the page to request. (optional, default to 0)</param>
        /// <param name="perPage">Number of playbook runs to return per page. (optional, default to 1000)</param>
        /// <param name="sort">Field to sort the returned playbook runs by. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs. (optional, default to desc)</param>
        /// <param name="statuses">The returned list will contain only the playbook runs with the specified statuses. (optional)</param>
        /// <param name="ownerUserId">The returned list will contain only the playbook runs commanded by this user. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="participantId">The returned list will contain only the playbook runs for which the given user is a participant. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the playbook runs whose name contains the search term. (optional)</param>
        /// <param name="channelId">The returned list will contain only the playbook runs associated with this channel ID. (optional)</param>
        /// <param name="omitEnded">When set to true, only active runs (with EndAt &#x3D; 0) are returned. When false or omitted, both active and ended runs are returned. (optional, default to false)</param>
        /// <param name="since">Return only PlaybookRuns created/modified since the given timestamp (in milliseconds). (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PlaybookRunList</returns>
        System.Threading.Tasks.Task<PlaybookRunList> ListPlaybookRunsAsync(string teamId, int? page = default, int? perPage = default, string? sort = default, string? direction = default, List<string>? statuses = default, string? ownerUserId = default, string? participantId = default, string? searchTerm = default, string? channelId = default, bool? omitEnded = default, long? since = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List all playbook runs
        /// </summary>
        /// <remarks>
        /// Retrieve a paged list of playbook runs, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team or owner ID.
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="page">Zero-based index of the page to request. (optional, default to 0)</param>
        /// <param name="perPage">Number of playbook runs to return per page. (optional, default to 1000)</param>
        /// <param name="sort">Field to sort the returned playbook runs by. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs. (optional, default to desc)</param>
        /// <param name="statuses">The returned list will contain only the playbook runs with the specified statuses. (optional)</param>
        /// <param name="ownerUserId">The returned list will contain only the playbook runs commanded by this user. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="participantId">The returned list will contain only the playbook runs for which the given user is a participant. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the playbook runs whose name contains the search term. (optional)</param>
        /// <param name="channelId">The returned list will contain only the playbook runs associated with this channel ID. (optional)</param>
        /// <param name="omitEnded">When set to true, only active runs (with EndAt &#x3D; 0) are returned. When false or omitted, both active and ended runs are returned. (optional, default to false)</param>
        /// <param name="since">Return only PlaybookRuns created/modified since the given timestamp (in milliseconds). (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PlaybookRunList)</returns>
        System.Threading.Tasks.Task<ApiResponse<PlaybookRunList>> ListPlaybookRunsWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, string? sort = default, string? direction = default, List<string>? statuses = default, string? ownerUserId = default, string? participantId = default, string? searchTerm = default, string? channelId = default, bool? omitEnded = default, long? since = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Reorder an item in a playbook run&#39;s checklist
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="reoderChecklistItemRequest">Reorder checklist item payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task ReoderChecklistItemAsync(string id, int checklist, ReoderChecklistItemRequest? reoderChecklistItemRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Reorder an item in a playbook run&#39;s checklist
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="reoderChecklistItemRequest">Reorder checklist item payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> ReoderChecklistItemWithHttpInfoAsync(string id, int checklist, ReoderChecklistItemRequest? reoderChecklistItemRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Restart a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to restart.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task RestartPlaybookRunAsync(string id, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Restart a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to restart.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> RestartPlaybookRunWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set a property value for a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to set property value for.</param>
        /// <param name="fieldId">ID of the property field to set value for.</param>
        /// <param name="propertyValueRequest">Property value payload (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PropertyValue</returns>
        System.Threading.Tasks.Task<PropertyValue> SetRunPropertyValueAsync(string id, string fieldId, PropertyValueRequest? propertyValueRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Set a property value for a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to set property value for.</param>
        /// <param name="fieldId">ID of the property field to set value for.</param>
        /// <param name="propertyValueRequest">Property value payload (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PropertyValue)</returns>
        System.Threading.Tasks.Task<ApiResponse<PropertyValue>> SetRunPropertyValueWithHttpInfoAsync(string id, string fieldId, PropertyValueRequest? propertyValueRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a playbook run&#39;s status
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to update.</param>
        /// <param name="statusRequest">Payload to change the playbook run&#39;s status update message. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task StatusAsync(string id, StatusRequest? statusRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update a playbook run&#39;s status
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to update.</param>
        /// <param name="statusRequest">Payload to change the playbook run&#39;s status update message. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> StatusWithHttpInfoAsync(string id, StatusRequest? statusRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <param name="updatePlaybookRunRequest">Playbook run update payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task UpdatePlaybookRunAsync(string id, UpdatePlaybookRunRequest? updatePlaybookRunRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update a playbook run
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <param name="updatePlaybookRunRequest">Playbook run update payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> UpdatePlaybookRunWithHttpInfoAsync(string id, UpdatePlaybookRunRequest? updatePlaybookRunRequest = default, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IPlaybookRunsApi : IPlaybookRunsApiSync, IPlaybookRunsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class PlaybookRunsApi : IDisposable, IPlaybookRunsApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaybookRunsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public PlaybookRunsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaybookRunsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public PlaybookRunsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="PlaybookRunsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public PlaybookRunsApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="PlaybookRunsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public PlaybookRunsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaybookRunsApi"/> class.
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
        public PlaybookRunsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="PlaybookRunsApi"/> class using Configuration object.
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
        public PlaybookRunsApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="PlaybookRunsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public PlaybookRunsApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Add an item to a playbook run&#39;s checklist The most common pattern to add a new item is to only send its title as the request payload. By default, it is an open item, with no assignee and no slash command.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="addChecklistItemRequest">Checklist item payload. (optional)</param>
        /// <returns></returns>
        public void AddChecklistItem(string id, int checklist, AddChecklistItemRequest? addChecklistItemRequest = default)
        {
            AddChecklistItemWithHttpInfo(id, checklist, addChecklistItemRequest);
        }

        /// <summary>
        /// Add an item to a playbook run&#39;s checklist The most common pattern to add a new item is to only send its title as the request payload. By default, it is an open item, with no assignee and no slash command.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="addChecklistItemRequest">Checklist item payload. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> AddChecklistItemWithHttpInfo(string id, int checklist, AddChecklistItemRequest? addChecklistItemRequest = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->AddChecklistItem");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("checklist", MattermostClient.Net.Client.ClientUtils.ParameterToString(checklist)); // path parameter
            localVarRequestOptions.Data = addChecklistItemRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/add", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddChecklistItem", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Add an item to a playbook run&#39;s checklist The most common pattern to add a new item is to only send its title as the request payload. By default, it is an open item, with no assignee and no slash command.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="addChecklistItemRequest">Checklist item payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task AddChecklistItemAsync(string id, int checklist, AddChecklistItemRequest? addChecklistItemRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            await AddChecklistItemWithHttpInfoAsync(id, checklist, addChecklistItemRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Add an item to a playbook run&#39;s checklist The most common pattern to add a new item is to only send its title as the request payload. By default, it is an open item, with no assignee and no slash command.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="addChecklistItemRequest">Checklist item payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> AddChecklistItemWithHttpInfoAsync(string id, int checklist, AddChecklistItemRequest? addChecklistItemRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->AddChecklistItem");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("checklist", MattermostClient.Net.Client.ClientUtils.ParameterToString(checklist)); // path parameter
            localVarRequestOptions.Data = addChecklistItemRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/add", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("AddChecklistItem", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update playbook run owner 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose owner will be changed.</param>
        /// <param name="changeOwnerRequest">Payload to change the playbook run&#39;s owner. (optional)</param>
        /// <returns></returns>
        public void ChangeOwner(string id, ChangeOwnerRequest? changeOwnerRequest = default)
        {
            ChangeOwnerWithHttpInfo(id, changeOwnerRequest);
        }

        /// <summary>
        /// Update playbook run owner 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose owner will be changed.</param>
        /// <param name="changeOwnerRequest">Payload to change the playbook run&#39;s owner. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> ChangeOwnerWithHttpInfo(string id, ChangeOwnerRequest? changeOwnerRequest = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->ChangeOwner");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.Data = changeOwnerRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/plugins/playbooks/api/v0/runs/{id}/owner", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ChangeOwner", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update playbook run owner 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose owner will be changed.</param>
        /// <param name="changeOwnerRequest">Payload to change the playbook run&#39;s owner. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task ChangeOwnerAsync(string id, ChangeOwnerRequest? changeOwnerRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            await ChangeOwnerWithHttpInfoAsync(id, changeOwnerRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Update playbook run owner 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose owner will be changed.</param>
        /// <param name="changeOwnerRequest">Payload to change the playbook run&#39;s owner. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> ChangeOwnerWithHttpInfoAsync(string id, ChangeOwnerRequest? changeOwnerRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->ChangeOwner");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.Data = changeOwnerRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/plugins/playbooks/api/v0/runs/{id}/owner", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ChangeOwner", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a new playbook run Create a new playbook run in a team, using a playbook as template, with a specific name and a specific owner.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPlaybookRunFromPostRequest">Playbook run payload. (optional)</param>
        /// <returns>PlaybookRun</returns>
        public PlaybookRun CreatePlaybookRunFromPost(CreatePlaybookRunFromPostRequest? createPlaybookRunFromPostRequest = default)
        {
            MattermostClient.Net.Client.ApiResponse<PlaybookRun> localVarResponse = CreatePlaybookRunFromPostWithHttpInfo(createPlaybookRunFromPostRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a new playbook run Create a new playbook run in a team, using a playbook as template, with a specific name and a specific owner.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPlaybookRunFromPostRequest">Playbook run payload. (optional)</param>
        /// <returns>ApiResponse of PlaybookRun</returns>
        public MattermostClient.Net.Client.ApiResponse<PlaybookRun> CreatePlaybookRunFromPostWithHttpInfo(CreatePlaybookRunFromPostRequest? createPlaybookRunFromPostRequest = default)
        {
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

            localVarRequestOptions.Data = createPlaybookRunFromPostRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<PlaybookRun>("/plugins/playbooks/api/v0/runs", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreatePlaybookRunFromPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a new playbook run Create a new playbook run in a team, using a playbook as template, with a specific name and a specific owner.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPlaybookRunFromPostRequest">Playbook run payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PlaybookRun</returns>
        public async System.Threading.Tasks.Task<PlaybookRun> CreatePlaybookRunFromPostAsync(CreatePlaybookRunFromPostRequest? createPlaybookRunFromPostRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<PlaybookRun> localVarResponse = await CreatePlaybookRunFromPostWithHttpInfoAsync(createPlaybookRunFromPostRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a new playbook run Create a new playbook run in a team, using a playbook as template, with a specific name and a specific owner.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createPlaybookRunFromPostRequest">Playbook run payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PlaybookRun)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<PlaybookRun>> CreatePlaybookRunFromPostWithHttpInfoAsync(CreatePlaybookRunFromPostRequest? createPlaybookRunFromPostRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {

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

            localVarRequestOptions.Data = createPlaybookRunFromPostRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<PlaybookRun>("/plugins/playbooks/api/v0/runs", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreatePlaybookRunFromPost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// End a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to end.</param>
        /// <returns></returns>
        public void EndPlaybookRun(string id)
        {
            EndPlaybookRunWithHttpInfo(id);
        }

        /// <summary>
        /// End a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to end.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> EndPlaybookRunWithHttpInfo(string id)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->EndPlaybookRun");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Object>("/plugins/playbooks/api/v0/runs/{id}/end", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("EndPlaybookRun", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// End a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to end.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task EndPlaybookRunAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            await EndPlaybookRunWithHttpInfoAsync(id, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// End a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to end.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> EndPlaybookRunWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->EndPlaybookRun");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/plugins/playbooks/api/v0/runs/{id}/end", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("EndPlaybookRun", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Finish a playbook 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to finish.</param>
        /// <returns></returns>
        public void Finish(string id)
        {
            FinishWithHttpInfo(id);
        }

        /// <summary>
        /// Finish a playbook 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to finish.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> FinishWithHttpInfo(string id)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->Finish");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Object>("/plugins/playbooks/api/v0/runs/{id}/finish", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("Finish", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Finish a playbook 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to finish.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task FinishAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            await FinishWithHttpInfoAsync(id, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Finish a playbook 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to finish.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> FinishWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->Finish");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/plugins/playbooks/api/v0/runs/{id}/finish", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("Finish", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get playbook run channels Get all channels associated with a playbook run, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team, or owner ID.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="sort">Field to sort the returned channels by, according to their playbook run. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs associated to the channels. (optional, default to desc)</param>
        /// <param name="status">The returned list will contain only the channels whose playbook run has this status. (optional, default to all)</param>
        /// <param name="ownerUserId">The returned list will contain only the channels whose playbook run is commanded by this user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the channels associated to a playbook run whose name contains the search term. (optional)</param>
        /// <param name="participantId">The returned list will contain only the channels associated to a playbook run for which the given user is a participant. (optional)</param>
        /// <returns>List&lt;string&gt;</returns>
        public List<string> GetChannels(string teamId, string? sort = default, string? direction = default, string? status = default, string? ownerUserId = default, string? searchTerm = default, string? participantId = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<string>> localVarResponse = GetChannelsWithHttpInfo(teamId, sort, direction, status, ownerUserId, searchTerm, participantId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get playbook run channels Get all channels associated with a playbook run, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team, or owner ID.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="sort">Field to sort the returned channels by, according to their playbook run. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs associated to the channels. (optional, default to desc)</param>
        /// <param name="status">The returned list will contain only the channels whose playbook run has this status. (optional, default to all)</param>
        /// <param name="ownerUserId">The returned list will contain only the channels whose playbook run is commanded by this user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the channels associated to a playbook run whose name contains the search term. (optional)</param>
        /// <param name="participantId">The returned list will contain only the channels associated to a playbook run for which the given user is a participant. (optional)</param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<string>> GetChannelsWithHttpInfo(string teamId, string? sort = default, string? direction = default, string? status = default, string? ownerUserId = default, string? searchTerm = default, string? participantId = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling PlaybookRunsApi->GetChannels");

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

            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_id", teamId));
            if (sort != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "sort", sort));
            }
            if (direction != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "direction", direction));
            }
            if (status != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "status", status));
            }
            if (ownerUserId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "owner_user_id", ownerUserId));
            }
            if (searchTerm != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "search_term", searchTerm));
            }
            if (participantId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "participant_id", participantId));
            }

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<string>>("/plugins/playbooks/api/v0/runs/channels", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get playbook run channels Get all channels associated with a playbook run, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team, or owner ID.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="sort">Field to sort the returned channels by, according to their playbook run. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs associated to the channels. (optional, default to desc)</param>
        /// <param name="status">The returned list will contain only the channels whose playbook run has this status. (optional, default to all)</param>
        /// <param name="ownerUserId">The returned list will contain only the channels whose playbook run is commanded by this user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the channels associated to a playbook run whose name contains the search term. (optional)</param>
        /// <param name="participantId">The returned list will contain only the channels associated to a playbook run for which the given user is a participant. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        public async System.Threading.Tasks.Task<List<string>> GetChannelsAsync(string teamId, string? sort = default, string? direction = default, string? status = default, string? ownerUserId = default, string? searchTerm = default, string? participantId = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<string>> localVarResponse = await GetChannelsWithHttpInfoAsync(teamId, sort, direction, status, ownerUserId, searchTerm, participantId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get playbook run channels Get all channels associated with a playbook run, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team, or owner ID.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="sort">Field to sort the returned channels by, according to their playbook run. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs associated to the channels. (optional, default to desc)</param>
        /// <param name="status">The returned list will contain only the channels whose playbook run has this status. (optional, default to all)</param>
        /// <param name="ownerUserId">The returned list will contain only the channels whose playbook run is commanded by this user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the channels associated to a playbook run whose name contains the search term. (optional)</param>
        /// <param name="participantId">The returned list will contain only the channels associated to a playbook run for which the given user is a participant. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<string>>> GetChannelsWithHttpInfoAsync(string teamId, string? sort = default, string? direction = default, string? status = default, string? ownerUserId = default, string? searchTerm = default, string? participantId = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling PlaybookRunsApi->GetChannels");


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

            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_id", teamId));
            if (sort != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "sort", sort));
            }
            if (direction != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "direction", direction));
            }
            if (status != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "status", status));
            }
            if (ownerUserId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "owner_user_id", ownerUserId));
            }
            if (searchTerm != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "search_term", searchTerm));
            }
            if (participantId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "participant_id", participantId));
            }

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<string>>("/plugins/playbooks/api/v0/runs/channels", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetChannels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get all owners Get the owners of all playbook runs, filtered by team.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <returns>List&lt;OwnerInfo&gt;</returns>
        public List<OwnerInfo> GetOwners(string teamId)
        {
            MattermostClient.Net.Client.ApiResponse<List<OwnerInfo>> localVarResponse = GetOwnersWithHttpInfo(teamId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get all owners Get the owners of all playbook runs, filtered by team.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <returns>ApiResponse of List&lt;OwnerInfo&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<OwnerInfo>> GetOwnersWithHttpInfo(string teamId)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling PlaybookRunsApi->GetOwners");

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

            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_id", teamId));

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<OwnerInfo>>("/plugins/playbooks/api/v0/runs/owners", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetOwners", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get all owners Get the owners of all playbook runs, filtered by team.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;OwnerInfo&gt;</returns>
        public async System.Threading.Tasks.Task<List<OwnerInfo>> GetOwnersAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<OwnerInfo>> localVarResponse = await GetOwnersWithHttpInfoAsync(teamId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get all owners Get the owners of all playbook runs, filtered by team.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;OwnerInfo&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<OwnerInfo>>> GetOwnersWithHttpInfoAsync(string teamId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling PlaybookRunsApi->GetOwners");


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

            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_id", teamId));

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<OwnerInfo>>("/plugins/playbooks/api/v0/runs/owners", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetOwners", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <returns>PlaybookRun</returns>
        public PlaybookRun GetPlaybookRun(string id)
        {
            MattermostClient.Net.Client.ApiResponse<PlaybookRun> localVarResponse = GetPlaybookRunWithHttpInfo(id);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <returns>ApiResponse of PlaybookRun</returns>
        public MattermostClient.Net.Client.ApiResponse<PlaybookRun> GetPlaybookRunWithHttpInfo(string id)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->GetPlaybookRun");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<PlaybookRun>("/plugins/playbooks/api/v0/runs/{id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPlaybookRun", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PlaybookRun</returns>
        public async System.Threading.Tasks.Task<PlaybookRun> GetPlaybookRunAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<PlaybookRun> localVarResponse = await GetPlaybookRunWithHttpInfoAsync(id, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PlaybookRun)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<PlaybookRun>> GetPlaybookRunWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->GetPlaybookRun");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<PlaybookRun>("/plugins/playbooks/api/v0/runs/{id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPlaybookRun", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Find playbook run by channel ID 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">ID of the channel associated to the playbook run to retrieve.</param>
        /// <returns>PlaybookRun</returns>
        public PlaybookRun GetPlaybookRunByChannelId(string channelId)
        {
            MattermostClient.Net.Client.ApiResponse<PlaybookRun> localVarResponse = GetPlaybookRunByChannelIdWithHttpInfo(channelId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Find playbook run by channel ID 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">ID of the channel associated to the playbook run to retrieve.</param>
        /// <returns>ApiResponse of PlaybookRun</returns>
        public MattermostClient.Net.Client.ApiResponse<PlaybookRun> GetPlaybookRunByChannelIdWithHttpInfo(string channelId)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling PlaybookRunsApi->GetPlaybookRunByChannelId");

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

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<PlaybookRun>("/plugins/playbooks/api/v0/runs/channel/{channel_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPlaybookRunByChannelId", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Find playbook run by channel ID 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">ID of the channel associated to the playbook run to retrieve.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PlaybookRun</returns>
        public async System.Threading.Tasks.Task<PlaybookRun> GetPlaybookRunByChannelIdAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<PlaybookRun> localVarResponse = await GetPlaybookRunByChannelIdWithHttpInfoAsync(channelId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Find playbook run by channel ID 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="channelId">ID of the channel associated to the playbook run to retrieve.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PlaybookRun)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<PlaybookRun>> GetPlaybookRunByChannelIdWithHttpInfoAsync(string channelId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'channelId' is set
            if (channelId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'channelId' when calling PlaybookRunsApi->GetPlaybookRunByChannelId");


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

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<PlaybookRun>("/plugins/playbooks/api/v0/runs/channel/{channel_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPlaybookRunByChannelId", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get playbook run metadata 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose metadata will be retrieved.</param>
        /// <returns>PlaybookRunMetadata</returns>
        public PlaybookRunMetadata GetPlaybookRunMetadata(string id)
        {
            MattermostClient.Net.Client.ApiResponse<PlaybookRunMetadata> localVarResponse = GetPlaybookRunMetadataWithHttpInfo(id);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get playbook run metadata 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose metadata will be retrieved.</param>
        /// <returns>ApiResponse of PlaybookRunMetadata</returns>
        public MattermostClient.Net.Client.ApiResponse<PlaybookRunMetadata> GetPlaybookRunMetadataWithHttpInfo(string id)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->GetPlaybookRunMetadata");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<PlaybookRunMetadata>("/plugins/playbooks/api/v0/runs/{id}/metadata", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPlaybookRunMetadata", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get playbook run metadata 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose metadata will be retrieved.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PlaybookRunMetadata</returns>
        public async System.Threading.Tasks.Task<PlaybookRunMetadata> GetPlaybookRunMetadataAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<PlaybookRunMetadata> localVarResponse = await GetPlaybookRunMetadataWithHttpInfoAsync(id, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get playbook run metadata 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose metadata will be retrieved.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PlaybookRunMetadata)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<PlaybookRunMetadata>> GetPlaybookRunMetadataWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->GetPlaybookRunMetadata");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<PlaybookRunMetadata>("/plugins/playbooks/api/v0/runs/{id}/metadata", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPlaybookRunMetadata", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get property fields for a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property fields from.</param>
        /// <param name="updatedSince">Filter results to only include property fields updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <returns>List&lt;PropertyField&gt;</returns>
        public List<PropertyField> GetRunPropertyFields(string id, long? updatedSince = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<PropertyField>> localVarResponse = GetRunPropertyFieldsWithHttpInfo(id, updatedSince);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get property fields for a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property fields from.</param>
        /// <param name="updatedSince">Filter results to only include property fields updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <returns>ApiResponse of List&lt;PropertyField&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<PropertyField>> GetRunPropertyFieldsWithHttpInfo(string id, long? updatedSince = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->GetRunPropertyFields");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            if (updatedSince != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "updated_since", updatedSince));
            }

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<PropertyField>>("/plugins/playbooks/api/v0/runs/{id}/property_fields", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetRunPropertyFields", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get property fields for a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property fields from.</param>
        /// <param name="updatedSince">Filter results to only include property fields updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PropertyField&gt;</returns>
        public async System.Threading.Tasks.Task<List<PropertyField>> GetRunPropertyFieldsAsync(string id, long? updatedSince = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<PropertyField>> localVarResponse = await GetRunPropertyFieldsWithHttpInfoAsync(id, updatedSince, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get property fields for a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property fields from.</param>
        /// <param name="updatedSince">Filter results to only include property fields updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PropertyField&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<PropertyField>>> GetRunPropertyFieldsWithHttpInfoAsync(string id, long? updatedSince = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->GetRunPropertyFields");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            if (updatedSince != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "updated_since", updatedSince));
            }

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<PropertyField>>("/plugins/playbooks/api/v0/runs/{id}/property_fields", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetRunPropertyFields", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get property values for a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property values from.</param>
        /// <param name="updatedSince">Filter results to only include property values updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <returns>List&lt;PropertyValue&gt;</returns>
        public List<PropertyValue> GetRunPropertyValues(string id, long? updatedSince = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<PropertyValue>> localVarResponse = GetRunPropertyValuesWithHttpInfo(id, updatedSince);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get property values for a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property values from.</param>
        /// <param name="updatedSince">Filter results to only include property values updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <returns>ApiResponse of List&lt;PropertyValue&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<PropertyValue>> GetRunPropertyValuesWithHttpInfo(string id, long? updatedSince = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->GetRunPropertyValues");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            if (updatedSince != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "updated_since", updatedSince));
            }

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<List<PropertyValue>>("/plugins/playbooks/api/v0/runs/{id}/property_values", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetRunPropertyValues", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get property values for a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property values from.</param>
        /// <param name="updatedSince">Filter results to only include property values updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PropertyValue&gt;</returns>
        public async System.Threading.Tasks.Task<List<PropertyValue>> GetRunPropertyValuesAsync(string id, long? updatedSince = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<PropertyValue>> localVarResponse = await GetRunPropertyValuesWithHttpInfoAsync(id, updatedSince, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get property values for a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve property values from.</param>
        /// <param name="updatedSince">Filter results to only include property values updated after this timestamp (Unix time in milliseconds). (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PropertyValue&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<PropertyValue>>> GetRunPropertyValuesWithHttpInfoAsync(string id, long? updatedSince = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->GetRunPropertyValues");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            if (updatedSince != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "updated_since", updatedSince));
            }

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<PropertyValue>>("/plugins/playbooks/api/v0/runs/{id}/property_values", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetRunPropertyValues", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an item of a playbook run&#39;s checklist 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <returns></returns>
        public void ItemDelete(string id, int checklist, int item)
        {
            ItemDeleteWithHttpInfo(id, checklist, item);
        }

        /// <summary>
        /// Delete an item of a playbook run&#39;s checklist 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> ItemDeleteWithHttpInfo(string id, int checklist, int item)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->ItemDelete");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("checklist", MattermostClient.Net.Client.ClientUtils.ParameterToString(checklist)); // path parameter
            localVarRequestOptions.PathParameters.Add("item", MattermostClient.Net.Client.ClientUtils.ParameterToString(item)); // path parameter

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<Object>("/plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ItemDelete", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an item of a playbook run&#39;s checklist 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task ItemDeleteAsync(string id, int checklist, int item, System.Threading.CancellationToken cancellationToken = default)
        {
            await ItemDeleteWithHttpInfoAsync(id, checklist, item, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Delete an item of a playbook run&#39;s checklist 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> ItemDeleteWithHttpInfoAsync(string id, int checklist, int item, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->ItemDelete");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("checklist", MattermostClient.Net.Client.ClientUtils.ParameterToString(checklist)); // path parameter
            localVarRequestOptions.PathParameters.Add("item", MattermostClient.Net.Client.ClientUtils.ParameterToString(item)); // path parameter

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<Object>("/plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ItemDelete", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update an item of a playbook run&#39;s checklist Update the title and the slash command of an item in one of the playbook run&#39;s checklists.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemRenameRequest">Update checklist item payload. (optional)</param>
        /// <returns></returns>
        public void ItemRename(string id, int checklist, int item, ItemRenameRequest? itemRenameRequest = default)
        {
            ItemRenameWithHttpInfo(id, checklist, item, itemRenameRequest);
        }

        /// <summary>
        /// Update an item of a playbook run&#39;s checklist Update the title and the slash command of an item in one of the playbook run&#39;s checklists.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemRenameRequest">Update checklist item payload. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> ItemRenameWithHttpInfo(string id, int checklist, int item, ItemRenameRequest? itemRenameRequest = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->ItemRename");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("checklist", MattermostClient.Net.Client.ClientUtils.ParameterToString(checklist)); // path parameter
            localVarRequestOptions.PathParameters.Add("item", MattermostClient.Net.Client.ClientUtils.ParameterToString(item)); // path parameter
            localVarRequestOptions.Data = itemRenameRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Object>("/plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ItemRename", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update an item of a playbook run&#39;s checklist Update the title and the slash command of an item in one of the playbook run&#39;s checklists.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemRenameRequest">Update checklist item payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task ItemRenameAsync(string id, int checklist, int item, ItemRenameRequest? itemRenameRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            await ItemRenameWithHttpInfoAsync(id, checklist, item, itemRenameRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Update an item of a playbook run&#39;s checklist Update the title and the slash command of an item in one of the playbook run&#39;s checklists.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemRenameRequest">Update checklist item payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> ItemRenameWithHttpInfoAsync(string id, int checklist, int item, ItemRenameRequest? itemRenameRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->ItemRename");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("checklist", MattermostClient.Net.Client.ClientUtils.ParameterToString(checklist)); // path parameter
            localVarRequestOptions.PathParameters.Add("item", MattermostClient.Net.Client.ClientUtils.ParameterToString(item)); // path parameter
            localVarRequestOptions.Data = itemRenameRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ItemRename", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Run an item&#39;s slash command 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will be executed.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will be executed.</param>
        /// <param name="item">Zero-based index of the item whose slash command will be executed.</param>
        /// <returns>TriggerIdReturn</returns>
        public TriggerIdReturn ItemRun(string id, int checklist, int item)
        {
            MattermostClient.Net.Client.ApiResponse<TriggerIdReturn> localVarResponse = ItemRunWithHttpInfo(id, checklist, item);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Run an item&#39;s slash command 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will be executed.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will be executed.</param>
        /// <param name="item">Zero-based index of the item whose slash command will be executed.</param>
        /// <returns>ApiResponse of TriggerIdReturn</returns>
        public MattermostClient.Net.Client.ApiResponse<TriggerIdReturn> ItemRunWithHttpInfo(string id, int checklist, int item)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->ItemRun");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("checklist", MattermostClient.Net.Client.ClientUtils.ParameterToString(checklist)); // path parameter
            localVarRequestOptions.PathParameters.Add("item", MattermostClient.Net.Client.ClientUtils.ParameterToString(item)); // path parameter

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<TriggerIdReturn>("/plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}/run", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ItemRun", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Run an item&#39;s slash command 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will be executed.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will be executed.</param>
        /// <param name="item">Zero-based index of the item whose slash command will be executed.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of TriggerIdReturn</returns>
        public async System.Threading.Tasks.Task<TriggerIdReturn> ItemRunAsync(string id, int checklist, int item, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<TriggerIdReturn> localVarResponse = await ItemRunWithHttpInfoAsync(id, checklist, item, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Run an item&#39;s slash command 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will be executed.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will be executed.</param>
        /// <param name="item">Zero-based index of the item whose slash command will be executed.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (TriggerIdReturn)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<TriggerIdReturn>> ItemRunWithHttpInfoAsync(string id, int checklist, int item, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->ItemRun");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("checklist", MattermostClient.Net.Client.ClientUtils.ParameterToString(checklist)); // path parameter
            localVarRequestOptions.PathParameters.Add("item", MattermostClient.Net.Client.ClientUtils.ParameterToString(item)); // path parameter

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<TriggerIdReturn>("/plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}/run", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ItemRun", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update the assignee of an item 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will get a new assignee.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will get a new assignee.</param>
        /// <param name="item">Zero-based index of the item that will get a new assignee.</param>
        /// <param name="itemSetAssigneeRequest">User ID of the new assignee. (optional)</param>
        /// <returns></returns>
        public void ItemSetAssignee(string id, int checklist, int item, ItemSetAssigneeRequest? itemSetAssigneeRequest = default)
        {
            ItemSetAssigneeWithHttpInfo(id, checklist, item, itemSetAssigneeRequest);
        }

        /// <summary>
        /// Update the assignee of an item 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will get a new assignee.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will get a new assignee.</param>
        /// <param name="item">Zero-based index of the item that will get a new assignee.</param>
        /// <param name="itemSetAssigneeRequest">User ID of the new assignee. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> ItemSetAssigneeWithHttpInfo(string id, int checklist, int item, ItemSetAssigneeRequest? itemSetAssigneeRequest = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->ItemSetAssignee");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("checklist", MattermostClient.Net.Client.ClientUtils.ParameterToString(checklist)); // path parameter
            localVarRequestOptions.PathParameters.Add("item", MattermostClient.Net.Client.ClientUtils.ParameterToString(item)); // path parameter
            localVarRequestOptions.Data = itemSetAssigneeRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Object>("/plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}/assignee", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ItemSetAssignee", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update the assignee of an item 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will get a new assignee.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will get a new assignee.</param>
        /// <param name="item">Zero-based index of the item that will get a new assignee.</param>
        /// <param name="itemSetAssigneeRequest">User ID of the new assignee. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task ItemSetAssigneeAsync(string id, int checklist, int item, ItemSetAssigneeRequest? itemSetAssigneeRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            await ItemSetAssigneeWithHttpInfoAsync(id, checklist, item, itemSetAssigneeRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Update the assignee of an item 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose item will get a new assignee.</param>
        /// <param name="checklist">Zero-based index of the checklist whose item will get a new assignee.</param>
        /// <param name="item">Zero-based index of the item that will get a new assignee.</param>
        /// <param name="itemSetAssigneeRequest">User ID of the new assignee. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> ItemSetAssigneeWithHttpInfoAsync(string id, int checklist, int item, ItemSetAssigneeRequest? itemSetAssigneeRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->ItemSetAssignee");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("checklist", MattermostClient.Net.Client.ClientUtils.ParameterToString(checklist)); // path parameter
            localVarRequestOptions.PathParameters.Add("item", MattermostClient.Net.Client.ClientUtils.ParameterToString(item)); // path parameter
            localVarRequestOptions.Data = itemSetAssigneeRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}/assignee", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ItemSetAssignee", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update the state of an item 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemSetStateRequest">Update checklist item&#39;s state payload. (optional)</param>
        /// <returns></returns>
        public void ItemSetState(string id, int checklist, int item, ItemSetStateRequest? itemSetStateRequest = default)
        {
            ItemSetStateWithHttpInfo(id, checklist, item, itemSetStateRequest);
        }

        /// <summary>
        /// Update the state of an item 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemSetStateRequest">Update checklist item&#39;s state payload. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> ItemSetStateWithHttpInfo(string id, int checklist, int item, ItemSetStateRequest? itemSetStateRequest = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->ItemSetState");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("checklist", MattermostClient.Net.Client.ClientUtils.ParameterToString(checklist)); // path parameter
            localVarRequestOptions.PathParameters.Add("item", MattermostClient.Net.Client.ClientUtils.ParameterToString(item)); // path parameter
            localVarRequestOptions.Data = itemSetStateRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Object>("/plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}/state", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ItemSetState", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update the state of an item 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemSetStateRequest">Update checklist item&#39;s state payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task ItemSetStateAsync(string id, int checklist, int item, ItemSetStateRequest? itemSetStateRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            await ItemSetStateWithHttpInfoAsync(id, checklist, item, itemSetStateRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Update the state of an item 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="item">Zero-based index of the item to modify.</param>
        /// <param name="itemSetStateRequest">Update checklist item&#39;s state payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> ItemSetStateWithHttpInfoAsync(string id, int checklist, int item, ItemSetStateRequest? itemSetStateRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->ItemSetState");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("checklist", MattermostClient.Net.Client.ClientUtils.ParameterToString(checklist)); // path parameter
            localVarRequestOptions.PathParameters.Add("item", MattermostClient.Net.Client.ClientUtils.ParameterToString(item)); // path parameter
            localVarRequestOptions.Data = itemSetStateRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}/state", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ItemSetState", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List all playbook runs Retrieve a paged list of playbook runs, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team or owner ID.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="page">Zero-based index of the page to request. (optional, default to 0)</param>
        /// <param name="perPage">Number of playbook runs to return per page. (optional, default to 1000)</param>
        /// <param name="sort">Field to sort the returned playbook runs by. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs. (optional, default to desc)</param>
        /// <param name="statuses">The returned list will contain only the playbook runs with the specified statuses. (optional)</param>
        /// <param name="ownerUserId">The returned list will contain only the playbook runs commanded by this user. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="participantId">The returned list will contain only the playbook runs for which the given user is a participant. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the playbook runs whose name contains the search term. (optional)</param>
        /// <param name="channelId">The returned list will contain only the playbook runs associated with this channel ID. (optional)</param>
        /// <param name="omitEnded">When set to true, only active runs (with EndAt &#x3D; 0) are returned. When false or omitted, both active and ended runs are returned. (optional, default to false)</param>
        /// <param name="since">Return only PlaybookRuns created/modified since the given timestamp (in milliseconds). (optional)</param>
        /// <returns>PlaybookRunList</returns>
        public PlaybookRunList ListPlaybookRuns(string teamId, int? page = default, int? perPage = default, string? sort = default, string? direction = default, List<string>? statuses = default, string? ownerUserId = default, string? participantId = default, string? searchTerm = default, string? channelId = default, bool? omitEnded = default, long? since = default)
        {
            MattermostClient.Net.Client.ApiResponse<PlaybookRunList> localVarResponse = ListPlaybookRunsWithHttpInfo(teamId, page, perPage, sort, direction, statuses, ownerUserId, participantId, searchTerm, channelId, omitEnded, since);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List all playbook runs Retrieve a paged list of playbook runs, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team or owner ID.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="page">Zero-based index of the page to request. (optional, default to 0)</param>
        /// <param name="perPage">Number of playbook runs to return per page. (optional, default to 1000)</param>
        /// <param name="sort">Field to sort the returned playbook runs by. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs. (optional, default to desc)</param>
        /// <param name="statuses">The returned list will contain only the playbook runs with the specified statuses. (optional)</param>
        /// <param name="ownerUserId">The returned list will contain only the playbook runs commanded by this user. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="participantId">The returned list will contain only the playbook runs for which the given user is a participant. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the playbook runs whose name contains the search term. (optional)</param>
        /// <param name="channelId">The returned list will contain only the playbook runs associated with this channel ID. (optional)</param>
        /// <param name="omitEnded">When set to true, only active runs (with EndAt &#x3D; 0) are returned. When false or omitted, both active and ended runs are returned. (optional, default to false)</param>
        /// <param name="since">Return only PlaybookRuns created/modified since the given timestamp (in milliseconds). (optional)</param>
        /// <returns>ApiResponse of PlaybookRunList</returns>
        public MattermostClient.Net.Client.ApiResponse<PlaybookRunList> ListPlaybookRunsWithHttpInfo(string teamId, int? page = default, int? perPage = default, string? sort = default, string? direction = default, List<string>? statuses = default, string? ownerUserId = default, string? participantId = default, string? searchTerm = default, string? channelId = default, bool? omitEnded = default, long? since = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling PlaybookRunsApi->ListPlaybookRuns");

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

            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_id", teamId));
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
            if (direction != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "direction", direction));
            }
            if (statuses != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("multi", "statuses", statuses));
            }
            if (ownerUserId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "owner_user_id", ownerUserId));
            }
            if (participantId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "participant_id", participantId));
            }
            if (searchTerm != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "search_term", searchTerm));
            }
            if (channelId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "channel_id", channelId));
            }
            if (omitEnded != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "omit_ended", omitEnded));
            }
            if (since != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "since", since));
            }

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<PlaybookRunList>("/plugins/playbooks/api/v0/runs", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ListPlaybookRuns", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List all playbook runs Retrieve a paged list of playbook runs, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team or owner ID.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="page">Zero-based index of the page to request. (optional, default to 0)</param>
        /// <param name="perPage">Number of playbook runs to return per page. (optional, default to 1000)</param>
        /// <param name="sort">Field to sort the returned playbook runs by. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs. (optional, default to desc)</param>
        /// <param name="statuses">The returned list will contain only the playbook runs with the specified statuses. (optional)</param>
        /// <param name="ownerUserId">The returned list will contain only the playbook runs commanded by this user. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="participantId">The returned list will contain only the playbook runs for which the given user is a participant. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the playbook runs whose name contains the search term. (optional)</param>
        /// <param name="channelId">The returned list will contain only the playbook runs associated with this channel ID. (optional)</param>
        /// <param name="omitEnded">When set to true, only active runs (with EndAt &#x3D; 0) are returned. When false or omitted, both active and ended runs are returned. (optional, default to false)</param>
        /// <param name="since">Return only PlaybookRuns created/modified since the given timestamp (in milliseconds). (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PlaybookRunList</returns>
        public async System.Threading.Tasks.Task<PlaybookRunList> ListPlaybookRunsAsync(string teamId, int? page = default, int? perPage = default, string? sort = default, string? direction = default, List<string>? statuses = default, string? ownerUserId = default, string? participantId = default, string? searchTerm = default, string? channelId = default, bool? omitEnded = default, long? since = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<PlaybookRunList> localVarResponse = await ListPlaybookRunsWithHttpInfoAsync(teamId, page, perPage, sort, direction, statuses, ownerUserId, participantId, searchTerm, channelId, omitEnded, since, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List all playbook runs Retrieve a paged list of playbook runs, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team or owner ID.
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="teamId">ID of the team to filter by.</param>
        /// <param name="page">Zero-based index of the page to request. (optional, default to 0)</param>
        /// <param name="perPage">Number of playbook runs to return per page. (optional, default to 1000)</param>
        /// <param name="sort">Field to sort the returned playbook runs by. (optional, default to create_at)</param>
        /// <param name="direction">Direction (ascending or descending) followed by the sorting of the playbook runs. (optional, default to desc)</param>
        /// <param name="statuses">The returned list will contain only the playbook runs with the specified statuses. (optional)</param>
        /// <param name="ownerUserId">The returned list will contain only the playbook runs commanded by this user. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="participantId">The returned list will contain only the playbook runs for which the given user is a participant. Specify \&quot;me\&quot; for current user. (optional)</param>
        /// <param name="searchTerm">The returned list will contain only the playbook runs whose name contains the search term. (optional)</param>
        /// <param name="channelId">The returned list will contain only the playbook runs associated with this channel ID. (optional)</param>
        /// <param name="omitEnded">When set to true, only active runs (with EndAt &#x3D; 0) are returned. When false or omitted, both active and ended runs are returned. (optional, default to false)</param>
        /// <param name="since">Return only PlaybookRuns created/modified since the given timestamp (in milliseconds). (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PlaybookRunList)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<PlaybookRunList>> ListPlaybookRunsWithHttpInfoAsync(string teamId, int? page = default, int? perPage = default, string? sort = default, string? direction = default, List<string>? statuses = default, string? ownerUserId = default, string? participantId = default, string? searchTerm = default, string? channelId = default, bool? omitEnded = default, long? since = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'teamId' is set
            if (teamId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'teamId' when calling PlaybookRunsApi->ListPlaybookRuns");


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

            localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "team_id", teamId));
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
            if (direction != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "direction", direction));
            }
            if (statuses != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("multi", "statuses", statuses));
            }
            if (ownerUserId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "owner_user_id", ownerUserId));
            }
            if (participantId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "participant_id", participantId));
            }
            if (searchTerm != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "search_term", searchTerm));
            }
            if (channelId != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "channel_id", channelId));
            }
            if (omitEnded != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "omit_ended", omitEnded));
            }
            if (since != null)
            {
                localVarRequestOptions.QueryParameters.Add(MattermostClient.Net.Client.ClientUtils.ParameterToMultiMap("", "since", since));
            }

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<PlaybookRunList>("/plugins/playbooks/api/v0/runs", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ListPlaybookRuns", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Reorder an item in a playbook run&#39;s checklist 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="reoderChecklistItemRequest">Reorder checklist item payload. (optional)</param>
        /// <returns></returns>
        public void ReoderChecklistItem(string id, int checklist, ReoderChecklistItemRequest? reoderChecklistItemRequest = default)
        {
            ReoderChecklistItemWithHttpInfo(id, checklist, reoderChecklistItemRequest);
        }

        /// <summary>
        /// Reorder an item in a playbook run&#39;s checklist 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="reoderChecklistItemRequest">Reorder checklist item payload. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> ReoderChecklistItemWithHttpInfo(string id, int checklist, ReoderChecklistItemRequest? reoderChecklistItemRequest = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->ReoderChecklistItem");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("checklist", MattermostClient.Net.Client.ClientUtils.ParameterToString(checklist)); // path parameter
            localVarRequestOptions.Data = reoderChecklistItemRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Object>("/plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/reorder", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ReoderChecklistItem", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Reorder an item in a playbook run&#39;s checklist 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="reoderChecklistItemRequest">Reorder checklist item payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task ReoderChecklistItemAsync(string id, int checklist, ReoderChecklistItemRequest? reoderChecklistItemRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            await ReoderChecklistItemWithHttpInfoAsync(id, checklist, reoderChecklistItemRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Reorder an item in a playbook run&#39;s checklist 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run whose checklist will be modified.</param>
        /// <param name="checklist">Zero-based index of the checklist to modify.</param>
        /// <param name="reoderChecklistItemRequest">Reorder checklist item payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> ReoderChecklistItemWithHttpInfoAsync(string id, int checklist, ReoderChecklistItemRequest? reoderChecklistItemRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->ReoderChecklistItem");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("checklist", MattermostClient.Net.Client.ClientUtils.ParameterToString(checklist)); // path parameter
            localVarRequestOptions.Data = reoderChecklistItemRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/reorder", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ReoderChecklistItem", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restart a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to restart.</param>
        /// <returns></returns>
        public void RestartPlaybookRun(string id)
        {
            RestartPlaybookRunWithHttpInfo(id);
        }

        /// <summary>
        /// Restart a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to restart.</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> RestartPlaybookRunWithHttpInfo(string id)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->RestartPlaybookRun");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<Object>("/plugins/playbooks/api/v0/runs/{id}/restart", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestartPlaybookRun", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restart a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to restart.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task RestartPlaybookRunAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            await RestartPlaybookRunWithHttpInfoAsync(id, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Restart a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to restart.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> RestartPlaybookRunWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->RestartPlaybookRun");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<Object>("/plugins/playbooks/api/v0/runs/{id}/restart", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestartPlaybookRun", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set a property value for a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to set property value for.</param>
        /// <param name="fieldId">ID of the property field to set value for.</param>
        /// <param name="propertyValueRequest">Property value payload (optional)</param>
        /// <returns>PropertyValue</returns>
        public PropertyValue SetRunPropertyValue(string id, string fieldId, PropertyValueRequest? propertyValueRequest = default)
        {
            MattermostClient.Net.Client.ApiResponse<PropertyValue> localVarResponse = SetRunPropertyValueWithHttpInfo(id, fieldId, propertyValueRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set a property value for a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to set property value for.</param>
        /// <param name="fieldId">ID of the property field to set value for.</param>
        /// <param name="propertyValueRequest">Property value payload (optional)</param>
        /// <returns>ApiResponse of PropertyValue</returns>
        public MattermostClient.Net.Client.ApiResponse<PropertyValue> SetRunPropertyValueWithHttpInfo(string id, string fieldId, PropertyValueRequest? propertyValueRequest = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->SetRunPropertyValue");

            // verify the required parameter 'fieldId' is set
            if (fieldId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fieldId' when calling PlaybookRunsApi->SetRunPropertyValue");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("field_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fieldId)); // path parameter
            localVarRequestOptions.Data = propertyValueRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Put<PropertyValue>("/plugins/playbooks/api/v0/runs/{id}/property_fields/{field_id}/value", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetRunPropertyValue", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set a property value for a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to set property value for.</param>
        /// <param name="fieldId">ID of the property field to set value for.</param>
        /// <param name="propertyValueRequest">Property value payload (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PropertyValue</returns>
        public async System.Threading.Tasks.Task<PropertyValue> SetRunPropertyValueAsync(string id, string fieldId, PropertyValueRequest? propertyValueRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<PropertyValue> localVarResponse = await SetRunPropertyValueWithHttpInfoAsync(id, fieldId, propertyValueRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set a property value for a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to set property value for.</param>
        /// <param name="fieldId">ID of the property field to set value for.</param>
        /// <param name="propertyValueRequest">Property value payload (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PropertyValue)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<PropertyValue>> SetRunPropertyValueWithHttpInfoAsync(string id, string fieldId, PropertyValueRequest? propertyValueRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->SetRunPropertyValue");

            // verify the required parameter 'fieldId' is set
            if (fieldId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fieldId' when calling PlaybookRunsApi->SetRunPropertyValue");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.PathParameters.Add("field_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fieldId)); // path parameter
            localVarRequestOptions.Data = propertyValueRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PutAsync<PropertyValue>("/plugins/playbooks/api/v0/runs/{id}/property_fields/{field_id}/value", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetRunPropertyValue", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a playbook run&#39;s status 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to update.</param>
        /// <param name="statusRequest">Payload to change the playbook run&#39;s status update message. (optional)</param>
        /// <returns></returns>
        public void Status(string id, StatusRequest? statusRequest = default)
        {
            StatusWithHttpInfo(id, statusRequest);
        }

        /// <summary>
        /// Update a playbook run&#39;s status 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to update.</param>
        /// <param name="statusRequest">Payload to change the playbook run&#39;s status update message. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> StatusWithHttpInfo(string id, StatusRequest? statusRequest = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->Status");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.Data = statusRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/plugins/playbooks/api/v0/runs/{id}/status", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("Status", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a playbook run&#39;s status 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to update.</param>
        /// <param name="statusRequest">Payload to change the playbook run&#39;s status update message. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task StatusAsync(string id, StatusRequest? statusRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            await StatusWithHttpInfoAsync(id, statusRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Update a playbook run&#39;s status 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to update.</param>
        /// <param name="statusRequest">Payload to change the playbook run&#39;s status update message. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> StatusWithHttpInfoAsync(string id, StatusRequest? statusRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->Status");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.Data = statusRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/plugins/playbooks/api/v0/runs/{id}/status", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("Status", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <param name="updatePlaybookRunRequest">Playbook run update payload. (optional)</param>
        /// <returns></returns>
        public void UpdatePlaybookRun(string id, UpdatePlaybookRunRequest? updatePlaybookRunRequest = default)
        {
            UpdatePlaybookRunWithHttpInfo(id, updatePlaybookRunRequest);
        }

        /// <summary>
        /// Update a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <param name="updatePlaybookRunRequest">Playbook run update payload. (optional)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> UpdatePlaybookRunWithHttpInfo(string id, UpdatePlaybookRunRequest? updatePlaybookRunRequest = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->UpdatePlaybookRun");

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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.Data = updatePlaybookRunRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Patch<Object>("/plugins/playbooks/api/v0/runs/{id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdatePlaybookRun", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <param name="updatePlaybookRunRequest">Playbook run update payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task UpdatePlaybookRunAsync(string id, UpdatePlaybookRunRequest? updatePlaybookRunRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            await UpdatePlaybookRunWithHttpInfoAsync(id, updatePlaybookRunRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Update a playbook run 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="id">ID of the playbook run to retrieve.</param>
        /// <param name="updatePlaybookRunRequest">Playbook run update payload. (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> UpdatePlaybookRunWithHttpInfoAsync(string id, UpdatePlaybookRunRequest? updatePlaybookRunRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'id' is set
            if (id == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'id' when calling PlaybookRunsApi->UpdatePlaybookRun");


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

            localVarRequestOptions.PathParameters.Add("id", MattermostClient.Net.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.Data = updatePlaybookRunRequest;

            // authentication (BearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PatchAsync<Object>("/plugins/playbooks/api/v0/runs/{id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdatePlaybookRun", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
