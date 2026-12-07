using System;
using System.Collections.Generic;
using System.Text;

namespace Datos.Sqlite
{
    public class RepositorioVentaSqlite
    {
        private readonly ConexionSqlite _conexion;

        public RepositorioVentaSqlite(ConexionSqlite conexion)
        {
            _conexion = conexion;
        }


    }
}
