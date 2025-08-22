using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;//agregado
using System.Data.OleDb;//agregado

namespace BaseDatos
{
    public partial class Estudiantes : Form
    {
        //instancia, conexion para conectar fisicamente
        SqlConnection Conexion = new SqlConnection();
        //comando para representar las instrucciones
        SqlCommand Comando;
        //fuente de datos
        SqlDataAdapter Adaptador = null;
        //objeto de tabla
        DataTable Tabla = new DataTable();

        //variables
        string Sql = " ";//sirve para almacenar instrucciones
        //sirve para almacenar el nombre de la instancia base de datos
        string Servidor = @"DESKTOP-LT1COHS";
        //sirve para almacenar el nombre de la base de datos
        string Base_Datos = "bd2024";

        int indice = 0;
        //metodo Conectar**************************************************

        void Conectar()
        {
            try
            {
                //Para establecer la conexion con el servidor debemos usar el objetivo
                Conexion.ConnectionString = "Data Source=" + Servidor + ";" +
                    "Initial Catalog=" + Base_Datos + ";" + "Integrated security=true";

                try
                {
                    Conexion.Open();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("ClientesDBError al tratar de establecer la conexion " + ex.Message);
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error de la conexion: " + ex.Message);
            }
        }

        void CargarDatos(int indice)
        {
            if (Tabla.Rows.Count > 0)
            {
                DataRow fila = Tabla.Rows[indice];
                //asignamos los valores a las tablas
                txtIdentificacion.Text = fila["identificacion"].ToString();
                txtPri_nom.Text = fila["pri_nom"].ToString();
                txtSeg_nom.Text = fila["seg_nom"].ToString();
                txtPri_ape.Text = fila["pri_ape"].ToString();
                txtSeg_ape.Text = fila["seg_ape"].ToString();
                CboGenero.Text = fila["genero"].ToString();
                txtTelefono.Text = fila["telefono"].ToString();
                txtDireccion.Text = fila["direccion"].ToString();
            }
            else
            {
                MessageBox.Show("No hay registro para mostrar");
            }
        }

        void RefrescarDatos()
        {
            //seleccionamos todos los datos de la tabla personal
            Sql = "Select*from estudiantes";
            Adaptador = new SqlDataAdapter(Sql, Conexion);
            Tabla.Clear();
            Adaptador.Fill(Tabla);
        }

        public Estudiantes()
        {
            InitializeComponent();
        }

        private void Estudiantes_Load(object sender, EventArgs e)
        {
            Conectar();
            //cargamos el objeto tabla con todos los registros de la tabla
            Sql = "Select*from estudiantes";
            Adaptador = new SqlDataAdapter(Sql, Conexion);
            Adaptador.Fill(Tabla);
            //llamamos el metodo CargarDatos para tan pronto se lance a la caja de texto
            CargarDatos(indice);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            //Instruccion
            Sql = "insert into estudiantes(identificacion,pri_nom,seg_nom,pri_ape,seg_ape,genero,telefono,direccion)values" +
                "(@identificacion,@pri_nom,@seg_nom,@pri_ape,@seg_ape,@genero,@telefono,@direccion)";

            //pasamos al objeto comando la instruccion SQL a ejecutar y wl objeto conexion
            Comando = new SqlCommand(Sql, Conexion);
            Comando.Parameters.AddWithValue("@identificacion", txtIdentificacion.Text);
            Comando.Parameters.AddWithValue("@pri_nom", txtPri_nom.Text);
            Comando.Parameters.AddWithValue("@seg_nom", txtSeg_nom.Text);
            Comando.Parameters.AddWithValue("@pri_ape", txtPri_ape.Text);
            Comando.Parameters.AddWithValue("@seg_ape", txtSeg_ape.Text);
            Comando.Parameters.AddWithValue("@genero", CboGenero.Text);
            Comando.Parameters.AddWithValue("@telefono", txtTelefono.Text);
            Comando.Parameters.AddWithValue("@direccion", txtDireccion.Text);

            try//bloquea catch para captura de exepciones en ejecucion
            {
                Comando.ExecuteNonQuery();//ejecutamos la instruccion SQL
                MessageBox.Show("Registro insertado");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Conexion.Close();
            this.Dispose();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (Tabla.Rows.Count > 0)
            {
                int id = int.Parse(txtIdentificacion.Text);
                DataRow[] fila = Tabla.Select(String.Format("identificacion ={0}", id)); //Buscamos la fila deseada
                if (fila.Length > 0)//Si se encontro la fila
                {
                    indice = Tabla.Rows.IndexOf(fila[0]); //Obtenemos el indice la fila buscada
                                                          //Pasamos el indice como parametro al metodo CargarDatos
                    CargarDatos(indice);
                }
                else
                {
                    MessageBox.Show("El estudiantes que buscas no esta registrado");
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Sql = "update estudiantes set pri_nom=@pri_nom, seg_nom=@seg_nom,pri_ape=@pri_ape,seg_ape=@seg_ape, genero=@genero, telefono=@telefono, direccion=@direccion where identificacion=@identificacion";
            Comando = new SqlCommand(Sql, Conexion);
            Comando.Parameters.AddWithValue("@identificacion", txtIdentificacion.Text);
            Comando.Parameters.AddWithValue("@pri_nom", txtPri_nom.Text);
            Comando.Parameters.AddWithValue("@seg_nom", txtSeg_nom.Text);
            Comando.Parameters.AddWithValue("@pri_ape", txtPri_ape.Text);
            Comando.Parameters.AddWithValue("@seg_ape", txtSeg_ape.Text);
            Comando.Parameters.AddWithValue("@genero", CboGenero.Text);
            Comando.Parameters.AddWithValue("@telefono", txtTelefono.Text);
            Comando.Parameters.AddWithValue("@direccion", txtDireccion.Text);
            try //Bloque try catch para captura de excepciones en ejecución
            {
                Comando.ExecuteNonQuery();
                MessageBox.Show("Registro editado");
                RefrescarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Sql = "delete from estudiantes where identificacion=@identificacion";
            Comando = new SqlCommand(Sql, Conexion);
            Comando.Parameters.AddWithValue("@identificacion", txtIdentificacion.Text);
            try//Bloque try catch para captura de excepciones en ejecución
            {
                Comando.ExecuteNonQuery();
                MessageBox.Show("Registro eliminado");
                RefrescarDatos();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (Tabla.Rows.Count > 0 && indice > 0)
            {
                indice = indice - 1;
                CargarDatos(indice);
            }
        }

        private void btnPrimero_Click(object sender, EventArgs e)
        {
            indice = 0;
            CargarDatos(indice);
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (indice < Tabla.Rows.Count - 1)
            {
                indice = indice + 1;
                CargarDatos(indice);
            }
        }

        private void btnUltimo_Click(object sender, EventArgs e)
        {
            if (Tabla.Rows.Count > 0)
            {
                indice = Tabla.Rows.Count - 1;
                CargarDatos(indice);
            }
        }

        /*
        private void button1_Click(object sender, EventArgs e)
        {
            frmmaestros fc = new frmmaestros();
            fc.ShowDialog();
        }
        */

    }
}