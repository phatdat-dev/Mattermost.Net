# MattermostClient.Net.Api.GroupMessageApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**GetGroupMessageMembersCommonTeams**](GroupMessageApi.md#getgroupmessagememberscommonteams) | **GET** /api/v4/channels/{channel_id}/common_teams | Get common teams for members of a Group Message. |

<a id="getgroupmessagememberscommonteams"></a>
# **GetGroupMessageMembersCommonTeams**
> List&lt;Team&gt; GetGroupMessageMembersCommonTeams (string channelId)

Get common teams for members of a Group Message.

Gets all the common teams for all active members of a Group Message channel. Returns empty list of no common teams are found.  __Minimum server version__: 9.1  ##### Permissions Must be authenticated and have the `read_channel` permission for the channel. 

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
    public class GetGroupMessageMembersCommonTeamsExample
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
            var apiInstance = new GroupMessageApi(httpClient, config, httpClientHandler);
            var channelId = "channelId_example";  // string | Channel GUID

            try
            {
                // Get common teams for members of a Group Message.
                List<Team> result = apiInstance.GetGroupMessageMembersCommonTeams(channelId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupMessageApi.GetGroupMessageMembersCommonTeams: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetGroupMessageMembersCommonTeamsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get common teams for members of a Group Message.
    ApiResponse<List<Team>> response = apiInstance.GetGroupMessageMembersCommonTeamsWithHttpInfo(channelId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupMessageApi.GetGroupMessageMembersCommonTeamsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **channelId** | **string** | Channel GUID |  |

### Return type

[**List&lt;Team&gt;**](Team.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Common teams retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

