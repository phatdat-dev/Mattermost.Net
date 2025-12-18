# MattermostClient.Net.Api.RemoteClustersApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**AcceptRemoteClusterInvite**](RemoteClustersApi.md#acceptremoteclusterinvite) | **POST** /api/v4/remotecluster/accept_invite | Accept a remote cluster invite code. |
| [**CreateRemoteCluster**](RemoteClustersApi.md#createremotecluster) | **POST** /api/v4/remotecluster | Create a new remote cluster. |
| [**DeleteRemoteCluster**](RemoteClustersApi.md#deleteremotecluster) | **DELETE** /api/v4/remotecluster/{remote_id} | Delete a remote cluster. |
| [**GenerateRemoteClusterInvite**](RemoteClustersApi.md#generateremoteclusterinvite) | **POST** /api/v4/remotecluster/{remote_id}/generate_invite | Generate invite code. |
| [**GetRemoteCluster**](RemoteClustersApi.md#getremotecluster) | **GET** /api/v4/remotecluster/{remote_id} | Get a remote cluster. |
| [**GetRemoteClusters**](RemoteClustersApi.md#getremoteclusters) | **GET** /api/v4/remotecluster | Get a list of remote clusters. |
| [**PatchRemoteCluster**](RemoteClustersApi.md#patchremotecluster) | **PATCH** /api/v4/remotecluster/{remote_id} | Patch a remote cluster. |

<a id="acceptremoteclusterinvite"></a>
# **AcceptRemoteClusterInvite**
> RemoteCluster AcceptRemoteClusterInvite (AcceptRemoteClusterInviteRequest? acceptRemoteClusterInviteRequest = null)

Accept a remote cluster invite code.

Accepts a remote cluster invite code.  ##### Permissions `manage_secure_connections` 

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
    public class AcceptRemoteClusterInviteExample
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
            var apiInstance = new RemoteClustersApi(httpClient, config, httpClientHandler);
            var acceptRemoteClusterInviteRequest = new AcceptRemoteClusterInviteRequest?(); // AcceptRemoteClusterInviteRequest? |  (optional) 

            try
            {
                // Accept a remote cluster invite code.
                RemoteCluster result = apiInstance.AcceptRemoteClusterInvite(acceptRemoteClusterInviteRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling RemoteClustersApi.AcceptRemoteClusterInvite: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the AcceptRemoteClusterInviteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Accept a remote cluster invite code.
    ApiResponse<RemoteCluster> response = apiInstance.AcceptRemoteClusterInviteWithHttpInfo(acceptRemoteClusterInviteRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling RemoteClustersApi.AcceptRemoteClusterInviteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **acceptRemoteClusterInviteRequest** | [**AcceptRemoteClusterInviteRequest?**](AcceptRemoteClusterInviteRequest?.md) |  | [optional]  |

### Return type

[**RemoteCluster**](RemoteCluster.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Invite successfully accepted |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createremotecluster"></a>
# **CreateRemoteCluster**
> CreateRemoteCluster201Response CreateRemoteCluster (CreateRemoteClusterRequest? createRemoteClusterRequest = null)

Create a new remote cluster.

Create a new remote cluster and generate an invite code.  ##### Permissions `manage_secure_connections` 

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
    public class CreateRemoteClusterExample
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
            var apiInstance = new RemoteClustersApi(httpClient, config, httpClientHandler);
            var createRemoteClusterRequest = new CreateRemoteClusterRequest?(); // CreateRemoteClusterRequest? |  (optional) 

            try
            {
                // Create a new remote cluster.
                CreateRemoteCluster201Response result = apiInstance.CreateRemoteCluster(createRemoteClusterRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling RemoteClustersApi.CreateRemoteCluster: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateRemoteClusterWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a new remote cluster.
    ApiResponse<CreateRemoteCluster201Response> response = apiInstance.CreateRemoteClusterWithHttpInfo(createRemoteClusterRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling RemoteClustersApi.CreateRemoteClusterWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createRemoteClusterRequest** | [**CreateRemoteClusterRequest?**](CreateRemoteClusterRequest?.md) |  | [optional]  |

### Return type

[**CreateRemoteCluster201Response**](CreateRemoteCluster201Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Remote cluster creation successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deleteremotecluster"></a>
# **DeleteRemoteCluster**
> void DeleteRemoteCluster (string remoteId)

Delete a remote cluster.

Deletes a Remote Cluster.  ##### Permissions `manage_secure_connections` 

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
    public class DeleteRemoteClusterExample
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
            var apiInstance = new RemoteClustersApi(httpClient, config, httpClientHandler);
            var remoteId = "remoteId_example";  // string | Remote Cluster GUID

            try
            {
                // Delete a remote cluster.
                apiInstance.DeleteRemoteCluster(remoteId);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling RemoteClustersApi.DeleteRemoteCluster: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteRemoteClusterWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a remote cluster.
    apiInstance.DeleteRemoteClusterWithHttpInfo(remoteId);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling RemoteClustersApi.DeleteRemoteClusterWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **remoteId** | **string** | Remote Cluster GUID |  |

### Return type

void (empty response body)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **204** | Remote Cluster deletion successful |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="generateremoteclusterinvite"></a>
# **GenerateRemoteClusterInvite**
> string GenerateRemoteClusterInvite (GenerateRemoteClusterInviteRequest? generateRemoteClusterInviteRequest = null)

Generate invite code.

Generates an invite code for a given remote cluster.  ##### Permissions `manage_secure_connections` 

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
    public class GenerateRemoteClusterInviteExample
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
            var apiInstance = new RemoteClustersApi(httpClient, config, httpClientHandler);
            var generateRemoteClusterInviteRequest = new GenerateRemoteClusterInviteRequest?(); // GenerateRemoteClusterInviteRequest? |  (optional) 

            try
            {
                // Generate invite code.
                string result = apiInstance.GenerateRemoteClusterInvite(generateRemoteClusterInviteRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling RemoteClustersApi.GenerateRemoteClusterInvite: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GenerateRemoteClusterInviteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Generate invite code.
    ApiResponse<string> response = apiInstance.GenerateRemoteClusterInviteWithHttpInfo(generateRemoteClusterInviteRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling RemoteClustersApi.GenerateRemoteClusterInviteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **generateRemoteClusterInviteRequest** | [**GenerateRemoteClusterInviteRequest?**](GenerateRemoteClusterInviteRequest?.md) |  | [optional]  |

### Return type

**string**

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Invite code generated |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getremotecluster"></a>
# **GetRemoteCluster**
> RemoteCluster GetRemoteCluster (string remoteId)

Get a remote cluster.

Get the Remote Cluster details from the provided id string.  ##### Permissions `manage_secure_connections` 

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
    public class GetRemoteClusterExample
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
            var apiInstance = new RemoteClustersApi(httpClient, config, httpClientHandler);
            var remoteId = "remoteId_example";  // string | Remote Cluster GUID

            try
            {
                // Get a remote cluster.
                RemoteCluster result = apiInstance.GetRemoteCluster(remoteId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling RemoteClustersApi.GetRemoteCluster: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetRemoteClusterWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a remote cluster.
    ApiResponse<RemoteCluster> response = apiInstance.GetRemoteClusterWithHttpInfo(remoteId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling RemoteClustersApi.GetRemoteClusterWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **remoteId** | **string** | Remote Cluster GUID |  |

### Return type

[**RemoteCluster**](RemoteCluster.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Remote Cluster retrieval successful |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getremoteclusters"></a>
# **GetRemoteClusters**
> List&lt;RemoteCluster&gt; GetRemoteClusters (int? page = null, int? perPage = null, bool? excludeOffline = null, string? inChannel = null, string? notInChannel = null, bool? onlyConfirmed = null, bool? onlyPlugins = null, bool? excludePlugins = null, bool? includeDeleted = null)

Get a list of remote clusters.

Get a list of remote clusters.  ##### Permissions `manage_secure_connections` 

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
    public class GetRemoteClustersExample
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
            var apiInstance = new RemoteClustersApi(httpClient, config, httpClientHandler);
            var page = 56;  // int? | The page to select (optional) 
            var perPage = 56;  // int? | The number of remote clusters per page (optional) 
            var excludeOffline = true;  // bool? | Exclude offline remote clusters (optional) 
            var inChannel = "inChannel_example";  // string? | Select remote clusters in channel (optional) 
            var notInChannel = "notInChannel_example";  // string? | Select remote clusters not in this channel (optional) 
            var onlyConfirmed = true;  // bool? | Select only remote clusters already confirmed (optional) 
            var onlyPlugins = true;  // bool? | Select only remote clusters that belong to a plugin (optional) 
            var excludePlugins = true;  // bool? | Select only remote clusters that don't belong to a plugin (optional) 
            var includeDeleted = true;  // bool? | Include those remote clusters that have been deleted (optional) 

            try
            {
                // Get a list of remote clusters.
                List<RemoteCluster> result = apiInstance.GetRemoteClusters(page, perPage, excludeOffline, inChannel, notInChannel, onlyConfirmed, onlyPlugins, excludePlugins, includeDeleted);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling RemoteClustersApi.GetRemoteClusters: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetRemoteClustersWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a list of remote clusters.
    ApiResponse<List<RemoteCluster>> response = apiInstance.GetRemoteClustersWithHttpInfo(page, perPage, excludeOffline, inChannel, notInChannel, onlyConfirmed, onlyPlugins, excludePlugins, includeDeleted);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling RemoteClustersApi.GetRemoteClustersWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **page** | **int?** | The page to select | [optional]  |
| **perPage** | **int?** | The number of remote clusters per page | [optional]  |
| **excludeOffline** | **bool?** | Exclude offline remote clusters | [optional]  |
| **inChannel** | **string?** | Select remote clusters in channel | [optional]  |
| **notInChannel** | **string?** | Select remote clusters not in this channel | [optional]  |
| **onlyConfirmed** | **bool?** | Select only remote clusters already confirmed | [optional]  |
| **onlyPlugins** | **bool?** | Select only remote clusters that belong to a plugin | [optional]  |
| **excludePlugins** | **bool?** | Select only remote clusters that don&#39;t belong to a plugin | [optional]  |
| **includeDeleted** | **bool?** | Include those remote clusters that have been deleted | [optional]  |

### Return type

[**List&lt;RemoteCluster&gt;**](RemoteCluster.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Remote clusters fetch successful. Result might be empty. |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="patchremotecluster"></a>
# **PatchRemoteCluster**
> RemoteCluster PatchRemoteCluster (string remoteId, PatchRemoteClusterRequest? patchRemoteClusterRequest = null)

Patch a remote cluster.

Partially update a Remote Cluster by providing only the fields you want to update. Ommited fields will not be updated.  ##### Permissions `manage_secure_connections` 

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
    public class PatchRemoteClusterExample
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
            var apiInstance = new RemoteClustersApi(httpClient, config, httpClientHandler);
            var remoteId = "remoteId_example";  // string | Remote Cluster GUID
            var patchRemoteClusterRequest = new PatchRemoteClusterRequest?(); // PatchRemoteClusterRequest? |  (optional) 

            try
            {
                // Patch a remote cluster.
                RemoteCluster result = apiInstance.PatchRemoteCluster(remoteId, patchRemoteClusterRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling RemoteClustersApi.PatchRemoteCluster: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PatchRemoteClusterWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Patch a remote cluster.
    ApiResponse<RemoteCluster> response = apiInstance.PatchRemoteClusterWithHttpInfo(remoteId, patchRemoteClusterRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling RemoteClustersApi.PatchRemoteClusterWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **remoteId** | **string** | Remote Cluster GUID |  |
| **patchRemoteClusterRequest** | [**PatchRemoteClusterRequest?**](PatchRemoteClusterRequest?.md) |  | [optional]  |

### Return type

[**RemoteCluster**](RemoteCluster.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Remote Cluster patch successful |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

