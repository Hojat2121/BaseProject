using P_Model;
using P_Model.SfnSystemModels;
using System.Net.Mail;

namespace P_Service
{
    public class SfnEmail
    {
        public mdlResponse<object> SendEmail(List<string> TargetEmails, string Subject, string Body, List<mdlFile> AttachmentFiles)
        {
            mdlResponse<object> result = new mdlResponse<object>();
            // EAGetMail
            //  var url = context.Request.GetDisplayUrl();
            MailMessage mail = new MailMessage();
            SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com", 587);
            /////////////////////// mail.From = new MailAddress("AppFrom1@gmail.com");
            mail.From = new MailAddress("karebtekar.app@gmail.com");
            //mail.To.Add("AppFrom22@gmail.com");
            foreach (var TargetEmail in TargetEmails)
            {
                mail.To.Add(TargetEmail);
            }
            mail.Subject = Subject;
            mail.Body = Body;

            System.Net.Mail.Attachment attachment;
            // attachment = new System.Net.Mail.Attachment("c:/textfile.txt");
            foreach (var AttachmentFile in AttachmentFiles)
            {

                System.Net.Mime.ContentType ct = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                System.Net.Mail.Attachment attach = new System.Net.Mail.Attachment(AttachmentFile.FileStm, ct);
                attach.ContentDisposition.FileName = AttachmentFile.FileName;

                attachment = new System.Net.Mail.Attachment(AttachmentFile.FileStm, AttachmentFile.FileName, "application/pdf");
                mail.Attachments.Add(attachment);
                // AttachmentFile.FileStm.Close();
            }


            SmtpServer.Port = 587;
            SmtpServer.UseDefaultCredentials = false;
            SmtpServer.EnableSsl = true;
            SmtpServer.Credentials = new System.Net.NetworkCredential("KarEbtekar.App@gmail.com", "jyeozkacndnxellh");
            SmtpServer.DeliveryMethod = SmtpDeliveryMethod.Network;
            SmtpServer.Timeout = 60000;
            //System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            ////////////////////////////////////////////var fromAddress = new MailAddress("karebtekar.app@gmail.com", "From Name");
            ////////////////////////////////////////////var toAddress = new MailAddress("h.shahmohammadi2000@gmail.com", "To Name");
            ////////////////////////////////////////////const string fromPassword = "fvvxghyxzfrduqkp";
            ////////////////////////////////////////////const string subject = "Subject";
            ////////////////////////////////////////////const string body = "Body";

            ////////////////////////////////////////////var smtp = new SmtpClient
            ////////////////////////////////////////////{
            ////////////////////////////////////////////    Host = "smtp.gmail.com",
            ////////////////////////////////////////////    Port = 587,
            ////////////////////////////////////////////    EnableSsl = true,
            ////////////////////////////////////////////    DeliveryMethod = SmtpDeliveryMethod.Network,
            ////////////////////////////////////////////    UseDefaultCredentials = false,
            ////////////////////////////////////////////    Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            ////////////////////////////////////////////};
            ////////////////////////////////////////////using (var message = new MailMessage(fromAddress, toAddress)
            ////////////////////////////////////////////{
            ////////////////////////////////////////////    Subject = subject,
            ////////////////////////////////////////////    Body = body
            ////////////////////////////////////////////})
            ////////////////////////////////////////////{

            ////////////////////////////////////////////    try
            ////////////////////////////////////////////    {
            ////////////////////////////////////////////        smtp.Send(message);
            ////////////////////////////////////////////    }
            ////////////////////////////////////////////    catch (System.Exception ex)
            ////////////////////////////////////////////    {
            ////////////////////////////////////////////        var d = ex;
            ////////////////////////////////////////////       // throw;
            ////////////////////////////////////////////    }

        
            try
            {
                SmtpServer.Send(mail);
                foreach (var AttachmentFile in AttachmentFiles)
                {
                    AttachmentFile.FileStm.Close();
                }
            }
            catch (System.Exception ex)
            {
                var ss = ex.Message;
            }

            return result;
        }

    }
}
