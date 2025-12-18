# MattermostClient.Net.Model.SubmitPerformanceReportRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**VarVersion** | **string** | An identifier for the schema of the data being submitted which currently must be \&quot;0.1.0\&quot; | 
**ClientId** | **string** | Not currently used | [optional] 
**Labels** | **List&lt;string&gt;** | Labels to be applied to all metrics when recorded by the metrics backend | [optional] 
**Start** | **long** | The time in milliseconds of the first metric in this report | 
**End** | **long** | The time in milliseconds of the last metric in this report | 
**Counters** | [**List&lt;SubmitPerformanceReportRequestCountersInner&gt;**](SubmitPerformanceReportRequestCountersInner.md) | An array of counter metrics to be reported | [optional] 
**Histograms** | [**List&lt;SubmitPerformanceReportRequestHistogramsInner&gt;**](SubmitPerformanceReportRequestHistogramsInner.md) | An array of histogram measurements to be reported | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

