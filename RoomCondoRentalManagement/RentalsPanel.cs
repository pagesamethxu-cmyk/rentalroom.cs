using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace RoomCondoRentalManagement
{
    public class RentalsPanel : UserControl
    {
        private DataGridView dgvRentals;
        private Panel formPanel;

        // Form Controls
        private TextBox txtId;
        private ComboBox cbRoom;
        private ComboBox cbTenant;
        private TextBox txtMonthlyRent;
        private TextBox txtDeposit;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private ComboBox cbStatus;

        private Button btnSave;
        private Button btnClear;
        private Button btnTerminate;

        // Helper tracking variables
        private DataTable dtRooms;
        private DataTable dtTenants;

        public RentalsPanel()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(960, 610);
            this.BackColor = Color.FromArgb(240, 243, 245);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // Left Side: Grid (580px width)
            Panel leftPanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(580, 570),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblListTitle = new Label { Text = "🔑 បញ្ជីកិច្ចសន្យា / Rental Contracts List", Location = new Point(0, 5), Size = new Size(300, 25), Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold) };

            dgvRentals = new DataGridView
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
            dgvRentals.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvRentals.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRentals.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dgvRentals.EnableHeadersVisualStyles = false;
            dgvRentals.RowTemplate.Height = 30;
            dgvRentals.CellClick += DgvRentals_CellClick;

            leftPanel.Controls.Add(lblListTitle);
            leftPanel.Controls.Add(dgvRentals);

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
                Text = "បង្កើតកិច្ចសន្យា / Contract Details",
                Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(15, 15),
                Size = new Size(290, 30)
            };

            int labelX = 15;
            int inputX = 15;
            int startY = 55;
            int spacingY = 58;

            // ID
            txtId = new TextBox { Visible = false };

            // Room Selector
            Label lblRoom = new Label { Text = "ជ្រើសរើសបន្ទប់ / Select Room *", Location = new Point(labelX, startY), Size = new Size(290, 20), ForeColor = Color.Gray };
            cbRoom = new ComboBox { Location = new Point(inputX, startY + 20), Size = new Size(290, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cbRoom.SelectedIndexChanged += CbRoom_SelectedIndexChanged;

            // Tenant Selector
            Label lblTenant = new Label { Text = "ជ្រើសរើសអ្នកជួល / Select Tenant *", Location = new Point(labelX, startY + spacingY), Size = new Size(290, 20), ForeColor = Color.Gray };
            cbTenant = new ComboBox { Location = new Point(inputX, startY + spacingY + 20), Size = new Size(290, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            // Monthly Rent
            Label lblRent = new Label { Text = "តម្លៃជួលប្រចាំខែ / Monthly Rent ($) *", Location = new Point(labelX, startY + (spacingY * 2)), Size = new Size(135, 20), ForeColor = Color.Gray };
            txtMonthlyRent = new TextBox { Location = new Point(inputX, startY + (spacingY * 2) + 20), Size = new Size(135, 25) };

            // Deposit
            Label lblDeposit = new Label { Text = "ប្រាក់កក់ / Security Deposit ($) *", Location = new Point(labelX + 155, startY + (spacingY * 2)), Size = new Size(135, 20), ForeColor = Color.Gray };
            txtDeposit = new TextBox { Location = new Point(inputX + 155, startY + (spacingY * 2) + 20), Size = new Size(135, 25) };

            // Start Date
            Label lblStart = new Label { Text = "ថ្ងៃចូលនៅ / Start Date *", Location = new Point(labelX, startY + (spacingY * 3)), Size = new Size(135, 20), ForeColor = Color.Gray };
            dtpStart = new DateTimePicker { Location = new Point(inputX, startY + (spacingY * 3) + 20), Size = new Size(135, 25), Format = DateTimePickerFormat.Short };

            // End Date
            Label lblEnd = new Label { Text = "ថ្ងៃផុតកំណត់ / End Date *", Location = new Point(labelX + 155, startY + (spacingY * 3)), Size = new Size(135, 20), ForeColor = Color.Gray };
            dtpEnd = new DateTimePicker { Location = new Point(inputX + 155, startY + (spacingY * 3) + 20), Size = new Size(135, 25), Format = DateTimePickerFormat.Short };

            // Status
            Label lblStatus = new Label { Text = "ស្ថានភាពកិច្ចសន្យា / Contract Status *", Location = new Point(labelX, startY + (spacingY * 4)), Size = new Size(290, 20), ForeColor = Color.Gray };
            cbStatus = new ComboBox { Location = new Point(inputX, startY + (spacingY * 4) + 20), Size = new Size(290, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cbStatus.Items.AddRange(new object[] { "Active", "Terminated", "Expired" });
            cbStatus.SelectedIndex = 0;

            // Buttons
            btnSave = new Button
            {
                Text = "ចុះកិច្ចសន្យា / Save Contract",
                BackColor = Color.FromArgb(26, 188, 156),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Location = new Point(15, 385),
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
                Location = new Point(15, 430),
                Size = new Size(290, 35),
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (s, e) => ClearForm();

            btnTerminate = new Button
            {
                Text = "បញ្ចប់កិច្ចសន្យា / Terminate Contract",
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Location = new Point(15, 475),
                Size = new Size(290, 35),
                Cursor = Cursors.Hand
            };
            btnTerminate.FlatAppearance.BorderSize = 0;
            btnTerminate.Click += BtnTerminate_Click;

            formPanel.Controls.Add(lblFormTitle);
            formPanel.Controls.Add(txtId);
            formPanel.Controls.Add(lblRoom);
            formPanel.Controls.Add(cbRoom);
            formPanel.Controls.Add(lblTenant);
            formPanel.Controls.Add(cbTenant);
            formPanel.Controls.Add(lblRent);
            formPanel.Controls.Add(txtMonthlyRent);
            formPanel.Controls.Add(lblDeposit);
            formPanel.Controls.Add(txtDeposit);
            formPanel.Controls.Add(lblStart);
            formPanel.Controls.Add(dtpStart);
            formPanel.Controls.Add(lblEnd);
            formPanel.Controls.Add(dtpEnd);
            formPanel.Controls.Add(lblStatus);
            formPanel.Controls.Add(cbStatus);
            formPanel.Controls.Add(btnSave);
            formPanel.Controls.Add(btnClear);
            formPanel.Controls.Add(btnTerminate);

            this.Controls.Add(leftPanel);
            this.Controls.Add(formPanel);
        }

        public void LoadRentalsAndAvailableRooms()
        {
            try
            {
                // 1. Load Grid rentals
                string query = @"
                    SELECT r.id as ""ID"", rm.room_number as ""Room No."", 
                           t.first_name || ' ' || t.last_name as ""Tenant"", 
                           r.start_date as ""Start Date"", r.end_date as ""End Date"", 
                           r.deposit as ""Deposit ($)"", r.monthly_rent as ""Rent ($)"", 
                           r.status as ""Status"", r.room_id, r.tenant_id
                    FROM rentals r
                    JOIN rooms rm ON r.room_id = rm.id
                    JOIN tenants t ON r.tenant_id = t.id
                    ORDER BY r.id DESC";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgvRentals.DataSource = dt;

                // Hide room_id and tenant_id columns in DataGridView
                if (dgvRentals.Columns["room_id"] != null) dgvRentals.Columns["room_id"].Visible = false;
                if (dgvRentals.Columns["tenant_id"] != null) dgvRentals.Columns["tenant_id"].Visible = false;

                // 2. Populate Rooms ComboBox (Available + currently selected room if editing)
                ReloadRoomsDropdown(-1);

                // 3. Populate Tenants ComboBox
                dtTenants = DatabaseHelper.ExecuteQuery("SELECT id, first_name || ' ' || last_name as full_name FROM tenants ORDER BY first_name ASC");
                cbTenant.DataSource = dtTenants;
                cbTenant.DisplayMember = "full_name";
                cbTenant.ValueMember = "id";

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading rentals data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReloadRoomsDropdown(int includeRoomId)
        {
            string query = "SELECT id, room_number || ' (' || room_type || ') - $' || price as details, price FROM rooms WHERE status = 'Available'";
            if (includeRoomId > 0)
            {
                query += " OR id = @incRoomId";
            }
            query += " ORDER BY room_number ASC";

            NpgsqlParameter[] ps = includeRoomId > 0 ? new NpgsqlParameter[] { new NpgsqlParameter("@incRoomId", includeRoomId) } : null;

            dtRooms = DatabaseHelper.ExecuteQuery(query, ps);
            cbRoom.DataSource = dtRooms;
            cbRoom.DisplayMember = "details";
            cbRoom.ValueMember = "id";
        }

        private void CbRoom_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Auto fill price
            if (cbRoom.SelectedValue != null && cbRoom.SelectedValue is int roomId)
            {
                foreach (DataRow row in dtRooms.Rows)
                {
                    if (Convert.ToInt32(row["id"]) == roomId)
                    {
                        txtMonthlyRent.Text = row["price"].ToString();
                        break;
                    }
                }
            }
        }

        private void DgvRentals_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRentals.Rows[e.RowIndex];
                txtId.Text = row.Cells["ID"].Value.ToString();
                
                int roomId = Convert.ToInt32(row.Cells["room_id"].Value);
                int tenantId = Convert.ToInt32(row.Cells["tenant_id"].Value);

                // Reload rooms dropdown to include current room, since it's "Occupied" and wouldn't show up otherwise
                ReloadRoomsDropdown(roomId);

                cbRoom.SelectedValue = roomId;
                cbTenant.SelectedValue = tenantId;
                txtMonthlyRent.Text = row.Cells["Rent ($)"].Value.ToString();
                txtDeposit.Text = row.Cells["Deposit ($)"].Value.ToString();
                dtpStart.Value = Convert.ToDateTime(row.Cells["Start Date"].Value);
                dtpEnd.Value = Convert.ToDateTime(row.Cells["End Date"].Value);
                cbStatus.SelectedItem = row.Cells["Status"].Value.ToString();
            }
        }

        private void ClearForm()
        {
            txtId.Clear();
            if (cbRoom.Items.Count > 0) cbRoom.SelectedIndex = 0;
            if (cbTenant.Items.Count > 0) cbTenant.SelectedIndex = 0;
            txtMonthlyRent.Clear();
            txtDeposit.Clear();
            dtpStart.Value = DateTime.Now;
            dtpEnd.Value = DateTime.Now.AddYears(1);
            cbStatus.SelectedItem = "Active";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cbRoom.SelectedValue == null || cbTenant.SelectedValue == null)
            {
                MessageBox.Show("សូមជ្រើសរើសបន្ទប់ និងអ្នកជួល! / Please select room and tenant!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int roomId = Convert.ToInt32(cbRoom.SelectedValue);
            int tenantId = Convert.ToInt32(cbTenant.SelectedValue);
            string rentStr = txtMonthlyRent.Text.Trim();
            string depositStr = txtDeposit.Text.Trim();
            DateTime start = dtpStart.Value;
            DateTime end = dtpEnd.Value;
            string status = cbStatus.SelectedItem.ToString();

            if (!decimal.TryParse(rentStr, out decimal monthlyRent) || monthlyRent < 0 ||
                !decimal.TryParse(depositStr, out decimal deposit) || deposit < 0)
            {
                MessageBox.Show("តម្លៃជួល និងប្រាក់កក់ត្រូវតែជាលេខវិជ្ជមាន! / Rent and Deposit must be positive numbers!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    // CREATE Contract
                    string insertQuery = @"
                        INSERT INTO rentals (room_id, tenant_id, start_date, end_date, deposit, monthly_rent, status)
                        VALUES (@roomId, @tenantId, @start, @end, @deposit, @rent, @status)";

                    NpgsqlParameter[] prs = {
                        new NpgsqlParameter("@roomId", roomId),
                        new NpgsqlParameter("@tenantId", tenantId),
                        new NpgsqlParameter("@start", start),
                        new NpgsqlParameter("@end", end),
                        new NpgsqlParameter("@deposit", deposit),
                        new NpgsqlParameter("@rent", monthlyRent),
                        new NpgsqlParameter("@status", status)
                    };

                    DatabaseHelper.ExecuteNonQuery(insertQuery, prs);

                    // If status is Active, update Room to Occupied
                    if (status == "Active")
                    {
                        DatabaseHelper.ExecuteNonQuery("UPDATE rooms SET status = 'Occupied' WHERE id = @roomId", new NpgsqlParameter("@roomId", roomId));
                    }

                    MessageBox.Show("បានបង្កើតកិច្ចសន្យាថ្មីដោយជោគជ័យ! / Rental contract created!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // UPDATE Contract
                    int id = Convert.ToInt32(txtId.Text);

                    // Fetch previous room_id to see if we changed rooms
                    object oldRoomObj = DatabaseHelper.ExecuteScalar("SELECT room_id FROM rentals WHERE id = @id", new NpgsqlParameter("@id", id));
                    int oldRoomId = oldRoomObj != null ? Convert.ToInt32(oldRoomObj) : 0;

                    string updateQuery = @"
                        UPDATE rentals 
                        SET room_id = @roomId, tenant_id = @tenantId, start_date = @start, end_date = @end, deposit = @deposit, monthly_rent = @rent, status = @status
                        WHERE id = @id";

                    NpgsqlParameter[] prs = {
                        new NpgsqlParameter("@id", id),
                        new NpgsqlParameter("@roomId", roomId),
                        new NpgsqlParameter("@tenantId", tenantId),
                        new NpgsqlParameter("@start", start),
                        new NpgsqlParameter("@end", end),
                        new NpgsqlParameter("@deposit", deposit),
                        new NpgsqlParameter("@rent", monthlyRent),
                        new NpgsqlParameter("@status", status)
                    };

                    DatabaseHelper.ExecuteNonQuery(updateQuery, prs);

                    // Update room statuses accordingly
                    if (oldRoomId != roomId && oldRoomId > 0)
                    {
                        // Reset old room to Available
                        DatabaseHelper.ExecuteNonQuery("UPDATE rooms SET status = 'Available' WHERE id = @roomId", new NpgsqlParameter("@roomId", oldRoomId));
                    }

                    if (status == "Active")
                    {
                        DatabaseHelper.ExecuteNonQuery("UPDATE rooms SET status = 'Occupied' WHERE id = @roomId", new NpgsqlParameter("@roomId", roomId));
                    }
                    else // Terminated or Expired
                    {
                        DatabaseHelper.ExecuteNonQuery("UPDATE rooms SET status = 'Available' WHERE id = @roomId", new NpgsqlParameter("@roomId", roomId));
                    }

                    MessageBox.Show("បានកែប្រែកិច្ចសន្យាដោយជោគជ័យ! / Rental contract updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadRentalsAndAvailableRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving rental contract: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTerminate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("សូមជ្រើសរើសកិច្ចសន្យាណាមួយដើម្បីបញ្ចប់! / Please select a contract to terminate!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(txtId.Text);
            int roomId = Convert.ToInt32(cbRoom.SelectedValue);

            var result = MessageBox.Show("តើលោកអ្នកពិតជាចង់បញ្ចប់កិច្ចសន្យានេះមែនទេ?\nAre you sure you want to terminate this contract?", 
                                         "Terminate Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // 1. Update Rental to Terminated
                    string updateRental = "UPDATE rentals SET status = 'Terminated' WHERE id = @id";
                    DatabaseHelper.ExecuteNonQuery(updateRental, new NpgsqlParameter("@id", id));

                    // 2. Set Room back to Available
                    string updateRoom = "UPDATE rooms SET status = 'Available' WHERE id = @roomId";
                    DatabaseHelper.ExecuteNonQuery(updateRoom, new NpgsqlParameter("@roomId", roomId));

                    MessageBox.Show("បានបញ្ចប់កិច្ចសន្យារួចរាល់! បន្ទប់ប្តូរជាទំនេរ។\nContract terminated. Room status set to Available.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRentalsAndAvailableRooms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error terminating contract: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
