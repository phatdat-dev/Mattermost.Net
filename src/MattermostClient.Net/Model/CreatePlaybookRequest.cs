/*
 * Mattermost API
 *
 * The Mattermost Web Services API enables Mattermost clients and third-party applications to interact with Mattermost servers.  [Official JavaScript and Golang drivers](#/#official-drivers) are available to simplify API integration.  By using this API, you agree to our [terms of service](https://about.mattermost.com/default-terms/).  [Find out more about Mattermost](https://about.mattermost.com/) ## Contents ### Core Concepts * [Schema & Conventions](#/#schema- -conventions) * [Authentication](#/#authentication) * [Rate Limiting](#/#rate-limiting) * [Error Handling](#/#error-handling) * [WebSocket](#/#websocket)    * [Authentication](#/#authentication-1)    * [Websocket Events](#/#websocket-events)    * [Websocket API](#/#websocket-api)  ### Drivers * [Official Drivers](#/#official-drivers) * [Community-built Drivers](#/#community-built-drivers) ### Community * [Support](#/#support) * [Contributing](#/#contributing)  ## Schema & Conventions - All API access is through HTTP(S) requests at `your-mattermost-url/api/v4`. - All request and response bodies are `application/json`. - When using endpoints that require a user id, the string `me` can be used in place of the user id to indicate the action is to be taken for the logged in user. - For all endpoints that implement pagination via the `per_page` parameter:    - Maximum items per page: 200 (requests exceeding this will be silently truncated)    - Default value if a paged API requires a `per_page` parameter and it is not provided: 60  ## Authentication    There are multiple ways to authenticate against the Mattermost API.    All examples assume there is a Mattermost instance running at http://localhost:8065.    ### Session Token    Make an HTTP POST to `your-mattermost-url/api/v4/users/login` with a JSON   body indicating the user's `login_id`, `password` and optionally the MFA   `token`. The `login_id` can be an email, username or an AD/LDAP ID   depending on the system's configuration.    ```bash   curl -i -d '{\"login_id\":\"someone@nowhere.com\",\"password\":\"thisisabadpassword\"}' http://localhost:8065/api/v4/users/login   ```    NOTE: If you're running cURL on windows, you will have to change the single quotes to double quotes, and escape the inner double quotes with backslash, like below:     ```bash   curl -i -d \"{\\\"login_id\\\":\\\"someone@nowhere.com\\\",\\\"password\\\":\\\"thisisabadpassword\\\"}\" http://localhost:8065/api/v4/users/login   ```    If successful, the response will contain a `Token` header and a user object in the body.    ```http   HTTP/1.1 200 OK   Content-Type: application/json   Permissions-Policy:   Referrer-Policy: no-referrer   Token: ckh3t4knu3fzujt76o57f5jo4w   Vary: Origin   Vary: Accept-Encoding   X-Content-Type-Options: nosniff   X-Request-Id: bk3uzm335jr9tnoh4mcsybmmjr   X-Version-Id: 10.6.0.13685270376.215f100adf6ccda09afcaaa84ac4bfbd.true   Date: Fri, 28 Mar 2025 09:33:22 GMT   Content-Length: 796    {{user object as json}}   ```    Include the `Token` as part of the `Authorization` header on your future API requests with the `Bearer` method.    ```bash   curl -i -H 'Authorization: Bearer ckh3t4knu3fzujt76o57f5jo4w' http://localhost:8065/api/v4/users/me   ```   Alternatively, include the `Token` as your `MMAUTHTOKEN` cookie value on you future API requests:    ```bash   curl -i -H 'Cookie: MMAUTHTOKEN=ckh3t4knu3fzujt76o57f5jo4w' http://localhost:8065/api/v4/users/me   ```     You should now be able to access the API as the user you logged in as.     ### Personal Access Tokens    Using [personal access tokens](https://developers.mattermost.com/integrate/reference/personal-access-token/) is very similar to using a session token. The only real difference is that session tokens will expire, while personal access tokens will live until they are manually revoked by the user or an admin.    Just like session tokens, include the personal access token as part of the `Authorization` header in your requests using the `Bearer` method. Assuming our personal access token is `9xuqwrwgstrb3mzrxb83nb357a`, we could use it as shown below.    ```bash   curl -i -H 'Authorization: Bearer 9xuqwrwgstrb3mzrxb83nb357a' http://localhost:8065/api/v4/users/me   ```  ## Rate Limiting   Whenever you make an HTTP request to the Mattermost API you might notice   the following headers included in the response:    ```http   X-Ratelimit-Limit: 10   X-Ratelimit-Remaining: 9   X-Ratelimit-Reset: 1441983590   ```     These headers are telling you your current rate limit status.     | Header                  | Description                                                        |   |:- -- -- -- -- -- -- -- -- -- -- --|:- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --|   | X-Ratelimit-Limit      | The maximum number of requests you can make per second.            |   | X-Ratelimit-Remaining  | The number of requests remaining in the current window.            |   | X-Ratelimit-Reset      | The remaining UTC epoch seconds before the rate limit resets.      |    If you exceed your rate limit for a window you will receive the following error in the body of the response:    ```http   HTTP/1.1 429 Too Many Requests   Date: Tue, 10 Sep 2015 11:20:28 GMT   X-RateLimit-Limit: 10   X-RateLimit-Remaining: 0   X-RateLimit-Reset: 1    limit exceeded   ```  ## Error Handling    All errors will return an appropriate HTTP response code along with the   following JSON body:    ```json   {       \"id\": \"the.error.id\",       \"message\": \"Something went wrong\", // the reason for the error       \"request_id\": \"\", // the ID of the request       \"status_code\": 0, // the HTTP status code       \"is_oauth\": false // whether the error is OAuth specific   }    ```  ## WebSocket  In addition to the HTTP RESTful web service, Mattermost also offers a WebSocket event delivery system and some API functionality.   To connect to the WebSocket follow the standard opening handshake as [defined by the RFC specification](https://tools.ietf.org/html/rfc6455#section-1.3) to the `/api/v4/websocket` endpoint of Mattermost.   ### Authentication    The Mattermost WebSocket can be authenticated using [the standard API authentication methods](/#/#authentication) (by a cookie or with an explicit Authorization header) or through an authentication challenge. If you're authenticating from a browser and have logged in with the Mattermost API, your authentication cookie should already be set. This is how the Mattermost webapp authenticates with the WebSocket.    To authenticate with an authentication challenge, first connect the WebSocket and then send the following JSON over the connection:     ```json   {     \"seq\": 1,     \"action\": \"authentication_challenge\",     \"data\": {       \"token\": \"mattermosttokengoeshere\"     }   }   ```    If successful, you will receive a standard OK response over the WebSocket connection:     ```json   {     \"status\": \"OK\",     \"seq_reply\": 1   }   ```    Once successfully authenticated, the server will pass a `hello` WebSocket event containing server version over the connection.  ### Websocket Events    WebSocket events are primarily used to alert the client to changes in Mattermost, such as delivering new posts or alerting the client that another user is typing in a channel.    Events on the WebSocket will have the form:    ```json   {     \"event\": \"hello\",     \"data\": {       \"server_version\": \"3.6.0.1451.1c38da627ebb4e3635677db6939e9195\"     },     \"broadcast\":{       \"omit_users\": null,       \"user_id\": \"ay5sq51sebfh58ktrce5ijtcwy\",       \"channel_id\": \"\",       \"team_id\": \"\"     },     \"seq\": 0   }   ```    The `event` field indicates the event type, `data` contains any data relevant to the event and `broadcast` contains information about who the event was sent to. For example, the above example has `user_id` set to \"ay5sq51sebfh58ktrce5ijtcwy\" meaning that only the user with that ID received this event broadcast. The `omit_users` field can contain an array of user IDs that were specifically omitted from receiving the event.    The list of Mattermost WebSocket events are:    - added_to_team   - authentication_challenge   - channel_converted   - channel_created   - channel_deleted   - channel_member_updated   - channel_updated   - channel_viewed   - config_changed   - delete_team   - direct_added   - emoji_added   - ephemeral_message   - group_added   - hello   - leave_team   - license_changed   - memberrole_updated   - new_user   - plugin_disabled   - plugin_enabled   - plugin_statuses_changed   - post_deleted   - post_edited   - post_unread   - posted   - preference_changed   - preferences_changed   - preferences_deleted   - reaction_added   - reaction_removed   - response   - role_updated   - status_change   - typing   - update_team   - user_added   - user_removed   - user_role_updated   - user_updated   - dialog_opened   - thread_updated   - thread_follow_changed   - thread_read_changed  ### Websocket API    Mattermost has some basic support for WebSocket APIs. A connected WebSocket can make requests by sending the following over the connection:    ```json   {     \"action\": \"user_typing\",     \"seq\": 2,     \"data\": {       \"channel_id\": \"nhze199c4j87ped4wannrjdt9c\",       \"parent_id\": \"\"     }   }   ```    This is an example of making a `user_typing` request, with the purpose of alerting the server that the connected client has begun typing in a channel or thread. The `action` field indicates what is being requested, and performs a similar duty as the route in a HTTP API. The `data` field is used to add any additional data along with the request. The server supports binary websocket messages as well in case the client has such a requirement.    The `seq` or sequence number is set by the client and should be incremented with every use. It is used to distinguish responses to requests that come down the WebSocket. For example, a standard response to the above request would be:     ```json   {     \"status\": \"OK\",     \"seq_reply\": 2   }   ```    Notice `seq_reply` is 2, matching the `seq` of the original request. Using this a client can distinguish which request the response is meant for.    If there was any information to respond with, it would be encapsulated in a `data` field.    In the case of an error, the response would be:     ```json   {     \"status\": \"FAIL\",     \"seq_reply\": 2,     \"error\": {       \"id\": \"some.error.id.here\",       \"message\": \"Some error message here\"     }   }   ```     The list of WebSocket API actions is:    - user_typing   - get_statuses   - get_statuses_by_ids     To see how these actions work, please refer to either the [Golang WebSocket driver](https://github.com/mattermost/mattermost/blob/master/server/public/model/websocket_client.go) or our [JavaScript WebSocket driver](https://github.com/mattermost/mattermost/blob/master/webapp/platform/client/src/websocket.ts).  ## Drivers   The easiest way to interact with the Mattermost Web Service API is through   a language specific driver.    ### Official Drivers    * Mattermost JavaScript/TypeScript Driver     * [NPM](https://www.npmjs.com/package/@mattermost/client)     * [Source](https://github.com/mattermost/mattermost/tree/master/webapp/platform/client)    * [Mattermost Golang Driver](https://pkg.go.dev/github.com/mattermost/mattermost/server/public/model#Client4)    ### Community-built Drivers    For community-built drivers and API wrappers, see [our app directory](https://mattermost.com/marketplace-category/mattermost-developers-tools/).  ## Support Mattermost core committers work with the community to keep the API documentation up-to-date. If you have questions on API routes not listed in this reference, you can: - [Join the Mattermost community server](https://community.mattermost.com) to ask questions in the Developers channel - Contact us at feedback@mattermost.com  [Bug reports](https://github.com/mattermost/mattermost/issues) in the documentation or the API are also welcome, as are pull requests to fix the issues.  ## Contributing When you have answers to API questions not addressed in our documentation we ask you to consider making a pull request to improve our reference. Small and large changes are all welcome.  We also have [Help Wanted tickets](https://github.com/mattermost/mattermost/issues?q=is%3Aopen+is%3Aissue+label%3AArea%2FAPI) available for community members who would like to help others more easily use the APIs. We acknowledge everyone's contribution in the [release notes of our next version](https://docs.mattermost.com/administration/changelog.html#contributors).  The source code for this API reference is hosted at https://github.com/mattermost/mattermost/tree/master/api. 
 *
 * The version of the OpenAPI document: 4.0.0
 * Generated by: https://github.com/openapitools/openapi-generator.git
 */


