# MattermostClient.Net.Api.CustomProfileAttributesApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CreateCPAField**](CustomProfileAttributesApi.md#createcpafield) | **POST** /api/v4/custom_profile_attributes/fields | Create a Custom Profile Attribute field |
| [**DeleteCPAField**](CustomProfileAttributesApi.md#deletecpafield) | **DELETE** /api/v4/custom_profile_attributes/fields/{field_id} | Delete a Custom Profile Attribute field |
| [**GetCPAGroup**](CustomProfileAttributesApi.md#getcpagroup) | **GET** /api/v4/custom_profile_attributes/group | Get Custom Profile Attribute property group data |
| [**ListAllCPAFields**](CustomProfileAttributesApi.md#listallcpafields) | **GET** /api/v4/custom_profile_attributes/fields | List all the Custom Profile Attributes fields |
| [**ListCPAValues**](CustomProfileAttributesApi.md#listcpavalues) | **GET** /api/v4/users/{user_id}/custom_profile_attributes | List Custom Profile Attribute values |
| [**PatchCPAField**](CustomProfileAttributesApi.md#patchcpafield) | **PATCH** /api/v4/custom_profile_attributes/fields/{field_id} | Patch a Custom Profile Attribute field |
| [**PatchCPAValues**](CustomProfileAttributesApi.md#patchcpavalues) | **PATCH** /api/v4/custom_profile_attributes/values | Patch Custom Profile Attribute values |
| [**PatchCPAValuesForUser**](CustomProfileAttributesApi.md#patchcpavaluesforuser) | **PATCH** /api/v4/users/{user_id}/custom_profile_attributes | Update custom profile attribute values for a user |

<a id="createcpafield"></a>
# **CreateCPAField**
> PropertyField CreateCPAField (CreateCPAFieldRequest? createCPAFieldRequest = null)

Create a Custom Profile Attribute field

Create a new Custom Profile Attribute field on the system.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have `manage_system` permission. 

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
    public class CreateCPAFieldExample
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
            var apiInstance = new CustomProfileAttributesApi(httpClient, config, httpClientHandler);
            var createCPAFieldRequest = new CreateCPAFieldRequest?(); // CreateCPAFieldRequest? |  (optional) 

            try
            {
                // Create a Custom Profile Attribute field
                PropertyField result = apiInstance.CreateCPAField(createCPAFieldRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CustomProfileAttributesApi.CreateCPAField: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateCPAFieldWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a Custom Profile Attribute field
    ApiResponse<PropertyField> response = apiInstance.CreateCPAFieldWithHttpInfo(createCPAFieldRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CustomProfileAttributesApi.CreateCPAFieldWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createCPAFieldRequest** | [**CreateCPAFieldRequest?**](CreateCPAFieldRequest?.md) |  | [optional]  |

### Return type

[**PropertyField**](PropertyField.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Custom Profile Attribute field creation successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletecpafield"></a>
# **DeleteCPAField**
> StatusOK DeleteCPAField (string fieldId)

Delete a Custom Profile Attribute field

Marks a Custom Profile Attribute field and all its values as deleted.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have `manage_system` permission. 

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
    public class DeleteCPAFieldExample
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
            var apiInstance = new CustomProfileAttributesApi(httpClient, config, httpClientHandler);
            var fieldId = "fieldId_example";  // string | Custom Profile Attribute field GUID

            try
            {
                // Delete a Custom Profile Attribute field
                StatusOK result = apiInstance.DeleteCPAField(fieldId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CustomProfileAttributesApi.DeleteCPAField: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteCPAFieldWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a Custom Profile Attribute field
    ApiResponse<StatusOK> response = apiInstance.DeleteCPAFieldWithHttpInfo(fieldId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CustomProfileAttributesApi.DeleteCPAFieldWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **fieldId** | **string** | Custom Profile Attribute field GUID |  |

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
| **200** | Custom Profile Attribute field deletion successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getcpagroup"></a>
# **GetCPAGroup**
> GetCPAGroup200Response GetCPAGroup ()

Get Custom Profile Attribute property group data

Get the property group used for Custom Profile Attributes.  __Minimum server version__: 10.8  ##### Permissions Must be authenticated. 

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
    public class GetCPAGroupExample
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
            var apiInstance = new CustomProfileAttributesApi(httpClient, config, httpClientHandler);

            try
            {
                // Get Custom Profile Attribute property group data
                GetCPAGroup200Response result = apiInstance.GetCPAGroup();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CustomProfileAttributesApi.GetCPAGroup: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetCPAGroupWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get Custom Profile Attribute property group data
    ApiResponse<GetCPAGroup200Response> response = apiInstance.GetCPAGroupWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CustomProfileAttributesApi.GetCPAGroupWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**GetCPAGroup200Response**](GetCPAGroup200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Group fetch successful |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listallcpafields"></a>
# **ListAllCPAFields**
> List&lt;PropertyField&gt; ListAllCPAFields ()

List all the Custom Profile Attributes fields

List all the Custom Profile Attributes fields.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 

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
    public class ListAllCPAFieldsExample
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
            var apiInstance = new CustomProfileAttributesApi(httpClient, config, httpClientHandler);

            try
            {
                // List all the Custom Profile Attributes fields
                List<PropertyField> result = apiInstance.ListAllCPAFields();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CustomProfileAttributesApi.ListAllCPAFields: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListAllCPAFieldsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List all the Custom Profile Attributes fields
    ApiResponse<List<PropertyField>> response = apiInstance.ListAllCPAFieldsWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CustomProfileAttributesApi.ListAllCPAFieldsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**List&lt;PropertyField&gt;**](PropertyField.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Custom Profile Attributes fetch successful. Result may be empty. |  -  |
| **401** | No access token provided |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listcpavalues"></a>
# **ListCPAValues**
> void ListCPAValues (string userId)

List Custom Profile Attribute values

List all the Custom Profile Attributes values for specified user.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have `view members` permission. 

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
    public class ListCPAValuesExample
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
            var apiInstance = new CustomProfileAttributesApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | User GUID

            try
            {
                // List Custom Profile Attribute values
                apiInstance.ListCPAValues(userId);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CustomProfileAttributesApi.ListCPAValues: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListCPAValuesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List Custom Profile Attribute values
    apiInstance.ListCPAValuesWithHttpInfo(userId);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CustomProfileAttributesApi.ListCPAValuesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | User GUID |  |

### Return type

void (empty response body)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, schema


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Custom Profile Attribute values fetch successful. Result may be empty. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="patchcpafield"></a>
# **PatchCPAField**
> PropertyField PatchCPAField (string fieldId, PatchCPAFieldRequest patchCPAFieldRequest)

Patch a Custom Profile Attribute field

Partially update a Custom Profile Attribute field by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must have `manage_system` permission. 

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
    public class PatchCPAFieldExample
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
            var apiInstance = new CustomProfileAttributesApi(httpClient, config, httpClientHandler);
            var fieldId = "fieldId_example";  // string | Custom Profile Attribute field GUID
            var patchCPAFieldRequest = new PatchCPAFieldRequest(); // PatchCPAFieldRequest | Custom Profile Attribute field that is to be updated

            try
            {
                // Patch a Custom Profile Attribute field
                PropertyField result = apiInstance.PatchCPAField(fieldId, patchCPAFieldRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CustomProfileAttributesApi.PatchCPAField: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PatchCPAFieldWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Patch a Custom Profile Attribute field
    ApiResponse<PropertyField> response = apiInstance.PatchCPAFieldWithHttpInfo(fieldId, patchCPAFieldRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CustomProfileAttributesApi.PatchCPAFieldWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **fieldId** | **string** | Custom Profile Attribute field GUID |  |
| **patchCPAFieldRequest** | [**PatchCPAFieldRequest**](PatchCPAFieldRequest.md) | Custom Profile Attribute field that is to be updated |  |

### Return type

[**PropertyField**](PropertyField.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Custom Profile Attribute field patch successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="patchcpavalues"></a>
# **PatchCPAValues**
> List&lt;PatchCPAValuesRequestInner&gt; PatchCPAValues (List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner)

Patch Custom Profile Attribute values

Partially update a set of values on the requester's Custom Profile Attribute fields by providing only the information you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  _This endpoint is experimental._  __Minimum server version__: 10.5  ##### Permissions Must be authenticated. 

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
    public class PatchCPAValuesExample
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
            var apiInstance = new CustomProfileAttributesApi(httpClient, config, httpClientHandler);
            var patchCPAValuesRequestInner = new List<PatchCPAValuesRequestInner>(); // List<PatchCPAValuesRequestInner> | Custom Profile Attribute values that are to be updated

            try
            {
                // Patch Custom Profile Attribute values
                List<PatchCPAValuesRequestInner> result = apiInstance.PatchCPAValues(patchCPAValuesRequestInner);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CustomProfileAttributesApi.PatchCPAValues: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PatchCPAValuesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Patch Custom Profile Attribute values
    ApiResponse<List<PatchCPAValuesRequestInner>> response = apiInstance.PatchCPAValuesWithHttpInfo(patchCPAValuesRequestInner);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CustomProfileAttributesApi.PatchCPAValuesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **patchCPAValuesRequestInner** | [**List&lt;PatchCPAValuesRequestInner&gt;**](PatchCPAValuesRequestInner.md) | Custom Profile Attribute values that are to be updated |  |

### Return type

[**List&lt;PatchCPAValuesRequestInner&gt;**](PatchCPAValuesRequestInner.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Custom Profile Attribute values patch successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="patchcpavaluesforuser"></a>
# **PatchCPAValuesForUser**
> List&lt;PatchCPAValuesRequestInner&gt; PatchCPAValuesForUser (string userId, List<PatchCPAValuesRequestInner> patchCPAValuesRequestInner)

Update custom profile attribute values for a user

Update Custom Profile Attribute field values for a specific user.  _This endpoint is experimental._  __Minimum server version__: 11  ##### Permissions Must have permission to edit the user. Users can only edit their own CPA values unless they are system administrators. 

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
    public class PatchCPAValuesForUserExample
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
            var apiInstance = new CustomProfileAttributesApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | User GUID
            var patchCPAValuesRequestInner = new List<PatchCPAValuesRequestInner>(); // List<PatchCPAValuesRequestInner> | Custom Profile Attribute values that are to be updated

            try
            {
                // Update custom profile attribute values for a user
                List<PatchCPAValuesRequestInner> result = apiInstance.PatchCPAValuesForUser(userId, patchCPAValuesRequestInner);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CustomProfileAttributesApi.PatchCPAValuesForUser: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PatchCPAValuesForUserWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update custom profile attribute values for a user
    ApiResponse<List<PatchCPAValuesRequestInner>> response = apiInstance.PatchCPAValuesForUserWithHttpInfo(userId, patchCPAValuesRequestInner);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CustomProfileAttributesApi.PatchCPAValuesForUserWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | User GUID |  |
| **patchCPAValuesRequestInner** | [**List&lt;PatchCPAValuesRequestInner&gt;**](PatchCPAValuesRequestInner.md) | Custom Profile Attribute values that are to be updated |  |

### Return type

[**List&lt;PatchCPAValuesRequestInner&gt;**](PatchCPAValuesRequestInner.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Custom profile attribute values updated successfully |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

