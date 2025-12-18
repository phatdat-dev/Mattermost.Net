# MattermostClient.Net.Model.PlaybookRunList

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**TotalCount** | **int** | The total number of playbook runs in the list, regardless of the paging. | [optional] 
**PageCount** | **int** | The total number of pages. This depends on the total number of playbook runs in the database and the per_page parameter sent with the request. | [optional] 
**HasMore** | **bool** | A boolean describing whether there are more pages after the currently returned. | [optional] 
**Items** | [**List&lt;PlaybookRun&gt;**](PlaybookRun.md) | The playbook runs in this page. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

