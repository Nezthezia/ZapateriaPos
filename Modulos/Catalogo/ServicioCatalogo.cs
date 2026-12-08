using System;
using System.Collections.Generic;
using System.Text;
using Datos.Sqlite;
using Entidades;

namespace Modulos.Catalogo
{
    public class ServicioCatalogo
    {
        private readonly RepositorioZapatoSqlite _repositorioZapatoSqlite;

        public ServicioCatalogo(RepositorioZapatoSqlite repositorioZapatoSqlite)
        {
            _repositorioZapatoSqlite = repositorioZapatoSqlite;
        }

        public List<Zapato> ObtenerZapatos()
        {
            return _repositorioZapatoSqlite.ObtenerZapatos();
        }

        public List<Zapato> ObtenerZapatosPorMarca(string marca)
        {
            _ = marca.Trim();
            _ = marca.ToLower();
            return _repositorioZapatoSqlite.ObtenerZapatosPorMarca(marca);
        }

        public List<Zapato> ObtenerZapatosPorCodigoMarca(string codigoMarca)
        {
            if (string.IsNullOrEmpty(codigoMarca))
            {
                throw new ArgumentException("El código de marca no puede estar vacío.");
            }
            _ = codigoMarca.Trim();
            for (int i = 0; i < codigoMarca.Length; i++)
            {
                if (!char.IsDigit(codigoMarca[i]))
                {
                    throw new ArgumentException("El código de marca debe contener solo dígitos.");
                }
            }
            return _repositorioZapatoSqlite.ObtenerZapatosPorCodigoMarca(codigoMarca);
        }

        public Zapato? ObtenerZapatosPorCodigoBarras(string codigoBarras)
        {
            if (string.IsNullOrEmpty(codigoBarras))
            {
                throw new ArgumentException("El código de barras no puede estar vacío.");
            }
            _ = codigoBarras.Trim();

            if (codigoBarras.Length != 12 && codigoBarras.Length != 13)
            {
                throw new ArgumentException("El código de barras debe tener 12 o 13 dígitos.");
            }

            for (int i = 0; i < codigoBarras.Length; i++)
            {
                if (!char.IsDigit(codigoBarras[i]))
                {
                    throw new ArgumentException("El código de barras debe contener solo dígitos.");
                }
            }
            return _repositorioZapatoSqlite.ObtenerZapatoPorCodigoBarras(codigoBarras);
        }
        
        public void RegistrarZapato(Zapato zapato)
        {
            ValidarZapato(zapato);

            _repositorioZapatoSqlite.InsertarZapato(zapato);
        }

        public void ActualizarZapato(Zapato zapato)
        {
            ValidarZapato(zapato);
            if (zapato.Id <= 0)
            {
                throw new ArgumentException("El ID del zapato debe ser mayor a cero.");
            }
            _repositorioZapatoSqlite.ActualizarZapato(zapato);
        }

        public List<Zapato> BuscarZapatosPorTalla(string talla, SistemaTalla sistema = SistemaTalla.MX)
        {
            if(string.IsNullOrEmpty(talla))
            {
                throw new ArgumentException("La talla no puede estar vacía.");
            }
            _ = talla.Trim();
            for (int i = 0; i < talla.Length; i++)
            {
                if (!char.IsDigit(talla[i]) && talla[i] != '.')
                {
                    throw new ArgumentException("La talla debe contener solo dígitos o un punto decimal.");
                }
            }
            return _repositorioZapatoSqlite.BuscarZapatosPorTalla(talla, sistema);
        }

        public List<Zapato> ObtenerZapatosPendientesSync()
        {
            return _repositorioZapatoSqlite.ObtenerZapatosPendientesSync();
        }

        private void ValidarZapato(Zapato zapato)
        {
            if (zapato == null)
            {
                throw new ArgumentNullException(nameof(zapato), "El zapato no puede ser nulo.");
            }
            
            ValidarCodigoBarras(zapato.CodigoBarras);
            
            ValidarCodigoMarca(zapato.CodigoMarca);

            if (string.IsNullOrEmpty(zapato.Marca))
            {
                throw new ArgumentException("La marca no puede estar vacía.");
            }
            if (string.IsNullOrEmpty(zapato.Color))
            {
                throw new ArgumentException("El color no puede estar vacío.");
            }

            ValidarTallas(zapato.TallaMx, zapato.TallaEu, zapato.TallaUe);

            if (zapato.PrecioCompra <= 0)
            {
                throw new ArgumentException("El precio de compra debe ser mayor a cero.");
            }
            if (zapato.PrecioVenta <= 0)
            {
                throw new ArgumentException("El precio de venta debe ser mayor a cero.");
            }
            if (zapato.Stock < 0)
            {
                throw new ArgumentException("El stock no puede ser negativo.");
            }
        }

        private void ValidarCodigoBarras(string codigoBarras)
        {
            if (string.IsNullOrEmpty(codigoBarras))
            {
                throw new ArgumentException("El código de barras no puede estar vacío.");
            }
            _ = codigoBarras.Trim();
            if (codigoBarras.Length != 12 && codigoBarras.Length != 13)
            {
                throw new ArgumentException("El código de barras debe tener 12 o 13 dígitos.");
            }
            for (int i = 0; i < codigoBarras.Length; i++)
            {
                if (!char.IsDigit(codigoBarras[i]))
                {
                    throw new ArgumentException("El código de barras debe contener solo dígitos.");
                }
            }
        }

        private void ValidarCodigoMarca(string codigoMarca)
        {
            if (string.IsNullOrEmpty(codigoMarca))
            {
                throw new ArgumentException("El código de marca no puede estar vacío.");
            }
            _ = codigoMarca.Trim();
            for (int i = 0; i < codigoMarca.Length; i++)
            {
                if (!char.IsDigit(codigoMarca[i]))
                {
                    throw new ArgumentException("El código de marca debe contener solo dígitos.");
                }
            }
        }

        private void ValidarTallas(string tallaMx, string tallaEu, string tallaUe)
        {
            if (string.IsNullOrEmpty(tallaMx))
            {
                throw new ArgumentException("La talla MX no puede estar vacía.");
            }
            if (string.IsNullOrEmpty(tallaEu))
            {
                throw new ArgumentException("La talla EU no puede estar vacía.");
            }
            if (string.IsNullOrEmpty(tallaUe))
            {
                throw new ArgumentException("La talla UE no puede estar vacía.");
            }

            for(int i = 0; i < tallaMx.Length; i++)
            {
                if (!char.IsDigit(tallaMx[i]) && tallaMx[i] != '.')
                {
                    throw new ArgumentException("La talla MX debe contener solo dígitos o un punto decimal.");
                }
            }

            for(int i = 0; i < tallaEu.Length; i++)
            {
                if (!char.IsDigit(tallaEu[i]) && tallaEu[i] != '.')
                {
                    throw new ArgumentException("La talla EU debe contener solo dígitos o un punto decimal.");
                }
            }

            for(int i = 0; i < tallaUe.Length; i++)
            {
                if (!char.IsDigit(tallaUe[i]) && tallaUe[i] != '.')
                {
                    throw new ArgumentException("La talla UE debe contener solo dígitos o un punto decimal.");
                }
            }
        }

    }
}
