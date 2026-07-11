using System;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Npgsql;

namespace RoomCondoRentalManagement
{
    public partial class LoginForm : Form
    {
        // DLL imports for window dragging since FormBorderStyle is None
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private static extern void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private static extern void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        public LoginForm()
        {
            InitializeComponent();
            
            // Wire header panel MouseDown to drag the window
            this.panelHeader.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
                }
            };
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Test connection asynchronously/visually
            CheckDatabaseConnection();
        }

        private void CheckDatabaseConnection()
        {
            lblStatus.Text = "កំពុងភ្ជាប់ទៅកាន់ Database... / Connecting...";
            lblStatus.ForeColor = Color.Orange;

            // Simple check
            string error;
            if (DatabaseHelper.TestConnection(out error))
            {
                lblStatus.Text = "ភ្ជាប់ជោគជ័យ / Connected to Database";
                lblStatus.ForeColor = Color.FromArgb(46, 204, 113); // Green
            }
            else
            {
                lblStatus.Text = $"បរាជ័យ / Connection Failed! (Run schema.sql in pgAdmin first)";
                lblStatus.ForeColor = Color.FromArgb(231, 76, 60); // Red
                MessageBox.Show($"Could not connect to PostgreSQL Database.\nError: {error}\n\nMake sure PostgreSQL is running and you have created 'room_rental_db' and executed 'schema.sql'.", 
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("សូមបំពេញឈ្មោះគណនី និងពាក្យសម្ងាត់! / Please enter username and password!", 
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "SELECT id, username, full_name, role FROM users WHERE username = @username AND password = @password";
                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@username", username),
                    new NpgsqlParameter("@password", password)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    User user = new User
                    {
                        Id = Convert.ToInt32(dt.Rows[0]["id"]),
                        Username = dt.Rows[0]["username"].ToString(),
                        FullName = dt.Rows[0]["full_name"].ToString(),
                        Role = dt.Rows[0]["role"].ToString()
                    };

                    this.Hide();
                    MainForm mainForm = new MainForm(user);
                    mainForm.FormClosed += (s, args) => this.Close(); // close login if mainform is closed
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show("ឈ្មោះគណនី ឬពាក្យសម្ងាត់មិនត្រឹមត្រូវ! / Incorrect username or password!", 
                                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error while logging in: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
