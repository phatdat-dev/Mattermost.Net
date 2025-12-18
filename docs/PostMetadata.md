# MattermostClient.Net.Model.PostMetadata
Additional information used to display a post.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Embeds** | [**List&lt;PostMetadataEmbedsInner&gt;**](PostMetadataEmbedsInner.md) | Information about content embedded in the post including OpenGraph previews, image link previews, and message attachments. This field will be null if the post does not contain embedded content.  | [optional] 
**Emojis** | [**List&lt;Emoji&gt;**](Emoji.md) | The custom emojis that appear in this point or have been used in reactions to this post. This field will be null if the post does not contain custom emojis.  | [optional] 
**Files** | [**List&lt;FileInfo&gt;**](FileInfo.md) | The FileInfo objects for any files attached to the post. This field will be null if the post does not have any file attachments.  | [optional] 
**Images** | [**List&lt;PostMetadataImagesInner&gt;**](PostMetadataImagesInner.md) | An object mapping the URL of an external image to an object containing the dimensions of that image. This field will be null if the post or its embedded content does not reference any external images.  | [optional] 
**Reactions** | [**List&lt;Reaction&gt;**](Reaction.md) | Any reactions made to this point. This field will be null if no reactions have been made to this post.  | [optional] 
**Priority** | [**PostMetadataPriority**](PostMetadataPriority.md) |  | [optional] 
**Acknowledgements** | [**List&lt;PostAcknowledgement&gt;**](PostAcknowledgement.md) | Any acknowledgements made to this point.  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

