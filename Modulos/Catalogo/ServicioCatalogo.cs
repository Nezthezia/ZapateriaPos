using System;
using System.Collections.Generic;
using System.Text;
using Datos.Sqlite;
using Entidades;
using SQLitePCL;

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
            if (string.IsNullOrWhiteSpace(marca))
            {
                throw new ArgumentException("La marca no puede estar vacía.");
            }

            marca = marca.Trim().ToUpperInvariant();
            return _repositorioZapatoSqlite.ObtenerZapatosPorMarca(marca);
        }

        public List<Zapato> ObtenerZapatosPorCodigoMarca(string codigoMarca)
        {
            if (string.IsNullOrWhiteSpace(codigoMarca))
            {
                throw new ArgumentException("El código de marca no puede estar vacío.");
            }

            codigoMarca = codigoMarca.Trim().ToUpperInvariant();
            ValidarFormatoCodigoMarca(codigoMarca);
            return _repositorioZapatoSqlite.ObtenerZapatosPorCodigoMarca(codigoMarca);
        }

        public Zapato? ObtenerZapatosPorCodigoBarras(string codigoBarras)
        {
            if (string.IsNullOrWhiteSpace(codigoBarras))
            {
                throw new ArgumentException("El código de barras no puede estar vacío.");
            }

            codigoBarras = codigoBarras.Trim();
            ValidarFormatoCodigoBarras(codigoBarras);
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
            if (string.IsNullOrWhiteSpace(talla))
            {
                throw new ArgumentException("La talla no puede estar vacía.");
            }

            talla = talla.Trim();
            ValidarFormatoTalla(talla, nameof(talla));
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
            
            zapato.CodigoBarras = (zapato.CodigoBarras ?? string.Empty).Trim();
            zapato.CodigoMarca = (zapato.CodigoMarca ?? string.Empty).Trim().ToUpperInvariant();
            zapato.Marca = (zapato.Marca ?? string.Empty).Trim().ToUpperInvariant();
            zapato.TallaMx = (zapato.TallaMx ?? string.Empty).Trim();
            zapato.TallaEu = (zapato.TallaEu ?? string.Empty).Trim();
            zapato.TallaUe = (zapato.TallaUe ?? string.Empty).Trim();

            ValidarCodigoBarras(zapato.CodigoBarras);
            ValidarCodigoMarca(zapato.CodigoMarca);

            if (string.IsNullOrWhiteSpace(zapato.Marca))
            {
                throw new ArgumentException("La marca no puede estar vacía.");
            }
            if (string.IsNullOrWhiteSpace(zapato.Color))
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
            if (string.IsNullOrWhiteSpace(codigoBarras))
            {
                throw new ArgumentException("El código de barras no puede estar vacío.");
            }

            ValidarFormatoCodigoBarras(codigoBarras);
        }

        private static void ValidarFormatoCodigoBarras(string codigoBarras)
        {
            if (codigoBarras.Length != 12 && codigoBarras.Length != 13)
            {
                throw new ArgumentException("El código de barras debe tener 12 o 13 dígitos.");
            }

            for (int i = 0; i < codigoBarras.Length; i++)
            {
                if (codigoBarras[i] < '0' || codigoBarras[i] > '9')
                {
                    throw new ArgumentException("El código de barras debe contener solo dígitos del 0 al 9.");
                }
            }
        }

        private static void ValidarCodigoMarca(string codigoMarca)
        {
            if (string.IsNullOrWhiteSpace(codigoMarca))
            {
                throw new ArgumentException("El código de marca no puede estar vacío.");
            }

            ValidarFormatoCodigoMarca(codigoMarca);
        }

        private static void ValidarFormatoCodigoMarca(string codigoMarca)
        {
            foreach (char caracter in codigoMarca)
            {
                bool esMayuscula = caracter >= 'A' && caracter <= 'Z';
                bool esDigito = caracter >= '0' && caracter <= '9';
                if (!esMayuscula && !esDigito && caracter != '-' && caracter != '/')
                {
                    throw new ArgumentException("El código de marca solo puede contener letras A-Z, números 0-9, guion (-) y diagonal (/).");
                }
            }
        }

        private static void ValidarTallas(string tallaMx, string tallaEu, string tallaUe)
        {
            ValidarFormatoTalla(tallaMx, "talla MX");
            ValidarFormatoTalla(tallaEu, "talla EU");
            ValidarFormatoTalla(tallaUe, "talla UE");
        }

        private static void ValidarFormatoTalla(string talla, string nombreTalla)
        {
            if (string.IsNullOrWhiteSpace(talla))
            {
                throw new ArgumentException($"La {nombreTalla} no puede estar vacía.");
            }

            int separadores = 0;
            for (int i = 0; i < talla.Length; i++)
            {
                char caracter = talla[i];
                if (caracter >= '0' && caracter <= '9')
                {
                    continue;
                }

                if (caracter == '.' || caracter == '-')
                {
                    separadores++;
                    if (separadores == 1 && i > 0 && i < talla.Length - 1)
                    {
                        continue;
                    }
                }

                throw new ArgumentException($"La {nombreTalla} solo puede contener dígitos del 0 al 9 y un punto (.) o guion (-) entre dígitos.");
            }
        }

    }
}
