using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace RoomCondoRentalManagement
{
    public class RoomsPanel : UserControl
    {
        private DataGridView dgvRooms;
        private Panel formPanel;

        // Form Controls
        private TextBox txtId;
        private TextBox txtRoomNum;
        private ComboBox cbRoomType;
        private NumericUpDown numFloor;
        private TextBox txtPrice;
        private ComboBox cbStatus;
        private TextBox txtDescription;

        private Button btnSave;
        private Button btnClear;
        private Button btnDelete;
        
        // Filter Controls
        private ComboBox cbFilterStatus;
        private TextBox txtSearch;

        public RoomsPanel()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(960, 610);
            this.BackColor = Color.FromArgb(240, 243, 245);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // Left Side: Filter Bar + Grid (600px width)
            Panel leftPanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(580, 570),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // Filters
            Label lblSearch = new Label { Text = "ស្វែងរក / Search Number:", Location = new Point(0, 5), Size = new Size(150, 20), Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold) };
            txtSearch = new TextBox { Location = new Point(155, 2), Size = new Size(130, 25) };
            txtSearch.TextChanged += (s, e) => FilterRooms();

            Label lblFStatus = new Label { Text = "ស្ថានភាព / Status:", Location = new Point(300, 5), Size = new Size(110, 20), Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold) };
            cbFilterStatus = new ComboBox { Location = new Point(415, 2), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cbFilterStatus.Items.AddRange(new object[] { "All", "Available", "Occupied", "Maintenance" });
            cbFilterStatus.SelectedIndex = 0;
            cbFilterStatus.SelectedIndexChanged += (s, e) => FilterRooms();

            dgvRooms = new DataGridView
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
            dgvRooms.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvRooms.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRooms.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dgvRooms.EnableHeadersVisualStyles = false;
            dgvRooms.RowTemplate.Height = 30;
            dgvRooms.CellClick += DgvRooms_CellClick;

            leftPanel.Controls.Add(lblSearch);
            leftPanel.Controls.Add(txtSearch);
            leftPanel.Controls.Add(lblFStatus);
            leftPanel.Controls.Add(cbFilterStatus);
            leftPanel.Controls.Add(dgvRooms);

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
                Text = "ព័ត៌មានបន្ទប់ / Room Details",
                Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(15, 15),
                Size = new Size(290, 30)
            };

            int labelX = 15;
            int inputX = 15;
            int startY = 55;
            int spacingY = 60;

            // ID (Hidden/ReadOnly)
            txtId = new TextBox { Visible = false };

            // Room Number
            Label lblRoomNum = new Label { Text = "លេខបន្ទប់ / Room Number *", Location = new Point(labelX, startY), Size = new Size(290, 20), ForeColor = Color.Gray };
            txtRoomNum = new TextBox { Location = new Point(inputX, startY + 20), Size = new Size(290, 25) };

            // Room Type
            Label lblRoomType = new Label { Text = "ប្រភេទបន្ទប់ / Type *", Location = new Point(labelX, startY + spacingY), Size = new Size(290, 20), ForeColor = Color.Gray };
            cbRoomType = new ComboBox { Location = new Point(inputX, startY + spacingY + 20), Size = new Size(290, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cbRoomType.Items.AddRange(new object[] { "Standard Room", "Luxury Room", "Studio Condo", "1-Bedroom Condo", "2-Bedroom Condo" });
            cbRoomType.SelectedIndex = 0;

            // Floor
            Label lblFloor = new Label { Text = "ជាន់ / Floor *", Location = new Point(labelX, startY + (spacingY * 2)), Size = new Size(130, 20), ForeColor = Color.Gray };
            numFloor = new NumericUpDown { Location = new Point(inputX, startY + (spacingY * 2) + 20), Size = new Size(130, 25), Minimum = 1, Maximum = 50 };

            // Price
            Label lblPrice = new Label { Text = "តម្លៃប្រចាំខែ / Monthly Price ($) *", Location = new Point(labelX + 160, startY + (spacingY * 2)), Size = new Size(130, 20), ForeColor = Color.Gray };
            txtPrice = new TextBox { Location = new Point(inputX + 160, startY + (spacingY * 2) + 20), Size = new Size(130, 25) };

            // Status
            Label lblStatus = new Label { Text = "ស្ថានភាព / Status *", Location = new Point(labelX, startY + (spacingY * 3)), Size = new Size(290, 20), ForeColor = Color.Gray };
            cbStatus = new ComboBox { Location = new Point(inputX, startY + (spacingY * 3) + 20), Size = new Size(290, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cbStatus.Items.AddRange(new object[] { "Available", "Occupied", "Maintenance" });
            cbStatus.SelectedIndex = 0;

            // Description
            Label lblDesc = new Label { Text = "ពិពណ៌នា / Description", Location = new Point(labelX, startY + (spacingY * 4)), Size = new Size(290, 20), ForeColor = Color.Gray };
            txtDescription = new TextBox { Location = new Point(inputX, startY + (spacingY * 4) + 20), Size = new Size(290, 60), Multiline = true };

            // Buttons
            btnSave = new Button
            {
                Text = "រក្សាទុក / Save Room",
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
                Text = "សំអាត / Clear Form",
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
                Text = "លុប / Delete Room",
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
            formPanel.Controls.Add(lblRoomNum);
            formPanel.Controls.Add(txtRoomNum);
            formPanel.Controls.Add(lblRoomType);
            formPanel.Controls.Add(cbRoomType);
            formPanel.Controls.Add(lblFloor);
            formPanel.Controls.Add(numFloor);
            formPanel.Controls.Add(lblPrice);
            formPanel.Controls.Add(txtPrice);
            formPanel.Controls.Add(lblStatus);
            formPanel.Controls.Add(cbStatus);
            formPanel.Controls.Add(lblDesc);
            formPanel.Controls.Add(txtDescription);
            formPanel.Controls.Add(btnSave);
            formPanel.Controls.Add(btnClear);
            formPanel.Controls.Add(btnDelete);

            this.Controls.Add(leftPanel);
            this.Controls.Add(formPanel);
        }

        public void LoadRooms()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT id as \"ID\", room_number as \"Room No.\", room_type as \"Type\", floor as \"Floor\", price as \"Price ($)\", status as \"Status\", description as \"Description\" FROM rooms ORDER BY room_number ASC");
                dgvRooms.DataSource = dt;
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading rooms: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterRooms()
        {
            try
            {
                string searchVal = txtSearch.Text.Trim();
                string statusVal = cbFilterStatus.SelectedItem.ToString();

                string query = "SELECT id as \"ID\", room_number as \"Room No.\", room_type as \"Type\", floor as \"Floor\", price as \"Price ($)\", status as \"Status\", description as \"Description\" FROM rooms WHERE 1=1";
                
                NpgsqlParameter[] parameters = new NpgsqlParameter[2];
                int paramIndex = 0;

                if (!string.IsNullOrEmpty(searchVal))
                {
                    query += " AND room_number LIKE @search";
                    parameters[paramIndex++] = new NpgsqlParameter("@search", $"%{searchVal}%");
                }

                if (statusVal != "All")
                {
                    query += " AND status = @status";
                    parameters[paramIndex++] = new NpgsqlParameter("@status", statusVal);
                }

                query += " ORDER BY room_number ASC";

                // Resize parameters array to match count
                NpgsqlParameter[] finalParams = new NpgsqlParameter[paramIndex];
                Array.Copy(parameters, finalParams, paramIndex);

                DataTable dt = DatabaseHelper.ExecuteQuery(query, finalParams);
                dgvRooms.DataSource = dt;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error filtering rooms: " + ex.Message);
            }
        }

        private void DgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRooms.Rows[e.RowIndex];
                txtId.Text = row.Cells["ID"].Value.ToString();
                txtRoomNum.Text = row.Cells["Room No."].Value.ToString();
                cbRoomType.SelectedItem = row.Cells["Type"].Value.ToString();
                numFloor.Value = Convert.ToInt32(row.Cells["Floor"].Value);
                txtPrice.Text = row.Cells["Price ($)"].Value.ToString();
                cbStatus.SelectedItem = row.Cells["Status"].Value.ToString();
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
            }
        }

        private void ClearForm()
        {
            txtId.Clear();
            txtRoomNum.Clear();
            cbRoomType.SelectedIndex = 0;
            numFloor.Value = 1;
            txtPrice.Clear();
            cbStatus.SelectedIndex = 0;
            txtDescription.Clear();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string roomNum = txtRoomNum.Text.Trim();
            string roomType = cbRoomType.SelectedItem.ToString();
            int floor = (int)numFloor.Value;
            string priceStr = txtPrice.Text.Trim();
            string status = cbStatus.SelectedItem.ToString();
            string desc = txtDescription.Text.Trim();

            if (string.IsNullOrEmpty(roomNum) || string.IsNullOrEmpty(priceStr))
            {
                MessageBox.Show("សូមបំពេញលេខបន្ទប់ និងតម្លៃប្រចាំខែ! / Please fill room number and price!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(priceStr, out decimal price) || price < 0)
            {
                MessageBox.Show("តម្លៃប្រចាំខែត្រូវតែជាលេខវិជ្ជមាន! / Price must be a positive number!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    // INSERT new Room
                    string insertQuery = @"
                        INSERT INTO rooms (room_number, room_type, floor, price, status, description)
                        VALUES (@num, @type, @floor, @price, @status, @desc)";

                    NpgsqlParameter[] prs = {
                        new NpgsqlParameter("@num", roomNum),
                        new NpgsqlParameter("@type", roomType),
                        new NpgsqlParameter("@floor", floor),
                        new NpgsqlParameter("@price", price),
                        new NpgsqlParameter("@status", status),
                        new NpgsqlParameter("@desc", desc)
                    };

                    DatabaseHelper.ExecuteNonQuery(insertQuery, prs);
                    MessageBox.Show("បានបង្កើតបន្ទប់ថ្មីដោយជោគជ័យ! / Room created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // UPDATE existing Room
                    int id = Convert.ToInt32(txtId.Text);
                    string updateQuery = @"
                        UPDATE rooms 
                        SET room_number = @num, room_type = @type, floor = @floor, price = @price, status = @status, description = @desc
                        WHERE id = @id";

                    NpgsqlParameter[] prs = {
                        new NpgsqlParameter("@id", id),
                        new NpgsqlParameter("@num", roomNum),
                        new NpgsqlParameter("@type", roomType),
                        new NpgsqlParameter("@floor", floor),
                        new NpgsqlParameter("@price", price),
                        new NpgsqlParameter("@status", status),
                        new NpgsqlParameter("@desc", desc)
                    };

                    DatabaseHelper.ExecuteNonQuery(updateQuery, prs);
                    MessageBox.Show("បានកែប្រែព័ត៌មានបន្ទប់ដោយជោគជ័យ! / Room updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving room: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("សូមជ្រើសរើសបន្ទប់ណាមួយដើម្បីលុប! / Please select a room to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(txtId.Text);
            string roomNum = txtRoomNum.Text;

            var result = MessageBox.Show($"តើលោកអ្នកពិតជាចង់លុបបន្ទប់លេខ {roomNum} មែនទេ?\nAre you sure you want to delete room {roomNum}?", 
                                         "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            
            if (result == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM rooms WHERE id = @id";
                    DatabaseHelper.ExecuteNonQuery(query, new NpgsqlParameter("@id", id));
                    MessageBox.Show("បានលុបបន្ទប់ដោយជោគជ័យ! / Room deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRooms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Cannot delete room. It might be linked to a rental contract.\nError: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
