# MattermostClient.Net.Model.Playbook

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | A unique, 26 characters long, alphanumeric identifier for the playbook. | [optional] 
**Title** | **string** | The title of the playbook. | [optional] 
**Description** | **string** | The description of the playbook. | [optional] 
**TeamId** | **string** | The identifier of the team where the playbook is in. | [optional] 
**CreatePublicPlaybookRun** | **bool** | A boolean indicating whether the playbook runs created from this playbook should be public or private. | [optional] 
**CreateAt** | **long** | The playbook creation timestamp, formatted as the number of milliseconds since the Unix epoch. | [optional] 
**DeleteAt** | **long** | The playbook deletion timestamp, formatted as the number of milliseconds since the Unix epoch. It equals 0 if the playbook is not deleted. | [optional] 
**NumStages** | **long** | The number of stages defined in this playbook. | [optional] 
**NumSteps** | **long** | The total number of steps from all the stages defined in this playbook. | [optional] 
**Checklists** | [**List&lt;Checklist&gt;**](Checklist.md) | The stages defined in this playbook. | [optional] 
**MemberIds** | **List&lt;string&gt;** | The identifiers of all the users that are members of this playbook. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

