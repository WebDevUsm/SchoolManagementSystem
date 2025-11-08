using System.Net;
using System.Net.Mail;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;
using webappp.Models;
using System.Linq;
using System.IO;
using log4net;

namespace webappp.DAL
{
    public class EmailUtility
    {
        #region "Field"
        private IAppConfigurationService _IAPPConfigurationService;
        private IEmailLogService _IEmailLogService;
        private string Smtp_Client;
        private string Email_From;
        private string Password = "";
        string recordRoomScanFileRootPath = "";
        private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        #endregion
        #region "constructor"

        public EmailUtility(IAppConfigurationService _APP_ConfigurationService, IEmailLogService _Email_LogService)
        {
            _IAPPConfigurationService = _APP_ConfigurationService;
            _IEmailLogService = _Email_LogService;

        }

        #endregion

        public void SendEmail(string Email_To, string Subject, string Body,  string emailFrom = null, string emailPassword = null,  int? Created_By = null)
        {
            EmailLog EmailLog = new EmailLog();
            //string fileP = "TrainingTempFiles/Report/" + ApplicantId_+"/" + MaterialAttach;
            try
            {
                List<AppConfiguration> _APP_Configuration;
                _APP_Configuration = _IAPPConfigurationService.GetAppConfigurations(x => x.IsActive == true).ToList();
                Smtp_Client = _APP_Configuration.Find(x => x.Key == "SmtpClient").Value;
                Email_From = _APP_Configuration.Find(x => x.Key == "EmailFrom").Value;
                Password = _APP_Configuration.Find(x => x.Key == "EmailPassword").Value;               

                SmtpClient client = new SmtpClient(Smtp_Client);
                client.Port = 587;
                client.EnableSsl = true; 
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(Email_From, Password);
                MailMessage mailMessage = new MailMessage();
                mailMessage.From = new MailAddress(Email_From);
                
                //if (cc != "" && cc != null)
                //{
                //    if (cc.Contains(","))
                //    {
                //        string[] ccAddresses = cc.Split(',');
                //        for (int i = 0; i < ccAddresses.Length; i++)
                //        {
                //            if (ccAddresses[i] != "")
                //                mailMessage.CC.Add(new MailAddress(ccAddresses[i]));
                //        }
                //    }
                //    else
                //    {
                //        if (cc != "")
                //            mailMessage.CC.Add(new MailAddress(cc));
                //    }
                //}

                //if (Bcc != "" && Bcc != null)
                //{
                //    if (Bcc.Contains(","))
                //    {
                //        string[] bccAddresses = Bcc.Split(',');
                //        for (int i = 0; i < bccAddresses.Length; i++)
                //        {
                //            if (bccAddresses[i] != "")
                //                mailMessage.Bcc.Add(new MailAddress(bccAddresses[i]));
                //        }
                //    }
                //    else
                //    {
                //        if (Bcc != "")
                //            mailMessage.Bcc.Add(new MailAddress(Bcc));
                //    }
                //}

                //if (Bcc != null && Bcc.Length > 0)
                //{
                //    //var arrCC = Bcc.Split(';');
                //    //foreach (string email in arrCC)
                //    //{
                //    //    mailMessage.Bcc.Add(email);
                //    //}
                //    mailMessage.Bcc.Add(Bcc);
                //}
                //mailMessage.Bcc.Add(Email_From);
                mailMessage.Priority = MailPriority.High;
                if (Email_To != null && Email_To.Length > 0)
                {
                    mailMessage.To.Add(Email_To);
                }

                mailMessage.IsBodyHtml = true;
                mailMessage.Body = Body;
                mailMessage.Subject = Subject;

                EmailLog.Body = Body;                
                EmailLog.FromAddress = Email_From;
                if (Email_To != null && Email_To.Length > 0)
                {
                    EmailLog.ToAddress = Email_To;
                }
                EmailLog.Subject = Subject;

                EmailLog.CreatedBy = Created_By;
               
                EmailLog.CreatedDate = DateTime.Now;
              
                
                //if (filePath != null)
                //{
                //    EmailLog.Has_Attachment = true;
                //    System.Net.Mail.Attachment attachment;
                //    attachment = new System.Net.Mail.Attachment(filePath);
                //    if(attachmentName!=null&& attachmentName.Length>0)
                //    attachment.Name = attachmentName;
                //    mailMessage.Attachments.Add(attachment);
                //}
                //if (fileP != null)
                //{
                //    EmailLog.Has_Attachment = true;
                //    System.Net.Mail.Attachment attachment;
                //    attachment = new System.Net.Mail.Attachment(fileP);
                //    if (MaterialAttach != null && MaterialAttach.Length > 0)
                //        attachment.Name = MaterialAttach;
                //    mailMessage.Attachments.Add(attachment);
                //}
                if (EmailLog.ToAddress != null && EmailLog.ToAddress.Length > 0)
                {
                    client.Send(mailMessage);
                    EmailLog.EmailStatus = "Sent";
                }
                else
                {
                    EmailLog.EmailStatus = "Error";
                    EmailLog.ErrorMessage = "Invalid Email Address";
                }

            }
            catch (Exception ex)
            {
                EmailLog.EmailStatus = "Error";
                EmailLog.ErrorMessage = ex.ToString();

            }
            finally
            {

            }

            _IEmailLogService.InsertEmailLog(EmailLog);

        }
    }

}
