# MattermostClient.Net - the C# library for the Mattermost API

The Mattermost Web Services API enables Mattermost clients and third-party applications to interact with Mattermost servers.

[Official JavaScript and Golang drivers](#/#official-drivers) are available to simplify API integration.

By using this API, you agree to our [terms of service](https://about.mattermost.com/default-terms/).

[Find out more about Mattermost](https://about.mattermost.com/)

## Contents

### Core Concepts

- [Schema & Conventions](#/#schema- -conventions)
- [Authentication](#/#authentication)
- [Rate Limiting](#/#rate-limiting)
- [Error Handling](#/#error-handling)
- [WebSocket](#/#websocket)

  - [Authentication](#/#authentication-1)

  - [Websocket Events](#/#websocket-events)

  - [Websocket API](#/#websocket-api)

### Drivers

- [Official Drivers](#/#official-drivers)
- [Community-built Drivers](#/#community-built-drivers)

### Community

- [Support](#/#support)
- [Contributing](#/#contributing)

## Schema & Conventions

- All API access is through HTTP(S) requests at `your-mattermost-url/api/v4`.
- All request and response bodies are `application/json`.
- When using endpoints that require a user id, the string `me` can be used in place of the user id to indicate the action is to be taken for the logged in user.
- For all endpoints that implement pagination via the `per_page` parameter:

  - Maximum items per page: 200 (requests exceeding this will be silently truncated)

  - Default value if a paged API requires a `per_page` parameter and it is not provided: 60

## Authentication

There are multiple ways to authenticate against the Mattermost API.

All examples assume there is a Mattermost instance running at http://localhost:8065.

### Session Token

Make an HTTP POST to `your-mattermost-url/api/v4/users/login` with a JSON
body indicating the user's `login_id`, `password` and optionally the MFA
`token`. The `login_id` can be an email, username or an AD/LDAP ID
depending on the system's configuration.

```bash
curl -i -d '{\"login_id\":\"someone@nowhere.com\",\"password\":\"thisisabadpassword\"}' http://localhost:8065/api/v4/users/login
```

NOTE: If you're running cURL on windows, you will have to change the single quotes to double quotes, and escape the inner double quotes with backslash, like below:

```bash
curl -i -d \"{\\\"login_id\\\":\\\"someone@nowhere.com\\\",\\\"password\\\":\\\"thisisabadpassword\\\"}\" http://localhost:8065/api/v4/users/login
```

If successful, the response will contain a `Token` header and a user object in the body.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Permissions-Policy:
Referrer-Policy: no-referrer
Token: ckh3t4knu3fzujt76o57f5jo4w
Vary: Origin
Vary: Accept-Encoding
X-Content-Type-Options: nosniff
X-Request-Id: bk3uzm335jr9tnoh4mcsybmmjr
X-Version-Id: 10.6.0.13685270376.215f100adf6ccda09afcaaa84ac4bfbd.true
Date: Fri, 28 Mar 2025 09:33:22 GMT
Content-Length: 796

{{user object as json}}
```

Include the `Token` as part of the `Authorization` header on your future API requests with the `Bearer` method.

```bash
curl -i -H 'Authorization: Bearer ckh3t4knu3fzujt76o57f5jo4w' http://localhost:8065/api/v4/users/me
```

Alternatively, include the `Token` as your `MMAUTHTOKEN` cookie value on you future API requests:

```bash
curl -i -H 'Cookie: MMAUTHTOKEN=ckh3t4knu3fzujt76o57f5jo4w' http://localhost:8065/api/v4/users/me
```

You should now be able to access the API as the user you logged in as.

### Personal Access Tokens

Using [personal access tokens](https://developers.mattermost.com/integrate/reference/personal-access-token/) is very similar to using a session token. The only real difference is that session tokens will expire, while personal access tokens will live until they are manually revoked by the user or an admin.

Just like session tokens, include the personal access token as part of the `Authorization` header in your requests using the `Bearer` method. Assuming our personal access token is `9xuqwrwgstrb3mzrxb83nb357a`, we could use it as shown below.

```bash
curl -i -H 'Authorization: Bearer 9xuqwrwgstrb3mzrxb83nb357a' http://localhost:8065/api/v4/users/me
```

## Rate Limiting

Whenever you make an HTTP request to the Mattermost API you might notice
the following headers included in the response:

```http
X-Ratelimit-Limit: 10
X-Ratelimit-Remaining: 9
X-Ratelimit-Reset: 1441983590
```

These headers are telling you your current rate limit status.

| Header                | Description                                                   |
| :-------------------- | :------------------------------------------------------------ |
| X-Ratelimit-Limit     | The maximum number of requests you can make per second.       |
| X-Ratelimit-Remaining | The number of requests remaining in the current window.       |
| X-Ratelimit-Reset     | The remaining UTC epoch seconds before the rate limit resets. |

If you exceed your rate limit for a window you will receive the following error in the body of the response:

```http
HTTP/1.1 429 Too Many Requests
Date: Tue, 10 Sep 2015 11:20:28 GMT
X-RateLimit-Limit: 10
X-RateLimit-Remaining: 0
X-RateLimit-Reset: 1

limit exceeded
```

## Error Handling

All errors will return an appropriate HTTP response code along with the
following JSON body:

```json
{
    \"id\": \"the.error.id\",
    \"message\": \"Something went wrong\", // the reason for the error
    \"request_id\": \"\", // the ID of the request
    \"status_code\": 0, // the HTTP status code
    \"is_oauth\": false // whether the error is OAuth specific
}

```

## WebSocket

In addition to the HTTP RESTful web service, Mattermost also offers a WebSocket event delivery system and some API functionality.

To connect to the WebSocket follow the standard opening handshake as [defined by the RFC specification](https://tools.ietf.org/html/rfc6455#section-1.3) to the `/api/v4/websocket` endpoint of Mattermost.

### Authentication

The Mattermost WebSocket can be authenticated using [the standard API authentication methods](/#/#authentication) (by a cookie or with an explicit Authorization header) or through an authentication challenge. If you're authenticating from a browser and have logged in with the Mattermost API, your authentication cookie should already be set. This is how the Mattermost webapp authenticates with the WebSocket.

To authenticate with an authentication challenge, first connect the WebSocket and then send the following JSON over the connection:

```json
{
  \"seq\": 1,
  \"action\": \"authentication_challenge\",
  \"data\": {
    \"token\": \"mattermosttokengoeshere\"
  }
}
```

If successful, you will receive a standard OK response over the WebSocket connection:

```json
{
  \"status\": \"OK\",
  \"seq_reply\": 1
}
```

Once successfully authenticated, the server will pass a `hello` WebSocket event containing server version over the connection.

### Websocket Events

WebSocket events are primarily used to alert the client to changes in Mattermost, such as delivering new posts or alerting the client that another user is typing in a channel.

Events on the WebSocket will have the form:

```json
{
  \"event\": \"hello\",
  \"data\": {
    \"server_version\": \"3.6.0.1451.1c38da627ebb4e3635677db6939e9195\"
  },
  \"broadcast\":{
    \"omit_users\": null,
    \"user_id\": \"ay5sq51sebfh58ktrce5ijtcwy\",
    \"channel_id\": \"\",
    \"team_id\": \"\"
  },
  \"seq\": 0
}
```

The `event` field indicates the event type, `data` contains any data relevant to the event and `broadcast` contains information about who the event was sent to. For example, the above example has `user_id` set to \"ay5sq51sebfh58ktrce5ijtcwy\" meaning that only the user with that ID received this event broadcast. The `omit_users` field can contain an array of user IDs that were specifically omitted from receiving the event.

The list of Mattermost WebSocket events are:

- added_to_team
- authentication_challenge
- channel_converted
- channel_created
- channel_deleted
- channel_member_updated
- channel_updated
- channel_viewed
- config_changed
- delete_team
- direct_added
- emoji_added
- ephemeral_message
- group_added
- hello
- leave_team
- license_changed
- memberrole_updated
- new_user
- plugin_disabled
- plugin_enabled
- plugin_statuses_changed
- post_deleted
- post_edited
- post_unread
- posted
- preference_changed
- preferences_changed
- preferences_deleted
- reaction_added
- reaction_removed
- response
- role_updated
- status_change
- typing
- update_team
- user_added
- user_removed
- user_role_updated
- user_updated
- dialog_opened
- thread_updated
- thread_follow_changed
- thread_read_changed

### Websocket API

Mattermost has some basic support for WebSocket APIs. A connected WebSocket can make requests by sending the following over the connection:

```json
{
  \"action\": \"user_typing\",
  \"seq\": 2,
  \"data\": {
    \"channel_id\": \"nhze199c4j87ped4wannrjdt9c\",
    \"parent_id\": \"\"
  }
}
```

This is an example of making a `user_typing` request, with the purpose of alerting the server that the connected client has begun typing in a channel or thread. The `action` field indicates what is being requested, and performs a similar duty as the route in a HTTP API. The `data` field is used to add any additional data along with the request. The server supports binary websocket messages as well in case the client has such a requirement.

The `seq` or sequence number is set by the client and should be incremented with every use. It is used to distinguish responses to requests that come down the WebSocket. For example, a standard response to the above request would be:

```json
{
  \"status\": \"OK\",
  \"seq_reply\": 2
}
```

Notice `seq_reply` is 2, matching the `seq` of the original request. Using this a client can distinguish which request the response is meant for.

If there was any information to respond with, it would be encapsulated in a `data` field.

In the case of an error, the response would be:

```json
{
  \"status\": \"FAIL\",
  \"seq_reply\": 2,
  \"error\": {
    \"id\": \"some.error.id.here\",
    \"message\": \"Some error message here\"
  }
}
```

The list of WebSocket API actions is:

- user_typing
- get_statuses
- get_statuses_by_ids

To see how these actions work, please refer to either the [Golang WebSocket driver](https://github.com/mattermost/mattermost/blob/master/server/public/model/websocket_client.go) or our [JavaScript WebSocket driver](https://github.com/mattermost/mattermost/blob/master/webapp/platform/client/src/websocket.ts).

## Drivers

The easiest way to interact with the Mattermost Web Service API is through
a language specific driver.

### Official Drivers

- Mattermost JavaScript/TypeScript Driver

  - [NPM](https://www.npmjs.com/package/@mattermost/client)
  - [Source](https://github.com/mattermost/mattermost/tree/master/webapp/platform/client)

- [Mattermost Golang Driver](https://pkg.go.dev/github.com/mattermost/mattermost/server/public/model#Client4)

### Community-built Drivers

For community-built drivers and API wrappers, see [our app directory](https://mattermost.com/marketplace-category/mattermost-developers-tools/).

## Support

Mattermost core committers work with the community to keep the API documentation up-to-date.
If you have questions on API routes not listed in this reference, you can:

- [Join the Mattermost community server](https://community.mattermost.com) to ask questions in the Developers channel
- Contact us at feedback@mattermost.com

[Bug reports](https://github.com/mattermost/mattermost/issues) in the documentation or the API are also welcome, as are pull requests to fix the issues.

## Contributing

When you have answers to API questions not addressed in our documentation we ask you to consider making a pull request to improve our reference. Small and large changes are all welcome.

We also have [Help Wanted tickets](https://github.com/mattermost/mattermost/issues?q=is%3Aopen+is%3Aissue+label%3AArea%2FAPI) available for community members who would like to help others more easily use the APIs. We acknowledge everyone's contribution in the [release notes of our next version](https://docs.mattermost.com/administration/changelog.html#contributors).

The source code for this API reference is hosted at https://github.com/mattermost/mattermost/tree/master/api.

This C# SDK is automatically generated by the [OpenAPI Generator](https://openapi-generator.tech) project:

- API version: 4.0.0
- SDK version: 1.0.0
- Generator version: 7.17.0
- Build package: org.openapitools.codegen.languages.CSharpClientCodegen

<a id="frameworks-supported"></a>

## Frameworks supported

<a id="dependencies"></a>

## Dependencies

- [Json.NET](https://www.nuget.org/packages/Newtonsoft.Json/) - 13.0.2 or later
- [JsonSubTypes](https://www.nuget.org/packages/JsonSubTypes/) - 1.8.0 or later
- [System.ComponentModel.Annotations](https://www.nuget.org/packages/System.ComponentModel.Annotations) - 5.0.0 or later

The DLLs included in the package may not be the latest version. We recommend using [NuGet](https://docs.nuget.org/consume/installing-nuget) to obtain the latest version of the packages:

```
Install-Package Newtonsoft.Json
Install-Package JsonSubTypes
Install-Package System.ComponentModel.Annotations
```

<a id="installation"></a>

## Installation

Run the following command to generate the DLL

- [Mac/Linux] `/bin/sh build.sh`
- [Windows] `build.bat`

Then include the DLL (under the `bin` folder) in the C# project, and use the namespaces:

```csharp
using MattermostClient.Net.Api;
using MattermostClient.Net.Client;
using MattermostClient.Net.Model;
```

<a id="packaging"></a>

## Packaging

A `.nuspec` is included with the project. You can follow the Nuget quickstart to [create](https://docs.microsoft.com/en-us/nuget/quickstart/create-and-publish-a-package#create-the-package) and [publish](https://docs.microsoft.com/en-us/nuget/quickstart/create-and-publish-a-package#publish-the-package) packages.

This `.nuspec` uses placeholders from the `.csproj`, so build the `.csproj` directly:

```
nuget pack -Build -OutputDirectory out MattermostClient.Net.csproj
```

Then, publish to a [local feed](https://docs.microsoft.com/en-us/nuget/hosting-packages/local-feeds) or [other host](https://docs.microsoft.com/en-us/nuget/hosting-packages/overview) and consume the new package via Nuget as usual.

<a id="usage"></a>

## Usage

To use the API client with a HTTP proxy, setup a `System.Net.WebProxy`

```csharp
Configuration c = new Configuration();
System.Net.WebProxy webProxy = new System.Net.WebProxy("http://myProxyUrl:80/");
webProxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
c.Proxy = webProxy;
```

### Connections

Each ApiClass (properly the ApiClient inside it) will create an instance of HttpClient. It will use that for the entire lifecycle and dispose it when called the Dispose method.

To better manager the connections it's a common practice to reuse the HttpClient and HttpClientHandler (see [here](https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net) for details). To use your own HttpClient instance just pass it to the ApiClass constructor.

```csharp
HttpClientHandler yourHandler = new HttpClientHandler();
HttpClient yourHttpClient = new HttpClient(yourHandler);
var api = new YourApiClass(yourHttpClient, yourHandler);
```

If you want to use an HttpClient and don't have access to the handler, for example in a DI context in Asp.net Core when using IHttpClientFactory.

```csharp
HttpClient yourHttpClient = new HttpClient();
var api = new YourApiClass(yourHttpClient);
```

You'll loose some configuration settings, the features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings. You need to either manually handle those in your setup of the HttpClient or they won't be available.

Here an example of DI setup in a sample web project:

```csharp
services.AddHttpClient<YourApiClass>(httpClient =>
   new PetApi(httpClient));
```

<a id="getting-started"></a>

## Getting Started

```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using MattermostClient.Net.Api;
using MattermostClient.Net.Client;
using MattermostClient.Net.Model;

namespace Example
{
    public class Example
    {
        public static void Main()
        {

            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: bearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var policyId = "policyId_example";  // string | The ID of the access control policy.
            var assignAccessControlPolicyToChannelsRequest = new AssignAccessControlPolicyToChannelsRequest(); // AssignAccessControlPolicyToChannelsRequest |

            try
            {
                // Assign an access control policy to channels
                StatusOK result = apiInstance.AssignAccessControlPolicyToChannels(policyId, assignAccessControlPolicyToChannelsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException e)
            {
                Debug.Print("Exception when calling AccessControlApi.AssignAccessControlPolicyToChannels: " + e.Message );
                Debug.Print("Status Code: "+ e.ErrorCode);
                Debug.Print(e.StackTrace);
            }

        }
    }
}
```

<a id="documentation-for-api-endpoints"></a>

## Documentation for API Endpoints

All URIs are relative to _http://localhost:8065_

| Class                         | Method                                                                                                                                                | HTTP request                                                                              | Description                                                                                                     |
| ----------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------- |
| _AccessControlApi_            | [**AssignAccessControlPolicyToChannels**](docs/AccessControlApi.md#assignaccesscontrolpolicytochannels)                                               | **POST** /api/v4/access_control_policies/{policy_id}/assign                               | Assign an access control policy to channels                                                                     |
| _AccessControlApi_            | [**CheckAccessControlPolicyExpression**](docs/AccessControlApi.md#checkaccesscontrolpolicyexpression)                                                 | **POST** /api/v4/access_control_policies/cel/check                                        | Check an access control policy expression                                                                       |
| _AccessControlApi_            | [**CreateAccessControlPolicy**](docs/AccessControlApi.md#createaccesscontrolpolicy)                                                                   | **PUT** /api/v4/access_control_policies                                                   | Create an access control policy                                                                                 |
| _AccessControlApi_            | [**DeleteAccessControlPolicy**](docs/AccessControlApi.md#deleteaccesscontrolpolicy)                                                                   | **DELETE** /api/v4/access_control_policies/{policy_id}                                    | Delete an access control policy                                                                                 |
| _AccessControlApi_            | [**GetAccessControlPolicy**](docs/AccessControlApi.md#getaccesscontrolpolicy)                                                                         | **GET** /api/v4/access_control_policies/{policy_id}                                       | Get an access control policy                                                                                    |
| _AccessControlApi_            | [**GetAccessControlPolicyAutocompleteFields**](docs/AccessControlApi.md#getaccesscontrolpolicyautocompletefields)                                     | **GET** /api/v4/access_control_policies/cel/autocomplete/fields                           | Get autocomplete fields for access control policies                                                             |
| _AccessControlApi_            | [**GetCELVisualAST**](docs/AccessControlApi.md#getcelvisualast)                                                                                       | **POST** /api/v4/access_control_policies/cel/visual_ast                                   | Get the visual AST for a CEL expression                                                                         |
| _AccessControlApi_            | [**GetChannelAccessControlAttributes**](docs/AccessControlApi.md#getchannelaccesscontrolattributes)                                                   | **GET** /api/v4/channels/{channel_id}/access_control/attributes                           | Get access control attributes for a channel                                                                     |
| _AccessControlApi_            | [**GetChannelsForAccessControlPolicy**](docs/AccessControlApi.md#getchannelsforaccesscontrolpolicy)                                                   | **GET** /api/v4/access_control_policies/{policy_id}/resources/channels                    | Get channels for an access control policy                                                                       |
| _AccessControlApi_            | [**SearchAccessControlPolicies**](docs/AccessControlApi.md#searchaccesscontrolpolicies)                                                               | **POST** /api/v4/access_control_policies/search                                           | Search access control policies                                                                                  |
| _AccessControlApi_            | [**SearchChannelsForAccessControlPolicy**](docs/AccessControlApi.md#searchchannelsforaccesscontrolpolicy)                                             | **POST** /api/v4/access_control_policies/{policy_id}/resources/channels/search            | Search channels for an access control policy                                                                    |
| _AccessControlApi_            | [**TestAccessControlPolicyExpression**](docs/AccessControlApi.md#testaccesscontrolpolicyexpression)                                                   | **POST** /api/v4/access_control_policies/cel/test                                         | Test an access control policy expression                                                                        |
| _AccessControlApi_            | [**UnassignAccessControlPolicyFromChannels**](docs/AccessControlApi.md#unassignaccesscontrolpolicyfromchannels)                                       | **DELETE** /api/v4/access_control_policies/{policy_id}/unassign                           | Unassign an access control policy from channels                                                                 |
| _AccessControlApi_            | [**UpdateAccessControlPoliciesActive**](docs/AccessControlApi.md#updateaccesscontrolpoliciesactive)                                                   | **PUT** /api/v4/access_control_policies/activate                                          | Activate or deactivate access control policies                                                                  |
| _AccessControlApi_            | [**UpdateAccessControlPolicyActiveStatus**](docs/AccessControlApi.md#updateaccesscontrolpolicyactivestatus)                                           | **GET** /api/v4/access_control_policies/{policy_id}/activate                              | Activate or deactivate an access control policy                                                                 |
| _AccessControlApi_            | [**ValidateExpressionAgainstRequester**](docs/AccessControlApi.md#validateexpressionagainstrequester)                                                 | **POST** /api/v4/access_control_policies/cel/validate_requester                           | Validate if the current user matches a CEL expression                                                           |
| _AgentsApi_                   | [**GetAgents**](docs/AgentsApi.md#getagents)                                                                                                          | **GET** /api/v4/agents                                                                    | Get available agents                                                                                            |
| _AgentsApi_                   | [**GetLLMServices**](docs/AgentsApi.md#getllmservices)                                                                                                | **GET** /api/v4/llmservices                                                               | Get available LLM services                                                                                      |
| _AuditLogsApi_                | [**AddAuditLogCertificate**](docs/AuditLogsApi.md#addauditlogcertificate)                                                                             | **POST** /api/v4/audit_logs/certificate                                                   | Upload audit log certificate                                                                                    |
| _AuditLogsApi_                | [**RemoveAuditLogCertificate**](docs/AuditLogsApi.md#removeauditlogcertificate)                                                                       | **DELETE** /api/v4/audit_logs/certificate                                                 | Remove audit log certificate                                                                                    |
| _AuthenticationApi_           | [**MigrateAuthToLdap**](docs/AuthenticationApi.md#migrateauthtoldap)                                                                                  | **POST** /api/v4/users/migrate_auth/ldap                                                  | Migrate user accounts authentication type to LDAP.                                                              |
| _AuthenticationApi_           | [**MigrateAuthToSaml**](docs/AuthenticationApi.md#migrateauthtosaml)                                                                                  | **POST** /api/v4/users/migrate_auth/saml                                                  | Migrate user accounts authentication type to SAML.                                                              |
| _BleveApi_                    | [**PurgeBleveIndexes**](docs/BleveApi.md#purgebleveindexes)                                                                                           | **POST** /api/v4/bleve/purge_indexes                                                      | Purge all Bleve indexes                                                                                         |
| _BookmarksApi_                | [**CreateChannelBookmark**](docs/BookmarksApi.md#createchannelbookmark)                                                                               | **POST** /api/v4/channels/{channel_id}/bookmarks                                          | Create channel bookmark                                                                                         |
| _BookmarksApi_                | [**DeleteChannelBookmark**](docs/BookmarksApi.md#deletechannelbookmark)                                                                               | **DELETE** /api/v4/channels/{channel_id}/bookmarks/{bookmark_id}                          | Delete channel bookmark                                                                                         |
| _BookmarksApi_                | [**ListChannelBookmarksForChannel**](docs/BookmarksApi.md#listchannelbookmarksforchannel)                                                             | **GET** /api/v4/channels/{channel_id}/bookmarks                                           | Get channel bookmarks for Channel                                                                               |
| _BookmarksApi_                | [**UpdateChannelBookmark**](docs/BookmarksApi.md#updatechannelbookmark)                                                                               | **PATCH** /api/v4/channels/{channel_id}/bookmarks/{bookmark_id}                           | Update channel bookmark                                                                                         |
| _BookmarksApi_                | [**UpdateChannelBookmarkSortOrder**](docs/BookmarksApi.md#updatechannelbookmarksortorder)                                                             | **POST** /api/v4/channels/{channel_id}/bookmarks/{bookmark_id}/sort_order                 | Update channel bookmark's order                                                                                 |
| _BotsApi_                     | [**AssignBot**](docs/BotsApi.md#assignbot)                                                                                                            | **POST** /api/v4/bots/{bot_user_id}/assign/{user_id}                                      | Assign a bot to a user                                                                                          |
| _BotsApi_                     | [**ConvertBotToUser**](docs/BotsApi.md#convertbottouser)                                                                                              | **POST** /api/v4/bots/{bot_user_id}/convert_to_user                                       | Convert a bot into a user                                                                                       |
| _BotsApi_                     | [**ConvertUserToBot**](docs/BotsApi.md#convertusertobot)                                                                                              | **POST** /api/v4/users/{user_id}/convert_to_bot                                           | Convert a user into a bot                                                                                       |
| _BotsApi_                     | [**CreateBot**](docs/BotsApi.md#createbot)                                                                                                            | **POST** /api/v4/bots                                                                     | Create a bot                                                                                                    |
| _BotsApi_                     | [**DeleteBotIconImage**](docs/BotsApi.md#deleteboticonimage)                                                                                          | **DELETE** /api/v4/bots/{bot_user_id}/icon                                                | Delete bot's LHS icon image                                                                                     |
| _BotsApi_                     | [**DisableBot**](docs/BotsApi.md#disablebot)                                                                                                          | **POST** /api/v4/bots/{bot_user_id}/disable                                               | Disable a bot                                                                                                   |
| _BotsApi_                     | [**EnableBot**](docs/BotsApi.md#enablebot)                                                                                                            | **POST** /api/v4/bots/{bot_user_id}/enable                                                | Enable a bot                                                                                                    |
| _BotsApi_                     | [**GetBot**](docs/BotsApi.md#getbot)                                                                                                                  | **GET** /api/v4/bots/{bot_user_id}                                                        | Get a bot                                                                                                       |
| _BotsApi_                     | [**GetBotIconImage**](docs/BotsApi.md#getboticonimage)                                                                                                | **GET** /api/v4/bots/{bot_user_id}/icon                                                   | Get bot's LHS icon                                                                                              |
| _BotsApi_                     | [**GetBots**](docs/BotsApi.md#getbots)                                                                                                                | **GET** /api/v4/bots                                                                      | Get bots                                                                                                        |
| _BotsApi_                     | [**PatchBot**](docs/BotsApi.md#patchbot)                                                                                                              | **PUT** /api/v4/bots/{bot_user_id}                                                        | Patch a bot                                                                                                     |
| _BotsApi_                     | [**SetBotIconImage**](docs/BotsApi.md#setboticonimage)                                                                                                | **POST** /api/v4/bots/{bot_user_id}/icon                                                  | Set bot's LHS icon image                                                                                        |
| _BrandApi_                    | [**DeleteBrandImage**](docs/BrandApi.md#deletebrandimage)                                                                                             | **DELETE** /api/v4/brand/image                                                            | Delete current brand image                                                                                      |
| _BrandApi_                    | [**GetBrandImage**](docs/BrandApi.md#getbrandimage)                                                                                                   | **GET** /api/v4/brand/image                                                               | Get brand image                                                                                                 |
| _BrandApi_                    | [**UploadBrandImage**](docs/BrandApi.md#uploadbrandimage)                                                                                             | **POST** /api/v4/brand/image                                                              | Upload brand image                                                                                              |
| _ChannelsApi_                 | [**AddChannelMember**](docs/ChannelsApi.md#addchannelmember)                                                                                          | **POST** /api/v4/channels/{channel_id}/members                                            | Add user(s) to channel                                                                                          |
| _ChannelsApi_                 | [**AutocompleteChannelsForTeam**](docs/ChannelsApi.md#autocompletechannelsforteam)                                                                    | **GET** /api/v4/teams/{team_id}/channels/autocomplete                                     | Autocomplete channels                                                                                           |
| _ChannelsApi_                 | [**AutocompleteChannelsForTeamForSearch**](docs/ChannelsApi.md#autocompletechannelsforteamforsearch)                                                  | **GET** /api/v4/teams/{team_id}/channels/search_autocomplete                              | Autocomplete channels for search                                                                                |
| _ChannelsApi_                 | [**ChannelMembersMinusGroupMembers**](docs/ChannelsApi.md#channelmembersminusgroupmembers)                                                            | **GET** /api/v4/channels/{channel_id}/members_minus_group_members                         | Channel members minus group members.                                                                            |
| _ChannelsApi_                 | [**CreateChannel**](docs/ChannelsApi.md#createchannel)                                                                                                | **POST** /api/v4/channels                                                                 | Create a channel                                                                                                |
| _ChannelsApi_                 | [**CreateDirectChannel**](docs/ChannelsApi.md#createdirectchannel)                                                                                    | **POST** /api/v4/channels/direct                                                          | Create a direct message channel                                                                                 |
| _ChannelsApi_                 | [**CreateGroupChannel**](docs/ChannelsApi.md#creategroupchannel)                                                                                      | **POST** /api/v4/channels/group                                                           | Create a group message channel                                                                                  |
| _ChannelsApi_                 | [**CreateSidebarCategoryForTeamForUser**](docs/ChannelsApi.md#createsidebarcategoryforteamforuser)                                                    | **POST** /api/v4/users/{user_id}/teams/{team_id}/channels/categories                      | Create user's sidebar category                                                                                  |
| _ChannelsApi_                 | [**DeleteChannel**](docs/ChannelsApi.md#deletechannel)                                                                                                | **DELETE** /api/v4/channels/{channel_id}                                                  | Delete a channel                                                                                                |
| _ChannelsApi_                 | [**GetAllChannels**](docs/ChannelsApi.md#getallchannels)                                                                                              | **GET** /api/v4/channels                                                                  | Get a list of all channels                                                                                      |
| _ChannelsApi_                 | [**GetChannel**](docs/ChannelsApi.md#getchannel)                                                                                                      | **GET** /api/v4/channels/{channel_id}                                                     | Get a channel                                                                                                   |
| _ChannelsApi_                 | [**GetChannelAccessControlAttributes**](docs/ChannelsApi.md#getchannelaccesscontrolattributes)                                                        | **GET** /api/v4/channels/{channel_id}/access_control/attributes                           | Get access control attributes for a channel                                                                     |
| _ChannelsApi_                 | [**GetChannelByName**](docs/ChannelsApi.md#getchannelbyname)                                                                                          | **GET** /api/v4/teams/{team_id}/channels/name/{channel_name}                              | Get a channel by name                                                                                           |
| _ChannelsApi_                 | [**GetChannelByNameForTeamName**](docs/ChannelsApi.md#getchannelbynameforteamname)                                                                    | **GET** /api/v4/teams/name/{team_name}/channels/name/{channel_name}                       | Get a channel by name and team name                                                                             |
| _ChannelsApi_                 | [**GetChannelMember**](docs/ChannelsApi.md#getchannelmember)                                                                                          | **GET** /api/v4/channels/{channel_id}/members/{user_id}                                   | Get channel member                                                                                              |
| _ChannelsApi_                 | [**GetChannelMemberCountsByGroup**](docs/ChannelsApi.md#getchannelmembercountsbygroup)                                                                | **GET** /api/v4/channels/{channel_id}/member_counts_by_group                              | Channel members counts for each group that has atleast one member in the channel                                |
| _ChannelsApi_                 | [**GetChannelMembers**](docs/ChannelsApi.md#getchannelmembers)                                                                                        | **GET** /api/v4/channels/{channel_id}/members                                             | Get channel members                                                                                             |
| _ChannelsApi_                 | [**GetChannelMembersByIds**](docs/ChannelsApi.md#getchannelmembersbyids)                                                                              | **POST** /api/v4/channels/{channel_id}/members/ids                                        | Get channel members by ids                                                                                      |
| _ChannelsApi_                 | [**GetChannelMembersForUser**](docs/ChannelsApi.md#getchannelmembersforuser)                                                                          | **GET** /api/v4/users/{user_id}/teams/{team_id}/channels/members                          | Get channel memberships and roles for a user                                                                    |
| _ChannelsApi_                 | [**GetChannelMembersTimezones**](docs/ChannelsApi.md#getchannelmemberstimezones)                                                                      | **GET** /api/v4/channels/{channel_id}/timezones                                           | Get timezones in a channel                                                                                      |
| _ChannelsApi_                 | [**GetChannelModerations**](docs/ChannelsApi.md#getchannelmoderations)                                                                                | **GET** /api/v4/channels/{channel_id}/moderations                                         | Get information about channel's moderation.                                                                     |
| _ChannelsApi_                 | [**GetChannelStats**](docs/ChannelsApi.md#getchannelstats)                                                                                            | **GET** /api/v4/channels/{channel_id}/stats                                               | Get channel statistics                                                                                          |
| _ChannelsApi_                 | [**GetChannelUnread**](docs/ChannelsApi.md#getchannelunread)                                                                                          | **GET** /api/v4/users/{user_id}/channels/{channel_id}/unread                              | Get unread messages                                                                                             |
| _ChannelsApi_                 | [**GetChannelsForTeamForUser**](docs/ChannelsApi.md#getchannelsforteamforuser)                                                                        | **GET** /api/v4/users/{user_id}/teams/{team_id}/channels                                  | Get channels for user                                                                                           |
| _ChannelsApi_                 | [**GetChannelsForUser**](docs/ChannelsApi.md#getchannelsforuser)                                                                                      | **GET** /api/v4/users/{user_id}/channels                                                  | Get all channels from all teams                                                                                 |
| _ChannelsApi_                 | [**GetDeletedChannelsForTeam**](docs/ChannelsApi.md#getdeletedchannelsforteam)                                                                        | **GET** /api/v4/teams/{team_id}/channels/deleted                                          | Get deleted channels                                                                                            |
| _ChannelsApi_                 | [**GetGroupMessageMembersCommonTeams**](docs/ChannelsApi.md#getgroupmessagememberscommonteams)                                                        | **GET** /api/v4/channels/{channel_id}/common_teams                                        | Get common teams for members of a Group Message.                                                                |
| _ChannelsApi_                 | [**GetPinnedPosts**](docs/ChannelsApi.md#getpinnedposts)                                                                                              | **GET** /api/v4/channels/{channel_id}/pinned                                              | Get a channel's pinned posts                                                                                    |
| _ChannelsApi_                 | [**GetPrivateChannelsForTeam**](docs/ChannelsApi.md#getprivatechannelsforteam)                                                                        | **GET** /api/v4/teams/{team_id}/channels/private                                          | Get private channels                                                                                            |
| _ChannelsApi_                 | [**GetPublicChannelsByIdsForTeam**](docs/ChannelsApi.md#getpublicchannelsbyidsforteam)                                                                | **POST** /api/v4/teams/{team_id}/channels/ids                                             | Get a list of channels by ids                                                                                   |
| _ChannelsApi_                 | [**GetPublicChannelsForTeam**](docs/ChannelsApi.md#getpublicchannelsforteam)                                                                          | **GET** /api/v4/teams/{team_id}/channels                                                  | Get public channels                                                                                             |
| _ChannelsApi_                 | [**GetSidebarCategoriesForTeamForUser**](docs/ChannelsApi.md#getsidebarcategoriesforteamforuser)                                                      | **GET** /api/v4/users/{user_id}/teams/{team_id}/channels/categories                       | Get user's sidebar categories                                                                                   |
| _ChannelsApi_                 | [**GetSidebarCategoryForTeamForUser**](docs/ChannelsApi.md#getsidebarcategoryforteamforuser)                                                          | **GET** /api/v4/users/{user_id}/teams/{team_id}/channels/categories/{category_id}         | Get sidebar category                                                                                            |
| _ChannelsApi_                 | [**GetSidebarCategoryOrderForTeamForUser**](docs/ChannelsApi.md#getsidebarcategoryorderforteamforuser)                                                | **GET** /api/v4/users/{user_id}/teams/{team_id}/channels/categories/order                 | Get user's sidebar category order                                                                               |
| _ChannelsApi_                 | [**MoveChannel**](docs/ChannelsApi.md#movechannel)                                                                                                    | **POST** /api/v4/channels/{channel_id}/move                                               | Move a channel                                                                                                  |
| _ChannelsApi_                 | [**PatchChannel**](docs/ChannelsApi.md#patchchannel)                                                                                                  | **PUT** /api/v4/channels/{channel_id}/patch                                               | Patch a channel                                                                                                 |
| _ChannelsApi_                 | [**PatchChannelModerations**](docs/ChannelsApi.md#patchchannelmoderations)                                                                            | **PUT** /api/v4/channels/{channel_id}/moderations/patch                                   | Update a channel's moderation settings.                                                                         |
| _ChannelsApi_                 | [**RemoveSidebarCategoryForTeamForUser**](docs/ChannelsApi.md#removesidebarcategoryforteamforuser)                                                    | **DELETE** /api/v4/users/{user_id}/teams/{team_id}/channels/categories/{category_id}      | Delete sidebar category                                                                                         |
| _ChannelsApi_                 | [**RemoveUserFromChannel**](docs/ChannelsApi.md#removeuserfromchannel)                                                                                | **DELETE** /api/v4/channels/{channel_id}/members/{user_id}                                | Remove user from channel                                                                                        |
| _ChannelsApi_                 | [**RestoreChannel**](docs/ChannelsApi.md#restorechannel)                                                                                              | **POST** /api/v4/channels/{channel_id}/restore                                            | Restore a channel                                                                                               |
| _ChannelsApi_                 | [**SearchAllChannels**](docs/ChannelsApi.md#searchallchannels)                                                                                        | **POST** /api/v4/channels/search                                                          | Search all private and open type channels across all teams                                                      |
| _ChannelsApi_                 | [**SearchChannels**](docs/ChannelsApi.md#searchchannels)                                                                                              | **POST** /api/v4/teams/{team_id}/channels/search                                          | Search channels                                                                                                 |
| _ChannelsApi_                 | [**SearchGroupChannels**](docs/ChannelsApi.md#searchgroupchannels)                                                                                    | **POST** /api/v4/channels/group/search                                                    | Search Group Channels                                                                                           |
| _ChannelsApi_                 | [**UpdateChannel**](docs/ChannelsApi.md#updatechannel)                                                                                                | **PUT** /api/v4/channels/{channel_id}                                                     | Update a channel                                                                                                |
| _ChannelsApi_                 | [**UpdateChannelMemberSchemeRoles**](docs/ChannelsApi.md#updatechannelmemberschemeroles)                                                              | **PUT** /api/v4/channels/{channel_id}/members/{user_id}/schemeRoles                       | Update the scheme-derived roles of a channel member.                                                            |
| _ChannelsApi_                 | [**UpdateChannelNotifyProps**](docs/ChannelsApi.md#updatechannelnotifyprops)                                                                          | **PUT** /api/v4/channels/{channel_id}/members/{user_id}/notify_props                      | Update channel notifications                                                                                    |
| _ChannelsApi_                 | [**UpdateChannelPrivacy**](docs/ChannelsApi.md#updatechannelprivacy)                                                                                  | **PUT** /api/v4/channels/{channel_id}/privacy                                             | Update channel's privacy                                                                                        |
| _ChannelsApi_                 | [**UpdateChannelRoles**](docs/ChannelsApi.md#updatechannelroles)                                                                                      | **PUT** /api/v4/channels/{channel_id}/members/{user_id}/roles                             | Update channel roles                                                                                            |
| _ChannelsApi_                 | [**UpdateChannelScheme**](docs/ChannelsApi.md#updatechannelscheme)                                                                                    | **PUT** /api/v4/channels/{channel_id}/scheme                                              | Set a channel's scheme                                                                                          |
| _ChannelsApi_                 | [**UpdateSidebarCategoriesForTeamForUser**](docs/ChannelsApi.md#updatesidebarcategoriesforteamforuser)                                                | **PUT** /api/v4/users/{user_id}/teams/{team_id}/channels/categories                       | Update user's sidebar categories                                                                                |
| _ChannelsApi_                 | [**UpdateSidebarCategoryForTeamForUser**](docs/ChannelsApi.md#updatesidebarcategoryforteamforuser)                                                    | **PUT** /api/v4/users/{user_id}/teams/{team_id}/channels/categories/{category_id}         | Update sidebar category                                                                                         |
| _ChannelsApi_                 | [**UpdateSidebarCategoryOrderForTeamForUser**](docs/ChannelsApi.md#updatesidebarcategoryorderforteamforuser)                                          | **PUT** /api/v4/users/{user_id}/teams/{team_id}/channels/categories/order                 | Update user's sidebar category order                                                                            |
| _ChannelsApi_                 | [**ViewChannel**](docs/ChannelsApi.md#viewchannel)                                                                                                    | **POST** /api/v4/channels/members/{user_id}/view                                          | View channel                                                                                                    |
| _CloudApi_                    | [**ConfirmCustomerPayment**](docs/CloudApi.md#confirmcustomerpayment)                                                                                 | **POST** /api/v4/cloud/payment/confirm                                                    | Completes the payment setup intent                                                                              |
| _CloudApi_                    | [**CreateCustomerPayment**](docs/CloudApi.md#createcustomerpayment)                                                                                   | **POST** /api/v4/cloud/payment                                                            | Create a customer setup payment intent                                                                          |
| _CloudApi_                    | [**GetCloudCustomer**](docs/CloudApi.md#getcloudcustomer)                                                                                             | **GET** /api/v4/cloud/customer                                                            | Get cloud customer                                                                                              |
| _CloudApi_                    | [**GetCloudLimits**](docs/CloudApi.md#getcloudlimits)                                                                                                 | **GET** /api/v4/cloud/limits                                                              | Get cloud workspace limits                                                                                      |
| _CloudApi_                    | [**GetCloudProducts**](docs/CloudApi.md#getcloudproducts)                                                                                             | **GET** /api/v4/cloud/products                                                            | Get cloud products                                                                                              |
| _CloudApi_                    | [**GetEndpointForInstallationInformation**](docs/CloudApi.md#getendpointforinstallationinformation)                                                   | **GET** /api/v4/cloud/installation                                                        | GET endpoint for Installation information                                                                       |
| _CloudApi_                    | [**GetInvoiceForSubscriptionAsPdf**](docs/CloudApi.md#getinvoiceforsubscriptionaspdf)                                                                 | **GET** /api/v4/cloud/subscription/invoices/{invoice_id}/pdf                              | Get cloud invoice PDF                                                                                           |
| _CloudApi_                    | [**GetInvoicesForSubscription**](docs/CloudApi.md#getinvoicesforsubscription)                                                                         | **GET** /api/v4/cloud/subscription/invoices                                               | Get cloud subscription invoices                                                                                 |
| _CloudApi_                    | [**GetPreviewModalData**](docs/CloudApi.md#getpreviewmodaldata)                                                                                       | **GET** /api/v4/cloud/preview/modal_data                                                  | Get cloud preview modal data                                                                                    |
| _CloudApi_                    | [**GetSubscription**](docs/CloudApi.md#getsubscription)                                                                                               | **GET** /api/v4/cloud/subscription                                                        | Get cloud subscription                                                                                          |
| _CloudApi_                    | [**PostEndpointForCwsWebhooks**](docs/CloudApi.md#postendpointforcwswebhooks)                                                                         | **POST** /api/v4/cloud/webhook                                                            | POST endpoint for CWS Webhooks                                                                                  |
| _CloudApi_                    | [**UpdateCloudCustomer**](docs/CloudApi.md#updatecloudcustomer)                                                                                       | **PUT** /api/v4/cloud/customer                                                            | Update cloud customer                                                                                           |
| _CloudApi_                    | [**UpdateCloudCustomerAddress**](docs/CloudApi.md#updatecloudcustomeraddress)                                                                         | **PUT** /api/v4/cloud/customer/address                                                    | Update cloud customer address                                                                                   |
| _ClusterApi_                  | [**GetClusterStatus**](docs/ClusterApi.md#getclusterstatus)                                                                                           | **GET** /api/v4/cluster/status                                                            | Get cluster status                                                                                              |
| _CommandsApi_                 | [**CreateCommand**](docs/CommandsApi.md#createcommand)                                                                                                | **POST** /api/v4/commands                                                                 | Create a command                                                                                                |
| _CommandsApi_                 | [**DeleteCommand**](docs/CommandsApi.md#deletecommand)                                                                                                | **DELETE** /api/v4/commands/{command_id}                                                  | Delete a command                                                                                                |
| _CommandsApi_                 | [**ExecuteCommand**](docs/CommandsApi.md#executecommand)                                                                                              | **POST** /api/v4/commands/execute                                                         | Execute a command                                                                                               |
| _CommandsApi_                 | [**GetCommandById**](docs/CommandsApi.md#getcommandbyid)                                                                                              | **GET** /api/v4/commands/{command_id}                                                     | Get a command                                                                                                   |
| _CommandsApi_                 | [**ListAutocompleteCommands**](docs/CommandsApi.md#listautocompletecommands)                                                                          | **GET** /api/v4/teams/{team_id}/commands/autocomplete                                     | List autocomplete commands                                                                                      |
| _CommandsApi_                 | [**ListCommandAutocompleteSuggestions**](docs/CommandsApi.md#listcommandautocompletesuggestions)                                                      | **GET** /api/v4/teams/{team_id}/commands/autocomplete_suggestions                         | List commands' autocomplete data                                                                                |
| _CommandsApi_                 | [**ListCommands**](docs/CommandsApi.md#listcommands)                                                                                                  | **GET** /api/v4/commands                                                                  | List commands for a team                                                                                        |
| _CommandsApi_                 | [**MoveCommand**](docs/CommandsApi.md#movecommand)                                                                                                    | **PUT** /api/v4/commands/{command_id}/move                                                | Move a command                                                                                                  |
| _CommandsApi_                 | [**RegenCommandToken**](docs/CommandsApi.md#regencommandtoken)                                                                                        | **PUT** /api/v4/commands/{command_id}/regen_token                                         | Generate a new token                                                                                            |
| _CommandsApi_                 | [**UpdateCommand**](docs/CommandsApi.md#updatecommand)                                                                                                | **PUT** /api/v4/commands/{command_id}                                                     | Update a command                                                                                                |
| _ComplianceApi_               | [**CreateComplianceReport**](docs/ComplianceApi.md#createcompliancereport)                                                                            | **POST** /api/v4/compliance/reports                                                       | Create report                                                                                                   |
| _ComplianceApi_               | [**DownloadComplianceReport**](docs/ComplianceApi.md#downloadcompliancereport)                                                                        | **GET** /api/v4/compliance/reports/{report_id}/download                                   | Download a report                                                                                               |
| _ComplianceApi_               | [**GetComplianceReport**](docs/ComplianceApi.md#getcompliancereport)                                                                                  | **GET** /api/v4/compliance/reports/{report_id}                                            | Get a report                                                                                                    |
| _ComplianceApi_               | [**GetComplianceReports**](docs/ComplianceApi.md#getcompliancereports)                                                                                | **GET** /api/v4/compliance/reports                                                        | Get reports                                                                                                     |
| _ConditionsApi_               | [**CreatePlaybookCondition**](docs/ConditionsApi.md#createplaybookcondition)                                                                          | **POST** /plugins/playbooks/api/v0/playbooks/{id}/conditions                              | Create a playbook condition                                                                                     |
| _ConditionsApi_               | [**DeletePlaybookCondition**](docs/ConditionsApi.md#deleteplaybookcondition)                                                                          | **DELETE** /plugins/playbooks/api/v0/playbooks/{id}/conditions/{conditionID}              | Delete a playbook condition                                                                                     |
| _ConditionsApi_               | [**GetPlaybookConditions**](docs/ConditionsApi.md#getplaybookconditions)                                                                              | **GET** /plugins/playbooks/api/v0/playbooks/{id}/conditions                               | List playbook conditions                                                                                        |
| _ConditionsApi_               | [**GetRunConditions**](docs/ConditionsApi.md#getrunconditions)                                                                                        | **GET** /plugins/playbooks/api/v0/runs/{id}/conditions                                    | List run conditions                                                                                             |
| _ConditionsApi_               | [**UpdatePlaybookCondition**](docs/ConditionsApi.md#updateplaybookcondition)                                                                          | **PUT** /plugins/playbooks/api/v0/playbooks/{id}/conditions/{conditionID}                 | Update a playbook condition                                                                                     |
| _ContentFlaggingApi_          | [**ApiV4ContentFlaggingConfigGet**](docs/ContentFlaggingApi.md#apiv4contentflaggingconfigget)                                                         | **GET** /api/v4/content_flagging/config                                                   | Get the system content flagging configuration                                                                   |
| _ContentFlaggingApi_          | [**ApiV4ContentFlaggingConfigPut**](docs/ContentFlaggingApi.md#apiv4contentflaggingconfigput)                                                         | **PUT** /api/v4/content_flagging/config                                                   | Update the system content flagging configuration                                                                |
| _ContentFlaggingApi_          | [**ApiV4ContentFlaggingFieldsGet**](docs/ContentFlaggingApi.md#apiv4contentflaggingfieldsget)                                                         | **GET** /api/v4/content_flagging/fields                                                   | Get content flagging property fields                                                                            |
| _ContentFlaggingApi_          | [**ApiV4ContentFlaggingFlagConfigGet**](docs/ContentFlaggingApi.md#apiv4contentflaggingflagconfigget)                                                 | **GET** /api/v4/content_flagging/flag/config                                              | Get content flagging configuration                                                                              |
| _ContentFlaggingApi_          | [**ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPost**](docs/ContentFlaggingApi.md#apiv4contentflaggingpostpostidassigncontentrevieweridpost) | **POST** /api/v4/content_flagging/post/{post_id}/assign/{content_reviewer_id}             | Assign a content reviewer to a flagged post                                                                     |
| _ContentFlaggingApi_          | [**ApiV4ContentFlaggingPostPostIdFieldValuesGet**](docs/ContentFlaggingApi.md#apiv4contentflaggingpostpostidfieldvaluesget)                           | **GET** /api/v4/content_flagging/post/{post_id}/field_values                              | Get content flagging property field values for a post                                                           |
| _ContentFlaggingApi_          | [**ApiV4ContentFlaggingPostPostIdFlagPost**](docs/ContentFlaggingApi.md#apiv4contentflaggingpostpostidflagpost)                                       | **POST** /api/v4/content_flagging/post/{post_id}/flag                                     | Flag a post                                                                                                     |
| _ContentFlaggingApi_          | [**ApiV4ContentFlaggingPostPostIdGet**](docs/ContentFlaggingApi.md#apiv4contentflaggingpostpostidget)                                                 | **GET** /api/v4/content_flagging/post/{post_id}                                           | Get a flagged post with all its content.                                                                        |
| _ContentFlaggingApi_          | [**ApiV4ContentFlaggingPostPostIdKeepPut**](docs/ContentFlaggingApi.md#apiv4contentflaggingpostpostidkeepput)                                         | **PUT** /api/v4/content_flagging/post/{post_id}/keep                                      | Keep a flagged post                                                                                             |
| _ContentFlaggingApi_          | [**ApiV4ContentFlaggingPostPostIdRemovePut**](docs/ContentFlaggingApi.md#apiv4contentflaggingpostpostidremoveput)                                     | **PUT** /api/v4/content_flagging/post/{post_id}/remove                                    | Remove a flagged post                                                                                           |
| _ContentFlaggingApi_          | [**ApiV4ContentFlaggingTeamTeamIdReviewersSearchGet**](docs/ContentFlaggingApi.md#apiv4contentflaggingteamteamidreviewerssearchget)                   | **GET** /api/v4/content_flagging/team/{team_id}/reviewers/search                          | Search content reviewers in a team                                                                              |
| _ContentFlaggingApi_          | [**ApiV4ContentFlaggingTeamTeamIdStatusGet**](docs/ContentFlaggingApi.md#apiv4contentflaggingteamteamidstatusget)                                     | **GET** /api/v4/content_flagging/team/{team_id}/status                                    | Get content flagging status for a team                                                                          |
| _CustomProfileAttributesApi_  | [**CreateCPAField**](docs/CustomProfileAttributesApi.md#createcpafield)                                                                               | **POST** /api/v4/custom_profile_attributes/fields                                         | Create a Custom Profile Attribute field                                                                         |
| _CustomProfileAttributesApi_  | [**DeleteCPAField**](docs/CustomProfileAttributesApi.md#deletecpafield)                                                                               | **DELETE** /api/v4/custom_profile_attributes/fields/{field_id}                            | Delete a Custom Profile Attribute field                                                                         |
| _CustomProfileAttributesApi_  | [**GetCPAGroup**](docs/CustomProfileAttributesApi.md#getcpagroup)                                                                                     | **GET** /api/v4/custom_profile_attributes/group                                           | Get Custom Profile Attribute property group data                                                                |
| _CustomProfileAttributesApi_  | [**ListAllCPAFields**](docs/CustomProfileAttributesApi.md#listallcpafields)                                                                           | **GET** /api/v4/custom_profile_attributes/fields                                          | List all the Custom Profile Attributes fields                                                                   |
| _CustomProfileAttributesApi_  | [**ListCPAValues**](docs/CustomProfileAttributesApi.md#listcpavalues)                                                                                 | **GET** /api/v4/users/{user_id}/custom_profile_attributes                                 | List Custom Profile Attribute values                                                                            |
| _CustomProfileAttributesApi_  | [**PatchCPAField**](docs/CustomProfileAttributesApi.md#patchcpafield)                                                                                 | **PATCH** /api/v4/custom_profile_attributes/fields/{field_id}                             | Patch a Custom Profile Attribute field                                                                          |
| _CustomProfileAttributesApi_  | [**PatchCPAValues**](docs/CustomProfileAttributesApi.md#patchcpavalues)                                                                               | **PATCH** /api/v4/custom_profile_attributes/values                                        | Patch Custom Profile Attribute values                                                                           |
| _CustomProfileAttributesApi_  | [**PatchCPAValuesForUser**](docs/CustomProfileAttributesApi.md#patchcpavaluesforuser)                                                                 | **PATCH** /api/v4/users/{user_id}/custom_profile_attributes                               | Update custom profile attribute values for a user                                                               |
| _DataRetentionApi_            | [**AddChannelsToRetentionPolicy**](docs/DataRetentionApi.md#addchannelstoretentionpolicy)                                                             | **POST** /api/v4/data_retention/policies/{policy_id}/channels                             | Add channels to a granular data retention policy                                                                |
| _DataRetentionApi_            | [**AddTeamsToRetentionPolicy**](docs/DataRetentionApi.md#addteamstoretentionpolicy)                                                                   | **POST** /api/v4/data_retention/policies/{policy_id}/teams                                | Add teams to a granular data retention policy                                                                   |
| _DataRetentionApi_            | [**CreateDataRetentionPolicy**](docs/DataRetentionApi.md#createdataretentionpolicy)                                                                   | **POST** /api/v4/data_retention/policies                                                  | Create a new granular data retention policy                                                                     |
| _DataRetentionApi_            | [**DeleteDataRetentionPolicy**](docs/DataRetentionApi.md#deletedataretentionpolicy)                                                                   | **DELETE** /api/v4/data_retention/policies/{policy_id}                                    | Delete a granular data retention policy                                                                         |
| _DataRetentionApi_            | [**GetChannelPoliciesForUser**](docs/DataRetentionApi.md#getchannelpoliciesforuser)                                                                   | **GET** /api/v4/users/{user_id}/data_retention/channel_policies                           | Get the policies which are applied to a user's channels                                                         |
| _DataRetentionApi_            | [**GetChannelsForRetentionPolicy**](docs/DataRetentionApi.md#getchannelsforretentionpolicy)                                                           | **GET** /api/v4/data_retention/policies/{policy_id}/channels                              | Get the channels for a granular data retention policy                                                           |
| _DataRetentionApi_            | [**GetDataRetentionPolicies**](docs/DataRetentionApi.md#getdataretentionpolicies)                                                                     | **GET** /api/v4/data_retention/policies                                                   | Get the granular data retention policies                                                                        |
| _DataRetentionApi_            | [**GetDataRetentionPoliciesCount**](docs/DataRetentionApi.md#getdataretentionpoliciescount)                                                           | **GET** /api/v4/data_retention/policies_count                                             | Get the number of granular data retention policies                                                              |
| _DataRetentionApi_            | [**GetDataRetentionPolicy**](docs/DataRetentionApi.md#getdataretentionpolicy)                                                                         | **GET** /api/v4/data_retention/policy                                                     | Get the global data retention policy                                                                            |
| _DataRetentionApi_            | [**GetDataRetentionPolicyByID**](docs/DataRetentionApi.md#getdataretentionpolicybyid)                                                                 | **GET** /api/v4/data_retention/policies/{policy_id}                                       | Get a granular data retention policy                                                                            |
| _DataRetentionApi_            | [**GetTeamPoliciesForUser**](docs/DataRetentionApi.md#getteampoliciesforuser)                                                                         | **GET** /api/v4/users/{user_id}/data_retention/team_policies                              | Get the policies which are applied to a user's teams                                                            |
| _DataRetentionApi_            | [**GetTeamsForRetentionPolicy**](docs/DataRetentionApi.md#getteamsforretentionpolicy)                                                                 | **GET** /api/v4/data_retention/policies/{policy_id}/teams                                 | Get the teams for a granular data retention policy                                                              |
| _DataRetentionApi_            | [**PatchDataRetentionPolicy**](docs/DataRetentionApi.md#patchdataretentionpolicy)                                                                     | **PATCH** /api/v4/data_retention/policies/{policy_id}                                     | Patch a granular data retention policy                                                                          |
| _DataRetentionApi_            | [**RemoveChannelsFromRetentionPolicy**](docs/DataRetentionApi.md#removechannelsfromretentionpolicy)                                                   | **DELETE** /api/v4/data_retention/policies/{policy_id}/channels                           | Delete channels from a granular data retention policy                                                           |
| _DataRetentionApi_            | [**RemoveTeamsFromRetentionPolicy**](docs/DataRetentionApi.md#removeteamsfromretentionpolicy)                                                         | **DELETE** /api/v4/data_retention/policies/{policy_id}/teams                              | Delete teams from a granular data retention policy                                                              |
| _DataRetentionApi_            | [**SearchChannelsForRetentionPolicy**](docs/DataRetentionApi.md#searchchannelsforretentionpolicy)                                                     | **POST** /api/v4/data_retention/policies/{policy_id}/channels/search                      | Search for the channels in a granular data retention policy                                                     |
| _DataRetentionApi_            | [**SearchTeamsForRetentionPolicy**](docs/DataRetentionApi.md#searchteamsforretentionpolicy)                                                           | **POST** /api/v4/data_retention/policies/{policy_id}/teams/search                         | Search for the teams in a granular data retention policy                                                        |
| _ElasticsearchApi_            | [**PurgeElasticsearchIndexes**](docs/ElasticsearchApi.md#purgeelasticsearchindexes)                                                                   | **POST** /api/v4/elasticsearch/purge_indexes                                              | Purge all Elasticsearch indexes                                                                                 |
| _ElasticsearchApi_            | [**TestElasticsearch**](docs/ElasticsearchApi.md#testelasticsearch)                                                                                   | **POST** /api/v4/elasticsearch/test                                                       | Test Elasticsearch configuration                                                                                |
| _EmojiApi_                    | [**AutocompleteEmoji**](docs/EmojiApi.md#autocompleteemoji)                                                                                           | **GET** /api/v4/emoji/autocomplete                                                        | Autocomplete custom emoji                                                                                       |
| _EmojiApi_                    | [**CreateEmoji**](docs/EmojiApi.md#createemoji)                                                                                                       | **POST** /api/v4/emoji                                                                    | Create a custom emoji                                                                                           |
| _EmojiApi_                    | [**DeleteEmoji**](docs/EmojiApi.md#deleteemoji)                                                                                                       | **DELETE** /api/v4/emoji/{emoji_id}                                                       | Delete a custom emoji                                                                                           |
| _EmojiApi_                    | [**GetEmoji**](docs/EmojiApi.md#getemoji)                                                                                                             | **GET** /api/v4/emoji/{emoji_id}                                                          | Get a custom emoji                                                                                              |
| _EmojiApi_                    | [**GetEmojiByName**](docs/EmojiApi.md#getemojibyname)                                                                                                 | **GET** /api/v4/emoji/name/{emoji_name}                                                   | Get a custom emoji by name                                                                                      |
| _EmojiApi_                    | [**GetEmojiImage**](docs/EmojiApi.md#getemojiimage)                                                                                                   | **GET** /api/v4/emoji/{emoji_id}/image                                                    | Get custom emoji image                                                                                          |
| _EmojiApi_                    | [**GetEmojiList**](docs/EmojiApi.md#getemojilist)                                                                                                     | **GET** /api/v4/emoji                                                                     | Get a list of custom emoji                                                                                      |
| _EmojiApi_                    | [**GetEmojisByNames**](docs/EmojiApi.md#getemojisbynames)                                                                                             | **POST** /api/v4/emoji/names                                                              | Get custom emojis by name                                                                                       |
| _EmojiApi_                    | [**SearchEmoji**](docs/EmojiApi.md#searchemoji)                                                                                                       | **POST** /api/v4/emoji/search                                                             | Search custom emoji                                                                                             |
| _ExportsApi_                  | [**DeleteExport**](docs/ExportsApi.md#deleteexport)                                                                                                   | **DELETE** /api/v4/exports/{export_name}                                                  | Delete an export file                                                                                           |
| _ExportsApi_                  | [**DownloadExport**](docs/ExportsApi.md#downloadexport)                                                                                               | **GET** /api/v4/exports/{export_name}                                                     | Download an export file                                                                                         |
| _ExportsApi_                  | [**ListExports**](docs/ExportsApi.md#listexports)                                                                                                     | **GET** /api/v4/exports                                                                   | List export files                                                                                               |
| _FilesApi_                    | [**GetFile**](docs/FilesApi.md#getfile)                                                                                                               | **GET** /api/v4/files/{file_id}                                                           | Get a file                                                                                                      |
| _FilesApi_                    | [**GetFileInfo**](docs/FilesApi.md#getfileinfo)                                                                                                       | **GET** /api/v4/files/{file_id}/info                                                      | Get metadata for a file                                                                                         |
| _FilesApi_                    | [**GetFileLink**](docs/FilesApi.md#getfilelink)                                                                                                       | **GET** /api/v4/files/{file_id}/link                                                      | Get a public file link                                                                                          |
| _FilesApi_                    | [**GetFilePreview**](docs/FilesApi.md#getfilepreview)                                                                                                 | **GET** /api/v4/files/{file_id}/preview                                                   | Get a file's preview                                                                                            |
| _FilesApi_                    | [**GetFilePublic**](docs/FilesApi.md#getfilepublic)                                                                                                   | **GET** /files/{file_id}/public                                                           | Get a public file                                                                                               |
| _FilesApi_                    | [**GetFileThumbnail**](docs/FilesApi.md#getfilethumbnail)                                                                                             | **GET** /api/v4/files/{file_id}/thumbnail                                                 | Get a file's thumbnail                                                                                          |
| _FilesApi_                    | [**SearchFiles**](docs/FilesApi.md#searchfiles)                                                                                                       | **POST** /api/v4/teams/{team_id}/files/search                                             | Search files in a team                                                                                          |
| _FilesApi_                    | [**SearchFiles_0**](docs/FilesApi.md#searchfiles_0)                                                                                                   | **POST** /api/v4/files/search                                                             | Search files across the teams of the current user                                                               |
| _FilesApi_                    | [**UploadFile**](docs/FilesApi.md#uploadfile)                                                                                                         | **POST** /api/v4/files                                                                    | Upload a file                                                                                                   |
| _FilteringApi_                | [**ApplyIPFilters**](docs/FilteringApi.md#applyipfilters)                                                                                             | **POST** /api/v4/ip_filtering                                                             | Get all IP filters                                                                                              |
| _FilteringApi_                | [**GetIPFilters**](docs/FilteringApi.md#getipfilters)                                                                                                 | **GET** /api/v4/ip_filtering                                                              | Get all IP filters                                                                                              |
| _FilteringApi_                | [**MyIP**](docs/FilteringApi.md#myip)                                                                                                                 | **GET** /api/v4/ip_filtering/my_ip                                                        | Get all IP filters                                                                                              |
| _GroupMessageApi_             | [**GetGroupMessageMembersCommonTeams**](docs/GroupMessageApi.md#getgroupmessagememberscommonteams)                                                    | **GET** /api/v4/channels/{channel_id}/common_teams                                        | Get common teams for members of a Group Message.                                                                |
| _GroupsApi_                   | [**AddGroupMembers**](docs/GroupsApi.md#addgroupmembers)                                                                                              | **POST** /api/v4/groups/{group_id}/members                                                | Adds members to a custom group                                                                                  |
| _GroupsApi_                   | [**CreateGroup**](docs/GroupsApi.md#creategroup)                                                                                                      | **POST** /api/v4/groups                                                                   | Create a custom group                                                                                           |
| _GroupsApi_                   | [**DeleteGroup**](docs/GroupsApi.md#deletegroup)                                                                                                      | **DELETE** /api/v4/groups/{group_id}                                                      | Deletes a custom group                                                                                          |
| _GroupsApi_                   | [**DeleteGroupMembers**](docs/GroupsApi.md#deletegroupmembers)                                                                                        | **DELETE** /api/v4/groups/{group_id}/members                                              | Removes members from a custom group                                                                             |
| _GroupsApi_                   | [**GetGroup**](docs/GroupsApi.md#getgroup)                                                                                                            | **GET** /api/v4/groups/{group_id}                                                         | Get a group                                                                                                     |
| _GroupsApi_                   | [**GetGroupStats**](docs/GroupsApi.md#getgroupstats)                                                                                                  | **GET** /api/v4/groups/{group_id}/stats                                                   | Get group stats                                                                                                 |
| _GroupsApi_                   | [**GetGroupSyncableForChannelId**](docs/GroupsApi.md#getgroupsyncableforchannelid)                                                                    | **GET** /api/v4/groups/{group_id}/channels/{channel_id}                                   | Get GroupSyncable from channel ID                                                                               |
| _GroupsApi_                   | [**GetGroupSyncableForTeamId**](docs/GroupsApi.md#getgroupsyncableforteamid)                                                                          | **GET** /api/v4/groups/{group_id}/teams/{team_id}                                         | Get GroupSyncable from Team ID                                                                                  |
| _GroupsApi_                   | [**GetGroupSyncablesChannels**](docs/GroupsApi.md#getgroupsyncableschannels)                                                                          | **GET** /api/v4/groups/{group_id}/channels                                                | Get group channels                                                                                              |
| _GroupsApi_                   | [**GetGroupSyncablesTeams**](docs/GroupsApi.md#getgroupsyncablesteams)                                                                                | **GET** /api/v4/groups/{group_id}/teams                                                   | Get group teams                                                                                                 |
| _GroupsApi_                   | [**GetGroupUsers**](docs/GroupsApi.md#getgroupusers)                                                                                                  | **GET** /api/v4/groups/{group_id}/members                                                 | Get group users                                                                                                 |
| _GroupsApi_                   | [**GetGroups**](docs/GroupsApi.md#getgroups)                                                                                                          | **GET** /api/v4/groups                                                                    | Get groups                                                                                                      |
| _GroupsApi_                   | [**GetGroupsAssociatedToChannelsByTeam**](docs/GroupsApi.md#getgroupsassociatedtochannelsbyteam)                                                      | **GET** /api/v4/teams/{team_id}/groups_by_channels                                        | Get team groups by channels                                                                                     |
| _GroupsApi_                   | [**GetGroupsByChannel**](docs/GroupsApi.md#getgroupsbychannel)                                                                                        | **GET** /api/v4/channels/{channel_id}/groups                                              | Get channel groups                                                                                              |
| _GroupsApi_                   | [**GetGroupsByNames**](docs/GroupsApi.md#getgroupsbynames)                                                                                            | **POST** /api/v4/groups/names                                                             | Get groups by name                                                                                              |
| _GroupsApi_                   | [**GetGroupsByTeam**](docs/GroupsApi.md#getgroupsbyteam)                                                                                              | **GET** /api/v4/teams/{team_id}/groups                                                    | Get team groups                                                                                                 |
| _GroupsApi_                   | [**GetGroupsByUserId**](docs/GroupsApi.md#getgroupsbyuserid)                                                                                          | **GET** /api/v4/users/{user_id}/groups                                                    | Get groups for a userId                                                                                         |
| _GroupsApi_                   | [**LinkGroupSyncableForChannel**](docs/GroupsApi.md#linkgroupsyncableforchannel)                                                                      | **POST** /api/v4/groups/{group_id}/channels/{channel_id}/link                             | Link a channel to a group                                                                                       |
| _GroupsApi_                   | [**LinkGroupSyncableForTeam**](docs/GroupsApi.md#linkgroupsyncableforteam)                                                                            | **POST** /api/v4/groups/{group_id}/teams/{team_id}/link                                   | Link a team to a group                                                                                          |
| _GroupsApi_                   | [**PatchGroup**](docs/GroupsApi.md#patchgroup)                                                                                                        | **PUT** /api/v4/groups/{group_id}/patch                                                   | Patch a group                                                                                                   |
| _GroupsApi_                   | [**PatchGroupSyncableForChannel**](docs/GroupsApi.md#patchgroupsyncableforchannel)                                                                    | **PUT** /api/v4/groups/{group_id}/channels/{channel_id}/patch                             | Patch a GroupSyncable associated to Channel                                                                     |
| _GroupsApi_                   | [**PatchGroupSyncableForTeam**](docs/GroupsApi.md#patchgroupsyncableforteam)                                                                          | **PUT** /api/v4/groups/{group_id}/teams/{team_id}/patch                                   | Patch a GroupSyncable associated to Team                                                                        |
| _GroupsApi_                   | [**RestoreGroup**](docs/GroupsApi.md#restoregroup)                                                                                                    | **POST** /api/v4/groups/{group_id}/restore                                                | Restore a previously deleted group.                                                                             |
| _GroupsApi_                   | [**UnlinkGroupSyncableForChannel**](docs/GroupsApi.md#unlinkgroupsyncableforchannel)                                                                  | **DELETE** /api/v4/groups/{group_id}/channels/{channel_id}/link                           | Delete a link from a channel to a group                                                                         |
| _GroupsApi_                   | [**UnlinkGroupSyncableForTeam**](docs/GroupsApi.md#unlinkgroupsyncableforteam)                                                                        | **DELETE** /api/v4/groups/{group_id}/teams/{team_id}/link                                 | Delete a link from a team to a group                                                                            |
| _GroupsApi_                   | [**UnlinkLdapGroup**](docs/GroupsApi.md#unlinkldapgroup)                                                                                              | **DELETE** /api/v4/ldap/groups/{remote_id}/link                                           | Delete a link for LDAP group                                                                                    |
| _ImportsApi_                  | [**DeleteImport**](docs/ImportsApi.md#deleteimport)                                                                                                   | **DELETE** /api/v4/imports/{import_name}                                                  | Delete an import file                                                                                           |
| _ImportsApi_                  | [**ListImports**](docs/ImportsApi.md#listimports)                                                                                                     | **GET** /api/v4/imports                                                                   | List import files                                                                                               |
| _IntegrationActionsApi_       | [**LookupInteractiveDialog**](docs/IntegrationActionsApi.md#lookupinteractivedialog)                                                                  | **POST** /api/v4/actions/dialogs/lookup                                                   | Lookup dialog elements                                                                                          |
| _IntegrationActionsApi_       | [**OpenInteractiveDialog**](docs/IntegrationActionsApi.md#openinteractivedialog)                                                                      | **POST** /api/v4/actions/dialogs/open                                                     | Open a dialog                                                                                                   |
| _IntegrationActionsApi_       | [**SubmitInteractiveDialog**](docs/IntegrationActionsApi.md#submitinteractivedialog)                                                                  | **POST** /api/v4/actions/dialogs/submit                                                   | Submit a dialog                                                                                                 |
| _InternalApi_                 | [**CreatePlaybookRunFromDialog**](docs/InternalApi.md#createplaybookrunfromdialog)                                                                    | **POST** /plugins/playbooks/api/v0/runs/dialog                                            | Create a new playbook run from dialog                                                                           |
| _InternalApi_                 | [**EndPlaybookRunDialog**](docs/InternalApi.md#endplaybookrundialog)                                                                                  | **POST** /plugins/playbooks/api/v0/runs/{id}/end                                          | End a playbook run from dialog                                                                                  |
| _InternalApi_                 | [**GetChecklistAutocomplete**](docs/InternalApi.md#getchecklistautocomplete)                                                                          | **GET** /plugins/playbooks/api/v0/runs/checklist-autocomplete                             | Get autocomplete data for /playbook check                                                                       |
| _InternalApi_                 | [**NextStageDialog**](docs/InternalApi.md#nextstagedialog)                                                                                            | **POST** /plugins/playbooks/api/v0/runs/{id}/next-stage-dialog                            | Go to next stage from dialog                                                                                    |
| _IpApi_                       | [**ApplyIPFilters**](docs/IpApi.md#applyipfilters)                                                                                                    | **POST** /api/v4/ip_filtering                                                             | Get all IP filters                                                                                              |
| _IpApi_                       | [**GetIPFilters**](docs/IpApi.md#getipfilters)                                                                                                        | **GET** /api/v4/ip_filtering                                                              | Get all IP filters                                                                                              |
| _IpApi_                       | [**MyIP**](docs/IpApi.md#myip)                                                                                                                        | **GET** /api/v4/ip_filtering/my_ip                                                        | Get all IP filters                                                                                              |
| _JobsApi_                     | [**CancelJob**](docs/JobsApi.md#canceljob)                                                                                                            | **POST** /api/v4/jobs/{job_id}/cancel                                                     | Cancel a job.                                                                                                   |
| _JobsApi_                     | [**CreateJob**](docs/JobsApi.md#createjob)                                                                                                            | **POST** /api/v4/jobs                                                                     | Create a new job.                                                                                               |
| _JobsApi_                     | [**DownloadJob**](docs/JobsApi.md#downloadjob)                                                                                                        | **GET** /api/v4/jobs/{job_id}/download                                                    | Download the results of a job.                                                                                  |
| _JobsApi_                     | [**GetJob**](docs/JobsApi.md#getjob)                                                                                                                  | **GET** /api/v4/jobs/{job_id}                                                             | Get a job.                                                                                                      |
| _JobsApi_                     | [**GetJobs**](docs/JobsApi.md#getjobs)                                                                                                                | **GET** /api/v4/jobs                                                                      | Get the jobs.                                                                                                   |
| _JobsApi_                     | [**GetJobsByType**](docs/JobsApi.md#getjobsbytype)                                                                                                    | **GET** /api/v4/jobs/type/{type}                                                          | Get the jobs of the given type.                                                                                 |
| _JobsApi_                     | [**UpdateJobStatus**](docs/JobsApi.md#updatejobstatus)                                                                                                | **PATCH** /api/v4/jobs/{job_id}/status                                                    | Update the status of a job                                                                                      |
| _LDAPApi_                     | [**AddUserToGroupSyncables**](docs/LDAPApi.md#addusertogroupsyncables)                                                                                | **POST** /api/v4/ldap/users/{user_id}/group_sync_memberships                              | Create memberships for LDAP configured channels and teams for this user                                         |
| _LDAPApi_                     | [**DeleteLdapPrivateCertificate**](docs/LDAPApi.md#deleteldapprivatecertificate)                                                                      | **DELETE** /api/v4/ldap/certificate/private                                               | Remove private key                                                                                              |
| _LDAPApi_                     | [**DeleteLdapPublicCertificate**](docs/LDAPApi.md#deleteldappubliccertificate)                                                                        | **DELETE** /api/v4/ldap/certificate/public                                                | Remove public certificate                                                                                       |
| _LDAPApi_                     | [**MigrateAuthToLdap**](docs/LDAPApi.md#migrateauthtoldap)                                                                                            | **POST** /api/v4/users/migrate_auth/ldap                                                  | Migrate user accounts authentication type to LDAP.                                                              |
| _LDAPApi_                     | [**MigrateIdLdap**](docs/LDAPApi.md#migrateidldap)                                                                                                    | **POST** /api/v4/ldap/migrateid                                                           | Migrate Id LDAP                                                                                                 |
| _LDAPApi_                     | [**SyncLdap**](docs/LDAPApi.md#syncldap)                                                                                                              | **POST** /api/v4/ldap/sync                                                                | Sync with LDAP                                                                                                  |
| _LDAPApi_                     | [**TestLdap**](docs/LDAPApi.md#testldap)                                                                                                              | **POST** /api/v4/ldap/test                                                                | Test LDAP configuration                                                                                         |
| _LDAPApi_                     | [**TestLdapConnection**](docs/LDAPApi.md#testldapconnection)                                                                                          | **POST** /api/v4/ldap/test_connection                                                     | Test LDAP connection with specific settings                                                                     |
| _LDAPApi_                     | [**TestLdapDiagnostics**](docs/LDAPApi.md#testldapdiagnostics)                                                                                        | **POST** /api/v4/ldap/test_diagnostics                                                    | Test LDAP diagnostics with specific settings                                                                    |
| _LDAPApi_                     | [**UploadLdapPrivateCertificate**](docs/LDAPApi.md#uploadldapprivatecertificate)                                                                      | **POST** /api/v4/ldap/certificate/private                                                 | Upload private key                                                                                              |
| _LDAPApi_                     | [**UploadLdapPublicCertificate**](docs/LDAPApi.md#uploadldappubliccertificate)                                                                        | **POST** /api/v4/ldap/certificate/public                                                  | Upload public certificate                                                                                       |
| _LdapApi_                     | [**GetLdapGroups**](docs/LdapApi.md#getldapgroups)                                                                                                    | **GET** /api/v4/ldap/groups                                                               | Returns a list of LDAP groups                                                                                   |
| _LdapApi_                     | [**LinkLdapGroup**](docs/LdapApi.md#linkldapgroup)                                                                                                    | **POST** /api/v4/ldap/groups/{remote_id}/link                                             | Link a LDAP group                                                                                               |
| _LogsApi_                     | [**DownloadSystemLogs**](docs/LogsApi.md#downloadsystemlogs)                                                                                          | **GET** /api/v4/logs/download                                                             | Download system logs                                                                                            |
| _MetricsApi_                  | [**SubmitPerformanceReport**](docs/MetricsApi.md#submitperformancereport)                                                                             | **POST** /api/v4/client_perf                                                              | Report client performance metrics                                                                               |
| _MigrateApi_                  | [**MigrateAuthToLdap**](docs/MigrateApi.md#migrateauthtoldap)                                                                                         | **POST** /api/v4/users/migrate_auth/ldap                                                  | Migrate user accounts authentication type to LDAP.                                                              |
| _MigrateApi_                  | [**MigrateAuthToSaml**](docs/MigrateApi.md#migrateauthtosaml)                                                                                         | **POST** /api/v4/users/migrate_auth/saml                                                  | Migrate user accounts authentication type to SAML.                                                              |
| _OAuthApi_                    | [**CreateOAuthApp**](docs/OAuthApi.md#createoauthapp)                                                                                                 | **POST** /api/v4/oauth/apps                                                               | Register OAuth app                                                                                              |
| _OAuthApi_                    | [**DeleteOAuthApp**](docs/OAuthApi.md#deleteoauthapp)                                                                                                 | **DELETE** /api/v4/oauth/apps/{app_id}                                                    | Delete an OAuth app                                                                                             |
| _OAuthApi_                    | [**GetAuthorizationServerMetadata**](docs/OAuthApi.md#getauthorizationservermetadata)                                                                 | **GET** /.well-known/oauth-authorization-server                                           | Get OAuth 2.0 Authorization Server Metadata                                                                     |
| _OAuthApi_                    | [**GetAuthorizedOAuthAppsForUser**](docs/OAuthApi.md#getauthorizedoauthappsforuser)                                                                   | **GET** /api/v4/users/{user_id}/oauth/apps/authorized                                     | Get authorized OAuth apps                                                                                       |
| _OAuthApi_                    | [**GetOAuthApp**](docs/OAuthApi.md#getoauthapp)                                                                                                       | **GET** /api/v4/oauth/apps/{app_id}                                                       | Get an OAuth app                                                                                                |
| _OAuthApi_                    | [**GetOAuthAppInfo**](docs/OAuthApi.md#getoauthappinfo)                                                                                               | **GET** /api/v4/oauth/apps/{app_id}/info                                                  | Get info on an OAuth app                                                                                        |
| _OAuthApi_                    | [**GetOAuthApps**](docs/OAuthApi.md#getoauthapps)                                                                                                     | **GET** /api/v4/oauth/apps                                                                | Get OAuth apps                                                                                                  |
| _OAuthApi_                    | [**RegenerateOAuthAppSecret**](docs/OAuthApi.md#regenerateoauthappsecret)                                                                             | **POST** /api/v4/oauth/apps/{app_id}/regen_secret                                         | Regenerate OAuth app secret                                                                                     |
| _OAuthApi_                    | [**RegisterOAuthClient**](docs/OAuthApi.md#registeroauthclient)                                                                                       | **POST** /api/v4/oauth/apps/register                                                      | Register OAuth client using Dynamic Client Registration                                                         |
| _OAuthApi_                    | [**UpdateOAuthApp**](docs/OAuthApi.md#updateoauthapp)                                                                                                 | **PUT** /api/v4/oauth/apps/{app_id}                                                       | Update an OAuth app                                                                                             |
| _OauthApi_                    | [**CreateOutgoingOAuthConnection**](docs/OauthApi.md#createoutgoingoauthconnection)                                                                   | **POST** /api/v4/oauth/outgoing_connections                                               | Create a connection                                                                                             |
| _OauthApi_                    | [**DeleteOutgoingOAuthConnection**](docs/OauthApi.md#deleteoutgoingoauthconnection)                                                                   | **DELETE** /api/v4/oauth/outgoing_connections/{connection_id}                             | Delete a connection                                                                                             |
| _OauthApi_                    | [**GetOutgoingOAuthConnection**](docs/OauthApi.md#getoutgoingoauthconnection)                                                                         | **GET** /api/v4/oauth/outgoing_connections/{connection_id}                                | Get a connection                                                                                                |
| _OauthApi_                    | [**ListOutgoingOAuthConnections**](docs/OauthApi.md#listoutgoingoauthconnections)                                                                     | **GET** /api/v4/oauth/outgoing_connections                                                | List all connections                                                                                            |
| _OauthApi_                    | [**UpdateOutgoingOAuthConnection**](docs/OauthApi.md#updateoutgoingoauthconnection)                                                                   | **PUT** /api/v4/oauth/outgoing_connections/{connection_id}                                | Update a connection                                                                                             |
| _OauthApi_                    | [**ValidateOutgoingOAuthConnection**](docs/OauthApi.md#validateoutgoingoauthconnection)                                                               | **POST** /api/v4/oauth/outgoing_connections/validate                                      | Validate a connection configuration                                                                             |
| _OutgoingConnectionsApi_      | [**CreateOutgoingOAuthConnection**](docs/OutgoingConnectionsApi.md#createoutgoingoauthconnection)                                                     | **POST** /api/v4/oauth/outgoing_connections                                               | Create a connection                                                                                             |
| _OutgoingConnectionsApi_      | [**DeleteOutgoingOAuthConnection**](docs/OutgoingConnectionsApi.md#deleteoutgoingoauthconnection)                                                     | **DELETE** /api/v4/oauth/outgoing_connections/{connection_id}                             | Delete a connection                                                                                             |
| _OutgoingConnectionsApi_      | [**GetOutgoingOAuthConnection**](docs/OutgoingConnectionsApi.md#getoutgoingoauthconnection)                                                           | **GET** /api/v4/oauth/outgoing_connections/{connection_id}                                | Get a connection                                                                                                |
| _OutgoingConnectionsApi_      | [**ListOutgoingOAuthConnections**](docs/OutgoingConnectionsApi.md#listoutgoingoauthconnections)                                                       | **GET** /api/v4/oauth/outgoing_connections                                                | List all connections                                                                                            |
| _OutgoingConnectionsApi_      | [**UpdateOutgoingOAuthConnection**](docs/OutgoingConnectionsApi.md#updateoutgoingoauthconnection)                                                     | **PUT** /api/v4/oauth/outgoing_connections/{connection_id}                                | Update a connection                                                                                             |
| _OutgoingConnectionsApi_      | [**ValidateOutgoingOAuthConnection**](docs/OutgoingConnectionsApi.md#validateoutgoingoauthconnection)                                                 | **POST** /api/v4/oauth/outgoing_connections/validate                                      | Validate a connection configuration                                                                             |
| _OutgoingOauthConnectionsApi_ | [**CreateOutgoingOAuthConnection**](docs/OutgoingOauthConnectionsApi.md#createoutgoingoauthconnection)                                                | **POST** /api/v4/oauth/outgoing_connections                                               | Create a connection                                                                                             |
| _OutgoingOauthConnectionsApi_ | [**DeleteOutgoingOAuthConnection**](docs/OutgoingOauthConnectionsApi.md#deleteoutgoingoauthconnection)                                                | **DELETE** /api/v4/oauth/outgoing_connections/{connection_id}                             | Delete a connection                                                                                             |
| _OutgoingOauthConnectionsApi_ | [**GetOutgoingOAuthConnection**](docs/OutgoingOauthConnectionsApi.md#getoutgoingoauthconnection)                                                      | **GET** /api/v4/oauth/outgoing_connections/{connection_id}                                | Get a connection                                                                                                |
| _OutgoingOauthConnectionsApi_ | [**ListOutgoingOAuthConnections**](docs/OutgoingOauthConnectionsApi.md#listoutgoingoauthconnections)                                                  | **GET** /api/v4/oauth/outgoing_connections                                                | List all connections                                                                                            |
| _OutgoingOauthConnectionsApi_ | [**UpdateOutgoingOAuthConnection**](docs/OutgoingOauthConnectionsApi.md#updateoutgoingoauthconnection)                                                | **PUT** /api/v4/oauth/outgoing_connections/{connection_id}                                | Update a connection                                                                                             |
| _OutgoingOauthConnectionsApi_ | [**ValidateOutgoingOAuthConnection**](docs/OutgoingOauthConnectionsApi.md#validateoutgoingoauthconnection)                                            | **POST** /api/v4/oauth/outgoing_connections/validate                                      | Validate a connection configuration                                                                             |
| _PermissionsApi_              | [**GetAncillaryPermissionsPost**](docs/PermissionsApi.md#getancillarypermissionspost)                                                                 | **POST** /api/v4/permissions/ancillary                                                    | Return all system console subsection ancillary permissions                                                      |
| _PlaybookAutofollowsApi_      | [**GetAutoFollows**](docs/PlaybookAutofollowsApi.md#getautofollows)                                                                                   | **GET** /plugins/playbooks/api/v0/playbooks/{id}/autofollows                              | Get the list of followers' user IDs of a playbook                                                               |
| _PlaybookRunsApi_             | [**AddChecklistItem**](docs/PlaybookRunsApi.md#addchecklistitem)                                                                                      | **POST** /plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/add                   | Add an item to a playbook run's checklist                                                                       |
| _PlaybookRunsApi_             | [**ChangeOwner**](docs/PlaybookRunsApi.md#changeowner)                                                                                                | **POST** /plugins/playbooks/api/v0/runs/{id}/owner                                        | Update playbook run owner                                                                                       |
| _PlaybookRunsApi_             | [**CreatePlaybookRunFromPost**](docs/PlaybookRunsApi.md#createplaybookrunfrompost)                                                                    | **POST** /plugins/playbooks/api/v0/runs                                                   | Create a new playbook run                                                                                       |
| _PlaybookRunsApi_             | [**EndPlaybookRun**](docs/PlaybookRunsApi.md#endplaybookrun)                                                                                          | **PUT** /plugins/playbooks/api/v0/runs/{id}/end                                           | End a playbook run                                                                                              |
| _PlaybookRunsApi_             | [**Finish**](docs/PlaybookRunsApi.md#finish)                                                                                                          | **PUT** /plugins/playbooks/api/v0/runs/{id}/finish                                        | Finish a playbook                                                                                               |
| _PlaybookRunsApi_             | [**GetChannels**](docs/PlaybookRunsApi.md#getchannels)                                                                                                | **GET** /plugins/playbooks/api/v0/runs/channels                                           | Get playbook run channels                                                                                       |
| _PlaybookRunsApi_             | [**GetOwners**](docs/PlaybookRunsApi.md#getowners)                                                                                                    | **GET** /plugins/playbooks/api/v0/runs/owners                                             | Get all owners                                                                                                  |
| _PlaybookRunsApi_             | [**GetPlaybookRun**](docs/PlaybookRunsApi.md#getplaybookrun)                                                                                          | **GET** /plugins/playbooks/api/v0/runs/{id}                                               | Get a playbook run                                                                                              |
| _PlaybookRunsApi_             | [**GetPlaybookRunByChannelId**](docs/PlaybookRunsApi.md#getplaybookrunbychannelid)                                                                    | **GET** /plugins/playbooks/api/v0/runs/channel/{channel_id}                               | Find playbook run by channel ID                                                                                 |
| _PlaybookRunsApi_             | [**GetPlaybookRunMetadata**](docs/PlaybookRunsApi.md#getplaybookrunmetadata)                                                                          | **GET** /plugins/playbooks/api/v0/runs/{id}/metadata                                      | Get playbook run metadata                                                                                       |
| _PlaybookRunsApi_             | [**GetRunPropertyFields**](docs/PlaybookRunsApi.md#getrunpropertyfields)                                                                              | **GET** /plugins/playbooks/api/v0/runs/{id}/property_fields                               | Get property fields for a playbook run                                                                          |
| _PlaybookRunsApi_             | [**GetRunPropertyValues**](docs/PlaybookRunsApi.md#getrunpropertyvalues)                                                                              | **GET** /plugins/playbooks/api/v0/runs/{id}/property_values                               | Get property values for a playbook run                                                                          |
| _PlaybookRunsApi_             | [**ItemDelete**](docs/PlaybookRunsApi.md#itemdelete)                                                                                                  | **DELETE** /plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}         | Delete an item of a playbook run's checklist                                                                    |
| _PlaybookRunsApi_             | [**ItemRename**](docs/PlaybookRunsApi.md#itemrename)                                                                                                  | **PUT** /plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}            | Update an item of a playbook run's checklist                                                                    |
| _PlaybookRunsApi_             | [**ItemRun**](docs/PlaybookRunsApi.md#itemrun)                                                                                                        | **PUT** /plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}/run        | Run an item's slash command                                                                                     |
| _PlaybookRunsApi_             | [**ItemSetAssignee**](docs/PlaybookRunsApi.md#itemsetassignee)                                                                                        | **PUT** /plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}/assignee   | Update the assignee of an item                                                                                  |
| _PlaybookRunsApi_             | [**ItemSetState**](docs/PlaybookRunsApi.md#itemsetstate)                                                                                              | **PUT** /plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}/state      | Update the state of an item                                                                                     |
| _PlaybookRunsApi_             | [**ListPlaybookRuns**](docs/PlaybookRunsApi.md#listplaybookruns)                                                                                      | **GET** /plugins/playbooks/api/v0/runs                                                    | List all playbook runs                                                                                          |
| _PlaybookRunsApi_             | [**ReoderChecklistItem**](docs/PlaybookRunsApi.md#reoderchecklistitem)                                                                                | **PUT** /plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/reorder                | Reorder an item in a playbook run's checklist                                                                   |
| _PlaybookRunsApi_             | [**RestartPlaybookRun**](docs/PlaybookRunsApi.md#restartplaybookrun)                                                                                  | **PUT** /plugins/playbooks/api/v0/runs/{id}/restart                                       | Restart a playbook run                                                                                          |
| _PlaybookRunsApi_             | [**SetRunPropertyValue**](docs/PlaybookRunsApi.md#setrunpropertyvalue)                                                                                | **PUT** /plugins/playbooks/api/v0/runs/{id}/property_fields/{field_id}/value              | Set a property value for a playbook run                                                                         |
| _PlaybookRunsApi_             | [**Status**](docs/PlaybookRunsApi.md#status)                                                                                                          | **POST** /plugins/playbooks/api/v0/runs/{id}/status                                       | Update a playbook run's status                                                                                  |
| _PlaybookRunsApi_             | [**UpdatePlaybookRun**](docs/PlaybookRunsApi.md#updateplaybookrun)                                                                                    | **PATCH** /plugins/playbooks/api/v0/runs/{id}                                             | Update a playbook run                                                                                           |
| _PlaybooksApi_                | [**CreatePlaybook**](docs/PlaybooksApi.md#createplaybook)                                                                                             | **POST** /plugins/playbooks/api/v0/playbooks                                              | Create a playbook                                                                                               |
| _PlaybooksApi_                | [**CreatePlaybookPropertyField**](docs/PlaybooksApi.md#createplaybookpropertyfield)                                                                   | **POST** /plugins/playbooks/api/v0/playbooks/{id}/property_fields                         | Create a property field for a playbook                                                                          |
| _PlaybooksApi_                | [**DeletePlaybook**](docs/PlaybooksApi.md#deleteplaybook)                                                                                             | **DELETE** /plugins/playbooks/api/v0/playbooks/{id}                                       | Delete a playbook                                                                                               |
| _PlaybooksApi_                | [**DeletePlaybookPropertyField**](docs/PlaybooksApi.md#deleteplaybookpropertyfield)                                                                   | **DELETE** /plugins/playbooks/api/v0/playbooks/{id}/property_fields/{field_id}            | Delete a property field for a playbook                                                                          |
| _PlaybooksApi_                | [**GetPlaybook**](docs/PlaybooksApi.md#getplaybook)                                                                                                   | **GET** /plugins/playbooks/api/v0/playbooks/{id}                                          | Get a playbook                                                                                                  |
| _PlaybooksApi_                | [**GetPlaybookPropertyFields**](docs/PlaybooksApi.md#getplaybookpropertyfields)                                                                       | **GET** /plugins/playbooks/api/v0/playbooks/{id}/property_fields                          | Get property fields for a playbook                                                                              |
| _PlaybooksApi_                | [**GetPlaybooks**](docs/PlaybooksApi.md#getplaybooks)                                                                                                 | **GET** /plugins/playbooks/api/v0/playbooks                                               | List all playbooks                                                                                              |
| _PlaybooksApi_                | [**ReorderPlaybookPropertyFields**](docs/PlaybooksApi.md#reorderplaybookpropertyfields)                                                               | **POST** /plugins/playbooks/api/v0/playbooks/{id}/property_fields/reorder                 | Reorder property fields for a playbook                                                                          |
| _PlaybooksApi_                | [**UpdatePlaybook**](docs/PlaybooksApi.md#updateplaybook)                                                                                             | **PUT** /plugins/playbooks/api/v0/playbooks/{id}                                          | Update a playbook                                                                                               |
| _PlaybooksApi_                | [**UpdatePlaybookPropertyField**](docs/PlaybooksApi.md#updateplaybookpropertyfield)                                                                   | **PUT** /plugins/playbooks/api/v0/playbooks/{id}/property_fields/{field_id}               | Update a property field for a playbook                                                                          |
| _PluginsApi_                  | [**DisablePlugin**](docs/PluginsApi.md#disableplugin)                                                                                                 | **POST** /api/v4/plugins/{plugin_id}/disable                                              | Disable plugin                                                                                                  |
| _PluginsApi_                  | [**EnablePlugin**](docs/PluginsApi.md#enableplugin)                                                                                                   | **POST** /api/v4/plugins/{plugin_id}/enable                                               | Enable plugin                                                                                                   |
| _PluginsApi_                  | [**GetMarketplacePlugins**](docs/PluginsApi.md#getmarketplaceplugins)                                                                                 | **GET** /api/v4/plugins/marketplace                                                       | Gets all the marketplace plugins                                                                                |
| _PluginsApi_                  | [**GetMarketplaceVisitedByAdmin**](docs/PluginsApi.md#getmarketplacevisitedbyadmin)                                                                   | **GET** /api/v4/plugins/marketplace/first_admin_visit                                     | Get if the Plugin Marketplace has been visited by at least an admin.                                            |
| _PluginsApi_                  | [**GetPluginStatuses**](docs/PluginsApi.md#getpluginstatuses)                                                                                         | **GET** /api/v4/plugins/statuses                                                          | Get plugins status                                                                                              |
| _PluginsApi_                  | [**GetPlugins**](docs/PluginsApi.md#getplugins)                                                                                                       | **GET** /api/v4/plugins                                                                   | Get plugins                                                                                                     |
| _PluginsApi_                  | [**GetWebappPlugins**](docs/PluginsApi.md#getwebappplugins)                                                                                           | **GET** /api/v4/plugins/webapp                                                            | Get webapp plugins                                                                                              |
| _PluginsApi_                  | [**InstallMarketplacePlugin**](docs/PluginsApi.md#installmarketplaceplugin)                                                                           | **POST** /api/v4/plugins/marketplace                                                      | Installs a marketplace plugin                                                                                   |
| _PluginsApi_                  | [**InstallPluginFromUrl**](docs/PluginsApi.md#installpluginfromurl)                                                                                   | **POST** /api/v4/plugins/install_from_url                                                 | Install plugin from url                                                                                         |
| _PluginsApi_                  | [**RemovePlugin**](docs/PluginsApi.md#removeplugin)                                                                                                   | **DELETE** /api/v4/plugins/{plugin_id}                                                    | Remove plugin                                                                                                   |
| _PluginsApi_                  | [**UploadPlugin**](docs/PluginsApi.md#uploadplugin)                                                                                                   | **POST** /api/v4/plugins                                                                  | Upload plugin                                                                                                   |
| _PostsApi_                    | [**BurnPost**](docs/PostsApi.md#burnpost)                                                                                                             | **DELETE** /api/v4/posts/{post_id}/burn                                                   | Burn a burn-on-read post                                                                                        |
| _PostsApi_                    | [**CreatePost**](docs/PostsApi.md#createpost)                                                                                                         | **POST** /api/v4/posts                                                                    | Create a post                                                                                                   |
| _PostsApi_                    | [**CreatePostEphemeral**](docs/PostsApi.md#createpostephemeral)                                                                                       | **POST** /api/v4/posts/ephemeral                                                          | Create a ephemeral post                                                                                         |
| _PostsApi_                    | [**DeleteAcknowledgementForPost**](docs/PostsApi.md#deleteacknowledgementforpost)                                                                     | **DELETE** /api/v4/users/{user_id}/posts/{post_id}/ack                                    | Delete a post acknowledgement                                                                                   |
| _PostsApi_                    | [**DeletePost**](docs/PostsApi.md#deletepost)                                                                                                         | **DELETE** /api/v4/posts/{post_id}                                                        | Delete a post                                                                                                   |
| _PostsApi_                    | [**DoPostAction**](docs/PostsApi.md#dopostaction)                                                                                                     | **POST** /api/v4/posts/{post_id}/actions/{action_id}                                      | Perform a post action                                                                                           |
| _PostsApi_                    | [**GetFileInfosForPost**](docs/PostsApi.md#getfileinfosforpost)                                                                                       | **GET** /api/v4/posts/{post_id}/files/info                                                | Get file info for post                                                                                          |
| _PostsApi_                    | [**GetFlaggedPostsForUser**](docs/PostsApi.md#getflaggedpostsforuser)                                                                                 | **GET** /api/v4/users/{user_id}/posts/flagged                                             | Get a list of flagged posts                                                                                     |
| _PostsApi_                    | [**GetPost**](docs/PostsApi.md#getpost)                                                                                                               | **GET** /api/v4/posts/{post_id}                                                           | Get a post                                                                                                      |
| _PostsApi_                    | [**GetPostThread**](docs/PostsApi.md#getpostthread)                                                                                                   | **GET** /api/v4/posts/{post_id}/thread                                                    | Get a thread                                                                                                    |
| _PostsApi_                    | [**GetPostsAroundLastUnread**](docs/PostsApi.md#getpostsaroundlastunread)                                                                             | **GET** /api/v4/users/{user_id}/channels/{channel_id}/posts/unread                        | Get posts around oldest unread                                                                                  |
| _PostsApi_                    | [**GetPostsByIds**](docs/PostsApi.md#getpostsbyids)                                                                                                   | **POST** /api/v4/posts/ids                                                                | Get posts by a list of ids                                                                                      |
| _PostsApi_                    | [**GetPostsForChannel**](docs/PostsApi.md#getpostsforchannel)                                                                                         | **GET** /api/v4/channels/{channel_id}/posts                                               | Get posts for a channel                                                                                         |
| _PostsApi_                    | [**MoveThread**](docs/PostsApi.md#movethread)                                                                                                         | **POST** /api/v4/posts/{post_id}/move                                                     | Move a post (and any posts within that post's thread)                                                           |
| _PostsApi_                    | [**PatchPost**](docs/PostsApi.md#patchpost)                                                                                                           | **PUT** /api/v4/posts/{post_id}/patch                                                     | Patch a post                                                                                                    |
| _PostsApi_                    | [**PinPost**](docs/PostsApi.md#pinpost)                                                                                                               | **POST** /api/v4/posts/{post_id}/pin                                                      | Pin a post to the channel                                                                                       |
| _PostsApi_                    | [**RestorePostVersion**](docs/PostsApi.md#restorepostversion)                                                                                         | **POST** /api/v4/posts/{post_id}/restore/{restore_version_id}                             | Restores a past version of a post                                                                               |
| _PostsApi_                    | [**RevealPost**](docs/PostsApi.md#revealpost)                                                                                                         | **GET** /api/v4/posts/{post_id}/reveal                                                    | Reveal a burn-on-read post                                                                                      |
| _PostsApi_                    | [**RewriteMessage**](docs/PostsApi.md#rewritemessage)                                                                                                 | **POST** /api/v4/posts/rewrite                                                            | Rewrite a message using AI                                                                                      |
| _PostsApi_                    | [**SaveAcknowledgementForPost**](docs/PostsApi.md#saveacknowledgementforpost)                                                                         | **POST** /api/v4/users/{user_id}/posts/{post_id}/ack                                      | Acknowledge a post                                                                                              |
| _PostsApi_                    | [**SearchPosts**](docs/PostsApi.md#searchposts)                                                                                                       | **POST** /api/v4/teams/{team_id}/posts/search                                             | Search for team posts                                                                                           |
| _PostsApi_                    | [**SetPostReminder**](docs/PostsApi.md#setpostreminder)                                                                                               | **POST** /api/v4/users/{user_id}/posts/{post_id}/reminder                                 | Set a post reminder                                                                                             |
| _PostsApi_                    | [**SetPostUnread**](docs/PostsApi.md#setpostunread)                                                                                                   | **POST** /api/v4/users/{user_id}/posts/{post_id}/set_unread                               | Mark as unread from a post.                                                                                     |
| _PostsApi_                    | [**UnpinPost**](docs/PostsApi.md#unpinpost)                                                                                                           | **POST** /api/v4/posts/{post_id}/unpin                                                    | Unpin a post to the channel                                                                                     |
| _PostsApi_                    | [**UpdatePost**](docs/PostsApi.md#updatepost)                                                                                                         | **PUT** /api/v4/posts/{post_id}                                                           | Update a post                                                                                                   |
| _PreferencesApi_              | [**DeletePreferences**](docs/PreferencesApi.md#deletepreferences)                                                                                     | **POST** /api/v4/users/{user_id}/preferences/delete                                       | Delete user's preferences                                                                                       |
| _PreferencesApi_              | [**GetPreferences**](docs/PreferencesApi.md#getpreferences)                                                                                           | **GET** /api/v4/users/{user_id}/preferences                                               | Get the user's preferences                                                                                      |
| _PreferencesApi_              | [**GetPreferencesByCategory**](docs/PreferencesApi.md#getpreferencesbycategory)                                                                       | **GET** /api/v4/users/{user_id}/preferences/{category}                                    | List a user's preferences by category                                                                           |
| _PreferencesApi_              | [**GetPreferencesByCategoryByName**](docs/PreferencesApi.md#getpreferencesbycategorybyname)                                                           | **GET** /api/v4/users/{user_id}/preferences/{category}/name/{preference_name}             | Get a specific user preference                                                                                  |
| _PreferencesApi_              | [**UpdatePreferences**](docs/PreferencesApi.md#updatepreferences)                                                                                     | **PUT** /api/v4/users/{user_id}/preferences                                               | Save the user's preferences                                                                                     |
| _ReactionsApi_                | [**DeleteReaction**](docs/ReactionsApi.md#deletereaction)                                                                                             | **DELETE** /api/v4/users/{user_id}/posts/{post_id}/reactions/{emoji_name}                 | Remove a reaction from a post                                                                                   |
| _ReactionsApi_                | [**GetBulkReactions**](docs/ReactionsApi.md#getbulkreactions)                                                                                         | **POST** /api/v4/posts/ids/reactions                                                      | Bulk get the reaction for posts                                                                                 |
| _ReactionsApi_                | [**GetReactions**](docs/ReactionsApi.md#getreactions)                                                                                                 | **GET** /api/v4/posts/{post_id}/reactions                                                 | Get a list of reactions to a post                                                                               |
| _ReactionsApi_                | [**SaveReaction**](docs/ReactionsApi.md#savereaction)                                                                                                 | **POST** /api/v4/reactions                                                                | Create a reaction                                                                                               |
| _RemoteClustersApi_           | [**AcceptRemoteClusterInvite**](docs/RemoteClustersApi.md#acceptremoteclusterinvite)                                                                  | **POST** /api/v4/remotecluster/accept_invite                                              | Accept a remote cluster invite code.                                                                            |
| _RemoteClustersApi_           | [**CreateRemoteCluster**](docs/RemoteClustersApi.md#createremotecluster)                                                                              | **POST** /api/v4/remotecluster                                                            | Create a new remote cluster.                                                                                    |
| _RemoteClustersApi_           | [**DeleteRemoteCluster**](docs/RemoteClustersApi.md#deleteremotecluster)                                                                              | **DELETE** /api/v4/remotecluster/{remote_id}                                              | Delete a remote cluster.                                                                                        |
| _RemoteClustersApi_           | [**GenerateRemoteClusterInvite**](docs/RemoteClustersApi.md#generateremoteclusterinvite)                                                              | **POST** /api/v4/remotecluster/{remote_id}/generate_invite                                | Generate invite code.                                                                                           |
| _RemoteClustersApi_           | [**GetRemoteCluster**](docs/RemoteClustersApi.md#getremotecluster)                                                                                    | **GET** /api/v4/remotecluster/{remote_id}                                                 | Get a remote cluster.                                                                                           |
| _RemoteClustersApi_           | [**GetRemoteClusters**](docs/RemoteClustersApi.md#getremoteclusters)                                                                                  | **GET** /api/v4/remotecluster                                                             | Get a list of remote clusters.                                                                                  |
| _RemoteClustersApi_           | [**PatchRemoteCluster**](docs/RemoteClustersApi.md#patchremotecluster)                                                                                | **PATCH** /api/v4/remotecluster/{remote_id}                                               | Patch a remote cluster.                                                                                         |
| _ReportsApi_                  | [**GetPostsForReporting**](docs/ReportsApi.md#getpostsforreporting)                                                                                   | **POST** /api/v4/reports/posts                                                            | Get posts for reporting and compliance purposes using cursor-based pagination                                   |
| _ReportsApi_                  | [**GetUserCountForReporting**](docs/ReportsApi.md#getusercountforreporting)                                                                           | **GET** /api/v4/reports/users/count                                                       | Gets the full count of users that match the filter.                                                             |
| _ReportsApi_                  | [**GetUsersForReporting**](docs/ReportsApi.md#getusersforreporting)                                                                                   | **GET** /api/v4/reports/users                                                             | Get a list of paged and sorted users for admin reporting purposes                                               |
| _ReportsApi_                  | [**StartBatchUsersExport**](docs/ReportsApi.md#startbatchusersexport)                                                                                 | **POST** /api/v4/reports/users/export                                                     | Starts a job to export the users to a report file.                                                              |
| _RolesApi_                    | [**GetAllRoles**](docs/RolesApi.md#getallroles)                                                                                                       | **GET** /api/v4/roles                                                                     | Get a list of all the roles                                                                                     |
| _RolesApi_                    | [**GetRole**](docs/RolesApi.md#getrole)                                                                                                               | **GET** /api/v4/roles/{role_id}                                                           | Get a role                                                                                                      |
| _RolesApi_                    | [**GetRoleByName**](docs/RolesApi.md#getrolebyname)                                                                                                   | **GET** /api/v4/roles/name/{role_name}                                                    | Get a role                                                                                                      |
| _RolesApi_                    | [**GetRolesByNames**](docs/RolesApi.md#getrolesbynames)                                                                                               | **POST** /api/v4/roles/names                                                              | Get a list of roles by name                                                                                     |
| _RolesApi_                    | [**PatchRole**](docs/RolesApi.md#patchrole)                                                                                                           | **PUT** /api/v4/roles/{role_id}/patch                                                     | Patch a role                                                                                                    |
| _RootApi_                     | [**AcknowledgeNotification**](docs/RootApi.md#acknowledgenotification)                                                                                | **POST** /api/v4/notifications/ack                                                        | Acknowledge receiving of a notification                                                                         |
| _SAMLApi_                     | [**DeleteSamlIdpCertificate**](docs/SAMLApi.md#deletesamlidpcertificate)                                                                              | **DELETE** /api/v4/saml/certificate/idp                                                   | Remove IDP certificate                                                                                          |
| _SAMLApi_                     | [**DeleteSamlPrivateCertificate**](docs/SAMLApi.md#deletesamlprivatecertificate)                                                                      | **DELETE** /api/v4/saml/certificate/private                                               | Remove private key                                                                                              |
| _SAMLApi_                     | [**DeleteSamlPublicCertificate**](docs/SAMLApi.md#deletesamlpubliccertificate)                                                                        | **DELETE** /api/v4/saml/certificate/public                                                | Remove public certificate                                                                                       |
| _SAMLApi_                     | [**GetSamlCertificateStatus**](docs/SAMLApi.md#getsamlcertificatestatus)                                                                              | **GET** /api/v4/saml/certificate/status                                                   | Get certificate status                                                                                          |
| _SAMLApi_                     | [**GetSamlMetadata**](docs/SAMLApi.md#getsamlmetadata)                                                                                                | **GET** /api/v4/saml/metadata                                                             | Get metadata                                                                                                    |
| _SAMLApi_                     | [**GetSamlMetadataFromIdp**](docs/SAMLApi.md#getsamlmetadatafromidp)                                                                                  | **POST** /api/v4/saml/metadatafromidp                                                     | Get metadata from Identity Provider                                                                             |
| _SAMLApi_                     | [**MigrateAuthToSaml**](docs/SAMLApi.md#migrateauthtosaml)                                                                                            | **POST** /api/v4/users/migrate_auth/saml                                                  | Migrate user accounts authentication type to SAML.                                                              |
| _SAMLApi_                     | [**ResetSamlAuthDataToEmail**](docs/SAMLApi.md#resetsamlauthdatatoemail)                                                                              | **POST** /api/v4/saml/reset_auth_data                                                     | Reset AuthData to Email                                                                                         |
| _SAMLApi_                     | [**UploadSamlIdpCertificate**](docs/SAMLApi.md#uploadsamlidpcertificate)                                                                              | **POST** /api/v4/saml/certificate/idp                                                     | Upload IDP certificate                                                                                          |
| _SAMLApi_                     | [**UploadSamlPrivateCertificate**](docs/SAMLApi.md#uploadsamlprivatecertificate)                                                                      | **POST** /api/v4/saml/certificate/private                                                 | Upload private key                                                                                              |
| _SAMLApi_                     | [**UploadSamlPublicCertificate**](docs/SAMLApi.md#uploadsamlpubliccertificate)                                                                        | **POST** /api/v4/saml/certificate/public                                                  | Upload public certificate                                                                                       |
| _ScheduledPostApi_            | [**CreateScheduledPost**](docs/ScheduledPostApi.md#createscheduledpost)                                                                               | **POST** /api/v4/posts/schedule                                                           | Creates a scheduled post                                                                                        |
| _ScheduledPostApi_            | [**DeleteScheduledPost**](docs/ScheduledPostApi.md#deletescheduledpost)                                                                               | **DELETE** /api/v4/posts/schedule/{scheduled_post_id}                                     | Delete a scheduled post                                                                                         |
| _ScheduledPostApi_            | [**GetUserScheduledPosts**](docs/ScheduledPostApi.md#getuserscheduledposts)                                                                           | **GET** /api/v4/posts/scheduled/team/{team_id}                                            | Gets all scheduled posts for a user for the specified team..                                                    |
| _ScheduledPostApi_            | [**UpdateScheduledPost**](docs/ScheduledPostApi.md#updatescheduledpost)                                                                               | **PUT** /api/v4/posts/schedule/{scheduled_post_id}                                        | Update a scheduled post                                                                                         |
| _SchemesApi_                  | [**CreateScheme**](docs/SchemesApi.md#createscheme)                                                                                                   | **POST** /api/v4/schemes                                                                  | Create a scheme                                                                                                 |
| _SchemesApi_                  | [**DeleteScheme**](docs/SchemesApi.md#deletescheme)                                                                                                   | **DELETE** /api/v4/schemes/{scheme_id}                                                    | Delete a scheme                                                                                                 |
| _SchemesApi_                  | [**GetChannelsForScheme**](docs/SchemesApi.md#getchannelsforscheme)                                                                                   | **GET** /api/v4/schemes/{scheme_id}/channels                                              | Get a page of channels which use this scheme.                                                                   |
| _SchemesApi_                  | [**GetScheme**](docs/SchemesApi.md#getscheme)                                                                                                         | **GET** /api/v4/schemes/{scheme_id}                                                       | Get a scheme                                                                                                    |
| _SchemesApi_                  | [**GetSchemes**](docs/SchemesApi.md#getschemes)                                                                                                       | **GET** /api/v4/schemes                                                                   | Get the schemes.                                                                                                |
| _SchemesApi_                  | [**GetTeamsForScheme**](docs/SchemesApi.md#getteamsforscheme)                                                                                         | **GET** /api/v4/schemes/{scheme_id}/teams                                                 | Get a page of teams which use this scheme.                                                                      |
| _SchemesApi_                  | [**PatchScheme**](docs/SchemesApi.md#patchscheme)                                                                                                     | **PUT** /api/v4/schemes/{scheme_id}/patch                                                 | Patch a scheme                                                                                                  |
| _SearchApi_                   | [**SearchFiles**](docs/SearchApi.md#searchfiles)                                                                                                      | **POST** /api/v4/teams/{team_id}/files/search                                             | Search files in a team                                                                                          |
| _SearchApi_                   | [**SearchFiles_0**](docs/SearchApi.md#searchfiles_0)                                                                                                  | **POST** /api/v4/files/search                                                             | Search files across the teams of the current user                                                               |
| _SharedChannelsApi_           | [**CanUserDirectMessage**](docs/SharedChannelsApi.md#canuserdirectmessage)                                                                            | **GET** /api/v4/sharedchannels/users/{user_id}/can_dm/{other_user_id}                     | Check if user can DM another user in shared channels context                                                    |
| _SharedChannelsApi_           | [**GetAllSharedChannels**](docs/SharedChannelsApi.md#getallsharedchannels)                                                                            | **GET** /api/v4/sharedchannels/{team_id}                                                  | Get all shared channels for team.                                                                               |
| _SharedChannelsApi_           | [**GetRemoteClusterInfo**](docs/SharedChannelsApi.md#getremoteclusterinfo)                                                                            | **GET** /api/v4/sharedchannels/remote_info/{remote_id}                                    | Get remote cluster info by ID for user.                                                                         |
| _SharedChannelsApi_           | [**GetSharedChannelRemotes**](docs/SharedChannelsApi.md#getsharedchannelremotes)                                                                      | **GET** /api/v4/sharedchannels/{channel_id}/remotes                                       | Get remote clusters for a shared channel                                                                        |
| _SharedChannelsApi_           | [**GetSharedChannelRemotesByRemoteCluster**](docs/SharedChannelsApi.md#getsharedchannelremotesbyremotecluster)                                        | **GET** /api/v4/remotecluster/{remote_id}/sharedchannelremotes                            | Get shared channel remotes by remote cluster.                                                                   |
| _SharedChannelsApi_           | [**InviteRemoteClusterToChannel**](docs/SharedChannelsApi.md#inviteremoteclustertochannel)                                                            | **POST** /api/v4/remotecluster/{remote_id}/channels/{channel_id}/invite                   | Invites a remote cluster to a channel.                                                                          |
| _SharedChannelsApi_           | [**UninviteRemoteClusterToChannel**](docs/SharedChannelsApi.md#uninviteremoteclustertochannel)                                                        | **POST** /api/v4/remotecluster/{remote_id}/channels/{channel_id}/uninvite                 | Uninvites a remote cluster to a channel.                                                                        |
| _StatusApi_                   | [**GetUserStatus**](docs/StatusApi.md#getuserstatus)                                                                                                  | **GET** /api/v4/users/{user_id}/status                                                    | Get user status                                                                                                 |
| _StatusApi_                   | [**GetUsersStatusesByIds**](docs/StatusApi.md#getusersstatusesbyids)                                                                                  | **POST** /api/v4/users/status/ids                                                         | Get user statuses by id                                                                                         |
| _StatusApi_                   | [**PostUserRecentCustomStatusDelete**](docs/StatusApi.md#postuserrecentcustomstatusdelete)                                                            | **POST** /api/v4/users/{user_id}/status/custom/recent/delete                              | Delete user's recent custom status                                                                              |
| _StatusApi_                   | [**RemoveRecentCustomStatus**](docs/StatusApi.md#removerecentcustomstatus)                                                                            | **DELETE** /api/v4/users/{user_id}/status/custom/recent                                   | Delete user's recent custom status                                                                              |
| _StatusApi_                   | [**UnsetUserCustomStatus**](docs/StatusApi.md#unsetusercustomstatus)                                                                                  | **DELETE** /api/v4/users/{user_id}/status/custom                                          | Unsets user custom status                                                                                       |
| _StatusApi_                   | [**UpdateUserCustomStatus**](docs/StatusApi.md#updateusercustomstatus)                                                                                | **PUT** /api/v4/users/{user_id}/status/custom                                             | Update user custom status                                                                                       |
| _StatusApi_                   | [**UpdateUserStatus**](docs/StatusApi.md#updateuserstatus)                                                                                            | **PUT** /api/v4/users/{user_id}/status                                                    | Update user status                                                                                              |
| _SystemApi_                   | [**CheckIntegrity**](docs/SystemApi.md#checkintegrity)                                                                                                | **POST** /api/v4/integrity                                                                | Perform a database integrity check                                                                              |
| _SystemApi_                   | [**ClearServerBusy**](docs/SystemApi.md#clearserverbusy)                                                                                              | **DELETE** /api/v4/server_busy                                                            | Clears the server busy (high load) flag                                                                         |
| _SystemApi_                   | [**DatabaseRecycle**](docs/SystemApi.md#databaserecycle)                                                                                              | **POST** /api/v4/database/recycle                                                         | Recycle database connections                                                                                    |
| _SystemApi_                   | [**GenerateSupportPacket**](docs/SystemApi.md#generatesupportpacket)                                                                                  | **GET** /api/v4/system/support_packet                                                     | Download a zip file which contains helpful and useful information for troubleshooting your mattermost instance. |
| _SystemApi_                   | [**GetAnalyticsOld**](docs/SystemApi.md#getanalyticsold)                                                                                              | **GET** /api/v4/analytics/old                                                             | Get analytics                                                                                                   |
| _SystemApi_                   | [**GetAudits**](docs/SystemApi.md#getaudits)                                                                                                          | **GET** /api/v4/audits                                                                    | Get audits                                                                                                      |
| _SystemApi_                   | [**GetClientConfig**](docs/SystemApi.md#getclientconfig)                                                                                              | **GET** /api/v4/config/client                                                             | Get client configuration                                                                                        |
| _SystemApi_                   | [**GetClientLicense**](docs/SystemApi.md#getclientlicense)                                                                                            | **GET** /api/v4/license/client                                                            | Get client license                                                                                              |
| _SystemApi_                   | [**GetConfig**](docs/SystemApi.md#getconfig)                                                                                                          | **GET** /api/v4/config                                                                    | Get configuration                                                                                               |
| _SystemApi_                   | [**GetEnvironmentConfig**](docs/SystemApi.md#getenvironmentconfig)                                                                                    | **GET** /api/v4/config/environment                                                        | Get configuration made through environment variables                                                            |
| _SystemApi_                   | [**GetImageByUrl**](docs/SystemApi.md#getimagebyurl)                                                                                                  | **GET** /api/v4/image                                                                     | Get an image by url                                                                                             |
| _SystemApi_                   | [**GetLicenseLoadMetric**](docs/SystemApi.md#getlicenseloadmetric)                                                                                    | **GET** /api/v4/license/load_metric                                                       | Get license load metric                                                                                         |
| _SystemApi_                   | [**GetLogs**](docs/SystemApi.md#getlogs)                                                                                                              | **GET** /api/v4/logs                                                                      | Get logs                                                                                                        |
| _SystemApi_                   | [**GetNotices**](docs/SystemApi.md#getnotices)                                                                                                        | **GET** /api/v4/system/notices/{teamId}                                                   | Get notices for logged in user in specified team                                                                |
| _SystemApi_                   | [**GetPing**](docs/SystemApi.md#getping)                                                                                                              | **GET** /api/v4/system/ping                                                               | Check system health                                                                                             |
| _SystemApi_                   | [**GetPrevTrialLicense**](docs/SystemApi.md#getprevtriallicense)                                                                                      | **GET** /api/v4/trial-license/prev                                                        | Get last trial license used                                                                                     |
| _SystemApi_                   | [**GetRedirectLocation**](docs/SystemApi.md#getredirectlocation)                                                                                      | **GET** /api/v4/redirect_location                                                         | Get redirect location                                                                                           |
| _SystemApi_                   | [**GetServerBusyExpires**](docs/SystemApi.md#getserverbusyexpires)                                                                                    | **GET** /api/v4/server_busy                                                               | Get server busy expiry time.                                                                                    |
| _SystemApi_                   | [**GetSupportedTimezone**](docs/SystemApi.md#getsupportedtimezone)                                                                                    | **GET** /api/v4/system/timezones                                                          | Retrieve a list of supported timezones                                                                          |
| _SystemApi_                   | [**InvalidateCaches**](docs/SystemApi.md#invalidatecaches)                                                                                            | **POST** /api/v4/caches/invalidate                                                        | Invalidate all the caches                                                                                       |
| _SystemApi_                   | [**IsAllowedToUpgradeToEnterprise**](docs/SystemApi.md#isallowedtoupgradetoenterprise)                                                                | **GET** /api/v4/upgrade_to_enterprise/allowed                                             | Check if the user is allowed to upgrade to Enterprise Edition                                                   |
| _SystemApi_                   | [**MarkNoticesViewed**](docs/SystemApi.md#marknoticesviewed)                                                                                          | **PUT** /api/v4/system/notices/view                                                       | Update notices as 'viewed'                                                                                      |
| _SystemApi_                   | [**PatchConfig**](docs/SystemApi.md#patchconfig)                                                                                                      | **PUT** /api/v4/config/patch                                                              | Patch configuration                                                                                             |
| _SystemApi_                   | [**PostLog**](docs/SystemApi.md#postlog)                                                                                                              | **POST** /api/v4/logs                                                                     | Add log message                                                                                                 |
| _SystemApi_                   | [**ReloadConfig**](docs/SystemApi.md#reloadconfig)                                                                                                    | **POST** /api/v4/config/reload                                                            | Reload configuration                                                                                            |
| _SystemApi_                   | [**RemoveLicenseFile**](docs/SystemApi.md#removelicensefile)                                                                                          | **DELETE** /api/v4/license                                                                | Remove license file                                                                                             |
| _SystemApi_                   | [**RequestLicenseRenewalLink**](docs/SystemApi.md#requestlicenserenewallink)                                                                          | **GET** /api/v4/license/renewal                                                           | Request the license renewal link                                                                                |
| _SystemApi_                   | [**RequestTrialLicense**](docs/SystemApi.md#requesttriallicense)                                                                                      | **POST** /api/v4/trial-license                                                            | Request and install a trial license for your server                                                             |
| _SystemApi_                   | [**RestartServer**](docs/SystemApi.md#restartserver)                                                                                                  | **POST** /api/v4/restart                                                                  | Restart the system after an upgrade from Team Edition to Enterprise Edition                                     |
| _SystemApi_                   | [**SetServerBusy**](docs/SystemApi.md#setserverbusy)                                                                                                  | **POST** /api/v4/server_busy                                                              | Set the server busy (high load) flag                                                                            |
| _SystemApi_                   | [**TestEmail**](docs/SystemApi.md#testemail)                                                                                                          | **POST** /api/v4/email/test                                                               | Send a test email                                                                                               |
| _SystemApi_                   | [**TestNotification**](docs/SystemApi.md#testnotification)                                                                                            | **POST** /api/v4/notifications/test                                                       | Send a test notification                                                                                        |
| _SystemApi_                   | [**TestS3Connection**](docs/SystemApi.md#tests3connection)                                                                                            | **POST** /api/v4/file/s3_test                                                             | Test AWS S3 connection                                                                                          |
| _SystemApi_                   | [**TestSiteURL**](docs/SystemApi.md#testsiteurl)                                                                                                      | **POST** /api/v4/site_url/test                                                            | Checks the validity of a Site URL                                                                               |
| _SystemApi_                   | [**UpdateConfig**](docs/SystemApi.md#updateconfig)                                                                                                    | **PUT** /api/v4/config                                                                    | Update configuration                                                                                            |
| _SystemApi_                   | [**UpdateMarketplaceVisitedByAdmin**](docs/SystemApi.md#updatemarketplacevisitedbyadmin)                                                              | **POST** /api/v4/plugins/marketplace/first_admin_visit                                    | Stores that the Plugin Marketplace has been visited by at least an admin.                                       |
| _SystemApi_                   | [**UpgradeToEnterprise**](docs/SystemApi.md#upgradetoenterprise)                                                                                      | **POST** /api/v4/upgrade_to_enterprise                                                    | Executes an inplace upgrade from Team Edition to Enterprise Edition                                             |
| _SystemApi_                   | [**UpgradeToEnterpriseStatus**](docs/SystemApi.md#upgradetoenterprisestatus)                                                                          | **GET** /api/v4/upgrade_to_enterprise/status                                              | Get the current status for the inplace upgrade from Team Edition to Enterprise Edition                          |
| _SystemApi_                   | [**UploadLicenseFile**](docs/SystemApi.md#uploadlicensefile)                                                                                          | **POST** /api/v4/license                                                                  | Upload license file                                                                                             |
| _TeamsApi_                    | [**AddTeamMember**](docs/TeamsApi.md#addteammember)                                                                                                   | **POST** /api/v4/teams/{team_id}/members                                                  | Add user to team                                                                                                |
| _TeamsApi_                    | [**AddTeamMemberFromInvite**](docs/TeamsApi.md#addteammemberfrominvite)                                                                               | **POST** /api/v4/teams/members/invite                                                     | Add user to team from invite                                                                                    |
| _TeamsApi_                    | [**AddTeamMembers**](docs/TeamsApi.md#addteammembers)                                                                                                 | **POST** /api/v4/teams/{team_id}/members/batch                                            | Add multiple users to team                                                                                      |
| _TeamsApi_                    | [**CreateTeam**](docs/TeamsApi.md#createteam)                                                                                                         | **POST** /api/v4/teams                                                                    | Create a team                                                                                                   |
| _TeamsApi_                    | [**GetAllTeams**](docs/TeamsApi.md#getallteams)                                                                                                       | **GET** /api/v4/teams                                                                     | Get teams                                                                                                       |
| _TeamsApi_                    | [**GetTeam**](docs/TeamsApi.md#getteam)                                                                                                               | **GET** /api/v4/teams/{team_id}                                                           | Get a team                                                                                                      |
| _TeamsApi_                    | [**GetTeamByName**](docs/TeamsApi.md#getteambyname)                                                                                                   | **GET** /api/v4/teams/name/{name}                                                         | Get a team by name                                                                                              |
| _TeamsApi_                    | [**GetTeamIcon**](docs/TeamsApi.md#getteamicon)                                                                                                       | **GET** /api/v4/teams/{team_id}/image                                                     | Get the team icon                                                                                               |
| _TeamsApi_                    | [**GetTeamInviteInfo**](docs/TeamsApi.md#getteaminviteinfo)                                                                                           | **GET** /api/v4/teams/invite/{invite_id}                                                  | Get invite info for a team                                                                                      |
| _TeamsApi_                    | [**GetTeamMember**](docs/TeamsApi.md#getteammember)                                                                                                   | **GET** /api/v4/teams/{team_id}/members/{user_id}                                         | Get a team member                                                                                               |
| _TeamsApi_                    | [**GetTeamMembers**](docs/TeamsApi.md#getteammembers)                                                                                                 | **GET** /api/v4/teams/{team_id}/members                                                   | Get team members                                                                                                |
| _TeamsApi_                    | [**GetTeamMembersByIds**](docs/TeamsApi.md#getteammembersbyids)                                                                                       | **POST** /api/v4/teams/{team_id}/members/ids                                              | Get team members by ids                                                                                         |
| _TeamsApi_                    | [**GetTeamMembersForUser**](docs/TeamsApi.md#getteammembersforuser)                                                                                   | **GET** /api/v4/users/{user_id}/teams/members                                             | Get team members for a user                                                                                     |
| _TeamsApi_                    | [**GetTeamStats**](docs/TeamsApi.md#getteamstats)                                                                                                     | **GET** /api/v4/teams/{team_id}/stats                                                     | Get a team stats                                                                                                |
| _TeamsApi_                    | [**GetTeamUnread**](docs/TeamsApi.md#getteamunread)                                                                                                   | **GET** /api/v4/users/{user_id}/teams/{team_id}/unread                                    | Get unreads for a team                                                                                          |
| _TeamsApi_                    | [**GetTeamsForUser**](docs/TeamsApi.md#getteamsforuser)                                                                                               | **GET** /api/v4/users/{user_id}/teams                                                     | Get a user's teams                                                                                              |
| _TeamsApi_                    | [**GetTeamsUnreadForUser**](docs/TeamsApi.md#getteamsunreadforuser)                                                                                   | **GET** /api/v4/users/{user_id}/teams/unread                                              | Get team unreads for a user                                                                                     |
| _TeamsApi_                    | [**ImportTeam**](docs/TeamsApi.md#importteam)                                                                                                         | **POST** /api/v4/teams/{team_id}/import                                                   | Import a Team from other application                                                                            |
| _TeamsApi_                    | [**InvalidateEmailInvites**](docs/TeamsApi.md#invalidateemailinvites)                                                                                 | **DELETE** /api/v4/teams/invites/email                                                    | Invalidate active email invitations                                                                             |
| _TeamsApi_                    | [**InviteGuestsToTeam**](docs/TeamsApi.md#invitegueststoteam)                                                                                         | **POST** /api/v4/teams/{team_id}/invite-guests/email                                      | Invite guests to the team by email                                                                              |
| _TeamsApi_                    | [**InviteUsersToTeam**](docs/TeamsApi.md#inviteuserstoteam)                                                                                           | **POST** /api/v4/teams/{team_id}/invite/email                                             | Invite users to the team by email                                                                               |
| _TeamsApi_                    | [**PatchTeam**](docs/TeamsApi.md#patchteam)                                                                                                           | **PUT** /api/v4/teams/{team_id}/patch                                                     | Patch a team                                                                                                    |
| _TeamsApi_                    | [**RegenerateTeamInviteId**](docs/TeamsApi.md#regenerateteaminviteid)                                                                                 | **POST** /api/v4/teams/{team_id}/regenerate_invite_id                                     | Regenerate the Invite ID from a Team                                                                            |
| _TeamsApi_                    | [**RemoveTeamIcon**](docs/TeamsApi.md#removeteamicon)                                                                                                 | **DELETE** /api/v4/teams/{team_id}/image                                                  | Remove the team icon                                                                                            |
| _TeamsApi_                    | [**RemoveTeamMember**](docs/TeamsApi.md#removeteammember)                                                                                             | **DELETE** /api/v4/teams/{team_id}/members/{user_id}                                      | Remove user from team                                                                                           |
| _TeamsApi_                    | [**RestoreTeam**](docs/TeamsApi.md#restoreteam)                                                                                                       | **POST** /api/v4/teams/{team_id}/restore                                                  | Restore a team                                                                                                  |
| _TeamsApi_                    | [**SearchFiles**](docs/TeamsApi.md#searchfiles)                                                                                                       | **POST** /api/v4/teams/{team_id}/files/search                                             | Search files in a team                                                                                          |
| _TeamsApi_                    | [**SearchTeams**](docs/TeamsApi.md#searchteams)                                                                                                       | **POST** /api/v4/teams/search                                                             | Search teams                                                                                                    |
| _TeamsApi_                    | [**SetTeamIcon**](docs/TeamsApi.md#setteamicon)                                                                                                       | **POST** /api/v4/teams/{team_id}/image                                                    | Sets the team icon                                                                                              |
| _TeamsApi_                    | [**SoftDeleteTeam**](docs/TeamsApi.md#softdeleteteam)                                                                                                 | **DELETE** /api/v4/teams/{team_id}                                                        | Delete a team                                                                                                   |
| _TeamsApi_                    | [**TeamExists**](docs/TeamsApi.md#teamexists)                                                                                                         | **GET** /api/v4/teams/name/{name}/exists                                                  | Check if team exists                                                                                            |
| _TeamsApi_                    | [**TeamMembersMinusGroupMembers**](docs/TeamsApi.md#teammembersminusgroupmembers)                                                                     | **GET** /api/v4/teams/{team_id}/members_minus_group_members                               | Team members minus group members.                                                                               |
| _TeamsApi_                    | [**UpdateTeam**](docs/TeamsApi.md#updateteam)                                                                                                         | **PUT** /api/v4/teams/{team_id}                                                           | Update a team                                                                                                   |
| _TeamsApi_                    | [**UpdateTeamMemberRoles**](docs/TeamsApi.md#updateteammemberroles)                                                                                   | **PUT** /api/v4/teams/{team_id}/members/{user_id}/roles                                   | Update a team member roles                                                                                      |
| _TeamsApi_                    | [**UpdateTeamMemberSchemeRoles**](docs/TeamsApi.md#updateteammemberschemeroles)                                                                       | **PUT** /api/v4/teams/{team_id}/members/{user_id}/schemeRoles                             | Update the scheme-derived roles of a team member.                                                               |
| _TeamsApi_                    | [**UpdateTeamPrivacy**](docs/TeamsApi.md#updateteamprivacy)                                                                                           | **PUT** /api/v4/teams/{team_id}/privacy                                                   | Update teams's privacy                                                                                          |
| _TeamsApi_                    | [**UpdateTeamScheme**](docs/TeamsApi.md#updateteamscheme)                                                                                             | **PUT** /api/v4/teams/{team_id}/scheme                                                    | Set a team's scheme                                                                                             |
| _TermsOfServiceApi_           | [**CreateTermsOfService**](docs/TermsOfServiceApi.md#createtermsofservice)                                                                            | **POST** /api/v4/terms_of_service                                                         | Creates a new terms of service                                                                                  |
| _TermsOfServiceApi_           | [**GetTermsOfService**](docs/TermsOfServiceApi.md#gettermsofservice)                                                                                  | **GET** /api/v4/terms_of_service                                                          | Get latest terms of service                                                                                     |
| _TermsOfServiceApi_           | [**GetUserTermsOfService**](docs/TermsOfServiceApi.md#getusertermsofservice)                                                                          | **GET** /api/v4/users/{user_id}/terms_of_service                                          | Fetches user's latest terms of service action if the latest action was for acceptance.                          |
| _TermsOfServiceApi_           | [**RegisterTermsOfServiceAction**](docs/TermsOfServiceApi.md#registertermsofserviceaction)                                                            | **POST** /api/v4/users/{user_id}/terms_of_service                                         | Records user action when they accept or decline custom terms of service                                         |
| _ThreadsApi_                  | [**GetThreadMentionCountsByChannel**](docs/ThreadsApi.md#getthreadmentioncountsbychannel)                                                             | **GET** /api/v4/users/{user_id}/teams/{team_id}/threads/mention_counts                    | Get all unread mention counts from followed threads, per-channel                                                |
| _ThreadsApi_                  | [**GetUserThread**](docs/ThreadsApi.md#getuserthread)                                                                                                 | **GET** /api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}                       | Get a thread followed by the user                                                                               |
| _ThreadsApi_                  | [**GetUserThreads**](docs/ThreadsApi.md#getuserthreads)                                                                                               | **GET** /api/v4/users/{user_id}/teams/{team_id}/threads                                   | Get all threads that user is following                                                                          |
| _ThreadsApi_                  | [**SetThreadUnreadByPostId**](docs/ThreadsApi.md#setthreadunreadbypostid)                                                                             | **POST** /api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/set_unread/{post_id} | Mark a thread that user is following as unread based on a post id                                               |
| _ThreadsApi_                  | [**StartFollowingThread**](docs/ThreadsApi.md#startfollowingthread)                                                                                   | **PUT** /api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/following             | Start following a thread                                                                                        |
| _ThreadsApi_                  | [**StopFollowingThread**](docs/ThreadsApi.md#stopfollowingthread)                                                                                     | **DELETE** /api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/following          | Stop following a thread                                                                                         |
| _ThreadsApi_                  | [**UpdateThreadReadForUser**](docs/ThreadsApi.md#updatethreadreadforuser)                                                                             | **PUT** /api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/read/{timestamp}      | Mark a thread that user is following read state to the timestamp                                                |
| _ThreadsApi_                  | [**UpdateThreadsReadForUser**](docs/ThreadsApi.md#updatethreadsreadforuser)                                                                           | **PUT** /api/v4/users/{user_id}/teams/{team_id}/threads/read                              | Mark all threads that user is following as read                                                                 |
| _TimelineApi_                 | [**RemoveTimelineEvent**](docs/TimelineApi.md#removetimelineevent)                                                                                    | **DELETE** /plugins/playbooks/api/v0/runs/{id}/timeline/{event_id}                        | Remove a timeline event from the playbook run                                                                   |
| _UploadsApi_                  | [**CreateUpload**](docs/UploadsApi.md#createupload)                                                                                                   | **POST** /api/v4/uploads                                                                  | Create an upload                                                                                                |
| _UploadsApi_                  | [**GetUpload**](docs/UploadsApi.md#getupload)                                                                                                         | **GET** /api/v4/uploads/{upload_id}                                                       | Get an upload session                                                                                           |
| _UploadsApi_                  | [**UploadData**](docs/UploadsApi.md#uploaddata)                                                                                                       | **POST** /api/v4/uploads/{upload_id}                                                      | Perform a file upload                                                                                           |
| _UsageApi_                    | [**GetPostsUsage**](docs/UsageApi.md#getpostsusage)                                                                                                   | **GET** /api/v4/usage/posts                                                               | Get current usage of posts                                                                                      |
| _UsageApi_                    | [**GetStorageUsage**](docs/UsageApi.md#getstorageusage)                                                                                               | **GET** /api/v4/usage/storage                                                             | Get the total file storage usage for the instance in bytes.                                                     |
| _UsersApi_                    | [**AttachDeviceExtraProps**](docs/UsersApi.md#attachdeviceextraprops)                                                                                 | **PUT** /api/v4/users/sessions/device                                                     | Attach mobile device and extra props to the session object                                                      |
| _UsersApi_                    | [**AutocompleteUsers**](docs/UsersApi.md#autocompleteusers)                                                                                           | **GET** /api/v4/users/autocomplete                                                        | Autocomplete users                                                                                              |
| _UsersApi_                    | [**CheckUserMfa**](docs/UsersApi.md#checkusermfa)                                                                                                     | **POST** /api/v4/users/mfa                                                                | Check MFA                                                                                                       |
| _UsersApi_                    | [**ConvertBotToUser**](docs/UsersApi.md#convertbottouser)                                                                                             | **POST** /api/v4/bots/{bot_user_id}/convert_to_user                                       | Convert a bot into a user                                                                                       |
| _UsersApi_                    | [**ConvertUserToBot**](docs/UsersApi.md#convertusertobot)                                                                                             | **POST** /api/v4/users/{user_id}/convert_to_bot                                           | Convert a user into a bot                                                                                       |
| _UsersApi_                    | [**CreateUser**](docs/UsersApi.md#createuser)                                                                                                         | **POST** /api/v4/users                                                                    | Create a user                                                                                                   |
| _UsersApi_                    | [**CreateUserAccessToken**](docs/UsersApi.md#createuseraccesstoken)                                                                                   | **POST** /api/v4/users/{user_id}/tokens                                                   | Create a user access token                                                                                      |
| _UsersApi_                    | [**DeleteUser**](docs/UsersApi.md#deleteuser)                                                                                                         | **DELETE** /api/v4/users/{user_id}                                                        | Deactivate a user account.                                                                                      |
| _UsersApi_                    | [**DemoteUserToGuest**](docs/UsersApi.md#demoteusertoguest)                                                                                           | **POST** /api/v4/users/{user_id}/demote                                                   | Demote a user to a guest                                                                                        |
| _UsersApi_                    | [**DisableUserAccessToken**](docs/UsersApi.md#disableuseraccesstoken)                                                                                 | **POST** /api/v4/users/tokens/disable                                                     | Disable personal access token                                                                                   |
| _UsersApi_                    | [**EnableUserAccessToken**](docs/UsersApi.md#enableuseraccesstoken)                                                                                   | **POST** /api/v4/users/tokens/enable                                                      | Enable personal access token                                                                                    |
| _UsersApi_                    | [**GenerateMfaSecret**](docs/UsersApi.md#generatemfasecret)                                                                                           | **POST** /api/v4/users/{user_id}/mfa/generate                                             | Generate MFA secret                                                                                             |
| _UsersApi_                    | [**GetChannelMembersWithTeamDataForUser**](docs/UsersApi.md#getchannelmemberswithteamdataforuser)                                                     | **GET** /api/v4/users/{user_id}/channel_members                                           | Get all channel members from all teams for a user                                                               |
| _UsersApi_                    | [**GetDefaultProfileImage**](docs/UsersApi.md#getdefaultprofileimage)                                                                                 | **GET** /api/v4/users/{user_id}/image/default                                             | Return user's default (generated) profile image                                                                 |
| _UsersApi_                    | [**GetKnownUsers**](docs/UsersApi.md#getknownusers)                                                                                                   | **GET** /api/v4/users/known                                                               | Get user IDs of known users                                                                                     |
| _UsersApi_                    | [**GetLoginType**](docs/UsersApi.md#getlogintype)                                                                                                     | **POST** /api/v4/users/login/type                                                         | Get login authentication type                                                                                   |
| _UsersApi_                    | [**GetProfileImage**](docs/UsersApi.md#getprofileimage)                                                                                               | **GET** /api/v4/users/{user_id}/image                                                     | Get user's profile image                                                                                        |
| _UsersApi_                    | [**GetServerLimits**](docs/UsersApi.md#getserverlimits)                                                                                               | **GET** /api/v4/limits/server                                                             | Gets the server limits for the server                                                                           |
| _UsersApi_                    | [**GetSessions**](docs/UsersApi.md#getsessions)                                                                                                       | **GET** /api/v4/users/{user_id}/sessions                                                  | Get user's sessions                                                                                             |
| _UsersApi_                    | [**GetTotalUsersStats**](docs/UsersApi.md#gettotalusersstats)                                                                                         | **GET** /api/v4/users/stats                                                               | Get total count of users in the system                                                                          |
| _UsersApi_                    | [**GetTotalUsersStatsFiltered**](docs/UsersApi.md#gettotalusersstatsfiltered)                                                                         | **GET** /api/v4/users/stats/filtered                                                      | Get total count of users in the system matching the specified filters                                           |
| _UsersApi_                    | [**GetUploadsForUser**](docs/UsersApi.md#getuploadsforuser)                                                                                           | **GET** /api/v4/users/{user_id}/uploads                                                   | Get uploads for a user                                                                                          |
| _UsersApi_                    | [**GetUser**](docs/UsersApi.md#getuser)                                                                                                               | **GET** /api/v4/users/{user_id}                                                           | Get a user                                                                                                      |
| _UsersApi_                    | [**GetUserAccessToken**](docs/UsersApi.md#getuseraccesstoken)                                                                                         | **GET** /api/v4/users/tokens/{token_id}                                                   | Get a user access token                                                                                         |
| _UsersApi_                    | [**GetUserAccessTokens**](docs/UsersApi.md#getuseraccesstokens)                                                                                       | **GET** /api/v4/users/tokens                                                              | Get user access tokens                                                                                          |
| _UsersApi_                    | [**GetUserAccessTokensForUser**](docs/UsersApi.md#getuseraccesstokensforuser)                                                                         | **GET** /api/v4/users/{user_id}/tokens                                                    | Get user access tokens                                                                                          |
| _UsersApi_                    | [**GetUserAudits**](docs/UsersApi.md#getuseraudits)                                                                                                   | **GET** /api/v4/users/{user_id}/audits                                                    | Get user's audits                                                                                               |
| _UsersApi_                    | [**GetUserByEmail**](docs/UsersApi.md#getuserbyemail)                                                                                                 | **GET** /api/v4/users/email/{email}                                                       | Get a user by email                                                                                             |
| _UsersApi_                    | [**GetUserByUsername**](docs/UsersApi.md#getuserbyusername)                                                                                           | **GET** /api/v4/users/username/{username}                                                 | Get a user by username                                                                                          |
| _UsersApi_                    | [**GetUserTermsOfService**](docs/UsersApi.md#getusertermsofservice)                                                                                   | **GET** /api/v4/users/{user_id}/terms_of_service                                          | Fetches user's latest terms of service action if the latest action was for acceptance.                          |
| _UsersApi_                    | [**GetUsers**](docs/UsersApi.md#getusers)                                                                                                             | **GET** /api/v4/users                                                                     | Get users                                                                                                       |
| _UsersApi_                    | [**GetUsersByGroupChannelIds**](docs/UsersApi.md#getusersbygroupchannelids)                                                                           | **POST** /api/v4/users/group_channels                                                     | Get users by group channels ids                                                                                 |
| _UsersApi_                    | [**GetUsersByIds**](docs/UsersApi.md#getusersbyids)                                                                                                   | **POST** /api/v4/users/ids                                                                | Get users by ids                                                                                                |
| _UsersApi_                    | [**GetUsersByUsernames**](docs/UsersApi.md#getusersbyusernames)                                                                                       | **POST** /api/v4/users/usernames                                                          | Get users by usernames                                                                                          |
| _UsersApi_                    | [**GetUsersWithInvalidEmails**](docs/UsersApi.md#getuserswithinvalidemails)                                                                           | **GET** /api/v4/users/invalid_emails                                                      | Get users with invalid emails                                                                                   |
| _UsersApi_                    | [**Login**](docs/UsersApi.md#login)                                                                                                                   | **POST** /api/v4/users/login                                                              | Login to Mattermost server                                                                                      |
| _UsersApi_                    | [**LoginByCwsToken**](docs/UsersApi.md#loginbycwstoken)                                                                                               | **POST** /api/v4/users/login/cws                                                          | Auto-Login to Mattermost server using CWS token                                                                 |
| _UsersApi_                    | [**LoginIntune**](docs/UsersApi.md#loginintune)                                                                                                       | **POST** /oauth/intune                                                                    | Login with Microsoft Intune MAM                                                                                 |
| _UsersApi_                    | [**LoginSSOCodeExchange**](docs/UsersApi.md#loginssocodeexchange)                                                                                     | **POST** /api/v4/users/login/sso/code-exchange                                            | Exchange SSO login code for session tokens                                                                      |
| _UsersApi_                    | [**Logout**](docs/UsersApi.md#logout)                                                                                                                 | **POST** /api/v4/users/logout                                                             | Logout from the Mattermost server                                                                               |
| _UsersApi_                    | [**MigrateAuthToLdap**](docs/UsersApi.md#migrateauthtoldap)                                                                                           | **POST** /api/v4/users/migrate_auth/ldap                                                  | Migrate user accounts authentication type to LDAP.                                                              |
| _UsersApi_                    | [**MigrateAuthToSaml**](docs/UsersApi.md#migrateauthtosaml)                                                                                           | **POST** /api/v4/users/migrate_auth/saml                                                  | Migrate user accounts authentication type to SAML.                                                              |
| _UsersApi_                    | [**PatchUser**](docs/UsersApi.md#patchuser)                                                                                                           | **PUT** /api/v4/users/{user_id}/patch                                                     | Patch a user                                                                                                    |
| _UsersApi_                    | [**PermanentDeleteAllUsers**](docs/UsersApi.md#permanentdeleteallusers)                                                                               | **DELETE** /api/v4/users                                                                  | Permanent delete all users                                                                                      |
| _UsersApi_                    | [**PromoteGuestToUser**](docs/UsersApi.md#promoteguesttouser)                                                                                         | **POST** /api/v4/users/{user_id}/promote                                                  | Promote a guest to user                                                                                         |
| _UsersApi_                    | [**PublishUserTyping**](docs/UsersApi.md#publishusertyping)                                                                                           | **POST** /api/v4/users/{user_id}/typing                                                   | Publish a user typing websocket event.                                                                          |
| _UsersApi_                    | [**RegisterTermsOfServiceAction**](docs/UsersApi.md#registertermsofserviceaction)                                                                     | **POST** /api/v4/users/{user_id}/terms_of_service                                         | Records user action when they accept or decline custom terms of service                                         |
| _UsersApi_                    | [**ResetPassword**](docs/UsersApi.md#resetpassword)                                                                                                   | **POST** /api/v4/users/password/reset                                                     | Reset password                                                                                                  |
| _UsersApi_                    | [**ResetPasswordFailedAttempts**](docs/UsersApi.md#resetpasswordfailedattempts)                                                                       | **POST** /api/v4/users/{user_id}/reset_failed_attempts                                    | Reset the failed password attempts for a user                                                                   |
| _UsersApi_                    | [**RevokeAllSessions**](docs/UsersApi.md#revokeallsessions)                                                                                           | **POST** /api/v4/users/{user_id}/sessions/revoke/all                                      | Revoke all active sessions for a user                                                                           |
| _UsersApi_                    | [**RevokeSession**](docs/UsersApi.md#revokesession)                                                                                                   | **POST** /api/v4/users/{user_id}/sessions/revoke                                          | Revoke a user session                                                                                           |
| _UsersApi_                    | [**RevokeSessionsFromAllUsers**](docs/UsersApi.md#revokesessionsfromallusers)                                                                         | **POST** /api/v4/users/sessions/revoke/all                                                | Revoke all sessions from all users.                                                                             |
| _UsersApi_                    | [**RevokeUserAccessToken**](docs/UsersApi.md#revokeuseraccesstoken)                                                                                   | **POST** /api/v4/users/tokens/revoke                                                      | Revoke a user access token                                                                                      |
| _UsersApi_                    | [**SearchUserAccessTokens**](docs/UsersApi.md#searchuseraccesstokens)                                                                                 | **POST** /api/v4/users/tokens/search                                                      | Search tokens                                                                                                   |
| _UsersApi_                    | [**SearchUsers**](docs/UsersApi.md#searchusers)                                                                                                       | **POST** /api/v4/users/search                                                             | Search users                                                                                                    |
| _UsersApi_                    | [**SendPasswordResetEmail**](docs/UsersApi.md#sendpasswordresetemail)                                                                                 | **POST** /api/v4/users/password/reset/send                                                | Send password reset email                                                                                       |
| _UsersApi_                    | [**SendVerificationEmail**](docs/UsersApi.md#sendverificationemail)                                                                                   | **POST** /api/v4/users/email/verify/send                                                  | Send verification email                                                                                         |
| _UsersApi_                    | [**SetDefaultProfileImage**](docs/UsersApi.md#setdefaultprofileimage)                                                                                 | **DELETE** /api/v4/users/{user_id}/image                                                  | Delete user's profile image                                                                                     |
| _UsersApi_                    | [**SetProfileImage**](docs/UsersApi.md#setprofileimage)                                                                                               | **POST** /api/v4/users/{user_id}/image                                                    | Set user's profile image                                                                                        |
| _UsersApi_                    | [**SwitchAccountType**](docs/UsersApi.md#switchaccounttype)                                                                                           | **POST** /api/v4/users/login/switch                                                       | Switch login method                                                                                             |
| _UsersApi_                    | [**UpdateUser**](docs/UsersApi.md#updateuser)                                                                                                         | **PUT** /api/v4/users/{user_id}                                                           | Update a user                                                                                                   |
| _UsersApi_                    | [**UpdateUserActive**](docs/UsersApi.md#updateuseractive)                                                                                             | **PUT** /api/v4/users/{user_id}/active                                                    | Activate or deactivate a user                                                                                   |
| _UsersApi_                    | [**UpdateUserAuth**](docs/UsersApi.md#updateuserauth)                                                                                                 | **PUT** /api/v4/users/{user_id}/auth                                                      | Update a user's authentication method                                                                           |
| _UsersApi_                    | [**UpdateUserMfa**](docs/UsersApi.md#updateusermfa)                                                                                                   | **PUT** /api/v4/users/{user_id}/mfa                                                       | Update a user's MFA                                                                                             |
| _UsersApi_                    | [**UpdateUserPassword**](docs/UsersApi.md#updateuserpassword)                                                                                         | **PUT** /api/v4/users/{user_id}/password                                                  | Update a user's password                                                                                        |
| _UsersApi_                    | [**UpdateUserRoles**](docs/UsersApi.md#updateuserroles)                                                                                               | **PUT** /api/v4/users/{user_id}/roles                                                     | Update a user's roles                                                                                           |
| _UsersApi_                    | [**VerifyUserEmail**](docs/UsersApi.md#verifyuseremail)                                                                                               | **POST** /api/v4/users/email/verify                                                       | Verify user email                                                                                               |
| _UsersApi_                    | [**VerifyUserEmailWithoutToken**](docs/UsersApi.md#verifyuseremailwithouttoken)                                                                       | **POST** /api/v4/users/{user_id}/email/verify/member                                      | Verify user email by ID                                                                                         |
| _WebhooksApi_                 | [**CreateIncomingWebhook**](docs/WebhooksApi.md#createincomingwebhook)                                                                                | **POST** /api/v4/hooks/incoming                                                           | Create an incoming webhook                                                                                      |
| _WebhooksApi_                 | [**CreateOutgoingWebhook**](docs/WebhooksApi.md#createoutgoingwebhook)                                                                                | **POST** /api/v4/hooks/outgoing                                                           | Create an outgoing webhook                                                                                      |
| _WebhooksApi_                 | [**DeleteIncomingWebhook**](docs/WebhooksApi.md#deleteincomingwebhook)                                                                                | **DELETE** /api/v4/hooks/incoming/{hook_id}                                               | Delete an incoming webhook                                                                                      |
| _WebhooksApi_                 | [**DeleteOutgoingWebhook**](docs/WebhooksApi.md#deleteoutgoingwebhook)                                                                                | **DELETE** /api/v4/hooks/outgoing/{hook_id}                                               | Delete an outgoing webhook                                                                                      |
| _WebhooksApi_                 | [**GetIncomingWebhook**](docs/WebhooksApi.md#getincomingwebhook)                                                                                      | **GET** /api/v4/hooks/incoming/{hook_id}                                                  | Get an incoming webhook                                                                                         |
| _WebhooksApi_                 | [**GetIncomingWebhooks**](docs/WebhooksApi.md#getincomingwebhooks)                                                                                    | **GET** /api/v4/hooks/incoming                                                            | List incoming webhooks                                                                                          |
| _WebhooksApi_                 | [**GetOutgoingWebhook**](docs/WebhooksApi.md#getoutgoingwebhook)                                                                                      | **GET** /api/v4/hooks/outgoing/{hook_id}                                                  | Get an outgoing webhook                                                                                         |
| _WebhooksApi_                 | [**GetOutgoingWebhooks**](docs/WebhooksApi.md#getoutgoingwebhooks)                                                                                    | **GET** /api/v4/hooks/outgoing                                                            | List outgoing webhooks                                                                                          |
| _WebhooksApi_                 | [**RegenOutgoingHookToken**](docs/WebhooksApi.md#regenoutgoinghooktoken)                                                                              | **POST** /api/v4/hooks/outgoing/{hook_id}/regen_token                                     | Regenerate the token for the outgoing webhook.                                                                  |
| _WebhooksApi_                 | [**UpdateIncomingWebhook**](docs/WebhooksApi.md#updateincomingwebhook)                                                                                | **PUT** /api/v4/hooks/incoming/{hook_id}                                                  | Update an incoming webhook                                                                                      |
| _WebhooksApi_                 | [**UpdateOutgoingWebhook**](docs/WebhooksApi.md#updateoutgoingwebhook)                                                                                | **PUT** /api/v4/hooks/outgoing/{hook_id}                                                  | Update an outgoing webhook                                                                                      |

<a id="documentation-for-models"></a>

## Documentation for Models

- [Model.AcceptRemoteClusterInviteRequest](docs/AcceptRemoteClusterInviteRequest.md)
- [Model.AccessControlFieldsAutocompleteResponse](docs/AccessControlFieldsAutocompleteResponse.md)
- [Model.AccessControlFieldsAutocompleteResponseFieldsInner](docs/AccessControlFieldsAutocompleteResponseFieldsInner.md)
- [Model.AccessControlPoliciesWithCount](docs/AccessControlPoliciesWithCount.md)
- [Model.AccessControlPolicy](docs/AccessControlPolicy.md)
- [Model.AccessControlPolicyActiveUpdate](docs/AccessControlPolicyActiveUpdate.md)
- [Model.AccessControlPolicyActiveUpdateRequest](docs/AccessControlPolicyActiveUpdateRequest.md)
- [Model.AccessControlPolicyCursor](docs/AccessControlPolicyCursor.md)
- [Model.AccessControlPolicySearch](docs/AccessControlPolicySearch.md)
- [Model.AccessControlPolicyTestResponse](docs/AccessControlPolicyTestResponse.md)
- [Model.AddChannelMemberRequest](docs/AddChannelMemberRequest.md)
- [Model.AddChecklistItemRequest](docs/AddChecklistItemRequest.md)
- [Model.AddGroupMembersRequest](docs/AddGroupMembersRequest.md)
- [Model.AddOn](docs/AddOn.md)
- [Model.AddTeamMemberRequest](docs/AddTeamMemberRequest.md)
- [Model.AdditionalSettings](docs/AdditionalSettings.md)
- [Model.Address](docs/Address.md)
- [Model.AgentsResponse](docs/AgentsResponse.md)
- [Model.AllowedIPRange](docs/AllowedIPRange.md)
- [Model.ApiV4ContentFlaggingFlagConfigGet200Response](docs/ApiV4ContentFlaggingFlagConfigGet200Response.md)
- [Model.ApiV4ContentFlaggingPostPostIdFlagPostRequest](docs/ApiV4ContentFlaggingPostPostIdFlagPostRequest.md)
- [Model.ApiV4ContentFlaggingTeamTeamIdStatusGet200Response](docs/ApiV4ContentFlaggingTeamTeamIdStatusGet200Response.md)
- [Model.AppError](docs/AppError.md)
- [Model.AssignAccessControlPolicyToChannelsRequest](docs/AssignAccessControlPolicyToChannelsRequest.md)
- [Model.AttachDeviceExtraPropsRequest](docs/AttachDeviceExtraPropsRequest.md)
- [Model.Audit](docs/Audit.md)
- [Model.AuthorizationServerMetadata](docs/AuthorizationServerMetadata.md)
- [Model.AutocompleteSuggestion](docs/AutocompleteSuggestion.md)
- [Model.BoardsLimits](docs/BoardsLimits.md)
- [Model.Bot](docs/Bot.md)
- [Model.BridgeAgentInfo](docs/BridgeAgentInfo.md)
- [Model.BridgeServiceInfo](docs/BridgeServiceInfo.md)
- [Model.CELExpression](docs/CELExpression.md)
- [Model.CanUserDirectMessage200Response](docs/CanUserDirectMessage200Response.md)
- [Model.ChangeOwnerRequest](docs/ChangeOwnerRequest.md)
- [Model.Channel](docs/Channel.md)
- [Model.ChannelBanner](docs/ChannelBanner.md)
- [Model.ChannelBookmark](docs/ChannelBookmark.md)
- [Model.ChannelBookmarkWithFileInfo](docs/ChannelBookmarkWithFileInfo.md)
- [Model.ChannelData](docs/ChannelData.md)
- [Model.ChannelMember](docs/ChannelMember.md)
- [Model.ChannelMemberCountByGroup](docs/ChannelMemberCountByGroup.md)
- [Model.ChannelMemberWithTeamData](docs/ChannelMemberWithTeamData.md)
- [Model.ChannelModeratedRole](docs/ChannelModeratedRole.md)
- [Model.ChannelModeratedRoles](docs/ChannelModeratedRoles.md)
- [Model.ChannelModeratedRolesPatch](docs/ChannelModeratedRolesPatch.md)
- [Model.ChannelModeration](docs/ChannelModeration.md)
- [Model.ChannelModerationPatch](docs/ChannelModerationPatch.md)
- [Model.ChannelNotifyProps](docs/ChannelNotifyProps.md)
- [Model.ChannelSearch](docs/ChannelSearch.md)
- [Model.ChannelStats](docs/ChannelStats.md)
- [Model.ChannelUnread](docs/ChannelUnread.md)
- [Model.ChannelUnreadAt](docs/ChannelUnreadAt.md)
- [Model.ChannelWithTeamData](docs/ChannelWithTeamData.md)
- [Model.ChannelsWithCount](docs/ChannelsWithCount.md)
- [Model.CheckAccessControlPolicyExpressionRequest](docs/CheckAccessControlPolicyExpressionRequest.md)
- [Model.CheckUserMfa200Response](docs/CheckUserMfa200Response.md)
- [Model.CheckUserMfaRequest](docs/CheckUserMfaRequest.md)
- [Model.Checklist](docs/Checklist.md)
- [Model.ChecklistItem](docs/ChecklistItem.md)
- [Model.ChecklistItemTaskActionsInner](docs/ChecklistItemTaskActionsInner.md)
- [Model.ClientRegistrationRequest](docs/ClientRegistrationRequest.md)
- [Model.ClientRegistrationResponse](docs/ClientRegistrationResponse.md)
- [Model.CloudCustomer](docs/CloudCustomer.md)
- [Model.ClusterInfo](docs/ClusterInfo.md)
- [Model.Command](docs/Command.md)
- [Model.CommandResponse](docs/CommandResponse.md)
- [Model.ComparisonCondition](docs/ComparisonCondition.md)
- [Model.Compliance](docs/Compliance.md)
- [Model.Condition](docs/Condition.md)
- [Model.ConditionExprV1](docs/ConditionExprV1.md)
- [Model.ConditionList](docs/ConditionList.md)
- [Model.Config](docs/Config.md)
- [Model.ConfigAnalyticsSettings](docs/ConfigAnalyticsSettings.md)
- [Model.ConfigClusterSettings](docs/ConfigClusterSettings.md)
- [Model.ConfigComplianceSettings](docs/ConfigComplianceSettings.md)
- [Model.ConfigEmailSettings](docs/ConfigEmailSettings.md)
- [Model.ConfigFileSettings](docs/ConfigFileSettings.md)
- [Model.ConfigGitLabSettings](docs/ConfigGitLabSettings.md)
- [Model.ConfigLdapSettings](docs/ConfigLdapSettings.md)
- [Model.ConfigLocalizationSettings](docs/ConfigLocalizationSettings.md)
- [Model.ConfigLogSettings](docs/ConfigLogSettings.md)
- [Model.ConfigMetricsSettings](docs/ConfigMetricsSettings.md)
- [Model.ConfigNativeAppSettings](docs/ConfigNativeAppSettings.md)
- [Model.ConfigPasswordSettings](docs/ConfigPasswordSettings.md)
- [Model.ConfigPrivacySettings](docs/ConfigPrivacySettings.md)
- [Model.ConfigRateLimitSettings](docs/ConfigRateLimitSettings.md)
- [Model.ConfigSamlSettings](docs/ConfigSamlSettings.md)
- [Model.ConfigServiceSettings](docs/ConfigServiceSettings.md)
- [Model.ConfigSqlSettings](docs/ConfigSqlSettings.md)
- [Model.ConfigSupportSettings](docs/ConfigSupportSettings.md)
- [Model.ConfigTeamSettings](docs/ConfigTeamSettings.md)
- [Model.ContentFlaggingConfig](docs/ContentFlaggingConfig.md)
- [Model.ConvertBotToUserRequest](docs/ConvertBotToUserRequest.md)
- [Model.CreateBotRequest](docs/CreateBotRequest.md)
- [Model.CreateCPAFieldRequest](docs/CreateCPAFieldRequest.md)
- [Model.CreateCPAFieldRequestAttrs](docs/CreateCPAFieldRequestAttrs.md)
- [Model.CreateCPAFieldRequestAttrsOptionsInner](docs/CreateCPAFieldRequestAttrsOptionsInner.md)
- [Model.CreateChannelBookmarkRequest](docs/CreateChannelBookmarkRequest.md)
- [Model.CreateChannelRequest](docs/CreateChannelRequest.md)
- [Model.CreateCommandRequest](docs/CreateCommandRequest.md)
- [Model.CreateGroupRequest](docs/CreateGroupRequest.md)
- [Model.CreateIncomingWebhookRequest](docs/CreateIncomingWebhookRequest.md)
- [Model.CreateJobRequest](docs/CreateJobRequest.md)
- [Model.CreateOAuthAppRequest](docs/CreateOAuthAppRequest.md)
- [Model.CreateOutgoingWebhookRequest](docs/CreateOutgoingWebhookRequest.md)
- [Model.CreatePlaybook201Response](docs/CreatePlaybook201Response.md)
- [Model.CreatePlaybookRequest](docs/CreatePlaybookRequest.md)
- [Model.CreatePlaybookRequestChecklistsInner](docs/CreatePlaybookRequestChecklistsInner.md)
- [Model.CreatePlaybookRequestChecklistsInnerItemsInner](docs/CreatePlaybookRequestChecklistsInnerItemsInner.md)
- [Model.CreatePlaybookRunFromDialogRequest](docs/CreatePlaybookRunFromDialogRequest.md)
- [Model.CreatePlaybookRunFromDialogRequestSubmission](docs/CreatePlaybookRunFromDialogRequestSubmission.md)
- [Model.CreatePlaybookRunFromPostRequest](docs/CreatePlaybookRunFromPostRequest.md)
- [Model.CreatePostEphemeralRequest](docs/CreatePostEphemeralRequest.md)
- [Model.CreatePostEphemeralRequestPost](docs/CreatePostEphemeralRequestPost.md)
- [Model.CreatePostRequest](docs/CreatePostRequest.md)
- [Model.CreatePostRequestMetadata](docs/CreatePostRequestMetadata.md)
- [Model.CreatePostRequestMetadataPriority](docs/CreatePostRequestMetadataPriority.md)
- [Model.CreateRemoteCluster201Response](docs/CreateRemoteCluster201Response.md)
- [Model.CreateRemoteClusterRequest](docs/CreateRemoteClusterRequest.md)
- [Model.CreateScheduledPostRequest](docs/CreateScheduledPostRequest.md)
- [Model.CreateSchemeRequest](docs/CreateSchemeRequest.md)
- [Model.CreateTeamRequest](docs/CreateTeamRequest.md)
- [Model.CreateUploadRequest](docs/CreateUploadRequest.md)
- [Model.CreateUserAccessTokenRequest](docs/CreateUserAccessTokenRequest.md)
- [Model.CreateUserRequest](docs/CreateUserRequest.md)
- [Model.DataRetentionPolicy](docs/DataRetentionPolicy.md)
- [Model.DataRetentionPolicyCreate](docs/DataRetentionPolicyCreate.md)
- [Model.DataRetentionPolicyForChannel](docs/DataRetentionPolicyForChannel.md)
- [Model.DataRetentionPolicyForTeam](docs/DataRetentionPolicyForTeam.md)
- [Model.DataRetentionPolicyWithTeamAndChannelCounts](docs/DataRetentionPolicyWithTeamAndChannelCounts.md)
- [Model.DataRetentionPolicyWithTeamAndChannelIds](docs/DataRetentionPolicyWithTeamAndChannelIds.md)
- [Model.DataRetentionPolicyWithoutId](docs/DataRetentionPolicyWithoutId.md)
- [Model.DeleteGroupMembersRequest](docs/DeleteGroupMembersRequest.md)
- [Model.DisableUserAccessTokenRequest](docs/DisableUserAccessTokenRequest.md)
- [Model.Emoji](docs/Emoji.md)
- [Model.EnableUserAccessTokenRequest](docs/EnableUserAccessTokenRequest.md)
- [Model.EnvironmentConfig](docs/EnvironmentConfig.md)
- [Model.EnvironmentConfigAnalyticsSettings](docs/EnvironmentConfigAnalyticsSettings.md)
- [Model.EnvironmentConfigClusterSettings](docs/EnvironmentConfigClusterSettings.md)
- [Model.EnvironmentConfigComplianceSettings](docs/EnvironmentConfigComplianceSettings.md)
- [Model.EnvironmentConfigEmailSettings](docs/EnvironmentConfigEmailSettings.md)
- [Model.EnvironmentConfigFileSettings](docs/EnvironmentConfigFileSettings.md)
- [Model.EnvironmentConfigGitLabSettings](docs/EnvironmentConfigGitLabSettings.md)
- [Model.EnvironmentConfigLdapSettings](docs/EnvironmentConfigLdapSettings.md)
- [Model.EnvironmentConfigLocalizationSettings](docs/EnvironmentConfigLocalizationSettings.md)
- [Model.EnvironmentConfigLogSettings](docs/EnvironmentConfigLogSettings.md)
- [Model.EnvironmentConfigMetricsSettings](docs/EnvironmentConfigMetricsSettings.md)
- [Model.EnvironmentConfigNativeAppSettings](docs/EnvironmentConfigNativeAppSettings.md)
- [Model.EnvironmentConfigPasswordSettings](docs/EnvironmentConfigPasswordSettings.md)
- [Model.EnvironmentConfigRateLimitSettings](docs/EnvironmentConfigRateLimitSettings.md)
- [Model.EnvironmentConfigSamlSettings](docs/EnvironmentConfigSamlSettings.md)
- [Model.EnvironmentConfigServiceSettings](docs/EnvironmentConfigServiceSettings.md)
- [Model.EnvironmentConfigSqlSettings](docs/EnvironmentConfigSqlSettings.md)
- [Model.EnvironmentConfigSupportSettings](docs/EnvironmentConfigSupportSettings.md)
- [Model.EnvironmentConfigTeamSettings](docs/EnvironmentConfigTeamSettings.md)
- [Model.Error](docs/Error.md)
- [Model.EventTargetMapping](docs/EventTargetMapping.md)
- [Model.ExecuteCommandRequest](docs/ExecuteCommandRequest.md)
- [Model.ExpressionError](docs/ExpressionError.md)
- [Model.FileInfo](docs/FileInfo.md)
- [Model.FileInfoList](docs/FileInfoList.md)
- [Model.FilesLimits](docs/FilesLimits.md)
- [Model.GenerateMfaSecret200Response](docs/GenerateMfaSecret200Response.md)
- [Model.GenerateRemoteClusterInviteRequest](docs/GenerateRemoteClusterInviteRequest.md)
- [Model.GetCPAGroup200Response](docs/GetCPAGroup200Response.md)
- [Model.GetChecklistAutocomplete200ResponseInner](docs/GetChecklistAutocomplete200ResponseInner.md)
- [Model.GetDataRetentionPoliciesCount200Response](docs/GetDataRetentionPoliciesCount200Response.md)
- [Model.GetFileLink200Response](docs/GetFileLink200Response.md)
- [Model.GetGroupStats200Response](docs/GetGroupStats200Response.md)
- [Model.GetGroupUsers200Response](docs/GetGroupUsers200Response.md)
- [Model.GetLicenseLoadMetric200Response](docs/GetLicenseLoadMetric200Response.md)
- [Model.GetLoginType200Response](docs/GetLoginType200Response.md)
- [Model.GetLoginTypeRequest](docs/GetLoginTypeRequest.md)
- [Model.GetPlugins200Response](docs/GetPlugins200Response.md)
- [Model.GetPostsForReporting200Response](docs/GetPostsForReporting200Response.md)
- [Model.GetPostsForReporting200ResponseNextCursor](docs/GetPostsForReporting200ResponseNextCursor.md)
- [Model.GetPostsForReportingRequest](docs/GetPostsForReportingRequest.md)
- [Model.GetRedirectLocation200Response](docs/GetRedirectLocation200Response.md)
- [Model.GetSamlMetadataFromIdpRequest](docs/GetSamlMetadataFromIdpRequest.md)
- [Model.GetTeamInviteInfo200Response](docs/GetTeamInviteInfo200Response.md)
- [Model.GetUsersByGroupChannelIds200Response](docs/GetUsersByGroupChannelIds200Response.md)
- [Model.GlobalDataRetentionPolicy](docs/GlobalDataRetentionPolicy.md)
- [Model.Group](docs/Group.md)
- [Model.GroupMember](docs/GroupMember.md)
- [Model.GroupSyncableChannel](docs/GroupSyncableChannel.md)
- [Model.GroupSyncableChannels](docs/GroupSyncableChannels.md)
- [Model.GroupSyncableTeam](docs/GroupSyncableTeam.md)
- [Model.GroupSyncableTeams](docs/GroupSyncableTeams.md)
- [Model.GroupWithSchemeAdmin](docs/GroupWithSchemeAdmin.md)
- [Model.ImportTeam200Response](docs/ImportTeam200Response.md)
- [Model.IncomingWebhook](docs/IncomingWebhook.md)
- [Model.InstallMarketplacePluginRequest](docs/InstallMarketplacePluginRequest.md)
- [Model.Installation](docs/Installation.md)
- [Model.IntegrationsLimits](docs/IntegrationsLimits.md)
- [Model.IntegrityCheckResult](docs/IntegrityCheckResult.md)
- [Model.IntuneLoginRequest](docs/IntuneLoginRequest.md)
- [Model.InviteGuestsToTeamRequest](docs/InviteGuestsToTeamRequest.md)
- [Model.Invoice](docs/Invoice.md)
- [Model.InvoiceLineItem](docs/InvoiceLineItem.md)
- [Model.ItemRenameRequest](docs/ItemRenameRequest.md)
- [Model.ItemSetAssigneeRequest](docs/ItemSetAssigneeRequest.md)
- [Model.ItemSetStateRequest](docs/ItemSetStateRequest.md)
- [Model.Job](docs/Job.md)
- [Model.KnownUsers](docs/KnownUsers.md)
- [Model.LDAPGroup](docs/LDAPGroup.md)
- [Model.LDAPGroupsPaged](docs/LDAPGroupsPaged.md)
- [Model.LdapDiagnosticResult](docs/LdapDiagnosticResult.md)
- [Model.LdapDiagnosticResultSampleResultsInner](docs/LdapDiagnosticResultSampleResultsInner.md)
- [Model.LdapSettings](docs/LdapSettings.md)
- [Model.LicenseRenewalLink](docs/LicenseRenewalLink.md)
- [Model.LoginByCwsTokenRequest](docs/LoginByCwsTokenRequest.md)
- [Model.LoginRequest](docs/LoginRequest.md)
- [Model.LoginSSOCodeExchange200Response](docs/LoginSSOCodeExchange200Response.md)
- [Model.LoginSSOCodeExchangeRequest](docs/LoginSSOCodeExchangeRequest.md)
- [Model.LookupInteractiveDialog200Response](docs/LookupInteractiveDialog200Response.md)
- [Model.LookupInteractiveDialog200ResponseOptionsInner](docs/LookupInteractiveDialog200ResponseOptionsInner.md)
- [Model.LookupInteractiveDialogRequest](docs/LookupInteractiveDialogRequest.md)
- [Model.MarketplacePlugin](docs/MarketplacePlugin.md)
- [Model.MessageDescriptor](docs/MessageDescriptor.md)
- [Model.MessagesLimits](docs/MessagesLimits.md)
- [Model.MigrateAuthToLdapRequest](docs/MigrateAuthToLdapRequest.md)
- [Model.MigrateAuthToSamlRequest](docs/MigrateAuthToSamlRequest.md)
- [Model.MigrateIdLdapRequest](docs/MigrateIdLdapRequest.md)
- [Model.MoveChannelRequest](docs/MoveChannelRequest.md)
- [Model.MoveCommandRequest](docs/MoveCommandRequest.md)
- [Model.MoveThreadRequest](docs/MoveThreadRequest.md)
- [Model.MyIP200Response](docs/MyIP200Response.md)
- [Model.NewTeamMember](docs/NewTeamMember.md)
- [Model.NewTeamMembersList](docs/NewTeamMembersList.md)
- [Model.NextStageDialogRequest](docs/NextStageDialogRequest.md)
- [Model.Notice](docs/Notice.md)
- [Model.NotificationSettings](docs/NotificationSettings.md)
- [Model.OAuthApp](docs/OAuthApp.md)
- [Model.OpenGraph](docs/OpenGraph.md)
- [Model.OpenGraphArticle](docs/OpenGraphArticle.md)
- [Model.OpenGraphArticleAuthorsInner](docs/OpenGraphArticleAuthorsInner.md)
- [Model.OpenGraphAudiosInner](docs/OpenGraphAudiosInner.md)
- [Model.OpenGraphBook](docs/OpenGraphBook.md)
- [Model.OpenGraphImagesInner](docs/OpenGraphImagesInner.md)
- [Model.OpenGraphVideosInner](docs/OpenGraphVideosInner.md)
- [Model.OpenInteractiveDialogRequest](docs/OpenInteractiveDialogRequest.md)
- [Model.OpenInteractiveDialogRequestDialog](docs/OpenInteractiveDialogRequestDialog.md)
- [Model.OrderedSidebarCategories](docs/OrderedSidebarCategories.md)
- [Model.OrphanedRecord](docs/OrphanedRecord.md)
- [Model.OutgoingOAuthConnectionGetItem](docs/OutgoingOAuthConnectionGetItem.md)
- [Model.OutgoingOAuthConnectionPostItem](docs/OutgoingOAuthConnectionPostItem.md)
- [Model.OutgoingWebhook](docs/OutgoingWebhook.md)
- [Model.OwnerInfo](docs/OwnerInfo.md)
- [Model.PatchCPAFieldRequest](docs/PatchCPAFieldRequest.md)
- [Model.PatchCPAFieldRequestAttrs](docs/PatchCPAFieldRequestAttrs.md)
- [Model.PatchCPAFieldRequestAttrsOptionsInner](docs/PatchCPAFieldRequestAttrsOptionsInner.md)
- [Model.PatchCPAValuesRequestInner](docs/PatchCPAValuesRequestInner.md)
- [Model.PatchCPAValuesRequestInnerValue](docs/PatchCPAValuesRequestInnerValue.md)
- [Model.PatchChannelRequest](docs/PatchChannelRequest.md)
- [Model.PatchGroupRequest](docs/PatchGroupRequest.md)
- [Model.PatchGroupSyncableForTeamRequest](docs/PatchGroupSyncableForTeamRequest.md)
- [Model.PatchPostRequest](docs/PatchPostRequest.md)
- [Model.PatchRemoteClusterRequest](docs/PatchRemoteClusterRequest.md)
- [Model.PatchRoleRequest](docs/PatchRoleRequest.md)
- [Model.PatchSchemeRequest](docs/PatchSchemeRequest.md)
- [Model.PatchTeamRequest](docs/PatchTeamRequest.md)
- [Model.PatchUserRequest](docs/PatchUserRequest.md)
- [Model.PaymentMethod](docs/PaymentMethod.md)
- [Model.PaymentSetupIntent](docs/PaymentSetupIntent.md)
- [Model.Playbook](docs/Playbook.md)
- [Model.PlaybookAutofollows](docs/PlaybookAutofollows.md)
- [Model.PlaybookList](docs/PlaybookList.md)
- [Model.PlaybookRun](docs/PlaybookRun.md)
- [Model.PlaybookRunList](docs/PlaybookRunList.md)
- [Model.PlaybookRunMetadata](docs/PlaybookRunMetadata.md)
- [Model.PluginManifest](docs/PluginManifest.md)
- [Model.PluginManifestBackend](docs/PluginManifestBackend.md)
- [Model.PluginManifestServer](docs/PluginManifestServer.md)
- [Model.PluginManifestServerExecutables](docs/PluginManifestServerExecutables.md)
- [Model.PluginManifestWebapp](docs/PluginManifestWebapp.md)
- [Model.PluginStatus](docs/PluginStatus.md)
- [Model.Post](docs/Post.md)
- [Model.PostAcknowledgement](docs/PostAcknowledgement.md)
- [Model.PostList](docs/PostList.md)
- [Model.PostListWithSearchMatches](docs/PostListWithSearchMatches.md)
- [Model.PostLogRequest](docs/PostLogRequest.md)
- [Model.PostMetadata](docs/PostMetadata.md)
- [Model.PostMetadataEmbedsInner](docs/PostMetadataEmbedsInner.md)
- [Model.PostMetadataImagesInner](docs/PostMetadataImagesInner.md)
- [Model.PostMetadataPriority](docs/PostMetadataPriority.md)
- [Model.PostsUsage](docs/PostsUsage.md)
- [Model.Preference](docs/Preference.md)
- [Model.PreviewModalContentData](docs/PreviewModalContentData.md)
- [Model.Product](docs/Product.md)
- [Model.ProductLimits](docs/ProductLimits.md)
- [Model.PropertyField](docs/PropertyField.md)
- [Model.PropertyFieldPatch](docs/PropertyFieldPatch.md)
- [Model.PropertyFieldRequest](docs/PropertyFieldRequest.md)
- [Model.PropertyFieldRequestAttrs](docs/PropertyFieldRequestAttrs.md)
- [Model.PropertyFieldRequestAttrsOptionsInner](docs/PropertyFieldRequestAttrsOptionsInner.md)
- [Model.PropertyValue](docs/PropertyValue.md)
- [Model.PropertyValueRequest](docs/PropertyValueRequest.md)
- [Model.PublishUserTypingRequest](docs/PublishUserTypingRequest.md)
- [Model.PushNotification](docs/PushNotification.md)
- [Model.QueryExpressionParams](docs/QueryExpressionParams.md)
- [Model.Reaction](docs/Reaction.md)
- [Model.RegenCommandToken200Response](docs/RegenCommandToken200Response.md)
- [Model.RegisterTermsOfServiceActionRequest](docs/RegisterTermsOfServiceActionRequest.md)
- [Model.RelationalIntegrityCheckData](docs/RelationalIntegrityCheckData.md)
- [Model.RemoteCluster](docs/RemoteCluster.md)
- [Model.RemoteClusterInfo](docs/RemoteClusterInfo.md)
- [Model.RemoveRecentCustomStatusRequest](docs/RemoveRecentCustomStatusRequest.md)
- [Model.ReoderChecklistItemRequest](docs/ReoderChecklistItemRequest.md)
- [Model.ReorderPlaybookPropertyFieldsRequest](docs/ReorderPlaybookPropertyFieldsRequest.md)
- [Model.RequestTrialLicenseRequest](docs/RequestTrialLicenseRequest.md)
- [Model.ResetPasswordRequest](docs/ResetPasswordRequest.md)
- [Model.ResetSamlAuthDataToEmail200Response](docs/ResetSamlAuthDataToEmail200Response.md)
- [Model.ResetSamlAuthDataToEmailRequest](docs/ResetSamlAuthDataToEmailRequest.md)
- [Model.RetentionPolicyForChannelList](docs/RetentionPolicyForChannelList.md)
- [Model.RetentionPolicyForTeamList](docs/RetentionPolicyForTeamList.md)
- [Model.ReviewerSettings](docs/ReviewerSettings.md)
- [Model.RevokeSessionRequest](docs/RevokeSessionRequest.md)
- [Model.RevokeUserAccessTokenRequest](docs/RevokeUserAccessTokenRequest.md)
- [Model.RewriteMessage200Response](docs/RewriteMessage200Response.md)
- [Model.RewriteMessageRequest](docs/RewriteMessageRequest.md)
- [Model.Role](docs/Role.md)
- [Model.SamlCertificateStatus](docs/SamlCertificateStatus.md)
- [Model.ScheduledPost](docs/ScheduledPost.md)
- [Model.Scheme](docs/Scheme.md)
- [Model.SearchAllChannels200Response](docs/SearchAllChannels200Response.md)
- [Model.SearchAllChannelsRequest](docs/SearchAllChannelsRequest.md)
- [Model.SearchChannelsForRetentionPolicyRequest](docs/SearchChannelsForRetentionPolicyRequest.md)
- [Model.SearchChannelsRequest](docs/SearchChannelsRequest.md)
- [Model.SearchEmojiRequest](docs/SearchEmojiRequest.md)
- [Model.SearchGroupChannelsRequest](docs/SearchGroupChannelsRequest.md)
- [Model.SearchPostsRequest](docs/SearchPostsRequest.md)
- [Model.SearchTeams200Response](docs/SearchTeams200Response.md)
- [Model.SearchTeamsForRetentionPolicyRequest](docs/SearchTeamsForRetentionPolicyRequest.md)
- [Model.SearchTeamsRequest](docs/SearchTeamsRequest.md)
- [Model.SearchUserAccessTokensRequest](docs/SearchUserAccessTokensRequest.md)
- [Model.SearchUsersRequest](docs/SearchUsersRequest.md)
- [Model.SendPasswordResetEmailRequest](docs/SendPasswordResetEmailRequest.md)
- [Model.SendVerificationEmailRequest](docs/SendVerificationEmailRequest.md)
- [Model.ServerBusy](docs/ServerBusy.md)
- [Model.ServerLimits](docs/ServerLimits.md)
- [Model.ServicesResponse](docs/ServicesResponse.md)
- [Model.Session](docs/Session.md)
- [Model.SetPostReminderRequest](docs/SetPostReminderRequest.md)
- [Model.SharedChannel](docs/SharedChannel.md)
- [Model.SharedChannelRemote](docs/SharedChannelRemote.md)
- [Model.SidebarCategory](docs/SidebarCategory.md)
- [Model.SidebarCategoryWithChannels](docs/SidebarCategoryWithChannels.md)
- [Model.SlackAttachment](docs/SlackAttachment.md)
- [Model.SlackAttachmentField](docs/SlackAttachmentField.md)
- [Model.Status](docs/Status.md)
- [Model.StatusOK](docs/StatusOK.md)
- [Model.StatusRequest](docs/StatusRequest.md)
- [Model.StorageUsage](docs/StorageUsage.md)
- [Model.SubmitInteractiveDialogRequest](docs/SubmitInteractiveDialogRequest.md)
- [Model.SubmitPerformanceReportRequest](docs/SubmitPerformanceReportRequest.md)
- [Model.SubmitPerformanceReportRequestCountersInner](docs/SubmitPerformanceReportRequestCountersInner.md)
- [Model.SubmitPerformanceReportRequestHistogramsInner](docs/SubmitPerformanceReportRequestHistogramsInner.md)
- [Model.Subscription](docs/Subscription.md)
- [Model.SubscriptionStats](docs/SubscriptionStats.md)
- [Model.SwitchAccountType200Response](docs/SwitchAccountType200Response.md)
- [Model.SwitchAccountTypeRequest](docs/SwitchAccountTypeRequest.md)
- [Model.System](docs/System.md)
- [Model.SystemStatusResponse](docs/SystemStatusResponse.md)
- [Model.Team](docs/Team.md)
- [Model.TeamExists](docs/TeamExists.md)
- [Model.TeamMap](docs/TeamMap.md)
- [Model.TeamMember](docs/TeamMember.md)
- [Model.TeamReviewerConfig](docs/TeamReviewerConfig.md)
- [Model.TeamStats](docs/TeamStats.md)
- [Model.TeamUnread](docs/TeamUnread.md)
- [Model.TeamsLimits](docs/TeamsLimits.md)
- [Model.TermsOfService](docs/TermsOfService.md)
- [Model.TestSiteURLRequest](docs/TestSiteURLRequest.md)
- [Model.Timezone](docs/Timezone.md)
- [Model.TriggerIdReturn](docs/TriggerIdReturn.md)
- [Model.UnassignAccessControlPolicyFromChannelsRequest](docs/UnassignAccessControlPolicyFromChannelsRequest.md)
- [Model.UpdateChannelBookmarkRequest](docs/UpdateChannelBookmarkRequest.md)
- [Model.UpdateChannelBookmarkResponse](docs/UpdateChannelBookmarkResponse.md)
- [Model.UpdateChannelPrivacyRequest](docs/UpdateChannelPrivacyRequest.md)
- [Model.UpdateChannelRequest](docs/UpdateChannelRequest.md)
- [Model.UpdateCloudCustomerRequest](docs/UpdateCloudCustomerRequest.md)
- [Model.UpdateIncomingWebhookRequest](docs/UpdateIncomingWebhookRequest.md)
- [Model.UpdateJobStatusRequest](docs/UpdateJobStatusRequest.md)
- [Model.UpdateOAuthAppRequest](docs/UpdateOAuthAppRequest.md)
- [Model.UpdateOutgoingWebhookRequest](docs/UpdateOutgoingWebhookRequest.md)
- [Model.UpdatePlaybookRunRequest](docs/UpdatePlaybookRunRequest.md)
- [Model.UpdatePostRequest](docs/UpdatePostRequest.md)
- [Model.UpdateScheduledPostRequest](docs/UpdateScheduledPostRequest.md)
- [Model.UpdateTeamMemberSchemeRolesRequest](docs/UpdateTeamMemberSchemeRolesRequest.md)
- [Model.UpdateTeamPrivacyRequest](docs/UpdateTeamPrivacyRequest.md)
- [Model.UpdateTeamRequest](docs/UpdateTeamRequest.md)
- [Model.UpdateTeamSchemeRequest](docs/UpdateTeamSchemeRequest.md)
- [Model.UpdateUserActiveRequest](docs/UpdateUserActiveRequest.md)
- [Model.UpdateUserCustomStatusRequest](docs/UpdateUserCustomStatusRequest.md)
- [Model.UpdateUserMfaRequest](docs/UpdateUserMfaRequest.md)
- [Model.UpdateUserPasswordRequest](docs/UpdateUserPasswordRequest.md)
- [Model.UpdateUserRequest](docs/UpdateUserRequest.md)
- [Model.UpdateUserRolesRequest](docs/UpdateUserRolesRequest.md)
- [Model.UpdateUserStatusRequest](docs/UpdateUserStatusRequest.md)
- [Model.UpgradeToEnterpriseStatus200Response](docs/UpgradeToEnterpriseStatus200Response.md)
- [Model.UploadFile201Response](docs/UploadFile201Response.md)
- [Model.UploadSession](docs/UploadSession.md)
- [Model.User](docs/User.md)
- [Model.UserAccessToken](docs/UserAccessToken.md)
- [Model.UserAccessTokenSanitized](docs/UserAccessTokenSanitized.md)
- [Model.UserAuthData](docs/UserAuthData.md)
- [Model.UserAutocomplete](docs/UserAutocomplete.md)
- [Model.UserAutocompleteInChannel](docs/UserAutocompleteInChannel.md)
- [Model.UserAutocompleteInTeam](docs/UserAutocompleteInTeam.md)
- [Model.UserNotifyProps](docs/UserNotifyProps.md)
- [Model.UserReport](docs/UserReport.md)
- [Model.UserTermsOfService](docs/UserTermsOfService.md)
- [Model.UserThread](docs/UserThread.md)
- [Model.UserThreads](docs/UserThreads.md)
- [Model.UsersStats](docs/UsersStats.md)
- [Model.ValidateExpressionAgainstRequester200Response](docs/ValidateExpressionAgainstRequester200Response.md)
- [Model.ValidateExpressionAgainstRequesterRequest](docs/ValidateExpressionAgainstRequesterRequest.md)
- [Model.VerifyUserEmailRequest](docs/VerifyUserEmailRequest.md)
- [Model.ViewChannel200Response](docs/ViewChannel200Response.md)
- [Model.ViewChannelRequest](docs/ViewChannelRequest.md)
- [Model.VisualExpression](docs/VisualExpression.md)
- [Model.WebhookOnCreationPayload](docs/WebhookOnCreationPayload.md)
- [Model.WebhookOnStatusUpdatePayload](docs/WebhookOnStatusUpdatePayload.md)

<a id="documentation-for-authorization"></a>

## Documentation for Authorization

Authentication schemes defined for the API:
<a id="bearerAuth"></a>

### bearerAuth

- **Type**: Bearer Authentication

<a id="BearerAuth"></a>

### BearerAuth

- **Type**: Bearer Authentication

# Generating the Client

```bash
openapi-generator-cli generate \
  -i mattermost-openapi-v4.yaml \
  -g csharp \
  -o Mattermost_Net \
  --library httpclient \
  --skip-validate-spec \
  --additional-properties \
packageName=MattermostClient.Net,\
targetFramework=net9.0,\
netCoreProjectFile=true,\
nullableReferenceTypes=true
```
