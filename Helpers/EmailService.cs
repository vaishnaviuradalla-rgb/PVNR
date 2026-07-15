using PGCHECK;
using System.ServiceModel.Channels;

namespace PVNR_VETERINARY.Helpers
{
    public class EmailService : IEmailService
    {
        private readonly PaymentReverificationSoapClient _client;
        private readonly ILogger<EmailService> _logger;

        public EmailService(PaymentReverificationSoapClient client, ILogger<EmailService> logger)
        {
            _client = client;
            _logger = logger;
        }

        public async Task<bool> SendMail(string Email, string Name, string ReferenceID, string strAmount, string FromCETName, string SubjectCET, string TeamName)
        {
            string Content = string.Empty;
            string Subject = string.Empty;
            try
            {
                /*
                    Dear Candidate,

                    Your Application for admission into {#var#} during the academic year {#var#} has been submitted successfully. Please pay the application fee to complete the process. Applications without successful fee payment will not be considered. - TSONLN*/


                if (ReferenceID == "APPLICATION")
                {
                    Subject = "PVNR Application Submitted Successfully";

                    Content = $"<p>Dear <b>{Name}</b>,<br><br> Your Application for admission into PVNRTVU during the academic year 2026 - 2027 has been submitted successfully. Please pay the application fee to complete the process. Applications without successful fee payment will not be considered. </p>" +
                              $"<p><br></p><p>Best Regards,</p><p>Team {TeamName}.</p>" +
                              $"<p><br></p><p><b>Note</b>: This is an automatically generated e-mail, Please do not reply.</p>";
                }


                if (ReferenceID.StartsWith("PV"))
                {
                    Subject = "PVNRTVU Payment Successful";

                    Content = $"<p>Dear <b>{Name}</b>,<br><br>Your fee payment for admission into PVNRTVU during the academic year 2026 - 2027 has been successfully processed.Your Payment Reference Number is: <b>{ReferenceID}</b>.Please download and print a copy of your submitted application form and payment receipt for future reference. </p>" +
                              $"<p><br></p><p>Best Regards,</p><p>Team {TeamName}.</p>" +
                              $"<p><br></p><p><b>Note</b>: This is an automatically generated e-mail, Please do not reply.</p>"; 
                }

               
                var response = await _client.SendEmailAsync(
                    Email,
                    FromCETName,
                    Subject,
                    Content
                );
                 
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email sending failed");
                return false;
            }
        }
    }
}


/*
               if (ReferenceID.StartsWith("CT"))
               {
                   Subject = "PVNR Payment Successful";

                   Content = $"<p>Dear <b>{Name}</b>,<br><br> Your Payment has been successful with the Payment Reference Id <b>{ReferenceID}</b><br><br> Please note this Reference ID for future correspondence.</p>" +
                             $"<p><br></p><p>Best Regards,</p><p>Team {TeamName}.</p>" +
                             $"<p><br></p><p><b>Note</b>: This is an automatically generated e-mail, Please do not reply.</p>";
               }
               else if (ReferenceID.StartsWith("PA"))
               {
                   Subject = "PVNR Additional Payment Successful";

                   Content = $"<p>Dear <b>{Name}</b>,<br><br> Your Additional Payment has been successful with the Payment Reference Id <b>{ReferenceID}</b><br><br> Please note this Reference ID and use old payment details.</p>" +
                             $"<p><br></p><p>Best Regards,</p><p>Team {TeamName}.</p>" +
                             $"<p><br></p><p><b>Note</b>: This is an automatically generated e-mail.</p>";
               }
               else if (ReferenceID.StartsWith("CTK"))
               {
                   Subject = "PVNR Key Objection Fee Payment Successful";

                   Content = $"<p>Dear <b>{Name}</b>,<br><br> Your Key objection Fee Payment has been successful with the Payment Reference Id <b>{ReferenceID}</b><br><br> Please note this Reference ID.</p>" +
                             $"<p><br></p><p>Best Regards,</p><p>Team {TeamName}.</p>" +
                             $"<p><br></p><p><b>Note</b>: This is an automatically generated e-mail.</p>";
               }
               */