using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations;
using FileParameter = MattermostClient.Net.Client.FileParameter;
using OpenAPIDateConverter = MattermostClient.Net.Client.OpenAPIDateConverter;

namespace MattermostClient.Net.Model
{
    /// <summary>
    /// CreatePlaybookRequest
    /// </summary>
    [DataContract(Name = "createPlaybook_request")]
    public partial class CreatePlaybookRequest : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePlaybookRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreatePlaybookRequest() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePlaybookRequest" /> class.
        /// </summary>
        /// <param name="title">The title of the playbook. (required).</param>
        /// <param name="description">The description of the playbook..</param>
        /// <param name="teamId">The identifier of the team where the playbook is in. (required).</param>
        /// <param name="createPublicPlaybookRun">A boolean indicating whether the playbook runs created from this playbook should be public or private. (required).</param>
        /// <param name="varPublic">A boolean indicating whether the playbook is licensed as public or private. Required &#39;true&#39; for free tier..</param>
        /// <param name="checklists">The stages defined by this playbook. (required).</param>
        /// <param name="memberIds">The identifiers of all the users that are members of this playbook. (required).</param>
        /// <param name="broadcastChannelIds">The IDs of the channels where all the status updates will be broadcasted. The team of the broadcast channel must be the same as the playbook&#39;s team..</param>
        /// <param name="invitedUserIds">A list with the IDs of the members to be automatically invited to the playbook run&#39;s channel as soon as the playbook run is created..</param>
        /// <param name="inviteUsersEnabled">Boolean that indicates whether the members declared in invited_user_ids will be automatically invited..</param>
        /// <param name="defaultOwnerId">User ID of the member that will be automatically assigned as owner as soon as the playbook run is created. If the member is not part of the playbook run&#39;s channel or is not included in the invited_user_ids list, they will be automatically invited to the channel..</param>
        /// <param name="defaultOwnerEnabled">Boolean that indicates whether the member declared in default_owner_id will be automatically assigned as owner..</param>
        /// <param name="announcementChannelId">ID of the channel where the playbook run will be automatically announced as soon as the playbook run is created..</param>
        /// <param name="announcementChannelEnabled">Boolean that indicates whether the playbook run creation will be announced in the channel declared in announcement_channel_id..</param>
        /// <param name="webhookOnCreationUrl">An absolute URL where a POST request will be sent as soon as the playbook run is created. The allowed protocols are HTTP and HTTPS..</param>
        /// <param name="webhookOnCreationEnabled">Boolean that indicates whether the webhook declared in webhook_on_creation_url will be automatically sent..</param>
        /// <param name="webhookOnStatusUpdateUrl">An absolute URL where a POST request will be sent as soon as the playbook run&#39;s status is updated. The allowed protocols are HTTP and HTTPS..</param>
        /// <param name="webhookOnStatusUpdateEnabled">Boolean that indicates whether the webhook declared in webhook_on_status_update_url will be automatically sent..</param>
        public CreatePlaybookRequest(string title = default, string description = default, string teamId = default, bool createPublicPlaybookRun = default, bool varPublic = default, List<CreatePlaybookRequestChecklistsInner> checklists = default, List<string> memberIds = default, List<string> broadcastChannelIds = default, List<string> invitedUserIds = default, bool inviteUsersEnabled = default, string defaultOwnerId = default, string defaultOwnerEnabled = default, string announcementChannelId = default, bool announcementChannelEnabled = default, string webhookOnCreationUrl = default, bool webhookOnCreationEnabled = default, string webhookOnStatusUpdateUrl = default, bool webhookOnStatusUpdateEnabled = default)
        {
            // to ensure "title" is required (not null)
            if (title == null)
            {
                throw new ArgumentNullException("title is a required property for CreatePlaybookRequest and cannot be null");
            }
            this.Title = title;
            // to ensure "teamId" is required (not null)
            if (teamId == null)
            {
                throw new ArgumentNullException("teamId is a required property for CreatePlaybookRequest and cannot be null");
            }
            this.TeamId = teamId;
            this.CreatePublicPlaybookRun = createPublicPlaybookRun;
            // to ensure "checklists" is required (not null)
            if (checklists == null)
            {
                throw new ArgumentNullException("checklists is a required property for CreatePlaybookRequest and cannot be null");
            }
            this.Checklists = checklists;
            // to ensure "memberIds" is required (not null)
            if (memberIds == null)
            {
                throw new ArgumentNullException("memberIds is a required property for CreatePlaybookRequest and cannot be null");
            }
            this.MemberIds = memberIds;
            this.Description = description;
            this.Public = varPublic;
            this.BroadcastChannelIds = broadcastChannelIds;
            this.InvitedUserIds = invitedUserIds;
            this.InviteUsersEnabled = inviteUsersEnabled;
            this.DefaultOwnerId = defaultOwnerId;
            this.DefaultOwnerEnabled = defaultOwnerEnabled;
            this.AnnouncementChannelId = announcementChannelId;
            this.AnnouncementChannelEnabled = announcementChannelEnabled;
            this.WebhookOnCreationUrl = webhookOnCreationUrl;
            this.WebhookOnCreationEnabled = webhookOnCreationEnabled;
            this.WebhookOnStatusUpdateUrl = webhookOnStatusUpdateUrl;
            this.WebhookOnStatusUpdateEnabled = webhookOnStatusUpdateEnabled;
        }

