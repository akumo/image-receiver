# Legacy Image Receiver for AWS Transform Testing

This repository is a deliberately legacy **.NET Framework 2.0** sample. It receives an image from a browser or HTTP client and stores the image on the application server's local disk.

## Projects

- `LegacyImageReceiver.Web` - ASP.NET 2.0 Web Forms application.
- `LegacyImageUploader.Client` - .NET Framework 2.0 console uploader.

The server exposes:

- `Default.aspx` - browser upload form and saved-image list.
- `Upload.ashx` - HTTP multipart upload endpoint. The form field is named `image`.
- `Image.ashx?id=<saved-file-name>` - safely returns a stored image.

Images are stored under `LegacyImageReceiver.Web\App_Data\Uploads`. Each saved file receives a UTC timestamp and GUID name. The application accepts JPEG, PNG, GIF, and BMP files up to 5 MiB and checks both the extension and file signature.

## Build requirements

- Windows with Visual Studio 2008 or a compatible MSBuild environment.
- .NET Framework 2.0 SDK. On newer Windows Server versions, enabling **.NET Framework 3.5 Features** supplies the CLR 2.0 runtime components.
- IIS with ASP.NET enabled if the web project will be hosted in IIS.

Open `LegacyImageReceiver.sln`, select `Release`, and build the solution. If a newer Visual Studio version offers to upgrade the solution, keep a copy of this original package for AWS Transform comparison.

## IIS setup

1. Create an IIS site or application that points to the published `LegacyImageReceiver.Web` directory.
2. Use an application pool configured for **.NET CLR Version v2.0**.
3. Grant Modify permission on `App_Data\Uploads` to the application-pool identity (or `IIS_IUSRS`, as appropriate for the test server).
4. Browse to `http://localhost/LegacyImageReceiver/Default.aspx`.

The application creates the upload directory if it does not exist, provided that its identity has permission to create it.

## Test with the console client

```bat
LegacyImageUploader.Client.exe http://localhost/LegacyImageReceiver/Upload.ashx C:\TestImages\photo.jpg
```

Expected output resembles:

```text
HTTP 201 Created
{"success":true,"storedFileName":"20260824_020102_123_...jpg","sizeBytes":24531}
```

## Test with curl

```bat
curl.exe -F "image=@C:\TestImages\photo.jpg" http://localhost/LegacyImageReceiver/Upload.ashx
```

## Configuration

The values are in `LegacyImageReceiver.Web\Web.config`:

- `UploadDirectory` - application-relative storage directory.
- `UploadMaxBytes` - maximum image size in bytes.
- `AllowedExtensions` - comma-separated extension allowlist.

The ASP.NET `httpRuntime maxRequestLength` value is slightly higher than the application limit so the application can return its own validation message.

## Important security scope

This is a migration test workload, not an Internet-ready production system. It intentionally has no authentication, authorization, malware scanning, rate limiting, distributed storage, database, or retention policy. Keep it on an isolated test network. Add those controls before adapting transformed code for production.

See `AWS-TRANSFORM-TEST-NOTES.md` for migration characteristics and suggested validation cases.
