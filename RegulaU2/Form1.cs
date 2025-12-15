using Supermercado.Clases;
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
    public partial class Form1 : Form
    {
        int id = -1;
        Data datos = new Data();
        public Form1()
        {
            InitializeComponent();
        }

        private void limpiar()
        {
            txtNumControl.Text = "";
            txtNombre.Text = "";
            txtApPat.Text = "";
            txtApMat.Text = ""; 
            cbCarreras.Text = "";
            id = -1;
        }

        private void mostrarDatos()
        {
            DataSet ds = datos.getAllData("SELECT * FROM alumnos order by id");
            if (ds != null)
            {
                dgvAlumnos.DataSource = ds.Tables[0];
            }
            else
            {
                MessageBox.Show("No se pudieron obtener los datos de la base de datos.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cargarDatos(int cId)
        {
            DataSet ds = datos.getAllData("SELECT * FROM alumnos WHERE id = " + cId);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                txtNumControl.Text = ds.Tables[0].Rows[0]["num_control"].ToString();
                txtNombre.Text = ds.Tables[0].Rows[0]["nombre"].ToString();
                txtApPat.Text = ds.Tables[0].Rows[0]["pat"].ToString();
                txtApMat.Text = ds.Tables[0].Rows[0]["mat"].ToString();
                cbCarreras.Text = ds.Tables[0].Rows[0]["carrera"].ToString();

                id = cId;
                btnAg.Text = "Actualizar";
            }
            else
            {
                MessageBox.Show("No se pudo cargar el cliente.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAg_Click(object sender, EventArgs e)
        {
            bool resultado;
            Data datos = new Data();

            if (id == -1)
            {
                string queryUpdate = "INSERT INTO alumnos (num_control, nombre, pat, mat, carrera) VALUES ('" +
                    txtNumControl.Text + "', '" +
                    txtNombre.Text + "', '" +
                    txtApPat.Text + "', '" +
                    txtApMat.Text + "', '" +
                    cbCarreras.Text + "')";
                    
                resultado = datos.ExecuteQuery(queryUpdate);
                if (resultado)
                {
                    MessageBox.Show("Registro agregado con éxito", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    limpiar();
                    mostrarDatos();
                }
                else
                {
                    MessageBox.Show("Error al agregar los datos", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }
            else
            {
                string queryup = "UPDATE alumnos SET " +
                    "num_control = '" + txtNumControl.Text + "', " +
                    "nombre = '" + txtNombre.Text + "', " +
                    "pat = '" + txtApPat.Text + "', " +
                    "mat = '" + txtApMat.Text + "', " +
                    "carrera = '" + cbCarreras.Text + "' " +
                    "WHERE id = " + id;

                resultado = datos.ExecuteQuery(queryup);

                if (resultado)
                {
                    MessageBox.Show("Actualizado con éxito", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    limpiar();
                    mostrarDatos();
                }
                else
                {
                    MessageBox.Show("Error al actualizar el registro", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            mostrarDatos();
        }

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(dgvAlumnos[0, dgvAlumnos.CurrentCell.RowIndex].Value);
            cargarDatos(Id);
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string r = dgvAlumnos[0, dgvAlumnos.CurrentCell.RowIndex].Value.ToString();
            if (MessageBox.Show("Está seguro de eliminar el registro seleccionado?", "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                bool resultado = datos.ExecuteQuery("DELETE FROM alumnos WHERE id = " + r);
                if (resultado)
                {
                    MessageBox.Show("Se elimino el registro con éxito", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    mostrarDatos();
                }
                else
                {
                    MessageBox.Show("Error al eliminar el registro", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            ReporteAlu reporte = new ReporteAlu();
            reporte.Show();

        }
    }
}