        /// <summary>
        /// The title of the playbook.
        /// </summary>
        /// <value>The title of the playbook.</value>
        /*
        <example>Cloud PlaybookRuns</example>
        */
        [DataMember(Name = "title", IsRequired = true, EmitDefaultValue = true)]
        public string Title { get; set; }

        /// <summary>
        /// The description of the playbook.
        /// </summary>
        /// <value>The description of the playbook.</value>
        /*
        <example>A playbook to follow when there is a playbook run regarding the availability of the cloud service.</example>
        */
        [DataMember(Name = "description", EmitDefaultValue = false)]
        public string Description { get; set; }

        /// <summary>
        /// The identifier of the team where the playbook is in.
        /// </summary>
        /// <value>The identifier of the team where the playbook is in.</value>
        /*
        <example>p03rbi6viyztysbqnkvcqyel2i</example>
        */
        [DataMember(Name = "team_id", IsRequired = true, EmitDefaultValue = true)]
        public string TeamId { get; set; }

        /// <summary>
        /// A boolean indicating whether the playbook runs created from this playbook should be public or private.
        /// </summary>
        /// <value>A boolean indicating whether the playbook runs created from this playbook should be public or private.</value>
        /*
        <example>true</example>
        */
        [DataMember(Name = "create_public_playbook_run", IsRequired = true, EmitDefaultValue = true)]
        public bool CreatePublicPlaybookRun { get; set; }

