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
    /// LdapSettings
    /// </summary>
    [DataContract(Name = "LdapSettings")]
    public partial class LdapSettings : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LdapSettings" /> class.
        /// </summary>
        /// <param name="enable">enable.</param>
        /// <param name="enableSync">enableSync.</param>
        /// <param name="ldapServer">ldapServer.</param>
        /// <param name="ldapPort">ldapPort.</param>
        /// <param name="connectionSecurity">connectionSecurity.</param>
        /// <param name="baseDN">baseDN.</param>
        /// <param name="bindUsername">bindUsername.</param>
        /// <param name="bindPassword">bindPassword.</param>
        /// <param name="maximumLoginAttempts">maximumLoginAttempts.</param>
        /// <param name="userFilter">userFilter.</param>
        /// <param name="groupFilter">groupFilter.</param>
        /// <param name="guestFilter">guestFilter.</param>
        /// <param name="enableAdminFilter">enableAdminFilter.</param>
        /// <param name="adminFilter">adminFilter.</param>
        /// <param name="groupDisplayNameAttribute">groupDisplayNameAttribute.</param>
        /// <param name="groupIdAttribute">groupIdAttribute.</param>
        /// <param name="firstNameAttribute">firstNameAttribute.</param>
        /// <param name="lastNameAttribute">lastNameAttribute.</param>
        /// <param name="emailAttribute">emailAttribute.</param>
        /// <param name="usernameAttribute">usernameAttribute.</param>
        /// <param name="nicknameAttribute">nicknameAttribute.</param>
        /// <param name="idAttribute">idAttribute.</param>
        /// <param name="positionAttribute">positionAttribute.</param>
        /// <param name="loginIdAttribute">loginIdAttribute.</param>
        /// <param name="pictureAttribute">pictureAttribute.</param>
        /// <param name="syncIntervalMinutes">syncIntervalMinutes.</param>
        /// <param name="skipCertificateVerification">skipCertificateVerification.</param>
        /// <param name="publicCertificateFile">publicCertificateFile.</param>
        /// <param name="privateKeyFile">privateKeyFile.</param>
        /// <param name="queryTimeout">queryTimeout.</param>
        /// <param name="maxPageSize">maxPageSize.</param>
        /// <param name="loginFieldName">loginFieldName.</param>
        /// <param name="loginButtonColor">loginButtonColor.</param>
        /// <param name="loginButtonBorderColor">loginButtonBorderColor.</param>
        /// <param name="loginButtonTextColor">loginButtonTextColor.</param>
        public LdapSettings(bool enable = default, bool enableSync = default, string ldapServer = default, int ldapPort = default, string connectionSecurity = default, string baseDN = default, string bindUsername = default, string bindPassword = default, int maximumLoginAttempts = default, string userFilter = default, string groupFilter = default, string guestFilter = default, bool enableAdminFilter = default, string adminFilter = default, string groupDisplayNameAttribute = default, string groupIdAttribute = default, string firstNameAttribute = default, string lastNameAttribute = default, string emailAttribute = default, string usernameAttribute = default, string nicknameAttribute = default, string idAttribute = default, string positionAttribute = default, string loginIdAttribute = default, string pictureAttribute = default, int syncIntervalMinutes = default, bool skipCertificateVerification = default, string publicCertificateFile = default, string privateKeyFile = default, int queryTimeout = default, int maxPageSize = default, string loginFieldName = default, string loginButtonColor = default, string loginButtonBorderColor = default, string loginButtonTextColor = default)
        {
            this.Enable = enable;
            this.EnableSync = enableSync;
            this.LdapServer = ldapServer;
            this.LdapPort = ldapPort;
            this.ConnectionSecurity = connectionSecurity;
            this.BaseDN = baseDN;
            this.BindUsername = bindUsername;
            this.BindPassword = bindPassword;
            this.MaximumLoginAttempts = maximumLoginAttempts;
            this.UserFilter = userFilter;
            this.GroupFilter = groupFilter;
            this.GuestFilter = guestFilter;
            this.EnableAdminFilter = enableAdminFilter;
            this.AdminFilter = adminFilter;
            this.GroupDisplayNameAttribute = groupDisplayNameAttribute;
            this.GroupIdAttribute = groupIdAttribute;
            this.FirstNameAttribute = firstNameAttribute;
            this.LastNameAttribute = lastNameAttribute;
            this.EmailAttribute = emailAttribute;
            this.UsernameAttribute = usernameAttribute;
            this.NicknameAttribute = nicknameAttribute;
            this.IdAttribute = idAttribute;
            this.PositionAttribute = positionAttribute;
            this.LoginIdAttribute = loginIdAttribute;
            this.PictureAttribute = pictureAttribute;
            this.SyncIntervalMinutes = syncIntervalMinutes;
            this.SkipCertificateVerification = skipCertificateVerification;
            this.PublicCertificateFile = publicCertificateFile;
            this.PrivateKeyFile = privateKeyFile;
            this.QueryTimeout = queryTimeout;
            this.MaxPageSize = maxPageSize;
            this.LoginFieldName = loginFieldName;
            this.LoginButtonColor = loginButtonColor;
            this.LoginButtonBorderColor = loginButtonBorderColor;
            this.LoginButtonTextColor = loginButtonTextColor;
        }

        /// <summary>
        /// Gets or Sets Enable
        /// </summary>
        [DataMember(Name = "Enable", EmitDefaultValue = true)]
        public bool Enable { get; set; }

        /// <summary>
        /// Gets or Sets EnableSync
        /// </summary>
        [DataMember(Name = "EnableSync", EmitDefaultValue = true)]
        public bool EnableSync { get; set; }

        /// <summary>
        /// Gets or Sets LdapServer
        /// </summary>
        [DataMember(Name = "LdapServer", EmitDefaultValue = false)]
        public string LdapServer { get; set; }

        /// <summary>
        /// Gets or Sets LdapPort
        /// </summary>
        [DataMember(Name = "LdapPort", EmitDefaultValue = false)]
        public int LdapPort { get; set; }

        /// <summary>
        /// Gets or Sets ConnectionSecurity
        /// </summary>
        [DataMember(Name = "ConnectionSecurity", EmitDefaultValue = false)]
        public string ConnectionSecurity { get; set; }

        /// <summary>
        /// Gets or Sets BaseDN
        /// </summary>
        [DataMember(Name = "BaseDN", EmitDefaultValue = false)]
        public string BaseDN { get; set; }

        /// <summary>
        /// Gets or Sets BindUsername
        /// </summary>
        [DataMember(Name = "BindUsername", EmitDefaultValue = false)]
        public string BindUsername { get; set; }

        /// <summary>
        /// Gets or Sets BindPassword
        /// </summary>
        [DataMember(Name = "BindPassword", EmitDefaultValue = false)]
        public string BindPassword { get; set; }

        /// <summary>
        /// Gets or Sets MaximumLoginAttempts
        /// </summary>
        [DataMember(Name = "MaximumLoginAttempts", EmitDefaultValue = false)]
        public int MaximumLoginAttempts { get; set; }

        /// <summary>
        /// Gets or Sets UserFilter
        /// </summary>
        [DataMember(Name = "UserFilter", EmitDefaultValue = false)]
        public string UserFilter { get; set; }

        /// <summary>
        /// Gets or Sets GroupFilter
        /// </summary>
        [DataMember(Name = "GroupFilter", EmitDefaultValue = false)]
        public string GroupFilter { get; set; }

        /// <summary>
        /// Gets or Sets GuestFilter
        /// </summary>
        [DataMember(Name = "GuestFilter", EmitDefaultValue = false)]
        public string GuestFilter { get; set; }

        /// <summary>
        /// Gets or Sets EnableAdminFilter
        /// </summary>
        [DataMember(Name = "EnableAdminFilter", EmitDefaultValue = true)]
        public bool EnableAdminFilter { get; set; }

        /// <summary>
        /// Gets or Sets AdminFilter
        /// </summary>
        [DataMember(Name = "AdminFilter", EmitDefaultValue = false)]
        public string AdminFilter { get; set; }

        /// <summary>
        /// Gets or Sets GroupDisplayNameAttribute
        /// </summary>
        [DataMember(Name = "GroupDisplayNameAttribute", EmitDefaultValue = false)]
        public string GroupDisplayNameAttribute { get; set; }

        /// <summary>
        /// Gets or Sets GroupIdAttribute
        /// </summary>
        [DataMember(Name = "GroupIdAttribute", EmitDefaultValue = false)]
        public string GroupIdAttribute { get; set; }

        /// <summary>
        /// Gets or Sets FirstNameAttribute
        /// </summary>
        [DataMember(Name = "FirstNameAttribute", EmitDefaultValue = false)]
        public string FirstNameAttribute { get; set; }

        /// <summary>
        /// Gets or Sets LastNameAttribute
        /// </summary>
        [DataMember(Name = "LastNameAttribute", EmitDefaultValue = false)]
        public string LastNameAttribute { get; set; }

        /// <summary>
        /// Gets or Sets EmailAttribute
        /// </summary>
        [DataMember(Name = "EmailAttribute", EmitDefaultValue = false)]
        public string EmailAttribute { get; set; }

        /// <summary>
        /// Gets or Sets UsernameAttribute
        /// </summary>
        [DataMember(Name = "UsernameAttribute", EmitDefaultValue = false)]
        public string UsernameAttribute { get; set; }

        /// <summary>
        /// Gets or Sets NicknameAttribute
        /// </summary>
        [DataMember(Name = "NicknameAttribute", EmitDefaultValue = false)]
        public string NicknameAttribute { get; set; }

        /// <summary>
        /// Gets or Sets IdAttribute
        /// </summary>
        [DataMember(Name = "IdAttribute", EmitDefaultValue = false)]
        public string IdAttribute { get; set; }

        /// <summary>
        /// Gets or Sets PositionAttribute
        /// </summary>
        [DataMember(Name = "PositionAttribute", EmitDefaultValue = false)]
        public string PositionAttribute { get; set; }

        /// <summary>
        /// Gets or Sets LoginIdAttribute
        /// </summary>
        [DataMember(Name = "LoginIdAttribute", EmitDefaultValue = false)]
        public string LoginIdAttribute { get; set; }

        /// <summary>
        /// Gets or Sets PictureAttribute
        /// </summary>
        [DataMember(Name = "PictureAttribute", EmitDefaultValue = false)]
        public string PictureAttribute { get; set; }

        /// <summary>
        /// Gets or Sets SyncIntervalMinutes
        /// </summary>
        [DataMember(Name = "SyncIntervalMinutes", EmitDefaultValue = false)]
        public int SyncIntervalMinutes { get; set; }

        /// <summary>
        /// Gets or Sets SkipCertificateVerification
        /// </summary>
        [DataMember(Name = "SkipCertificateVerification", EmitDefaultValue = true)]
        public bool SkipCertificateVerification { get; set; }

        /// <summary>
        /// Gets or Sets PublicCertificateFile
        /// </summary>
        [DataMember(Name = "PublicCertificateFile", EmitDefaultValue = false)]
        public string PublicCertificateFile { get; set; }

        /// <summary>
        /// Gets or Sets PrivateKeyFile
        /// </summary>
        [DataMember(Name = "PrivateKeyFile", EmitDefaultValue = false)]
        public string PrivateKeyFile { get; set; }

        /// <summary>
        /// Gets or Sets QueryTimeout
        /// </summary>
        [DataMember(Name = "QueryTimeout", EmitDefaultValue = false)]
        public int QueryTimeout { get; set; }

        /// <summary>
        /// Gets or Sets MaxPageSize
        /// </summary>
        [DataMember(Name = "MaxPageSize", EmitDefaultValue = false)]
        public int MaxPageSize { get; set; }

        /// <summary>
        /// Gets or Sets LoginFieldName
        /// </summary>
        [DataMember(Name = "LoginFieldName", EmitDefaultValue = false)]
        public string LoginFieldName { get; set; }

        /// <summary>
        /// Gets or Sets LoginButtonColor
        /// </summary>
        [DataMember(Name = "LoginButtonColor", EmitDefaultValue = false)]
        public string LoginButtonColor { get; set; }

        /// <summary>
        /// Gets or Sets LoginButtonBorderColor
        /// </summary>
        [DataMember(Name = "LoginButtonBorderColor", EmitDefaultValue = false)]
        public string LoginButtonBorderColor { get; set; }

        /// <summary>
        /// Gets or Sets LoginButtonTextColor
        /// </summary>
        [DataMember(Name = "LoginButtonTextColor", EmitDefaultValue = false)]
        public string LoginButtonTextColor { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class LdapSettings {\n");
            sb.Append("  Enable: ").Append(Enable).Append("\n");
            sb.Append("  EnableSync: ").Append(EnableSync).Append("\n");
            sb.Append("  LdapServer: ").Append(LdapServer).Append("\n");
            sb.Append("  LdapPort: ").Append(LdapPort).Append("\n");
            sb.Append("  ConnectionSecurity: ").Append(ConnectionSecurity).Append("\n");
            sb.Append("  BaseDN: ").Append(BaseDN).Append("\n");
            sb.Append("  BindUsername: ").Append(BindUsername).Append("\n");
            sb.Append("  BindPassword: ").Append(BindPassword).Append("\n");
            sb.Append("  MaximumLoginAttempts: ").Append(MaximumLoginAttempts).Append("\n");
            sb.Append("  UserFilter: ").Append(UserFilter).Append("\n");
            sb.Append("  GroupFilter: ").Append(GroupFilter).Append("\n");
            sb.Append("  GuestFilter: ").Append(GuestFilter).Append("\n");
            sb.Append("  EnableAdminFilter: ").Append(EnableAdminFilter).Append("\n");
            sb.Append("  AdminFilter: ").Append(AdminFilter).Append("\n");
            sb.Append("  GroupDisplayNameAttribute: ").Append(GroupDisplayNameAttribute).Append("\n");
            sb.Append("  GroupIdAttribute: ").Append(GroupIdAttribute).Append("\n");
            sb.Append("  FirstNameAttribute: ").Append(FirstNameAttribute).Append("\n");
            sb.Append("  LastNameAttribute: ").Append(LastNameAttribute).Append("\n");
            sb.Append("  EmailAttribute: ").Append(EmailAttribute).Append("\n");
            sb.Append("  UsernameAttribute: ").Append(UsernameAttribute).Append("\n");
            sb.Append("  NicknameAttribute: ").Append(NicknameAttribute).Append("\n");
            sb.Append("  IdAttribute: ").Append(IdAttribute).Append("\n");
            sb.Append("  PositionAttribute: ").Append(PositionAttribute).Append("\n");
            sb.Append("  LoginIdAttribute: ").Append(LoginIdAttribute).Append("\n");
            sb.Append("  PictureAttribute: ").Append(PictureAttribute).Append("\n");
            sb.Append("  SyncIntervalMinutes: ").Append(SyncIntervalMinutes).Append("\n");
            sb.Append("  SkipCertificateVerification: ").Append(SkipCertificateVerification).Append("\n");
            sb.Append("  PublicCertificateFile: ").Append(PublicCertificateFile).Append("\n");
            sb.Append("  PrivateKeyFile: ").Append(PrivateKeyFile).Append("\n");
            sb.Append("  QueryTimeout: ").Append(QueryTimeout).Append("\n");
            sb.Append("  MaxPageSize: ").Append(MaxPageSize).Append("\n");
            sb.Append("  LoginFieldName: ").Append(LoginFieldName).Append("\n");
            sb.Append("  LoginButtonColor: ").Append(LoginButtonColor).Append("\n");
            sb.Append("  LoginButtonBorderColor: ").Append(LoginButtonBorderColor).Append("\n");
            sb.Append("  LoginButtonTextColor: ").Append(LoginButtonTextColor).Append("\n");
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
