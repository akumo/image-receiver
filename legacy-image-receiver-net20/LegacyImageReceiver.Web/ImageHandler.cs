using System;
using System.IO;
using System.Web;

namespace LegacyImageReceiver.Web
{
    public sealed class ImageHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            string fullPath = ImageStore.ResolveForRead(context.Request.QueryString["id"]);
            if (fullPath == null)
            {
                context.Response.StatusCode = 404;
                context.Response.ContentType = "text/plain";
                context.Response.Write("Image not found.");
                return;
            }

            context.Response.ContentType = ImageStore.GetMimeType(Path.GetExtension(fullPath));
            context.Response.Cache.SetCacheability(HttpCacheability.Public);
            context.Response.Cache.SetMaxAge(TimeSpan.FromMinutes(10));
            context.Response.TransmitFile(fullPath);
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}
