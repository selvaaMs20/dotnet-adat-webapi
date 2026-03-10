using ADAT.Application.ADONET.Interface;
using ADAT.Application.Helper;
using ADAT.Domain.DBModels;
using ADATAuditProcessApp.Helper.Interface;
using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Helpers;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SampleProjectAPI.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ADAT.Application.ADONET
{
    public class BLDal : IBLDal
    {
        private readonly ADATDBContext _adatDBContext;
        public BLDal(ADATDBContext adatDBContext)// IConfiguration configuration)
        {
            this._adatDBContext = adatDBContext;
        }

        public DataTable GetDataTableStoreProcedure(string spname, SqlParameter[] sqlParameters)
        {
            DataTable dataTable = new DataTable();
            try
            {
               
                // Use the database connection
                using (var connection = new SqlConnection(_adatDBContext.Database.GetConnectionString()))
                {
                    if (connection.State != ConnectionState.Open)
                    {
                        connection.Open();
                    }
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = spname; // Stored Procedure name
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddRange(sqlParameters); //add sql parameters

                        using (var reader = command.ExecuteReader())
                        {
                            // Load the first result set into a DataTable
                            dataTable.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex) {
                throw ex;
            }
            return dataTable;
        }
    }
}
