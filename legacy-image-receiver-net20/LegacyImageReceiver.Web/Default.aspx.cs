using System;
using System.Collections.Generic;
using System.Web.UI;

namespace LegacyImageReceiver.Web
{
    public partial class DefaultPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindImages();
            }
        }

        protected void UploadButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!imageUpload.HasFile)
                {
                    ShowMessage("Select an image before uploading.", true);
                    return;
                }

                ImageRecord result = ImageStore.Save(imageUpload.PostedFile);
                ShowMessage("Upload completed. Saved as " + result.SavedFileName + ".", false);
                BindImages();
            }
            catch (ImageValidationException ex)
            {
                ShowMessage(ex.Message, true);
            }
            catch (Exception)
            {
                ShowMessage("The image could not be saved. Check the server log and directory permissions.", true);
            }
        }

        private void BindImages()
        {
            List<ImageRecord> images = ImageStore.List();
            imagesRepeater.DataSource = images;
            imagesRepeater.DataBind();
            imagesRepeater.Visible = images.Count > 0;
            emptyLabel.Visible = images.Count == 0;
        }

        private void ShowMessage(string message, bool isError)
        {
            messageLabel.Text = Server.HtmlEncode(message);
            messageLabel.CssClass = isError ? "message error" : "message success";
        }
    }
}
