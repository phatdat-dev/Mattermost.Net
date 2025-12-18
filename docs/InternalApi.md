# MattermostClient.Net.Api.InternalApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CreatePlaybookRunFromDialog**](InternalApi.md#createplaybookrunfromdialog) | **POST** /plugins/playbooks/api/v0/runs/dialog | Create a new playbook run from dialog |
| [**EndPlaybookRunDialog**](InternalApi.md#endplaybookrundialog) | **POST** /plugins/playbooks/api/v0/runs/{id}/end | End a playbook run from dialog |
| [**GetChecklistAutocomplete**](InternalApi.md#getchecklistautocomplete) | **GET** /plugins/playbooks/api/v0/runs/checklist-autocomplete | Get autocomplete data for /playbook check |
| [**NextStageDialog**](InternalApi.md#nextstagedialog) | **POST** /plugins/playbooks/api/v0/runs/{id}/next-stage-dialog | Go to next stage from dialog |

<a id="createplaybookrunfromdialog"></a>
# **CreatePlaybookRunFromDialog**
> PlaybookRun CreatePlaybookRunFromDialog (CreatePlaybookRunFromDialogRequest? createPlaybookRunFromDialogRequest = null)

Create a new playbook run from dialog

This is an internal endpoint to create a playbook run from the submission of an interactive dialog, filled by a user in the webapp. See [Interactive Dialogs](https://docs.mattermost.com/developer/interactive-dialogs.html) for more information.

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
    public class CreatePlaybookRunFromDialogExample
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
            var apiInstance = new InternalApi(httpClient, config, httpClientHandler);
            var createPlaybookRunFromDialogRequest = new CreatePlaybookRunFromDialogRequest?(); // CreatePlaybookRunFromDialogRequest? | Dialog submission payload. (optional) 

            try
            {
                // Create a new playbook run from dialog
                PlaybookRun result = apiInstance.CreatePlaybookRunFromDialog(createPlaybookRunFromDialogRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InternalApi.CreatePlaybookRunFromDialog: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreatePlaybookRunFromDialogWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a new playbook run from dialog
    ApiResponse<PlaybookRun> response = apiInstance.CreatePlaybookRunFromDialogWithHttpInfo(createPlaybookRunFromDialogRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InternalApi.CreatePlaybookRunFromDialogWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createPlaybookRunFromDialogRequest** | [**CreatePlaybookRunFromDialogRequest?**](CreatePlaybookRunFromDialogRequest?.md) | Dialog submission payload. | [optional]  |

### Return type

[**PlaybookRun**](PlaybookRun.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Created playbook run. |  * Location - Location of the created playbook run. <br>  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="endplaybookrundialog"></a>
# **EndPlaybookRunDialog**
> void EndPlaybookRunDialog (string id)

End a playbook run from dialog

This is an internal endpoint to end a playbook run via a confirmation dialog, submitted by a user in the webapp.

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
    public class EndPlaybookRunDialogExample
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
            var apiInstance = new InternalApi(httpClient, config, httpClientHandler);
            var id = 1igmynxs77ywmcbwbsujzktter;  // string | ID of the playbook run to end.

            try
            {
                // End a playbook run from dialog
                apiInstance.EndPlaybookRunDialog(id);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InternalApi.EndPlaybookRunDialog: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the EndPlaybookRunDialogWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // End a playbook run from dialog
    apiInstance.EndPlaybookRunDialogWithHttpInfo(id);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InternalApi.EndPlaybookRunDialogWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run to end. |  |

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
| **200** | Playbook run ended |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getchecklistautocomplete"></a>
# **GetChecklistAutocomplete**
> List&lt;GetChecklistAutocomplete200ResponseInner&gt; GetChecklistAutocomplete (string channelID)

Get autocomplete data for /playbook check

This is an internal endpoint used by the autocomplete system to retrieve the data needed to show the list of items that the user can check.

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
    public class GetChecklistAutocompleteExample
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
            var apiInstance = new InternalApi(httpClient, config, httpClientHandler);
            var channelID = r3vk8jdys4rlya46xhdthatoyx;  // string | ID of the channel the user is in.

            try
            {
                // Get autocomplete data for /playbook check
                List<GetChecklistAutocomplete200ResponseInner> result = apiInstance.GetChecklistAutocomplete(channelID);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InternalApi.GetChecklistAutocomplete: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetChecklistAutocompleteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get autocomplete data for /playbook check
    ApiResponse<List<GetChecklistAutocomplete200ResponseInner>> response = apiInstance.GetChecklistAutocompleteWithHttpInfo(channelID);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InternalApi.GetChecklistAutocompleteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **channelID** | **string** | ID of the channel the user is in. |  |

### Return type

[**List&lt;GetChecklistAutocomplete200ResponseInner&gt;**](GetChecklistAutocomplete200ResponseInner.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | List of autocomplete items for this channel. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="nextstagedialog"></a>
# **NextStageDialog**
> void NextStageDialog (string id, NextStageDialogRequest? nextStageDialogRequest = null)

Go to next stage from dialog

This is an internal endpoint to go to the next stage via a confirmation dialog, submitted by a user in the webapp.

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
    public class NextStageDialogExample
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
            var apiInstance = new InternalApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | The PlaybookRun ID
            var nextStageDialogRequest = new NextStageDialogRequest?(); // NextStageDialogRequest? | Dialog submission payload. (optional) 

            try
            {
                // Go to next stage from dialog
                apiInstance.NextStageDialog(id, nextStageDialogRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InternalApi.NextStageDialog: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the NextStageDialogWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Go to next stage from dialog
    apiInstance.NextStageDialogWithHttpInfo(id, nextStageDialogRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InternalApi.NextStageDialogWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | The PlaybookRun ID |  |
| **nextStageDialogRequest** | [**NextStageDialogRequest?**](NextStageDialogRequest?.md) | Dialog submission payload. | [optional]  |

### Return type

void (empty response body)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Playbook run stage update. |  -  |
| **400** | The request is malformed. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

