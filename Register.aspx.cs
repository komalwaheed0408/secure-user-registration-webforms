using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using Microsoft.AspNet.Identity;

namespace firstPersonalProjectUsingC_
{
    public partial class Register : System.Web.UI.Page
    {
        protected void CheckUsername_ServerValidate(object source, ServerValidateEventArgs args)
        {
            string username = args.Value.Trim();
            if (string.IsNullOrEmpty(username))
            {
                args.IsValid = true;  // Let RequiredFieldValidator handle empty
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["UsersDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT COUNT(*) FROM [dbo].[Users] WHERE [Username] = @Username";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    args.IsValid = (count == 0);  // Valid if username does not exist
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                var hasher = new PasswordHasher();
                string plainPassword = txtPassword.Text.Trim();
                string hashedPassword = hasher.HashPassword(plainPassword);

                string connStr = ConfigurationManager.ConnectionStrings["UsersDB"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = @"INSERT INTO [dbo].[Users] (Name, Email, Username, PasswordHash, Age, Role, IsVerified) 
                     VALUES (@Name, @Email, @Username, @PasswordHash, @Age, 'User', 0)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);  // Now hashed!
                        cmd.Parameters.AddWithValue("@Age", int.Parse(txtAge.Text));
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                Response.Write("User registered successfully!");
                // Clear form: txtName.Text = ""; etc.
            }
        }


    }
}
