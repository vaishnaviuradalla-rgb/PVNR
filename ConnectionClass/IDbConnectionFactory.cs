using System.Data;
using System.Data.SqlClient;

namespace PVNR_VETERINARY.ConnectionClass
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
