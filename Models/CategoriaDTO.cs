using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Examen2.Models
{
    // Modelo que representa los datos devueltos por el SP de categorías
    public class CategoriaDTO
    {
        // Identificador de la categoría
        public int IdCategoria { get; set; }

        // Nombre de la categoría
        public string NombreCategoria { get; set; }
    }
}