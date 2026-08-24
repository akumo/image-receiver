using System;
using System.IO;
using System.Net;
using System.Text;

namespace LegacyImageUploader.Client
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            Console.WriteLine("Legacy Image Uploader Client 1.0.0 (.NET Framework 2.0)");

            if (args.Length != 2)
            {
                Console.WriteLine("Usage: LegacyImageUploader.Client.exe <upload-url> <image-file>");
                return 2;
            }

            if (!File.Exists(args[1]))
            {
                Console.Error.WriteLine("ERROR: Image file not found: " + args[1]);
                return 2;
            }

            try
            {
                Upload(args[0], args[1]);
                return 0;
            }
            catch (WebException ex)
            {
                HttpWebResponse errorResponse = ex.Response as HttpWebResponse;
                if (errorResponse != null)
                {
                    Console.Error.WriteLine("HTTP " + ((int)errorResponse.StatusCode).ToString() + " " + errorResponse.StatusDescription);
                    Console.Error.WriteLine(ReadResponse(errorResponse));
                }
                else
                {
                    Console.Error.WriteLine("ERROR: " + ex.Message);
                }
                return 1;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("ERROR: " + ex.Message);
                return 1;
            }
        }

        private static void Upload(string uploadUrl, string filePath)
        {
            string boundary = "---------------------------" + DateTime.UtcNow.Ticks.ToString("x");
            string fileName = Path.GetFileName(filePath).Replace("\"", String.Empty);
            string mimeType = GetMimeType(Path.GetExtension(fileName));

            string headerText = "--" + boundary + "\r\n" +
                "Content-Disposition: form-data; name=\"image\"; filename=\"" + fileName + "\"\r\n" +
                "Content-Type: " + mimeType + "\r\n\r\n";
            string footerText = "\r\n--" + boundary + "--\r\n";
            byte[] header = Encoding.UTF8.GetBytes(headerText);
            byte[] footer = Encoding.ASCII.GetBytes(footerText);

            FileInfo file = new FileInfo(filePath);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uploadUrl);
            request.Method = "POST";
            request.ContentType = "multipart/form-data; boundary=" + boundary;
            request.ContentLength = header.Length + file.Length + footer.Length;
            request.Timeout = 60000;

            using (Stream requestStream = request.GetRequestStream())
            {
                requestStream.Write(header, 0, header.Length);
                using (FileStream input = File.OpenRead(filePath))
                {
                    byte[] buffer = new byte[8192];
                    int count;
                    while ((count = input.Read(buffer, 0, buffer.Length)) > 0)
                        requestStream.Write(buffer, 0, count);
                }
                requestStream.Write(footer, 0, footer.Length);
            }

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            {
                Console.WriteLine("HTTP " + ((int)response.StatusCode).ToString() + " " + response.StatusDescription);
                Console.WriteLine(ReadResponse(response));
            }
        }

        private static string ReadResponse(WebResponse response)
        {
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream))
                return reader.ReadToEnd();
        }

        private static string GetMimeType(string extension)
        {
            extension = extension.ToLowerInvariant();
            if (extension == ".jpg" || extension == ".jpeg") return "image/jpeg";
            if (extension == ".png") return "image/png";
            if (extension == ".gif") return "image/gif";
            if (extension == ".bmp") return "image/bmp";
            return "application/octet-stream";
        }
    }
}
