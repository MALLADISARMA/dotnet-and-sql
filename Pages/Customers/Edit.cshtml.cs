using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;

namespace crmapp.Pages.Customers
{
    public class Edit : PageModel
    {
        [BindProperty]
        public int Id { get; set; }

        [BindProperty, Required(ErrorMessage = "The First Name is required")]
        public string Firstname { get; set; } = "";

        [BindProperty, Required(ErrorMessage = "The Last Name is required")]
        public string Lastname { get; set; } = "";

        [BindProperty, Required(ErrorMessage = "The Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = "";

        [BindProperty]
        public string Phone { get; set; } = "";

        [BindProperty]
        public string Address { get; set; } = "";

        [BindProperty, Required(ErrorMessage = "The Company is required")]
        public string Company { get; set; } = "";

        [BindProperty]
        public string Notes { get; set; } = "";

        public string? ErrorMessage { get; set; }

        private readonly string connectionString = "Server=localhost\\SQLEXPRESS;Database=crmdb;Trusted_Connection=True;TrustServerCertificate=True;";

        public IActionResult OnGet(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM customers WHERE id = @id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Id = reader.GetInt32(0);
                                Firstname = reader.IsDBNull(1) ? "" : reader.GetString(1);
                                Lastname = reader.IsDBNull(2) ? "" : reader.GetString(2);
                                Email = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                Phone = reader.IsDBNull(4) ? "" : reader.GetString(4);
                                Address = reader.IsDBNull(5) ? "" : reader.GetString(5);
                                Company = reader.IsDBNull(6) ? "" : reader.GetString(6);
                                Notes = reader.IsDBNull(7) ? "" : reader.GetString(7);
                            }
                            else
                            {
                                ErrorMessage = "Customer not found.";
                                return RedirectToPage("/Customers/Index");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                return Page();
            }
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"UPDATE customers SET 
                        firstname = @firstname,
                        lastname = @lastname,
                        email = @email,
                        phone = @phone,
                        address = @address,
                        company = @company,
                        notes = @notes
                        WHERE id = @id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@firstname", Firstname ?? "");
                        command.Parameters.AddWithValue("@lastname", Lastname ?? "");
                        command.Parameters.AddWithValue("@email", Email ?? "");
                        command.Parameters.AddWithValue("@phone", Phone ?? "");
                        command.Parameters.AddWithValue("@address", Address ?? "");
                        command.Parameters.AddWithValue("@company", Company ?? "");
                        command.Parameters.AddWithValue("@notes", Notes ?? "");
                        command.Parameters.AddWithValue("@id", Id);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            ErrorMessage = "Update failed. Customer not found.";
                            return Page();
                        }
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