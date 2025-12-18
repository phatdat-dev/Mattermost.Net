# MattermostClient.Net.Model.AccessControlPolicySearch

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Term** | **string** | The search term to match against policy names or display names. | [optional] 
**Type** | **string** | The type of policy (e.g., &#39;parent&#39; or &#39;channel&#39;). | [optional] 
**ParentId** | **string** | The ID of the parent policy to search within. | [optional] 
**Ids** | **List&lt;string&gt;** | List of policy IDs to filter by. | [optional] 
**Active** | **bool** | Filter policies by active status. | [optional] 
**IncludeChildren** | **bool** | Whether to include child policies in the result. | [optional] 
**Cursor** | [**AccessControlPolicyCursor**](AccessControlPolicyCursor.md) |  | [optional] 
**Limit** | **int** | The maximum number of policies to return. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

