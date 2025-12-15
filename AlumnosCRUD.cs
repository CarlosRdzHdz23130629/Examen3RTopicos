using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace ExamenTopicos
{
    public partial class AlumnosCRUD : Form
    {
       
        int id = -1;

       
        public AlumnosCRUD()
        {
            InitializeComponent();
        }

 
        public AlumnosCRUD(int id)
        {
            InitializeComponent();

            try
            {
                DataSet ds = new DataSet();

                string query = "SELECT * FROM alumnos WHERE \"ID\"=@ID";

                using (var connection = new NpgsqlConnection("Host=localhost;Username=admin;Password=carlos2313;Database=Tec"))
                {
                    connection.Open();
                    using (var cmd = new NpgsqlCommand(query, connection))
                    {
                        
                        cmd.Parameters.AddWithValue("@ID", id);
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            adapter.Fill(ds);
                        }
                    }
                }

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    this.id = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"]);

                    txtControl.Text = ds.Tables[0].Rows[0]["control"].ToString();
                    txtNombre.Text = ds.Tables[0].Rows[0]["nombre"].ToString();
                    txtPaterno.Text = ds.Tables[0].Rows[0]["paterno"].ToString(); 
                    txtMaterno.Text = ds.Tables[0].Rows[0]["materno"].ToString();
                    cmdCarrera.Text = ds.Tables[0].Rows[0]["carrera"].ToString();
                }
                else
                {
                    MessageBox.Show("No se encontró el alumno.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                }

                btnAgregar.Text = "Actualizar"; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el alumno: " + ex.Message, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void AlumnosCRUD_Load(object sender, EventArgs e)
        {
            
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            
            try
            {
                using (var connection = new Npgsql.NpgsqlConnection(
                    "Host=localhost;Username=admin;Password=carlos2313;Database=Tec"))
                {
                    connection.Open();

                    if (id == -1) 
                    {
                       
                        string query = "INSERT INTO alumnos " +
                                       "(\"control\", \"nombre\", \"paterno\", \"materno\",\"carrera\") " + // Estandarizado
                                       "VALUES (@control, @Nombre, @Paterno, @Materno, @carrera)";

                        using (var cmd = new NpgsqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@control", txtControl.Text);
                            cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
                            cmd.Parameters.AddWithValue("@paterno", txtPaterno.Text);
                            cmd.Parameters.AddWithValue("@materno", txtMaterno.Text);
                            cmd.Parameters.AddWithValue("@carrera", cmdCarrera.Text);

                            int filas = cmd.ExecuteNonQuery();

                            if (filas > 0)
                                MessageBox.Show("Alumno agregado", "Sistema",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            else
                                MessageBox.Show("No se pudo agregar", "Sistema",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else 
                    {
                       
                        string query = "UPDATE alumnos SET " +
                                       "\"control\"=@control, " +
                                       "\"nombre\"=@nombre, " +
                                       "\"paterno\"=@paterno, " + 
                                       "\"materno\"=@materno, " +
                                       "\"carrera\"=@carrera " +
                                       "WHERE \"ID\"=@id"; 

                        using (var cmd = new NpgsqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@control", txtControl.Text);
                            cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
                            cmd.Parameters.AddWithValue("@paterno", txtPaterno.Text);
                            cmd.Parameters.AddWithValue("@materno", txtMaterno.Text);
                            cmd.Parameters.AddWithValue("@carrera", cmdCarrera.Text);
                            cmd.Parameters.AddWithValue("@id", this.id); 

                            int filas = cmd.ExecuteNonQuery();

                            if (filas > 0)
                                MessageBox.Show("Alumno actualizado", "Sistema",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            else
                                MessageBox.Show("No se pudo actualizar", "Sistema",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                } 

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar en la base de datos: " + ex.Message, "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}