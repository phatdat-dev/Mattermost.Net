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
    public interface ICustomProfileAttributesApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Create a Custom Profile Attribute field
        /// </summary>
        /// <remarks>
        /// Create a new Custom Profile Attribute field on the system.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createCPAFieldRequest"> (optional)</param>
        /// <returns>PropertyField</returns>
        PropertyField CreateCPAField(CreateCPAFieldRequest? createCPAFieldRequest = default);

        /// <summary>
        /// Create a Custom Profile Attribute field
        /// </summary>
        /// <remarks>
        /// Create a new Custom Profile Attribute field on the system.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createCPAFieldRequest"> (optional)</param>
        /// <returns>ApiResponse of PropertyField</returns>
        ApiResponse<PropertyField> CreateCPAFieldWithHttpInfo(CreateCPAFieldRequest? createCPAFieldRequest = default);
        /// <summary>
        /// Delete a Custom Profile Attribute field
        /// </summary>
        /// <remarks>
        /// Marks a Custom Profile Attribute field and all its values as deleted.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <returns>StatusOK</returns>
        StatusOK DeleteCPAField(string fieldId);

        /// <summary>
        /// Delete a Custom Profile Attribute field
        /// </summary>
        /// <remarks>
        /// Marks a Custom Profile Attribute field and all its values as deleted.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        ApiResponse<StatusOK> DeleteCPAFieldWithHttpInfo(string fieldId);
        /// <summary>
        /// Get Custom Profile Attribute property group data
        /// </summary>
        /// <remarks>
        /// Get the property group used for Custom Profile Attributes.  __Minimum server version__: 10.8  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>GetCPAGroup200Response</returns>
        GetCPAGroup200Response GetCPAGroup();

        /// <summary>
        /// Get Custom Profile Attribute property group data
        /// </summary>
        /// <remarks>
        /// Get the property group used for Custom Profile Attributes.  __Minimum server version__: 10.8  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of GetCPAGroup200Response</returns>
        ApiResponse<GetCPAGroup200Response> GetCPAGroupWithHttpInfo();
        /// <summary>
        /// List all the Custom Profile Attributes fields
        /// </summary>
        /// <remarks>
        /// List all the Custom Profile Attributes fields.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>List&lt;PropertyField&gt;</returns>
        List<PropertyField> ListAllCPAFields();

        /// <summary>
        /// List all the Custom Profile Attributes fields
        /// </summary>
        /// <remarks>
        /// List all the Custom Profile Attributes fields.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of List&lt;PropertyField&gt;</returns>
        ApiResponse<List<PropertyField>> ListAllCPAFieldsWithHttpInfo();
        /// <summary>
        /// List Custom Profile Attribute values
        /// </summary>
        /// <remarks>
        /// List all the Custom Profile Attributes values for specified user.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;view members&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns></returns>
        void ListCPAValues(string userId);

        /// <summary>
        /// List Custom Profile Attribute values
        /// </summary>
        /// <remarks>
        /// List all the Custom Profile Attributes values for specified user.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;view members&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> ListCPAValuesWithHttpInfo(string userId);
        /// <summary>
        /// Patch a Custom Profile Attribute field
        /// </summary>
        /// <remarks>
        /// Partially update a Custom Profile Attribute field by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <param name="patchCPAFieldRequest">Custom Profile Attribute field that is to be updated</param>
        /// <returns>PropertyField</returns>
        PropertyField PatchCPAField(string fieldId, PatchCPAFieldRequest patchCPAFieldRequest);

        /// <summary>
        /// Patch a Custom Profile Attribute field
        /// </summary>
        /// <remarks>
        /// Partially update a Custom Profile Attribute field by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <param name="patchCPAFieldRequest">Custom Profile Attribute field that is to be updated</param>
        /// <returns>ApiResponse of PropertyField</returns>
        ApiResponse<PropertyField> PatchCPAFieldWithHttpInfo(string fieldId, PatchCPAFieldRequest patchCPAFieldRequest);
        /// <summary>
        /// Patch Custom Profile Attribute values
        /// </summary>
        /// <remarks>
        /// Partially update a set of values on the requester&#39;s Custom Profile Attribute fields by providing only the information you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <returns>List&lt;PatchCPAValuesRequestInner&gt;</returns>
        List<PatchCPAValuesRequestInner> PatchCPAValues(List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner);

        /// <summary>
        /// Patch Custom Profile Attribute values
        /// </summary>
        /// <remarks>
        /// Partially update a set of values on the requester&#39;s Custom Profile Attribute fields by providing only the information you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <returns>ApiResponse of List&lt;PatchCPAValuesRequestInner&gt;</returns>
        ApiResponse<List<PatchCPAValuesRequestInner>> PatchCPAValuesWithHttpInfo(List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner);
        /// <summary>
        /// Update custom profile attribute values for a user
        /// </summary>
        /// <remarks>
        /// Update Custom Profile Attribute field values for a specific user.  _This endpoint is experimental._  __Minimum server version__: 11  ##### Permissions Must have permission to edit the user. Users can only edit their own CPA values unless they are system administrators. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <returns>List&lt;PatchCPAValuesRequestInner&gt;</returns>
        List<PatchCPAValuesRequestInner> PatchCPAValuesForUser(string userId, List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner);

        /// <summary>
        /// Update custom profile attribute values for a user
        /// </summary>
        /// <remarks>
        /// Update Custom Profile Attribute field values for a specific user.  _This endpoint is experimental._  __Minimum server version__: 11  ##### Permissions Must have permission to edit the user. Users can only edit their own CPA values unless they are system administrators. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <returns>ApiResponse of List&lt;PatchCPAValuesRequestInner&gt;</returns>
        ApiResponse<List<PatchCPAValuesRequestInner>> PatchCPAValuesForUserWithHttpInfo(string userId, List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ICustomProfileAttributesApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Create a Custom Profile Attribute field
        /// </summary>
        /// <remarks>
        /// Create a new Custom Profile Attribute field on the system.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createCPAFieldRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PropertyField</returns>
        System.Threading.Tasks.Task<PropertyField> CreateCPAFieldAsync(CreateCPAFieldRequest? createCPAFieldRequest = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a Custom Profile Attribute field
        /// </summary>
        /// <remarks>
        /// Create a new Custom Profile Attribute field on the system.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createCPAFieldRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PropertyField)</returns>
        System.Threading.Tasks.Task<ApiResponse<PropertyField>> CreateCPAFieldWithHttpInfoAsync(CreateCPAFieldRequest? createCPAFieldRequest = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a Custom Profile Attribute field
        /// </summary>
        /// <remarks>
        /// Marks a Custom Profile Attribute field and all its values as deleted.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        System.Threading.Tasks.Task<StatusOK> DeleteCPAFieldAsync(string fieldId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a Custom Profile Attribute field
        /// </summary>
        /// <remarks>
        /// Marks a Custom Profile Attribute field and all its values as deleted.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        System.Threading.Tasks.Task<ApiResponse<StatusOK>> DeleteCPAFieldWithHttpInfoAsync(string fieldId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Custom Profile Attribute property group data
        /// </summary>
        /// <remarks>
        /// Get the property group used for Custom Profile Attributes.  __Minimum server version__: 10.8  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GetCPAGroup200Response</returns>
        System.Threading.Tasks.Task<GetCPAGroup200Response> GetCPAGroupAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Custom Profile Attribute property group data
        /// </summary>
        /// <remarks>
        /// Get the property group used for Custom Profile Attributes.  __Minimum server version__: 10.8  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GetCPAGroup200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<GetCPAGroup200Response>> GetCPAGroupWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List all the Custom Profile Attributes fields
        /// </summary>
        /// <remarks>
        /// List all the Custom Profile Attributes fields.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PropertyField&gt;</returns>
        System.Threading.Tasks.Task<List<PropertyField>> ListAllCPAFieldsAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List all the Custom Profile Attributes fields
        /// </summary>
        /// <remarks>
        /// List all the Custom Profile Attributes fields.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PropertyField&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<PropertyField>>> ListAllCPAFieldsWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Custom Profile Attribute values
        /// </summary>
        /// <remarks>
        /// List all the Custom Profile Attributes values for specified user.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;view members&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task ListCPAValuesAsync(string userId, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List Custom Profile Attribute values
        /// </summary>
        /// <remarks>
        /// List all the Custom Profile Attributes values for specified user.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;view members&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> ListCPAValuesWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch a Custom Profile Attribute field
        /// </summary>
        /// <remarks>
        /// Partially update a Custom Profile Attribute field by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <param name="patchCPAFieldRequest">Custom Profile Attribute field that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PropertyField</returns>
        System.Threading.Tasks.Task<PropertyField> PatchCPAFieldAsync(string fieldId, PatchCPAFieldRequest patchCPAFieldRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Patch a Custom Profile Attribute field
        /// </summary>
        /// <remarks>
        /// Partially update a Custom Profile Attribute field by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <param name="patchCPAFieldRequest">Custom Profile Attribute field that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PropertyField)</returns>
        System.Threading.Tasks.Task<ApiResponse<PropertyField>> PatchCPAFieldWithHttpInfoAsync(string fieldId, PatchCPAFieldRequest patchCPAFieldRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch Custom Profile Attribute values
        /// </summary>
        /// <remarks>
        /// Partially update a set of values on the requester&#39;s Custom Profile Attribute fields by providing only the information you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PatchCPAValuesRequestInner&gt;</returns>
        System.Threading.Tasks.Task<List<PatchCPAValuesRequestInner>> PatchCPAValuesAsync(List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Patch Custom Profile Attribute values
        /// </summary>
        /// <remarks>
        /// Partially update a set of values on the requester&#39;s Custom Profile Attribute fields by providing only the information you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PatchCPAValuesRequestInner&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<PatchCPAValuesRequestInner>>> PatchCPAValuesWithHttpInfoAsync(List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update custom profile attribute values for a user
        /// </summary>
        /// <remarks>
        /// Update Custom Profile Attribute field values for a specific user.  _This endpoint is experimental._  __Minimum server version__: 11  ##### Permissions Must have permission to edit the user. Users can only edit their own CPA values unless they are system administrators. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PatchCPAValuesRequestInner&gt;</returns>
        System.Threading.Tasks.Task<List<PatchCPAValuesRequestInner>> PatchCPAValuesForUserAsync(string userId, List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update custom profile attribute values for a user
        /// </summary>
        /// <remarks>
        /// Update Custom Profile Attribute field values for a specific user.  _This endpoint is experimental._  __Minimum server version__: 11  ##### Permissions Must have permission to edit the user. Users can only edit their own CPA values unless they are system administrators. 
        /// </remarks>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PatchCPAValuesRequestInner&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<PatchCPAValuesRequestInner>>> PatchCPAValuesForUserWithHttpInfoAsync(string userId, List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ICustomProfileAttributesApi : ICustomProfileAttributesApiSync, ICustomProfileAttributesApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class CustomProfileAttributesApi : IDisposable, ICustomProfileAttributesApi
    {
        private MattermostClient.Net.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomProfileAttributesApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public CustomProfileAttributesApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomProfileAttributesApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public CustomProfileAttributesApi(string basePath)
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
        /// Initializes a new instance of the <see cref="CustomProfileAttributesApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public CustomProfileAttributesApi(MattermostClient.Net.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="CustomProfileAttributesApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public CustomProfileAttributesApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomProfileAttributesApi"/> class.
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
        public CustomProfileAttributesApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="CustomProfileAttributesApi"/> class using Configuration object.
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
        public CustomProfileAttributesApi(HttpClient client, MattermostClient.Net.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="CustomProfileAttributesApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public CustomProfileAttributesApi(MattermostClient.Net.Client.ISynchronousClient client, MattermostClient.Net.Client.IAsynchronousClient asyncClient, MattermostClient.Net.Client.IReadableConfiguration configuration)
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
        /// Create a Custom Profile Attribute field Create a new Custom Profile Attribute field on the system.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createCPAFieldRequest"> (optional)</param>
        /// <returns>PropertyField</returns>
        public PropertyField CreateCPAField(CreateCPAFieldRequest? createCPAFieldRequest = default)
        {
            MattermostClient.Net.Client.ApiResponse<PropertyField> localVarResponse = CreateCPAFieldWithHttpInfo(createCPAFieldRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a Custom Profile Attribute field Create a new Custom Profile Attribute field on the system.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createCPAFieldRequest"> (optional)</param>
        /// <returns>ApiResponse of PropertyField</returns>
        public MattermostClient.Net.Client.ApiResponse<PropertyField> CreateCPAFieldWithHttpInfo(CreateCPAFieldRequest? createCPAFieldRequest = default)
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

            localVarRequestOptions.Data = createCPAFieldRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<PropertyField>("/api/v4/custom_profile_attributes/fields", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateCPAField", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a Custom Profile Attribute field Create a new Custom Profile Attribute field on the system.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createCPAFieldRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PropertyField</returns>
        public async System.Threading.Tasks.Task<PropertyField> CreateCPAFieldAsync(CreateCPAFieldRequest? createCPAFieldRequest = default, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<PropertyField> localVarResponse = await CreateCPAFieldWithHttpInfoAsync(createCPAFieldRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a Custom Profile Attribute field Create a new Custom Profile Attribute field on the system.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createCPAFieldRequest"> (optional)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PropertyField)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<PropertyField>> CreateCPAFieldWithHttpInfoAsync(CreateCPAFieldRequest? createCPAFieldRequest = default, System.Threading.CancellationToken cancellationToken = default)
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

            localVarRequestOptions.Data = createCPAFieldRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<PropertyField>("/api/v4/custom_profile_attributes/fields", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateCPAField", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a Custom Profile Attribute field Marks a Custom Profile Attribute field and all its values as deleted.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <returns>StatusOK</returns>
        public StatusOK DeleteCPAField(string fieldId)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = DeleteCPAFieldWithHttpInfo(fieldId);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a Custom Profile Attribute field Marks a Custom Profile Attribute field and all its values as deleted.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <returns>ApiResponse of StatusOK</returns>
        public MattermostClient.Net.Client.ApiResponse<StatusOK> DeleteCPAFieldWithHttpInfo(string fieldId)
        {
            // verify the required parameter 'fieldId' is set
            if (fieldId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fieldId' when calling CustomProfileAttributesApi->DeleteCPAField");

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

            localVarRequestOptions.PathParameters.Add("field_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fieldId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Delete<StatusOK>("/api/v4/custom_profile_attributes/fields/{field_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteCPAField", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a Custom Profile Attribute field Marks a Custom Profile Attribute field and all its values as deleted.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of StatusOK</returns>
        public async System.Threading.Tasks.Task<StatusOK> DeleteCPAFieldAsync(string fieldId, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<StatusOK> localVarResponse = await DeleteCPAFieldWithHttpInfoAsync(fieldId, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a Custom Profile Attribute field Marks a Custom Profile Attribute field and all its values as deleted.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (StatusOK)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<StatusOK>> DeleteCPAFieldWithHttpInfoAsync(string fieldId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fieldId' is set
            if (fieldId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fieldId' when calling CustomProfileAttributesApi->DeleteCPAField");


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

            localVarRequestOptions.PathParameters.Add("field_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fieldId)); // path parameter

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<StatusOK>("/api/v4/custom_profile_attributes/fields/{field_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteCPAField", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get Custom Profile Attribute property group data Get the property group used for Custom Profile Attributes.  __Minimum server version__: 10.8  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>GetCPAGroup200Response</returns>
        public GetCPAGroup200Response GetCPAGroup()
        {
            MattermostClient.Net.Client.ApiResponse<GetCPAGroup200Response> localVarResponse = GetCPAGroupWithHttpInfo();
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Custom Profile Attribute property group data Get the property group used for Custom Profile Attributes.  __Minimum server version__: 10.8  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of GetCPAGroup200Response</returns>
        public MattermostClient.Net.Client.ApiResponse<GetCPAGroup200Response> GetCPAGroupWithHttpInfo()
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
            var localVarResponse = this.Client.Get<GetCPAGroup200Response>("/api/v4/custom_profile_attributes/group", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetCPAGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get Custom Profile Attribute property group data Get the property group used for Custom Profile Attributes.  __Minimum server version__: 10.8  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of GetCPAGroup200Response</returns>
        public async System.Threading.Tasks.Task<GetCPAGroup200Response> GetCPAGroupAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<GetCPAGroup200Response> localVarResponse = await GetCPAGroupWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get Custom Profile Attribute property group data Get the property group used for Custom Profile Attributes.  __Minimum server version__: 10.8  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (GetCPAGroup200Response)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<GetCPAGroup200Response>> GetCPAGroupWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<GetCPAGroup200Response>("/api/v4/custom_profile_attributes/group", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetCPAGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List all the Custom Profile Attributes fields List all the Custom Profile Attributes fields.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>List&lt;PropertyField&gt;</returns>
        public List<PropertyField> ListAllCPAFields()
        {
            MattermostClient.Net.Client.ApiResponse<List<PropertyField>> localVarResponse = ListAllCPAFieldsWithHttpInfo();
            return localVarResponse.Data;
        }

        /// <summary>
        /// List all the Custom Profile Attributes fields List all the Custom Profile Attributes fields.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of List&lt;PropertyField&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<PropertyField>> ListAllCPAFieldsWithHttpInfo()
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
            var localVarResponse = this.Client.Get<List<PropertyField>>("/api/v4/custom_profile_attributes/fields", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ListAllCPAFields", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List all the Custom Profile Attributes fields List all the Custom Profile Attributes fields.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PropertyField&gt;</returns>
        public async System.Threading.Tasks.Task<List<PropertyField>> ListAllCPAFieldsAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<PropertyField>> localVarResponse = await ListAllCPAFieldsWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List all the Custom Profile Attributes fields List all the Custom Profile Attributes fields.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PropertyField&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<PropertyField>>> ListAllCPAFieldsWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<List<PropertyField>>("/api/v4/custom_profile_attributes/fields", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ListAllCPAFields", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List Custom Profile Attribute values List all the Custom Profile Attributes values for specified user.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;view members&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns></returns>
        public void ListCPAValues(string userId)
        {
            ListCPAValuesWithHttpInfo(userId);
        }

        /// <summary>
        /// List Custom Profile Attribute values List all the Custom Profile Attributes values for specified user.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;view members&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public MattermostClient.Net.Client.ApiResponse<Object> ListCPAValuesWithHttpInfo(string userId)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling CustomProfileAttributesApi->ListCPAValues");

            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json",
                "schema"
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
            var localVarResponse = this.Client.Get<Object>("/api/v4/users/{user_id}/custom_profile_attributes", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ListCPAValues", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List Custom Profile Attribute values List all the Custom Profile Attributes values for specified user.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;view members&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task ListCPAValuesAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            await ListCPAValuesWithHttpInfoAsync(userId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// List Custom Profile Attribute values List all the Custom Profile Attributes values for specified user.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;view members&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<Object>> ListCPAValuesWithHttpInfoAsync(string userId, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling CustomProfileAttributesApi->ListCPAValues");


            MattermostClient.Net.Client.RequestOptions localVarRequestOptions = new MattermostClient.Net.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json",
                "schema"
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

            var localVarResponse = await this.AsynchronousClient.GetAsync<Object>("/api/v4/users/{user_id}/custom_profile_attributes", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ListCPAValues", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a Custom Profile Attribute field Partially update a Custom Profile Attribute field by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <param name="patchCPAFieldRequest">Custom Profile Attribute field that is to be updated</param>
        /// <returns>PropertyField</returns>
        public PropertyField PatchCPAField(string fieldId, PatchCPAFieldRequest patchCPAFieldRequest)
        {
            MattermostClient.Net.Client.ApiResponse<PropertyField> localVarResponse = PatchCPAFieldWithHttpInfo(fieldId, patchCPAFieldRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a Custom Profile Attribute field Partially update a Custom Profile Attribute field by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <param name="patchCPAFieldRequest">Custom Profile Attribute field that is to be updated</param>
        /// <returns>ApiResponse of PropertyField</returns>
        public MattermostClient.Net.Client.ApiResponse<PropertyField> PatchCPAFieldWithHttpInfo(string fieldId, PatchCPAFieldRequest patchCPAFieldRequest)
        {
            // verify the required parameter 'fieldId' is set
            if (fieldId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fieldId' when calling CustomProfileAttributesApi->PatchCPAField");

            // verify the required parameter 'patchCPAFieldRequest' is set
            if (patchCPAFieldRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchCPAFieldRequest' when calling CustomProfileAttributesApi->PatchCPAField");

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

            localVarRequestOptions.PathParameters.Add("field_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fieldId)); // path parameter
            localVarRequestOptions.Data = patchCPAFieldRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Patch<PropertyField>("/api/v4/custom_profile_attributes/fields/{field_id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchCPAField", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch a Custom Profile Attribute field Partially update a Custom Profile Attribute field by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <param name="patchCPAFieldRequest">Custom Profile Attribute field that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PropertyField</returns>
        public async System.Threading.Tasks.Task<PropertyField> PatchCPAFieldAsync(string fieldId, PatchCPAFieldRequest patchCPAFieldRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<PropertyField> localVarResponse = await PatchCPAFieldWithHttpInfoAsync(fieldId, patchCPAFieldRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch a Custom Profile Attribute field Partially update a Custom Profile Attribute field by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have &#x60;manage_system&#x60; permission. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="fieldId">Custom Profile Attribute field GUID</param>
        /// <param name="patchCPAFieldRequest">Custom Profile Attribute field that is to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PropertyField)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<PropertyField>> PatchCPAFieldWithHttpInfoAsync(string fieldId, PatchCPAFieldRequest patchCPAFieldRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'fieldId' is set
            if (fieldId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'fieldId' when calling CustomProfileAttributesApi->PatchCPAField");

            // verify the required parameter 'patchCPAFieldRequest' is set
            if (patchCPAFieldRequest == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchCPAFieldRequest' when calling CustomProfileAttributesApi->PatchCPAField");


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

            localVarRequestOptions.PathParameters.Add("field_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(fieldId)); // path parameter
            localVarRequestOptions.Data = patchCPAFieldRequest;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PatchAsync<PropertyField>("/api/v4/custom_profile_attributes/fields/{field_id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchCPAField", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch Custom Profile Attribute values Partially update a set of values on the requester&#39;s Custom Profile Attribute fields by providing only the information you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <returns>List&lt;PatchCPAValuesRequestInner&gt;</returns>
        public List<PatchCPAValuesRequestInner> PatchCPAValues(List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner)
        {
            MattermostClient.Net.Client.ApiResponse<List<PatchCPAValuesRequestInner>> localVarResponse = PatchCPAValuesWithHttpInfo(patchCPAValuesRequestInner);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch Custom Profile Attribute values Partially update a set of values on the requester&#39;s Custom Profile Attribute fields by providing only the information you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <returns>ApiResponse of List&lt;PatchCPAValuesRequestInner&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<PatchCPAValuesRequestInner>> PatchCPAValuesWithHttpInfo(List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner)
        {
            // verify the required parameter 'patchCPAValuesRequestInner' is set
            if (patchCPAValuesRequestInner == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchCPAValuesRequestInner' when calling CustomProfileAttributesApi->PatchCPAValues");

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

            localVarRequestOptions.Data = patchCPAValuesRequestInner;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Patch<List<PatchCPAValuesRequestInner>>("/api/v4/custom_profile_attributes/values", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchCPAValues", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Patch Custom Profile Attribute values Partially update a set of values on the requester&#39;s Custom Profile Attribute fields by providing only the information you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PatchCPAValuesRequestInner&gt;</returns>
        public async System.Threading.Tasks.Task<List<PatchCPAValuesRequestInner>> PatchCPAValuesAsync(List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<PatchCPAValuesRequestInner>> localVarResponse = await PatchCPAValuesWithHttpInfoAsync(patchCPAValuesRequestInner, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Patch Custom Profile Attribute values Partially update a set of values on the requester&#39;s Custom Profile Attribute fields by providing only the information you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PatchCPAValuesRequestInner&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<PatchCPAValuesRequestInner>>> PatchCPAValuesWithHttpInfoAsync(List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'patchCPAValuesRequestInner' is set
            if (patchCPAValuesRequestInner == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchCPAValuesRequestInner' when calling CustomProfileAttributesApi->PatchCPAValues");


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

            localVarRequestOptions.Data = patchCPAValuesRequestInner;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PatchAsync<List<PatchCPAValuesRequestInner>>("/api/v4/custom_profile_attributes/values", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchCPAValues", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update custom profile attribute values for a user Update Custom Profile Attribute field values for a specific user.  _This endpoint is experimental._  __Minimum server version__: 11  ##### Permissions Must have permission to edit the user. Users can only edit their own CPA values unless they are system administrators. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <returns>List&lt;PatchCPAValuesRequestInner&gt;</returns>
        public List<PatchCPAValuesRequestInner> PatchCPAValuesForUser(string userId, List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner)
        {
            MattermostClient.Net.Client.ApiResponse<List<PatchCPAValuesRequestInner>> localVarResponse = PatchCPAValuesForUserWithHttpInfo(userId, patchCPAValuesRequestInner);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update custom profile attribute values for a user Update Custom Profile Attribute field values for a specific user.  _This endpoint is experimental._  __Minimum server version__: 11  ##### Permissions Must have permission to edit the user. Users can only edit their own CPA values unless they are system administrators. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <returns>ApiResponse of List&lt;PatchCPAValuesRequestInner&gt;</returns>
        public MattermostClient.Net.Client.ApiResponse<List<PatchCPAValuesRequestInner>> PatchCPAValuesForUserWithHttpInfo(string userId, List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling CustomProfileAttributesApi->PatchCPAValuesForUser");

            // verify the required parameter 'patchCPAValuesRequestInner' is set
            if (patchCPAValuesRequestInner == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchCPAValuesRequestInner' when calling CustomProfileAttributesApi->PatchCPAValuesForUser");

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

            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = patchCPAValuesRequestInner;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request
            var localVarResponse = this.Client.Patch<List<PatchCPAValuesRequestInner>>("/api/v4/users/{user_id}/custom_profile_attributes", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchCPAValuesForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update custom profile attribute values for a user Update Custom Profile Attribute field values for a specific user.  _This endpoint is experimental._  __Minimum server version__: 11  ##### Permissions Must have permission to edit the user. Users can only edit their own CPA values unless they are system administrators. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PatchCPAValuesRequestInner&gt;</returns>
        public async System.Threading.Tasks.Task<List<PatchCPAValuesRequestInner>> PatchCPAValuesForUserAsync(string userId, List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner, System.Threading.CancellationToken cancellationToken = default)
        {
            MattermostClient.Net.Client.ApiResponse<List<PatchCPAValuesRequestInner>> localVarResponse = await PatchCPAValuesForUserWithHttpInfoAsync(userId, patchCPAValuesRequestInner, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update custom profile attribute values for a user Update Custom Profile Attribute field values for a specific user.  _This endpoint is experimental._  __Minimum server version__: 11  ##### Permissions Must have permission to edit the user. Users can only edit their own CPA values unless they are system administrators. 
        /// </summary>
        /// <exception cref="MattermostClient.Net.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="userId">User GUID</param>
        /// <param name="patchCPAValuesRequestInner">Custom Profile Attribute values that are to be updated</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PatchCPAValuesRequestInner&gt;)</returns>
        public async System.Threading.Tasks.Task<MattermostClient.Net.Client.ApiResponse<List<PatchCPAValuesRequestInner>>> PatchCPAValuesForUserWithHttpInfoAsync(string userId, List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'userId' is set
            if (userId == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'userId' when calling CustomProfileAttributesApi->PatchCPAValuesForUser");

            // verify the required parameter 'patchCPAValuesRequestInner' is set
            if (patchCPAValuesRequestInner == null)
                throw new MattermostClient.Net.Client.ApiException(400, "Missing required parameter 'patchCPAValuesRequestInner' when calling CustomProfileAttributesApi->PatchCPAValuesForUser");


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

            localVarRequestOptions.PathParameters.Add("user_id", MattermostClient.Net.Client.ClientUtils.ParameterToString(userId)); // path parameter
            localVarRequestOptions.Data = patchCPAValuesRequestInner;

            // authentication (bearerAuth) required
            // bearer authentication required
            if (!string.IsNullOrEmpty(this.Configuration.AccessToken) && !localVarRequestOptions.HeaderParameters.ContainsKey("Authorization"))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", "Bearer " + this.Configuration.AccessToken);
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PatchAsync<List<PatchCPAValuesRequestInner>>("/api/v4/users/{user_id}/custom_profile_attributes", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PatchCPAValuesForUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
