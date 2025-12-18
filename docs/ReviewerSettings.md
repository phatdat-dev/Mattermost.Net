# MattermostClient.Net.Model.ReviewerSettings

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**CommonReviewers** | **bool** | Whether to use common reviewers across all teams | 
**SystemAdminsAsReviewers** | **bool** | Whether system administrators can act as reviewers | 
**TeamAdminsAsReviewers** | **bool** | Whether team administrators can act as reviewers | 
**CommonReviewerIds** | **List&lt;string&gt;** | List of user IDs designated as common reviewers | 
**TeamReviewersSetting** | [**Dictionary&lt;string, TeamReviewerConfig&gt;**](TeamReviewerConfig.md) | Team-specific reviewer configuration, keyed by team ID | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

