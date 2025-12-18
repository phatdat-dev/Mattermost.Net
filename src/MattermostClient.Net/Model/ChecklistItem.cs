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
    /// ChecklistItem
    /// </summary>
    [DataContract(Name = "ChecklistItem")]
    public partial class ChecklistItem : IValidatableObject
    {
        /// <summary>
        /// The state of the checklist item. An empty string means that the item is not done.
        /// </summary>
        /// <value>The state of the checklist item. An empty string means that the item is not done.</value>
        [JsonConverter(typeof(StringEnumConverter))]
        public enum StateEnum
        {
            /// <summary>
            /// Enum Empty for value: 
            /// </summary>
            [EnumMember(Value = "")]
            Empty = 1,

            /// <summary>
            /// Enum InProgress for value: in_progress
            /// </summary>
            [EnumMember(Value = "in_progress")]
            InProgress = 2,

            /// <summary>
            /// Enum Closed for value: closed
            /// </summary>
            [EnumMember(Value = "closed")]
            Closed = 3
        }


        /// <summary>
        /// The state of the checklist item. An empty string means that the item is not done.
        /// </summary>
        /// <value>The state of the checklist item. An empty string means that the item is not done.</value>
        /*
        <example>closed</example>
        */
        [DataMember(Name = "state", EmitDefaultValue = false)]
        public StateEnum? State { get; set; }
        /// <summary>
        /// A string that represents the action created as a result of a condition evaluation. Empty string means no action, &#39;hidden&#39; means the item is hidden due to condition not being met, &#39;shown_because_modified&#39; means the item is shown despite condition not being met because it was recently modified.
        /// </summary>
        /// <value>A string that represents the action created as a result of a condition evaluation. Empty string means no action, &#39;hidden&#39; means the item is hidden due to condition not being met, &#39;shown_because_modified&#39; means the item is shown despite condition not being met because it was recently modified.</value>
        [JsonConverter(typeof(StringEnumConverter))]
        public enum ConditionActionEnum
        {
            /// <summary>
            /// Enum Empty for value: 
            /// </summary>
            [EnumMember(Value = "")]
            Empty = 1,

            /// <summary>
            /// Enum Hidden for value: hidden
            /// </summary>
            [EnumMember(Value = "hidden")]
            Hidden = 2,

            /// <summary>
            /// Enum ShownBecauseModified for value: shown_because_modified
            /// </summary>
            [EnumMember(Value = "shown_because_modified")]
            ShownBecauseModified = 3
        }


        /// <summary>
        /// A string that represents the action created as a result of a condition evaluation. Empty string means no action, &#39;hidden&#39; means the item is hidden due to condition not being met, &#39;shown_because_modified&#39; means the item is shown despite condition not being met because it was recently modified.
        /// </summary>
        /// <value>A string that represents the action created as a result of a condition evaluation. Empty string means no action, &#39;hidden&#39; means the item is hidden due to condition not being met, &#39;shown_because_modified&#39; means the item is shown despite condition not being met because it was recently modified.</value>
        /*
        <example>hidden</example>
        */
        [DataMember(Name = "condition_action", EmitDefaultValue = false)]
        public ConditionActionEnum? ConditionAction { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="ChecklistItem" /> class.
        /// </summary>
        /// <param name="id">A unique, 26 characters long, alphanumeric identifier for the checklist item..</param>
        /// <param name="title">The title of the checklist item..</param>
        /// <param name="state">The state of the checklist item. An empty string means that the item is not done..</param>
        /// <param name="stateModified">The timestamp for the latest modification of the item&#39;s state, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the item was never modified..</param>
        /// <param name="assigneeId">The identifier of the user that has been assigned to complete this item. If the item has no assignee, this is an empty string..</param>
        /// <param name="assigneeModified">The timestamp for the latest modification of the item&#39;s assignee, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the item never got an assignee..</param>
        /// <param name="command">The slash command associated with this item. If the item has no slash command associated, this is an empty string.</param>
        /// <param name="commandLastRun">The timestamp for the latest execution of the item&#39;s command, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the command was never executed..</param>
        /// <param name="description">A detailed description of the checklist item, formatted with Markdown..</param>
        /// <param name="deleteAt">The timestamp for the last time the item was skipped, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the item was never skipped..</param>
        /// <param name="dueDate">The timestamp for the due date of the checklist item, formatted as the number of milliseconds since the Unix epoch. It equals 0 if not set. For playbooks, this is a relative timestamp; for runs, this is an absolute timestamp..</param>
        /// <param name="taskActions">An array of all the task actions associated with this task..</param>
        /// <param name="updateAt">The timestamp for when this checklist item was last modified, formatted as the number of milliseconds since the Unix epoch..</param>
        /// <param name="conditionId">The ID of the condition that created this checklist item, if any. Empty string if the item was not created by a condition..</param>
        /// <param name="conditionAction">A string that represents the action created as a result of a condition evaluation. Empty string means no action, &#39;hidden&#39; means the item is hidden due to condition not being met, &#39;shown_because_modified&#39; means the item is shown despite condition not being met because it was recently modified..</param>
        /// <param name="conditionReason">A string representation of the condition that affects this checklist item. Empty string if no condition is associated with this item..</param>
        public ChecklistItem(string id = default, string title = default, StateEnum? state = default, long stateModified = default, string assigneeId = default, long assigneeModified = default, string command = default, long commandLastRun = default, string description = default, long deleteAt = default, long dueDate = default, List<ChecklistItemTaskActionsInner> taskActions = default, long updateAt = default, string conditionId = default, ConditionActionEnum? conditionAction = default, string conditionReason = default)
        {
            this.Id = id;
            this.Title = title;
            this.State = state;
            this.StateModified = stateModified;
            this.AssigneeId = assigneeId;
            this.AssigneeModified = assigneeModified;
            this.Command = command;
            this.CommandLastRun = commandLastRun;
            this.Description = description;
            this.DeleteAt = deleteAt;
            this.DueDate = dueDate;
            this.TaskActions = taskActions;
            this.UpdateAt = updateAt;
            this.ConditionId = conditionId;
            this.ConditionAction = conditionAction;
            this.ConditionReason = conditionReason;
        }

        /// <summary>
        /// A unique, 26 characters long, alphanumeric identifier for the checklist item.
        /// </summary>
        /// <value>A unique, 26 characters long, alphanumeric identifier for the checklist item.</value>
        /*
        <example>6f6nsgxzoq84fqh1dnlyivgafd</example>
        */
        [DataMember(Name = "id", EmitDefaultValue = false)]
        public string Id { get; set; }

        /// <summary>
        /// The title of the checklist item.
        /// </summary>
        /// <value>The title of the checklist item.</value>
        /*
        <example>Gather information from customer.</example>
        */
        [DataMember(Name = "title", EmitDefaultValue = false)]
        public string Title { get; set; }

        /// <summary>
        /// The timestamp for the latest modification of the item&#39;s state, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the item was never modified.
        /// </summary>
        /// <value>The timestamp for the latest modification of the item&#39;s state, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the item was never modified.</value>
        /*
        <example>1607774621321</example>
        */
        [DataMember(Name = "state_modified", EmitDefaultValue = false)]
        public long StateModified { get; set; }

        /// <summary>
        /// The identifier of the user that has been assigned to complete this item. If the item has no assignee, this is an empty string.
        /// </summary>
        /// <value>The identifier of the user that has been assigned to complete this item. If the item has no assignee, this is an empty string.</value>
        /*
        <example>pisdatkjtdlkdhht2v4inxuzx1</example>
        */
        [DataMember(Name = "assignee_id", EmitDefaultValue = false)]
        public string AssigneeId { get; set; }

        /// <summary>
        /// The timestamp for the latest modification of the item&#39;s assignee, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the item never got an assignee.
        /// </summary>
        /// <value>The timestamp for the latest modification of the item&#39;s assignee, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the item never got an assignee.</value>
        /*
        <example>1608897821125</example>
        */
        [DataMember(Name = "assignee_modified", EmitDefaultValue = false)]
        public long AssigneeModified { get; set; }

        /// <summary>
        /// The slash command associated with this item. If the item has no slash command associated, this is an empty string
        /// </summary>
        /// <value>The slash command associated with this item. If the item has no slash command associated, this is an empty string</value>
        /*
        <example>/opsgenie on-call</example>
        */
        [DataMember(Name = "command", EmitDefaultValue = false)]
        public string Command { get; set; }

        /// <summary>
        /// The timestamp for the latest execution of the item&#39;s command, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the command was never executed.
        /// </summary>
        /// <value>The timestamp for the latest execution of the item&#39;s command, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the command was never executed.</value>
        /*
        <example>1608552221019</example>
        */
        [DataMember(Name = "command_last_run", EmitDefaultValue = false)]
        public long CommandLastRun { get; set; }

        /// <summary>
        /// A detailed description of the checklist item, formatted with Markdown.
        /// </summary>
        /// <value>A detailed description of the checklist item, formatted with Markdown.</value>
        /*
        <example>Ask the customer for more information in [Zendesk](https://www.zendesk.com/).</example>
        */
        [DataMember(Name = "description", EmitDefaultValue = false)]
        public string Description { get; set; }

        /// <summary>
        /// The timestamp for the last time the item was skipped, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the item was never skipped.
        /// </summary>
        /// <value>The timestamp for the last time the item was skipped, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the item was never skipped.</value>
        /*
        <example>1607774621321</example>
        */
        [DataMember(Name = "delete_at", EmitDefaultValue = false)]
        public long DeleteAt { get; set; }

        /// <summary>
        /// The timestamp for the due date of the checklist item, formatted as the number of milliseconds since the Unix epoch. It equals 0 if not set. For playbooks, this is a relative timestamp; for runs, this is an absolute timestamp.
        /// </summary>
        /// <value>The timestamp for the due date of the checklist item, formatted as the number of milliseconds since the Unix epoch. It equals 0 if not set. For playbooks, this is a relative timestamp; for runs, this is an absolute timestamp.</value>
        /*
        <example>1607774621321</example>
        */
        [DataMember(Name = "due_date", EmitDefaultValue = false)]
        public long DueDate { get; set; }

        /// <summary>
        /// An array of all the task actions associated with this task.
        /// </summary>
        /// <value>An array of all the task actions associated with this task.</value>
        [DataMember(Name = "task_actions", EmitDefaultValue = false)]
        public List<ChecklistItemTaskActionsInner> TaskActions { get; set; }

        /// <summary>
        /// The timestamp for when this checklist item was last modified, formatted as the number of milliseconds since the Unix epoch.
        /// </summary>
        /// <value>The timestamp for when this checklist item was last modified, formatted as the number of milliseconds since the Unix epoch.</value>
        /*
        <example>1607774621321</example>
        */
        [DataMember(Name = "update_at", EmitDefaultValue = false)]
        public long UpdateAt { get; set; }

        /// <summary>
        /// The ID of the condition that created this checklist item, if any. Empty string if the item was not created by a condition.
        /// </summary>
        /// <value>The ID of the condition that created this checklist item, if any. Empty string if the item was not created by a condition.</value>
        /*
        <example>6f6nsgxzoq84fqh1dnlyivgafd</example>
        */
        [DataMember(Name = "condition_id", EmitDefaultValue = false)]
        public string ConditionId { get; set; }

        /// <summary>
        /// A string representation of the condition that affects this checklist item. Empty string if no condition is associated with this item.
        /// </summary>
        /// <value>A string representation of the condition that affects this checklist item. Empty string if no condition is associated with this item.</value>
        /*
        <example>Severity is Critical AND Status is not Closed</example>
        */
        [DataMember(Name = "condition_reason", EmitDefaultValue = false)]
        public string ConditionReason { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ChecklistItem {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
            sb.Append("  StateModified: ").Append(StateModified).Append("\n");
            sb.Append("  AssigneeId: ").Append(AssigneeId).Append("\n");
            sb.Append("  AssigneeModified: ").Append(AssigneeModified).Append("\n");
            sb.Append("  Command: ").Append(Command).Append("\n");
            sb.Append("  CommandLastRun: ").Append(CommandLastRun).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  DeleteAt: ").Append(DeleteAt).Append("\n");
            sb.Append("  DueDate: ").Append(DueDate).Append("\n");
            sb.Append("  TaskActions: ").Append(TaskActions).Append("\n");
            sb.Append("  UpdateAt: ").Append(UpdateAt).Append("\n");
            sb.Append("  ConditionId: ").Append(ConditionId).Append("\n");
            sb.Append("  ConditionAction: ").Append(ConditionAction).Append("\n");
            sb.Append("  ConditionReason: ").Append(ConditionReason).Append("\n");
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
