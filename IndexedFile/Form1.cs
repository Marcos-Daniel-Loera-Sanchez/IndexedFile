using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace IndexedFile
{
    public partial class Form1 : Form
    {
        List<string[]> registros = new();
        Dictionary<string, int> indice = new();


        string archivoActual = "";
        int filaActual = -1;
        public Form1()
        {
            InitializeComponent();
            ConfigurarGrids();
        }
        private void ConfigurarGrids()
        {
            dataGridView1.VirtualMode = true;
            dataGridView1.CellValueNeeded += dataGridView1_CellValueNeeded;
            

            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.ReadOnly = false;
            dataGridView2.CellEndEdit += dataGridView2_CellEndEdit;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new();
            ofd.Filter = "CSV (*.csv)|*.csv";

            if (ofd.ShowDialog() == DialogResult.OK)
                CargarCSV(ofd.FileName);
        }
        private void CargarCSV(string ruta)
        {
            registros.Clear();
            indice.Clear();

            archivoActual = ruta;

            var lineas = File.ReadAllLines(ruta);
            string[] encabezados = lineas[0].Split(',');

            for (int i = 1; i < lineas.Length; i++)
            {
                string[] campos = lineas[i].Split(',');
                registros.Add(campos);

                
                indice[campos[0]] = i - 1;
            }

            dataGridView1.Columns.Clear();
            dataGridView1.ColumnCount = encabezados.Length;

            for (int i = 0; i < encabezados.Length; i++)
                dataGridView1.Columns[i].HeaderText = encabezados[i];

            dataGridView1.RowCount = registros.Count;
            dataGridView1.Refresh();
        }

        private void dataGridView1_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < registros.Count)
                e.Value = registros[e.RowIndex][e.ColumnIndex];
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
          
        }
        private void MostrarRegistro()
        {
            if (filaActual < 0 || filaActual >= registros.Count)
                return;

            dataGridView2.Rows.Clear();
            dataGridView2.Columns.Clear();

            int columnas = registros[filaActual].Length;

            dataGridView2.ColumnCount = columnas;
            dataGridView2.RowCount = 1;

            for (int i = 0; i < columnas; i++)
            {
                dataGridView2.Columns[i].HeaderText =
                    dataGridView1.Columns[i].HeaderText;

                dataGridView2.Rows[0].Cells[i].Value =
                    registros[filaActual][i];
            }

            dataGridView2.ClearSelection();
        }

        private void dataGridView2_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            registros[filaActual][e.ColumnIndex] =
              dataGridView2[e.ColumnIndex, 0].Value?.ToString();

            dataGridView1.Refresh();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Ingrese un ID");
                return;
            }

            string clave = txtSearch.Text.Trim();

            if (!indice.ContainsKey(clave))
            {
                MessageBox.Show("Registro no encontrado");
                return;
            }

            filaActual = indice[clave];

            
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell =
                dataGridView1.Rows[filaActual].Cells[0];

            dataGridView1.FirstDisplayedScrollingRowIndex = filaActual;

            
            MostrarRegistro();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int columnas = dataGridView1.ColumnCount;
            string[] nuevo = new string[columnas];

            nuevo[0] = Guid.NewGuid().ToString().Substring(0, 8);

            registros.Add(nuevo);
            indice[nuevo[0]] = registros.Count - 1;

            dataGridView1.RowCount = registros.Count;
            dataGridView1.Refresh();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (filaActual < 0) return;

            indice.Remove(registros[filaActual][0]);
            registros.RemoveAt(filaActual);

            
            indice.Clear();
            for (int i = 0; i < registros.Count; i++)
                indice[registros[i][0]] = i;

            dataGridView1.RowCount = registros.Count;
            dataGridView1.Refresh();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (archivoActual == "") return;

            using StreamWriter sw = new(archivoActual);

            
            sw.WriteLine(string.Join(",", dataGridView1.Columns
                .Cast<DataGridViewColumn>()
                .Select(c => c.HeaderText)));

            foreach (var r in registros)
                sw.WriteLine(string.Join(",", r));

            MessageBox.Show("Archivo guardado");
        }
    }
}
