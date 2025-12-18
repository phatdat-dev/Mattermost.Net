# MattermostClient.Net.Api.SearchApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**SearchFiles**](SearchApi.md#searchfiles) | **POST** /api/v4/teams/{team_id}/files/search | Search files in a team |
| [**SearchFiles_0**](SearchApi.md#searchfiles_0) | **POST** /api/v4/files/search | Search files across the teams of the current user |

<a id="searchfiles"></a>
# **SearchFiles**
> FileInfoList SearchFiles (string teamId, string terms, bool isOrSearch, int? timeZoneOffset = null, bool? includeDeletedChannels = null, int? page = null, int? perPage = null)

Search files in a team

Search for files in a team based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 5.34 ##### Permissions Must be authenticated and have the `view_team` permission. 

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
    public class SearchFilesExample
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
            var apiInstance = new SearchApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | Team GUID
            var terms = "terms_example";  // string | The search terms as inputed by the user. To search for files from a user include `from:someusername`, using a user's username. To search in a specific channel include `in:somechannel`, using the channel name (not the display name). To search for specific extensions include `ext:extension`.
            var isOrSearch = true;  // bool | Set to true if an Or search should be performed vs an And search.
            var timeZoneOffset = 0;  // int? | Offset from UTC of user timezone for date searches. (optional)  (default to 0)
            var includeDeletedChannels = true;  // bool? | Set to true if deleted channels should be included in the search. (archived channels) (optional) 
            var page = 0;  // int? | The page to select. (Only works with Elasticsearch) (optional)  (default to 0)
            var perPage = 60;  // int? | The number of posts per page. (Only works with Elasticsearch) (optional)  (default to 60)

            try
            {
                // Search files in a team
                FileInfoList result = apiInstance.SearchFiles(teamId, terms, isOrSearch, timeZoneOffset, includeDeletedChannels, page, perPage);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SearchApi.SearchFiles: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchFilesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search files in a team
    ApiResponse<FileInfoList> response = apiInstance.SearchFilesWithHttpInfo(teamId, terms, isOrSearch, timeZoneOffset, includeDeletedChannels, page, perPage);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SearchApi.SearchFilesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | Team GUID |  |
| **terms** | **string** | The search terms as inputed by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;. |  |
| **isOrSearch** | **bool** | Set to true if an Or search should be performed vs an And search. |  |
| **timeZoneOffset** | **int?** | Offset from UTC of user timezone for date searches. | [optional] [default to 0] |
| **includeDeletedChannels** | **bool?** | Set to true if deleted channels should be included in the search. (archived channels) | [optional]  |
| **page** | **int?** | The page to select. (Only works with Elasticsearch) | [optional] [default to 0] |
| **perPage** | **int?** | The number of posts per page. (Only works with Elasticsearch) | [optional] [default to 60] |

### Return type

[**FileInfoList**](FileInfoList.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: multipart/form-data
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Files list retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchfiles_0"></a>
# **SearchFiles_0**
> FileInfoList SearchFiles_0 (string terms, bool isOrSearch, int? timeZoneOffset = null, bool? includeDeletedChannels = null, int? page = null, int? perPage = null)

Search files across the teams of the current user

Search for files in the teams of the current user based on file name, extention and file content (if file content extraction is enabled and supported for the files). __Minimum server version__: 10.2 ##### Permissions Must be authenticated and have the `view_team` permission. 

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
    public class SearchFiles_0Example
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
            var apiInstance = new SearchApi(httpClient, config, httpClientHandler);
            var terms = "terms_example";  // string | The search terms as entered by the user. To search for files from a user include `from:someusername`, using a user's username. To search in a specific channel include `in:somechannel`, using the channel name (not the display name). To search for specific extensions include `ext:extension`.
            var isOrSearch = true;  // bool | Set to true if an Or search should be performed vs an And search.
            var timeZoneOffset = 0;  // int? | Offset from UTC of user timezone for date searches. (optional)  (default to 0)
            var includeDeletedChannels = true;  // bool? | Set to true if deleted channels should be included in the search. (archived channels) (optional) 
            var page = 0;  // int? | The page to select. (Only works with Elasticsearch) (optional)  (default to 0)
            var perPage = 60;  // int? | The number of posts per page. (Only works with Elasticsearch) (optional)  (default to 60)

            try
            {
                // Search files across the teams of the current user
                FileInfoList result = apiInstance.SearchFiles_0(terms, isOrSearch, timeZoneOffset, includeDeletedChannels, page, perPage);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SearchApi.SearchFiles_0: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchFiles_0WithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search files across the teams of the current user
    ApiResponse<FileInfoList> response = apiInstance.SearchFiles_0WithHttpInfo(terms, isOrSearch, timeZoneOffset, includeDeletedChannels, page, perPage);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SearchApi.SearchFiles_0WithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **terms** | **string** | The search terms as entered by the user. To search for files from a user include &#x60;from:someusername&#x60;, using a user&#39;s username. To search in a specific channel include &#x60;in:somechannel&#x60;, using the channel name (not the display name). To search for specific extensions include &#x60;ext:extension&#x60;. |  |
| **isOrSearch** | **bool** | Set to true if an Or search should be performed vs an And search. |  |
| **timeZoneOffset** | **int?** | Offset from UTC of user timezone for date searches. | [optional] [default to 0] |
| **includeDeletedChannels** | **bool?** | Set to true if deleted channels should be included in the search. (archived channels) | [optional]  |
| **page** | **int?** | The page to select. (Only works with Elasticsearch) | [optional] [default to 0] |
| **perPage** | **int?** | The number of posts per page. (Only works with Elasticsearch) | [optional] [default to 60] |

### Return type

[**FileInfoList**](FileInfoList.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: multipart/form-data
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Files list retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