        /// <summary>
        /// A boolean indicating whether the playbook is licensed as public or private. Required &#39;true&#39; for free tier.
        /// </summary>
        /// <value>A boolean indicating whether the playbook is licensed as public or private. Required &#39;true&#39; for free tier.</value>
        /*
        <example>true</example>
        */
        [DataMember(Name = "public", EmitDefaultValue = true)]
        public bool Public { get; set; }

        /// <summary>
        /// The stages defined by this playbook.
        /// </summary>
        /// <value>The stages defined by this playbook.</value>
        [DataMember(Name = "checklists", IsRequired = true, EmitDefaultValue = true)]
        public List<CreatePlaybookRequestChecklistsInner> Checklists { get; set; }

        /// <summary>
        /// The identifiers of all the users that are members of this playbook.
        /// </summary>
        /// <value>The identifiers of all the users that are members of this playbook.</value>
        /*
        <example>ilh6s1j4yefbdhxhtlzt179i6m</example>
        */
        [DataMember(Name = "member_ids", IsRequired = true, EmitDefaultValue = true)]
        public List<string> MemberIds { get; set; }

        /// <summary>
        /// The IDs of the channels where all the status updates will be broadcasted. The team of the broadcast channel must be the same as the playbook&#39;s team.
        /// </summary>
        /// <value>The IDs of the channels where all the status updates will be broadcasted. The team of the broadcast channel must be the same as the playbook&#39;s team.</value>
        /*
        <example>2zh7rpashwfwapwaqyslmhwbax</example>
        */
        [DataMember(Name = "broadcast_channel_ids", EmitDefaultValue = false)]
        public List<string> BroadcastChannelIds { get; set; }

