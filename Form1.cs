using CristalApp;
using CrystalDecisions.CrystalReports.Engine;
using ExamenTopicos.Cristal;
using Npgsql; // Asegúrate de tener esta línea para la conexión
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExamenTopicos
{
    public partial class Form1 : Form
    {
        Conexion datos = new Conexion();

        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            mostrarAlumnos();
        }

        private void mostrarAlumnos()
        {
           
            DataSet ds = datos.getAllData(
                "SELECT " +
                "\"ID\" AS \"id\", " +
                "\"control\" AS \"control\", " +
                "\"nombre\" AS \"nombre\", " +
                "\"paterno\" AS \"paterno\", " +
                "\"materno\" AS \"apellido Materno\", " +
                "\"carrera\" AS \"carrera\" " +
                "FROM alumnos ORDER BY \"ID\""); 

            if (ds != null)
            {
                dgvAlumnos.DataSource = ds.Tables[0];
            }
            else
            {
                MessageBox.Show("Error al cargar los datos de alumnos.", "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string r = dgvAlumnos[0, dgvAlumnos.CurrentCell.RowIndex].Value.ToString();
            AlumnosCRUD frm = new AlumnosCRUD(Convert.ToInt32(r));
            frm.ShowDialog();
            mostrarAlumnos();
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvAlumnos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un alumno para eliminar.", "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idParaBorrar = Convert.ToInt32(dgvAlumnos.CurrentRow.Cells["ID"].Value);

            var confirmacion = MessageBox.Show("eliminar el alumno?", "Sistema",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    int filasAfectadas = 0;

                    using (var connection = new Npgsql.NpgsqlConnection(
                        "Host=localhost;Username=admin;Password=carlos2313;Database=Tec"))
                    {
                        connection.Open();

                       string query = "DELETE FROM alumnos WHERE \"ID\"=@id";

                        using (var cmd = new Npgsql.NpgsqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@id", idParaBorrar);
                            filasAfectadas = cmd.ExecuteNonQuery();
                        }
                    }

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Alumno eliminado correctamente.", "Sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        mostrarAlumnos();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar al alumno (No se encontró la fila).", "Sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar alumno: " + ex.Message, "Sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            
            AlumnosCRUD frm = new AlumnosCRUD();
            frm.ShowDialog(); 

            
            mostrarAlumnos();
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            Conexion data = new Conexion();
            bool conexion = data.TestConnection();

            if (conexion)
                MessageBox.Show("Conectado");
            else
                MessageBox.Show("No Conectado");
        }

       

        private void agregarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cmsAlumnosA_Opening(object sender, CancelEventArgs e)
        {
           
        }

        private void dgvAlumnos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }




        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
           
            DataTable dt = dgvAlumnos.DataSource as DataTable;

            if (dt != null)
            {
               
                string textoBusqueda = txtBuscar.Text.Trim();
                string filtroEscapado = textoBusqueda.Replace("'", "''");

                if (!string.IsNullOrEmpty(filtroEscapado))
                {
                   
                    string[] columnasTexto = new string[] {
                "control",
                "nombre",
                "paterno",
                "apellido Materno",
                "carrera"
            };

                    
                    var condiciones = columnasTexto.Select(col =>
                        $"[{col}] LIKE '%{filtroEscapado}%'"
                    );

                   
                    string filtroCompleto = string.Join(" OR ", condiciones);

                   
                    try
                    {
                        dt.DefaultView.RowFilter = filtroCompleto;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al aplicar el filtro: " + ex.Message, "Error de Búsqueda");
                    }
                }
                else
                {
                    dt.DefaultView.RowFilter = string.Empty;
                }
            }
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            
            DataTable dtAlumnosOrigen = dgvAlumnos.DataSource as DataTable;

            if (dtAlumnosOrigen == null)
            {
                MessageBox.Show("No hay datos de alumnos cargados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            DataView dvFiltrado = dtAlumnosOrigen.DefaultView;

            if (dvFiltrado.Count == 0)
            {
                MessageBox.Show("No hay alumnos visibles para generar el reporte.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dtAlumnosFiltrados = dvFiltrado.ToTable();

            DataSet dataSetReporte = new DataSet();
            dtAlumnosFiltrados.TableName = "alumnos";
            dataSetReporte.Tables.Add(dtAlumnosFiltrados);

            ReportDocument reporte = new ReportDocument();

            try
            {
                string nombreReporte = "12.rpt";
                string rutaReporte = @"C:\Users\DELL\Desktop\Instituto Tecnologico De La Laguna\5to Semestre\Topicos\ExamenTopicos\Cristal\12.rpt";
                reporte.Load(rutaReporte);

                
                reporte.SetDataSource(dataSetReporte.Tables["alumnos"]);

                FormReposrtes frmReportes = new FormReposrtes();

                CrystalDecisions.Windows.Forms.CrystalReportViewer visor =
                    frmReportes.Controls.Find("crystalReportViewer1", true).FirstOrDefault() as CrystalDecisions.Windows.Forms.CrystalReportViewer;

                if (visor != null)
                {
                   
                    visor.ReportSource = reporte;
                    visor.RefreshReport();

                    frmReportes.ShowDialog();
                }
                else
                {
                    MessageBox.Show("No se encontró el control CrystalReportViewer en FormReposrtes.", "Error Interno", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el reporte: {ex.Message}", "Error de Reporte", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
