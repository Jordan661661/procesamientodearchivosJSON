using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace procesamientodearchivosJSON
{
    public static class JsonFileManager
    {
        private static string? _filePath;
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { WriteIndented = true };

        private static string FilePath
        {
            get
            {
                if (string.IsNullOrEmpty(_filePath))
                {
                    _filePath = Path.Combine(Application.StartupPath, "registros.json");
                }
                return _filePath!;
            }
        }

        public static void SetFilePath(string path)
        {
            _filePath = path;
        }

        public static List<Registro> ReadAll()
        {
            try
            {
                EnsureFileExists();
                string json = File.ReadAllText(FilePath);
                if (string.IsNullOrWhiteSpace(json))
                    return new List<Registro>();

                var list = JsonSerializer.Deserialize<List<Registro>>(json, Options);
                var result = list ?? new List<Registro>();
                // Asegurar que se devuelvan ordenados por Id ascendente
                return result.OrderBy(r => r.Id).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<Registro>();
            }
        }

        public static bool SaveAll(List<Registro> registros)
        {
            try
            {
                EnsureFileExists();
                // Guardar siempre ordenado por Id (de menor a mayor)
                var ordered = registros.OrderBy(r => r.Id).ToList();
                string json = JsonSerializer.Serialize(ordered, Options);
                File.WriteAllText(FilePath, json);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static void EnsureFileExists()
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    var dir = Path.GetDirectoryName(FilePath);
                    if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                        Directory.CreateDirectory(dir);

                    File.WriteAllText(FilePath, "[]");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo crear el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }
    }
}
