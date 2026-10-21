using AngleSharp.Io;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Threading.Tasks;
using UNicoAPI2.Connect;

namespace UNicoAPI2.APIs.nvapi.v4_watch_lazy
{
    /// <summary>
    /// ìÆâÊÇ©ÇÁí«â¡èÓïÒÇéÊìæÇ∑ÇÈAPI
    /// </summary>
    public class Accessor : IAccessorWithUploadData
    {
        public CookieContainer CookieContainer { get; set; }
        public string actionTrackId { get; set; }
        public string keyToken { get; set; }
        public string videoId { get; set; }

        HttpWebRequest request;

        public byte[] GetUploadData()
        {
            var data = new Request.Rootobject()
            {
                actionTrackId = actionTrackId,
                keyToken = keyToken,
            };

            var serialize = new DataContractJsonSerializer(typeof(Request.Rootobject));
            var memStream = new MemoryStream();
            serialize.WriteObject(memStream, data);

            return memStream.ToArray();
        }

        public Task<Stream> GetUploadStreamAsync(int DataLength)
        {
            request = (HttpWebRequest)WebRequest.Create(
                $"https://nvapi.nicovideo.jp/v4/watch/lazy/{videoId}");

            request.Method = ContentMethod.Post;
            request.CookieContainer = CookieContainer;
            request.Headers["Content-Length"] = DataLength.ToString();
            request.ContentType = ContentType.Json;
            request.Headers["X-Frontend-Id"] = "6";
            request.Headers["X-Frontend-Version"] = "0";
            request.Headers["X-Request-With"] = "https://www.nicovideo.jp";
            request.Headers["User-Agent"] = "UNicoAPI2 (https://github.com/cocop/UNicoAPI2)";

            return request.GetRequestStreamAsync();
        }

        public Task<WebResponse> GetDownloadStreamAsync()
        {
            return request.GetResponseAsync();
        }
    }
}