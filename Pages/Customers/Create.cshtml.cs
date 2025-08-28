using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;

namespace crmapp.Pages.Customers
{
    public class Create : PageModel
    {
        [BindProperty, Required(ErrorMessage = "The First Name is required")]
        public string Firstname { get; set; } = "";

        [BindProperty, Required(ErrorMessage = "The Last Name is required")]
        public string Lastname { get; set; } = "";

        [BindProperty, Required(ErrorMessage = "The Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = "";

        [BindProperty]
        public string? Phone { get; set; }

        [BindProperty]
        public string? Address { get; set; }

        [BindProperty, Required(ErrorMessage = "The Company is required")]
        public string Company { get; set; } = "";

        [BindProperty]
        public string? Notes { get; set; }

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            // Display form
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // create new customer
            try
            {
                string connectionString = "Server=localhost\\SQLEXPRESS;Database=crmdb;Trusted_Connection=True;TrustServerCertificate=True;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "INSERT INTO customers " +
                        "(firstname, lastname, email, phone, address, company, notes) VALUES " +
                        "(@firstname, @lastname, @email, @phone, @address, @company, @notes);";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@firstname", Firstname);
                        command.Parameters.AddWithValue("@lastname", Lastname);
                        command.Parameters.AddWithValue("@email", Email);
                        command.Parameters.AddWithValue("@phone", Phone ?? "");
                        command.Parameters.AddWithValue("@address", Address ?? "");
                        command.Parameters.AddWithValue("@company", Company);
                        command.Parameters.AddWithValue("@notes", Notes ?? "");

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                return Page();
            }

            return RedirectToPage("/Customers/Index");
        }
    }
}