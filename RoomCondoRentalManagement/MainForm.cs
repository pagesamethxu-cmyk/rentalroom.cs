using System;
using System.Drawing;
using System.Windows.Forms;

namespace RoomCondoRentalManagement
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        
        // Panels
        private DashboardPanel _dashboardPanel;
        private RoomsPanel _roomsPanel;
        private TenantsPanel _tenantsPanel;
        private RentalsPanel _rentalsPanel;
        private PaymentsPanel _paymentsPanel;

        public MainForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Set User info in header
            lblUserInfo.Text = $" គណនី: {_currentUser.FullName} ({_currentUser.Role})";

            // Initialize all content panels
            _dashboardPanel = new DashboardPanel();
            _roomsPanel = new RoomsPanel();
            _tenantsPanel = new TenantsPanel();
            _rentalsPanel = new RentalsPanel();
            _paymentsPanel = new PaymentsPanel();

            // Set size and anchors, then add to panelContent
            ConfigurePanel(_dashboardPanel);
            ConfigurePanel(_roomsPanel);
            ConfigurePanel(_tenantsPanel);
            ConfigurePanel(_rentalsPanel);
            ConfigurePanel(_paymentsPanel);

            // Default to Dashboard
            ShowPanel(_dashboardPanel, btnDashboard, "ផ្ទាំងគ្រប់គ្រង / Dashboard Dashboard");
        }

        private void ConfigurePanel(UserControl panel)
        {
            panel.Dock = DockStyle.Fill;
            panelContent.Controls.Add(panel);
            panel.Visible = false;
        }

        private void ShowPanel(UserControl panel, Button navButton, string KhmerTitle)
        {
            // Hide all
            _dashboardPanel.Visible = false;
            _roomsPanel.Visible = false;
            _tenantsPanel.Visible = false;
            _rentalsPanel.Visible = false;
            _paymentsPanel.Visible = false;

            // Reset navigation button styling
            ResetNavButtons();

            // Set active panel visible
            panel.Visible = true;
            if (panel is DashboardPanel dbPanel)
            {
                dbPanel.RefreshDashboardData();
            }
            else if (panel is RoomsPanel rPanel)
            {
                rPanel.LoadRooms();
            }
            else if (panel is TenantsPanel tPanel)
            {
                tPanel.LoadTenants();
            }
            else if (panel is RentalsPanel rentPanel)
            {
                rentPanel.LoadRentalsAndAvailableRooms();
            }
            else if (panel is PaymentsPanel pPanel)
            {
                pPanel.LoadPaymentsAndRentals();
            }

            // Style active nav button
            navButton.BackColor = Color.FromArgb(26, 188, 156); // Teal accent
            navButton.ForeColor = Color.White;
            navButton.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);

            // Set active header label
            lblActiveTab.Text = KhmerTitle;
        }

        private void ResetNavButtons()
        {
            Color defaultBg = Color.FromArgb(44, 62, 80); // Dark navy
            Color defaultFg = Color.White;
            Font defaultFont = new Font("Segoe UI", 10.5F, FontStyle.Regular);

            Button[] buttons = { btnDashboard, btnRooms, btnTenants, btnRentals, btnPayments };
            foreach (var btn in buttons)
            {
                btn.BackColor = defaultBg;
                btn.ForeColor = defaultFg;
                btn.Font = defaultFont;
            }
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            if (sender == btnDashboard)
                ShowPanel(_dashboardPanel, btnDashboard, "ផ្ទាំងគ្រប់គ្រង / Dashboard");
            else if (sender == btnRooms)
                ShowPanel(_roomsPanel, btnRooms, "ការគ្រប់គ្រងបន្ទប់ និងខុនដូ / Rooms & Condos");
            else if (sender == btnTenants)
                ShowPanel(_tenantsPanel, btnTenants, "ការគ្រប់គ្រងអ្នកជួល / Tenant Profiles");
            else if (sender == btnRentals)
                ShowPanel(_rentalsPanel, btnRentals, "កិច្ចសន្យាជួលបន្ទប់ / Rental Contracts");
            else if (sender == btnPayments)
                ShowPanel(_paymentsPanel, btnPayments, "ការគ្រប់គ្រងវិក្កយបត្រ / Utility & Rent Payments");
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var dialogResult = MessageBox.Show("តើលោកអ្នកពិតជាចង់ចាកចេញមែនទេ?\nAre you sure you want to log out?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                this.Hide();
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
        }
    }
}
