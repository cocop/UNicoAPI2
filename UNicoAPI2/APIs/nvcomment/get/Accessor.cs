using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Threading.Tasks;
using UNicoAPI2.Connect;

namespace UNicoAPI2.APIs.nvcomment.get
{
    public class Accessor : IAccessorWithUploadData
    {
        public CookieContainer CookieContainer { get; set; }
        public Request.Target[] Target { get; set; }
        public string ThreadKey { get; set; }

        HttpWebRequest request;

        public byte[] GetUploadData()
        {
            var data = new Request.Rootobject()
            {
                additionals = new Request.Additionals(),
                threadKey = ThreadKey,
                _params = new Request.Params()
                {
                    language = "ja-jp",
                    targets = Target,
                }
            };


            var serialize = new DataContractJsonSerializer(typeof(Request.Rootobject));
            var memStream = new MemoryStream();
            serialize.WriteObject(memStream, data);

            return memStream.ToArray();
        }

        public Task<Stream> GetUploadStreamAsync(int DataLength)
        {
            request = (HttpWebRequest)WebRequest.Create("https://public.nvcomment.nicovideo.jp/v1/threads?pc=1");

            request.Method = ContentMethod.Post;
            request.CookieContainer = CookieContainer;
            request.Headers["Content-Length"] = DataLength.ToString();
            request.ContentType = ContentType.Json;
            request.Headers["x-frontend-id"] = "6";
            request.Headers["x-frontend-version"] = "0";
            request.Headers["User-Agent"] = "UNicoAPI2 (https://github.com/cocop/UNicoAPI2)";

            return request.GetRequestStreamAsync();
        }

        public Task<WebResponse> GetDownloadStreamAsync()
        {
            return request.GetResponseAsync();
        }
    }
}
