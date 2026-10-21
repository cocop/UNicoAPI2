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
        public int commentCount { get; set; }
        public Thumbnail[] thumbnail { get; set; }
        public string[] thumbnailUrl { get; set; }
        public bool requiresSubscription { get; set; }
        public bool isAccessibleForFree { get; set; }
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
        public string image { get; set; }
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

    [DataContract]
    public class Response
    {
        [DataMember(Name = "$watchV4")]
        public Watchv4 watchV4 { get; set; }
        public Pcweb pcweb { get; set; }
    }

    public class Watchv4
    {
        public Data1 data { get; set; }
    }

    public class Data1
    {
        public string responseType { get; set; }
        public Client client { get; set; }
        public Comment comment { get; set; }
        public Media media { get; set; }
        public Player player { get; set; }
        public Video1 video { get; set; }
        public Genre genre { get; set; }
        public Tags tags { get; set; }
        public Lazy lazy { get; set; }
        public System system { get; set; }
        public Viewer1 viewer { get; set; }
        public Videoads videoAds { get; set; }
        public object videoLive { get; set; }
        public Payment payment { get; set; }
        public Basevideo baseVideo { get; set; }
        public Metadata1 metadata { get; set; }
        public string okReason { get; set; }
    }

    public class Client
    {
        public string nicosid { get; set; }
        public string watchId { get; set; }
        public string watchTrackId { get; set; }
    }

    public class Comment
    {
        public Thread[] threads { get; set; }
        public Layer[] layers { get; set; }
        public Ng ng { get; set; }
        public bool isAttentionRequired { get; set; }
        public Nvcomment nvComment { get; set; }
        public Assist assist { get; set; }
    }

    public class Ng
    {
        public Ngscore ngScore { get; set; }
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

    public class Thread
    {
        public int id { get; set; }
        public int fork { get; set; }
        public string forkLabel { get; set; }
        public string videoId { get; set; }
        public bool isPostTarget { get; set; }
        public bool isOwnerThread { get; set; }
        public bool is184Forced { get; set; }
        public string label { get; set; }
        public object postNgReason { get; set; }
        public int syncBufferTime { get; set; }
    }

    public class Layer
    {
        public int index { get; set; }
        public bool isTranslucent { get; set; }
        public Component[] components { get; set; }
    }

    public class Component
    {
        public int threadId { get; set; }
        public int fork { get; set; }
        public string forkLabel { get; set; }
    }

    public class Media
    {
        public Contents contents { get; set; }
        public bool isStoryboardAvailable { get; set; }
        public string accessRightKey { get; set; }
        public object hls { get; set; }
        public Lowdatamode lowDataMode { get; set; }
    }

    public class Contents
    {
        public Video[] videos { get; set; }
        public Audio[] audios { get; set; }
    }

    public class Video
    {
        public string id { get; set; }
        public bool isAvailable { get; set; }
        public int qualityLevel { get; set; }
        public string label { get; set; }
        public int bitRate { get; set; }
        public int width { get; set; }
        public int height { get; set; }
    }

    public class Audio
    {
        public string id { get; set; }
        public bool isAvailable { get; set; }
        public int qualityLevel { get; set; }
        public int bitRate { get; set; }
        public int samplingRate { get; set; }
        public float integratedLoudness { get; set; }
        public float truePeak { get; set; }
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

    public class Lowdatamode
    {
        public int videoUpperLimit { get; set; }
        public int audioUpperLimit { get; set; }
    }

    public class Player
    {
        public Comment1 comment { get; set; }
        public object initialPlayback { get; set; }
        public int layerMode { get; set; }
    }

    public class Comment1
    {
        public bool isDefaultInvisible { get; set; }
    }

    public class Video1
    {
        public string id { get; set; }
        public string contentType { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public object[] supplements { get; set; }
        public Count count { get; set; }
        public int duration { get; set; }
        public Thumbnail1 thumbnail { get; set; }
        public string registeredAt { get; set; }
        public Permission permission { get; set; }
        public bool hasLyrics { get; set; }
        public bool isHighRiskVideo { get; set; }
        public bool isChannelVideo { get; set; }
        public bool isOwnedByViewer { get; set; }
        public bool showOwnerMenu { get; set; }
        public bool isLikedByViewer { get; set; }
    }

    public class Count
    {
        public int view { get; set; }
        public int comment { get; set; }
        public int mylist { get; set; }
        public int like { get; set; }
    }

    [DataContract]
    public class Thumbnail1
    {
        [DataMember]
        public string normal { get; set; }
        [DataMember]
        public string middle { get; set; }
        [DataMember]
        public string large { get; set; }
        [DataMember]
        public string player { get; set; }
        [DataMember]
        public string ogp { get; set; }
        [DataMember(Name = "short")]
        public string _short { get; set; }
    }

    public class Permission
    {
        public bool isPrivate { get; set; }
        public bool isDeleted { get; set; }
        public bool isAuthenticationRequired { get; set; }
        public bool isEmbedPlayerAllowed { get; set; }
        public bool isGiftAllowed { get; set; }
        public bool isNgForVocacolleApp { get; set; }
        public Rating rating { get; set; }
    }

    public class Rating
    {
        public bool isAdult { get; set; }
    }

    public class Genre
    {
        public string key { get; set; }
        public string label { get; set; }
        public bool isImmoral { get; set; }
        public bool isDisabled { get; set; }
        public bool isNotSet { get; set; }
    }

    public class Tags
    {
        public Item1[] items { get; set; }
        public bool hasR18Tag { get; set; }
        public bool isPublishedNicoscript { get; set; }
        public Edit edit { get; set; }
    }

    public class Edit
    {
        public bool isEditable { get; set; }
        public object uneditableReason { get; set; }
        public string editKey { get; set; }
    }

    public class Item1
    {
        public string name { get; set; }
        public bool isLocked { get; set; }
    }

    public class Lazy
    {
        public string authKey { get; set; }
    }

    public class System
    {
        public string serverTime { get; set; }
        public bool isStellaAlive { get; set; }
        public string channelGtmContainerId { get; set; }
    }

    public class Viewer1
    {
        public int id { get; set; }
        public string nickname { get; set; }
        public bool isPremium { get; set; }
        public bool allowSensitiveContents { get; set; }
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
        public int pod { get; set; }
    }

    public class Payment
    {
        public Ppv ppv { get; set; }
        public Admission admission { get; set; }
        public Continuationbenefit continuationBenefit { get; set; }
        public Premium premium { get; set; }
        public string watchableUserType { get; set; }
        public string commentableUserType { get; set; }
        public string billingType { get; set; }
    }

    public class Ppv
    {
        public bool isEnabled { get; set; }
        public bool showPromotion { get; set; }
    }

    public class Admission
    {
        public bool isEnabled { get; set; }
        public bool showPromotion { get; set; }
    }

    public class Continuationbenefit
    {
        public bool isEnabled { get; set; }
        public bool showPromotion { get; set; }
    }

    public class Premium
    {
        public bool isEnabled { get; set; }
        public bool showPromotion { get; set; }
    }

    public class Basevideo
    {
        public object baseVideoId { get; set; }
        public object contentType { get; set; }
        public object title { get; set; }
        public object thumbnail { get; set; }
    }

    public class Metadata1
    {
        public Jsonld1 jsonLd { get; set; }
        public Gtm gtm { get; set; }
    }

    public class Jsonld1
    {
        public Owner owner { get; set; }
        public Videoobject videoObject { get; set; }
    }

    public class Owner
    {
        public string id { get; set; }
        public string type { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string iconUrl { get; set; }
    }

    public class Videoobject
    {
        public object regionsAllowed { get; set; }
        public object expiresAt { get; set; }
    }

    public class Gtm
    {
        public object channel { get; set; }
    }

    public class Pcweb
    {
        public string prebidAdSlotName { get; set; }
    }
}