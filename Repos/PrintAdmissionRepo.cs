using Dapper;
using Microsoft.Data.SqlClient;
using PVNR_VETERINARY.ConnectionClass;
using PVNR_VETERINARY.Models;
using System.Data;

namespace PVNR_VETERINARY.Repos
{
    public class PrintAdmissionRepo : IPrintAdmissionRepo
    {
        //private readonly IConfiguration _configuration;
        public readonly IDbConnectionFactory _connection;

        //public PrintAdmissionRepo(IConfiguration configuration)
        //{
        //    _configuration = configuration;
        //}
        public PrintAdmissionRepo(IDbConnectionFactory connection)
        {
            _connection = connection;

        }

        public async Task<PrintAdmissionModel> GetPrintAdmissionDetails(
            string EAPCET_HALL_TIC_NO,
            string DOB)
        {
            //using (IDbConnection db = new SqlConnection(
            //    _configuration.GetConnectionString("TestConnection")))
            using (var db = _connection.CreateConnection())
            {
                var parameters = new DynamicParameters();

                parameters.Add("@EAPCET_HALL_TIC_NO", EAPCET_HALL_TIC_NO);
                parameters.Add("@DOB", DOB);

                var result = await db.QueryFirstOrDefaultAsync<PrintAdmissionModel>(
                    "PVNR_VET_CAND_DETAILS_PRINT_NEW",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result;
            }
        }
    }
}