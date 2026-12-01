using Examen2.Models;
using LinqToDB.Data;
using System.Linq;
using System.Web.Mvc;

namespace Examen2.Controllers
{
    public class InventarioController : Controller
    {
        // GET: Inventario
        // Método inicial del controlador
        // Devuelve la vista Index
        public ActionResult Index()
        {
            return View();
        }



        // Método que carga la vista Lista del inventario
        public ActionResult Lista()
        {
            // Se devuelve la vista Lista
            return View();
        }






        // Método que obtiene todos los productos de maquillaje
        // y los devuelve en formato JSON
        public JsonResult RetornaMaquillajes()
        {
            // Se establece la conexión mediante Linq2db
            using (var db = new MyDatabase())
            {
                // Se ejecuta el procedimiento almacenado
                // ToList() carga todos los resultados antes de cerrar la conexión
                var resultado = db.QueryProc<MaquillajeDTO>(
                    "sp_ObtenerProductosMaquillaje"
                ).ToList();

                // Se devuelve la lista ya cargada en formato JSON
                return Json(resultado, JsonRequestBehavior.AllowGet);
            }
        }



        // Método que obtiene las categorías y las devuelve en formato JSON
        public JsonResult RetornaCategorias()
        {
            // Se establece la conexión con la base de datos mediante Linq2db
            using (var db = new MyDatabase())
            {
                // Se ejecuta el procedimiento almacenado de categorías
                var resultado = db.QueryProc<CategoriaDTO>(
                    "sp_ObtenerCategoriasMaquillaje"
                );

                // Se convierten los resultados al formato requerido por Dropdown
                var categorias = resultado.Select(c => new Dropdown
                {
                    Id = c.IdCategoria,
                    Nombre = c.NombreCategoria
                }).ToList();

                // Se devuelve la lista de categorías en formato JSON
                return Json(categorias, JsonRequestBehavior.AllowGet);
            }
        }




        // Método que obtiene las marcas y las devuelve en formato JSON
        public JsonResult RetornaMarcas()
        {
            // Se establece la conexión con la base de datos mediante Linq2db
            using (var db = new MyDatabase())
            {
                // Se ejecuta el procedimiento almacenado de marcas
                var resultado = db.QueryProc<MarcaDTO>(
                    "sp_ObtenerMarcasMaquillaje"
                );

                // Se convierten los resultados al formato requerido por Dropdown
                var marcas = resultado.Select(m => new Dropdown
                {
                    Id = m.IdMarca,
                    Nombre = m.NombreMarca
                }).ToList();

                // Se devuelve la lista de marcas en formato JSON
                return Json(marcas, JsonRequestBehavior.AllowGet);
            }
        }





        // Método que devuelve la vista parcial del formulario
        public PartialViewResult FormularioMaquillaje()
        {
            // Se devuelve la vista parcial que contiene el formulario
            return PartialView("_FormularioMaquillaje");
        }






        // Método que recibe los datos del formulario
        // y los envía al procedimiento almacenado
        [HttpPost]
        public JsonResult InsertarMaquillaje(
            string NombreProducto,
            int IdMarca,
            decimal Precio,
            int IdCategoria,
            string Tipo)
        {
            // Se calcula la fecha de expiración
            // tomando la fecha actual y agregando cinco años
            System.DateTime FechaExpiracion =
                System.DateTime.Now.AddYears(5);

            try
            {
                // Se establece la conexión mediante Linq2db
                using (var db = new MyDatabase())
                {
                    // Se ejecuta el procedimiento almacenado
                    db.ExecuteProc(
                        "sp_InsertarProductoMaquillaje",
                        new LinqToDB.Data.DataParameter("NombreProducto", NombreProducto),
                        new LinqToDB.Data.DataParameter("IdMarca", IdMarca),
                        new LinqToDB.Data.DataParameter("Precio", Precio),
                        new LinqToDB.Data.DataParameter("FechaExpiracion", FechaExpiracion),
                        new LinqToDB.Data.DataParameter("IdCategoria", IdCategoria)
                    );
                }

                // Se devuelve un resultado JSON indicando éxito
                return Json(new
                {
                    success = true,
                    mensaje = "Producto insertado correctamente."
                });
            }
            catch (System.Exception ex)
            {
                // Si ocurre un error, se devuelve el mensaje
                return Json(new
                {
                    success = false,
                    mensaje = "Error al insertar el producto: " + ex.Message
                });
            }
        }








    }
}