        /// <summary>
        /// A list with the IDs of the members to be automatically invited to the playbook run&#39;s channel as soon as the playbook run is created.
        /// </summary>
        /// <value>A list with the IDs of the members to be automatically invited to the playbook run&#39;s channel as soon as the playbook run is created.</value>
        /*
        <example>01kidjn9iozv7bist427w4gkjo</example>
        */
        [DataMember(Name = "invited_user_ids", EmitDefaultValue = false)]
        public List<string> InvitedUserIds { get; set; }

        /// <summary>
        /// Boolean that indicates whether the members declared in invited_user_ids will be automatically invited.
        /// </summary>
        /// <value>Boolean that indicates whether the members declared in invited_user_ids will be automatically invited.</value>
        /*
        <example>true</example>
        */
        [DataMember(Name = "invite_users_enabled", EmitDefaultValue = true)]
        public bool InviteUsersEnabled { get; set; }

        /// <summary>
        /// User ID of the member that will be automatically assigned as owner as soon as the playbook run is created. If the member is not part of the playbook run&#39;s channel or is not included in the invited_user_ids list, they will be automatically invited to the channel.
        /// </summary>
        /// <value>User ID of the member that will be automatically assigned as owner as soon as the playbook run is created. If the member is not part of the playbook run&#39;s channel or is not included in the invited_user_ids list, they will be automatically invited to the channel.</value>
        /*
        <example>9dtruav6d9ce3oqnc5pwhtqtfq</example>
        */
        [DataMember(Name = "default_owner_id", EmitDefaultValue = false)]
        public string DefaultOwnerId { get; set; }

