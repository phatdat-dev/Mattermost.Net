# MattermostClient.Net.Api.PlaybooksApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CreatePlaybook**](PlaybooksApi.md#createplaybook) | **POST** /plugins/playbooks/api/v0/playbooks | Create a playbook |
| [**CreatePlaybookPropertyField**](PlaybooksApi.md#createplaybookpropertyfield) | **POST** /plugins/playbooks/api/v0/playbooks/{id}/property_fields | Create a property field for a playbook |
| [**DeletePlaybook**](PlaybooksApi.md#deleteplaybook) | **DELETE** /plugins/playbooks/api/v0/playbooks/{id} | Delete a playbook |
| [**DeletePlaybookPropertyField**](PlaybooksApi.md#deleteplaybookpropertyfield) | **DELETE** /plugins/playbooks/api/v0/playbooks/{id}/property_fields/{field_id} | Delete a property field for a playbook |
| [**GetPlaybook**](PlaybooksApi.md#getplaybook) | **GET** /plugins/playbooks/api/v0/playbooks/{id} | Get a playbook |
| [**GetPlaybookPropertyFields**](PlaybooksApi.md#getplaybookpropertyfields) | **GET** /plugins/playbooks/api/v0/playbooks/{id}/property_fields | Get property fields for a playbook |
| [**GetPlaybooks**](PlaybooksApi.md#getplaybooks) | **GET** /plugins/playbooks/api/v0/playbooks | List all playbooks |
| [**ReorderPlaybookPropertyFields**](PlaybooksApi.md#reorderplaybookpropertyfields) | **POST** /plugins/playbooks/api/v0/playbooks/{id}/property_fields/reorder | Reorder property fields for a playbook |
| [**UpdatePlaybook**](PlaybooksApi.md#updateplaybook) | **PUT** /plugins/playbooks/api/v0/playbooks/{id} | Update a playbook |
| [**UpdatePlaybookPropertyField**](PlaybooksApi.md#updateplaybookpropertyfield) | **PUT** /plugins/playbooks/api/v0/playbooks/{id}/property_fields/{field_id} | Update a property field for a playbook |

<a id="createplaybook"></a>
# **CreatePlaybook**
> CreatePlaybook201Response CreatePlaybook (CreatePlaybookRequest? createPlaybookRequest = null)

Create a playbook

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
    public class CreatePlaybookExample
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
            var apiInstance = new PlaybooksApi(httpClient, config, httpClientHandler);
            var createPlaybookRequest = new CreatePlaybookRequest?(); // CreatePlaybookRequest? | Playbook (optional) 

            try
            {
                // Create a playbook
                CreatePlaybook201Response result = apiInstance.CreatePlaybook(createPlaybookRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybooksApi.CreatePlaybook: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreatePlaybookWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a playbook
    ApiResponse<CreatePlaybook201Response> response = apiInstance.CreatePlaybookWithHttpInfo(createPlaybookRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybooksApi.CreatePlaybookWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createPlaybookRequest** | [**CreatePlaybookRequest?**](CreatePlaybookRequest?.md) | Playbook | [optional]  |

### Return type

[**CreatePlaybook201Response**](CreatePlaybook201Response.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | ID of the created playbook. |  * Location - Location of the created playbook. <br>  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createplaybookpropertyfield"></a>
# **CreatePlaybookPropertyField**
> PropertyField CreatePlaybookPropertyField (string id, PropertyFieldRequest? propertyFieldRequest = null)

Create a property field for a playbook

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
    public class CreatePlaybookPropertyFieldExample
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
            var apiInstance = new PlaybooksApi(httpClient, config, httpClientHandler);
            var id = iz0g457ikesz55dhxcfa0fk9yy;  // string | ID of the playbook to create a property field for.
            var propertyFieldRequest = new PropertyFieldRequest?(); // PropertyFieldRequest? | Property field creation payload (optional) 

            try
            {
                // Create a property field for a playbook
                PropertyField result = apiInstance.CreatePlaybookPropertyField(id, propertyFieldRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybooksApi.CreatePlaybookPropertyField: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreatePlaybookPropertyFieldWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a property field for a playbook
    ApiResponse<PropertyField> response = apiInstance.CreatePlaybookPropertyFieldWithHttpInfo(id, propertyFieldRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybooksApi.CreatePlaybookPropertyFieldWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook to create a property field for. |  |
| **propertyFieldRequest** | [**PropertyFieldRequest?**](PropertyFieldRequest?.md) | Property field creation payload | [optional]  |

### Return type

[**PropertyField**](PropertyField.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Property field created successfully. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deleteplaybook"></a>
# **DeletePlaybook**
> void DeletePlaybook (string id)

Delete a playbook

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
    public class DeletePlaybookExample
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
            var apiInstance = new PlaybooksApi(httpClient, config, httpClientHandler);
            var id = iz0g457ikesz55dhxcfa0fk9yy;  // string | ID of the playbook to delete.

            try
            {
                // Delete a playbook
                apiInstance.DeletePlaybook(id);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybooksApi.DeletePlaybook: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeletePlaybookWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a playbook
    apiInstance.DeletePlaybookWithHttpInfo(id);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybooksApi.DeletePlaybookWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook to delete. |  |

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
| **204** | Playbook successfully deleted. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deleteplaybookpropertyfield"></a>
# **DeletePlaybookPropertyField**
> void DeletePlaybookPropertyField (string id, string fieldId)

Delete a property field for a playbook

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
    public class DeletePlaybookPropertyFieldExample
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
            var apiInstance = new PlaybooksApi(httpClient, config, httpClientHandler);
            var id = iz0g457ikesz55dhxcfa0fk9yy;  // string | ID of the playbook containing the property field.
            var fieldId = p7fj3k2l5m8n9q1r4s6t8v0w2x;  // string | ID of the property field to delete.

            try
            {
                // Delete a property field for a playbook
                apiInstance.DeletePlaybookPropertyField(id, fieldId);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybooksApi.DeletePlaybookPropertyField: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeletePlaybookPropertyFieldWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a property field for a playbook
    apiInstance.DeletePlaybookPropertyFieldWithHttpInfo(id, fieldId);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybooksApi.DeletePlaybookPropertyFieldWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook containing the property field. |  |
| **fieldId** | **string** | ID of the property field to delete. |  |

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
| **204** | Property field deleted successfully. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getplaybook"></a>
# **GetPlaybook**
> Playbook GetPlaybook (string id)

Get a playbook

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
    public class GetPlaybookExample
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
            var apiInstance = new PlaybooksApi(httpClient, config, httpClientHandler);
            var id = iz0g457ikesz55dhxcfa0fk9yy;  // string | ID of the playbook to retrieve.

            try
            {
                // Get a playbook
                Playbook result = apiInstance.GetPlaybook(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybooksApi.GetPlaybook: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetPlaybookWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a playbook
    ApiResponse<Playbook> response = apiInstance.GetPlaybookWithHttpInfo(id);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybooksApi.GetPlaybookWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook to retrieve. |  |

### Return type

[**Playbook**](Playbook.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Playbook. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getplaybookpropertyfields"></a>
# **GetPlaybookPropertyFields**
> List&lt;PropertyField&gt; GetPlaybookPropertyFields (string id, long? updatedSince = null)

Get property fields for a playbook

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
    public class GetPlaybookPropertyFieldsExample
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
            var apiInstance = new PlaybooksApi(httpClient, config, httpClientHandler);
            var id = iz0g457ikesz55dhxcfa0fk9yy;  // string | ID of the playbook to retrieve property fields from.
            var updatedSince = 1602235338837;  // long? | Filter results to only include property fields updated after this timestamp (Unix time in milliseconds). (optional) 

            try
            {
                // Get property fields for a playbook
                List<PropertyField> result = apiInstance.GetPlaybookPropertyFields(id, updatedSince);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybooksApi.GetPlaybookPropertyFields: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetPlaybookPropertyFieldsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get property fields for a playbook
    ApiResponse<List<PropertyField>> response = apiInstance.GetPlaybookPropertyFieldsWithHttpInfo(id, updatedSince);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybooksApi.GetPlaybookPropertyFieldsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook to retrieve property fields from. |  |
| **updatedSince** | **long?** | Filter results to only include property fields updated after this timestamp (Unix time in milliseconds). | [optional]  |

### Return type

[**List&lt;PropertyField&gt;**](PropertyField.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | List of property fields for the playbook. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getplaybooks"></a>
# **GetPlaybooks**
> PlaybookList GetPlaybooks (string teamId, int? page = null, int? perPage = null, string? sort = null, string? direction = null, bool? withArchived = null)

List all playbooks

Retrieve a paged list of playbooks, filtered by team, and sorted by title, number of stages or number of steps.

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
    public class GetPlaybooksExample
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
            var apiInstance = new PlaybooksApi(httpClient, config, httpClientHandler);
            var teamId = 08fmfasq5wit3qyfmq4mjk0rto;  // string | ID of the team to filter by.
            var page = 3;  // int? | Zero-based index of the page to request. (optional)  (default to 0)
            var perPage = 50;  // int? | Number of playbooks to return per page. (optional)  (default to 1000)
            var sort = stages;  // string? | Field to sort the returned playbooks by title, number of stages or total number of steps. (optional)  (default to title)
            var direction = asc;  // string? | Direction (ascending or descending) followed by the sorting of the playbooks. (optional)  (default to asc)
            var withArchived = true;  // bool? | Includes archived playbooks in the result. (optional)  (default to false)

            try
            {
                // List all playbooks
                PlaybookList result = apiInstance.GetPlaybooks(teamId, page, perPage, sort, direction, withArchived);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybooksApi.GetPlaybooks: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetPlaybooksWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List all playbooks
    ApiResponse<PlaybookList> response = apiInstance.GetPlaybooksWithHttpInfo(teamId, page, perPage, sort, direction, withArchived);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybooksApi.GetPlaybooksWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | ID of the team to filter by. |  |
| **page** | **int?** | Zero-based index of the page to request. | [optional] [default to 0] |
| **perPage** | **int?** | Number of playbooks to return per page. | [optional] [default to 1000] |
| **sort** | **string?** | Field to sort the returned playbooks by title, number of stages or total number of steps. | [optional] [default to title] |
| **direction** | **string?** | Direction (ascending or descending) followed by the sorting of the playbooks. | [optional] [default to asc] |
| **withArchived** | **bool?** | Includes archived playbooks in the result. | [optional] [default to false] |

### Return type

[**PlaybookList**](PlaybookList.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A paged list of playbooks. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="reorderplaybookpropertyfields"></a>
# **ReorderPlaybookPropertyFields**
> List&lt;PropertyField&gt; ReorderPlaybookPropertyFields (string id, ReorderPlaybookPropertyFieldsRequest reorderPlaybookPropertyFieldsRequest)

Reorder property fields for a playbook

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
    public class ReorderPlaybookPropertyFieldsExample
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
            var apiInstance = new PlaybooksApi(httpClient, config, httpClientHandler);
            var id = iz0g457ikesz55dhxcfa0fk9yy;  // string | ID of the playbook.
            var reorderPlaybookPropertyFieldsRequest = new ReorderPlaybookPropertyFieldsRequest(); // ReorderPlaybookPropertyFieldsRequest | 

            try
            {
                // Reorder property fields for a playbook
                List<PropertyField> result = apiInstance.ReorderPlaybookPropertyFields(id, reorderPlaybookPropertyFieldsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybooksApi.ReorderPlaybookPropertyFields: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ReorderPlaybookPropertyFieldsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Reorder property fields for a playbook
    ApiResponse<List<PropertyField>> response = apiInstance.ReorderPlaybookPropertyFieldsWithHttpInfo(id, reorderPlaybookPropertyFieldsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybooksApi.ReorderPlaybookPropertyFieldsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook. |  |
| **reorderPlaybookPropertyFieldsRequest** | [**ReorderPlaybookPropertyFieldsRequest**](ReorderPlaybookPropertyFieldsRequest.md) |  |  |

### Return type

[**List&lt;PropertyField&gt;**](PropertyField.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Property fields reordered successfully. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **404** | Resource requested not found. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updateplaybook"></a>
# **UpdatePlaybook**
> void UpdatePlaybook (string id, Playbook? playbook = null)

Update a playbook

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
    public class UpdatePlaybookExample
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
            var apiInstance = new PlaybooksApi(httpClient, config, httpClientHandler);
            var id = iz0g457ikesz55dhxcfa0fk9yy;  // string | ID of the playbook to update.
            var playbook = new Playbook?(); // Playbook? | Playbook payload (optional) 

            try
            {
                // Update a playbook
                apiInstance.UpdatePlaybook(id, playbook);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybooksApi.UpdatePlaybook: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdatePlaybookWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update a playbook
    apiInstance.UpdatePlaybookWithHttpInfo(id, playbook);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybooksApi.UpdatePlaybookWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook to update. |  |
| **playbook** | [**Playbook?**](Playbook?.md) | Playbook payload | [optional]  |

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
| **200** | Playbook succesfully updated. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updateplaybookpropertyfield"></a>
# **UpdatePlaybookPropertyField**
> PropertyField UpdatePlaybookPropertyField (string id, string fieldId, PropertyFieldRequest? propertyFieldRequest = null)

Update a property field for a playbook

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
    public class UpdatePlaybookPropertyFieldExample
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
            var apiInstance = new PlaybooksApi(httpClient, config, httpClientHandler);
            var id = iz0g457ikesz55dhxcfa0fk9yy;  // string | ID of the playbook containing the property field.
            var fieldId = p7fj3k2l5m8n9q1r4s6t8v0w2x;  // string | ID of the property field to update.
            var propertyFieldRequest = new PropertyFieldRequest?(); // PropertyFieldRequest? | Property field update payload (optional) 

            try
            {
                // Update a property field for a playbook
                PropertyField result = apiInstance.UpdatePlaybookPropertyField(id, fieldId, propertyFieldRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybooksApi.UpdatePlaybookPropertyField: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdatePlaybookPropertyFieldWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update a property field for a playbook
    ApiResponse<PropertyField> response = apiInstance.UpdatePlaybookPropertyFieldWithHttpInfo(id, fieldId, propertyFieldRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybooksApi.UpdatePlaybookPropertyFieldWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook containing the property field. |  |
| **fieldId** | **string** | ID of the property field to update. |  |
| **propertyFieldRequest** | [**PropertyFieldRequest?**](PropertyFieldRequest?.md) | Property field update payload | [optional]  |

### Return type

[**PropertyField**](PropertyField.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Property field updated successfully. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

