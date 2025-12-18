# MattermostClient.Net.Model.LdapDiagnosticResult

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**TestName** | **string** | Name/type of the diagnostic test being performed | [optional] 
**TestValue** | **string** | The actual test value (filter string or attribute name) | [optional] 
**TotalCount** | **int** | Number of entries found by the filter | [optional] 
**Message** | **string** | Optional success/info message | [optional] 
**Error** | **string** | Optional error message if test failed | [optional] 
**SampleResults** | [**List&lt;LdapDiagnosticResultSampleResultsInner&gt;**](LdapDiagnosticResultSampleResultsInner.md) | Array of sample LDAP entries found | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

