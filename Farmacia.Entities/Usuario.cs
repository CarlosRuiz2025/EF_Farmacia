namespace Farmacia.Entities
{
    public class Usuario
    {
        public int ID {  get; set; }
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Username {  get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;

        public string NombreCompleto
        {
            get
            {
                return $"{Apellidos}, {Nombres}";
            }
        }
    }
}
