using System;

namespace procesamientodearchivosJSON
{
    public class Registro
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Edad { get; set; }
        public string Correo { get; set; } = string.Empty;
    }
}
