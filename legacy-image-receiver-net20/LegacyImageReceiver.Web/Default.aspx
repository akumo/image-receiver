<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LegacyImageReceiver.Web.DefaultPage" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Legacy Image Receiver - .NET Framework 2.0</title>
    <style type="text/css">
        body { font-family: Arial, sans-serif; margin: 32px; color: #243447; background: #f3f6f9; }
        .panel { max-width: 900px; margin: auto; padding: 24px; background: white; border: 1px solid #ccd6e0; }
        h1 { margin-top: 0; color: #17365d; }
        .note { color: #586a7c; }
        .message { display: block; margin: 14px 0; font-weight: bold; }
        .error { color: #a31313; }
        .success { color: #176b32; }
        table { width: 100%; border-collapse: collapse; margin-top: 20px; }
        th, td { padding: 9px; border: 1px solid #d8e0e8; text-align: left; }
        th { background: #e8eef5; }
    </style>
</head>
<body>
    <form id="uploadForm" runat="server" enctype="multipart/form-data">
        <div class="panel">
            <h1>Legacy Image Receiver</h1>
            <p class="note">ASP.NET Web Forms on .NET Framework 2.0 — AWS Transform test workload</p>
            <asp:FileUpload ID="imageUpload" runat="server" />
            <asp:Button ID="uploadButton" runat="server" Text="Upload image" OnClick="UploadButton_Click" />
            <asp:Label ID="messageLabel" runat="server" CssClass="message" />

            <h2>Saved images</h2>
            <asp:Label ID="emptyLabel" runat="server" Text="No images have been uploaded." />
            <asp:Repeater ID="imagesRepeater" runat="server">
                <HeaderTemplate>
                    <table>
                        <tr><th>Saved file</th><th>Size</th><th>Uploaded (UTC)</th><th>View</th></tr>
                </HeaderTemplate>
                <ItemTemplate>
                        <tr>
                            <td><%# Server.HtmlEncode(Convert.ToString(Eval("SavedFileName"))) %></td>
                            <td><%# Eval("DisplaySize") %></td>
                            <td><%# Eval("CreatedUtcDisplay") %></td>
                            <td><a href='Image.ashx?id=<%# Server.UrlEncode(Convert.ToString(Eval("SavedFileName"))) %>' target="_blank">Open</a></td>
                        </tr>
                </ItemTemplate>
                <FooterTemplate></table></FooterTemplate>
            </asp:Repeater>
        </div>
    </form>
</body>
</html>
