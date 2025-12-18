# MattermostClient.Net.Model.CreatePlaybookRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Title** | **string** | The title of the playbook. | 
**Description** | **string** | The description of the playbook. | [optional] 
**TeamId** | **string** | The identifier of the team where the playbook is in. | 
**CreatePublicPlaybookRun** | **bool** | A boolean indicating whether the playbook runs created from this playbook should be public or private. | 
**Public** | **bool** | A boolean indicating whether the playbook is licensed as public or private. Required &#39;true&#39; for free tier. | [optional] 
**Checklists** | [**List&lt;CreatePlaybookRequestChecklistsInner&gt;**](CreatePlaybookRequestChecklistsInner.md) | The stages defined by this playbook. | 
**MemberIds** | **List&lt;string&gt;** | The identifiers of all the users that are members of this playbook. | 
**BroadcastChannelIds** | **List&lt;string&gt;** | The IDs of the channels where all the status updates will be broadcasted. The team of the broadcast channel must be the same as the playbook&#39;s team. | [optional] 
**InvitedUserIds** | **List&lt;string&gt;** | A list with the IDs of the members to be automatically invited to the playbook run&#39;s channel as soon as the playbook run is created. | [optional] 
**InviteUsersEnabled** | **bool** | Boolean that indicates whether the members declared in invited_user_ids will be automatically invited. | [optional] 
**DefaultOwnerId** | **string** | User ID of the member that will be automatically assigned as owner as soon as the playbook run is created. If the member is not part of the playbook run&#39;s channel or is not included in the invited_user_ids list, they will be automatically invited to the channel. | [optional] 
**DefaultOwnerEnabled** | **string** | Boolean that indicates whether the member declared in default_owner_id will be automatically assigned as owner. | [optional] 
**AnnouncementChannelId** | **string** | ID of the channel where the playbook run will be automatically announced as soon as the playbook run is created. | [optional] 
**AnnouncementChannelEnabled** | **bool** | Boolean that indicates whether the playbook run creation will be announced in the channel declared in announcement_channel_id. | [optional] 
**WebhookOnCreationUrl** | **string** | An absolute URL where a POST request will be sent as soon as the playbook run is created. The allowed protocols are HTTP and HTTPS. | [optional] 
**WebhookOnCreationEnabled** | **bool** | Boolean that indicates whether the webhook declared in webhook_on_creation_url will be automatically sent. | [optional] 
**WebhookOnStatusUpdateUrl** | **string** | An absolute URL where a POST request will be sent as soon as the playbook run&#39;s status is updated. The allowed protocols are HTTP and HTTPS. | [optional] 
**WebhookOnStatusUpdateEnabled** | **bool** | Boolean that indicates whether the webhook declared in webhook_on_status_update_url will be automatically sent. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

