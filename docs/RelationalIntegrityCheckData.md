# MattermostClient.Net.Model.RelationalIntegrityCheckData
an object containing the results of a relational integrity check.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ParentName** | **string** | the name of the parent relation (table). | [optional] 
**ChildName** | **string** | the name of the child relation (table). | [optional] 
**ParentIdAttr** | **string** | the name of the attribute (column) containing the parent id. | [optional] 
**ChildIdAttr** | **string** | the name of the attribute (column) containing the child id. | [optional] 
**Records** | [**List&lt;OrphanedRecord&gt;**](OrphanedRecord.md) | the list of orphaned records found. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

