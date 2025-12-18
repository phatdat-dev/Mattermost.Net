# MattermostClient.Net.Api.PreferencesApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeletePreferences**](PreferencesApi.md#deletepreferences) | **POST** /api/v4/users/{user_id}/preferences/delete | Delete user&#39;s preferences |
| [**GetPreferences**](PreferencesApi.md#getpreferences) | **GET** /api/v4/users/{user_id}/preferences | Get the user&#39;s preferences |
| [**GetPreferencesByCategory**](PreferencesApi.md#getpreferencesbycategory) | **GET** /api/v4/users/{user_id}/preferences/{category} | List a user&#39;s preferences by category |
| [**GetPreferencesByCategoryByName**](PreferencesApi.md#getpreferencesbycategorybyname) | **GET** /api/v4/users/{user_id}/preferences/{category}/name/{preference_name} | Get a specific user preference |
| [**UpdatePreferences**](PreferencesApi.md#updatepreferences) | **PUT** /api/v4/users/{user_id}/preferences | Save the user&#39;s preferences |

<a id="deletepreferences"></a>
# **DeletePreferences**
> StatusOK DeletePreferences (string userId, List<Preference> preference)

Delete user's preferences

Delete a list of the user's preferences. ##### Permissions Must be logged in as the user being updated or have the `edit_other_users` permission. 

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
    public class DeletePreferencesExample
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
            var apiInstance = new PreferencesApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | User GUID
            var preference = new List<Preference>(); // List<Preference> | List of preference objects

            try
            {
                // Delete user's preferences
                StatusOK result = apiInstance.DeletePreferences(userId, preference);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PreferencesApi.DeletePreferences: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeletePreferencesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete user's preferences
    ApiResponse<StatusOK> response = apiInstance.DeletePreferencesWithHttpInfo(userId, preference);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PreferencesApi.DeletePreferencesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | User GUID |  |
| **preference** | [**List&lt;Preference&gt;**](Preference.md) | List of preference objects |  |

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
| **200** | User preferences saved successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getpreferences"></a>
# **GetPreferences**
> List&lt;Preference&gt; GetPreferences (string userId)

Get the user's preferences

Get a list of the user's preferences. ##### Permissions Must be logged in as the user being updated or have the `edit_other_users` permission. 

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
    public class GetPreferencesExample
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
            var apiInstance = new PreferencesApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | User GUID

            try
            {
                // Get the user's preferences
                List<Preference> result = apiInstance.GetPreferences(userId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PreferencesApi.GetPreferences: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetPreferencesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get the user's preferences
    ApiResponse<List<Preference>> response = apiInstance.GetPreferencesWithHttpInfo(userId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PreferencesApi.GetPreferencesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | User GUID |  |

### Return type

[**List&lt;Preference&gt;**](Preference.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | User preferences retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getpreferencesbycategory"></a>
# **GetPreferencesByCategory**
> List&lt;Preference&gt; GetPreferencesByCategory (string userId, string category)

List a user's preferences by category

Lists the current user's stored preferences in the given category. ##### Permissions Must be logged in as the user being updated or have the `edit_other_users` permission. 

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
    public class GetPreferencesByCategoryExample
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
            var apiInstance = new PreferencesApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | User GUID
            var category = "category_example";  // string | The category of a group of preferences

            try
            {
                // List a user's preferences by category
                List<Preference> result = apiInstance.GetPreferencesByCategory(userId, category);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PreferencesApi.GetPreferencesByCategory: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetPreferencesByCategoryWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List a user's preferences by category
    ApiResponse<List<Preference>> response = apiInstance.GetPreferencesByCategoryWithHttpInfo(userId, category);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PreferencesApi.GetPreferencesByCategoryWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | User GUID |  |
| **category** | **string** | The category of a group of preferences |  |

### Return type

[**List&lt;Preference&gt;**](Preference.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A list of all of the current user&#39;s preferences in the given category |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getpreferencesbycategorybyname"></a>
# **GetPreferencesByCategoryByName**
> Preference GetPreferencesByCategoryByName (string userId, string category, string preferenceName)

Get a specific user preference

Gets a single preference for the current user with the given category and name. ##### Permissions Must be logged in as the user being updated or have the `edit_other_users` permission. 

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
    public class GetPreferencesByCategoryByNameExample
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
            var apiInstance = new PreferencesApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | User GUID
            var category = "category_example";  // string | The category of a group of preferences
            var preferenceName = "preferenceName_example";  // string | The name of the preference

            try
            {
                // Get a specific user preference
                Preference result = apiInstance.GetPreferencesByCategoryByName(userId, category, preferenceName);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PreferencesApi.GetPreferencesByCategoryByName: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetPreferencesByCategoryByNameWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a specific user preference
    ApiResponse<Preference> response = apiInstance.GetPreferencesByCategoryByNameWithHttpInfo(userId, category, preferenceName);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PreferencesApi.GetPreferencesByCategoryByNameWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | User GUID |  |
| **category** | **string** | The category of a group of preferences |  |
| **preferenceName** | **string** | The name of the preference |  |

### Return type

[**Preference**](Preference.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A single preference for the current user in the current categorylist of all of the current user&#39;s preferences in the given category.  |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updatepreferences"></a>
# **UpdatePreferences**
> StatusOK UpdatePreferences (string userId, List<Preference> preference)

Save the user's preferences

Save a list of the user's preferences. ##### Permissions Must be logged in as the user being updated or have the `edit_other_users` permission. 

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
    public class UpdatePreferencesExample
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
            var apiInstance = new PreferencesApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | User GUID
            var preference = new List<Preference>(); // List<Preference> | List of preference objects

            try
            {
                // Save the user's preferences
                StatusOK result = apiInstance.UpdatePreferences(userId, preference);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PreferencesApi.UpdatePreferences: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdatePreferencesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Save the user's preferences
    ApiResponse<StatusOK> response = apiInstance.UpdatePreferencesWithHttpInfo(userId, preference);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PreferencesApi.UpdatePreferencesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | User GUID |  |
| **preference** | [**List&lt;Preference&gt;**](Preference.md) | List of preference objects |  |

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
| **200** | User preferences saved successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

