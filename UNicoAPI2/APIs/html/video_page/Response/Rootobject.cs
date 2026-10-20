
using System;
using System.Runtime.Serialization;

namespace UNicoAPI2.APIs.html.video_page.Response
{

    public class Rootobject
    {
        public Meta meta { get; set; }
        public Data data { get; set; }
    }

    public class Meta
    {
        public int status { get; set; }
        public string code { get; set; }
    }

    public class Data
    {
        public Metadata metadata { get; set; }
        public Googletagmanager googleTagManager { get; set; }
        public Response response { get; set; }
    }

    public class Metadata
    {
        public string title { get; set; }
        public Linktag[] linkTags { get; set; }
        public Metatag[] metaTags { get; set; }
        public Jsonld[] jsonLds { get; set; }
    }

    public class Linktag
    {
        public string rel { get; set; }
        public string href { get; set; }
        public object attrs { get; set; }
    }

    public class Metatag
    {
        public string name { get; set; }
        public string content { get; set; }
        public string property { get; set; }
    }

    public class Jsonld
    {
        public string context { get; set; }
        public string type { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string caption { get; set; }
        public string url { get; set; }
        public string duration { get; set; }
        public string uploadDate { get; set; }
        public string embedUrl { get; set; }
        public Interactionstatistic[] interactionStatistic { get; set; }
        public Thumbnail[] thumbnail { get; set; }
        public string[] thumbnailUrl { get; set; }
        public bool requiresSubscription { get; set; }
        public bool isAccessibleForFree { get; set; }
        public int commentCount { get; set; }
        public string keywords { get; set; }
        public string genre { get; set; }
        public string playerType { get; set; }
        public Provider provider { get; set; }
        public Author author { get; set; }
        public Itemlistelement[] itemListElement { get; set; }
    }

    public class Provider
    {
        public string type { get; set; }
        public string name { get; set; }
    }

    public class Author
    {
        public string type { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string url { get; set; }
    }

    public class Interactionstatistic
    {
        public string type { get; set; }
        public string interactionType { get; set; }
        public int userInteractionCount { get; set; }
    }

    public class Thumbnail
    {
        public string type { get; set; }
        public string url { get; set; }
        public int width { get; set; }
        public int height { get; set; }
    }

    public class Itemlistelement
    {
        public string type { get; set; }
        public int position { get; set; }
        public string item { get; set; }
        public string name { get; set; }
    }

    public class Googletagmanager
    {
        public User user { get; set; }
        public Content content { get; set; }
    }

    public class User
    {
        public string login_status { get; set; }
        public string user_id { get; set; }
        public string member_status { get; set; }
        public string ui_area { get; set; }
        public string ui_lang { get; set; }
    }

    public class Content
    {
        public string player_type { get; set; }
        public string genre { get; set; }
        public string content_type { get; set; }
    }

    public class Response
    {
        public object ads { get; set; }
        public Basevideo baseVideo { get; set; }
        public object category { get; set; }
        public object channel { get; set; }
        public Client client { get; set; }
        public Comment comment { get; set; }
        public object community { get; set; }
        public Easycomment easyComment { get; set; }
        public External external { get; set; }
        public Genre genre { get; set; }
        public Marquee marquee { get; set; }
        public Media media { get; set; }
        public string okReason { get; set; }
        public Owner owner { get; set; }
        public Payment payment { get; set; }
        public Pcwatchpage pcWatchPage { get; set; }
        public Player player { get; set; }
        public object ppv { get; set; }
        public Ranking ranking { get; set; }
        public Series series { get; set; }
        public object smartphone { get; set; }
        public System system { get; set; }
        public Tag tag { get; set; }
        public Video3 video { get; set; }
        public Videoads videoAds { get; set; }
        public object videoLive { get; set; }
        public Viewer4 viewer { get; set; }
        public Waku waku { get; set; }
        public Pcweb pcweb { get; set; }
    }

    public class Basevideo
    {
        public object baseVideoId { get; set; }
        public object contentType { get; set; }
        public object title { get; set; }
        public object thumbnail { get; set; }
    }

    public class Client
    {
        public string nicosid { get; set; }
        public string watchId { get; set; }
        public string watchTrackId { get; set; }
    }

