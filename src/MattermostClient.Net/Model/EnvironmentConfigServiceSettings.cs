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
    /// EnvironmentConfigServiceSettings
    /// </summary>
    [DataContract(Name = "EnvironmentConfig_ServiceSettings")]
    public partial class EnvironmentConfigServiceSettings : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EnvironmentConfigServiceSettings" /> class.
        /// </summary>
        /// <param name="siteURL">siteURL.</param>
        /// <param name="listenAddress">listenAddress.</param>
        /// <param name="connectionSecurity">connectionSecurity.</param>
        /// <param name="tLSCertFile">tLSCertFile.</param>
        /// <param name="tLSKeyFile">tLSKeyFile.</param>
        /// <param name="useLetsEncrypt">useLetsEncrypt.</param>
        /// <param name="letsEncryptCertificateCacheFile">letsEncryptCertificateCacheFile.</param>
        /// <param name="forward80To443">forward80To443.</param>
        /// <param name="readTimeout">readTimeout.</param>
        /// <param name="writeTimeout">writeTimeout.</param>
        /// <param name="maximumLoginAttempts">maximumLoginAttempts.</param>
        /// <param name="segmentDeveloperKey">segmentDeveloperKey.</param>
        /// <param name="googleDeveloperKey">googleDeveloperKey.</param>
        /// <param name="enableOAuthServiceProvider">enableOAuthServiceProvider.</param>
        /// <param name="enableIncomingWebhooks">enableIncomingWebhooks.</param>
        /// <param name="enableOutgoingWebhooks">enableOutgoingWebhooks.</param>
        /// <param name="enableCommands">enableCommands.</param>
        /// <param name="enableOnlyAdminIntegrations">enableOnlyAdminIntegrations.</param>
        /// <param name="enablePostUsernameOverride">enablePostUsernameOverride.</param>
        /// <param name="enablePostIconOverride">enablePostIconOverride.</param>
        /// <param name="enableTesting">enableTesting.</param>
        /// <param name="enableDeveloper">enableDeveloper.</param>
        /// <param name="enableSecurityFixAlert">enableSecurityFixAlert.</param>
        /// <param name="enableInsecureOutgoingConnections">enableInsecureOutgoingConnections.</param>
        /// <param name="enableMultifactorAuthentication">enableMultifactorAuthentication.</param>
        /// <param name="enforceMultifactorAuthentication">enforceMultifactorAuthentication.</param>
        /// <param name="allowCorsFrom">allowCorsFrom.</param>
        /// <param name="sessionLengthWebInDays">sessionLengthWebInDays.</param>
        /// <param name="sessionLengthMobileInDays">sessionLengthMobileInDays.</param>
        /// <param name="sessionLengthSSOInDays">sessionLengthSSOInDays.</param>
        /// <param name="sessionCacheInMinutes">sessionCacheInMinutes.</param>
        /// <param name="websocketSecurePort">websocketSecurePort.</param>
        /// <param name="websocketPort">websocketPort.</param>
        /// <param name="webserverMode">webserverMode.</param>
        /// <param name="enableCustomEmoji">enableCustomEmoji.</param>
        /// <param name="restrictCustomEmojiCreation">restrictCustomEmojiCreation.</param>
        public EnvironmentConfigServiceSettings(bool siteURL = default, bool listenAddress = default, bool connectionSecurity = default, bool tLSCertFile = default, bool tLSKeyFile = default, bool useLetsEncrypt = default, bool letsEncryptCertificateCacheFile = default, bool forward80To443 = default, bool readTimeout = default, bool writeTimeout = default, bool maximumLoginAttempts = default, bool segmentDeveloperKey = default, bool googleDeveloperKey = default, bool enableOAuthServiceProvider = default, bool enableIncomingWebhooks = default, bool enableOutgoingWebhooks = default, bool enableCommands = default, bool enableOnlyAdminIntegrations = default, bool enablePostUsernameOverride = default, bool enablePostIconOverride = default, bool enableTesting = default, bool enableDeveloper = default, bool enableSecurityFixAlert = default, bool enableInsecureOutgoingConnections = default, bool enableMultifactorAuthentication = default, bool enforceMultifactorAuthentication = default, bool allowCorsFrom = default, bool sessionLengthWebInDays = default, bool sessionLengthMobileInDays = default, bool sessionLengthSSOInDays = default, bool sessionCacheInMinutes = default, bool websocketSecurePort = default, bool websocketPort = default, bool webserverMode = default, bool enableCustomEmoji = default, bool restrictCustomEmojiCreation = default)
        {
            this.SiteURL = siteURL;
            this.ListenAddress = listenAddress;
            this.ConnectionSecurity = connectionSecurity;
            this.TLSCertFile = tLSCertFile;
            this.TLSKeyFile = tLSKeyFile;
            this.UseLetsEncrypt = useLetsEncrypt;
            this.LetsEncryptCertificateCacheFile = letsEncryptCertificateCacheFile;
            this.Forward80To443 = forward80To443;
            this.ReadTimeout = readTimeout;
            this.WriteTimeout = writeTimeout;
            this.MaximumLoginAttempts = maximumLoginAttempts;
            this.SegmentDeveloperKey = segmentDeveloperKey;
            this.GoogleDeveloperKey = googleDeveloperKey;
            this.EnableOAuthServiceProvider = enableOAuthServiceProvider;
            this.EnableIncomingWebhooks = enableIncomingWebhooks;
            this.EnableOutgoingWebhooks = enableOutgoingWebhooks;
            this.EnableCommands = enableCommands;
            this.EnableOnlyAdminIntegrations = enableOnlyAdminIntegrations;
            this.EnablePostUsernameOverride = enablePostUsernameOverride;
            this.EnablePostIconOverride = enablePostIconOverride;
            this.EnableTesting = enableTesting;
            this.EnableDeveloper = enableDeveloper;
            this.EnableSecurityFixAlert = enableSecurityFixAlert;
            this.EnableInsecureOutgoingConnections = enableInsecureOutgoingConnections;
            this.EnableMultifactorAuthentication = enableMultifactorAuthentication;
            this.EnforceMultifactorAuthentication = enforceMultifactorAuthentication;
            this.AllowCorsFrom = allowCorsFrom;
            this.SessionLengthWebInDays = sessionLengthWebInDays;
            this.SessionLengthMobileInDays = sessionLengthMobileInDays;
            this.SessionLengthSSOInDays = sessionLengthSSOInDays;
            this.SessionCacheInMinutes = sessionCacheInMinutes;
            this.WebsocketSecurePort = websocketSecurePort;
            this.WebsocketPort = websocketPort;
            this.WebserverMode = webserverMode;
            this.EnableCustomEmoji = enableCustomEmoji;
            this.RestrictCustomEmojiCreation = restrictCustomEmojiCreation;
        }

        /// <summary>
        /// Gets or Sets SiteURL
        /// </summary>
        [DataMember(Name = "SiteURL", EmitDefaultValue = true)]
        public bool SiteURL { get; set; }

        /// <summary>
        /// Gets or Sets ListenAddress
        /// </summary>
        [DataMember(Name = "ListenAddress", EmitDefaultValue = true)]
        public bool ListenAddress { get; set; }

        /// <summary>
        /// Gets or Sets ConnectionSecurity
        /// </summary>
        [DataMember(Name = "ConnectionSecurity", EmitDefaultValue = true)]
        public bool ConnectionSecurity { get; set; }

        /// <summary>
        /// Gets or Sets TLSCertFile
        /// </summary>
        [DataMember(Name = "TLSCertFile", EmitDefaultValue = true)]
        public bool TLSCertFile { get; set; }

        /// <summary>
        /// Gets or Sets TLSKeyFile
        /// </summary>
        [DataMember(Name = "TLSKeyFile", EmitDefaultValue = true)]
        public bool TLSKeyFile { get; set; }

        /// <summary>
        /// Gets or Sets UseLetsEncrypt
        /// </summary>
        [DataMember(Name = "UseLetsEncrypt", EmitDefaultValue = true)]
        public bool UseLetsEncrypt { get; set; }

        /// <summary>
        /// Gets or Sets LetsEncryptCertificateCacheFile
        /// </summary>
        [DataMember(Name = "LetsEncryptCertificateCacheFile", EmitDefaultValue = true)]
        public bool LetsEncryptCertificateCacheFile { get; set; }

        /// <summary>
        /// Gets or Sets Forward80To443
        /// </summary>
        [DataMember(Name = "Forward80To443", EmitDefaultValue = true)]
        public bool Forward80To443 { get; set; }

        /// <summary>
        /// Gets or Sets ReadTimeout
        /// </summary>
        [DataMember(Name = "ReadTimeout", EmitDefaultValue = true)]
        public bool ReadTimeout { get; set; }

        /// <summary>
        /// Gets or Sets WriteTimeout
        /// </summary>
        [DataMember(Name = "WriteTimeout", EmitDefaultValue = true)]
        public bool WriteTimeout { get; set; }

        /// <summary>
        /// Gets or Sets MaximumLoginAttempts
        /// </summary>
        [DataMember(Name = "MaximumLoginAttempts", EmitDefaultValue = true)]
        public bool MaximumLoginAttempts { get; set; }

        /// <summary>
        /// Gets or Sets SegmentDeveloperKey
        /// </summary>
        [DataMember(Name = "SegmentDeveloperKey", EmitDefaultValue = true)]
        public bool SegmentDeveloperKey { get; set; }

        /// <summary>
        /// Gets or Sets GoogleDeveloperKey
        /// </summary>
        [DataMember(Name = "GoogleDeveloperKey", EmitDefaultValue = true)]
        public bool GoogleDeveloperKey { get; set; }

        /// <summary>
        /// Gets or Sets EnableOAuthServiceProvider
        /// </summary>
        [DataMember(Name = "EnableOAuthServiceProvider", EmitDefaultValue = true)]
        public bool EnableOAuthServiceProvider { get; set; }

        /// <summary>
        /// Gets or Sets EnableIncomingWebhooks
        /// </summary>
        [DataMember(Name = "EnableIncomingWebhooks", EmitDefaultValue = true)]
        public bool EnableIncomingWebhooks { get; set; }

        /// <summary>
        /// Gets or Sets EnableOutgoingWebhooks
        /// </summary>
        [DataMember(Name = "EnableOutgoingWebhooks", EmitDefaultValue = true)]
        public bool EnableOutgoingWebhooks { get; set; }

        /// <summary>
        /// Gets or Sets EnableCommands
        /// </summary>
        [DataMember(Name = "EnableCommands", EmitDefaultValue = true)]
        public bool EnableCommands { get; set; }

        /// <summary>
        /// Gets or Sets EnableOnlyAdminIntegrations
        /// </summary>
        [DataMember(Name = "EnableOnlyAdminIntegrations", EmitDefaultValue = true)]
        public bool EnableOnlyAdminIntegrations { get; set; }

        /// <summary>
        /// Gets or Sets EnablePostUsernameOverride
        /// </summary>
        [DataMember(Name = "EnablePostUsernameOverride", EmitDefaultValue = true)]
        public bool EnablePostUsernameOverride { get; set; }

        /// <summary>
        /// Gets or Sets EnablePostIconOverride
        /// </summary>
        [DataMember(Name = "EnablePostIconOverride", EmitDefaultValue = true)]
        public bool EnablePostIconOverride { get; set; }

        /// <summary>
        /// Gets or Sets EnableTesting
        /// </summary>
        [DataMember(Name = "EnableTesting", EmitDefaultValue = true)]
        public bool EnableTesting { get; set; }

        /// <summary>
        /// Gets or Sets EnableDeveloper
        /// </summary>
        [DataMember(Name = "EnableDeveloper", EmitDefaultValue = true)]
        public bool EnableDeveloper { get; set; }

        /// <summary>
        /// Gets or Sets EnableSecurityFixAlert
        /// </summary>
        [DataMember(Name = "EnableSecurityFixAlert", EmitDefaultValue = true)]
        public bool EnableSecurityFixAlert { get; set; }

        /// <summary>
        /// Gets or Sets EnableInsecureOutgoingConnections
        /// </summary>
        [DataMember(Name = "EnableInsecureOutgoingConnections", EmitDefaultValue = true)]
        public bool EnableInsecureOutgoingConnections { get; set; }

        /// <summary>
        /// Gets or Sets EnableMultifactorAuthentication
        /// </summary>
        [DataMember(Name = "EnableMultifactorAuthentication", EmitDefaultValue = true)]
        public bool EnableMultifactorAuthentication { get; set; }

        /// <summary>
        /// Gets or Sets EnforceMultifactorAuthentication
        /// </summary>
        [DataMember(Name = "EnforceMultifactorAuthentication", EmitDefaultValue = true)]
        public bool EnforceMultifactorAuthentication { get; set; }

        /// <summary>
        /// Gets or Sets AllowCorsFrom
        /// </summary>
        [DataMember(Name = "AllowCorsFrom", EmitDefaultValue = true)]
        public bool AllowCorsFrom { get; set; }

        /// <summary>
        /// Gets or Sets SessionLengthWebInDays
        /// </summary>
        [DataMember(Name = "SessionLengthWebInDays", EmitDefaultValue = true)]
        public bool SessionLengthWebInDays { get; set; }

        /// <summary>
        /// Gets or Sets SessionLengthMobileInDays
        /// </summary>
        [DataMember(Name = "SessionLengthMobileInDays", EmitDefaultValue = true)]
        public bool SessionLengthMobileInDays { get; set; }

        /// <summary>
        /// Gets or Sets SessionLengthSSOInDays
        /// </summary>
        [DataMember(Name = "SessionLengthSSOInDays", EmitDefaultValue = true)]
        public bool SessionLengthSSOInDays { get; set; }

        /// <summary>
        /// Gets or Sets SessionCacheInMinutes
        /// </summary>
        [DataMember(Name = "SessionCacheInMinutes", EmitDefaultValue = true)]
        public bool SessionCacheInMinutes { get; set; }

        /// <summary>
        /// Gets or Sets WebsocketSecurePort
        /// </summary>
        [DataMember(Name = "WebsocketSecurePort", EmitDefaultValue = true)]
        public bool WebsocketSecurePort { get; set; }

        /// <summary>
        /// Gets or Sets WebsocketPort
        /// </summary>
        [DataMember(Name = "WebsocketPort", EmitDefaultValue = true)]
        public bool WebsocketPort { get; set; }

        /// <summary>
        /// Gets or Sets WebserverMode
        /// </summary>
        [DataMember(Name = "WebserverMode", EmitDefaultValue = true)]
        public bool WebserverMode { get; set; }

        /// <summary>
        /// Gets or Sets EnableCustomEmoji
        /// </summary>
        [DataMember(Name = "EnableCustomEmoji", EmitDefaultValue = true)]
        public bool EnableCustomEmoji { get; set; }

        /// <summary>
        /// Gets or Sets RestrictCustomEmojiCreation
        /// </summary>
        [DataMember(Name = "RestrictCustomEmojiCreation", EmitDefaultValue = true)]
        public bool RestrictCustomEmojiCreation { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class EnvironmentConfigServiceSettings {\n");
            sb.Append("  SiteURL: ").Append(SiteURL).Append("\n");
            sb.Append("  ListenAddress: ").Append(ListenAddress).Append("\n");
            sb.Append("  ConnectionSecurity: ").Append(ConnectionSecurity).Append("\n");
            sb.Append("  TLSCertFile: ").Append(TLSCertFile).Append("\n");
            sb.Append("  TLSKeyFile: ").Append(TLSKeyFile).Append("\n");
            sb.Append("  UseLetsEncrypt: ").Append(UseLetsEncrypt).Append("\n");
            sb.Append("  LetsEncryptCertificateCacheFile: ").Append(LetsEncryptCertificateCacheFile).Append("\n");
            sb.Append("  Forward80To443: ").Append(Forward80To443).Append("\n");
            sb.Append("  ReadTimeout: ").Append(ReadTimeout).Append("\n");
            sb.Append("  WriteTimeout: ").Append(WriteTimeout).Append("\n");
            sb.Append("  MaximumLoginAttempts: ").Append(MaximumLoginAttempts).Append("\n");
            sb.Append("  SegmentDeveloperKey: ").Append(SegmentDeveloperKey).Append("\n");
            sb.Append("  GoogleDeveloperKey: ").Append(GoogleDeveloperKey).Append("\n");
            sb.Append("  EnableOAuthServiceProvider: ").Append(EnableOAuthServiceProvider).Append("\n");
            sb.Append("  EnableIncomingWebhooks: ").Append(EnableIncomingWebhooks).Append("\n");
            sb.Append("  EnableOutgoingWebhooks: ").Append(EnableOutgoingWebhooks).Append("\n");
            sb.Append("  EnableCommands: ").Append(EnableCommands).Append("\n");
            sb.Append("  EnableOnlyAdminIntegrations: ").Append(EnableOnlyAdminIntegrations).Append("\n");
            sb.Append("  EnablePostUsernameOverride: ").Append(EnablePostUsernameOverride).Append("\n");
            sb.Append("  EnablePostIconOverride: ").Append(EnablePostIconOverride).Append("\n");
            sb.Append("  EnableTesting: ").Append(EnableTesting).Append("\n");
            sb.Append("  EnableDeveloper: ").Append(EnableDeveloper).Append("\n");
            sb.Append("  EnableSecurityFixAlert: ").Append(EnableSecurityFixAlert).Append("\n");
            sb.Append("  EnableInsecureOutgoingConnections: ").Append(EnableInsecureOutgoingConnections).Append("\n");
            sb.Append("  EnableMultifactorAuthentication: ").Append(EnableMultifactorAuthentication).Append("\n");
            sb.Append("  EnforceMultifactorAuthentication: ").Append(EnforceMultifactorAuthentication).Append("\n");
            sb.Append("  AllowCorsFrom: ").Append(AllowCorsFrom).Append("\n");
            sb.Append("  SessionLengthWebInDays: ").Append(SessionLengthWebInDays).Append("\n");
            sb.Append("  SessionLengthMobileInDays: ").Append(SessionLengthMobileInDays).Append("\n");
            sb.Append("  SessionLengthSSOInDays: ").Append(SessionLengthSSOInDays).Append("\n");
            sb.Append("  SessionCacheInMinutes: ").Append(SessionCacheInMinutes).Append("\n");
            sb.Append("  WebsocketSecurePort: ").Append(WebsocketSecurePort).Append("\n");
            sb.Append("  WebsocketPort: ").Append(WebsocketPort).Append("\n");
            sb.Append("  WebserverMode: ").Append(WebserverMode).Append("\n");
            sb.Append("  EnableCustomEmoji: ").Append(EnableCustomEmoji).Append("\n");
            sb.Append("  RestrictCustomEmojiCreation: ").Append(RestrictCustomEmojiCreation).Append("\n");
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
