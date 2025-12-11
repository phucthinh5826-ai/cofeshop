using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace labeltextbox
{
    public partial class frmstaff : Form
    {
        private readonly string connectionString =
            "Data Source=THIHNH\\THINHLNP;Initial Catalog=CoffeeShopDB;Integrated Security=True;TrustServerCertificate=True;";

        private string currentImagePath = null;

        public frmstaff()
        {
            InitializeComponent();

            // cho phép nhập
            txtID.Enabled = true;
            txtLastName.Enabled = true;
            txtFirstName.Enabled = true;
            txtAddress.Enabled = true;
            txtPhoneNumber.Enabled = true;
            if (grbGender != null) grbGender.Enabled = true;
            dateTimePicker1.Enabled = true;

            this.KeyPreview = false;

            // gán event
            this.Load += frmstaff_Load;
            btnImage.Click += btnImage_Click;
            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnExit.Click += btnExit_Click;
            dgvView.CellClick += dgvView_CellClick;
        }

        // =============== FORM LOAD ===============
        private void frmstaff_Load(object sender, EventArgs e)
        {
            LoadEmployee();
        }

        // =============== LOAD DATA ===============
        private void LoadEmployee(string keyword = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
                    SELECT  EmployeeID,
                            LastName,
                            FirstName,
                            Gender,
                            Address,
                            Phone      AS PhoneNumber,
                            BirthDate,
                            Photo      AS PhotoPath,
                            FullName
                    FROM Employee";

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    sql += " WHERE LastName LIKE @kw OR FirstName LIKE @kw OR FullName LIKE @kw";
                }

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (!string.IsNullOrWhiteSpace(keyword))
                        cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dgvView.DataSource = dt;
                }
            }

            if (dgvView.Columns.Count > 0)
            {
                dgvView.Columns["EmployeeID"].HeaderText = "Employee ID";
                dgvView.Columns["LastName"].HeaderText = "Last Name";
                dgvView.Columns["FirstName"].HeaderText = "First Name";
                dgvView.Columns["Gender"].HeaderText = "Gender";
                dgvView.Columns["Address"].HeaderText = "Address";
                dgvView.Columns["PhoneNumber"].HeaderText = "Phone Number";
                dgvView.Columns["BirthDate"].HeaderText = "Date of Birth";
                dgvView.Columns["PhotoPath"].HeaderText = "Photo Path";
                dgvView.Columns["FullName"].HeaderText = "Full Name";
            }
        }

        // =============== CLEAR FORM ===============
        private void ClearForm()
        {
            txtID.Text = "";
            txtLastName.Text = "";
            txtFirstName.Text = "";
            txtAddress.Text = "";
            txtPhoneNumber.Text = "";
            dateTimePicker1.Value = DateTime.Today;

            foreach (var rb in GetGenderRadios())
                rb.Checked = false;

            pictureBox1.Image = null;
            currentImagePath = null;
        }

        // helper lấy các radio giới tính trong group
        private RadioButton[] GetGenderRadios()
        {
            if (grbGender == null) return Array.Empty<RadioButton>();
            return grbGender.Controls.OfType<RadioButton>().ToArray();
        }

        // true = Male, false = Female (vì DB là bit)
        private bool GetGenderBit()
        {
            var maleRadio = GetGenderRadios()
                .FirstOrDefault(r => r.Text.Equals("Male", StringComparison.OrdinalIgnoreCase));

            if (maleRadio != null)
                return maleRadio.Checked;

            var first = GetGenderRadios().FirstOrDefault();
            return first != null && first.Checked;
        }

        // =============== CHỌN ẢNH ===============
        private void btnImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select employee photo";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    currentImagePath = ofd.FileName;
                    pictureBox1.Image = Image.FromFile(currentImagePath);
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }

        // =============== ADD ===============
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter Last Name and First Name.");
                return;
            }

            string fullName = txtFirstName.Text.Trim() + " " + txtLastName.Text.Trim();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                        INSERT INTO Employee
                            (LastName, FirstName, FullName, Gender, Address,
                             Phone, BirthDate, Photo)
                        VALUES
                            (@LastName, @FirstName, @FullName, @Gender, @Address,
                             @Phone, @BirthDate, @Photo)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.Add("@Gender", SqlDbType.Bit).Value = GetGenderBit();
                        cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", txtPhoneNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@BirthDate", dateTimePicker1.Value.Date);

                        if (string.IsNullOrEmpty(currentImagePath))
                            cmd.Parameters.AddWithValue("@Photo", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@Photo", currentImagePath);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Employee added successfully.");
                LoadEmployee();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error (Add): " + ex.Message);
            }
        }

        // =============== EDIT ===============
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Please select an employee to edit.");
                return;
            }

            string fullName = txtFirstName.Text.Trim() + " " + txtLastName.Text.Trim();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                        UPDATE Employee SET
                            LastName    = @LastName,
                            FirstName   = @FirstName,
                            FullName    = @FullName,
                            Gender      = @Gender,
                            Address     = @Address,
                            Phone       = @Phone,
                            BirthDate   = @BirthDate,
                            Photo       = @Photo
                        WHERE EmployeeID = @ID";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", txtID.Text.Trim());
                        cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.Add("@Gender", SqlDbType.Bit).Value = GetGenderBit();
                        cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", txtPhoneNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@BirthDate", dateTimePicker1.Value.Date);

                        if (string.IsNullOrEmpty(currentImagePath))
                            cmd.Parameters.AddWithValue("@Photo", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@Photo", currentImagePath);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Employee updated successfully.");
                LoadEmployee();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error (Edit): " + ex.Message);
            }
        }

        // =============== DELETE ===============
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Please select an employee to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this employee?",
                                "Confirm Delete",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "DELETE FROM Employee WHERE EmployeeID = @ID";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", txtID.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Employee deleted successfully.");
                LoadEmployee();
                ClearForm();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "Cannot delete this employee because there are invoices referencing them.\n" +
                    "Please delete or update those invoices first.",
                    "Delete failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error (Delete): " + ex.Message);
            }
        }

        // =============== SEARCH ===============
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtLastName.Text.Trim();
            LoadEmployee(keyword);
        }

        // =============== EXIT ===============
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // =============== GRID CLICK ===============
        private void dgvView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvView.Rows[e.RowIndex];

            txtID.Text = row.Cells["EmployeeID"].Value?.ToString();
            txtLastName.Text = row.Cells["LastName"].Value?.ToString();
            txtFirstName.Text = row.Cells["FirstName"].Value?.ToString();
            txtAddress.Text = row.Cells["Address"].Value?.ToString();
            txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString();

            if (row.Cells["BirthDate"].Value != DBNull.Value)
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["BirthDate"].Value);

            bool gender = false;
            bool.TryParse(row.Cells["Gender"].Value?.ToString(), out gender);

            foreach (var rb in GetGenderRadios())
            {
                if (rb.Text.Equals("Male", StringComparison.OrdinalIgnoreCase))
                    rb.Checked = gender;
                else if (rb.Text.Equals("Female", StringComparison.OrdinalIgnoreCase))
                    rb.Checked = !gender;
            }

            currentImagePath = row.Cells["PhotoPath"].Value?.ToString();
            if (!string.IsNullOrEmpty(currentImagePath) && File.Exists(currentImagePath))
            {
                pictureBox1.Image = Image.FromFile(currentImagePath);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else
            {
                pictureBox1.Image = null;
            }
        }
    }
}
