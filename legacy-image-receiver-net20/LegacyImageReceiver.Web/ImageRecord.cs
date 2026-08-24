using System;

namespace LegacyImageReceiver.Web
{
    public sealed class ImageRecord
    {
        public string SavedFileName { get; set; }
        public long SizeBytes { get; set; }
        public DateTime CreatedUtc { get; set; }

        public string DisplaySize
        {
            get
            {
                if (SizeBytes >= 1048576)
                    return (SizeBytes / 1048576.0).ToString("0.00") + " MiB";
                if (SizeBytes >= 1024)
                    return (SizeBytes / 1024.0).ToString("0.00") + " KiB";
                return SizeBytes.ToString() + " bytes";
            }
        }

        public string CreatedUtcDisplay
        {
            get { return CreatedUtc.ToString("yyyy-MM-dd HH:mm:ss"); }
        }
    }

    public sealed class ImageValidationException : Exception
    {
        public ImageValidationException(string message) : base(message) { }
    }
}
