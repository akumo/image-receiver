# AWS Transform Test Notes

## Why this sample is useful

This workload contains common .NET Framework 2.0 modernization subjects:

- ASP.NET Web Forms and `System.Web` dependencies.
- `.aspx` pages and `.ashx` HTTP handlers.
- `HttpPostedFile` multipart processing.
- Local server filesystem storage through `Server.MapPath`.
- `Web.config` application settings and ASP.NET runtime limits.
- Synchronous `HttpWebRequest` client code.
- Old-format Visual Studio/MSBuild solution and project files.

The code is intentionally small enough to compare the original and transformed implementations while still representing an end-to-end application.

## Baseline tests before transformation

1. Upload a valid `.jpg`, `.png`, `.gif`, and `.bmp` from the web page.
2. Upload one valid image through the console client.
3. Confirm that every image appears in the list and can be opened.
4. Confirm that the physical file exists under `App_Data\Uploads`.
5. Confirm that a renamed non-image file is rejected by signature validation.
6. Confirm that a file larger than 5 MiB is rejected.
7. Confirm that a request without an `image` part returns HTTP 400.

Record HTTP status, response body, saved file name, saved byte size, and server log/event details for each case.

## Transformation review points

- Map Web Forms UI and handlers to the target web framework chosen during transformation.
- Replace `System.Web` request/response APIs with the target framework APIs.
- Decide whether local disk is still acceptable. Container or auto-scaling targets normally require durable shared/object storage rather than instance-local storage.
- Externalize settings and secrets according to the target platform.
- Preserve file size, extension, signature, and path traversal protections.
- Add authentication, authorization, malware scanning, rate limiting, observability, retention, and encryption controls for production.
- Replace the synchronous legacy client only if client modernization is in scope.

## Post-transformation acceptance criteria

- All seven baseline tests produce equivalent functional outcomes.
- Rejected input does not create a file.
- No client-supplied path is used as a server path.
- Parallel uploads generate unique saved names.
- Restart and scale-out behavior matches the selected storage design.
- Logs identify successful and rejected uploads without recording image content.

Keep an untouched copy of this package and the recorded baseline results so transformed behavior can be compared objectively.
