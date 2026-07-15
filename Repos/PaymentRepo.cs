using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using PVNR_VETERINARY.ConnectionClass;
using PVNR_VETERINARY.Dtos;
using PVNR_VETERINARY.Models;
using System.Data;
using System.Globalization;
using static PVNR_VETERINARY.Middleware.CustomExceptions;
using static PVNR_VETERINARY.Models.FalgModel;
using static PVNR_VETERINARY.Models.PaymentModel;
using static PVNR_VETERINARY.Models.PaymentStatusModel;
using static PVNR_VETERINARY.Models.PrintReceiptViewModel;


namespace PVNR_VETERINARY.Repos
{
    public class PaymentRepo : IPaymentRepo
    {
        public readonly IDbConnectionFactory _connection;
        public readonly ILogger<PaymentRepo> _logger;
        public string? FLAG { get; } = string.Empty;
        public PaymentRepo(IDbConnectionFactory connection, ILogger<PaymentRepo> logger)
        {
            _connection = connection;
            _logger = logger;
        }

        public async Task<List<CandidateModel>> GetCandidateDetails(string htno, string dob)
        {
            using var conn = _connection.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EAPCET_HALL_TIC_NO", htno);
            parameters.Add("@DOB", dob);

            var result = await
                conn.QueryAsync<CandidateModel>("PVNR_CAND_DETAILS_GET",
                parameters, commandType: CommandType.StoredProcedure);

            return result.ToList();
        }


        public async Task<string> GenPaymentId(string GUID)
        {
            using var connection = _connection.CreateConnection();

            var maxId = await connection.QueryFirstOrDefaultAsync<int>("PVNR_PAYMENT_SEQUENCE_GENERATE",
                commandType: CommandType.StoredProcedure);

            //var yearDigit = DateTime.Now.Year % 10;

            var paymentId = $"PV6{maxId.ToString().PadLeft(7, '0')}{GUID}";

            if (string.IsNullOrEmpty(paymentId))
            {
                throw new NotFoundException("NotFoundException");
            }
            return paymentId;
        }
        public async Task<List<CheckPaymentStatus>> CHECK_PAYMENT_STATUS(CandidateDetailsDto model)
        {
            using var connection = _connection.CreateConnection();
            var parameters = new
            {
                HALL_TIC_NO = model.hallticketNum,
                MOBILE_NO = model.mobileNo,
            };

            var result = await connection.QueryAsync<CheckPaymentStatus>(
                "PVNR_CHECK_PAYMENT_STATUS",    
                parameters,
                commandType: CommandType.StoredProcedure);

            if (result == null)
            {
                _logger.LogWarning(
                    $"No payment configuration found {model.hallticketNum} Category {model.mobileNo}");

                throw new NotFoundException("No records found");
            }

            return result.ToList();
        }

        public async Task<string> InsertPaymentLogAsync(PaymentLogDto dto)
        {
            using var conn = _connection.CreateConnection();

            var Parameters = new DynamicParameters();


            /*@PAYMENT_ID  VARCHAR(16),                              
@EAPCET_HALL_TIC_NO VARCHAR(16),                                    
@CAND_NAME  VARCHAR(96),                                   
@EMAIL_ID VARCHAR(50),                                 
@MOBILE_NO  VARCHAR(10),                                                                                      
@CATEGORY_ID  TINYINT,                                      
@APPLICATION_FEE  NUMERIC(14,2),                                                      
@PROCESSING_FEE NUMERIC(14,2),                                      
@TOTAL_AMOUNT NUMERIC(14,2),                                                             
@CREATED_IP  VARCHAR(24) ,                                                   
@ISPH TINYINT,                                  
@PAYMENT_PROVIDER_ID INT,                                      
@AADHAR_NO VARCHAR(12)    */

            Parameters.Add("@PAYMENT_ID", dto.PaymentId);
            Parameters.Add("@EAPCET_HALL_TIC_NO", dto.HallTicketNo);
            Parameters.Add("@CAND_NAME", dto.CandName);
            Parameters.Add("@EMAIL_ID", dto.email);
            Parameters.Add("@MOBILE_NO", dto.Phone);
            Parameters.Add("@CATEGORY_ID", dto.categoryId);
            Parameters.Add("@APPLICATION_FEE", dto.applictionAmount);
            Parameters.Add("@PROCESSING_FEE", dto.processingFee);
            Parameters.Add("@TOTAL_AMOUNT", dto.totalAmount);
            Parameters.Add("@CREATED_IP", dto.CreatedIP);
            Parameters.Add("@ISPH", dto.ph);
            Parameters.Add("@PAYMENT_PROVIDER_ID", dto.PaymentProviderId);
            
            

            var result = await conn.ExecuteScalarAsync<string>("PVNR_PAYMENT_LOG_INSERT", Parameters, commandType: CommandType.StoredProcedure
            );

            return result?.ToUpper()!;
        }

