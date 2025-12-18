# MattermostClient.Net.Api.ReportsApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**GetPostsForReporting**](ReportsApi.md#getpostsforreporting) | **POST** /api/v4/reports/posts | Get posts for reporting and compliance purposes using cursor-based pagination |
| [**GetUserCountForReporting**](ReportsApi.md#getusercountforreporting) | **GET** /api/v4/reports/users/count | Gets the full count of users that match the filter. |
| [**GetUsersForReporting**](ReportsApi.md#getusersforreporting) | **GET** /api/v4/reports/users | Get a list of paged and sorted users for admin reporting purposes |
| [**StartBatchUsersExport**](ReportsApi.md#startbatchusersexport) | **POST** /api/v4/reports/users/export | Starts a job to export the users to a report file. |

<a id="getpostsforreporting"></a>
# **GetPostsForReporting**
> GetPostsForReporting200Response GetPostsForReporting (GetPostsForReportingRequest getPostsForReportingRequest)

Get posts for reporting and compliance purposes using cursor-based pagination

Get posts from a specific channel for reporting, compliance, and auditing purposes. This endpoint uses cursor-based pagination to efficiently retrieve large datasets. The cursor is an opaque, base64-encoded token that contains all pagination state. Clients should treat the cursor as an opaque string and pass it back unchanged. When a cursor is provided, query parameters from the initial request are embedded in the cursor and take precedence over request body parameters. ##### Permissions Requires `manage_system` permission (system admin only). ##### License Requires an Enterprise license (or higher). ##### Features - Cursor-based pagination for efficient large dataset retrieval - Support for both create_at and update_at time fields - Ascending or descending sort order - Time range filtering with optional end_time - Include/exclude deleted posts - Exclude system posts (any type starting with \"system_\") - Optional metadata enrichment (file info, reactions, emojis, priority, acknowledgements) 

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
    public class GetPostsForReportingExample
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
            var apiInstance = new ReportsApi(httpClient, config, httpClientHandler);
            var getPostsForReportingRequest = new GetPostsForReportingRequest(); // GetPostsForReportingRequest | 

            try
            {
                // Get posts for reporting and compliance purposes using cursor-based pagination
                GetPostsForReporting200Response result = apiInstance.GetPostsForReporting(getPostsForReportingRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ReportsApi.GetPostsForReporting: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetPostsForReportingWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get posts for reporting and compliance purposes using cursor-based pagination
    ApiResponse<GetPostsForReporting200Response> response = apiInstance.GetPostsForReportingWithHttpInfo(getPostsForReportingRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ReportsApi.GetPostsForReportingWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **getPostsForReportingRequest** | [**GetPostsForReportingRequest**](GetPostsForReportingRequest.md) |  |  |

### Return type

[**GetPostsForReporting200Response**](GetPostsForReporting200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Posts retrieved successfully |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getusercountforreporting"></a>
# **GetUserCountForReporting**
> decimal GetUserCountForReporting (string? roleFilter = null, string? teamFilter = null, bool? hasNoTeam = null, bool? hideActive = null, bool? hideInactive = null, string? searchTerm = null)

Gets the full count of users that match the filter.

Get the full count of users admin reporting purposes, based on provided parameters. ##### Permissions Requires `sysconsole_read_user_management_users`. 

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
    public class GetUserCountForReportingExample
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
            var apiInstance = new ReportsApi(httpClient, config, httpClientHandler);
            var roleFilter = "roleFilter_example";  // string? | Filter users by their role. (optional) 
            var teamFilter = "teamFilter_example";  // string? | Filter users by a specified team ID. (optional) 
            var hasNoTeam = true;  // bool? | If true, show only users that have no team. Will ignore provided \"team_filter\" if true. (optional) 
            var hideActive = true;  // bool? | If true, show only users that are inactive. Cannot be used at the same time as \"hide_inactive\" (optional) 
            var hideInactive = true;  // bool? | If true, show only users that are active. Cannot be used at the same time as \"hide_active\" (optional) 
            var searchTerm = "searchTerm_example";  // string? | A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional) 

            try
            {
                // Gets the full count of users that match the filter.
                decimal result = apiInstance.GetUserCountForReporting(roleFilter, teamFilter, hasNoTeam, hideActive, hideInactive, searchTerm);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ReportsApi.GetUserCountForReporting: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetUserCountForReportingWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Gets the full count of users that match the filter.
    ApiResponse<decimal> response = apiInstance.GetUserCountForReportingWithHttpInfo(roleFilter, teamFilter, hasNoTeam, hideActive, hideInactive, searchTerm);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ReportsApi.GetUserCountForReportingWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **roleFilter** | **string?** | Filter users by their role. | [optional]  |
| **teamFilter** | **string?** | Filter users by a specified team ID. | [optional]  |
| **hasNoTeam** | **bool?** | If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. | [optional]  |
| **hideActive** | **bool?** | If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; | [optional]  |
| **hideInactive** | **bool?** | If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; | [optional]  |
| **searchTerm** | **string?** | A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email | [optional]  |

### Return type

**decimal**

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | User count retrieval successful |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getusersforreporting"></a>
# **GetUsersForReporting**
> List&lt;UserReport&gt; GetUsersForReporting (string? sortColumn = null, string? direction = null, string? sortDirection = null, int? pageSize = null, string? fromColumnValue = null, string? fromId = null, string? dateRange = null, string? roleFilter = null, string? teamFilter = null, bool? hasNoTeam = null, bool? hideActive = null, bool? hideInactive = null, string? searchTerm = null)

Get a list of paged and sorted users for admin reporting purposes

Get a list of paged users for admin reporting purposes, based on provided parameters. ##### Permissions Requires `sysconsole_read_user_management_users`. 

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
    public class GetUsersForReportingExample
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
            var apiInstance = new ReportsApi(httpClient, config, httpClientHandler);
            var sortColumn = "\"Username\"";  // string? | The column to sort the users by. Must be one of (\"CreateAt\", \"Username\", \"FirstName\", \"LastName\", \"Nickname\", \"Email\") or the API will return an error. (optional)  (default to "Username")
            var direction = "\"next\"";  // string? | The direction to accept paging values from. Will return values ahead of the cursor if \"prev\", and below the cursor if \"next\". Default is \"next\". (optional)  (default to "next")
            var sortDirection = "\"asc\"";  // string? | The sorting direction. Must be one of (\"asc\", \"desc\"). Will default to 'asc' if not specified or the input is invalid. (optional)  (default to "asc")
            var pageSize = 50;  // int? | The maximum number of users to return. (optional)  (default to 50)
            var fromColumnValue = "fromColumnValue_example";  // string? | The value of the sorted column corresponding to the cursor to read from. Should be blank for the first page asked for. (optional) 
            var fromId = "fromId_example";  // string? | The value of the user id corresponding to the cursor to read from. Should be blank for the first page asked for. (optional) 
            var dateRange = "\"alltime\"";  // string? | The date range of the post statistics to display. Must be one of (\"last30days\", \"previousmonth\", \"last6months\", \"alltime\"). Will default to 'alltime' if the input is not valid. (optional)  (default to "alltime")
            var roleFilter = "roleFilter_example";  // string? | Filter users by their role. (optional) 
            var teamFilter = "teamFilter_example";  // string? | Filter users by a specified team ID. (optional) 
            var hasNoTeam = true;  // bool? | If true, show only users that have no team. Will ignore provided \"team_filter\" if true. (optional) 
            var hideActive = true;  // bool? | If true, show only users that are inactive. Cannot be used at the same time as \"hide_inactive\" (optional) 
            var hideInactive = true;  // bool? | If true, show only users that are active. Cannot be used at the same time as \"hide_active\" (optional) 
            var searchTerm = "searchTerm_example";  // string? | A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email (optional) 

            try
            {
                // Get a list of paged and sorted users for admin reporting purposes
                List<UserReport> result = apiInstance.GetUsersForReporting(sortColumn, direction, sortDirection, pageSize, fromColumnValue, fromId, dateRange, roleFilter, teamFilter, hasNoTeam, hideActive, hideInactive, searchTerm);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ReportsApi.GetUsersForReporting: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetUsersForReportingWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a list of paged and sorted users for admin reporting purposes
    ApiResponse<List<UserReport>> response = apiInstance.GetUsersForReportingWithHttpInfo(sortColumn, direction, sortDirection, pageSize, fromColumnValue, fromId, dateRange, roleFilter, teamFilter, hasNoTeam, hideActive, hideInactive, searchTerm);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ReportsApi.GetUsersForReportingWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **sortColumn** | **string?** | The column to sort the users by. Must be one of (\&quot;CreateAt\&quot;, \&quot;Username\&quot;, \&quot;FirstName\&quot;, \&quot;LastName\&quot;, \&quot;Nickname\&quot;, \&quot;Email\&quot;) or the API will return an error. | [optional] [default to &quot;Username&quot;] |
| **direction** | **string?** | The direction to accept paging values from. Will return values ahead of the cursor if \&quot;prev\&quot;, and below the cursor if \&quot;next\&quot;. Default is \&quot;next\&quot;. | [optional] [default to &quot;next&quot;] |
| **sortDirection** | **string?** | The sorting direction. Must be one of (\&quot;asc\&quot;, \&quot;desc\&quot;). Will default to &#39;asc&#39; if not specified or the input is invalid. | [optional] [default to &quot;asc&quot;] |
| **pageSize** | **int?** | The maximum number of users to return. | [optional] [default to 50] |
| **fromColumnValue** | **string?** | The value of the sorted column corresponding to the cursor to read from. Should be blank for the first page asked for. | [optional]  |
| **fromId** | **string?** | The value of the user id corresponding to the cursor to read from. Should be blank for the first page asked for. | [optional]  |
| **dateRange** | **string?** | The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. | [optional] [default to &quot;alltime&quot;] |
| **roleFilter** | **string?** | Filter users by their role. | [optional]  |
| **teamFilter** | **string?** | Filter users by a specified team ID. | [optional]  |
| **hasNoTeam** | **bool?** | If true, show only users that have no team. Will ignore provided \&quot;team_filter\&quot; if true. | [optional]  |
| **hideActive** | **bool?** | If true, show only users that are inactive. Cannot be used at the same time as \&quot;hide_inactive\&quot; | [optional]  |
| **hideInactive** | **bool?** | If true, show only users that are active. Cannot be used at the same time as \&quot;hide_active\&quot; | [optional]  |
| **searchTerm** | **string?** | A filtering search term that allows filtering by Username, FirstName, LastName, Nickname or Email | [optional]  |

### Return type

[**List&lt;UserReport&gt;**](UserReport.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | User page retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="startbatchusersexport"></a>
# **StartBatchUsersExport**
> List&lt;UserReport&gt; StartBatchUsersExport (string? dateRange = null)

Starts a job to export the users to a report file.

Starts a job to export the users to a report file. ##### Permissions Requires `sysconsole_read_user_management_users`. 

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
    public class StartBatchUsersExportExample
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
            var apiInstance = new ReportsApi(httpClient, config, httpClientHandler);
            var dateRange = "\"alltime\"";  // string? | The date range of the post statistics to display. Must be one of (\"last30days\", \"previousmonth\", \"last6months\", \"alltime\"). Will default to 'alltime' if the input is not valid. (optional)  (default to "alltime")

            try
            {
                // Starts a job to export the users to a report file.
                List<UserReport> result = apiInstance.StartBatchUsersExport(dateRange);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ReportsApi.StartBatchUsersExport: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the StartBatchUsersExportWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Starts a job to export the users to a report file.
    ApiResponse<List<UserReport>> response = apiInstance.StartBatchUsersExportWithHttpInfo(dateRange);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ReportsApi.StartBatchUsersExportWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **dateRange** | **string?** | The date range of the post statistics to display. Must be one of (\&quot;last30days\&quot;, \&quot;previousmonth\&quot;, \&quot;last6months\&quot;, \&quot;alltime\&quot;). Will default to &#39;alltime&#39; if the input is not valid. | [optional] [default to &quot;alltime&quot;] |

### Return type

[**List&lt;UserReport&gt;**](UserReport.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Job successfully started |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