        /// <summary>
        /// Boolean that indicates whether the member declared in default_owner_id will be automatically assigned as owner.
        /// </summary>
        /// <value>Boolean that indicates whether the member declared in default_owner_id will be automatically assigned as owner.</value>
        /*
        <example>true</example>
        */
        [DataMember(Name = "default_owner_enabled", EmitDefaultValue = false)]
        public string DefaultOwnerEnabled { get; set; }

        /// <summary>
        /// ID of the channel where the playbook run will be automatically announced as soon as the playbook run is created.
        /// </summary>
        /// <value>ID of the channel where the playbook run will be automatically announced as soon as the playbook run is created.</value>
        /*
        <example>8iofau5swv32l6qtk3vlxgobta</example>
        */
        [DataMember(Name = "announcement_channel_id", EmitDefaultValue = false)]
        public string AnnouncementChannelId { get; set; }

        /// <summary>
        /// Boolean that indicates whether the playbook run creation will be announced in the channel declared in announcement_channel_id.
        /// </summary>
        /// <value>Boolean that indicates whether the playbook run creation will be announced in the channel declared in announcement_channel_id.</value>
        /*
        <example>true</example>
        */
        [DataMember(Name = "announcement_channel_enabled", EmitDefaultValue = true)]
        public bool AnnouncementChannelEnabled { get; set; }

