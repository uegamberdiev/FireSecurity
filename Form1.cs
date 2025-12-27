using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using System.Security.Cryptography;
using System.Configuration;

namespace FireSecurity
{
    public partial class AuthForm : Form
    {
        /*public string connString, appRootPath;*/
        public AuthForm()
        {
            InitializeComponent();
            /*appRootPath = AppContext.BaseDirectory;
            connString = $"Data Source={appRootPath}FSBase.db";*/
        }
        public static string HashPassword(string password, string salt)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                string saltedPassword = password + salt;
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedPassword));
                return Convert.ToBase64String(hashBytes);
            }
        }
        private void closeLb_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void singIn_Click(object sender, EventArgs e)
        {
            using (SqliteConnection connection = new SqliteConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
            {
                connection.Open();
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT * FROM Users";
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        
                        while (reader.Read())
                        {
                            string login = reader["username"].ToString();
                            string storedSalt = reader["salt"].ToString();
                            string storedHash = reader["passwordHash"].ToString();
                            string status = reader["role"].ToString();
                            string enteredHash = HashPassword(passWord.Text, storedSalt);
                                                 
                            if (userName.Text == login & enteredHash == storedHash)
                            {
                                /*MessageBox.Show("Верный пароль!");*/
                                if (status == "Администратор") {
                                    AdminForm adminForm = new AdminForm(this);
                                    adminForm.Show();
                                    this.Hide();
                                    break;
                                }else if (status == "Пользователь")
                                {
                                    UsersForm usersForm = new UsersForm(this);
                                    usersForm.Show();
                                    this.Hide();
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
