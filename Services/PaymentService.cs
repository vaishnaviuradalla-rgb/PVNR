using DocumentFormat.OpenXml.Office2016.Excel;
using PVNR_VETERINARY.Dtos;
using PVNR_VETERINARY.Helpers;
using PVNR_VETERINARY.Models.Common;
using PVNR_VETERINARY.Repos;
using System.Data;
using static PVNR_VETERINARY.Middleware.CustomExceptions;
using static PVNR_VETERINARY.Models.PaymentModel;
using static PVNR_VETERINARY.Models.PaymentStatusModel;

namespace PVNR_VETERINARY.Services
{

    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepo _paymentrepo;
        private readonly IIPAddressService _ipService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<PaymentService> _logger;
        private readonly IConfiguration _config;
        private readonly string _serviceId;
        private readonly IConnectedService _connectedService;


        public PaymentService(
          IPaymentRepo repo, IIPAddressService ipService, IHttpContextAccessor httpContextAccessor,
          ILogger<PaymentService> logger, IConfiguration config, IConnectedService connectedService)
        {
            _paymentrepo = repo;
            _ipService = ipService;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _config = config;
            _serviceId = config["PaymentSettings:ServiceId"]!;
            _connectedService = connectedService;
        }

        public async Task<CandidateDetailsDto> GetCandidateDetails(string htno, string dob)
        {
            var candidate_ = await _paymentrepo.GetCandidateDetails(htno, dob);

            var candidate = candidate_.FirstOrDefault();

            if (candidate == null)
                return null!;

            if (candidate.FLAG == "HALLTICKET_NO_EXISTS")
            {
                return new CandidateDetailsDto
                {
                    flag = "HALLTICKET_NO_EXISTS"
                };
            }

            string conversionph = GetPh(candidate.PH);

            return new CandidateDetailsDto
            {
                hallticketNum = candidate.EAPCET_HALL_TIC_NO,

                candName = candidate.CAND_NAME,

                aadharNo = string.IsNullOrWhiteSpace(candidate.AADHAR_NO) ? "NA" : candidate.AADHAR_NO,

                mobileNo = candidate.MOBILE_NO,

                differentlyAbled = candidate.DIFFERENTLY_ABLED,

                categoryName = candidate.CATEGORY_NAME.ToString(),

                categoryId = candidate.CATEGORY_ID,

                ph = conversionph,

                phId = candidate.PH,
                //ews = candidate.EWS,
                //ewsNum = candidate.EWS_NUMBER,

                email = candidate.EMAIL,

                dob = Convert.ToDateTime(candidate.DOB).ToString("dd/MM/yyyy"),

            };
        }