        /// <summary>
        /// An absolute URL where a POST request will be sent as soon as the playbook run is created. The allowed protocols are HTTP and HTTPS.
        /// </summary>
        /// <value>An absolute URL where a POST request will be sent as soon as the playbook run is created. The allowed protocols are HTTP and HTTPS.</value>
        /*
        <example>https://httpbin.org/post</example>
        */
        [DataMember(Name = "webhook_on_creation_url", EmitDefaultValue = false)]
        public string WebhookOnCreationUrl { get; set; }

        /// <summary>
        /// Boolean that indicates whether the webhook declared in webhook_on_creation_url will be automatically sent.
        /// </summary>
        /// <value>Boolean that indicates whether the webhook declared in webhook_on_creation_url will be automatically sent.</value>
        /*
        <example>true</example>
        */
        [DataMember(Name = "webhook_on_creation_enabled", EmitDefaultValue = true)]
        public bool WebhookOnCreationEnabled { get; set; }

        /// <summary>
        /// An absolute URL where a POST request will be sent as soon as the playbook run&#39;s status is updated. The allowed protocols are HTTP and HTTPS.
        /// </summary>
        /// <value>An absolute URL where a POST request will be sent as soon as the playbook run&#39;s status is updated. The allowed protocols are HTTP and HTTPS.</value>
        /*
        <example>https://httpbin.org/post</example>
        */
        [DataMember(Name = "webhook_on_status_update_url", EmitDefaultValue = false)]
        public string WebhookOnStatusUpdateUrl { get; set; }

        /// <summary>
        /// Boolean that indicates whether the webhook declared in webhook_on_status_update_url will be automatically sent.
        /// </summary>
        /// <value>Boolean that indicates whether the webhook declared in webhook_on_status_update_url will be automatically sent.</value>
        /*
        <example>true</example>
        */
        [DataMember(Name = "webhook_on_status_update_enabled", EmitDefaultValue = true)]
        public bool WebhookOnStatusUpdateEnabled { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreatePlaybookRequest {\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  TeamId: ").Append(TeamId).Append("\n");
            sb.Append("  CreatePublicPlaybookRun: ").Append(CreatePublicPlaybookRun).Append("\n");
            sb.Append("  Public: ").Append(Public).Append("\n");
            sb.Append("  Checklists: ").Append(Checklists).Append("\n");
            sb.Append("  MemberIds: ").Append(MemberIds).Append("\n");
            sb.Append("  BroadcastChannelIds: ").Append(BroadcastChannelIds).Append("\n");
            sb.Append("  InvitedUserIds: ").Append(InvitedUserIds).Append("\n");
            sb.Append("  InviteUsersEnabled: ").Append(InviteUsersEnabled).Append("\n");
            sb.Append("  DefaultOwnerId: ").Append(DefaultOwnerId).Append("\n");
            sb.Append("  DefaultOwnerEnabled: ").Append(DefaultOwnerEnabled).Append("\n");
            sb.Append("  AnnouncementChannelId: ").Append(AnnouncementChannelId).Append("\n");
            sb.Append("  AnnouncementChannelEnabled: ").Append(AnnouncementChannelEnabled).Append("\n");
            sb.Append("  WebhookOnCreationUrl: ").Append(WebhookOnCreationUrl).Append("\n");
            sb.Append("  WebhookOnCreationEnabled: ").Append(WebhookOnCreationEnabled).Append("\n");
            sb.Append("  WebhookOnStatusUpdateUrl: ").Append(WebhookOnStatusUpdateUrl).Append("\n");
            sb.Append("  WebhookOnStatusUpdateEnabled: ").Append(WebhookOnStatusUpdateEnabled).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public virtual string ToJson()
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(this, Newtonsoft.Json.Formatting.Indented);
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
        {
            yield break;
        }
    }

}
