using ExcepcionesPropias;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesDominio;
using LogicaNegocio.ValueObjects;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Usuario:IValidable
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public Direccion Direccion { get; set; }
        public string Telefono { get; set; }
        public EmailVO Email { get; set; }
        public string NombreUsuario { get; set; }
        public ContraseniaVO Contrasenia { get; set; }
        public Rol Rol { get; set; }

        public virtual string ObtenerRol()
        {
            return Rol.ToString();
        }

        public void Validar()
        {
            if (string.IsNullOrEmpty(NombreCompleto))
            {
                throw new DatosInvalidosException("Ingrese su nombre y apellido");
            }

            if (string.IsNullOrEmpty(Direccion.Calle))
            {
                throw new DatosInvalidosException("Debe ingresar una calle");
            }

            if (string.IsNullOrWhiteSpace(Direccion.NumeroPuerta))
            {
                throw new DatosInvalidosException("Debe ingresar un numero de puerta");
            }

            if(string.IsNullOrEmpty(NombreCompleto))
            {
                throw new DatosInvalidosException("Ingrese su nombre y apellido");
            }

            if (string.IsNullOrEmpty(Telefono))
            {
                throw new DatosInvalidosException("Ingrese un telefono");
            }

            if(Email == null)
            {
                throw new DatosInvalidosException("Ingrese su email");
            }

            Email.Validar();

            if (string.IsNullOrEmpty(NombreUsuario))
            {
                throw new DatosInvalidosException("Ingrese un nombre de usuario");
            }

            if (Contrasenia == null || string.IsNullOrWhiteSpace(Contrasenia.Valor))
            {
                throw new DatosInvalidosException("Debe ingresar una contraseña");
            }

            Contrasenia.Validar();

            if (!Enum.IsDefined(typeof(Rol), Rol))
            {
                throw new DatosInvalidosException("Ingrese un rol valido");
            }
        }
    }

    

}
