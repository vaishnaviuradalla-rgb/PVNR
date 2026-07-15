using Dapper;
using Microsoft.Data.SqlClient;
using PVNR_VETERINARY.ConnectionClass;
using PVNR_VETERINARY.Models;
using PVNR_VETERINARY.Models.AdmissionCorrectionsModel;
using PVNR_VETERINARY.Models.WebOptions;
using System.Data;
using System.Data.Common;
using System.Globalization;

namespace PVNR_VETERINARY.Repos
{
    public class AdmissionCorrectionsRepo : IAdmissionCorrectionsRepo
    {
        private readonly IDbConnectionFactory _DbConnection;

        public AdmissionCorrectionsRepo(IDbConnectionFactory DbConnection)
        {
            _DbConnection = DbConnection;
        }

        public async Task InsertCandOTP(string HallTicket, string OTP)
        {
            try
            {
                using var connection = _DbConnection.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@EAPCET_HALL_TIC", HallTicket);
                parameters.Add("@OTP", OTP);

                await connection.ExecuteAsync("PVNR_VET_INSERT_CORRECTIONS_OTP", parameters, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public async Task<string> GetLatestCandOTP(string HallTicket)
        {
            try
            {
                using var connection = _DbConnection.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@EAPCET_HALL_TIC", HallTicket);

                var otp = await connection.QueryFirstOrDefaultAsync<string>("PVNR_VET_GET_LATEST_CORRECTIONS_OTP", parameters, commandType: CommandType.StoredProcedure);

                return otp!;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }


        public async Task<AdmissionModel> GetCorrectionsCandData(string hallTicketNo, string dob)
        {
            try
            {

                using var connection = _DbConnection.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@EAPCET_HALL_TIC_NO", hallTicketNo);
                parameters.Add("@DOB", dob);

                var Data = await connection.QueryFirstOrDefaultAsync<AdmissionModel>("PVNR_VET_GET_CORRECTIONS_DATA_FOR_OTP", parameters,
                      commandType: CommandType.StoredProcedure);

                return Data;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task<AdmissionModel> GetCorrections(string hallTicket, string dob)
        {
            try
            {
                using (var db = _DbConnection.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@EAPCET_HALL_TIC_NO", hallTicket);
                    parameters.Add("@DOB", dob); // string because DB is varchar

                    var result = await db.QueryFirstOrDefaultAsync<AdmissionModel>(
                        //"GET_EAPCET_AGRICULTURE_COUNCILLING_DATA",
                        "GET_PVNR_CORRECTIONS_DATA",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result;
                }
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while fetching admission data");
                throw;
            }
        }

        public async Task<string> UpdateCandidateCorrections(InsertCorrectionsModel model)
        {
            try
            {
                using (var db = _DbConnection.CreateConnection())
                {
                    var parameters = new DynamicParameters();

                    parameters.Add("@EAPCET_HALL_TIC_NO", model.EAPCET_HALL_TIC_NO);
                    parameters.Add("@DOB",DateTime.ParseExact(model.DOB, "dd/MM/yyyy",
      CultureInfo.InvariantCulture).ToString("yyyy-MM-dd"));
                    parameters.Add("@PAYMENT_ID", model.PAYMENT_ID);
                    parameters.Add("@AADHAR_NO", model.AADHAR_NO);

                    parameters.Add("@CAND_NAME", model.CAND_NAME);
                    parameters.Add("@FATHER_NAME", model.FATHER_NAME);
                    parameters.Add("@MOTHER_NAME", model.MOTHER_NAME);
                    parameters.Add("@GENDER", model.GENDER);

                    parameters.Add("@EWS", model.EWS);
                    parameters.Add("@EWS_NUMBER", model.EWS_NUMBER);
                    parameters.Add("@EWS_CERTIFICATE", model.EWS_CERTIFICATE);
                    parameters.Add("@EWS_CATEGORY_TYPE", model.EWS_CATEGORY_TYPE);

                    parameters.Add("@SSC_MARKS_MEMO", model.SSC_MARKS_MEMO);

                    parameters.Add("@NCC", model.NCC);
                    parameters.Add("@NCC_CERTIFICATE", model.NCC_CERTIFICATE);

                    parameters.Add("@CAP", model.CAP);
                    parameters.Add("@CAP_CERTIFICATE", model.CAP_CERTIFICATE);

                    parameters.Add("@SP_GAMES", model.SP_GAMES);
                    parameters.Add("@SPORTS_CERTIFICATE", model.SPORTS_CERTIFICATE);

                    parameters.Add("@CLASSI_STUDIED_DIST", model.CLASSI_STUDIED_DIST);
                    parameters.Add("@CLASSII_STUDIED_DIST", model.CLASSII_STUDIED_DIST);
                    parameters.Add("@CLASSIII_STUDIED_DIST", model.CLASSIII_STUDIED_DIST);
                    parameters.Add("@CLASSIV_STUDIED_DIST", model.CLASSIV_STUDIED_DIST);
                    parameters.Add("@CLASSV_STUDIED_DIST", model.CLASSV_STUDIED_DIST);
                    parameters.Add("@CLASSVI_STUDIED_DIST", model.CLASSVI_STUDIED_DIST);
                    parameters.Add("@CLASSVII_STUDIED_DIST", model.CLASSVII_STUDIED_DIST);
                    parameters.Add("@CLASSVIII_STUDIED_DIST", model.CLASSVIII_STUDIED_DIST);
                    parameters.Add("@CLASSIX_STUDIED_DIST", model.CLASSIX_STUDIED_DIST);
                    parameters.Add("@CLASSX_STUDIED_DIST", model.CLASSX_STUDIED_DIST);
                    parameters.Add("@CLASSXI_STUDIED_DIST", model.CLASSXI_STUDIED_DIST);
                    parameters.Add("@CLASSXII_STUDIED_DIST", model.CLASSXII_STUDIED_DIST);

                    parameters.Add("@EDUCATIONAL_CERTIFICATE_I_XII", model.EDUCATIONAL_CERTIFICATE_I_XII);

                    parameters.Add("@CAND_LOCAL_AREA_ID", model.CAND_LOCAL_AREA_ID);

                    parameters.Add("@QUAL_EXAM_HALL_TIC_NO", model.QUAL_EXAM_HALL_TIC_NO);
                    parameters.Add("@QUAL_EXAM_MARKS_PERCENTAGE", model.QUAL_EXAM_MARKS_PERCENTAGE);
                    parameters.Add("@QUAL_EXAM_CERTIFICATE", model.QUAL_EXAM_CERTIFICATE);
                    parameters.Add("@QUAL_EXAM_ID", model.QUAL_EXAM_ID);

                    parameters.Add("@FARMER_QUOTA", model.FARMER_QUOTA);
                    parameters.Add("@FARMER_FORM_1", model.FARMER_FORM_1);
                    parameters.Add("@FARMER_FORM_2", model.FARMER_FORM_2);
                    parameters.Add("@PAATTADAR_PASS_BOOK_1B", model.PAATTADAR_PASS_BOOK_1B);

                    parameters.Add("@CHECK_ELIGIBILITY_DISABILITY", model.CHECK_ELIGIBILITY_DISABILITY);

                    parameters.Add("@CREATED_IP", model.CREATED_IP);

                    parameters.Add("@CASTE_CERTIFICATE", model.CASTE_CERTIFICATE);
                    parameters.Add("@SADAREM_CERTIFICATE", model.SADAREM_CERTIFICATE);
                    parameters.Add("@TRANSFER_CERTIFICATE", model.TRANSFER_CERTIFICATE);
                    parameters.Add("@RESIDENCE_CERTIFICATE", model.RESIDENCE_CERTIFICATE);
                    parameters.Add("@EAPCET_RANKCARD_CERTIFICATE", model.EAPCET_RANKCARD_CERTIFICATE);

                    string result = await db.QueryFirstOrDefaultAsync<string>(
                        "PVNR_VET_CAND_CORRECTIONS_UPDATE_NEW1",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return result;
                }
            }
            catch (Exception ex)    
            {
                throw;
            }
        }
    }
}
