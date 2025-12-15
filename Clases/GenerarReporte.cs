using CrystalDecisions.CrystalReports.Engine;
using Npgsql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CristalApp.Clases
{
    public class GenerarReporte
    {
        string connectionString = "Host=localhost;Port=5432;Database=Programacion;Username=admin;Password=carlos2313";
        public ReportDocument CrearReporte()
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    string Query = "Select id,control,nombre,apellido,carrera from alumnos";

                    NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(Query, connection);

                    DataSetApp ds= new DataSetApp();
                    dataAdapter.Fill(ds, "alumnos");

                    ReportDocument reporte = new ReportDocument();

                    reporte.Load(@"C:\Users\DELL\Desktop\Instituto Tecnologico De La Laguna\5to Semestre\Topicos\ExamenTopicos\Cristal\PrimerInforme.rpt");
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