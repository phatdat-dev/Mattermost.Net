# MattermostClient.Net.Model.WebhookOnStatusUpdatePayload

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | A unique, 26 characters long, alphanumeric identifier for the playbook run. | [optional] 
**Name** | **string** | The name of the playbook run. | [optional] 
**Description** | **string** | The description of the playbook run. | [optional] 
**IsActive** | **bool** | True if the playbook run is ongoing; false if the playbook run is ended. | [optional] 
**OwnerUserId** | **string** | The identifier of the user that is commanding the playbook run. | [optional] 
**TeamId** | **string** | The identifier of the team where the playbook run&#39;s channel is in. | [optional] 
**ChannelId** | **string** | The identifier of the playbook run&#39;s channel. | [optional] 
**CreateAt** | **long** | The playbook run creation timestamp, formatted as the number of milliseconds since the Unix epoch. | [optional] 
**EndAt** | **long** | The playbook run finish timestamp, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the playbook run is not finished. | [optional] 
**DeleteAt** | **long** | The playbook run deletion timestamp, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the playbook run is not deleted. | [optional] 
**ActiveStage** | **int** | Zero-based index of the currently active stage. | [optional] 
**ActiveStageTitle** | **string** | The title of the currently active stage. | [optional] 
**PostId** | **string** | If the playbook run was created from a post, this field contains the identifier of such post. If not, this field is empty. | [optional] 
**PlaybookId** | **string** | The identifier of the playbook with from which this playbook run was created. | [optional] 
**Checklists** | [**List&lt;Checklist&gt;**](Checklist.md) |  | [optional] 
**ChannelUrl** | **string** | Absolute URL to the playbook run&#39;s channel. | [optional] 
**DetailsUrl** | **string** | Absolute URL to the playbook run&#39;s details. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

