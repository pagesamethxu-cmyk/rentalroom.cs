using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace RoomCondoRentalManagement
{
    public class PaymentsPanel : UserControl
    {
        private DataGridView dgvPayments;
        private Panel formPanel;

        // Form Controls
        private TextBox txtId;
        private ComboBox cbRental;
        private TextBox txtBillingMonth;
        private TextBox txtRentAmount;
        private TextBox txtElectricity;
        private TextBox txtWater;
        private TextBox txtTotalAmount;
        private DateTimePicker dtpPaymentDate;
        private ComboBox cbPaymentMethod;
        private ComboBox cbStatus;

        private Button btnSave;
        private Button btnClear;
        private Button btnPrint;
        private Button btnDelete;

        // Filter Controls
        private TextBox txtFilterMonth;
        private ComboBox cbFilterStatus;

        private DataTable dtRentals;

        public PaymentsPanel()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(960, 610);
            this.BackColor = Color.FromArgb(240, 243, 245);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // Left Side: Filter Bar + Grid (580px width)
            Panel leftPanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(580, 570),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblFMonth = new Label { Text = "ខែ (yyyy-MM):", Location = new Point(0, 5), Size = new Size(90, 20), Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold) };
            txtFilterMonth = new TextBox { Location = new Point(95, 2), Size = new Size(100, 25) };
            txtFilterMonth.TextChanged += (s, e) => FilterPayments();

            Label lblFStatus = new Label { Text = "ស្ថានភាព / Status:", Location = new Point(210, 5), Size = new Size(110, 20), Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold) };
            cbFilterStatus = new ComboBox { Location = new Point(325, 2), Size = new Size(120, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cbFilterStatus.Items.AddRange(new object[] { "All", "Paid", "Unpaid" });
            cbFilterStatus.SelectedIndex = 0;
            cbFilterStatus.SelectedIndexChanged += (s, e) => FilterPayments();

            dgvPayments = new DataGridView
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
            dgvPayments.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvPayments.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPayments.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dgvPayments.EnableHeadersVisualStyles = false;
            dgvPayments.RowTemplate.Height = 30;
            dgvPayments.CellClick += DgvPayments_CellClick;

            leftPanel.Controls.Add(lblFMonth);
            leftPanel.Controls.Add(txtFilterMonth);
            leftPanel.Controls.Add(lblFStatus);
            leftPanel.Controls.Add(cbFilterStatus);
            leftPanel.Controls.Add(dgvPayments);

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
                Text = "វិក្កយបត្រ / Invoice Payment Info",
                Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(15, 15),
                Size = new Size(290, 30)
            };

            int labelX = 15;
            int inputX = 15;
            int startY = 50;
            int spacingY = 50;

            // ID
            txtId = new TextBox { Visible = false };

            // Select Contract
            Label lblRental = new Label { Text = "បន្ទប់ និងអ្នកជួល / Room & Tenant *", Location = new Point(labelX, startY), Size = new Size(290, 18), ForeColor = Color.Gray };
            cbRental = new ComboBox { Location = new Point(inputX, startY + 18), Size = new Size(290, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cbRental.SelectedIndexChanged += CbRental_SelectedIndexChanged;

            // Billing Month
            Label lblMonth = new Label { Text = "សម្រាប់ខែ / Billing Month (yyyy-MM) *", Location = new Point(labelX, startY + spacingY), Size = new Size(290, 18), ForeColor = Color.Gray };
            txtBillingMonth = new TextBox { Location = new Point(inputX, startY + spacingY + 18), Size = new Size(290, 25) };

            // Rent Amount
            Label lblRent = new Label { Text = "ថ្លៃបន្ទប់ / Rent ($)", Location = new Point(labelX, startY + (spacingY * 2)), Size = new Size(135, 18), ForeColor = Color.Gray };
            txtRentAmount = new TextBox { Location = new Point(inputX, startY + (spacingY * 2) + 18), Size = new Size(135, 25), ReadOnly = true, BackColor = Color.FromArgb(240, 240, 240) };

            // Electricity Cost
            Label lblElectric = new Label { Text = "ថ្លៃភ្លើង / Electricity ($)", Location = new Point(labelX + 155, startY + (spacingY * 2)), Size = new Size(135, 18), ForeColor = Color.Gray };
            txtElectricity = new TextBox { Location = new Point(inputX + 155, startY + (spacingY * 2) + 18), Size = new Size(135, 25) };
            txtElectricity.TextChanged += UpdateTotalAmount;

            // Water Cost
            Label lblWater = new Label { Text = "ថ្លៃទឹក / Water ($)", Location = new Point(labelX, startY + (spacingY * 3)), Size = new Size(135, 18), ForeColor = Color.Gray };
            txtWater = new TextBox { Location = new Point(inputX, startY + (spacingY * 3) + 18), Size = new Size(135, 25) };
            txtWater.TextChanged += UpdateTotalAmount;

            // Total Amount
            Label lblTotal = new Label { Text = "សរុបទាំងអស់ / Total Amount ($)", Location = new Point(labelX + 155, startY + (spacingY * 3)), Size = new Size(135, 18), ForeColor = Color.Gray };
            txtTotalAmount = new TextBox { Location = new Point(inputX + 155, startY + (spacingY * 3) + 18), Size = new Size(135, 25), ReadOnly = true, BackColor = Color.FromArgb(230, 245, 240), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };

            // Payment Date
            Label lblDate = new Label { Text = "ថ្ងៃបង់ប្រាក់ / Payment Date", Location = new Point(labelX, startY + (spacingY * 4)), Size = new Size(135, 18), ForeColor = Color.Gray };
            dtpPaymentDate = new DateTimePicker { Location = new Point(inputX, startY + (spacingY * 4) + 18), Size = new Size(135, 25), Format = DateTimePickerFormat.Short };

            // Payment Method
            Label lblMethod = new Label { Text = "វិធីបង់ប្រាក់ / Method", Location = new Point(labelX + 155, startY + (spacingY * 4)), Size = new Size(135, 18), ForeColor = Color.Gray };
            cbPaymentMethod = new ComboBox { Location = new Point(inputX + 155, startY + (spacingY * 4) + 18), Size = new Size(135, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cbPaymentMethod.Items.AddRange(new object[] { "Cash", "ABA Pay", "Wing", "Bank Transfer" });
            cbPaymentMethod.SelectedIndex = 0;

            // Status
            Label lblStatus = new Label { Text = "ស្ថានភាព / Payment Status *", Location = new Point(labelX, startY + (spacingY * 5)), Size = new Size(290, 18), ForeColor = Color.Gray };
            cbStatus = new ComboBox { Location = new Point(inputX, startY + (spacingY * 5) + 18), Size = new Size(290, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cbStatus.Items.AddRange(new object[] { "Unpaid", "Paid" });
            cbStatus.SelectedIndex = 0;

            // Buttons
            btnSave = new Button
            {
                Text = "រក្សាទុកវិក្កយបត្រ / Save Invoice",
                BackColor = Color.FromArgb(26, 188, 156),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Location = new Point(15, 370),
                Size = new Size(290, 35),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnClear = new Button
            {
                Text = " សំអាត / Clear Form",
                BackColor = Color.FromArgb(127, 140, 141),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Location = new Point(15, 415),
                Size = new Size(290, 35),
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (s, e) => ClearForm();

            btnPrint = new Button
            {
                Text = "បោះពុម្ពវិក្កយបត្រ / Print Receipt",
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Location = new Point(15, 460),
                Size = new Size(290, 35),
                Cursor = Cursors.Hand
            };
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += BtnPrint_Click;

            btnDelete = new Button
            {
                Text = " លុប / Delete Invoice",
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Location = new Point(15, 505),
                Size = new Size(290, 35),
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            formPanel.Controls.Add(lblFormTitle);
            formPanel.Controls.Add(txtId);
            formPanel.Controls.Add(lblRental);
            formPanel.Controls.Add(cbRental);
            formPanel.Controls.Add(lblMonth);
            formPanel.Controls.Add(txtBillingMonth);
            formPanel.Controls.Add(lblRent);
            formPanel.Controls.Add(txtRentAmount);
            formPanel.Controls.Add(lblElectric);
            formPanel.Controls.Add(txtElectricity);
            formPanel.Controls.Add(lblWater);
            formPanel.Controls.Add(txtWater);
            formPanel.Controls.Add(lblTotal);
            formPanel.Controls.Add(txtTotalAmount);
            formPanel.Controls.Add(lblDate);
            formPanel.Controls.Add(dtpPaymentDate);
            formPanel.Controls.Add(lblMethod);
            formPanel.Controls.Add(cbPaymentMethod);
            formPanel.Controls.Add(lblStatus);
            formPanel.Controls.Add(cbStatus);
            formPanel.Controls.Add(btnSave);
            formPanel.Controls.Add(btnClear);
            formPanel.Controls.Add(btnPrint);
            formPanel.Controls.Add(btnDelete);

            this.Controls.Add(leftPanel);
            this.Controls.Add(formPanel);
        }

        public void LoadPaymentsAndRentals()
        {
            try
            {
                // 1. Load active rentals to dropdown
                string activeRentalsQuery = @"
                    SELECT r.id, rm.room_number || ' - ' || t.first_name || ' ' || t.last_name as contract, r.monthly_rent
                    FROM rentals r
                    JOIN rooms rm ON r.room_id = rm.id
                    JOIN tenants t ON r.tenant_id = t.id
                    ORDER BY rm.room_number ASC";
                
                dtRentals = DatabaseHelper.ExecuteQuery(activeRentalsQuery);
                cbRental.DataSource = dtRentals;
                cbRental.DisplayMember = "contract";
                cbRental.ValueMember = "id";

                // 2. Load payments grid
                string paymentsQuery = @"
                    SELECT p.id as ""ID"", rm.room_number as ""Room No."", 
                           t.first_name || ' ' || t.last_name as ""Tenant"", 
                           p.billing_month as ""Month"", p.rent_amount as ""Rent ($)"", 
                           p.electricity_cost as ""Power ($)"", p.water_cost as ""Water ($)"", 
                           p.total_amount as ""Total ($)"", p.status as ""Status"", 
                           p.payment_date as ""Pay Date"", p.payment_method as ""Method"", p.rental_id
                    FROM payments p
                    JOIN rentals r ON p.rental_id = r.id
                    JOIN rooms rm ON r.room_id = rm.id
                    JOIN tenants t ON r.tenant_id = t.id
                    ORDER BY p.id DESC";

                DataTable dtPayments = DatabaseHelper.ExecuteQuery(paymentsQuery);
                dgvPayments.DataSource = dtPayments;

                if (dgvPayments.Columns["rental_id"] != null) dgvPayments.Columns["rental_id"].Visible = false;

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading payments: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterPayments()
        {
            try
            {
                string monthVal = txtFilterMonth.Text.Trim();
                string statusVal = cbFilterStatus.SelectedItem.ToString();

                string query = @"
                    SELECT p.id as ""ID"", rm.room_number as ""Room No."", 
                           t.first_name || ' ' || t.last_name as ""Tenant"", 
                           p.billing_month as ""Month"", p.rent_amount as ""Rent ($)"", 
                           p.electricity_cost as ""Power ($)"", p.water_cost as ""Water ($)"", 
                           p.total_amount as ""Total ($)"", p.status as ""Status"", 
                           p.payment_date as ""Pay Date"", p.payment_method as ""Method"", p.rental_id
                    FROM payments p
                    JOIN rentals r ON p.rental_id = r.id
                    JOIN rooms rm ON r.room_id = rm.id
                    JOIN tenants t ON r.tenant_id = t.id
                    WHERE 1=1";

                NpgsqlParameter[] parameters = new NpgsqlParameter[2];
                int paramIndex = 0;

                if (!string.IsNullOrEmpty(monthVal))
                {
                    query += " AND p.billing_month LIKE @month";
                    parameters[paramIndex++] = new NpgsqlParameter("@month", $"%{monthVal}%");
                }

                if (statusVal != "All")
                {
                    query += " AND p.status = @status";
                    parameters[paramIndex++] = new NpgsqlParameter("@status", statusVal);
                }

                query += " ORDER BY p.id DESC";

                NpgsqlParameter[] finalParams = new NpgsqlParameter[paramIndex];
                Array.Copy(parameters, finalParams, paramIndex);

                DataTable dt = DatabaseHelper.ExecuteQuery(query, finalParams);
                dgvPayments.DataSource = dt;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error filtering payments: " + ex.Message);
            }
        }

        private void CbRental_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbRental.SelectedValue != null && cbRental.SelectedValue is int rentalId)
            {
                foreach (DataRow row in dtRentals.Rows)
                {
                    if (Convert.ToInt32(row["id"]) == rentalId)
                    {
                        txtRentAmount.Text = row["monthly_rent"].ToString();
                        UpdateTotalAmount(null, null);
                        break;
                    }
                }
            }
        }

        private void UpdateTotalAmount(object sender, EventArgs e)
        {
            decimal rent = 0;
            decimal electric = 0;
            decimal water = 0;

            decimal.TryParse(txtRentAmount.Text, out rent);
            decimal.TryParse(txtElectricity.Text, out electric);
            decimal.TryParse(txtWater.Text, out water);

            decimal total = rent + electric + water;
            txtTotalAmount.Text = total.ToString("0.00");
        }

        private void DgvPayments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPayments.Rows[e.RowIndex];
                txtId.Text = row.Cells["ID"].Value.ToString();
                
                int rentalId = Convert.ToInt32(row.Cells["rental_id"].Value);
                cbRental.SelectedValue = rentalId;

                txtBillingMonth.Text = row.Cells["Month"].Value.ToString();
                txtRentAmount.Text = row.Cells["Rent ($)"].Value.ToString();
                txtElectricity.Text = row.Cells["Power ($)"].Value.ToString();
                txtWater.Text = row.Cells["Water ($)"].Value.ToString();
                txtTotalAmount.Text = row.Cells["Total ($)"].Value.ToString();

                var payDateVal = row.Cells["Pay Date"].Value;
                if (payDateVal != null && payDateVal != DBNull.Value)
                {
                    dtpPaymentDate.Value = Convert.ToDateTime(payDateVal);
                }
                else
                {
                    dtpPaymentDate.Value = DateTime.Now;
                }

                cbPaymentMethod.SelectedItem = row.Cells["Method"].Value?.ToString() ?? "Cash";
                cbStatus.SelectedItem = row.Cells["Status"].Value.ToString();
            }
        }

        private void ClearForm()
        {
            txtId.Clear();
            if (cbRental.Items.Count > 0) cbRental.SelectedIndex = 0;
            txtBillingMonth.Text = DateTime.Now.ToString("yyyy-MM");
            txtElectricity.Text = "0.00";
            txtWater.Text = "0.00";
            dtpPaymentDate.Value = DateTime.Now;
            cbPaymentMethod.SelectedIndex = 0;
            cbStatus.SelectedIndex = 0; // Unpaid
            UpdateTotalAmount(null, null);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cbRental.SelectedValue == null)
            {
                MessageBox.Show("សូមជ្រើសរើសកិច្ចសន្យាអ្នកជួល! / Please select rental contract!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rentalId = Convert.ToInt32(cbRental.SelectedValue);
            string month = txtBillingMonth.Text.Trim();
            string rentStr = txtRentAmount.Text;
            string elecStr = txtElectricity.Text.Trim();
            string waterStr = txtWater.Text.Trim();
            string totalStr = txtTotalAmount.Text;
            string method = cbPaymentMethod.SelectedItem.ToString();
            string status = cbStatus.SelectedItem.ToString();
            DateTime? payDate = status == "Paid" ? (DateTime?)dtpPaymentDate.Value : null;

            if (string.IsNullOrEmpty(month) || month.Length != 7 || !month.Contains("-"))
            {
                MessageBox.Show("ទម្រង់ខែត្រូវតែជា yyyy-MM (ឧទាហរណ៍: 2026-07)! / Billing month format must be yyyy-MM!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal.TryParse(rentStr, out decimal rent);
            if (!decimal.TryParse(elecStr, out decimal electric) || electric < 0 ||
                !decimal.TryParse(waterStr, out decimal water) || water < 0 ||
                !decimal.TryParse(totalStr, out decimal total))
            {
                MessageBox.Show("ថ្លៃទឹក និងថ្លៃភ្លើងត្រូវតែជាលេខវិជ្ជមាន! / Electricity and Water charges must be positive numbers!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    // CREATE Bill
                    string insertQuery = @"
                        INSERT INTO payments (rental_id, billing_month, electricity_cost, water_cost, rent_amount, total_amount, payment_date, payment_method, status)
                        VALUES (@rentalId, @month, @elec, @water, @rent, @total, @payDate, @method, @status)";

                    NpgsqlParameter[] prs = {
                        new NpgsqlParameter("@rentalId", rentalId),
                        new NpgsqlParameter("@month", month),
                        new NpgsqlParameter("@elec", electric),
                        new NpgsqlParameter("@water", water),
                        new NpgsqlParameter("@rent", rent),
                        new NpgsqlParameter("@total", total),
                        new NpgsqlParameter("@payDate", payDate.HasValue ? (object)payDate.Value : DBNull.Value),
                        new NpgsqlParameter("@method", method),
                        new NpgsqlParameter("@status", status)
                    };

                    DatabaseHelper.ExecuteNonQuery(insertQuery, prs);
                    MessageBox.Show("បានបង្កើតវិក្កយបត្រថ្មីដោយជោគជ័យ! / Invoice generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // UPDATE Bill
                    int id = Convert.ToInt32(txtId.Text);
                    string updateQuery = @"
                        UPDATE payments
                        SET rental_id = @rentalId, billing_month = @month, electricity_cost = @elec, water_cost = @water,
                            rent_amount = @rent, total_amount = @total, payment_date = @payDate, payment_method = @method, status = @status
                        WHERE id = @id";

                    NpgsqlParameter[] prs = {
                        new NpgsqlParameter("@id", id),
                        new NpgsqlParameter("@rentalId", rentalId),
                        new NpgsqlParameter("@month", month),
                        new NpgsqlParameter("@elec", electric),
                        new NpgsqlParameter("@water", water),
                        new NpgsqlParameter("@rent", rent),
                        new NpgsqlParameter("@total", total),
                        new NpgsqlParameter("@payDate", payDate.HasValue ? (object)payDate.Value : DBNull.Value),
                        new NpgsqlParameter("@method", method),
                        new NpgsqlParameter("@status", status)
                    };

                    DatabaseHelper.ExecuteNonQuery(updateQuery, prs);
                    MessageBox.Show("បានកែប្រែព័ត៌មានវិក្កយបត្រជោគជ័យ! / Invoice updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadPaymentsAndRentals();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving invoice: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("សូមជ្រើសរើសវិក្កយបត្រណាមួយដើម្បីលុប! / Please select an invoice to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(txtId.Text);

            var result = MessageBox.Show("តើលោកអ្នកពិតជាចង់លុបវិក្កយបត្រនេះមែនទេ?\nAre you sure you want to delete this invoice?", 
                                         "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM payments WHERE id = @id";
                    DatabaseHelper.ExecuteNonQuery(query, new NpgsqlParameter("@id", id));
                    MessageBox.Show("បានលុបវិក្កយបត្រដោយជោគជ័យ! / Invoice deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPaymentsAndRentals();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting invoice: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("សូមជ្រើសរើសវិក្កយបត្រណាមួយដើម្បីបោះពុម្ព! / Please select an invoice to print!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Generate a beautiful textual layout of the invoice/receipt
            string roomInfo = cbRental.Text;
            string month = txtBillingMonth.Text;
            string rent = txtRentAmount.Text;
            string elec = txtElectricity.Text;
            string water = txtWater.Text;
            string total = txtTotalAmount.Text;
            string method = cbPaymentMethod.SelectedItem.ToString();
            string status = cbStatus.SelectedItem.ToString();
            string payDate = status == "Paid" ? dtpPaymentDate.Value.ToString("yyyy-MM-dd") : "N/A";

            string invoiceText = 
                "===========================================\n" +
                "               វិក្កយបត្របង់ប្រាក់ / INVOICE RECEIPT\n" +
                "===========================================\n" +
                $" កិច្ចសន្យា/Contract: {roomInfo}\n" +
                $" សម្រាប់ខែ/Month   : {month}\n" +
                "-------------------------------------------\n" +
                $" ថ្លៃបន្ទប់/Rent     : ${rent}\n" +
                $" ថ្លៃភ្លើង/Electricity: ${elec}\n" +
                $" ថ្លៃទឹក/Water       : ${water}\n" +
                "-------------------------------------------\n" +
                $" សរុប/TOTAL AMOUNT  : ${total}\n" +
                "-------------------------------------------\n" +
                $" ស្ថានភាព/Status     : {status}\n" +
                $" ថ្ងៃបង់ប្រាក់/Pay Date: {payDate}\n" +
                $" វិធីបង់ប្រាក់/Method  : {method}\n" +
                "===========================================\n" +
                "          សូមអរគុណ! / THANK YOU!\n" +
                "===========================================";

            MessageBox.Show(invoiceText, "បោះពុម្ពវិក្កយបត្រ / Print Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
