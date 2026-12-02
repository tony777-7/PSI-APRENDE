using System;
using System.Collections.Generic;
using System.Text;

namespace PSI_APRENDE
{
    public class Administrador : Usuario
    {
        public Administrador()
        {
            Rol = "Administrador";
        }

        public bool PuedeAdministrarUsuarios()
        {
            return Activo;
        }
    }
}
