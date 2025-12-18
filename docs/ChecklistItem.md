# MattermostClient.Net.Model.ChecklistItem

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | A unique, 26 characters long, alphanumeric identifier for the checklist item. | [optional] 
**Title** | **string** | The title of the checklist item. | [optional] 
**State** | **string** | The state of the checklist item. An empty string means that the item is not done. | [optional] 
**StateModified** | **long** | The timestamp for the latest modification of the item&#39;s state, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the item was never modified. | [optional] 
**AssigneeId** | **string** | The identifier of the user that has been assigned to complete this item. If the item has no assignee, this is an empty string. | [optional] 
**AssigneeModified** | **long** | The timestamp for the latest modification of the item&#39;s assignee, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the item never got an assignee. | [optional] 
**Command** | **string** | The slash command associated with this item. If the item has no slash command associated, this is an empty string | [optional] 
**CommandLastRun** | **long** | The timestamp for the latest execution of the item&#39;s command, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the command was never executed. | [optional] 
**Description** | **string** | A detailed description of the checklist item, formatted with Markdown. | [optional] 
**DeleteAt** | **long** | The timestamp for the last time the item was skipped, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the item was never skipped. | [optional] 
**DueDate** | **long** | The timestamp for the due date of the checklist item, formatted as the number of milliseconds since the Unix epoch. It equals 0 if not set. For playbooks, this is a relative timestamp; for runs, this is an absolute timestamp. | [optional] 
**TaskActions** | [**List&lt;ChecklistItemTaskActionsInner&gt;**](ChecklistItemTaskActionsInner.md) | An array of all the task actions associated with this task. | [optional] 
**UpdateAt** | **long** | The timestamp for when this checklist item was last modified, formatted as the number of milliseconds since the Unix epoch. | [optional] 
**ConditionId** | **string** | The ID of the condition that created this checklist item, if any. Empty string if the item was not created by a condition. | [optional] 
**ConditionAction** | **string** | A string that represents the action created as a result of a condition evaluation. Empty string means no action, &#39;hidden&#39; means the item is hidden due to condition not being met, &#39;shown_because_modified&#39; means the item is shown despite condition not being met because it was recently modified. | [optional] 
**ConditionReason** | **string** | A string representation of the condition that affects this checklist item. Empty string if no condition is associated with this item. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

