using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laboratorio13TiendaInternet
{
    public partial class Form1 : Form
    {
        List<Libro> listaLibros = new List<Libro>();

        string archivo = "libros.json";

        public Form1()
        {
            InitializeComponent();
            cargarDatos();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonGuardar_Click(object sender, EventArgs e)
        {

            Libro libro = new Libro();

            libro.Codigo = txtCodigo.Text;
            libro.Nombre = txtNombre.Text;
            libro.Descripcion = txtDescripcion.Text;
            libro.PrecioCompra = Convert.ToDouble(txtPrecioCompra.Text);
            libro.PrecioVenta = Convert.ToDouble(txtPrecioVenta.Text);

            libro.Editorial = txtEditorial.Text;
            libro.Categoria = txtCategoria.Text;
            libro.Autor = txtAutor.Text;

            listaLibros.Add(libro);

            GuardarJson();

            MostrarDatos();

            Limpiar();
        }

        private void GuardarJson()
        {
            string json = JsonConvert.SerializeObject(listaLibros, Formatting.Indented);

            File.WriteAllText(archivo, json);
        }

        private void cargarDatos()
        {
            if (File.Exists(archivo))
            {
                string json = File.ReadAllText(archivo);

                listaLibros = JsonConvert.DeserializeObject<List<Libro>>(json);

                MostrarDatos();
            }
        }

        private void MostrarDatos()
        {
            dataGridViewLibros.DataSource = null;
            dataGridViewLibros.DataSource = listaLibros;
        }

        private void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecioCompra.Clear();
            txtPrecioVenta.Clear();
            txtEditorial.Clear();
            txtCategoria.Clear();
            txtAutor.Clear();
        }
    }
}