        public async Task<ApiResponse<PaymentResponseModel>> InitiatePayment(string payMode)
        {
            var response = new PaymentResponseModel();

            int currentTime = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));

            if (currentTime > 234500 || currentTime < 1500)
            {
                return ResponseHelper.Fail<PaymentResponseModel>("Payment not allowed at this time");
            }
            if (string.IsNullOrEmpty(payMode))
            {
                return ResponseHelper.Fail<PaymentResponseModel>("Payment mode is not selected. Please Payment mode");
            }

            var candidate = _httpContextAccessor.HttpContext?.Session.GetObject<CandidateDetailsDto>("CandidateData");

            if (candidate == null)
            {
                return ResponseHelper.Fail<PaymentResponseModel>("Session Expired");
            }

            string paymentId = await GeneratePaymentId();


            if (string.IsNullOrEmpty(paymentId))
            {
                return ResponseHelper.Fail<PaymentResponseModel>("Payment Id is not generated failed to initiate payment. Please try again later");
            }
            else
            {
                candidate.paymentId = paymentId;
            }

            int providerId = GetPaymentProviderId(payMode);


            if (Convert.ToString(providerId) == null || providerId == 0 || Convert.ToString(providerId) == string.Empty)
            {
                ResponseHelper.Fail<PaymentResponseModel>("Payment Provider is not generated");
            }
            else
            {
                candidate.providerId = providerId;
            }

            int categoryId = GetCategoryId(candidate.categoryName);

            if (Convert.ToString(categoryId) == null || providerId == 0 || Convert.ToString(categoryId) == string.Empty)
            {
                ResponseHelper.Fail<PaymentResponseModel>("categoryId is not generated");
            }
            else
            {
                candidate.categoryId = categoryId;
            }
            if (string.IsNullOrEmpty(payMode))
            {
                return ResponseHelper.Fail<PaymentResponseModel>("Payment mode is not selected. Please Payment mode");
            }
            else
            {
                candidate.payMode = payMode;
            }

            var objreq = new PaymentAmountRequest
            {
                CategoryId = candidate.categoryId,
                Ph = candidate.phId,
                PayMode = candidate.payMode
            };

            var amounts = CalculateFinalAmounts(objreq);

            candidate.applicationAmount = amounts.Result.ApplicationFee.ToString();
            candidate.ProcessingFee = amounts.Result.FinalProcessingFee.ToString();
            candidate.TotalAmount = amounts.Result.TotalAmount.ToString();

            var LogInsertResponse = await InsertPayment(candidate);

            if (LogInsertResponse == "LASTDATE_COMPLETED")
            {
                return ResponseHelper.Fail<PaymentResponseModel>("Payment Last Date is completed");
            }

            if (LogInsertResponse == "SUBMIT_APPLICATION")
            {
                return ResponseHelper.Fail<PaymentResponseModel>("Application is already done these details");
            }

            if (LogInsertResponse == "INSERTED")
            {
                var suucessresponse = BuildSuccessResponse(candidate);
                return ResponseHelper.Success(suucessresponse, "Payment initiated successfully");
            }

            if (LogInsertResponse == "PAYMENT_ID_EXISTS")
            {
                paymentId = await GeneratePaymentId();

                LogInsertResponse = await InsertPayment(candidate);

                if (LogInsertResponse == "INSERTED")
                {
                    var suucessresponse = BuildSuccessResponse(candidate);

                    return ResponseHelper.Success(suucessresponse, "Payment initiated successfully");
                }
                else
                {
                    return ResponseHelper.Fail<PaymentResponseModel>("Failed to initiate payment. Please try again later");
                }
            }

            if (LogInsertResponse == "MOBILE_NO_EXISTS")
            {
                return ResponseHelper.Fail<PaymentResponseModel>("Payment already done with this mobile number exists");
            }
            if (LogInsertResponse == "HALLTICKET_NO_EXISTS")
            {
                return ResponseHelper.Fail<PaymentResponseModel>("Payment already done with this Hallticket number exists");
            }

            else
            {
                return ResponseHelper.Fail<PaymentResponseModel>("Failed to initiate payment. Please try again later");
            }
        }

        public async Task<string> GeneratePaymentId()
        {
            var guid = Guid.NewGuid().ToString();

            // Step 2: Extract last segment
            var secretCode = guid.Substring(guid.LastIndexOf("-") + 1);

            // Step 3: Clean + format
            secretCode = secretCode
                .ToUpper()
                .Replace('O', 'W')
                .Replace('0', '4');

            // Step 4: Take first 2 chars
            secretCode = secretCode.Substring(0, 2);

            // Step 5: Call repo
            var paymentId = await _paymentrepo.GenPaymentId(secretCode);

            if (string.IsNullOrWhiteSpace(paymentId))
            {
                _logger.LogWarning($"Payment Id is not generated {paymentId}");
                return null!;
            }

            return paymentId;

        }


        private int GetPaymentProviderId(string payMode)
        {

            return payMode switch
            {
                "CC" => 1,  //  CC
                "DC" => 2,  // DC
                "NB" => 3, // NB
                "NBM" => 4,// NB Prime Banks
                "UPI" => 5,// NB Prime Banks
                _ => throw new ValidationException("Invalid Payment Mode")
            };
        }

        private int GetCategoryId(string categoryName)
        {
            return categoryName switch
            {

                "OC" => 1,
                "BC_A" => 2,
                "BC_B" => 3,
                "BC_C" => 4,
                "BC_D" => 5,
                "BC_E" => 6,
                "SC (GROUP-I)" => 7,
                "SC (GROUP-II)" => 8,
                "SC (GROUP-III)" => 9,
                "ST" => 10,
                _ => throw new ValidationException("Invalid Category Name")
            };
        }
        private string GetPh(int ph)
        {

            return ph switch
            {

                1 => "YES",
                0 => "NO",
                _ => throw new ValidationException("Invalid Ph")
            };
        }
        private async Task<string> InsertPayment(CandidateDetailsDto model)
        {

            var dto = new PaymentLogDto
            {
                PaymentId = model.paymentId,
                HallTicketNo = model.hallticketNum,
                CandName = model.candName,
                email = model.email,
                Phone = model.mobileNo,
                Dob = model.dob,
                categoryId = model.categoryId,
                applictionAmount = model.applicationAmount,
                processingFee = model.ProcessingFee,
                totalAmount = model.TotalAmount,
                CreatedIP = _ipService.GetIPAddress(),
                ph = model.phId,
                PaymentProviderId = model.providerId,
                
               

            };
            return await _paymentrepo.InsertPaymentLogAsync(dto);
        }


        public PaymentResponseModel BuildSuccessResponse(CandidateDetailsDto model)
        {
            // write here model validation
            var request = _httpContextAccessor.HttpContext!.Request;

            var baseUrl = $"{request.Scheme}://{request.Host}{request.PathBase}";

            string encryptFormat =
                $"{model.paymentId}|{model.candName}| {model.email} | {model.mobileNo} | {model.hallticketNum} | {model.applicationAmount}| {model.ProcessingFee} | {model.TotalAmount} | {model.payMode} ";

            string encrypted = Utility.Encrypt(encryptFormat);

            return new PaymentResponseModel
            {
                Success = true,
                Message = "Payment initiated successfully",
                PaymentId = model.paymentId,
                RedirectUrl = $"{baseUrl}/PGRedirection/PGRedirect?data={encrypted}"
            };
        }



        public async Task<List<PaymentStausResponseDTO>> CheckApplicantPaymentStatusService(string appNo, string mobileNo)
        {
            var payments = await _paymentrepo.CheckPaymentStatus(appNo, mobileNo);

            if (payments == null || !payments.Any())
                return new List<PaymentStausResponseDTO>();

            if (payments.Any(p => p.PAYMENTSTATUS?.ToUpper() == "SUCCESS"))  //|| p.PAYMENTSTATUS?.ToUpper() == "NOTEXISTS")
            {
                return MapToPaymentStatusDto(payments);
            }

            foreach (var payment in payments.Where(p => p.PAYMENTSTATUS?.ToUpper() == "LOG"))
            {
                var transactionStatus = await _connectedService.PaymentReverificationStatus(payment.PAYMENT_ID, _serviceId);

                if (transactionStatus.Length != 6)
                {
                    throw new Exception("Your payment transaction status is Failed.Please make a new payment");
                }

                string verify = transactionStatus[0];
                string paymentId = transactionStatus[1];
                string paymentRefId = transactionStatus[2];
                decimal baseAmount = Convert.ToDecimal(transactionStatus[3]);
                decimal gst = Convert.ToDecimal(transactionStatus[4]);
                string serviceId = transactionStatus[5];

                _logger.LogInformation("PG Response: {Verify},{PaymentId}, {paymentRefId}, {baseAmount}, {gst}, {serviceId}", verify, paymentId, paymentRefId, baseAmount, gst, serviceId);


                if (verify.ToUpper() == "SUCCESS" && paymentId == payment.PAYMENT_ID)
                {
                    decimal totalAmount = baseAmount + gst;

                    if (totalAmount == Convert.ToDecimal(payment.TOTAL_AMOUNT))
                    {
                        string ip = _ipService.GetIPAddress();

                        _logger.LogInformation($"CONFIRM: paymentIdFromSp: {payment.PAYMENT_ID}, verify : {verify},  paymentID: {paymentId}, paymentRefId: {paymentRefId}");

                        var updated_by = "PAYMENT_STATUS";
                        var result = await _paymentrepo.UpdatePaymentDetails(payment.PAYMENT_ID, ip, paymentRefId, updated_by);

                        if (result.IsInserted)
                        {
                            _logger.LogInformation("Payment updated successfully: {PaymentId}", payment.PAYMENT_ID);
                        }
                    }
                }
                else
                {
                    payment.PAYMENTSTATUS = "FAILED";
                    _logger.LogWarning("Your payment transaction status is Failed.Please make a new payment: {PaymentId}", payment.PAYMENT_ID);
                }
            }

            // Re-fetch updated data
            var updatedPayments = await _paymentrepo.CheckPaymentStatus(appNo, mobileNo);

            if (updatedPayments == null || !updatedPayments.Any())
                return new List<PaymentStausResponseDTO>();

            return MapToPaymentStatusDto(updatedPayments);
        }



        private List<PaymentStausResponseDTO> MapToPaymentStatusDto(List<PaymentStatusResponse> payments)
        {
            return payments.Select(p => new PaymentStausResponseDTO
            {
                paymentId = p.PAYMENT_ID,
                paymentStatus = p.PAYMENTSTATUS,
                totalAmount = p.TOTAL_AMOUNT
            }).ToList();
        }


        public async Task<PaymentAmountResponse> CalculateFinalAmounts(PaymentAmountRequest request)
        {
            if (request == null)
            {
                return new PaymentAmountResponse
                {
                    Success = false,
                    Message = "Invalid Request"
                };
            }

            int finalCategoryId = 1;

            if (request.Ph == 0)
            {
                if (request.CategoryId >= 1 &&
                    request.CategoryId <= 6)
                {
                    finalCategoryId = 1;
                }
                else if (request.CategoryId >= 7 &&
                         request.CategoryId <= 10)
                {
                    finalCategoryId = 2;
                }
            }
            else if (request.Ph == 1)
            {
                finalCategoryId = 2;
            }


            int providerId = GetPaymentProviderId(request.PayMode);


            var amountDetails = await _paymentrepo.GetAmountDetails("PVNRVTE", finalCategoryId, providerId);

            if (amountDetails == null)
            {
                return new PaymentAmountResponse
                {
                    Success = false,
                    Message = "Amount Details Not Found"
                };
            }


            decimal finalExamFee =
                amountDetails.APPLICATION_FEE;

            return new PaymentAmountResponse
            {
                Success = true,

                Message = "Success",

                CategoryId = finalCategoryId,

                ApplicationFee = amountDetails.APPLICATION_FEE,

                ProcessingFee = amountDetails.PROCESSING_FEE,

                Tax = amountDetails.TAX,

                FinalProcessingFee =
                    amountDetails.FINAL_PROCESSING_FEE,

                TotalAmount =
                    amountDetails.TOTAL_AMOUNT,

                FinalExamFee =
                    finalExamFee
            };
        }
    }
}

