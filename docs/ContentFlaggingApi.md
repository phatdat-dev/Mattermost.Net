# MattermostClient.Net.Api.ContentFlaggingApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**ApiV4ContentFlaggingConfigGet**](ContentFlaggingApi.md#apiv4contentflaggingconfigget) | **GET** /api/v4/content_flagging/config | Get the system content flagging configuration |
| [**ApiV4ContentFlaggingConfigPut**](ContentFlaggingApi.md#apiv4contentflaggingconfigput) | **PUT** /api/v4/content_flagging/config | Update the system content flagging configuration |
| [**ApiV4ContentFlaggingFieldsGet**](ContentFlaggingApi.md#apiv4contentflaggingfieldsget) | **GET** /api/v4/content_flagging/fields | Get content flagging property fields |
| [**ApiV4ContentFlaggingFlagConfigGet**](ContentFlaggingApi.md#apiv4contentflaggingflagconfigget) | **GET** /api/v4/content_flagging/flag/config | Get content flagging configuration |
| [**ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPost**](ContentFlaggingApi.md#apiv4contentflaggingpostpostidassigncontentrevieweridpost) | **POST** /api/v4/content_flagging/post/{post_id}/assign/{content_reviewer_id} | Assign a content reviewer to a flagged post |
| [**ApiV4ContentFlaggingPostPostIdFieldValuesGet**](ContentFlaggingApi.md#apiv4contentflaggingpostpostidfieldvaluesget) | **GET** /api/v4/content_flagging/post/{post_id}/field_values | Get content flagging property field values for a post |
| [**ApiV4ContentFlaggingPostPostIdFlagPost**](ContentFlaggingApi.md#apiv4contentflaggingpostpostidflagpost) | **POST** /api/v4/content_flagging/post/{post_id}/flag | Flag a post |
| [**ApiV4ContentFlaggingPostPostIdGet**](ContentFlaggingApi.md#apiv4contentflaggingpostpostidget) | **GET** /api/v4/content_flagging/post/{post_id} | Get a flagged post with all its content. |
| [**ApiV4ContentFlaggingPostPostIdKeepPut**](ContentFlaggingApi.md#apiv4contentflaggingpostpostidkeepput) | **PUT** /api/v4/content_flagging/post/{post_id}/keep | Keep a flagged post |
| [**ApiV4ContentFlaggingPostPostIdRemovePut**](ContentFlaggingApi.md#apiv4contentflaggingpostpostidremoveput) | **PUT** /api/v4/content_flagging/post/{post_id}/remove | Remove a flagged post |
| [**ApiV4ContentFlaggingTeamTeamIdReviewersSearchGet**](ContentFlaggingApi.md#apiv4contentflaggingteamteamidreviewerssearchget) | **GET** /api/v4/content_flagging/team/{team_id}/reviewers/search | Search content reviewers in a team |
| [**ApiV4ContentFlaggingTeamTeamIdStatusGet**](ContentFlaggingApi.md#apiv4contentflaggingteamteamidstatusget) | **GET** /api/v4/content_flagging/team/{team_id}/status | Get content flagging status for a team |

<a id="apiv4contentflaggingconfigget"></a>
# **ApiV4ContentFlaggingConfigGet**
> ContentFlaggingConfig ApiV4ContentFlaggingConfigGet ()

Get the system content flagging configuration

Returns the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 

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
    public class ApiV4ContentFlaggingConfigGetExample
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
            var apiInstance = new ContentFlaggingApi(httpClient, config, httpClientHandler);

            try
            {
                // Get the system content flagging configuration
                ContentFlaggingConfig result = apiInstance.ApiV4ContentFlaggingConfigGet();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingConfigGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ApiV4ContentFlaggingConfigGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get the system content flagging configuration
    ApiResponse<ContentFlaggingConfig> response = apiInstance.ApiV4ContentFlaggingConfigGetWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingConfigGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**ContentFlaggingConfig**](ContentFlaggingConfig.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Configuration retrieved successfully |  -  |
| **404** | Feature is disabled via the feature flag. |  -  |
| **500** | Internal server error. |  -  |
| **403** | User does not have permission to manage system configuration. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="apiv4contentflaggingconfigput"></a>
# **ApiV4ContentFlaggingConfigPut**
> void ApiV4ContentFlaggingConfigPut (ContentFlaggingConfig contentFlaggingConfig)

Update the system content flagging configuration

Updates the system configuration for content flagging, including settings related to notifications, flagging configurations, etc.. Only system admins can access this endpoint. 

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
    public class ApiV4ContentFlaggingConfigPutExample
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
            var apiInstance = new ContentFlaggingApi(httpClient, config, httpClientHandler);
            var contentFlaggingConfig = new ContentFlaggingConfig(); // ContentFlaggingConfig | 

            try
            {
                // Update the system content flagging configuration
                apiInstance.ApiV4ContentFlaggingConfigPut(contentFlaggingConfig);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingConfigPut: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ApiV4ContentFlaggingConfigPutWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update the system content flagging configuration
    apiInstance.ApiV4ContentFlaggingConfigPutWithHttpInfo(contentFlaggingConfig);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingConfigPutWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **contentFlaggingConfig** | [**ContentFlaggingConfig**](ContentFlaggingConfig.md) |  |  |

### Return type

void (empty response body)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Configuration updated successfully |  -  |
| **400** | Bad request - Invalid input data or missing required fields. |  -  |
| **404** | Feature is disabled via the feature flag. |  -  |
| **500** | Internal server error. |  -  |
| **403** | User does not have permission to manage system configuration. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="apiv4contentflaggingfieldsget"></a>
# **ApiV4ContentFlaggingFieldsGet**
> Dictionary&lt;string, PropertyField&gt; ApiV4ContentFlaggingFieldsGet ()

Get content flagging property fields

Returns the list of property fields that can be associated with content flagging reports. These fields are used for storing metadata about a post's flag. An enterprise advanced license is required. 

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
    public class ApiV4ContentFlaggingFieldsGetExample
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
            var apiInstance = new ContentFlaggingApi(httpClient, config, httpClientHandler);

            try
            {
                // Get content flagging property fields
                Dictionary<string, PropertyField> result = apiInstance.ApiV4ContentFlaggingFieldsGet();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingFieldsGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ApiV4ContentFlaggingFieldsGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get content flagging property fields
    ApiResponse<Dictionary<string, PropertyField>> response = apiInstance.ApiV4ContentFlaggingFieldsGetWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingFieldsGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**Dictionary&lt;string, PropertyField&gt;**](PropertyField.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Custom fields retrieved successfully |  -  |
| **404** | Feature is disabled via the feature flag. |  -  |
| **500** | Internal server error. |  -  |
| **501** | Feature is disabled either via config or an Enterprise Advanced license is not available. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="apiv4contentflaggingflagconfigget"></a>
# **ApiV4ContentFlaggingFlagConfigGet**
> ApiV4ContentFlaggingFlagConfigGet200Response ApiV4ContentFlaggingFlagConfigGet ()

Get content flagging configuration

Returns the configuration for content flagging, including the list of available reasons for flagging content. This data is used to gather details from the user when they flag content. An enterprise advanced license is required. 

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
    public class ApiV4ContentFlaggingFlagConfigGetExample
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
            var apiInstance = new ContentFlaggingApi(httpClient, config, httpClientHandler);

            try
            {
                // Get content flagging configuration
                ApiV4ContentFlaggingFlagConfigGet200Response result = apiInstance.ApiV4ContentFlaggingFlagConfigGet();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingFlagConfigGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ApiV4ContentFlaggingFlagConfigGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get content flagging configuration
    ApiResponse<ApiV4ContentFlaggingFlagConfigGet200Response> response = apiInstance.ApiV4ContentFlaggingFlagConfigGetWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingFlagConfigGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**ApiV4ContentFlaggingFlagConfigGet200Response**](ApiV4ContentFlaggingFlagConfigGet200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Configuration retrieved successfully |  -  |
| **404** | Feature is disabled via the feature flag. |  -  |
| **500** | Internal server error. |  -  |
| **501** | Feature is disabled either via config or an Enterprise Advanced license is not available. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="apiv4contentflaggingpostpostidassigncontentrevieweridpost"></a>
# **ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPost**
> StatusOK ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPost (string postId, string contentReviewerId)

Assign a content reviewer to a flagged post

Assigns a content reviewer to a specific flagged post for review. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 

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
    public class ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPostExample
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
            var apiInstance = new ContentFlaggingApi(httpClient, config, httpClientHandler);
            var postId = "postId_example";  // string | The ID of the post to assign a content reviewer to
            var contentReviewerId = "contentReviewerId_example";  // string | The ID of the user to be assigned as the content reviewer for the post

            try
            {
                // Assign a content reviewer to a flagged post
                StatusOK result = apiInstance.ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPost(postId, contentReviewerId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Assign a content reviewer to a flagged post
    ApiResponse<StatusOK> response = apiInstance.ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPostWithHttpInfo(postId, contentReviewerId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingPostPostIdAssignContentReviewerIdPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **postId** | **string** | The ID of the post to assign a content reviewer to |  |
| **contentReviewerId** | **string** | The ID of the user to be assigned as the content reviewer for the post |  |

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
| **200** | Content reviewer assigned successfully |  -  |
| **400** | Bad request - Invalid input data or missing required fields. |  -  |
| **403** | Forbidden - User does not have permission to assign a reviewer to this post. |  -  |
| **404** | Post or user not found, or feature is disabled via the feature flag. |  -  |
| **500** | Internal server error. |  -  |
| **501** | Feature is disabled either via config or an Enterprise Advanced license is not available. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="apiv4contentflaggingpostpostidfieldvaluesget"></a>
# **ApiV4ContentFlaggingPostPostIdFieldValuesGet**
> List&lt;PropertyValue&gt; ApiV4ContentFlaggingPostPostIdFieldValuesGet (string postId)

Get content flagging property field values for a post

Returns the property field values associated with content flagging reports for a specific post. These values provide additional context about the flags on the post. An enterprise advanced license is required. 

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
    public class ApiV4ContentFlaggingPostPostIdFieldValuesGetExample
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
            var apiInstance = new ContentFlaggingApi(httpClient, config, httpClientHandler);
            var postId = "postId_example";  // string | The ID of the post to retrieve property field values for

            try
            {
                // Get content flagging property field values for a post
                List<PropertyValue> result = apiInstance.ApiV4ContentFlaggingPostPostIdFieldValuesGet(postId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingPostPostIdFieldValuesGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ApiV4ContentFlaggingPostPostIdFieldValuesGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get content flagging property field values for a post
    ApiResponse<List<PropertyValue>> response = apiInstance.ApiV4ContentFlaggingPostPostIdFieldValuesGetWithHttpInfo(postId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingPostPostIdFieldValuesGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **postId** | **string** | The ID of the post to retrieve property field values for |  |

### Return type

[**List&lt;PropertyValue&gt;**](PropertyValue.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Property field values retrieved successfully |  -  |
| **403** | Forbidden - User does not have permission to access this post. |  -  |
| **404** | Post not found or feature is disabled via the feature flag. |  -  |
| **500** | Internal server error. |  -  |
| **501** | Feature is disabled either via config or an Enterprise Advanced license is not available. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="apiv4contentflaggingpostpostidflagpost"></a>
# **ApiV4ContentFlaggingPostPostIdFlagPost**
> StatusOK ApiV4ContentFlaggingPostPostIdFlagPost (string postId, ApiV4ContentFlaggingPostPostIdFlagPostRequest apiV4ContentFlaggingPostPostIdFlagPostRequest)

Flag a post

Flags a post with a reason and a comment. The user must have access to the channel to which the post belongs to. An enterprise advanced license is required. 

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
    public class ApiV4ContentFlaggingPostPostIdFlagPostExample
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
            var apiInstance = new ContentFlaggingApi(httpClient, config, httpClientHandler);
            var postId = "postId_example";  // string | The ID of the post to be flagged
            var apiV4ContentFlaggingPostPostIdFlagPostRequest = new ApiV4ContentFlaggingPostPostIdFlagPostRequest(); // ApiV4ContentFlaggingPostPostIdFlagPostRequest | 

            try
            {
                // Flag a post
                StatusOK result = apiInstance.ApiV4ContentFlaggingPostPostIdFlagPost(postId, apiV4ContentFlaggingPostPostIdFlagPostRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingPostPostIdFlagPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ApiV4ContentFlaggingPostPostIdFlagPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Flag a post
    ApiResponse<StatusOK> response = apiInstance.ApiV4ContentFlaggingPostPostIdFlagPostWithHttpInfo(postId, apiV4ContentFlaggingPostPostIdFlagPostRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingPostPostIdFlagPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **postId** | **string** | The ID of the post to be flagged |  |
| **apiV4ContentFlaggingPostPostIdFlagPostRequest** | [**ApiV4ContentFlaggingPostPostIdFlagPostRequest**](ApiV4ContentFlaggingPostPostIdFlagPostRequest.md) |  |  |

### Return type

[**StatusOK**](StatusOK.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Post flagged successfully |  -  |
| **400** | Bad request - Invalid input data or missing required fields. |  -  |
| **403** | Forbidden - User does not have permission to flag this post. |  -  |
| **404** | Post not found or feature is disabled via the feature flag. |  -  |
| **500** | Internal server error. |  -  |
| **501** | Feature is disabled either via config or an Enterprise Advanced license is not available. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="apiv4contentflaggingpostpostidget"></a>
# **ApiV4ContentFlaggingPostPostIdGet**
> Post ApiV4ContentFlaggingPostPostIdGet (string postId)

Get a flagged post with all its content.

Returns the flagged post with all its data, even if it is soft-deleted. This endpoint is only accessible by content reviewers. A content reviewer can only fetch flagged posts from this API if the post is indeed flagged and they are a content reviewer of the post's team. An enterprise advanced license is required. 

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
    public class ApiV4ContentFlaggingPostPostIdGetExample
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
            var apiInstance = new ContentFlaggingApi(httpClient, config, httpClientHandler);
            var postId = "postId_example";  // string | The ID of the post to retrieve

            try
            {
                // Get a flagged post with all its content.
                Post result = apiInstance.ApiV4ContentFlaggingPostPostIdGet(postId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingPostPostIdGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ApiV4ContentFlaggingPostPostIdGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a flagged post with all its content.
    ApiResponse<Post> response = apiInstance.ApiV4ContentFlaggingPostPostIdGetWithHttpInfo(postId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingPostPostIdGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **postId** | **string** | The ID of the post to retrieve |  |

### Return type

[**Post**](Post.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The flagged post is fetched correctly |  -  |
| **403** | Forbidden - User does not have permission to access this post, or is not a reviewer of the post&#39;s team. |  -  |
| **404** | Post not found or feature is disabled via the feature flag. |  -  |
| **500** | Internal server error. |  -  |
| **501** | Feature is disabled either via config or an Enterprise Advanced license is not available. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="apiv4contentflaggingpostpostidkeepput"></a>
# **ApiV4ContentFlaggingPostPostIdKeepPut**
> StatusOK ApiV4ContentFlaggingPostPostIdKeepPut (string postId)

Keep a flagged post

Marks a flagged post as reviewed and keeps it in the system without any changes. This action is typically performed by content reviewers after they have reviewed the flagged content and determined that it does not violate any guidelines. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 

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
    public class ApiV4ContentFlaggingPostPostIdKeepPutExample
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
            var apiInstance = new ContentFlaggingApi(httpClient, config, httpClientHandler);
            var postId = "postId_example";  // string | The ID of the post to be kept

            try
            {
                // Keep a flagged post
                StatusOK result = apiInstance.ApiV4ContentFlaggingPostPostIdKeepPut(postId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingPostPostIdKeepPut: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ApiV4ContentFlaggingPostPostIdKeepPutWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Keep a flagged post
    ApiResponse<StatusOK> response = apiInstance.ApiV4ContentFlaggingPostPostIdKeepPutWithHttpInfo(postId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingPostPostIdKeepPutWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **postId** | **string** | The ID of the post to be kept |  |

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
| **200** | Post marked to be kept successfully |  -  |
| **403** | Forbidden - User does not have permission to keep this post. |  -  |
| **404** | Post not found or feature is disabled via the feature flag. |  -  |
| **500** | Internal server error. |  -  |
| **501** | Feature is disabled either via config or an Enterprise Advanced license is not available. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="apiv4contentflaggingpostpostidremoveput"></a>
# **ApiV4ContentFlaggingPostPostIdRemovePut**
> StatusOK ApiV4ContentFlaggingPostPostIdRemovePut (string postId)

Remove a flagged post

Permanently removes a flagged post and all its associated contents from the system. This action is typically performed by content reviewers after they have reviewed the flagged content. This action is irreversible. The user must be a content reviewer of the team to which the post belongs to. An enterprise advanced license is required. 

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
    public class ApiV4ContentFlaggingPostPostIdRemovePutExample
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
            var apiInstance = new ContentFlaggingApi(httpClient, config, httpClientHandler);
            var postId = "postId_example";  // string | The ID of the post to be removed

            try
            {
                // Remove a flagged post
                StatusOK result = apiInstance.ApiV4ContentFlaggingPostPostIdRemovePut(postId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingPostPostIdRemovePut: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ApiV4ContentFlaggingPostPostIdRemovePutWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Remove a flagged post
    ApiResponse<StatusOK> response = apiInstance.ApiV4ContentFlaggingPostPostIdRemovePutWithHttpInfo(postId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingPostPostIdRemovePutWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **postId** | **string** | The ID of the post to be removed |  |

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
| **200** | Post removed successfully |  -  |
| **403** | Forbidden - User does not have permission to remove this post. |  -  |
| **404** | Post not found or feature is disabled via the feature flag. |  -  |
| **500** | Internal server error. |  -  |
| **501** | Feature is disabled either via config or an Enterprise Advanced license is not available. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="apiv4contentflaggingteamteamidreviewerssearchget"></a>
# **ApiV4ContentFlaggingTeamTeamIdReviewersSearchGet**
> List&lt;User&gt; ApiV4ContentFlaggingTeamTeamIdReviewersSearchGet (string teamId, string term)

Search content reviewers in a team

Searches for content reviewers of a specific team based on a provided term. Only a content reviewer can access this endpoint.  An enterprise advanced license is required. 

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
    public class ApiV4ContentFlaggingTeamTeamIdReviewersSearchGetExample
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
            var apiInstance = new ContentFlaggingApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | The ID of the team to search for content reviewers for
            var term = "term_example";  // string | The search term to filter content reviewers by

            try
            {
                // Search content reviewers in a team
                List<User> result = apiInstance.ApiV4ContentFlaggingTeamTeamIdReviewersSearchGet(teamId, term);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingTeamTeamIdReviewersSearchGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ApiV4ContentFlaggingTeamTeamIdReviewersSearchGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search content reviewers in a team
    ApiResponse<List<User>> response = apiInstance.ApiV4ContentFlaggingTeamTeamIdReviewersSearchGetWithHttpInfo(teamId, term);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingTeamTeamIdReviewersSearchGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | The ID of the team to search for content reviewers for |  |
| **term** | **string** | The search term to filter content reviewers by |  |

### Return type

[**List&lt;User&gt;**](User.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Content reviewers retrieved successfully |  -  |
| **403** | Forbidden - User does not have permission to access this team. |  -  |
| **404** | The specified team was not found or the feature is disabled via the feature flag. |  -  |
| **500** | Internal server error. |  -  |
| **501** | Feature is disabled either via config or an Enterprise Advanced license is not available. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="apiv4contentflaggingteamteamidstatusget"></a>
# **ApiV4ContentFlaggingTeamTeamIdStatusGet**
> ApiV4ContentFlaggingTeamTeamIdStatusGet200Response ApiV4ContentFlaggingTeamTeamIdStatusGet (string teamId)

Get content flagging status for a team

Returns the content flagging status for a specific team, indicating whether content flagging is enabled on the specified team or not. An enterprise advanced license is required. 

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
    public class ApiV4ContentFlaggingTeamTeamIdStatusGetExample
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
            var apiInstance = new ContentFlaggingApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | The ID of the team to retrieve the content flagging status for

            try
            {
                // Get content flagging status for a team
                ApiV4ContentFlaggingTeamTeamIdStatusGet200Response result = apiInstance.ApiV4ContentFlaggingTeamTeamIdStatusGet(teamId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingTeamTeamIdStatusGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ApiV4ContentFlaggingTeamTeamIdStatusGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get content flagging status for a team
    ApiResponse<ApiV4ContentFlaggingTeamTeamIdStatusGet200Response> response = apiInstance.ApiV4ContentFlaggingTeamTeamIdStatusGetWithHttpInfo(teamId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContentFlaggingApi.ApiV4ContentFlaggingTeamTeamIdStatusGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | The ID of the team to retrieve the content flagging status for |  |

### Return type

[**ApiV4ContentFlaggingTeamTeamIdStatusGet200Response**](ApiV4ContentFlaggingTeamTeamIdStatusGet200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Content flagging status retrieved successfully |  -  |
| **403** | Forbidden - User does not have permission to access this team. |  -  |
| **404** | The specified team was not found or the feature is disabled via the feature flag. |  -  |
| **500** | Internal server error. |  -  |
| **501** | Feature is disabled either via config or an Enterprise Advanced license is not available. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

