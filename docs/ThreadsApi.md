# MattermostClient.Net.Api.ThreadsApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**GetThreadMentionCountsByChannel**](ThreadsApi.md#getthreadmentioncountsbychannel) | **GET** /api/v4/users/{user_id}/teams/{team_id}/threads/mention_counts | Get all unread mention counts from followed threads, per-channel |
| [**GetUserThread**](ThreadsApi.md#getuserthread) | **GET** /api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id} | Get a thread followed by the user |
| [**GetUserThreads**](ThreadsApi.md#getuserthreads) | **GET** /api/v4/users/{user_id}/teams/{team_id}/threads | Get all threads that user is following |
| [**SetThreadUnreadByPostId**](ThreadsApi.md#setthreadunreadbypostid) | **POST** /api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/set_unread/{post_id} | Mark a thread that user is following as unread based on a post id |
| [**StartFollowingThread**](ThreadsApi.md#startfollowingthread) | **PUT** /api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/following | Start following a thread |
| [**StopFollowingThread**](ThreadsApi.md#stopfollowingthread) | **DELETE** /api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/following | Stop following a thread |
| [**UpdateThreadReadForUser**](ThreadsApi.md#updatethreadreadforuser) | **PUT** /api/v4/users/{user_id}/teams/{team_id}/threads/{thread_id}/read/{timestamp} | Mark a thread that user is following read state to the timestamp |
| [**UpdateThreadsReadForUser**](ThreadsApi.md#updatethreadsreadforuser) | **PUT** /api/v4/users/{user_id}/teams/{team_id}/threads/read | Mark all threads that user is following as read |

<a id="getthreadmentioncountsbychannel"></a>
# **GetThreadMentionCountsByChannel**
> void GetThreadMentionCountsByChannel (string userId, string teamId)

Get all unread mention counts from followed threads, per-channel

Get all unread mention counts from followed threads  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have `edit_other_users` permission. 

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
    public class GetThreadMentionCountsByChannelExample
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
            var apiInstance = new ThreadsApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | The ID of the user. This can also be \"me\" which will point to the current user.
            var teamId = "teamId_example";  // string | The ID of the team in which the thread is.

            try
            {
                // Get all unread mention counts from followed threads, per-channel
                apiInstance.GetThreadMentionCountsByChannel(userId, teamId);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ThreadsApi.GetThreadMentionCountsByChannel: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetThreadMentionCountsByChannelWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get all unread mention counts from followed threads, per-channel
    apiInstance.GetThreadMentionCountsByChannelWithHttpInfo(userId, teamId);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ThreadsApi.GetThreadMentionCountsByChannelWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | The ID of the user. This can also be \&quot;me\&quot; which will point to the current user. |  |
| **teamId** | **string** | The ID of the team in which the thread is. |  |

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
| **200** | Get was successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getuserthread"></a>
# **GetUserThread**
> void GetUserThread (string userId, string teamId, string threadId)

Get a thread followed by the user

Get a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have `edit_other_users` permission. 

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
    public class GetUserThreadExample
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
            var apiInstance = new ThreadsApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | The ID of the user. This can also be \"me\" which will point to the current user.
            var teamId = "teamId_example";  // string | The ID of the team in which the thread is.
            var threadId = "threadId_example";  // string | The ID of the thread to follow

            try
            {
                // Get a thread followed by the user
                apiInstance.GetUserThread(userId, teamId, threadId);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ThreadsApi.GetUserThread: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetUserThreadWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a thread followed by the user
    apiInstance.GetUserThreadWithHttpInfo(userId, teamId, threadId);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ThreadsApi.GetUserThreadWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | The ID of the user. This can also be \&quot;me\&quot; which will point to the current user. |  |
| **teamId** | **string** | The ID of the team in which the thread is. |  |
| **threadId** | **string** | The ID of the thread to follow |  |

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
| **200** | Get was successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getuserthreads"></a>
# **GetUserThreads**
> UserThreads GetUserThreads (string userId, string teamId, int? since = null, bool? deleted = null, bool? extended = null, int? page = null, int? perPage = null, bool? totalsOnly = null, bool? threadsOnly = null)

Get all threads that user is following

Get all threads that user is following  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have `edit_other_users` permission. 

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
    public class GetUserThreadsExample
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
            var apiInstance = new ThreadsApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | The ID of the user. This can also be \"me\" which will point to the current user.
            var teamId = "teamId_example";  // string | The ID of the team in which the thread is.
            var since = 56;  // int? | Since filters the threads based on their LastUpdateAt timestamp. (optional) 
            var deleted = false;  // bool? | Deleted will specify that even deleted threads should be returned (For mobile sync). (optional)  (default to false)
            var extended = false;  // bool? | Extended will enrich the response with participant details. (optional)  (default to false)
            var page = 0;  // int? | Page specifies which part of the results to return, by per_page. (optional)  (default to 0)
            var perPage = 60;  // int? | The size of the returned chunk of results. (optional)  (default to 60)
            var totalsOnly = false;  // bool? | Setting this to true will only return the total counts. (optional)  (default to false)
            var threadsOnly = false;  // bool? | Setting this to true will only return threads. (optional)  (default to false)

            try
            {
                // Get all threads that user is following
                UserThreads result = apiInstance.GetUserThreads(userId, teamId, since, deleted, extended, page, perPage, totalsOnly, threadsOnly);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ThreadsApi.GetUserThreads: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetUserThreadsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get all threads that user is following
    ApiResponse<UserThreads> response = apiInstance.GetUserThreadsWithHttpInfo(userId, teamId, since, deleted, extended, page, perPage, totalsOnly, threadsOnly);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ThreadsApi.GetUserThreadsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | The ID of the user. This can also be \&quot;me\&quot; which will point to the current user. |  |
| **teamId** | **string** | The ID of the team in which the thread is. |  |
| **since** | **int?** | Since filters the threads based on their LastUpdateAt timestamp. | [optional]  |
| **deleted** | **bool?** | Deleted will specify that even deleted threads should be returned (For mobile sync). | [optional] [default to false] |
| **extended** | **bool?** | Extended will enrich the response with participant details. | [optional] [default to false] |
| **page** | **int?** | Page specifies which part of the results to return, by per_page. | [optional] [default to 0] |
| **perPage** | **int?** | The size of the returned chunk of results. | [optional] [default to 60] |
| **totalsOnly** | **bool?** | Setting this to true will only return the total counts. | [optional] [default to false] |
| **threadsOnly** | **bool?** | Setting this to true will only return threads. | [optional] [default to false] |

### Return type

[**UserThreads**](UserThreads.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | User&#39;s thread retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setthreadunreadbypostid"></a>
# **SetThreadUnreadByPostId**
> void SetThreadUnreadByPostId (string userId, string teamId, string threadId, string postId)

Mark a thread that user is following as unread based on a post id

Mark a thread that user is following as unread  __Minimum server version__: 6.7  ##### Permissions Must have `read_channel` permission for the channel the thread is in or if the channel is public, have the `read_public_channels` permission for the team.  Must have `edit_other_users` permission if the user is not the one marking the thread for himself. 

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
    public class SetThreadUnreadByPostIdExample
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
            var apiInstance = new ThreadsApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | The ID of the user. This can also be \"me\" which will point to the current user.
            var teamId = "teamId_example";  // string | The ID of the team in which the thread is.
            var threadId = "threadId_example";  // string | The ID of the thread to update
            var postId = "postId_example";  // string | The ID of a post belonging to the thread to mark as unread.

            try
            {
                // Mark a thread that user is following as unread based on a post id
                apiInstance.SetThreadUnreadByPostId(userId, teamId, threadId, postId);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ThreadsApi.SetThreadUnreadByPostId: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetThreadUnreadByPostIdWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Mark a thread that user is following as unread based on a post id
    apiInstance.SetThreadUnreadByPostIdWithHttpInfo(userId, teamId, threadId, postId);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ThreadsApi.SetThreadUnreadByPostIdWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | The ID of the user. This can also be \&quot;me\&quot; which will point to the current user. |  |
| **teamId** | **string** | The ID of the team in which the thread is. |  |
| **threadId** | **string** | The ID of the thread to update |  |
| **postId** | **string** | The ID of a post belonging to the thread to mark as unread. |  |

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
| **200** | User&#39;s thread update successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="startfollowingthread"></a>
# **StartFollowingThread**
> void StartFollowingThread (string userId, string teamId, string threadId)

Start following a thread

Start following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have `edit_other_users` permission. 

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
    public class StartFollowingThreadExample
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
            var apiInstance = new ThreadsApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | The ID of the user. This can also be \"me\" which will point to the current user.
            var teamId = "teamId_example";  // string | The ID of the team in which the thread is.
            var threadId = "threadId_example";  // string | The ID of the thread to follow

            try
            {
                // Start following a thread
                apiInstance.StartFollowingThread(userId, teamId, threadId);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ThreadsApi.StartFollowingThread: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the StartFollowingThreadWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Start following a thread
    apiInstance.StartFollowingThreadWithHttpInfo(userId, teamId, threadId);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ThreadsApi.StartFollowingThreadWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | The ID of the user. This can also be \&quot;me\&quot; which will point to the current user. |  |
| **teamId** | **string** | The ID of the team in which the thread is. |  |
| **threadId** | **string** | The ID of the thread to follow |  |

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
| **200** | User&#39;s thread update successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="stopfollowingthread"></a>
# **StopFollowingThread**
> void StopFollowingThread (string userId, string teamId, string threadId)

Stop following a thread

Stop following a thread  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have `edit_other_users` permission. 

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
    public class StopFollowingThreadExample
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
            var apiInstance = new ThreadsApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | The ID of the user. This can also be \"me\" which will point to the current user.
            var teamId = "teamId_example";  // string | The ID of the team in which the thread is.
            var threadId = "threadId_example";  // string | The ID of the thread to update

            try
            {
                // Stop following a thread
                apiInstance.StopFollowingThread(userId, teamId, threadId);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ThreadsApi.StopFollowingThread: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the StopFollowingThreadWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Stop following a thread
    apiInstance.StopFollowingThreadWithHttpInfo(userId, teamId, threadId);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ThreadsApi.StopFollowingThreadWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | The ID of the user. This can also be \&quot;me\&quot; which will point to the current user. |  |
| **teamId** | **string** | The ID of the team in which the thread is. |  |
| **threadId** | **string** | The ID of the thread to update |  |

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
| **200** | User&#39;s thread update successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updatethreadreadforuser"></a>
# **UpdateThreadReadForUser**
> void UpdateThreadReadForUser (string userId, string teamId, string threadId, string timestamp)

Mark a thread that user is following read state to the timestamp

Mark a thread that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have `edit_other_users` permission. 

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
    public class UpdateThreadReadForUserExample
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
            var apiInstance = new ThreadsApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | The ID of the user. This can also be \"me\" which will point to the current user.
            var teamId = "teamId_example";  // string | The ID of the team in which the thread is.
            var threadId = "threadId_example";  // string | The ID of the thread to update
            var timestamp = "timestamp_example";  // string | The timestamp to which the thread's \"last read\" state will be reset.

            try
            {
                // Mark a thread that user is following read state to the timestamp
                apiInstance.UpdateThreadReadForUser(userId, teamId, threadId, timestamp);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ThreadsApi.UpdateThreadReadForUser: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateThreadReadForUserWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Mark a thread that user is following read state to the timestamp
    apiInstance.UpdateThreadReadForUserWithHttpInfo(userId, teamId, threadId, timestamp);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ThreadsApi.UpdateThreadReadForUserWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | The ID of the user. This can also be \&quot;me\&quot; which will point to the current user. |  |
| **teamId** | **string** | The ID of the team in which the thread is. |  |
| **threadId** | **string** | The ID of the thread to update |  |
| **timestamp** | **string** | The timestamp to which the thread&#39;s \&quot;last read\&quot; state will be reset. |  |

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
| **200** | User&#39;s thread update successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updatethreadsreadforuser"></a>
# **UpdateThreadsReadForUser**
> void UpdateThreadsReadForUser (string userId, string teamId)

Mark all threads that user is following as read

Mark all threads that user is following as read  __Minimum server version__: 5.29  ##### Permissions Must be logged in as the user or have `edit_other_users` permission. 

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
    public class UpdateThreadsReadForUserExample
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
            var apiInstance = new ThreadsApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | The ID of the user. This can also be \"me\" which will point to the current user.
            var teamId = "teamId_example";  // string | The ID of the team in which the thread is.

            try
            {
                // Mark all threads that user is following as read
                apiInstance.UpdateThreadsReadForUser(userId, teamId);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ThreadsApi.UpdateThreadsReadForUser: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateThreadsReadForUserWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Mark all threads that user is following as read
    apiInstance.UpdateThreadsReadForUserWithHttpInfo(userId, teamId);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ThreadsApi.UpdateThreadsReadForUserWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | The ID of the user. This can also be \&quot;me\&quot; which will point to the current user. |  |
| **teamId** | **string** | The ID of the team in which the thread is. |  |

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
| **200** | User&#39;s thread update successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

