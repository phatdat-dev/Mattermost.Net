# MattermostClient.Net.Api.IntegrationActionsApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**LookupInteractiveDialog**](IntegrationActionsApi.md#lookupinteractivedialog) | **POST** /api/v4/actions/dialogs/lookup | Lookup dialog elements |
| [**OpenInteractiveDialog**](IntegrationActionsApi.md#openinteractivedialog) | **POST** /api/v4/actions/dialogs/open | Open a dialog |
| [**SubmitInteractiveDialog**](IntegrationActionsApi.md#submitinteractivedialog) | **POST** /api/v4/actions/dialogs/submit | Submit a dialog |

<a id="lookupinteractivedialog"></a>
# **LookupInteractiveDialog**
> LookupInteractiveDialog200Response LookupInteractiveDialog (LookupInteractiveDialogRequest lookupInteractiveDialogRequest)

Lookup dialog elements

Endpoint used by the Mattermost clients to lookup dynamic dialog elements. See https://docs.mattermost.com/developer/interactive-dialogs.html for more information on interactive dialogs. __Minimum server version: 11.0__ 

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
    public class LookupInteractiveDialogExample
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
            var apiInstance = new IntegrationActionsApi(httpClient, config, httpClientHandler);
            var lookupInteractiveDialogRequest = new LookupInteractiveDialogRequest(); // LookupInteractiveDialogRequest | Dialog lookup request data

            try
            {
                // Lookup dialog elements
                LookupInteractiveDialog200Response result = apiInstance.LookupInteractiveDialog(lookupInteractiveDialogRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntegrationActionsApi.LookupInteractiveDialog: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the LookupInteractiveDialogWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Lookup dialog elements
    ApiResponse<LookupInteractiveDialog200Response> response = apiInstance.LookupInteractiveDialogWithHttpInfo(lookupInteractiveDialogRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntegrationActionsApi.LookupInteractiveDialogWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **lookupInteractiveDialogRequest** | [**LookupInteractiveDialogRequest**](LookupInteractiveDialogRequest.md) | Dialog lookup request data |  |

### Return type

[**LookupInteractiveDialog200Response**](LookupInteractiveDialog200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Dialog lookup successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="openinteractivedialog"></a>
# **OpenInteractiveDialog**
> StatusOK OpenInteractiveDialog (OpenInteractiveDialogRequest openInteractiveDialogRequest)

Open a dialog

Open an interactive dialog using a trigger ID provided by a slash command, or some other action payload. See https://docs.mattermost.com/developer/interactive-dialogs.html for more information on interactive dialogs. __Minimum server version: 5.6__ 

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
    public class OpenInteractiveDialogExample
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
            var apiInstance = new IntegrationActionsApi(httpClient, config, httpClientHandler);
            var openInteractiveDialogRequest = new OpenInteractiveDialogRequest(); // OpenInteractiveDialogRequest | Metadata for the dialog to be opened

            try
            {
                // Open a dialog
                StatusOK result = apiInstance.OpenInteractiveDialog(openInteractiveDialogRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntegrationActionsApi.OpenInteractiveDialog: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the OpenInteractiveDialogWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Open a dialog
    ApiResponse<StatusOK> response = apiInstance.OpenInteractiveDialogWithHttpInfo(openInteractiveDialogRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntegrationActionsApi.OpenInteractiveDialogWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **openInteractiveDialogRequest** | [**OpenInteractiveDialogRequest**](OpenInteractiveDialogRequest.md) | Metadata for the dialog to be opened |  |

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
| **200** | Dialog open successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="submitinteractivedialog"></a>
# **SubmitInteractiveDialog**
> StatusOK SubmitInteractiveDialog (SubmitInteractiveDialogRequest submitInteractiveDialogRequest)

Submit a dialog

Endpoint used by the Mattermost clients to submit a dialog. See https://docs.mattermost.com/developer/interactive-dialogs.html for more information on interactive dialogs. __Minimum server version: 5.6__ 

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
    public class SubmitInteractiveDialogExample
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
            var apiInstance = new IntegrationActionsApi(httpClient, config, httpClientHandler);
            var submitInteractiveDialogRequest = new SubmitInteractiveDialogRequest(); // SubmitInteractiveDialogRequest | Dialog submission data

            try
            {
                // Submit a dialog
                StatusOK result = apiInstance.SubmitInteractiveDialog(submitInteractiveDialogRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntegrationActionsApi.SubmitInteractiveDialog: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SubmitInteractiveDialogWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Submit a dialog
    ApiResponse<StatusOK> response = apiInstance.SubmitInteractiveDialogWithHttpInfo(submitInteractiveDialogRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntegrationActionsApi.SubmitInteractiveDialogWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **submitInteractiveDialogRequest** | [**SubmitInteractiveDialogRequest**](SubmitInteractiveDialogRequest.md) | Dialog submission data |  |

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
| **200** | Dialog submission successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

