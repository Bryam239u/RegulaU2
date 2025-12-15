using CrystalDecisions.CrystalReports.Engine;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegulaU2
{
    public class GenerarReporte
    {
        private string connectionString = "Host=localhost;Port=5432;Username=admin;Password=bryam;Database=BDalumnos";

        public ReportDocument CrearReporte()
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    string Query = "Select id,num_control,nombre,pat,mat,carrera from alumnos";

                    NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(Query, connection);

                    DataSet ds = new DataSetReporte();
                    dataAdapter.Fill(ds, "alumnos");

                    ReportDocument reporte = new ReportDocument();

                    reporte.Load(@"C:\Users\jaram\source\repos\Hic sunt leones\RegulaU2\RegulaU2\Reporte.rpt");
                    reporte.SetDataSource(ds.Tables["alumnos"]);
                    return reporte;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al generar el reporte: " + ex.Message);
                }
            }
        }
    }
}
