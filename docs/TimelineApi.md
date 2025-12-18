# MattermostClient.Net.Api.TimelineApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**RemoveTimelineEvent**](TimelineApi.md#removetimelineevent) | **DELETE** /plugins/playbooks/api/v0/runs/{id}/timeline/{event_id} | Remove a timeline event from the playbook run |

<a id="removetimelineevent"></a>
# **RemoveTimelineEvent**
> void RemoveTimelineEvent (string id, string eventId)

Remove a timeline event from the playbook run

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
    public class RemoveTimelineEventExample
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
            var apiInstance = new TimelineApi(httpClient, config, httpClientHandler);
            var id = zjy2q2iy2jafl0lo2oddos5xn7;  // string | ID of the playbook run whose timeline event will be modified.
            var eventId = craxgf4r4trgzrtues3a1t74ac;  // string | ID of the timeline event to be deleted

            try
            {
                // Remove a timeline event from the playbook run
                apiInstance.RemoveTimelineEvent(id, eventId);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TimelineApi.RemoveTimelineEvent: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RemoveTimelineEventWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Remove a timeline event from the playbook run
    apiInstance.RemoveTimelineEventWithHttpInfo(id, eventId);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TimelineApi.RemoveTimelineEventWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run whose timeline event will be modified. |  |
| **eventId** | **string** | ID of the timeline event to be deleted |  |

### Return type

void (empty response body)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **204** | Item successfully deleted. |  -  |
| **400** | The request is malformed. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

