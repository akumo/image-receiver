using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Web;

namespace LegacyImageReceiver.Web
{
    public static class ImageStore
    {
        public static ImageRecord Save(HttpPostedFile postedFile)
        {
            if (postedFile == null || postedFile.ContentLength <= 0)
                throw new ImageValidationException("The uploaded image is empty.");

            int maximumBytes = GetMaximumBytes();
            if (postedFile.ContentLength > maximumBytes)
                throw new ImageValidationException("The image exceeds the " + maximumBytes.ToString() + " byte limit.");

            string originalFileName = Path.GetFileName(postedFile.FileName);
            string extension = Path.GetExtension(originalFileName).ToLowerInvariant();
            if (!IsAllowedExtension(extension))
                throw new ImageValidationException("Only JPEG, PNG, GIF, and BMP images are accepted.");

            if (!HasValidSignature(postedFile.InputStream, extension))
                throw new ImageValidationException("The file content does not match the selected image type.");

            string directory = GetUploadDirectory();
            Directory.CreateDirectory(directory);

            string storedName = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff") + "_" + Guid.NewGuid().ToString("N") + extension;
            string fullPath = Path.Combine(directory, storedName);
            postedFile.SaveAs(fullPath);

            FileInfo savedFile = new FileInfo(fullPath);
            return CreateRecord(savedFile);
        }

        public static List<ImageRecord> List()
        {
            string directory = GetUploadDirectory();
            Directory.CreateDirectory(directory);

            List<ImageRecord> records = new List<ImageRecord>();
            string[] files = Directory.GetFiles(directory);
            int index;
            for (index = 0; index < files.Length; index++)
            {
                FileInfo file = new FileInfo(files[index]);
                if (IsAllowedExtension(file.Extension.ToLowerInvariant()))
                    records.Add(CreateRecord(file));
            }

            records.Sort(delegate(ImageRecord left, ImageRecord right)
            {
                return right.CreatedUtc.CompareTo(left.CreatedUtc);
            });
            return records;
        }

        public static string ResolveForRead(string savedFileName)
        {
            if (String.IsNullOrEmpty(savedFileName))
                return null;

            string safeName = Path.GetFileName(savedFileName);
            if (!String.Equals(safeName, savedFileName, StringComparison.Ordinal))
                return null;

            string extension = Path.GetExtension(safeName).ToLowerInvariant();
            if (!IsAllowedExtension(extension))
                return null;

            string fullPath = Path.Combine(GetUploadDirectory(), safeName);
            return File.Exists(fullPath) ? fullPath : null;
        }

        public static string GetMimeType(string extension)
        {
            extension = extension.ToLowerInvariant();
            if (extension == ".jpg" || extension == ".jpeg") return "image/jpeg";
            if (extension == ".png") return "image/png";
            if (extension == ".gif") return "image/gif";
            if (extension == ".bmp") return "image/bmp";
            return "application/octet-stream";
        }

        private static ImageRecord CreateRecord(FileInfo file)
        {
            ImageRecord record = new ImageRecord();
            record.SavedFileName = file.Name;
            record.SizeBytes = file.Length;
            record.CreatedUtc = file.CreationTimeUtc;
            return record;
        }

        private static string GetUploadDirectory()
        {
            string configuredPath = ConfigurationManager.AppSettings["UploadDirectory"];
            if (String.IsNullOrEmpty(configuredPath))
                configuredPath = "~/App_Data/Uploads";
            return HttpContext.Current.Server.MapPath(configuredPath);
        }

        private static int GetMaximumBytes()
        {
            int value;
            if (!Int32.TryParse(ConfigurationManager.AppSettings["UploadMaxBytes"], out value) || value <= 0)
                return 5242880;
            return value;
        }

        private static bool IsAllowedExtension(string extension)
        {
            string configured = ConfigurationManager.AppSettings["AllowedExtensions"];
            if (String.IsNullOrEmpty(configured))
                configured = ".jpg,.jpeg,.png,.gif,.bmp";

            string[] allowed = configured.Split(',');
            int index;
            for (index = 0; index < allowed.Length; index++)
            {
                if (String.Equals(allowed[index].Trim(), extension, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private static bool HasValidSignature(Stream input, string extension)
        {
            if (input == null || !input.CanRead)
                return false;

            long originalPosition = 0;
            if (input.CanSeek)
            {
                originalPosition = input.Position;
                input.Position = 0;
            }

            byte[] header = new byte[8];
            int read = input.Read(header, 0, header.Length);

            if (input.CanSeek)
                input.Position = originalPosition;

            if ((extension == ".jpg" || extension == ".jpeg") && read >= 3)
                return header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
            if (extension == ".png" && read >= 8)
                return header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                       header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A;
            if (extension == ".gif" && read >= 6)
                return header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x38 &&
                       (header[4] == 0x37 || header[4] == 0x39) && header[5] == 0x61;
            if (extension == ".bmp" && read >= 2)
                return header[0] == 0x42 && header[1] == 0x4D;
            return false;
        }
    }
}
