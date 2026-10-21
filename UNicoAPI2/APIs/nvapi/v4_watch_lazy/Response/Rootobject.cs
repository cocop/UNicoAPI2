using System;
using System.Collections.Generic;
using System.Text;

namespace UNicoAPI2.APIs.nvapi.v4_watch_lazy.Response
{

    public class Rootobject
    {
        public Meta meta { get; set; }
        public Data data { get; set; }
    }

    public class Meta
    {
        public int status { get; set; }
    }

    public class Data
    {
        public Owner owner { get; set; }
        public Ranking ranking { get; set; }
        public Series series { get; set; }
        public Waku waku { get; set; }
    }

    public class Owner
    {
        public string type { get; set; }
        public string visibility { get; set; }
        public int id { get; set; }
        public string nickname { get; set; }
        public Icon icon { get; set; }
        public Follow follow { get; set; }
        public object ownedChannel { get; set; }
        public object currentLive { get; set; }
        public object upcomingVideoLive { get; set; }
    }

    public class Icon
    {
        public string url { get; set; }
    }

    public class Follow
    {
        public bool isFollowed { get; set; }
    }

    public class Ranking
    {
        public Teiban teiban { get; set; }
    }

    public class Teiban
    {
        public string featuredKey { get; set; }
        public string label { get; set; }
        public int rank { get; set; }
    }

    public class Series
    {
        public string id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string thumbnailUrl { get; set; }
        public Video video { get; set; }
    }

    public class Video
    {
        public Video1 prev { get; set; }
        public Video1 next { get; set; }
        public Video1 first { get; set; }
    }

    public class Video1
    {
        public string type { get; set; }
        public string id { get; set; }
        public string contentType { get; set; }
        public string title { get; set; }
        public string registeredAt { get; set; }
        public Count count { get; set; }
        public Thumbnail thumbnail { get; set; }
        public int duration { get; set; }
        public string shortDescription { get; set; }
        public string latestCommentSummary { get; set; }
        public bool isChannelVideo { get; set; }
        public bool isPaymentRequired { get; set; }
        public object playbackPosition { get; set; }
        public Owner1 owner { get; set; }
        public bool requireSensitiveMasking { get; set; }
        public object videoLive { get; set; }
        public bool isMuted { get; set; }
        public bool _9d091f87 { get; set; }
        public bool acf68865 { get; set; }
    }

    public class Count
    {
        public int view { get; set; }
        public int comment { get; set; }
        public int mylist { get; set; }
        public int like { get; set; }
    }

    public class Thumbnail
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

    public class Thumbnail1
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

    public class Waku
    {
        public object information { get; set; }
        public object[] bgImages { get; set; }
        public object addContents { get; set; }
        public object addVideo { get; set; }
        public Tagrelatedbanner tagRelatedBanner { get; set; }
        public object tagRelatedMarquee { get; set; }
        public object pcHeaderCustomBanner { get; set; }
    }

    public class Tagrelatedbanner
    {
        public string title { get; set; }
        public string imageUrl { get; set; }
        public string description { get; set; }
        public bool isEvent { get; set; }
        public string linkUrl { get; set; }
        public string linkType { get; set; }
        public string linkOrigin { get; set; }
        public bool isNewWindow { get; set; }
    }

}
