# 💄 Makeup Inventory System – Examen2

A web-based makeup inventory management application developed using **ASP.NET MVC**, **C#**, **SQL Server**, and **Linq2db**. This project was developed as part of a programming evaluation, implementing database access, AJAX requests, dynamic forms, data validation, and stored procedures.

## 🚀 Features

- **Product Listing:** Displays makeup products using DataTables.
- **Dynamic Data Loading:** Retrieves products, brands, and categories using AJAX and JSON.
- **Product Insertion:** Registers new makeup products through a dynamic form.
- **Interactive Dialog:** Uses jQuery UI Dialog to display the insertion form.
- **Partial Views:** Loads the product form dynamically.
- **Form Validation:** Implements jQuery Validation with custom messages in Spanish.
- **Database Integration:** Uses Linq2db to interact with SQL Server and execute stored procedures.
- **Automatic Expiration Date:** Calculates the product expiration date based on the current date plus five years.
- **AJAX Submission:** Inserts products without reloading the entire page.
- **DataTables Refresh:** Automatically updates the product listing after a successful insertion.

## 🛠️ Technologies Used

- C#
- ASP.NET MVC (.NET Framework)
- SQL Server
- Linq2db
- HTML5
- CSS3
- JavaScript
- jQuery
- jQuery UI
- jQuery Validation
- DataTables.net
- AJAX

## 🏗️ Project Structure

```text
Examen2/
│
├── Controllers/
│   └── InventarioController.cs
│
├── Models/
│   ├── MyDatabase.cs
│   ├── MaquillajeDTO.cs
│   ├── CategoriaDTO.cs
│   ├── MarcaDTO.cs
│   └── Dropdown.cs
│
├── Views/
│   ├── Home/
│   │   └── Index.cshtml
│   │
│   └── Inventario/
│       ├── Index.cshtml
│       ├── Lista.cshtml
│       └── _FormularioMaquillaje.cshtml
│
├── Web.config
└── README.md
```

## 🗄️ Database

The application uses a SQL Server database named **Maquillaje**.

The database contains tables and stored procedures used to retrieve products, brands, categories, and insert new products.

### Stored Procedures

- `sp_ObtenerProductosMaquillaje`
- `sp_ObtenerCategoriasMaquillaje`
- `sp_ObtenerMarcasMaquillaje`
- `sp_InsertarProductoMaquillaje`

## 📋 Product Registration

The insertion form allows users to enter:

- Product name
- Brand
- Price
- Category
- Type

The application validates the required fields and the price range before submitting the information.

The expiration date is calculated automatically using the current machine date plus five years.

The information is sent to the MVC controller using AJAX and processed through Linq2db and a SQL Server stored procedure.

## ⚙️ Installation and Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/your-username/Examen2.git
   ```

2. Open the solution in Visual Studio.

3. Execute the provided `Maquillaje.sql` database script in SQL Server Management Studio.

4. Configure the database connection string in `Web.config`.

5. Restore NuGet packages if necessary.

6. Build the solution.

7. Run the application using Visual Studio.

## 🎯 Learning Objectives

This project demonstrates practical implementation of:

- ASP.NET MVC architecture.
- C# controller development.
- SQL Server stored procedures.
- Database access using Linq2db.
- AJAX communication between views and controllers.
- JSON responses.
- Dynamic partial views.
- jQuery UI Dialog.
- DataTables integration.
- Client-side form validation.
- Database operations through stored procedures.

## 👨‍💻 Author

**Jeffry Araya**

Software Engineering Student

---

*Developed as part of a programming evaluation using ASP.NET MVC and SQL Server.*
