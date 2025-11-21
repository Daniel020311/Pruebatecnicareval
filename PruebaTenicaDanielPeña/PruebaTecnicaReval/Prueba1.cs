using System.ComponentModel.DataAnnotations;

namespace UserManagementApp.Models
{
    public class User
    {
        public int Id { get; set; }

        [Requerided(ErrorMensage = "El Usuario es requerido")]
        [StringLength(50, ErrorMensage = "El usuario no puede exceder los 50 Caracteres")]
        public string Username { get; set; }

        [Requerided(ErrorMensage = "Los nombres son requeridos")]
        [StringLength(100, ErrorMensage = "Los nombres no puede exceder los 100 Caracteres")]
        public string FirstName { get; set; }
        
        [Requerided(ErrorMensage = "Los apellidos son requeridos")]
        [StringLength(100, ErrorMensage = "Los apellidos no puede exceder los 100 Caracteres")]
        public string LastName { get; set; }
        
        [Requerided(ErrorMensage = "El correo es requeridos")]
        [EmailAddress(ErrorMensage = "El correo no puede exceder los 100 Caracteres")]
        public string Email { get; set; }
        
        [Requerided(ErrorMensage = "La contraseña es requeridos")]
        [MinLength(6, ErrorMensage = "La contraseña no puede exceder los 6 Caracteres")]
        public string Password { get; set; }

        [Requerided(ErrorMensage = "Los nombres son requeridos")]
        [Phone(ErrorMensage = "Los nombres no puede exceder los 100 Caracteres")]
        public string PhoneNumber { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
    public class LoginRequest
    {
        [Requerided(ErrorMensage = "El usuario es requerido")]
        public string Username { get; set; }
    }


    }