# MattermostClient.Net.Api.BookmarksApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CreateChannelBookmark**](BookmarksApi.md#createchannelbookmark) | **POST** /api/v4/channels/{channel_id}/bookmarks | Create channel bookmark |
| [**DeleteChannelBookmark**](BookmarksApi.md#deletechannelbookmark) | **DELETE** /api/v4/channels/{channel_id}/bookmarks/{bookmark_id} | Delete channel bookmark |
| [**ListChannelBookmarksForChannel**](BookmarksApi.md#listchannelbookmarksforchannel) | **GET** /api/v4/channels/{channel_id}/bookmarks | Get channel bookmarks for Channel |
| [**UpdateChannelBookmark**](BookmarksApi.md#updatechannelbookmark) | **PATCH** /api/v4/channels/{channel_id}/bookmarks/{bookmark_id} | Update channel bookmark |
| [**UpdateChannelBookmarkSortOrder**](BookmarksApi.md#updatechannelbookmarksortorder) | **POST** /api/v4/channels/{channel_id}/bookmarks/{bookmark_id}/sort_order | Update channel bookmark&#39;s order |

<a id="createchannelbookmark"></a>
# **CreateChannelBookmark**
> ChannelBookmarkWithFileInfo CreateChannelBookmark (string channelId, CreateChannelBookmarkRequest createChannelBookmarkRequest)

Create channel bookmark

Creates a new channel bookmark for this channel.  __Minimum server version__: 9.5  ##### Permissions Must have the `add_bookmark_public_channel` or `add_bookmark_private_channel` depending on the channel type. If the channel is a DM or GM, must be a non-guest member. 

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
    public class CreateChannelBookmarkExample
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
            var apiInstance = new BookmarksApi(httpClient, config, httpClientHandler);
            var channelId = "channelId_example";  // string | Channel GUID
            var createChannelBookmarkRequest = new CreateChannelBookmarkRequest(); // CreateChannelBookmarkRequest | Channel Bookmark object to be created

            try
            {
                // Create channel bookmark
                ChannelBookmarkWithFileInfo result = apiInstance.CreateChannelBookmark(channelId, createChannelBookmarkRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BookmarksApi.CreateChannelBookmark: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateChannelBookmarkWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create channel bookmark
    ApiResponse<ChannelBookmarkWithFileInfo> response = apiInstance.CreateChannelBookmarkWithHttpInfo(channelId, createChannelBookmarkRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BookmarksApi.CreateChannelBookmarkWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **channelId** | **string** | Channel GUID |  |
| **createChannelBookmarkRequest** | [**CreateChannelBookmarkRequest**](CreateChannelBookmarkRequest.md) | Channel Bookmark object to be created |  |

### Return type

[**ChannelBookmarkWithFileInfo**](ChannelBookmarkWithFileInfo.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Channel Bookmark creation successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletechannelbookmark"></a>
# **DeleteChannelBookmark**
> ChannelBookmarkWithFileInfo DeleteChannelBookmark (string channelId, string bookmarkId)

Delete channel bookmark

Archives a channel bookmark. This will set the `deleteAt` to the current timestamp in the database.  __Minimum server version__: 9.5  ##### Permissions Must have the `delete_bookmark_public_channel` or `delete_bookmark_private_channel` depending on the channel type. If the channel is a DM or GM, must be a non-guest member. 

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
    public class DeleteChannelBookmarkExample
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
            var apiInstance = new BookmarksApi(httpClient, config, httpClientHandler);
            var channelId = "channelId_example";  // string | Channel GUID
            var bookmarkId = "bookmarkId_example";  // string | Bookmark GUID

            try
            {
                // Delete channel bookmark
                ChannelBookmarkWithFileInfo result = apiInstance.DeleteChannelBookmark(channelId, bookmarkId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BookmarksApi.DeleteChannelBookmark: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteChannelBookmarkWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete channel bookmark
    ApiResponse<ChannelBookmarkWithFileInfo> response = apiInstance.DeleteChannelBookmarkWithHttpInfo(channelId, bookmarkId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BookmarksApi.DeleteChannelBookmarkWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **channelId** | **string** | Channel GUID |  |
| **bookmarkId** | **string** | Bookmark GUID |  |

### Return type

[**ChannelBookmarkWithFileInfo**](ChannelBookmarkWithFileInfo.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Channel Bookmark deletion successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listchannelbookmarksforchannel"></a>
# **ListChannelBookmarksForChannel**
> List&lt;ChannelBookmarkWithFileInfo&gt; ListChannelBookmarksForChannel (string channelId, decimal? bookmarksSince = null)

Get channel bookmarks for Channel

__Minimum server version__: 9.5 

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
    public class ListChannelBookmarksForChannelExample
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
            var apiInstance = new BookmarksApi(httpClient, config, httpClientHandler);
            var channelId = "channelId_example";  // string | Channel GUID
            var bookmarksSince = 8.14D;  // decimal? | Timestamp to filter the bookmarks with. If set, the endpoint returns bookmarks that have been added, updated or deleted since its value  (optional) 

            try
            {
                // Get channel bookmarks for Channel
                List<ChannelBookmarkWithFileInfo> result = apiInstance.ListChannelBookmarksForChannel(channelId, bookmarksSince);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BookmarksApi.ListChannelBookmarksForChannel: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListChannelBookmarksForChannelWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get channel bookmarks for Channel
    ApiResponse<List<ChannelBookmarkWithFileInfo>> response = apiInstance.ListChannelBookmarksForChannelWithHttpInfo(channelId, bookmarksSince);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BookmarksApi.ListChannelBookmarksForChannelWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **channelId** | **string** | Channel GUID |  |
| **bookmarksSince** | **decimal?** | Timestamp to filter the bookmarks with. If set, the endpoint returns bookmarks that have been added, updated or deleted since its value  | [optional]  |

### Return type

[**List&lt;ChannelBookmarkWithFileInfo&gt;**](ChannelBookmarkWithFileInfo.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Channel Bookmarks retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updatechannelbookmark"></a>
# **UpdateChannelBookmark**
> UpdateChannelBookmarkResponse UpdateChannelBookmark (string channelId, string bookmarkId, UpdateChannelBookmarkRequest updateChannelBookmarkRequest)

Update channel bookmark

Partially update a channel bookmark by providing only the fields you want to update. Ommited fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  __Minimum server version__: 9.5  ##### Permissions Must have the `edit_bookmark_public_channel` or `edit_bookmark_private_channel` depending on the channel type. If the channel is a DM or GM, must be a non-guest member. 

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
    public class UpdateChannelBookmarkExample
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
            var apiInstance = new BookmarksApi(httpClient, config, httpClientHandler);
            var channelId = "channelId_example";  // string | Channel GUID
            var bookmarkId = "bookmarkId_example";  // string | Bookmark GUID
            var updateChannelBookmarkRequest = new UpdateChannelBookmarkRequest(); // UpdateChannelBookmarkRequest | Channel Bookmark object to be updated

            try
            {
                // Update channel bookmark
                UpdateChannelBookmarkResponse result = apiInstance.UpdateChannelBookmark(channelId, bookmarkId, updateChannelBookmarkRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BookmarksApi.UpdateChannelBookmark: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateChannelBookmarkWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update channel bookmark
    ApiResponse<UpdateChannelBookmarkResponse> response = apiInstance.UpdateChannelBookmarkWithHttpInfo(channelId, bookmarkId, updateChannelBookmarkRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BookmarksApi.UpdateChannelBookmarkWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **channelId** | **string** | Channel GUID |  |
| **bookmarkId** | **string** | Bookmark GUID |  |
| **updateChannelBookmarkRequest** | [**UpdateChannelBookmarkRequest**](UpdateChannelBookmarkRequest.md) | Channel Bookmark object to be updated |  |

### Return type

[**UpdateChannelBookmarkResponse**](UpdateChannelBookmarkResponse.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Channel Bookmark update successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updatechannelbookmarksortorder"></a>
# **UpdateChannelBookmarkSortOrder**
> List&lt;ChannelBookmarkWithFileInfo&gt; UpdateChannelBookmarkSortOrder (string channelId, string bookmarkId, decimal? body = null)

Update channel bookmark's order

Updates the order of a channel bookmark, setting its new order from the parameters and updating the rest of the bookmarks of the channel to accomodate for this change.  __Minimum server version__: 9.5  ##### Permissions Must have the `order_bookmark_public_channel` or `order_bookmark_private_channel` depending on the channel type. If the channel is a DM or GM, must be a non-guest member. 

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
    public class UpdateChannelBookmarkSortOrderExample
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
            var apiInstance = new BookmarksApi(httpClient, config, httpClientHandler);
            var channelId = "channelId_example";  // string | Channel GUID
            var bookmarkId = "bookmarkId_example";  // string | Bookmark GUID
            var body = 8.14D;  // decimal? |  (optional) 

            try
            {
                // Update channel bookmark's order
                List<ChannelBookmarkWithFileInfo> result = apiInstance.UpdateChannelBookmarkSortOrder(channelId, bookmarkId, body);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BookmarksApi.UpdateChannelBookmarkSortOrder: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateChannelBookmarkSortOrderWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update channel bookmark's order
    ApiResponse<List<ChannelBookmarkWithFileInfo>> response = apiInstance.UpdateChannelBookmarkSortOrderWithHttpInfo(channelId, bookmarkId, body);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BookmarksApi.UpdateChannelBookmarkSortOrderWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **channelId** | **string** | Channel GUID |  |
| **bookmarkId** | **string** | Bookmark GUID |  |
| **body** | **decimal?** |  | [optional]  |

### Return type

[**List&lt;ChannelBookmarkWithFileInfo&gt;**](ChannelBookmarkWithFileInfo.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Channel Bookmark Sort Order update successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

