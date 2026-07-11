using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace RoomCondoRentalManagement
{
    public class DashboardPanel : UserControl
    {
        private Panel cardRooms;
        private Panel cardOccupied;
        private Panel cardAvailable;
        private Panel cardRevenue;

        private Label lblTotalRoomsVal;
        private Label lblOccupiedRoomsVal;
        private Label lblAvailableRoomsVal;
        private Label lblRevenueVal;

        private Label lblTitleRecent;
        private DataGridView dgvRecentRentals;

        public DashboardPanel()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(960, 610);
            this.BackColor = Color.FromArgb(240, 243, 245);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // FlowLayout for cards
            FlowLayoutPanel cardFlowPanel = new FlowLayoutPanel
            {
                Location = new Point(20, 20),
                Size = new Size(920, 150),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.Transparent
            };

            // 1. Total Rooms Card
            cardRooms = CreateCard("ចំនួនបន្ទប់សរុប\nTotal Rooms", "0", Color.FromArgb(52, 152, 219), out lblTotalRoomsVal);
            // 2. Occupied Rooms Card
            cardOccupied = CreateCard("បន្ទប់មានអ្នកជួល\nOccupied Rooms", "0", Color.FromArgb(230, 126, 34), out lblOccupiedRoomsVal);
            // 3. Available Rooms Card
            cardAvailable = CreateCard("បន្ទប់ទំនេរ\nAvailable Rooms", "0", Color.FromArgb(46, 204, 113), out lblAvailableRoomsVal);
            // 4. Monthly Revenue Card
            cardRevenue = CreateCard("ចំណូលប្រចាំខែ\nMonthly Revenue", "$0.00", Color.FromArgb(26, 188, 156), out lblRevenueVal);

            cardFlowPanel.Controls.Add(cardRooms);
            cardFlowPanel.Controls.Add(cardOccupied);
            cardFlowPanel.Controls.Add(cardAvailable);
            cardFlowPanel.Controls.Add(cardRevenue);

            // Recent Activity Title
            lblTitleRecent = new Label
            {
                Text = "កិច្ចសន្យាថ្មីៗ / Recent Active Rentals",
                Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(20, 190),
                Size = new Size(400, 25)
            };

            // Grid for recent activities
            dgvRecentRentals = new DataGridView
            {
                Location = new Point(20, 225),
                Size = new Size(920, 350),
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

            dgvRecentRentals.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvRecentRentals.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRecentRentals.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dgvRecentRentals.EnableHeadersVisualStyles = false;
            dgvRecentRentals.RowTemplate.Height = 35;

            this.Controls.Add(cardFlowPanel);
            this.Controls.Add(lblTitleRecent);
            this.Controls.Add(dgvRecentRentals);
        }

        private Panel CreateCard(string titleText, string defaultVal, Color colorAccent, out Label valLabel)
        {
            Panel card = new Panel
            {
                Size = new Size(215, 120),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 15, 0)
            };

            // Decorative Accent line on the left side
            Panel accent = new Panel
            {
                Dock = DockStyle.Left,
                Width = 8,
                BackColor = colorAccent
            };
            card.Controls.Add(accent);

            Label title = new Label
            {
                Text = titleText,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(20, 15),
                Size = new Size(185, 40),
                TextAlign = ContentAlignment.TopLeft
            };
            card.Controls.Add(title);

            valLabel = new Label
            {
                Text = defaultVal,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = colorAccent,
                Location = new Point(20, 60),
                Size = new Size(185, 45),
                TextAlign = ContentAlignment.BottomLeft
            };
            card.Controls.Add(valLabel);

            return card;
        }

        public void RefreshDashboardData()
        {
            try
            {
                // Query counts
                object countTotal = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM rooms");
                object countOccupied = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM rooms WHERE status = 'Occupied'");
                object countAvailable = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM rooms WHERE status = 'Available'");

                lblTotalRoomsVal.Text = countTotal != null ? countTotal.ToString() : "0";
                lblOccupiedRoomsVal.Text = countOccupied != null ? countOccupied.ToString() : "0";
                lblAvailableRoomsVal.Text = countAvailable != null ? countAvailable.ToString() : "0";

                // Query current month revenue
                string curMonth = DateTime.Now.ToString("yyyy-MM");
                object sumRev = DatabaseHelper.ExecuteScalar(
                    "SELECT SUM(total_amount) FROM payments WHERE status = 'Paid' AND billing_month = @month",
                    new NpgsqlParameter("@month", curMonth)
                );

                decimal revenue = 0;
                if (sumRev != null && sumRev != DBNull.Value)
                {
                    revenue = Convert.ToDecimal(sumRev);
                }
                lblRevenueVal.Text = $"${revenue:N2}";

                // Load recent active rentals
                string query = @"
                    SELECT r.id as ""ID"", rm.room_number as ""Room No."", rm.room_type as ""Room Type"",
                           t.first_name || ' ' || t.last_name as ""Tenant"", 
                           r.start_date as ""Start Date"", r.end_date as ""End Date"", 
                           r.monthly_rent as ""Rent ($)""
                    FROM rentals r
                    JOIN rooms rm ON r.room_id = rm.id
                    JOIN tenants t ON r.tenant_id = t.id
                    WHERE r.status = 'Active'
                    ORDER BY r.created_at DESC
                    LIMIT 5";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgvRecentRentals.DataSource = dt;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error refreshing dashboard data: " + ex.Message);
            }
        }
    }
}
