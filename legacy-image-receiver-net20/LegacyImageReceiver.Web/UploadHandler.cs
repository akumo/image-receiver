using System;
using System.Web;

namespace LegacyImageReceiver.Web
{
    public sealed class UploadHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);

            if (!String.Equals(context.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
            {
                WriteError(context, 405, "Only HTTP POST is supported.");
                return;
            }

            HttpPostedFile image = context.Request.Files["image"];
            if (image == null && context.Request.Files.Count > 0)
                image = context.Request.Files[0];

            if (image == null)
            {
                WriteError(context, 400, "Multipart form field 'image' was not supplied.");
                return;
            }

            try
            {
                ImageRecord result = ImageStore.Save(image);
                context.Response.StatusCode = 201;
                context.Response.Write("{\"success\":true,\"storedFileName\":\"" + JsonEscape(result.SavedFileName) +
                    "\",\"sizeBytes\":" + result.SizeBytes.ToString() + "}");
            }
            catch (ImageValidationException ex)
            {
                WriteError(context, 400, ex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                WriteError(context, 500, "The server cannot write to the upload directory.");
            }
            catch (Exception)
            {
                WriteError(context, 500, "The server could not store the image.");
            }
        }

        public bool IsReusable
        {
            get { return false; }
        }

        private static void WriteError(HttpContext context, int statusCode, string message)
        {
            context.Response.StatusCode = statusCode;
            context.Response.Write("{\"success\":false,\"error\":\"" + JsonEscape(message) + "\"}");
        }

        private static string JsonEscape(string value)
        {
            if (value == null) return String.Empty;
            return value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "\\r").Replace("\n", "\\n");
        }
    }
}
