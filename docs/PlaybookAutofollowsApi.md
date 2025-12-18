# MattermostClient.Net.Api.PlaybookAutofollowsApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**GetAutoFollows**](PlaybookAutofollowsApi.md#getautofollows) | **GET** /plugins/playbooks/api/v0/playbooks/{id}/autofollows | Get the list of followers&#39; user IDs of a playbook |

<a id="getautofollows"></a>
# **GetAutoFollows**
> PlaybookAutofollows GetAutoFollows (string id)

Get the list of followers' user IDs of a playbook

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
    public class GetAutoFollowsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookAutofollowsApi(httpClient, config, httpClientHandler);
            var id = iz0g457ikesz55dhxcfa0fk9yy;  // string | ID of the playbook to retrieve followers from.

            try
            {
                // Get the list of followers' user IDs of a playbook
                PlaybookAutofollows result = apiInstance.GetAutoFollows(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookAutofollowsApi.GetAutoFollows: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetAutoFollowsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get the list of followers' user IDs of a playbook
    ApiResponse<PlaybookAutofollows> response = apiInstance.GetAutoFollowsWithHttpInfo(id);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookAutofollowsApi.GetAutoFollowsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook to retrieve followers from. |  |

### Return type

[**PlaybookAutofollows**](PlaybookAutofollows.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | List of the user IDs who follow the playbook. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

