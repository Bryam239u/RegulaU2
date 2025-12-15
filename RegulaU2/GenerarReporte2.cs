using CrystalAdd;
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
    internal class GenerarReporte2
    {
        string connectionString = "Host=localhost;Port=5432;Database=Supermercado;Username=admin;Password=joseluis";
        public ReportDocument CrearReporte1()
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    string Query = "Select id,nombre,apellido from clientes";

                    NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(Query, connection);

                    DataSet ds = new DataSetReporte();
                    dataAdapter.Fill(ds, "Clientes");

                    ReportDocument reporte = new ReportDocument();

                    reporte.Load(@"C:\Users\Jose Luis\source\repos\CristalApp\CristalApp\PrimerInforme.rpt");
                    reporte.SetDataSource(ds.Tables["Clientes"]);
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
