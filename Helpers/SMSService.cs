using DocumentFormat.OpenXml.Bibliography;
using PGCHECK;
using System.Diagnostics;

namespace PVNR_VETERINARY.Helpers
{
    public class SMSService : ISMSService
    {
        private readonly PaymentReverificationSoapClient _client;
        private readonly ILogger<SMSService> _logger;

        public SMSService(PaymentReverificationSoapClient client, ILogger<SMSService> logger)
        {
            _client = client;
            _logger = logger;
        }

        public async Task<bool> SendSMS(string MobileNo, string CETName, string Name, string ReferenceID, string strAmount, string CETMsg)
        {
            string message = string.Empty;

            try
            {
                /* message = $"Dear Candidate,\n\n" +
          $"Your fee payment for admission into {CETName} during the academic year 2026 - 2027 has been successfully processed. " +
          $"Your Payment Reference Number is: {ReferenceID}. " +
          $"Please download and print a copy of your submitted application form and payment receipt for future reference. - TSONLN";*/


                if (ReferenceID == "APPLICATION")
                {

                    /*Your Application for admission into {#var#} during the academic year {#var#} has been submitted successfully. Please pay the application fee to complete the process. Applications without successful fee payment will not be considered. - TSONLN*/
                    message = $"Dear Candidate,\n\n" +
                         $"Your Application for admission into {CETName} during the academic year 2026 - 2027 has been submitted successfully. " +
                         $"Please pay the application fee to complete the process. Applications without successful fee payment will not be considered. - TSONLN";
                }
                if (ReferenceID.StartsWith("PV"))
                {
                    message = $"Dear Candidate,\n\n" +
                         $"Your fee payment for admission into {CETName} during the academic year 2026 - 2027 has been successfully processed. " +
                         $"Your Payment Reference Number is: {ReferenceID}. " +
                         $"Please download and print a copy of your submitted application form and payment receipt for future reference. - TSONLN";
                }

                //  SOAP CALL (converted)
                var response = await _client.TSCHE_SMSAsync(message, MobileNo, CETName);

                //  Depending on service response
                // If it returns bool:
                return response.Body.TSCHE_SMSResult;

                // If no result:
                // return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SMS sending failed");
                return false;
            }
        }
    }
}


/*
                // SAME LOGIC (improved safely)
                if (ReferenceID.StartsWith("CT"))
                {
                    message = $"Dear {Name}, Your Payment towards {CETMsg} with Payment Reference Id: {ReferenceID} is successful.";
                }
                else if (ReferenceID.StartsWith("PA"))
                {
                    message = $"Dear {Name}, Your Additional Payment towards {CETMsg} with Payment Reference Id: {ReferenceID} is successful. Use old payment details only to fill application";
                }*/


/* message = $"Dear Candidate,\n\n" +
$"Your fee payment for admission into {CETName} during the academic year 2026 has been successfully processed. " +
$"\nYour Payment Reference Number is: {ReferenceID}. " +
$"Please download and print a copy of your submitted application form and payment receipt for future reference. - TSONLN";*/


/* message = $"Dear {Name}," +
        $"<br><br> Your fee payment for admission into PVNRTVU during the academic year 2026-2027 has been successfully processed.Your Payment Reference Number is: {ReferenceID}.<br>Please download and print a copy of your submitted application form and payment receipt for future reference. -TSONLN";*/

//Your fee payment for admission into PVNRTVU during the academic year 2026 - 2027 has been successfully processed.Your Payment Reference Number is: PV123456789123.Please download and print a copy of your submitted application form and payment receipt for future reference. -TSONLN