# MattermostClient.Net.Api.SharedChannelsApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CanUserDirectMessage**](SharedChannelsApi.md#canuserdirectmessage) | **GET** /api/v4/sharedchannels/users/{user_id}/can_dm/{other_user_id} | Check if user can DM another user in shared channels context |
| [**GetAllSharedChannels**](SharedChannelsApi.md#getallsharedchannels) | **GET** /api/v4/sharedchannels/{team_id} | Get all shared channels for team. |
| [**GetRemoteClusterInfo**](SharedChannelsApi.md#getremoteclusterinfo) | **GET** /api/v4/sharedchannels/remote_info/{remote_id} | Get remote cluster info by ID for user. |
| [**GetSharedChannelRemotes**](SharedChannelsApi.md#getsharedchannelremotes) | **GET** /api/v4/sharedchannels/{channel_id}/remotes | Get remote clusters for a shared channel |
| [**GetSharedChannelRemotesByRemoteCluster**](SharedChannelsApi.md#getsharedchannelremotesbyremotecluster) | **GET** /api/v4/remotecluster/{remote_id}/sharedchannelremotes | Get shared channel remotes by remote cluster. |
| [**InviteRemoteClusterToChannel**](SharedChannelsApi.md#inviteremoteclustertochannel) | **POST** /api/v4/remotecluster/{remote_id}/channels/{channel_id}/invite | Invites a remote cluster to a channel. |
| [**UninviteRemoteClusterToChannel**](SharedChannelsApi.md#uninviteremoteclustertochannel) | **POST** /api/v4/remotecluster/{remote_id}/channels/{channel_id}/uninvite | Uninvites a remote cluster to a channel. |

<a id="canuserdirectmessage"></a>
# **CanUserDirectMessage**
> CanUserDirectMessage200Response CanUserDirectMessage (string userId, string otherUserId)

Check if user can DM another user in shared channels context

Checks if a user can send direct messages to another user, considering shared channel restrictions. This is specifically for shared channels where DMs require direct connections between clusters.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have permission to view the user. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using MattermostClient.Net.Api;
using MattermostClient.Net.Client;
using MattermostClient.Net.Model;

namespace Example
{
    public class CanUserDirectMessageExample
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
            var apiInstance = new SharedChannelsApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | User GUID
            var otherUserId = "otherUserId_example";  // string | Other user GUID

            try
            {
                // Check if user can DM another user in shared channels context
                CanUserDirectMessage200Response result = apiInstance.CanUserDirectMessage(userId, otherUserId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SharedChannelsApi.CanUserDirectMessage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CanUserDirectMessageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Check if user can DM another user in shared channels context
    ApiResponse<CanUserDirectMessage200Response> response = apiInstance.CanUserDirectMessageWithHttpInfo(userId, otherUserId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SharedChannelsApi.CanUserDirectMessageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | User GUID |  |
| **otherUserId** | **string** | Other user GUID |  |

### Return type

[**CanUserDirectMessage200Response**](CanUserDirectMessage200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | DM permission check successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getallsharedchannels"></a>
# **GetAllSharedChannels**
> List&lt;SharedChannel&gt; GetAllSharedChannels (string teamId, int? page = null, int? perPage = null)

Get all shared channels for team.

Get all shared channels for a team.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using MattermostClient.Net.Api;
using MattermostClient.Net.Client;
using MattermostClient.Net.Model;

namespace Example
{
    public class GetAllSharedChannelsExample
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
            var apiInstance = new SharedChannelsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | Team Id
            var page = 0;  // int? | The page to select. (optional)  (default to 0)
            var perPage = 0;  // int? | The number of sharedchannels per page. (optional)  (default to 0)

            try
            {
                // Get all shared channels for team.
                List<SharedChannel> result = apiInstance.GetAllSharedChannels(teamId, page, perPage);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SharedChannelsApi.GetAllSharedChannels: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetAllSharedChannelsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get all shared channels for team.
    ApiResponse<List<SharedChannel>> response = apiInstance.GetAllSharedChannelsWithHttpInfo(teamId, page, perPage);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SharedChannelsApi.GetAllSharedChannelsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | Team Id |  |
| **page** | **int?** | The page to select. | [optional] [default to 0] |
| **perPage** | **int?** | The number of sharedchannels per page. | [optional] [default to 0] |

### Return type

[**List&lt;SharedChannel&gt;**](SharedChannel.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Shared channels fetch successful. Result may be empty. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getremoteclusterinfo"></a>
# **GetRemoteClusterInfo**
> RemoteClusterInfo GetRemoteClusterInfo (string remoteId)

Get remote cluster info by ID for user.

Get remote cluster info based on remoteId.  __Minimum server version__: 5.50  ##### Permissions Must be authenticated and user must belong to at least one channel shared with the remote cluster. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using MattermostClient.Net.Api;
using MattermostClient.Net.Client;
using MattermostClient.Net.Model;

namespace Example
{
    public class GetRemoteClusterInfoExample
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
            var apiInstance = new SharedChannelsApi(httpClient, config, httpClientHandler);
            var remoteId = "remoteId_example";  // string | Remote Cluster GUID

            try
            {
                // Get remote cluster info by ID for user.
                RemoteClusterInfo result = apiInstance.GetRemoteClusterInfo(remoteId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SharedChannelsApi.GetRemoteClusterInfo: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetRemoteClusterInfoWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get remote cluster info by ID for user.
    ApiResponse<RemoteClusterInfo> response = apiInstance.GetRemoteClusterInfoWithHttpInfo(remoteId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SharedChannelsApi.GetRemoteClusterInfoWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **remoteId** | **string** | Remote Cluster GUID |  |

### Return type

[**RemoteClusterInfo**](RemoteClusterInfo.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Remote cluster info retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getsharedchannelremotes"></a>
# **GetSharedChannelRemotes**
> List&lt;RemoteClusterInfo&gt; GetSharedChannelRemotes (string channelId)

Get remote clusters for a shared channel

Gets the remote clusters information for a shared channel.  __Minimum server version__: 10.11  ##### Permissions Must be authenticated and have the `read_channel` permission for the channel. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using MattermostClient.Net.Api;
using MattermostClient.Net.Client;
using MattermostClient.Net.Model;

namespace Example
{
    public class GetSharedChannelRemotesExample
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
            var apiInstance = new SharedChannelsApi(httpClient, config, httpClientHandler);
            var channelId = "channelId_example";  // string | Channel GUID

            try
            {
                // Get remote clusters for a shared channel
                List<RemoteClusterInfo> result = apiInstance.GetSharedChannelRemotes(channelId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SharedChannelsApi.GetSharedChannelRemotes: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetSharedChannelRemotesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get remote clusters for a shared channel
    ApiResponse<List<RemoteClusterInfo>> response = apiInstance.GetSharedChannelRemotesWithHttpInfo(channelId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SharedChannelsApi.GetSharedChannelRemotesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **channelId** | **string** | Channel GUID |  |

### Return type

[**List&lt;RemoteClusterInfo&gt;**](RemoteClusterInfo.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Remote clusters retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getsharedchannelremotesbyremotecluster"></a>
# **GetSharedChannelRemotesByRemoteCluster**
> List&lt;SharedChannelRemote&gt; GetSharedChannelRemotesByRemoteCluster (string remoteId, bool? includeUnconfirmed = null, bool? excludeConfirmed = null, bool? excludeHome = null, bool? excludeRemote = null, bool? includeDeleted = null, int? page = null, int? perPage = null)

Get shared channel remotes by remote cluster.

Get a list of the channels shared with a given remote cluster and their status.  ##### Permissions `manage_secure_connections` 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using MattermostClient.Net.Api;
using MattermostClient.Net.Client;
using MattermostClient.Net.Model;

namespace Example
{
    public class GetSharedChannelRemotesByRemoteClusterExample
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
            var apiInstance = new SharedChannelsApi(httpClient, config, httpClientHandler);
            var remoteId = "remoteId_example";  // string | The remote cluster GUID
            var includeUnconfirmed = true;  // bool? | Include those Shared channel remotes that are unconfirmed (optional) 
            var excludeConfirmed = true;  // bool? | Show only those Shared channel remotes that are not confirmed yet (optional) 
            var excludeHome = true;  // bool? | Show only those Shared channel remotes that were shared with this server (optional) 
            var excludeRemote = true;  // bool? | Show only those Shared channel remotes that were shared from this server (optional) 
            var includeDeleted = true;  // bool? | Include those Shared channel remotes that have been deleted (optional) 
            var page = 56;  // int? | The page to select (optional) 
            var perPage = 56;  // int? | The number of shared channels per page (optional) 

            try
            {
                // Get shared channel remotes by remote cluster.
                List<SharedChannelRemote> result = apiInstance.GetSharedChannelRemotesByRemoteCluster(remoteId, includeUnconfirmed, excludeConfirmed, excludeHome, excludeRemote, includeDeleted, page, perPage);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SharedChannelsApi.GetSharedChannelRemotesByRemoteCluster: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetSharedChannelRemotesByRemoteClusterWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get shared channel remotes by remote cluster.
    ApiResponse<List<SharedChannelRemote>> response = apiInstance.GetSharedChannelRemotesByRemoteClusterWithHttpInfo(remoteId, includeUnconfirmed, excludeConfirmed, excludeHome, excludeRemote, includeDeleted, page, perPage);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SharedChannelsApi.GetSharedChannelRemotesByRemoteClusterWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **remoteId** | **string** | The remote cluster GUID |  |
| **includeUnconfirmed** | **bool?** | Include those Shared channel remotes that are unconfirmed | [optional]  |
| **excludeConfirmed** | **bool?** | Show only those Shared channel remotes that are not confirmed yet | [optional]  |
| **excludeHome** | **bool?** | Show only those Shared channel remotes that were shared with this server | [optional]  |
| **excludeRemote** | **bool?** | Show only those Shared channel remotes that were shared from this server | [optional]  |
| **includeDeleted** | **bool?** | Include those Shared channel remotes that have been deleted | [optional]  |
| **page** | **int?** | The page to select | [optional]  |
| **perPage** | **int?** | The number of shared channels per page | [optional]  |

### Return type

[**List&lt;SharedChannelRemote&gt;**](SharedChannelRemote.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Shared channel remotes fetch successful. Result might be empty. |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="inviteremoteclustertochannel"></a>
# **InviteRemoteClusterToChannel**
> StatusOK InviteRemoteClusterToChannel (string remoteId, string channelId)

Invites a remote cluster to a channel.

Invites a remote cluster to a channel, sharing the channel if needed. If the remote cluster was already invited to the channel, calling this endpoint will have no effect.  ##### Permissions `manage_shared_channels` 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using MattermostClient.Net.Api;
using MattermostClient.Net.Client;
using MattermostClient.Net.Model;

namespace Example
{
    public class InviteRemoteClusterToChannelExample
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
            var apiInstance = new SharedChannelsApi(httpClient, config, httpClientHandler);
            var remoteId = "remoteId_example";  // string | The remote cluster GUID
            var channelId = "channelId_example";  // string | The channel GUID to invite the remote cluster to

            try
            {
                // Invites a remote cluster to a channel.
                StatusOK result = apiInstance.InviteRemoteClusterToChannel(remoteId, channelId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SharedChannelsApi.InviteRemoteClusterToChannel: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the InviteRemoteClusterToChannelWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Invites a remote cluster to a channel.
    ApiResponse<StatusOK> response = apiInstance.InviteRemoteClusterToChannelWithHttpInfo(remoteId, channelId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SharedChannelsApi.InviteRemoteClusterToChannelWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **remoteId** | **string** | The remote cluster GUID |  |
| **channelId** | **string** | The channel GUID to invite the remote cluster to |  |

### Return type

[**StatusOK**](StatusOK.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Remote cluster invited successfully |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="uninviteremoteclustertochannel"></a>
# **UninviteRemoteClusterToChannel**
> StatusOK UninviteRemoteClusterToChannel (string remoteId, string channelId)

Uninvites a remote cluster to a channel.

Stops sharing a channel with a remote cluster. If the channel was not shared with the remote, calling this endpoint will have no effect.  ##### Permissions `manage_shared_channels` 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using MattermostClient.Net.Api;
using MattermostClient.Net.Client;
using MattermostClient.Net.Model;

namespace Example
{
    public class UninviteRemoteClusterToChannelExample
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
            var apiInstance = new SharedChannelsApi(httpClient, config, httpClientHandler);
            var remoteId = "remoteId_example";  // string | The remote cluster GUID
            var channelId = "channelId_example";  // string | The channel GUID to uninvite the remote cluster to

            try
            {
                // Uninvites a remote cluster to a channel.
                StatusOK result = apiInstance.UninviteRemoteClusterToChannel(remoteId, channelId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SharedChannelsApi.UninviteRemoteClusterToChannel: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UninviteRemoteClusterToChannelWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Uninvites a remote cluster to a channel.
    ApiResponse<StatusOK> response = apiInstance.UninviteRemoteClusterToChannelWithHttpInfo(remoteId, channelId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SharedChannelsApi.UninviteRemoteClusterToChannelWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **remoteId** | **string** | The remote cluster GUID |  |
| **channelId** | **string** | The channel GUID to uninvite the remote cluster to |  |

### Return type

[**StatusOK**](StatusOK.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Remote cluster uninvited successfully |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

