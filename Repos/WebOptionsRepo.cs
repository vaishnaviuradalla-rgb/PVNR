using Dapper;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using PVNR_VETERINARY.ConnectionClass;
using PVNR_VETERINARY.Models.WebOptions;
using System.Data;
using static PVNR_VETERINARY.Middleware.CustomExceptions;
using static PVNR_VETERINARY.Models.FalgModel;

namespace PVNR_VETERINARY.Repos
{
    public class WebOptionsRepo : IWebOptionsRepo
    {   
        private readonly IDbConnectionFactory _dbConnection;

        public WebOptionsRepo(
            IDbConnectionFactory dbConnection)
        {
            _dbConnection = dbConnection;
        }


        public async Task<WebOptionsViewModel> GetWebOptionsData(
            string hallTicketNo,
            string dob)
        {
            using var connection = _dbConnection.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EAPCET_HALL_TIC_NO", hallTicketNo);
            parameters.Add("@DOB", dob);

            using var multi = await connection.QueryMultipleAsync(
                "PVNR_VET_GET_WEBOPTIONS_DATA",
                parameters,
                commandType: CommandType.StoredProcedure);

            var model = new WebOptionsViewModel();

            model.FLAG = (await multi.ReadFirstAsync<Flag>()).FLAG;

            // RESULT 1 : Candidate
            model.CandidateDetails =
                await multi.ReadFirstOrDefaultAsync<CandidateDetails>();

            // RESULT 2 : Available Colleges
            model.AvailableColleges =
                (await multi.ReadAsync<AvailableCollegeModel>()).ToList();

            // RESULT 3 : Selected Colleges
            model.SelectedColleges =
                (await multi.ReadAsync<SelectedCollegeModel>()).ToList();

            return model;
        }
        public async Task InsertOTP(string hallTicket, string otp)
        {
            using var connection = _dbConnection.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EAPCET_HALL_TIC", hallTicket);
            parameters.Add("@OTP", otp);

            await connection.ExecuteAsync(
                "PVNR_VET_INSERT_WEBOPTIONS_OTP",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<string> GetLatestOTP(string hallTicket)
        {
            using var connection = _dbConnection.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EAPCET_HALL_TIC", hallTicket);

            var otp = await connection.QueryFirstOrDefaultAsync<string>(
                "PVNR_VET_GET_LATEST_WEBOPTIONS_OTP",
                parameters,
                commandType: CommandType.StoredProcedure);

            return otp!;
        }

        public async Task<string> SaveOptions(
    string hallTicket,
    List<SaveWebOptionModel> options,
    string ipAddress)
        {
            using var connection = _dbConnection.CreateConnection();

            DataTable table = new DataTable();

            table.Columns.Add("PREFERENCE", typeof(int));
            table.Columns.Add("INST_CODE", typeof(string));
            table.Columns.Add("COURSE_CODE", typeof(string));

            int preference = 1;

            foreach (var option in options)
            {
                table.Rows.Add(preference++, option.CollegeCode, option.CourseCode);
            }

            var parameters = new DynamicParameters();

            parameters.Add("@EAPCET_HALL_TIC_NO", hallTicket);

            parameters.Add("@OPTIONS", table.AsTableValuedParameter("PVNR_VET_WEB_OPTIONS_TYPE"));

            parameters.Add("@TOTAL_COLLEGES", options.Count);

            parameters.Add("@IP_ADDRESS", ipAddress);

            var result = await connection.QueryFirstAsync<SaveFreezeResult>(
                "PVNR_VET_SAVE_WEB_OPTIONS",
                parameters,
                commandType: CommandType.StoredProcedure);


            return result.FLAG;
        }



        public async Task<string> FreezeOptions(
    string hallTicket,
    List<SaveWebOptionModel> options,
    string ipAddress)
        {
            using var connection = _dbConnection.CreateConnection();

            DataTable table = new DataTable();

            table.Columns.Add("PREFERENCE", typeof(int));
            table.Columns.Add("INST_CODE", typeof(string));
            table.Columns.Add("COURSE_CODE", typeof(string));

            int preference = 1;

            foreach (var option in options)
            {
                table.Rows.Add(preference++, option.CollegeCode,option.CourseCode);
            }

            var parameters = new DynamicParameters();

            parameters.Add("@EAPCET_HALL_TIC_NO", hallTicket);

            parameters.Add("@OPTIONS", table.AsTableValuedParameter("PVNR_VET_WEB_OPTIONS_TYPE"));

            parameters.Add("@TOTAL_COLLEGES", options.Count);

            parameters.Add("@IP_ADDRESS", ipAddress);

            var result = await connection.QueryFirstAsync<SaveFreezeResult>(
                "PVNR_VET_FREEZE_WEB_OPTIONS",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result.FLAG!;
        }

        public async Task<WebOptionsViewModel> GetPrintWebOptions(string hallTicket, string dob)
        {
            using var connection = _dbConnection.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EAPCET_HALL_TIC_NO", hallTicket);
            parameters.Add("@DOB", dob);

            using var multi = await connection.QueryMultipleAsync(
                "PVNR_VET_GET_PRINT_WEBOPTIONS",
                parameters,
                commandType: CommandType.StoredProcedure);

            var model = new WebOptionsViewModel();

            model.FLAG = (await multi.ReadFirstAsync<FlagModel>()).FLAG;

            model.CandidateDetails =
                await multi.ReadFirstOrDefaultAsync<CandidateDetails>();

            model.AvailableColleges =
                (await multi.ReadAsync<AvailableCollegeModel>()).ToList();

            model.SelectedColleges =
                (await multi.ReadAsync<SelectedCollegeModel>()).ToList();

            return model;
        }


    }


}
