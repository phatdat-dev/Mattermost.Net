# MattermostClient.Net.Api.AccessControlApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**AssignAccessControlPolicyToChannels**](AccessControlApi.md#assignaccesscontrolpolicytochannels) | **POST** /api/v4/access_control_policies/{policy_id}/assign | Assign an access control policy to channels |
| [**CheckAccessControlPolicyExpression**](AccessControlApi.md#checkaccesscontrolpolicyexpression) | **POST** /api/v4/access_control_policies/cel/check | Check an access control policy expression |
| [**CreateAccessControlPolicy**](AccessControlApi.md#createaccesscontrolpolicy) | **PUT** /api/v4/access_control_policies | Create an access control policy |
| [**DeleteAccessControlPolicy**](AccessControlApi.md#deleteaccesscontrolpolicy) | **DELETE** /api/v4/access_control_policies/{policy_id} | Delete an access control policy |
| [**GetAccessControlPolicy**](AccessControlApi.md#getaccesscontrolpolicy) | **GET** /api/v4/access_control_policies/{policy_id} | Get an access control policy |
| [**GetAccessControlPolicyAutocompleteFields**](AccessControlApi.md#getaccesscontrolpolicyautocompletefields) | **GET** /api/v4/access_control_policies/cel/autocomplete/fields | Get autocomplete fields for access control policies |
| [**GetCELVisualAST**](AccessControlApi.md#getcelvisualast) | **POST** /api/v4/access_control_policies/cel/visual_ast | Get the visual AST for a CEL expression |
| [**GetChannelAccessControlAttributes**](AccessControlApi.md#getchannelaccesscontrolattributes) | **GET** /api/v4/channels/{channel_id}/access_control/attributes | Get access control attributes for a channel |
| [**GetChannelsForAccessControlPolicy**](AccessControlApi.md#getchannelsforaccesscontrolpolicy) | **GET** /api/v4/access_control_policies/{policy_id}/resources/channels | Get channels for an access control policy |
| [**SearchAccessControlPolicies**](AccessControlApi.md#searchaccesscontrolpolicies) | **POST** /api/v4/access_control_policies/search | Search access control policies |
| [**SearchChannelsForAccessControlPolicy**](AccessControlApi.md#searchchannelsforaccesscontrolpolicy) | **POST** /api/v4/access_control_policies/{policy_id}/resources/channels/search | Search channels for an access control policy |
| [**TestAccessControlPolicyExpression**](AccessControlApi.md#testaccesscontrolpolicyexpression) | **POST** /api/v4/access_control_policies/cel/test | Test an access control policy expression |
| [**UnassignAccessControlPolicyFromChannels**](AccessControlApi.md#unassignaccesscontrolpolicyfromchannels) | **DELETE** /api/v4/access_control_policies/{policy_id}/unassign | Unassign an access control policy from channels |
| [**UpdateAccessControlPoliciesActive**](AccessControlApi.md#updateaccesscontrolpoliciesactive) | **PUT** /api/v4/access_control_policies/activate | Activate or deactivate access control policies |
| [**UpdateAccessControlPolicyActiveStatus**](AccessControlApi.md#updateaccesscontrolpolicyactivestatus) | **GET** /api/v4/access_control_policies/{policy_id}/activate | Activate or deactivate an access control policy |
| [**ValidateExpressionAgainstRequester**](AccessControlApi.md#validateexpressionagainstrequester) | **POST** /api/v4/access_control_policies/cel/validate_requester | Validate if the current user matches a CEL expression |

<a id="assignaccesscontrolpolicytochannels"></a>
# **AssignAccessControlPolicyToChannels**
> StatusOK AssignAccessControlPolicyToChannels (string policyId, AssignAccessControlPolicyToChannelsRequest assignAccessControlPolicyToChannelsRequest)

Assign an access control policy to channels

Assigns an access control policy to a list of channels. ##### Permissions Must have the `manage_system` permission. 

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
    public class AssignAccessControlPolicyToChannelsExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var policyId = "policyId_example";  // string | The ID of the access control policy.
            var assignAccessControlPolicyToChannelsRequest = new AssignAccessControlPolicyToChannelsRequest(); // AssignAccessControlPolicyToChannelsRequest | 

            try
            {
                // Assign an access control policy to channels
                StatusOK result = apiInstance.AssignAccessControlPolicyToChannels(policyId, assignAccessControlPolicyToChannelsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.AssignAccessControlPolicyToChannels: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the AssignAccessControlPolicyToChannelsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Assign an access control policy to channels
    ApiResponse<StatusOK> response = apiInstance.AssignAccessControlPolicyToChannelsWithHttpInfo(policyId, assignAccessControlPolicyToChannelsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.AssignAccessControlPolicyToChannelsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **policyId** | **string** | The ID of the access control policy. |  |
| **assignAccessControlPolicyToChannelsRequest** | [**AssignAccessControlPolicyToChannelsRequest**](AssignAccessControlPolicyToChannelsRequest.md) |  |  |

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
| **200** | Policy assigned to channels successfully. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="checkaccesscontrolpolicyexpression"></a>
# **CheckAccessControlPolicyExpression**
> List&lt;ExpressionError&gt; CheckAccessControlPolicyExpression (CheckAccessControlPolicyExpressionRequest checkAccessControlPolicyExpressionRequest)

Check an access control policy expression

Checks the syntax and validity of an access control policy expression. ##### Permissions Must have the `manage_system` permission. 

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
    public class CheckAccessControlPolicyExpressionExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var checkAccessControlPolicyExpressionRequest = new CheckAccessControlPolicyExpressionRequest(); // CheckAccessControlPolicyExpressionRequest | 

            try
            {
                // Check an access control policy expression
                List<ExpressionError> result = apiInstance.CheckAccessControlPolicyExpression(checkAccessControlPolicyExpressionRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.CheckAccessControlPolicyExpression: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CheckAccessControlPolicyExpressionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Check an access control policy expression
    ApiResponse<List<ExpressionError>> response = apiInstance.CheckAccessControlPolicyExpressionWithHttpInfo(checkAccessControlPolicyExpressionRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.CheckAccessControlPolicyExpressionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **checkAccessControlPolicyExpressionRequest** | [**CheckAccessControlPolicyExpressionRequest**](CheckAccessControlPolicyExpressionRequest.md) |  |  |

### Return type

[**List&lt;ExpressionError&gt;**](ExpressionError.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Expression check result. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createaccesscontrolpolicy"></a>
# **CreateAccessControlPolicy**
> AccessControlPolicy CreateAccessControlPolicy (AccessControlPolicy accessControlPolicy)

Create an access control policy

Creates a new access control policy. ##### Permissions Must have the `manage_system` permission. 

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
    public class CreateAccessControlPolicyExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var accessControlPolicy = new AccessControlPolicy(); // AccessControlPolicy | 

            try
            {
                // Create an access control policy
                AccessControlPolicy result = apiInstance.CreateAccessControlPolicy(accessControlPolicy);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.CreateAccessControlPolicy: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateAccessControlPolicyWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create an access control policy
    ApiResponse<AccessControlPolicy> response = apiInstance.CreateAccessControlPolicyWithHttpInfo(accessControlPolicy);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.CreateAccessControlPolicyWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **accessControlPolicy** | [**AccessControlPolicy**](AccessControlPolicy.md) |  |  |

### Return type

[**AccessControlPolicy**](AccessControlPolicy.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Access control policy created successfully. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deleteaccesscontrolpolicy"></a>
# **DeleteAccessControlPolicy**
> StatusOK DeleteAccessControlPolicy (string policyId)

Delete an access control policy

Deletes an access control policy by its ID. ##### Permissions Must have the `manage_system` permission. 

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
    public class DeleteAccessControlPolicyExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var policyId = "policyId_example";  // string | The ID of the access control policy.

            try
            {
                // Delete an access control policy
                StatusOK result = apiInstance.DeleteAccessControlPolicy(policyId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.DeleteAccessControlPolicy: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteAccessControlPolicyWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete an access control policy
    ApiResponse<StatusOK> response = apiInstance.DeleteAccessControlPolicyWithHttpInfo(policyId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.DeleteAccessControlPolicyWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **policyId** | **string** | The ID of the access control policy. |  |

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
| **200** | Access control policy deleted successfully. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getaccesscontrolpolicy"></a>
# **GetAccessControlPolicy**
> AccessControlPolicy GetAccessControlPolicy (string policyId)

Get an access control policy

Gets a specific access control policy by its ID. ##### Permissions Must have the `manage_system` permission. 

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
    public class GetAccessControlPolicyExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var policyId = "policyId_example";  // string | The ID of the access control policy.

            try
            {
                // Get an access control policy
                AccessControlPolicy result = apiInstance.GetAccessControlPolicy(policyId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.GetAccessControlPolicy: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetAccessControlPolicyWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get an access control policy
    ApiResponse<AccessControlPolicy> response = apiInstance.GetAccessControlPolicyWithHttpInfo(policyId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.GetAccessControlPolicyWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **policyId** | **string** | The ID of the access control policy. |  |

### Return type

[**AccessControlPolicy**](AccessControlPolicy.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Access control policy retrieved successfully. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getaccesscontrolpolicyautocompletefields"></a>
# **GetAccessControlPolicyAutocompleteFields**
> AccessControlFieldsAutocompleteResponse GetAccessControlPolicyAutocompleteFields (int limit, string? after = null)

Get autocomplete fields for access control policies

Provides a list of fields that can be used for autocompletion when creating/editing access control policy expressions. ##### Permissions Must have the `manage_system` permission. 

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
    public class GetAccessControlPolicyAutocompleteFieldsExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var limit = 60;  // int | The maximum number of fields to return. (default to 60)
            var after = "after_example";  // string? | The field ID to start after for pagination. (optional) 

            try
            {
                // Get autocomplete fields for access control policies
                AccessControlFieldsAutocompleteResponse result = apiInstance.GetAccessControlPolicyAutocompleteFields(limit, after);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.GetAccessControlPolicyAutocompleteFields: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetAccessControlPolicyAutocompleteFieldsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get autocomplete fields for access control policies
    ApiResponse<AccessControlFieldsAutocompleteResponse> response = apiInstance.GetAccessControlPolicyAutocompleteFieldsWithHttpInfo(limit, after);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.GetAccessControlPolicyAutocompleteFieldsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **limit** | **int** | The maximum number of fields to return. | [default to 60] |
| **after** | **string?** | The field ID to start after for pagination. | [optional]  |

### Return type

[**AccessControlFieldsAutocompleteResponse**](AccessControlFieldsAutocompleteResponse.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Autocomplete fields retrieved successfully. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getcelvisualast"></a>
# **GetCELVisualAST**
> VisualExpression GetCELVisualAST (CELExpression cELExpression)

Get the visual AST for a CEL expression

Retrieves the visual AST for a CEL expression. ##### Permissions Must have the `manage_system` permission. 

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
    public class GetCELVisualASTExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var cELExpression = new CELExpression(); // CELExpression | 

            try
            {
                // Get the visual AST for a CEL expression
                VisualExpression result = apiInstance.GetCELVisualAST(cELExpression);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.GetCELVisualAST: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetCELVisualASTWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get the visual AST for a CEL expression
    ApiResponse<VisualExpression> response = apiInstance.GetCELVisualASTWithHttpInfo(cELExpression);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.GetCELVisualASTWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **cELExpression** | [**CELExpression**](CELExpression.md) |  |  |

### Return type

[**VisualExpression**](VisualExpression.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Visual AST retrieved successfully. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getchannelaccesscontrolattributes"></a>
# **GetChannelAccessControlAttributes**
> Dictionary&lt;string, Object&gt; GetChannelAccessControlAttributes (string channelId)

Get access control attributes for a channel

Retrieves the effective access control policy attributes for a specific channel. This can be used to understand what attributes are currently being applied to the channel by the access control system. ##### Permissions Must have `read_channel` permission for the specified channel. 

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
    public class GetChannelAccessControlAttributesExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var channelId = "channelId_example";  // string | The ID of the channel.

            try
            {
                // Get access control attributes for a channel
                Dictionary<string, Object> result = apiInstance.GetChannelAccessControlAttributes(channelId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.GetChannelAccessControlAttributes: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetChannelAccessControlAttributesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get access control attributes for a channel
    ApiResponse<Dictionary<string, Object>> response = apiInstance.GetChannelAccessControlAttributesWithHttpInfo(channelId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.GetChannelAccessControlAttributesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **channelId** | **string** | The ID of the channel. |  |

### Return type

**Dictionary<string, Object>**

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Access control attributes retrieved successfully. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getchannelsforaccesscontrolpolicy"></a>
# **GetChannelsForAccessControlPolicy**
> ChannelsWithCount GetChannelsForAccessControlPolicy (string policyId, int limit, string? after = null)

Get channels for an access control policy

Retrieves a paginated list of channels to which a specific access control policy is applied. ##### Permissions Must have the `manage_system` permission. 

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
    public class GetChannelsForAccessControlPolicyExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var policyId = "policyId_example";  // string | The ID of the access control policy.
            var limit = 60;  // int | The maximum number of channels to return. (default to 60)
            var after = "after_example";  // string? | The channel ID to start after for pagination. (optional) 

            try
            {
                // Get channels for an access control policy
                ChannelsWithCount result = apiInstance.GetChannelsForAccessControlPolicy(policyId, limit, after);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.GetChannelsForAccessControlPolicy: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetChannelsForAccessControlPolicyWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get channels for an access control policy
    ApiResponse<ChannelsWithCount> response = apiInstance.GetChannelsForAccessControlPolicyWithHttpInfo(policyId, limit, after);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.GetChannelsForAccessControlPolicyWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **policyId** | **string** | The ID of the access control policy. |  |
| **limit** | **int** | The maximum number of channels to return. | [default to 60] |
| **after** | **string?** | The channel ID to start after for pagination. | [optional]  |

### Return type

[**ChannelsWithCount**](ChannelsWithCount.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Channels retrieved successfully. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchaccesscontrolpolicies"></a>
# **SearchAccessControlPolicies**
> AccessControlPoliciesWithCount SearchAccessControlPolicies (AccessControlPolicySearch accessControlPolicySearch)

Search access control policies

Searches for access control policies based on given criteria. ##### Permissions Must have the `manage_system` permission. 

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
    public class SearchAccessControlPoliciesExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var accessControlPolicySearch = new AccessControlPolicySearch(); // AccessControlPolicySearch | 

            try
            {
                // Search access control policies
                AccessControlPoliciesWithCount result = apiInstance.SearchAccessControlPolicies(accessControlPolicySearch);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.SearchAccessControlPolicies: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchAccessControlPoliciesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search access control policies
    ApiResponse<AccessControlPoliciesWithCount> response = apiInstance.SearchAccessControlPoliciesWithHttpInfo(accessControlPolicySearch);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.SearchAccessControlPoliciesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **accessControlPolicySearch** | [**AccessControlPolicySearch**](AccessControlPolicySearch.md) |  |  |

### Return type

[**AccessControlPoliciesWithCount**](AccessControlPoliciesWithCount.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Search results for access control policies. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchchannelsforaccesscontrolpolicy"></a>
# **SearchChannelsForAccessControlPolicy**
> ChannelsWithCount SearchChannelsForAccessControlPolicy (string policyId, ChannelSearch channelSearch)

Search channels for an access control policy

Searches for channels associated with a specific access control policy based on search criteria. ##### Permissions Must have the `manage_system` permission. 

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
    public class SearchChannelsForAccessControlPolicyExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var policyId = "policyId_example";  // string | The ID of the access control policy.
            var channelSearch = new ChannelSearch(); // ChannelSearch | 

            try
            {
                // Search channels for an access control policy
                ChannelsWithCount result = apiInstance.SearchChannelsForAccessControlPolicy(policyId, channelSearch);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.SearchChannelsForAccessControlPolicy: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchChannelsForAccessControlPolicyWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search channels for an access control policy
    ApiResponse<ChannelsWithCount> response = apiInstance.SearchChannelsForAccessControlPolicyWithHttpInfo(policyId, channelSearch);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.SearchChannelsForAccessControlPolicyWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **policyId** | **string** | The ID of the access control policy. |  |
| **channelSearch** | [**ChannelSearch**](ChannelSearch.md) |  |  |

### Return type

[**ChannelsWithCount**](ChannelsWithCount.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Channel search results retrieved successfully. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="testaccesscontrolpolicyexpression"></a>
# **TestAccessControlPolicyExpression**
> AccessControlPolicyTestResponse TestAccessControlPolicyExpression (QueryExpressionParams queryExpressionParams)

Test an access control policy expression

Tests an access control policy expression against users to see who would be affected. ##### Permissions Must have the `manage_system` permission. 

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
    public class TestAccessControlPolicyExpressionExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var queryExpressionParams = new QueryExpressionParams(); // QueryExpressionParams | 

            try
            {
                // Test an access control policy expression
                AccessControlPolicyTestResponse result = apiInstance.TestAccessControlPolicyExpression(queryExpressionParams);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.TestAccessControlPolicyExpression: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TestAccessControlPolicyExpressionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Test an access control policy expression
    ApiResponse<AccessControlPolicyTestResponse> response = apiInstance.TestAccessControlPolicyExpressionWithHttpInfo(queryExpressionParams);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.TestAccessControlPolicyExpressionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **queryExpressionParams** | [**QueryExpressionParams**](QueryExpressionParams.md) |  |  |

### Return type

[**AccessControlPolicyTestResponse**](AccessControlPolicyTestResponse.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Expression test result. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="unassignaccesscontrolpolicyfromchannels"></a>
# **UnassignAccessControlPolicyFromChannels**
> StatusOK UnassignAccessControlPolicyFromChannels (string policyId, UnassignAccessControlPolicyFromChannelsRequest unassignAccessControlPolicyFromChannelsRequest)

Unassign an access control policy from channels

Unassigns an access control policy from a list of channels. ##### Permissions Must have the `manage_system` permission. 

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
    public class UnassignAccessControlPolicyFromChannelsExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var policyId = "policyId_example";  // string | The ID of the access control policy.
            var unassignAccessControlPolicyFromChannelsRequest = new UnassignAccessControlPolicyFromChannelsRequest(); // UnassignAccessControlPolicyFromChannelsRequest | 

            try
            {
                // Unassign an access control policy from channels
                StatusOK result = apiInstance.UnassignAccessControlPolicyFromChannels(policyId, unassignAccessControlPolicyFromChannelsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.UnassignAccessControlPolicyFromChannels: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UnassignAccessControlPolicyFromChannelsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Unassign an access control policy from channels
    ApiResponse<StatusOK> response = apiInstance.UnassignAccessControlPolicyFromChannelsWithHttpInfo(policyId, unassignAccessControlPolicyFromChannelsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.UnassignAccessControlPolicyFromChannelsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **policyId** | **string** | The ID of the access control policy. |  |
| **unassignAccessControlPolicyFromChannelsRequest** | [**UnassignAccessControlPolicyFromChannelsRequest**](UnassignAccessControlPolicyFromChannelsRequest.md) |  |  |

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
| **200** | Policy unassigned from channels successfully. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updateaccesscontrolpoliciesactive"></a>
# **UpdateAccessControlPoliciesActive**
> AccessControlPolicy UpdateAccessControlPoliciesActive (AccessControlPolicyActiveUpdateRequest accessControlPolicyActiveUpdateRequest)

Activate or deactivate access control policies

Updates the active status of access control policies.  ##### Permissions Must have the `manage_system` permission. OR be a channel admin with manage_channel_access_rules permission for the specified channels. 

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
    public class UpdateAccessControlPoliciesActiveExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var accessControlPolicyActiveUpdateRequest = new AccessControlPolicyActiveUpdateRequest(); // AccessControlPolicyActiveUpdateRequest | 

            try
            {
                // Activate or deactivate access control policies
                AccessControlPolicy result = apiInstance.UpdateAccessControlPoliciesActive(accessControlPolicyActiveUpdateRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.UpdateAccessControlPoliciesActive: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateAccessControlPoliciesActiveWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Activate or deactivate access control policies
    ApiResponse<AccessControlPolicy> response = apiInstance.UpdateAccessControlPoliciesActiveWithHttpInfo(accessControlPolicyActiveUpdateRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.UpdateAccessControlPoliciesActiveWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **accessControlPolicyActiveUpdateRequest** | [**AccessControlPolicyActiveUpdateRequest**](AccessControlPolicyActiveUpdateRequest.md) |  |  |

### Return type

[**AccessControlPolicy**](AccessControlPolicy.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Access control policies active status updated successfully. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updateaccesscontrolpolicyactivestatus"></a>
# **UpdateAccessControlPolicyActiveStatus**
> StatusOK UpdateAccessControlPolicyActiveStatus (string policyId, bool active)

Activate or deactivate an access control policy

Updates the active status of an access control policy. ##### Permissions Must have the `manage_system` permission. 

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
    public class UpdateAccessControlPolicyActiveStatusExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var policyId = "policyId_example";  // string | The ID of the access control policy.
            var active = true;  // bool | Set to \"true\" to activate, \"false\" to deactivate.

            try
            {
                // Activate or deactivate an access control policy
                StatusOK result = apiInstance.UpdateAccessControlPolicyActiveStatus(policyId, active);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.UpdateAccessControlPolicyActiveStatus: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateAccessControlPolicyActiveStatusWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Activate or deactivate an access control policy
    ApiResponse<StatusOK> response = apiInstance.UpdateAccessControlPolicyActiveStatusWithHttpInfo(policyId, active);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.UpdateAccessControlPolicyActiveStatusWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **policyId** | **string** | The ID of the access control policy. |  |
| **active** | **bool** | Set to \&quot;true\&quot; to activate, \&quot;false\&quot; to deactivate. |  |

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
| **200** | Policy active status updated successfully. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **404** | Resource not found |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="validateexpressionagainstrequester"></a>
# **ValidateExpressionAgainstRequester**
> ValidateExpressionAgainstRequester200Response ValidateExpressionAgainstRequester (ValidateExpressionAgainstRequesterRequest validateExpressionAgainstRequesterRequest)

Validate if the current user matches a CEL expression

Validates whether the current authenticated user matches the given CEL expression. This is used to determine if a channel admin can test expressions they match. ##### Permissions Must have `manage_system` permission OR be a channel admin for the specified channel (channelId required for channel admins). 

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
    public class ValidateExpressionAgainstRequesterExample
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
            var apiInstance = new AccessControlApi(httpClient, config, httpClientHandler);
            var validateExpressionAgainstRequesterRequest = new ValidateExpressionAgainstRequesterRequest(); // ValidateExpressionAgainstRequesterRequest | 

            try
            {
                // Validate if the current user matches a CEL expression
                ValidateExpressionAgainstRequester200Response result = apiInstance.ValidateExpressionAgainstRequester(validateExpressionAgainstRequesterRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccessControlApi.ValidateExpressionAgainstRequester: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ValidateExpressionAgainstRequesterWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Validate if the current user matches a CEL expression
    ApiResponse<ValidateExpressionAgainstRequester200Response> response = apiInstance.ValidateExpressionAgainstRequesterWithHttpInfo(validateExpressionAgainstRequesterRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccessControlApi.ValidateExpressionAgainstRequesterWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **validateExpressionAgainstRequesterRequest** | [**ValidateExpressionAgainstRequesterRequest**](ValidateExpressionAgainstRequesterRequest.md) |  |  |

### Return type

[**ValidateExpressionAgainstRequester200Response**](ValidateExpressionAgainstRequester200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Validation result returned successfully. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

