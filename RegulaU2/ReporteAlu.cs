using CrystalAdd;
using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegulaU2
{
    public partial class ReporteAlu : Form
    {
        public ReporteAlu()
        {
            InitializeComponent();
        }

        private void ReporteAlu_Load(object sender, EventArgs e)
        {
            GenerarReporte reporte = new GenerarReporte();
            ReportDocument imprime;
            imprime = reporte.CrearReporte();
            crystalReportViewer1.ReportSource = imprime;
            crystalReportViewer1.RefreshReport();
        }
    }
}
