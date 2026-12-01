using LinqToDB;
using LinqToDB.Data;
using System.Configuration;

namespace Examen2.Models
{
    public class MyDatabase : DataConnection
    {
        public MyDatabase() : base(
            "SqlServer",
            ConfigurationManager.ConnectionStrings["Maquillaje"].ConnectionString)
        {
        }
    }
}