    public class Comment
    {
        public Server server { get; set; }
        public Keys keys { get; set; }
        public Layer[] layers { get; set; }
        public Thread[] threads { get; set; }
        public Ng ng { get; set; }
        public bool isAttentionRequired { get; set; }
        public Nvcomment nvComment { get; set; }
        public Assist assist { get; set; }
    }

    public class Server
    {
        public string url { get; set; }
    }

    public class Keys
    {
        public string userKey { get; set; }
    }

    public class Ng
    {
        public Ngscore ngScore { get; set; }
        public object[] channel { get; set; }
        public object[] owner { get; set; }
        public Viewer viewer { get; set; }
    }

    public class Ngscore
    {
        public bool isDisabled { get; set; }
    }

    public class Viewer
    {
        public int revision { get; set; }
        public int count { get; set; }
        public Item[] items { get; set; }
    }

    public class Item
    {
        public string type { get; set; }
        public string source { get; set; }
        public string registeredAt { get; set; }
    }

    [DataContract]
    public class Nvcomment
    {
        [DataMember]
        public string threadKey { get; set; }
        [DataMember]
        public string server { get; set; }
        [DataMember(Name = "params")]
        public Params _params { get; set; }
    }

    public class Params
    {
        public Target[] targets { get; set; }
        public string language { get; set; }
    }

    public class Target
    {
        public string id { get; set; }
        public string fork { get; set; }
    }

    public class Assist
    {
        public int sectionDurationSec { get; set; }
        public int minMatchCharacters { get; set; }
        public int ignorePostElapsedTimeSec { get; set; }
        public int ignoreCommentNgScoreThreshold { get; set; }
        public int[][] commentCountThresholdList { get; set; }
        public int buttonDisplayDurationSec { get; set; }
        public int buttonDisplayOffsetSec { get; set; }
    }

    public class Layer
    {
        public int index { get; set; }
        public bool isTranslucent { get; set; }
        public Threadid[] threadIds { get; set; }
    }

    public class Threadid
    {
        public int id { get; set; }
        public int fork { get; set; }
        public string forkLabel { get; set; }
    }

    public class Thread
    {
        public int id { get; set; }
        public int fork { get; set; }
        public string forkLabel { get; set; }
        public string videoId { get; set; }
        public bool isActive { get; set; }
        public bool isDefaultPostTarget { get; set; }
        public bool isEasyCommentPostTarget { get; set; }
        public bool isLeafRequired { get; set; }
        public bool isOwnerThread { get; set; }
        public bool isThreadkeyRequired { get; set; }
        public object threadkey { get; set; }
        public bool is184Forced { get; set; }
        public bool hasNicoscript { get; set; }
        public string label { get; set; }
        public int postkeyStatus { get; set; }
        public string server { get; set; }
    }

    public class Easycomment
    {
        public object[] phrases { get; set; }
    }

    public class External
    {
        public Commons commons { get; set; }
        public Ichiba ichiba { get; set; }
    }

    public class Commons
    {
        public bool hasContentTree { get; set; }
    }

    public class Ichiba
    {
        public bool isEnabled { get; set; }
    }

    public class Genre
    {
        public string key { get; set; }
        public string label { get; set; }
        public bool isImmoral { get; set; }
        public bool isDisabled { get; set; }
        public bool isNotSet { get; set; }
    }

    public class Marquee
    {
        public bool isDisabled { get; set; }
        public object tagRelatedLead { get; set; }
    }

    public class Media
    {
        public Domand domand { get; set; }
        public object delivery { get; set; }
        public object deliveryLegacy { get; set; }
    }

    public class Domand
    {
        public Video[] videos { get; set; }
        public Audio[] audios { get; set; }
        public bool isStoryboardAvailable { get; set; }
        public string accessRightKey { get; set; }
    }

    public class Video
    {
        public string id { get; set; }
        public bool isAvailable { get; set; }
        public string label { get; set; }
        public int bitRate { get; set; }
        public int width { get; set; }
        public int height { get; set; }
        public int qualityLevel { get; set; }
        public int recommendedHighestAudioQualityLevel { get; set; }
    }

