# MattermostClient.Net.Model.Condition

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | A unique, 26 characters long, alphanumeric identifier for the condition. | [optional] 
**ConditionExpr** | [**ConditionExprV1**](ConditionExprV1.md) |  | 
**VarVersion** | **int** | Version number of the condition expression format. Currently only version 1 is supported. | 
**PlaybookId** | **string** | The identifier of the playbook this condition belongs to. | [optional] 
**RunId** | **string** | If this is a run condition (read-only snapshot), the identifier of the run. Empty for playbook conditions. | [optional] 
**CreateAt** | **long** | The condition creation timestamp, formatted as the number of milliseconds since the Unix epoch. | [optional] 
**UpdateAt** | **long** | The condition update timestamp, formatted as the number of milliseconds since the Unix epoch. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