        public async Task<CheckApplicationFeeAmountResponse> CheckApplicationFeeAmount(string paymentId)
        {
            using var connection = _connection.CreateConnection();
            var parameters = new
            {
                PAYMENT_ID = paymentId,
            };

            var result = await connection.QueryFirstOrDefaultAsync<CheckApplicationFeeAmountResponse>(
                "CheckFeeAmount",
                parameters,
                commandType: CommandType.StoredProcedure);

            if (result == null)
            {
                _logger.LogWarning($"Getting Data Fialed {paymentId}");

                throw new NotFoundException("No records found");
            }

            return result;
        }
        public async Task<FlagModel> UpdatePaymentDetails
          (string PaymentFeeID, string UpdatedIP, string PaymentRef,string updated_by)
        {
            using var connection = _connection.CreateConnection();
            var parameters = new
            {
                PAYMENT_ID = PaymentFeeID,
                UPDATED_IP = UpdatedIP,
                APPLICATION_NUMBER = "",
                PAYMENT_REF = PaymentRef,
                UPDATED_BY = updated_by,
            };
            var result = await connection.QueryFirstOrDefaultAsync<FlagModel>(
                "PVNR_PAYMENT_LOG_UPDATE",
                parameters,
                commandType: CommandType.StoredProcedure);

            if (result == null)
            {
                _logger.LogWarning($"Log Update Fialed {PaymentFeeID}");

                throw new NotFoundException("No records found");
            }

            return result;
        }


        // @EAPCET_HALL_TIC_NO  VARCHAR(16),        
        //@MOBILE_NO VARCHAR(10)
        public async Task<List<PaymentStatusResponse>> CheckPaymentStatus(string ApplicationNo, string MobileNo)
        {
            using var conn = _connection.CreateConnection();
            var result = await conn.QueryAsync<PaymentStatusResponse>(
                "PVNR_CHECK_PAYMENT_STATUS",
                new { EAPCET_HALL_TIC_NO = ApplicationNo, MOBILE_NO = MobileNo },
                commandType: CommandType.StoredProcedure
            );

            var data = result.ToList();

            if (!data.Any())
            {
                _logger.LogWarning($"No candidate found for ApplicationNo: {ApplicationNo}, MobileNo: {MobileNo}");
            }
            return data;
        }
        public async Task<PaymentGetbyPaymentIdmdoel> PAYMENT_GETBY_PAYMENT_ID(string paymentId)
        {
            using var connection = _connection.CreateConnection();
            var parameters = new
            {
                PAYMENT_ID = paymentId,
            };

            var result = await connection.QueryFirstOrDefaultAsync<PaymentGetbyPaymentIdmdoel>(
                "PAYMENT_GETBY_PAYMENT_ID",  
                parameters,
                commandType: CommandType.StoredProcedure);

            if (result == null)
            {
                _logger.LogWarning($"Getting Data Fialed {paymentId}");

                throw new NotFoundException("No records found");
            }

            return result;
        }

        public async Task<List<GetCandDetails>> GetCandidateDetails(string paymentId)
        {
            using var conn = _connection.CreateConnection();

            var result = await conn.QueryAsync<GetCandDetails>(
                "PVNR_CAND_PAYMENT_DETAILS_PRINT",
                new { PAYMENT_ID = paymentId },
                commandType: CommandType.StoredProcedure
            );

            var data = result.ToList();

            if (!data.Any())
            {
                _logger.LogWarning("No candidate found for PaymentId: {PaymentId}", paymentId);
            }

            return data;
        }


        public async Task<AmountMasterDto?> GetAmountDetails(string cetName, int categoryId, int providerId)
        {
            using var conn = _connection.CreateConnection();

            var result = await conn.QueryFirstOrDefaultAsync<AmountMasterDto>(
                "PVNR_VET_AMOUNTS_MASTER_GET",
                new
                {
                    CET_NAME = cetName,
                    CATEGORY_ID = categoryId,
                    PAYMENT_PROVIDER_ID = providerId
                },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
    }
}