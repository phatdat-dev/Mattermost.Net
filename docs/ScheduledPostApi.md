# MattermostClient.Net.Api.ScheduledPostApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CreateScheduledPost**](ScheduledPostApi.md#createscheduledpost) | **POST** /api/v4/posts/schedule | Creates a scheduled post |
| [**DeleteScheduledPost**](ScheduledPostApi.md#deletescheduledpost) | **DELETE** /api/v4/posts/schedule/{scheduled_post_id} | Delete a scheduled post |
| [**GetUserScheduledPosts**](ScheduledPostApi.md#getuserscheduledposts) | **GET** /api/v4/posts/scheduled/team/{team_id} | Gets all scheduled posts for a user for the specified team.. |
| [**UpdateScheduledPost**](ScheduledPostApi.md#updatescheduledpost) | **PUT** /api/v4/posts/schedule/{scheduled_post_id} | Update a scheduled post |

<a id="createscheduledpost"></a>
# **CreateScheduledPost**
> List&lt;ScheduledPost&gt; CreateScheduledPost (CreateScheduledPostRequest? createScheduledPostRequest = null)

Creates a scheduled post

Creates a scheduled post ##### Permissions Must have `create_post` permission for the channel the post is being created in. __Minimum server version__: 10.3 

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
    public class CreateScheduledPostExample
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
            var apiInstance = new ScheduledPostApi(httpClient, config, httpClientHandler);
            var createScheduledPostRequest = new CreateScheduledPostRequest?(); // CreateScheduledPostRequest? |  (optional) 

            try
            {
                // Creates a scheduled post
                List<ScheduledPost> result = apiInstance.CreateScheduledPost(createScheduledPostRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ScheduledPostApi.CreateScheduledPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateScheduledPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Creates a scheduled post
    ApiResponse<List<ScheduledPost>> response = apiInstance.CreateScheduledPostWithHttpInfo(createScheduledPostRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ScheduledPostApi.CreateScheduledPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createScheduledPostRequest** | [**CreateScheduledPostRequest?**](CreateScheduledPostRequest?.md) |  | [optional]  |

### Return type

[**List&lt;ScheduledPost&gt;**](ScheduledPost.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Created scheduled post |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletescheduledpost"></a>
# **DeleteScheduledPost**
> List&lt;ScheduledPost&gt; DeleteScheduledPost (string scheduledPostId)

Delete a scheduled post

Delete a scheduled post __Minimum server version__: 10.3 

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
    public class DeleteScheduledPostExample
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
            var apiInstance = new ScheduledPostApi(httpClient, config, httpClientHandler);
            var scheduledPostId = "scheduledPostId_example";  // string | ID of the scheduled post to delete

            try
            {
                // Delete a scheduled post
                List<ScheduledPost> result = apiInstance.DeleteScheduledPost(scheduledPostId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ScheduledPostApi.DeleteScheduledPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteScheduledPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a scheduled post
    ApiResponse<List<ScheduledPost>> response = apiInstance.DeleteScheduledPostWithHttpInfo(scheduledPostId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ScheduledPostApi.DeleteScheduledPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **scheduledPostId** | **string** | ID of the scheduled post to delete |  |

### Return type

[**List&lt;ScheduledPost&gt;**](ScheduledPost.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Deleted scheduled post |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getuserscheduledposts"></a>
# **GetUserScheduledPosts**
> Dictionary&lt;string, List&lt;ScheduledPost&gt;&gt; GetUserScheduledPosts (bool? includeDirectChannels = null)

Gets all scheduled posts for a user for the specified team..

Get user-team scheduled posts ##### Permissions Must have `view_team` permission for the team the scheduled posts are being fetched for. __Minimum server version__: 10.3 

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
    public class GetUserScheduledPostsExample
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
            var apiInstance = new ScheduledPostApi(httpClient, config, httpClientHandler);
            var includeDirectChannels = false;  // bool? | Whether to include scheduled posts from DMs an GMs or not. Default is false (optional)  (default to false)

            try
            {
                // Gets all scheduled posts for a user for the specified team..
                Dictionary<string, List<ScheduledPost>> result = apiInstance.GetUserScheduledPosts(includeDirectChannels);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ScheduledPostApi.GetUserScheduledPosts: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetUserScheduledPostsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Gets all scheduled posts for a user for the specified team..
    ApiResponse<Dictionary<string, List<ScheduledPost>>> response = apiInstance.GetUserScheduledPostsWithHttpInfo(includeDirectChannels);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ScheduledPostApi.GetUserScheduledPostsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **includeDirectChannels** | **bool?** | Whether to include scheduled posts from DMs an GMs or not. Default is false | [optional] [default to false] |

### Return type

**Dictionary<string, List<ScheduledPost>>**

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Created scheduled post |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updatescheduledpost"></a>
# **UpdateScheduledPost**
> List&lt;ScheduledPost&gt; UpdateScheduledPost (string scheduledPostId, UpdateScheduledPostRequest? updateScheduledPostRequest = null)

Update a scheduled post

Updates a scheduled post ##### Permissions Must have `create_post` permission for the channel where the scheduled post belongs to. __Minimum server version__: 10.3 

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
    public class UpdateScheduledPostExample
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
            var apiInstance = new ScheduledPostApi(httpClient, config, httpClientHandler);
            var scheduledPostId = "scheduledPostId_example";  // string | ID of the scheduled post to update
            var updateScheduledPostRequest = new UpdateScheduledPostRequest?(); // UpdateScheduledPostRequest? |  (optional) 

            try
            {
                // Update a scheduled post
                List<ScheduledPost> result = apiInstance.UpdateScheduledPost(scheduledPostId, updateScheduledPostRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ScheduledPostApi.UpdateScheduledPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateScheduledPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update a scheduled post
    ApiResponse<List<ScheduledPost>> response = apiInstance.UpdateScheduledPostWithHttpInfo(scheduledPostId, updateScheduledPostRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ScheduledPostApi.UpdateScheduledPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **scheduledPostId** | **string** | ID of the scheduled post to update |  |
| **updateScheduledPostRequest** | [**UpdateScheduledPostRequest?**](UpdateScheduledPostRequest?.md) |  | [optional]  |

### Return type

[**List&lt;ScheduledPost&gt;**](ScheduledPost.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Updated scheduled post |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

