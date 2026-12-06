using GateCheckInSystem;
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GateCheckInSystem
{
    public partial class EntryForm : Form
    {
        public EntryForm()
        {
            InitializeComponent();

            this.Load += EntryForm_Load;

            rbNone.CheckedChanged += SpecialChar_CheckedChanged;
            rbYuhu.CheckedChanged += SpecialChar_CheckedChanged;
            rbNaha.CheckedChanged += SpecialChar_CheckedChanged;
            rbGuha.CheckedChanged += SpecialChar_CheckedChanged;
            rbSri.CheckedChanged += SpecialChar_CheckedChanged;

            txtLetters.TextChanged += TxtLetters_TextChanged;

            btnEnter.Click += (s, e) => ProcessMovement("IN");
            btnExit.Click += (s, e) => ProcessMovement("OUT");
            btnFind.Click += BtnFind_Click;
            btnShowMore.Click += BtnShowMore_Click;
        }

        private void EntryForm_Load(object sender, EventArgs e)
        {
            CheckDatabaseConnection();
        }

        private void CheckDatabaseConnection()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DatabaseHelper.dbConnString))
                {
                    conn.Open();
                    lblDbStatus.Text = "Database: Connected to vehicle_numbers (XAMPP)";
                    lblDbStatus.ForeColor = Color.FromArgb(134, 239, 172);
                }
            }
            catch
            {
                lblDbStatus.Text = "Database: Disconnected (Check XAMPP MySQL)";
                lblDbStatus.ForeColor = Color.FromArgb(252, 165, 165);
            }
        }

        private void SpecialChar_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb == null || !rb.Checked) return;

            if (rb == rbNone)
            {
                txtLetters.Enabled = true;
                lblFeedback.Text = "Special character unselected. Letter entry enabled.";
                lblFeedback.ForeColor = Color.FromArgb(100, 116, 139);
            }
            else
            {
                txtLetters.Text = string.Empty;
                txtLetters.Enabled = false;
                lblFeedback.Text = $"Selected special code: {rb.Text} (Letters disabled)";
                lblFeedback.ForeColor = Color.FromArgb(2, 132, 199);
            }
        }

        private void TxtLetters_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtLetters.Text) && !rbNone.Checked)
            {
                rbNone.Checked = true;
                lblFeedback.Text = "Letter field filled: Radio selection cleared.";
                lblFeedback.ForeColor = Color.FromArgb(100, 116, 139);
            }
        }

        private string GetSelectedSpecialChar()
        {
            if (rbYuhu.Checked) return "යුහ";
            if (rbNaha.Checked) return "නාහ";
            if (rbGuha.Checked) return "ගුහ";
            if (rbSri.Checked) return "ශ්‍රී";
            return string.Empty;
        }

        private bool TryAssembleVehicleNumber(out string fullNumber, out string error)
        {
            fullNumber = string.Empty;
            error = string.Empty;

            string specialChar = GetSelectedSpecialChar();
            string letters = txtLetters.Text.Trim().ToUpper();
            string digits = txtDigits.Text.Trim();

            if (!string.IsNullOrEmpty(specialChar) && !string.IsNullOrEmpty(letters))
            {
                error = "Not a valid input: Cannot have both letters and special characters.";
                return false;
            }

            string prefix = !string.IsNullOrEmpty(specialChar) ? specialChar : letters;

            if (string.IsNullOrEmpty(prefix))
            {
                error = "Not a valid input: Please enter letters or select a special character.";
                return false;
            }

            if (string.IsNullOrEmpty(digits))
            {
                error = "Not a valid input: Digits field cannot be empty.";
                return false;
            }

            if (!digits.All(char.IsDigit))
            {
                error = "Not a valid input: Digits must contain numbers only.";
                return false;
            }

            fullNumber = $"{prefix} {digits}";
            return true;
        }

        private void ProcessMovement(string movementType)
        {
            if (!TryAssembleVehicleNumber(out string fullNumber, out string err))
            {
                lblFeedback.Text = err;
                lblFeedback.ForeColor = Color.FromArgb(220, 38, 38);
                MessageBox.Show(err, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DatabaseHelper.dbConnString))
                {
                    conn.Open();
                    string query = "INSERT INTO vehicle_records (vehicle_number, movement_type, timestamp, status) VALUES (@vNum, @mType, @ts, @status)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@vNum", fullNumber);
                        cmd.Parameters.AddWithValue("@mType", movementType);
                        cmd.Parameters.AddWithValue("@ts", DateTime.Now);
                        cmd.Parameters.AddWithValue("@status", "Success");
                        cmd.ExecuteNonQuery();
                    }
                }

                lblFeedback.Text = $"Success: {fullNumber} logged as {movementType}.";
                lblFeedback.ForeColor = Color.FromArgb(22, 163, 74);
                MessageBox.Show($"Vehicle {fullNumber} successfully recorded ({movementType})!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                rbNone.Checked = true;
                txtLetters.Enabled = true;
                txtLetters.Clear();
                txtDigits.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to record vehicle:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnFind_Click(object sender, EventArgs e)
        {
            if (!TryAssembleVehicleNumber(out string fullNumber, out string err))
            {
                lblFeedback.Text = err;
                lblFeedback.ForeColor = Color.FromArgb(220, 38, 38);
                MessageBox.Show(err, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DatabaseHelper.dbConnString))
                {
                    conn.Open();
                    string query = "SELECT movement_type, timestamp, status FROM vehicle_records WHERE vehicle_number = @vNum ORDER BY timestamp DESC LIMIT 5";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@vNum", fullNumber);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            StringBuilder history = new StringBuilder();
                            int count = 0;

                            while (reader.Read())
                            {
                                count++;
                                string mType = reader.GetString("movement_type");
                                DateTime ts = reader.GetDateTime("timestamp");
                                string status = reader.GetString("status");
                                history.AppendLine($"• {mType} at {ts:yyyy-MM-dd hh:mm tt} ({status})");
                            }

                            if (count > 0)
                            {
                                lblFeedback.Text = $"Found recent record(s) for {fullNumber}.";
                                lblFeedback.ForeColor = Color.FromArgb(22, 163, 74);
                                MessageBox.Show($"Recent records for {fullNumber}:\n\n{history}", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                lblFeedback.Text = "No relevant data found.";
                                lblFeedback.ForeColor = Color.FromArgb(220, 38, 38);
                                MessageBox.Show($"No relevant data found for '{fullNumber}'.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnShowMore_Click(object sender, EventArgs e)
        {
            using (DashboardForm dashboard = new DashboardForm())
            {
                dashboard.ShowDialog();
            }
        }
    }
}