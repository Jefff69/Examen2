using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Examen2.Models
{
    // Modelo que representa los datos devueltos por el SP de marcas
    public class MarcaDTO
    {
        // Identificador de la marca
        public int IdMarca { get; set; }

        // Nombre de la marca
        public string NombreMarca { get; set; }
    }
}