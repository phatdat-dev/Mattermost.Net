# MattermostClient.Net.Model.ConditionExprV1
A logical condition expression that can combine multiple conditions using AND/OR operators, or perform field comparisons using Is/IsNot operators.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**And** | [**List&lt;ConditionExprV1&gt;**](ConditionExprV1.md) | Logical AND operation. All conditions in the array must be true. | [optional] 
**Or** | [**List&lt;ConditionExprV1&gt;**](ConditionExprV1.md) | Logical OR operation. At least one condition in the array must be true. | [optional] 
**Is** | [**ComparisonCondition**](ComparisonCondition.md) |  | [optional] 
**IsNot** | [**ComparisonCondition**](ComparisonCondition.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

