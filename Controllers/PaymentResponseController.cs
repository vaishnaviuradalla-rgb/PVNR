using Microsoft.AspNetCore.Mvc;
using PVNR_VETERINARY.Helpers;
using PVNR_VETERINARY.Models;
using PVNR_VETERINARY.Repos;
using System.Text;
using static PVNR_VETERINARY.Models.FalgModel;
using static PVNR_VETERINARY.Models.PaymentModel;

namespace PVNR_VETERINARY.Controllers
{
    [Route("[controller]")]
    [PaymentDeadlineFilter]
    public class PaymentResponseController : Controller
    {
        private readonly IPaymentRepo _repo;
        private readonly IConfiguration _config;
        private readonly ILogger<PaymentResponseController> _logger;
        private readonly IIPAddressService _ipService;
        private readonly string _serviceId;
        private readonly string _checkSum;
        private readonly ISMSService _smsService;
        private readonly IEmailService _mailService;

        public PaymentResponseController(IPaymentRepo repo,
            IConfiguration config,
            ILogger<PaymentResponseController> logger,
            IIPAddressService ipService,
            ISMSService smsService,
            IEmailService mailService)
        {
            _repo = repo;
            _config = config;
            _logger = logger;
            _ipService = ipService;
            _smsService = smsService;
            _serviceId = config["PaymentSettings:ServiceId"]!;
            _checkSum = config["PaymentSettings:checksumkey"]!;
            _mailService = mailService;
        }

        [HttpGet("Response")]
        [HttpPost("Response")]
        public async Task<IActionResult> PaymentResponse(string resp)
        {
            try
            {
                _logger.LogInformation("PG Response: " + resp);

                if (string.IsNullOrEmpty(resp))
                    return BadRequest("Response Failed");

                //  Decrypt
                string decrypted = Utility.Decrypt(resp.Replace(' ', '+'));

                _logger.LogInformation("PG Response Decrypt_Data: " + decrypted);

                if (string.IsNullOrEmpty(decrypted))
                    return BadRequest("Invalid response");

                var str = decrypted.Split('|');

                string paymentId = str[0];
                string refNumber = str[1];
                double baseAmount = Convert.ToDouble(str[2]);
                double convFee = Convert.ToDouble(str[3]);
                string deptId = str[4];
                string serviceId = str[5];
                string checksum = str[6]; // 
                string customerName = str[7];

                _logger.LogInformation($"(Online - refno  : RefNo: {refNumber}, Amount: {baseAmount} ServiceID: {serviceId}");

                //  DB validation
                var dbData = await _repo.CheckApplicationFeeAmount(paymentId);

                if (dbData == null)
                {
                    _logger.LogWarning($"Payment data not dound for OrderId {paymentId}");
                    return BadRequest("Invalid Payment");
                }

                double dbExamFee = dbData.EXAM_FEE;
                double dbProcessingFee = dbData.PROCESSING_FEE;
                double dbTotal = dbData.TOTAL_AMOUNT;
                bool status = Convert.ToBoolean(dbData.STATUS);

                double totalAmount = baseAmount + convFee;

                if (totalAmount != dbTotal)
                {
                    _logger.LogWarning($"Amount mismatch. DB: {totalAmount} BaseAmount: {baseAmount}");
                    return BadRequest("Amount Mismatch");
                }


                string validateChecksum = TSCheckSumValueRes(paymentId, refNumber, baseAmount.ToString(), serviceId);


                string ipAddress = _ipService.GetIPAddress();

                FlagModel result = new FlagModel();


                if (serviceId != _serviceId)
                {
                    _logger.LogWarning($"Invalid ServiceId. Received: {serviceId}");
                    return RedirectToAction("Failure", "FailurePage");
                }

                if (string.IsNullOrWhiteSpace(paymentId))
                {
                    _logger.LogWarning("PaymentId is null or empty.");
                    return RedirectToAction("Failure", "FailurePage");
                }


                //  Update DB 
                if (serviceId == _serviceId)
                {
                    string currentPrefix = $"PV{DateTime.Now.Year % 10}";

                    if (!paymentId.StartsWith(currentPrefix, StringComparison.OrdinalIgnoreCase))
                    {
                        _logger.LogWarning($"Invalid PaymentId Prefix: {paymentId}");
                        return RedirectToAction("Failure", "FailurePage");
                    }

                    if (paymentId.StartsWith(currentPrefix))
                    {
                        string updated_by = "APPLICATION";
                        result = await _repo.UpdatePaymentDetails(paymentId, ipAddress, refNumber, updated_by);
                    }
                }

                if (result.IsInserted)
                {
                    _logger.LogInformation("Payment Success: " + paymentId);

                    var paymentDetails = await _repo.PAYMENT_GETBY_PAYMENT_ID(paymentId.Trim());

                    if (paymentDetails != null)
                    {
                        try
                        {
                            var smsResponse = await _smsService.
                                SendSMS(paymentDetails.MOBILE_NO,
                                "PVNRTVU",
                                paymentDetails.CAND_NAME,
                                paymentDetails.PAYMENT_ID,
                                paymentDetails.TOTAL_PAYMENT.ToString().Trim(),
                                "PVNRTVU");

                            //SendMail(string email,
                            //string name, string referenceId, string amount, string fromCETName, string subjectCET, string teamName)
                            var mailResponse = await _mailService.
                                SendMail(paymentDetails.EMAIL_ID,
                                paymentDetails.CAND_NAME,
                                paymentDetails.PAYMENT_ID,
                                paymentDetails.TOTAL_PAYMENT.ToString().Trim(),
                                "PVNRTVU",
                                "",
                                "PVNRTVU");

                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"SMS Failed for PaymentId: {paymentId}");
                        }

                        //.Replace(" ", "+")!
                        //  Encrypt success data    
                        string encryptFormat = $"{paymentId}";
                        string encrypted = Utility.Encrypt(encryptFormat);
                        _logger.LogInformation($"Payment Success: {encrypted}");
                        return RedirectToAction("SuccessPage", "PaymentSuccess", new { PaymentRefId = encrypted });
                    }

                    else
                    {
                        string encryptFormat = $"{paymentId}";
                        string encrypted = Utility.Encrypt(encryptFormat);
                        _logger.LogWarning($"Payment update failed: {encrypted}");
                        return RedirectToAction("Failure", "FailurePage", new { PaymentRefId = encrypted });
                    }
                }
                else
                {
                    string encryptFormat = $"{paymentId}";
                    string encrypted = Utility.Encrypt(encryptFormat);
                    _logger.LogWarning($"Payment update failed: {encrypted}");
                    return RedirectToAction("Failure", "FailurePage", new { PaymentRefId = encrypted });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PG Response Error");
                return BadRequest("Technical Error");
            }
        }
        private string TSCheckSumValueRes(string RequestID, string PGRefNo, string Baseamount, string ServiceID)
        {

            string checksumkey = _checkSum;

            string url = string.Empty;

            string strBaseAmount = String.Format("{0:0.00}", Baseamount);

            String p_strValues = RequestID + PGRefNo + strBaseAmount + ServiceID + checksumkey;

            byte[] array = Encoding.ASCII.GetBytes(p_strValues);

            Helpers.Crc32 l_crc = new Helpers.Crc32();

            String l_checkSumValue = (l_crc.ComputeChecksum(array)).ToString();

            return l_checkSumValue;
        }



    }

}
