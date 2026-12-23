using System.Data;
using System.Data.Common;
using Npgsql;

namespace BidService.Data;

public class BidDbContext
{
    public BidDbContext(IConfiguration config)
    {
        var conectionString = config.GetConnectionString("BidDbConnection");
        DbConnection = new NpgsqlConnection(conectionString);
    }
    
    public IDbConnection DbConnection { get; }
}