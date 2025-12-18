# MattermostClient.Net.Model.SearchChannelsForRetentionPolicyRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Term** | **string** | The string to search in the channel name, display name, and purpose. | [optional] 
**TeamIds** | **List&lt;string&gt;** | Filters results to channels belonging to the given team ids  | [optional] 
**Public** | **bool** | Filters results to only return Public / Open channels, can be used in conjunction with &#x60;private&#x60; to return both &#x60;public&#x60; and &#x60;private&#x60; channels  | [optional] 
**Private** | **bool** | Filters results to only return Private channels, can be used in conjunction with &#x60;public&#x60; to return both &#x60;private&#x60; and &#x60;public&#x60; channels  | [optional] 
**Deleted** | **bool** | Filters results to only return deleted / archived channels  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

