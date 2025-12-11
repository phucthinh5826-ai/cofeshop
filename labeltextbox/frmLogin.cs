using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace labeltextbox
{
    public partial class frmLogin : Form
    {
        string connectionString =
           "Data Source=THIHNH\\THINHLNP;Initial Catalog=CoffeeShopDB;Integrated Security=True;TrustServerCertificate=True;";

        public frmLogin()
        {
            InitializeComponent();

            btnLogin.Click += btnLogin_Click;
            btnCancel.Click += btnCancel_Click;

            this.AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassWord.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter Username and Password!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT  
                            a.Username,
                            e.FullName AS StaffName,
                            a.RoleName
                        FROM dbo.Account AS a
                        INNER JOIN dbo.Employee AS e 
                            ON a.EmployeeID = e.EmployeeID
                        WHERE a.Username = @user
                          AND a.PasswordHash = @pass
                          AND a.IsActive = 1;";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string fullName = reader["StaffName"].ToString();
                                string role = reader["RoleName"].ToString();

                                MessageBox.Show($"Welcome {fullName} ({role})!", "Login Successful");

                                this.DialogResult = DialogResult.OK;
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password!", "Login Failed");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login Error:\n" + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