    public class Audio
    {
        public string id { get; set; }
        public bool isAvailable { get; set; }
        public int bitRate { get; set; }
        public int samplingRate { get; set; }
        public float integratedLoudness { get; set; }
        public float truePeak { get; set; }
        public int qualityLevel { get; set; }
        public Loudnesscollection[] loudnessCollection { get; set; }
        public Label label { get; set; }
    }

    public class Label
    {
        public string quality { get; set; }
        public string bitrate { get; set; }
    }

    public class Loudnesscollection
    {
        public string type { get; set; }
        public float value { get; set; }
    }

    public class Owner
    {
        public string id { get; set; }
        public string nickname { get; set; }
        public string iconUrl { get; set; }
        public object channel { get; set; }
        public object live { get; set; }
        public bool isVideosPublic { get; set; }
        public bool isMylistsPublic { get; set; }
        public object videoLiveNotice { get; set; }
        public Viewer1 viewer { get; set; }
    }

    public class Viewer1
    {
        public bool isFollowing { get; set; }
    }

    public class Payment
    {
        public Video1 video { get; set; }
        public Preview preview { get; set; }
    }

    public class Video1
    {
        public bool isPpv { get; set; }
        public bool isAdmission { get; set; }
        public bool isContinuationBenefit { get; set; }
        public bool isPremium { get; set; }
        public string watchableUserType { get; set; }
        public string commentableUserType { get; set; }
        public string billingType { get; set; }
    }

    public class Preview
    {
        public Ppv ppv { get; set; }
        public Admission admission { get; set; }
        public Continuationbenefit continuationBenefit { get; set; }
        public Premium premium { get; set; }
    }

    public class Ppv
    {
        public bool isEnabled { get; set; }
    }

    public class Admission
    {
        public bool isEnabled { get; set; }
    }

    public class Continuationbenefit
    {
        public bool isEnabled { get; set; }
    }

    public class Premium
    {
        public bool isEnabled { get; set; }
    }

    public class Pcwatchpage
    {
        public object tagRelatedBanner { get; set; }
        public Videoend videoEnd { get; set; }
        public bool showOwnerMenu { get; set; }
        public bool showOwnerThreadCoEditingLink { get; set; }
        public bool showMymemoryEditingLink { get; set; }
        public string channelGtmContainerId { get; set; }
    }

    public class Videoend
    {
        public object bannerIn { get; set; }
        public object overlay { get; set; }
    }

    public class Player
    {
        public object initialPlayback { get; set; }
        public Comment1 comment { get; set; }
        public int layerMode { get; set; }
    }

    public class Comment1
    {
        public bool isDefaultInvisible { get; set; }
    }

    public class Ranking
    {
        public object genre { get; set; }
        public object[] popularTag { get; set; }
        public object teiban { get; set; }
    }

    public class Series
    {
        public int id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string thumbnailUrl { get; set; }
        public Video2 video { get; set; }
    }

    public class Video2
    {
        public Video3 prev { get; set; }
        public Video3 next { get; set; }
        public Video3 first { get; set; }
    }

    public class Count
    {
        public int view { get; set; }
        public int comment { get; set; }
        public int mylist { get; set; }
        public int like { get; set; }
    }

    public class Thumbnail1
    {
        public string url { get; set; }
        public string middleUrl { get; set; }
        public string largeUrl { get; set; }
        public string listingUrl { get; set; }
        public string nHdUrl { get; set; }
        public object shortUrl { get; set; }
    }

    public class Owner1
    {
        public string ownerType { get; set; }
        public string type { get; set; }
        public string visibility { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public string iconUrl { get; set; }
    }

    public class Count1
    {
        public int view { get; set; }
        public int comment { get; set; }
        public int mylist { get; set; }
        public int like { get; set; }
    }

    public class Thumbnail2
    {
        public string url { get; set; }
        public string middleUrl { get; set; }
        public string largeUrl { get; set; }
        public string listingUrl { get; set; }
        public string nHdUrl { get; set; }
        public object shortUrl { get; set; }
    }

    public class Owner2
    {
        public string ownerType { get; set; }
        public string type { get; set; }
        public string visibility { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public string iconUrl { get; set; }
    }

