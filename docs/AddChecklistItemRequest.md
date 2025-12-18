# MattermostClient.Net.Model.AddChecklistItemRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Title** | **string** | The title of the checklist item. | 
**State** | **string** | The state of the checklist item. An empty string means that the item is not done. | [optional] 
**StateModified** | **long** | The timestamp for the latest modification of the item&#39;s state, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the item was never modified. | [optional] 
**AssigneeId** | **string** | The identifier of the user that has been assigned to complete this item. If the item has no assignee, this is an empty string. | [optional] 
**AssigneeModified** | **long** | The timestamp for the latest modification of the item&#39;s assignee, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the item never got an assignee. | [optional] 
**Command** | **string** | The slash command associated with this item. If the item has no slash command associated, this is an empty string | [optional] 
**CommandLastRun** | **long** | The timestamp for the latest execution of the item&#39;s command, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the command was never executed. | [optional] 
**Description** | **string** | A detailed description of the checklist item, formatted with Markdown. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

