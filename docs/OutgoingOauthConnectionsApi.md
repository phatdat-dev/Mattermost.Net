# MattermostClient.Net.Api.OutgoingOauthConnectionsApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CreateOutgoingOAuthConnection**](OutgoingOauthConnectionsApi.md#createoutgoingoauthconnection) | **POST** /api/v4/oauth/outgoing_connections | Create a connection |
| [**DeleteOutgoingOAuthConnection**](OutgoingOauthConnectionsApi.md#deleteoutgoingoauthconnection) | **DELETE** /api/v4/oauth/outgoing_connections/{connection_id} | Delete a connection |
| [**GetOutgoingOAuthConnection**](OutgoingOauthConnectionsApi.md#getoutgoingoauthconnection) | **GET** /api/v4/oauth/outgoing_connections/{connection_id} | Get a connection |
| [**ListOutgoingOAuthConnections**](OutgoingOauthConnectionsApi.md#listoutgoingoauthconnections) | **GET** /api/v4/oauth/outgoing_connections | List all connections |
| [**UpdateOutgoingOAuthConnection**](OutgoingOauthConnectionsApi.md#updateoutgoingoauthconnection) | **PUT** /api/v4/oauth/outgoing_connections/{connection_id} | Update a connection |
| [**ValidateOutgoingOAuthConnection**](OutgoingOauthConnectionsApi.md#validateoutgoingoauthconnection) | **POST** /api/v4/oauth/outgoing_connections/validate | Validate a connection configuration |

<a id="createoutgoingoauthconnection"></a>
# **CreateOutgoingOAuthConnection**
> OutgoingOAuthConnectionGetItem CreateOutgoingOAuthConnection (string teamId, OutgoingOAuthConnectionPostItem? outgoingOAuthConnectionPostItem = null)

Create a connection

Create an outgoing OAuth connection. __Minimum server version__: 9.6 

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
    public class CreateOutgoingOAuthConnectionExample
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
            var apiInstance = new OutgoingOauthConnectionsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | Current Team ID in integrations backstage
            var outgoingOAuthConnectionPostItem = new OutgoingOAuthConnectionPostItem?(); // OutgoingOAuthConnectionPostItem? | Outgoing OAuth connection to create (optional) 

            try
            {
                // Create a connection
                OutgoingOAuthConnectionGetItem result = apiInstance.CreateOutgoingOAuthConnection(teamId, outgoingOAuthConnectionPostItem);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OutgoingOauthConnectionsApi.CreateOutgoingOAuthConnection: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateOutgoingOAuthConnectionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a connection
    ApiResponse<OutgoingOAuthConnectionGetItem> response = apiInstance.CreateOutgoingOAuthConnectionWithHttpInfo(teamId, outgoingOAuthConnectionPostItem);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OutgoingOauthConnectionsApi.CreateOutgoingOAuthConnectionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | Current Team ID in integrations backstage |  |
| **outgoingOAuthConnectionPostItem** | [**OutgoingOAuthConnectionPostItem?**](OutgoingOAuthConnectionPostItem?.md) | Outgoing OAuth connection to create | [optional]  |

### Return type

[**OutgoingOAuthConnectionGetItem**](OutgoingOAuthConnectionGetItem.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Successfully created outgoing OAuth connection |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deleteoutgoingoauthconnection"></a>
# **DeleteOutgoingOAuthConnection**
> void DeleteOutgoingOAuthConnection (string teamId)

Delete a connection

Delete an outgoing OAuth connection. __Minimum server version__: 9.6 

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
    public class DeleteOutgoingOAuthConnectionExample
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
            var apiInstance = new OutgoingOauthConnectionsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | Current Team ID in integrations backstage

            try
            {
                // Delete a connection
                apiInstance.DeleteOutgoingOAuthConnection(teamId);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OutgoingOauthConnectionsApi.DeleteOutgoingOAuthConnection: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteOutgoingOAuthConnectionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a connection
    apiInstance.DeleteOutgoingOAuthConnectionWithHttpInfo(teamId);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OutgoingOauthConnectionsApi.DeleteOutgoingOAuthConnectionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | Current Team ID in integrations backstage |  |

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
| **200** | Successfully deleted outgoing OAuth connection |  -  |
| **401** | No access token provided |  -  |
| **404** | Resource not found |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getoutgoingoauthconnection"></a>
# **GetOutgoingOAuthConnection**
> OutgoingOAuthConnectionGetItem GetOutgoingOAuthConnection (string teamId)

Get a connection

Retrieve an outgoing OAuth connection. __Minimum server version__: 9.6 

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
    public class GetOutgoingOAuthConnectionExample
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
            var apiInstance = new OutgoingOauthConnectionsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | Current Team ID in integrations backstage

            try
            {
                // Get a connection
                OutgoingOAuthConnectionGetItem result = apiInstance.GetOutgoingOAuthConnection(teamId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OutgoingOauthConnectionsApi.GetOutgoingOAuthConnection: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetOutgoingOAuthConnectionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a connection
    ApiResponse<OutgoingOAuthConnectionGetItem> response = apiInstance.GetOutgoingOAuthConnectionWithHttpInfo(teamId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OutgoingOauthConnectionsApi.GetOutgoingOAuthConnectionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | Current Team ID in integrations backstage |  |

### Return type

[**OutgoingOAuthConnectionGetItem**](OutgoingOAuthConnectionGetItem.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Successfully fetched outgoing OAuth connection |  -  |
| **401** | No access token provided |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listoutgoingoauthconnections"></a>
# **ListOutgoingOAuthConnections**
> List&lt;OutgoingOAuthConnectionGetItem&gt; ListOutgoingOAuthConnections (string teamId)

List all connections

List all outgoing OAuth connections. __Minimum server version__: 9.6 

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
    public class ListOutgoingOAuthConnectionsExample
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
            var apiInstance = new OutgoingOauthConnectionsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | Current Team ID in integrations backstage

            try
            {
                // List all connections
                List<OutgoingOAuthConnectionGetItem> result = apiInstance.ListOutgoingOAuthConnections(teamId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OutgoingOauthConnectionsApi.ListOutgoingOAuthConnections: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListOutgoingOAuthConnectionsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List all connections
    ApiResponse<List<OutgoingOAuthConnectionGetItem>> response = apiInstance.ListOutgoingOAuthConnectionsWithHttpInfo(teamId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OutgoingOauthConnectionsApi.ListOutgoingOAuthConnectionsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | Current Team ID in integrations backstage |  |

### Return type

[**List&lt;OutgoingOAuthConnectionGetItem&gt;**](OutgoingOAuthConnectionGetItem.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Successfully fetched outgoing OAuth connections |  -  |
| **401** | No access token provided |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updateoutgoingoauthconnection"></a>
# **UpdateOutgoingOAuthConnection**
> OutgoingOAuthConnectionGetItem UpdateOutgoingOAuthConnection (string teamId, OutgoingOAuthConnectionPostItem? outgoingOAuthConnectionPostItem = null)

Update a connection

Update an outgoing OAuth connection. __Minimum server version__: 9.6 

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
    public class UpdateOutgoingOAuthConnectionExample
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
            var apiInstance = new OutgoingOauthConnectionsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | Current Team ID in integrations backstage
            var outgoingOAuthConnectionPostItem = new OutgoingOAuthConnectionPostItem?(); // OutgoingOAuthConnectionPostItem? | Outgoing OAuth connection to update (optional) 

            try
            {
                // Update a connection
                OutgoingOAuthConnectionGetItem result = apiInstance.UpdateOutgoingOAuthConnection(teamId, outgoingOAuthConnectionPostItem);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OutgoingOauthConnectionsApi.UpdateOutgoingOAuthConnection: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateOutgoingOAuthConnectionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update a connection
    ApiResponse<OutgoingOAuthConnectionGetItem> response = apiInstance.UpdateOutgoingOAuthConnectionWithHttpInfo(teamId, outgoingOAuthConnectionPostItem);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OutgoingOauthConnectionsApi.UpdateOutgoingOAuthConnectionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | Current Team ID in integrations backstage |  |
| **outgoingOAuthConnectionPostItem** | [**OutgoingOAuthConnectionPostItem?**](OutgoingOAuthConnectionPostItem?.md) | Outgoing OAuth connection to update | [optional]  |

### Return type

[**OutgoingOAuthConnectionGetItem**](OutgoingOAuthConnectionGetItem.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Successfully updated outgoing OAuth connection |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **404** | Resource not found |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="validateoutgoingoauthconnection"></a>
# **ValidateOutgoingOAuthConnection**
> void ValidateOutgoingOAuthConnection (string teamId, OutgoingOAuthConnectionPostItem? outgoingOAuthConnectionPostItem = null)

Validate a connection configuration

Validate an outgoing OAuth connection. If an id is provided in the payload, and no client secret is provided, then the stored client secret is implicitly used for the validation. __Minimum server version__: 9.6 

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
    public class ValidateOutgoingOAuthConnectionExample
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
            var apiInstance = new OutgoingOauthConnectionsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | Current Team ID in integrations backstage
            var outgoingOAuthConnectionPostItem = new OutgoingOAuthConnectionPostItem?(); // OutgoingOAuthConnectionPostItem? | Outgoing OAuth connection to validate (optional) 

            try
            {
                // Validate a connection configuration
                apiInstance.ValidateOutgoingOAuthConnection(teamId, outgoingOAuthConnectionPostItem);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OutgoingOauthConnectionsApi.ValidateOutgoingOAuthConnection: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ValidateOutgoingOAuthConnectionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Validate a connection configuration
    apiInstance.ValidateOutgoingOAuthConnectionWithHttpInfo(teamId, outgoingOAuthConnectionPostItem);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OutgoingOauthConnectionsApi.ValidateOutgoingOAuthConnectionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | Current Team ID in integrations backstage |  |
| **outgoingOAuthConnectionPostItem** | [**OutgoingOAuthConnectionPostItem?**](OutgoingOAuthConnectionPostItem?.md) | Outgoing OAuth connection to validate | [optional]  |

### Return type

void (empty response body)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The connection configuration is valid. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **404** | Resource not found |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |
| **502** | Bad gateway |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