    public class System
    {
        public string serverTime { get; set; }
        public bool isPeakTime { get; set; }
        public bool isStellaAlive { get; set; }
    }

    public class Tag
    {
        public Item1[] items { get; set; }
        public bool hasR18Tag { get; set; }
        public bool isPublishedNicoscript { get; set; }
        public Edit edit { get; set; }
        public Viewer2 viewer { get; set; }
    }

    public class Edit
    {
        public bool isEditable { get; set; }
        public object uneditableReason { get; set; }
        public string editKey { get; set; }
    }

    public class Viewer2
    {
        public bool isEditable { get; set; }
        public object uneditableReason { get; set; }
        public string editKey { get; set; }
    }

    public class Item1
    {
        public string name { get; set; }
        public bool isCategory { get; set; }
        public bool isCategoryCandidate { get; set; }
        public bool isNicodicArticleExists { get; set; }
        public bool isLocked { get; set; }
    }

    public class Video3
    {
        public string id { get; set; }
        public string contentType { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public Count2 count { get; set; }
        public int duration { get; set; }
        public Thumbnail3 thumbnail { get; set; }
        public Rating rating { get; set; }
        public string registeredAt { get; set; }
        public bool isPrivate { get; set; }
        public bool isDeleted { get; set; }
        public bool isNoBanner { get; set; }
        public bool isAuthenticationRequired { get; set; }
        public bool isEmbedPlayerAllowed { get; set; }
        public bool isGiftAllowed { get; set; }
        public Viewer3 viewer { get; set; }
        public string watchableUserTypeForPayment { get; set; }
        public string commentableUserTypeForPayment { get; set; }
        public bool hasLyrics { get; set; }
        public bool _9d091f87 { get; set; }
    }

    public class Count2
    {
        public int view { get; set; }
        public int comment { get; set; }
        public int mylist { get; set; }
        public int like { get; set; }
    }

    public class Thumbnail3
    {
        public string url { get; set; }
        public string middleUrl { get; set; }
        public string largeUrl { get; set; }
        public string player { get; set; }
        public string ogp { get; set; }
        public object _short { get; set; }
    }

    public class Rating
    {
        public bool isAdult { get; set; }
    }

    public class Viewer3
    {
        public bool isOwner { get; set; }
        public Like like { get; set; }
    }

    public class Like
    {
        public bool isLiked { get; set; }
        public object count { get; set; }
    }

    public class Videoads
    {
        public Additionalparams additionalParams { get; set; }
        public Item2[] items { get; set; }
        public string reason { get; set; }
    }

    public class Additionalparams
    {
        public string videoId { get; set; }
        public int videoDuration { get; set; }
        public bool isAdultRatingNG { get; set; }
        public bool isAuthenticationRequired { get; set; }
        public bool isR18 { get; set; }
        public string nicosid { get; set; }
        public string lang { get; set; }
        public string watchTrackId { get; set; }
        public string genre { get; set; }
        public string gender { get; set; }
        public int age { get; set; }
    }

    public class Item2
    {
        public string type { get; set; }
        public object timingMs { get; set; }
        public Additionalparams1 additionalParams { get; set; }
    }

    public class Additionalparams1
    {
        public string linearType { get; set; }
        public int adIdx { get; set; }
        public int skipType { get; set; }
        public int skippableType { get; set; }
        public int pod { get; set; }
    }

    public class Viewer4
    {
        public int id { get; set; }
        public string nickname { get; set; }
        public bool isPremium { get; set; }
        public bool allowSensitiveContents { get; set; }
        public Existence existence { get; set; }
    }

    public class Existence
    {
        public int age { get; set; }
        public object prefecture { get; set; }
        public string sex { get; set; }
    }

    public class Waku
    {
        public object information { get; set; }
        public object[] bgImages { get; set; }
        public object addContents { get; set; }
        public object addVideo { get; set; }
        public object tagRelatedBanner { get; set; }
        public object tagRelatedMarquee { get; set; }
        public object pcWatchHeaderCustomBanner { get; set; }
    }

    public class Pcweb
    {
        public string prebidAdSlotName { get; set; }
    }

}