using System;
using System.Collections.Generic;
using System.Text;

namespace PSI_APRENDE
{
    public class Psicologo : Usuario
    {
        public Psicologo()
        {
            Rol = "Psicólogo";
        }

        public bool PuedeGestionarPacientes()
        {
            return Activo;
        }

        public bool PuedeRegistrarSesiones()
        {
            return Activo;
        }
    }
}
