using Microsoft.AspNetCore.Mvc;
using PVNR_VETERINARY.Helpers;
using PVNR_VETERINARY.Repos;
using System.Globalization;
using System.Text;

namespace PVNR_VETERINARY.Controllers
{
    [PaymentDeadlineFilter]
    public class PGRedirectionController : Controller
    {
        private readonly IPaymentRepo _repo;
        private readonly IConfiguration _config;
        private readonly ILogger<PGRedirectionController> _logger;
        private readonly string _checksumkey;
        private readonly string _clientId;
        private readonly string _deptId;
        private readonly string _serviceId;

        public PGRedirectionController(IPaymentRepo repo, IConfiguration config, ILogger<PGRedirectionController> logger)
        {
            _repo = repo;
            _config = config;
            _logger = logger;
            _checksumkey = config["PaymentSettings:checksumkey"]!;
            _clientId = config["PaymentSettings:ClientId"]!;
            _deptId = config["PaymentSettings:DeptId"]!;
            _serviceId = config["PaymentSettings:ServiceId"]!;
        }

        [HttpGet]
        public async Task<IActionResult> PGRedirect(string data)
        {
            DateTime lastDate = DateTime.ParseExact("31/07/2026","dd/MM/yyyy",CultureInfo.InvariantCulture);

            if (DateTime.Today > lastDate.Date)
            {
                TempData["Error"] = "Last date for payment is completed.";
                return RedirectToAction("HomePage", "Home");
            }

            string pgUrl = string.Empty;
            if (string.IsNullOrEmpty(data))
                return BadRequest("Invalid request");

            //  Decrypt
            string decrypted = Utility.Decrypt(data.Replace(' ', '+'));

            if (string.IsNullOrEmpty(decrypted))
                return BadRequest("Invalid data");

            var parts = decrypted.Split('|');

            string paymentId = parts[0];
            string name = parts[1];
            string email = parts[2];
            string mobile = parts[3];
            string hallTicket = parts[4];
            double examFee = Convert.ToDouble(parts[5].Trim());
            double processingFee = Convert.ToDouble(parts[6].Trim());
            double totalAmount = Convert.ToDouble(parts[7].Trim());
            string payMode = parts[8].Trim().ToUpper();
            string PaymentMode = string.Empty;
            // Time restriction
            int currentTime = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));

            if (currentTime > 234500 || currentTime < 1500)
            {
                return BadRequest("Payment not allowed at this time");
            }

            
            if (payMode == "NB" || payMode == "CC" || payMode == "DC")
            {
                PaymentMode = payMode.Substring(0, 2);
            }
            else if (payMode == "NBM" || payMode == "UPI")
            {
                PaymentMode = payMode.Substring(0, 3);
            }
            else
            {
                PaymentMode = payMode;
            }

            //  Validate from DB
            var dbData = await _repo.CheckApplicationFeeAmount(paymentId);

            if (dbData == null)
                return BadRequest("Invalid payment");

            if (dbData.EXAM_FEE != Convert.ToDouble(examFee) ||
                dbData.PROCESSING_FEE != Convert.ToDouble(processingFee) ||
                dbData.TOTAL_AMOUNT != Convert.ToDouble(totalAmount))
            {
                return BadRequest("Amount mismatch");
            }

            // Prepare PG Data
            string clientId = _clientId; // 11   
            string deptId = _deptId;  // 1010
            string serviceId = _serviceId;  // 7167
            var returnUrl = Url.Action("Response", "PaymentResponse", null,Request.Scheme, Request.Host.ToString());

            var failureUrl = Url.Action("Failure", "FailurePage", null,Request.Scheme, Request.Host.ToString());

            _logger.LogInformation($"clientId: {clientId} deptidid: {deptId} serviceid: {serviceId} returnurl: {returnUrl} failureurl: {failureUrl}");

            string checksum = TSCheckSumValue(paymentId, clientId, serviceId, PaymentMode, examFee); 

            string CheckSumValue =
                $"{paymentId}|{clientId}|{deptId}|{serviceId}|{PaymentMode}|{examFee}|{processingFee}|" +
                $"{totalAmount}|{returnUrl}|{name}|HYDERABAD|HYDERABAD|TS|500032|{email}|{mobile}|{checksum}|{failureUrl}|NA|NA|NA|NA|NA";


            string encryptedRequest = Utility.Encrypt(CheckSumValue);

            //Redirect to Payment Gateway Test Url
            pgUrl = $"https://uat.secureaponline.in:9443/ThirdPartyPaymentPG/CASHFREE/PaymentRequest.aspx?CheckSumValue={encryptedRequest}";


            //LiveUrl            
            //#region CASH FREE PG
            //if (payMode == "NB" || payMode == "NBM" || payMode == "CC" || payMode == "DC")
            //{
            //    pgUrl = $"https://aptonline.in/ThirdPartyPaymentPG/CASHFREE/PaymentRequest.aspx?CheckSumValue={encryptedRequest}";
            //}
            //#endregion

            return Redirect(pgUrl);
        }
        private string TSCheckSumValue(string PaymentID, string Clientid, string ServiceID, string PaymentMode, double BaseAmount)
        {
                        
            string checksumkey = _checksumkey;

            string url = string.Empty;

            string strBaseAmount = Convert.ToString(string.Format("{0:0.00}", BaseAmount));

            string p_strValues = PaymentID + Clientid + ServiceID + PaymentMode + checksumkey + strBaseAmount;

            byte[] array = Encoding.ASCII.GetBytes(p_strValues);

            Helpers.Crc32 l_crc = new Helpers.Crc32();

            string l_checkSumValue = (l_crc.ComputeChecksum(array)).ToString();

            return l_checkSumValue;
        }

      

    }
}



