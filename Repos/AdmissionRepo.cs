using Dapper;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using PVNR_VETERINARY.ConnectionClass;
using PVNR_VETERINARY.Models;
using System.Data;
using System.Globalization;
using static PVNR_VETERINARY.Middleware.CustomExceptions;


namespace PVNR_VETERINARY.Repos
{
    public class AdmissionRepo : IAdmissionRepo
    {
        public readonly IDbConnectionFactory _connection;
        public readonly ILogger<AdmissionRepo> _logger;
        public string? FLAG { get; } = string.Empty;
        public AdmissionRepo(IDbConnectionFactory connection, ILogger<AdmissionRepo> logger)
        {
            _connection = connection;
            _logger = logger;
        }


        public async  Task<AdmissionModel> GetStudentAdmissionData(string hallTicket, string dob)
        {
            try
            {
                using (var db = _connection.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@EAPCET_HALL_TIC_NO", hallTicket);
                    parameters.Add("@DOB", dob); // string because DB is varchar

                    var result = await db.QueryFirstOrDefaultAsync<AdmissionModel>(
                        //"GET_EAPCET_AGRICULTURE_COUNCILLING_DATA",
                        "GET_EAPCET_AGRICULTURE_COUNCILLING_DATA_NEW",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching admission data");
                throw;
            }
        }

        public async Task<string> InsertAdmissionData(InsertAdmissionModel insertmodel)
        {
            try
            {
                using (var db = _connection.CreateConnection())
                {
                    var parameters = new DynamicParameters();

                    parameters.Add("@EAPCET_HALL_TIC_NO", insertmodel.EAPCET_HALL_TIC_NO);
                    parameters.Add("@DOB", insertmodel.DOB);
                    parameters.Add("@CAND_NAME", insertmodel.CAND_NAME);
                    parameters.Add("@AADHAR_NO", insertmodel.AADHAR_NO);
                    parameters.Add("@FATHER_NAME", insertmodel.FATHER_NAME);
                    parameters.Add("@MOTHER_NAME", insertmodel.MOTHER_NAME);
                    parameters.Add("@GENDER", insertmodel.GENDER);
                    parameters.Add("@ADDRESS", insertmodel.ADDRESS);
                    parameters.Add("@EMAIL", insertmodel.EMAIL);
                    parameters.Add("@MINORITY", insertmodel.MINORITY);
                    parameters.Add("@MINORITY_TYPE", insertmodel.MINORITY_TYPE);

                    parameters.Add("@CATEGORY_ID", insertmodel.CATEGORY_ID);
                    parameters.Add("@CAST_CATEGORY_TYPE", insertmodel.CAST_CATEGORY_TYPE);
                    
                    parameters.Add("@CASTE_CERT_NO", insertmodel.CASTE_CERT_NO);
                    parameters.Add("@EWS", insertmodel.EWS);
                    parameters.Add("@EWS_NUMBER", insertmodel.EWS_NUMBER);
                    parameters.Add("@MOBILE_NO", insertmodel.MOBILE_NO);
                    parameters.Add("@ALTERNATE_MOBILE_NO", insertmodel.ALTERNATE_MOBILE_NO);
                    parameters.Add("@PH", insertmodel.PH);
                   
                    parameters.Add("@DIFFERENTLY_ABLED_TYPE",0);
                    parameters.Add("@NCC", insertmodel.NCC);
                    parameters.Add("@SP_GAMES", insertmodel.SP_GAMES);
                    
                    parameters.Add("@LOCAL_AREA_ID", insertmodel.LOCAL_AREA_ID);
                    parameters.Add("@CAND_LOCAL_AREA_ID", insertmodel.CAND_LOCAL_AREA_ID);

                    parameters.Add("@CAP", insertmodel.CAP);

                    parameters.Add("@CLASSI_STUDIED_DIST", insertmodel.CLASSI_STUDIED_DIST);
                    parameters.Add("@CLASSII_STUDIED_DIST", insertmodel.CLASSII_STUDIED_DIST);
                    parameters.Add("@CLASSIII_STUDIED_DIST", insertmodel.CLASSIII_STUDIED_DIST);
                    parameters.Add("@CLASSIV_STUDIED_DIST", insertmodel.CLASSIV_STUDIED_DIST);
                    parameters.Add("@CLASSV_STUDIED_DIST", insertmodel.CLASSV_STUDIED_DIST);
                    parameters.Add("@CLASSVI_STUDIED_DIST", insertmodel.CLASSVI_STUDIED_DIST);
                    parameters.Add("@CLASSVII_STUDIED_DIST", insertmodel.CLASSVII_STUDIED_DIST);
                    parameters.Add("@CLASSVIII_STUDIED_DIST", insertmodel.CLASSVIII_STUDIED_DIST);
                    parameters.Add("@CLASSIX_STUDIED_DIST", insertmodel.CLASSIX_STUDIED_DIST);
                    parameters.Add("@CLASSX_STUDIED_DIST", insertmodel.CLASSX_STUDIED_DIST);
                    parameters.Add("@CLASSXI_STUDIED_DIST", insertmodel.CLASSXI_STUDIED_DIST);
                    parameters.Add("@CLASSXII_STUDIED_DIST", insertmodel.CLASSXII_STUDIED_DIST);
                    
                    parameters.Add("@QUAL_EXAM_MARKS_PERCENTAGE", insertmodel.QUAL_EXAM_MARKS_PERCENTAGE);
                    parameters.Add("@QUAL_EXAM_CERTIFICATE", insertmodel.QUAL_EXAM_CERTIFICATE);
                    parameters.Add("@QUAL_EXAM_HALL_TIC_NO", insertmodel.QUAL_EXAM_HALL_TIC_NO);
                    parameters.Add("@QUAL_EXAM_ID", insertmodel.QUAL_EXAM_ID);
                    
                    parameters.Add("@RANK", insertmodel.RANK);
                    parameters.Add("@EAPCET_MARKS", insertmodel.EAPCET_MARKS);
                    parameters.Add("@FARMER_QUOTA", insertmodel.FARMER_QUOTA);
                    parameters.Add("@FARMER_FORM_1", insertmodel.FARMER_FORM_1);
                    parameters.Add("@FARMER_FORM_2", insertmodel.FARMER_FORM_2);
                    parameters.Add("@PAATTADAR_PASS_BOOK_1B", insertmodel.PAATTADAR_PASS_BOOK_1B);
                   
                    parameters.Add("@GRIEVANCE_REQUEST",0);
                    parameters.Add("@PH_CERTIFICATE_NO", insertmodel.PH_CERTIFICATE_NO);
                    parameters.Add("@CHECK_ELIGIBILITY_DISABILITY", insertmodel.CHECK_ELIGIBILITY_DISABILITY);

                    parameters.Add("@CASTE_CERTIFICATE", insertmodel.CASTE_CERTIFICATE);
                    parameters.Add("@EWS_CERTIFICATE", insertmodel.EWS_CERTIFICATE);
                    parameters.Add("@EWS_CATEGORY_TYPE", insertmodel.EWS_CATEGORY_TYPE);
                    parameters.Add("@SSC_MARKS_MEMO", insertmodel.SSC_MARKS_MEMO);
                    parameters.Add("@SADAREM_CERTIFICATE", insertmodel.SADAREM_CERTIFICATE);
                    parameters.Add("@SUBMIT_STATUS", insertmodel.SUBMIT_STATUS);
                    parameters.Add("@IP_ADDRESS", insertmodel.SUBMITTED_IP);
                    
                    parameters.Add("@CATEGORY_FLAG", insertmodel.CATEGORY_FLAG);

                    parameters.Add("@EDUCATIONAL_CERTIFICATE_I_XII", insertmodel.EDUCATIONAL_CERTIFICATE_I_XII);
                    parameters.Add("@TRANSFER_CERTIFICATE", insertmodel.TRANSFER_CERTIFICATE);
                    parameters.Add("@COURSE_ID", insertmodel.COURSE_ID);
                    parameters.Add("@EAPCET_RANKCARD_CERTIFICATE", insertmodel.EAPCET_RANKCARD_CERTIFICATE);
                    parameters.Add("@RESIDENCE_CERTIFICATE", insertmodel.RESIDENCE_CERTIFICATE);

                    parameters.Add("@NCC_CERTIFICATE", insertmodel.NCC_CERTIFICATE);
                    parameters.Add("@SPORTS_CERTIFICATE", insertmodel.SPORTS_CERTIFICATE);
                    parameters.Add("@CAP_CERTIFICATE", insertmodel.CAP_CERTIFICATE);




                    var result = await db.QueryFirstOrDefaultAsync<string>(
                        //"PVNR_VET_CAND_DETAILS_LOG_INSERT",
                        "PVNR_VET_CAND_DETAILS_INS_NEW",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result;
                }
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while inserting data");
                throw ex;
            }
        }


        public async Task<string> ConfirmAdmissionData(string EapcetHallticketNo, string Dob, string ipaddress)
        {
            try
            {
                using (var db = _connection.CreateConnection())
                {
                    var parameters = new DynamicParameters();

                    parameters.Add("@EAPCET_HALL_TIC_NO", EapcetHallticketNo);
                    parameters.Add("@DOB", Dob);
                    parameters.Add("@CREATED_IP", ipaddress);

                    var result = await db.QueryFirstOrDefaultAsync<string>(
                        "PVNR_VET_CAND_DETAILS_CONFIRM",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result;
                }
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while inserting data");
                throw ex;
            }
        }

        
        


    }
}