using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace RoomCondoRentalManagement
{
    public class TenantsPanel : UserControl
    {
        private DataGridView dgvTenants;
        private Panel formPanel;

        // Form Controls
        private TextBox txtId;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtPhone;
        private TextBox txtIdentityCard;
        private TextBox txtEmail;

        private Button btnSave;
        private Button btnClear;
        private Button btnDelete;

        // Filter Controls
        private TextBox txtSearch;

        public TenantsPanel()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(960, 610);
            this.BackColor = Color.FromArgb(240, 243, 245);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // Left Side: Search Bar + Grid (580px width)
            Panel leftPanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(580, 570),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblSearch = new Label { Text = "ស្វែងរក (ឈ្មោះ/ទូរស័ព្ទ) / Search (Name/Phone):", Location = new Point(0, 5), Size = new Size(260, 20), Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold) };
            txtSearch = new TextBox { Location = new Point(265, 2), Size = new Size(300, 25) };
            txtSearch.TextChanged += (s, e) => FilterTenants();

            dgvTenants = new DataGridView
            {
                Location = new Point(0, 40),
                Size = new Size(580, 530),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 249, 250) }
            };
            dgvTenants.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvTenants.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTenants.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dgvTenants.EnableHeadersVisualStyles = false;
            dgvTenants.RowTemplate.Height = 30;
            dgvTenants.CellClick += DgvTenants_CellClick;

            leftPanel.Controls.Add(lblSearch);
            leftPanel.Controls.Add(txtSearch);
            leftPanel.Controls.Add(dgvTenants);

            // Right Side: CRUD Form Panel (320px width)
            formPanel = new Panel
            {
                Location = new Point(620, 20),
                Size = new Size(320, 570),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            Label lblFormTitle = new Label
            {
                Text = "ព័ត៌មានអ្នកជួល / Tenant Details",
                Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(15, 15),
                Size = new Size(290, 30)
            };

            int labelX = 15;
            int inputX = 15;
            int startY = 55;
            int spacingY = 60;

            // ID
            txtId = new TextBox { Visible = false };

            // First Name
            Label lblFirstName = new Label { Text = "នាមខ្លួន / First Name *", Location = new Point(labelX, startY), Size = new Size(130, 20), ForeColor = Color.Gray };
            txtFirstName = new TextBox { Location = new Point(inputX, startY + 20), Size = new Size(130, 25) };

            // Last Name
            Label lblLastName = new Label { Text = "នាមត្រកូល / Last Name *", Location = new Point(labelX + 160, startY), Size = new Size(130, 20), ForeColor = Color.Gray };
            txtLastName = new TextBox { Location = new Point(inputX + 160, startY + 20), Size = new Size(130, 25) };

            // Phone
            Label lblPhone = new Label { Text = "លេខទូរស័ព្ទ / Phone Number *", Location = new Point(labelX, startY + spacingY), Size = new Size(290, 20), ForeColor = Color.Gray };
            txtPhone = new TextBox { Location = new Point(inputX, startY + spacingY + 20), Size = new Size(290, 25) };

            // Identity Card
            Label lblIdentity = new Label { Text = "អត្តសញ្ញាណប័ណ្ណ-លិខិតឆ្លងដែន / National ID-Passport *", Location = new Point(labelX, startY + (spacingY * 2)), Size = new Size(290, 20), ForeColor = Color.Gray };
            txtIdentityCard = new TextBox { Location = new Point(inputX, startY + (spacingY * 2) + 20), Size = new Size(290, 25) };

            // Email
            Label lblEmail = new Label { Text = "អ៊ីមែល / Email", Location = new Point(labelX, startY + (spacingY * 3)), Size = new Size(290, 20), ForeColor = Color.Gray };
            txtEmail = new TextBox { Location = new Point(inputX, startY + (spacingY * 3) + 20), Size = new Size(290, 25) };

            // Buttons
            btnSave = new Button
            {
                Text = "រក្សាទុក / Save Tenant",
                BackColor = Color.FromArgb(26, 188, 156),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Location = new Point(15, 410),
                Size = new Size(290, 35),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnClear = new Button
            {
                Text = "🧹 សំអាត / Clear Form",
                BackColor = Color.FromArgb(127, 140, 141),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Location = new Point(15, 455),
                Size = new Size(290, 35),
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (s, e) => ClearForm();

            btnDelete = new Button
            {
                Text = "លុប / Delete Tenant",
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Location = new Point(15, 500),
                Size = new Size(290, 35),
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            formPanel.Controls.Add(lblFormTitle);
            formPanel.Controls.Add(txtId);
            formPanel.Controls.Add(lblFirstName);
            formPanel.Controls.Add(txtFirstName);
            formPanel.Controls.Add(lblLastName);
            formPanel.Controls.Add(txtLastName);
            formPanel.Controls.Add(lblPhone);
            formPanel.Controls.Add(txtPhone);
            formPanel.Controls.Add(lblIdentity);
            formPanel.Controls.Add(txtIdentityCard);
            formPanel.Controls.Add(lblEmail);
            formPanel.Controls.Add(txtEmail);
            formPanel.Controls.Add(btnSave);
            formPanel.Controls.Add(btnClear);
            formPanel.Controls.Add(btnDelete);

            this.Controls.Add(leftPanel);
            this.Controls.Add(formPanel);
        }

        public void LoadTenants()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(@"
                    SELECT id as ""ID"", 
                           first_name as ""First Name"", 
                           last_name as ""Last Name"", 
                           phone as ""Phone"", 
                           identity_card as ""Identity ID"", 
                           email as ""Email"" 
                    FROM tenants 
                    ORDER BY id DESC");
                dgvTenants.DataSource = dt;
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading tenants: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterTenants()
        {
            try
            {
                string searchVal = txtSearch.Text.Trim();
                if (string.IsNullOrEmpty(searchVal))
                {
                    LoadTenants();
                    return;
                }

                string query = @"
                    SELECT id as ""ID"", 
                           first_name as ""First Name"", 
                           last_name as ""Last Name"", 
                           phone as ""Phone"", 
                           identity_card as ""Identity ID"", 
                           email as ""Email"" 
                    FROM tenants 
                    WHERE first_name LIKE @search 
                       OR last_name LIKE @search 
                       OR phone LIKE @search 
                       OR identity_card LIKE @search
                    ORDER BY id DESC";

                NpgsqlParameter param = new NpgsqlParameter("@search", $"%{searchVal}%");
                DataTable dt = DatabaseHelper.ExecuteQuery(query, param);
                dgvTenants.DataSource = dt;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error filtering tenants: " + ex.Message);
            }
        }

        private void DgvTenants_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTenants.Rows[e.RowIndex];
                txtId.Text = row.Cells["ID"].Value.ToString();
                txtFirstName.Text = row.Cells["First Name"].Value.ToString();
                txtLastName.Text = row.Cells["Last Name"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtIdentityCard.Text = row.Cells["Identity ID"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            }
        }

        private void ClearForm()
        {
            txtId.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            txtIdentityCard.Clear();
            txtEmail.Clear();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string fName = txtFirstName.Text.Trim();
            string lName = txtLastName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string identity = txtIdentityCard.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(fName) || string.IsNullOrEmpty(lName) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(identity))
            {
                MessageBox.Show("សូមបំពេញព័ត៌មានចាំបាច់ទាំងអស់ (សញ្ញា *)! / Please fill all required fields (*)", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    // INSERT new Tenant
                    string insertQuery = @"
                        INSERT INTO tenants (first_name, last_name, phone, identity_card, email)
                        VALUES (@fName, @lName, @phone, @identity, @email)";

                    NpgsqlParameter[] prs = {
                        new NpgsqlParameter("@fName", fName),
                        new NpgsqlParameter("@lName", lName),
                        new NpgsqlParameter("@phone", phone),
                        new NpgsqlParameter("@identity", identity),
                        new NpgsqlParameter("@email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email)
                    };

                    DatabaseHelper.ExecuteNonQuery(insertQuery, prs);
                    MessageBox.Show("បានចុះឈ្មោះអ្នកជួលថ្មីជោគជ័យ! / Tenant registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // UPDATE existing Tenant
                    int id = Convert.ToInt32(txtId.Text);
                    string updateQuery = @"
                        UPDATE tenants 
                        SET first_name = @fName, last_name = @lName, phone = @phone, identity_card = @identity, email = @email
                        WHERE id = @id";

                    NpgsqlParameter[] prs = {
                        new NpgsqlParameter("@id", id),
                        new NpgsqlParameter("@fName", fName),
                        new NpgsqlParameter("@lName", lName),
                        new NpgsqlParameter("@phone", phone),
                        new NpgsqlParameter("@identity", identity),
                        new NpgsqlParameter("@email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email)
                    };

                    DatabaseHelper.ExecuteNonQuery(updateQuery, prs);
                    MessageBox.Show("បានកែប្រែព័ត៌មានអ្នកជួលជោគជ័យ! / Tenant updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadTenants();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving tenant: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("សូមជ្រើសរើសអ្នកជួលណាមួយដើម្បីលុប! / Please select a tenant to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(txtId.Text);
            string fullName = $"{txtFirstName.Text} {txtLastName.Text}";

            var result = MessageBox.Show($"តើលោកអ្នកពិតជាចង់លុបអ្នកជួលឈ្មោះ {fullName} មែនទេ?\nAre you sure you want to delete tenant {fullName}?", 
                                         "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM tenants WHERE id = @id";
                    DatabaseHelper.ExecuteNonQuery(query, new NpgsqlParameter("@id", id));
                    MessageBox.Show("បានលុបអ្នកជួលដោយជោគជ័យ! / Tenant deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTenants();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Cannot delete tenant. They might be linked to a rental contract.\nError: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
