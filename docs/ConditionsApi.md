# MattermostClient.Net.Api.ConditionsApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CreatePlaybookCondition**](ConditionsApi.md#createplaybookcondition) | **POST** /plugins/playbooks/api/v0/playbooks/{id}/conditions | Create a playbook condition |
| [**DeletePlaybookCondition**](ConditionsApi.md#deleteplaybookcondition) | **DELETE** /plugins/playbooks/api/v0/playbooks/{id}/conditions/{conditionID} | Delete a playbook condition |
| [**GetPlaybookConditions**](ConditionsApi.md#getplaybookconditions) | **GET** /plugins/playbooks/api/v0/playbooks/{id}/conditions | List playbook conditions |
| [**GetRunConditions**](ConditionsApi.md#getrunconditions) | **GET** /plugins/playbooks/api/v0/runs/{id}/conditions | List run conditions |
| [**UpdatePlaybookCondition**](ConditionsApi.md#updateplaybookcondition) | **PUT** /plugins/playbooks/api/v0/playbooks/{id}/conditions/{conditionID} | Update a playbook condition |

<a id="createplaybookcondition"></a>
# **CreatePlaybookCondition**
> Condition CreatePlaybookCondition (string id, Condition? condition = null)

Create a playbook condition

Create a new condition for a playbook.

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
    public class CreatePlaybookConditionExample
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
            var apiInstance = new ConditionsApi(httpClient, config, httpClientHandler);
            var id = iz0g457ikesz55dhxcfa0fk9yy;  // string | ID of the playbook to create a condition for.
            var condition = new Condition?(); // Condition? | Condition payload. (optional) 

            try
            {
                // Create a playbook condition
                Condition result = apiInstance.CreatePlaybookCondition(id, condition);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ConditionsApi.CreatePlaybookCondition: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreatePlaybookConditionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a playbook condition
    ApiResponse<Condition> response = apiInstance.CreatePlaybookConditionWithHttpInfo(id, condition);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ConditionsApi.CreatePlaybookConditionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook to create a condition for. |  |
| **condition** | [**Condition?**](Condition?.md) | Condition payload. | [optional]  |

### Return type

[**Condition**](Condition.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Created condition. |  * Location - Location of the created condition. <br>  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deleteplaybookcondition"></a>
# **DeletePlaybookCondition**
> void DeletePlaybookCondition (string id, string conditionID)

Delete a playbook condition

Delete a condition from a playbook. Run conditions cannot be deleted as they are read-only snapshots.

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
    public class DeletePlaybookConditionExample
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
            var apiInstance = new ConditionsApi(httpClient, config, httpClientHandler);
            var id = iz0g457ikesz55dhxcfa0fk9yy;  // string | ID of the playbook.
            var conditionID = abc123def456ghi789;  // string | ID of the condition to delete.

            try
            {
                // Delete a playbook condition
                apiInstance.DeletePlaybookCondition(id, conditionID);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ConditionsApi.DeletePlaybookCondition: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeletePlaybookConditionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a playbook condition
    apiInstance.DeletePlaybookConditionWithHttpInfo(id, conditionID);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ConditionsApi.DeletePlaybookConditionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook. |  |
| **conditionID** | **string** | ID of the condition to delete. |  |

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
| **204** | Condition successfully deleted. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **404** | Resource requested not found. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getplaybookconditions"></a>
# **GetPlaybookConditions**
> ConditionList GetPlaybookConditions (string id, int? page = null, int? perPage = null)

List playbook conditions

Retrieve a paged list of conditions for a playbook.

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
    public class GetPlaybookConditionsExample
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
            var apiInstance = new ConditionsApi(httpClient, config, httpClientHandler);
            var id = iz0g457ikesz55dhxcfa0fk9yy;  // string | ID of the playbook to retrieve conditions from.
            var page = 0;  // int? | Zero-based index of the page to request. (optional)  (default to 0)
            var perPage = 20;  // int? | Number of conditions to return per page. (optional)  (default to 20)

            try
            {
                // List playbook conditions
                ConditionList result = apiInstance.GetPlaybookConditions(id, page, perPage);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ConditionsApi.GetPlaybookConditions: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetPlaybookConditionsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List playbook conditions
    ApiResponse<ConditionList> response = apiInstance.GetPlaybookConditionsWithHttpInfo(id, page, perPage);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ConditionsApi.GetPlaybookConditionsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook to retrieve conditions from. |  |
| **page** | **int?** | Zero-based index of the page to request. | [optional] [default to 0] |
| **perPage** | **int?** | Number of conditions to return per page. | [optional] [default to 20] |

### Return type

[**ConditionList**](ConditionList.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A paged list of playbook conditions. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getrunconditions"></a>
# **GetRunConditions**
> ConditionList GetRunConditions (string id, int? page = null, int? perPage = null)

List run conditions

Retrieve a paged list of conditions for a run. Run conditions are read-only snapshots copied from the playbook.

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
    public class GetRunConditionsExample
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
            var apiInstance = new ConditionsApi(httpClient, config, httpClientHandler);
            var id = mx3xyzdojfgyfdx8sc8of1gdme;  // string | ID of the run to retrieve conditions from.
            var page = 0;  // int? | Zero-based index of the page to request. (optional)  (default to 0)
            var perPage = 20;  // int? | Number of conditions to return per page. (optional)  (default to 20)

            try
            {
                // List run conditions
                ConditionList result = apiInstance.GetRunConditions(id, page, perPage);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ConditionsApi.GetRunConditions: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetRunConditionsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List run conditions
    ApiResponse<ConditionList> response = apiInstance.GetRunConditionsWithHttpInfo(id, page, perPage);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ConditionsApi.GetRunConditionsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the run to retrieve conditions from. |  |
| **page** | **int?** | Zero-based index of the page to request. | [optional] [default to 0] |
| **perPage** | **int?** | Number of conditions to return per page. | [optional] [default to 20] |

### Return type

[**ConditionList**](ConditionList.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A paged list of run conditions. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **404** | Resource requested not found. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updateplaybookcondition"></a>
# **UpdatePlaybookCondition**
> Condition UpdatePlaybookCondition (string id, string conditionID, Condition? condition = null)

Update a playbook condition

Update an existing condition for a playbook.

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
    public class UpdatePlaybookConditionExample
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
            var apiInstance = new ConditionsApi(httpClient, config, httpClientHandler);
            var id = iz0g457ikesz55dhxcfa0fk9yy;  // string | ID of the playbook.
            var conditionID = abc123def456ghi789;  // string | ID of the condition to update.
            var condition = new Condition?(); // Condition? | Updated condition payload. (optional) 

            try
            {
                // Update a playbook condition
                Condition result = apiInstance.UpdatePlaybookCondition(id, conditionID, condition);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ConditionsApi.UpdatePlaybookCondition: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdatePlaybookConditionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update a playbook condition
    ApiResponse<Condition> response = apiInstance.UpdatePlaybookConditionWithHttpInfo(id, conditionID, condition);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ConditionsApi.UpdatePlaybookConditionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook. |  |
| **conditionID** | **string** | ID of the condition to update. |  |
| **condition** | [**Condition?**](Condition?.md) | Updated condition payload. | [optional]  |

### Return type

[**Condition**](Condition.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Updated condition. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **404** | Resource requested not found. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

