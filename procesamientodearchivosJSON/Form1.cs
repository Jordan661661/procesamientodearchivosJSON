using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace procesamientodearchivosJSON
{
    public partial class Form1 : Form
    {
        private List<Registro> registros = new List<Registro>();

        public Form1()
        {
            InitializeComponent();
            CargarRegistrosEnGrid();
        }

        private void CargarRegistrosEnGrid()
        {
            registros = JsonFileManager.ReadAll();
            dgvRegistros.DataSource = null;
            dgvRegistros.DataSource = registros.Select(r => new { r.Id, r.Nombre, r.Edad, r.Correo }).ToList();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtId.Text = "";
            txtNombre.Text = "";
            txtEdad.Text = "";
            txtCorreo.Text = "";
        }

        private bool IntentarParsearId(out int id)
        {
            if (!int.TryParse(txtId.Text.Trim(), out id))
            {
                MessageBox.Show("Id inválido. Use un número entero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool IntentarParsearEdad(out int edad)
        {
            if (!int.TryParse(txtEdad.Text.Trim(), out edad))
            {
                MessageBox.Show("Edad inválida. Use un número entero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (!IntentarParsearId(out int id)) return;
            if (!IntentarParsearEdad(out int edad)) return;

            if (registros.Any(r => r.Id == id))
            {
                MessageBox.Show("Ya existe un registro con ese Id. No se puede agregar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nuevo = new Registro
            {
                Id = id,
                Nombre = txtNombre.Text.Trim(),
                Edad = edad,
                Correo = txtCorreo.Text.Trim()
            };

            registros.Add(nuevo);
            if (JsonFileManager.SaveAll(registros))
            {
                CargarRegistrosEnGrid();
                MessageBox.Show("Registro guardado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (!IntentarParsearId(out int id)) return;
            if (!IntentarParsearEdad(out int edad)) return;

            var existente = registros.FirstOrDefault(r => r.Id == id);
            if (existente == null)
            {
                MessageBox.Show("No existe un registro con ese Id.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Si se intenta cambiar el Id (no permitido aquí porque buscamos por Id), se debería validar.
            existente.Nombre = txtNombre.Text.Trim();
            existente.Edad = edad;
            existente.Correo = txtCorreo.Text.Trim();

            if (JsonFileManager.SaveAll(registros))
            {
                CargarRegistrosEnGrid();
                MessageBox.Show("Registro actualizado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!IntentarParsearId(out int id)) return;

            var existente = registros.FirstOrDefault(r => r.Id == id);
            if (existente == null)
            {
                MessageBox.Show("No existe un registro con ese Id.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var resp = MessageBox.Show($"¿Eliminar registro Id {id}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp != DialogResult.Yes) return;

            registros.Remove(existente);
            if (JsonFileManager.SaveAll(registros))
            {
                CargarRegistrosEnGrid();
                MessageBox.Show("Registro eliminado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!IntentarParsearId(out int id)) return;

            var existente = registros.FirstOrDefault(r => r.Id == id);
            if (existente == null)
            {
                MessageBox.Show("No se encontró el registro.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            txtNombre.Text = existente.Nombre;
            txtEdad.Text = existente.Edad.ToString();
            txtCorreo.Text = existente.Correo;

            // Seleccionar la fila en el DataGridView
            foreach (DataGridViewRow row in dgvRegistros.Rows)
            {
                if (row.Cells["Id"].Value is int cellId && cellId == id)
                {
                    row.Selected = true;
                    dgvRegistros.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            CargarRegistrosEnGrid();
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
                ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                ofd.Title = "Abrir archivo JSON";
                if (ofd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var json = File.ReadAllText(ofd.FileName);
                    if (string.IsNullOrWhiteSpace(json))
                    {
                        MessageBox.Show("El archivo está vacío.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var list = JsonSerializer.Deserialize<List<Registro>>(json, options);
                    if (list == null)
                    {
                        MessageBox.Show("No se encontraron registros en el archivo.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    var distinct = list.GroupBy(r => r.Id).Select(g => g.First()).ToList();
                    if (distinct.Count != list.Count)
                    {
                        MessageBox.Show("Se encontraron registros con Id duplicados en el archivo. Se cargaron solo las primeras ocurrencias.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    // Establecer el archivo actual para que futuras operaciones de guardado escriban en él
                    JsonFileManager.SetFilePath(ofd.FileName);

                    registros = distinct;
                    dgvRegistros.DataSource = null;
                    dgvRegistros.DataSource = registros.Select(r => new { r.Id, r.Nombre, r.Edad, r.Correo }).ToList();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al abrir el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvRegistros_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRegistros.SelectedRows.Count == 0) return;
            var row = dgvRegistros.SelectedRows[0];
            if (row.Cells["Id"].Value is int id)
            {
                var r = registros.FirstOrDefault(x => x.Id == id);
                if (r != null)
                {
                    txtId.Text = r.Id.ToString();
                    txtNombre.Text = r.Nombre;
                    txtEdad.Text = r.Edad.ToString();
                    txtCorreo.Text = r.Correo;
                }
            }
        }
    }
}
