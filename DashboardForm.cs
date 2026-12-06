using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace GateCheckInSystem
{
    public partial class DashboardForm : Form
    {
        private Dictionary<int, int> hourlyCounts = new Dictionary<int, int>();

        public DashboardForm()
        {
            InitializeComponent();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData(string searchFilter = "")
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DatabaseHelper.dbConnString))
                {
                    conn.Open();

                    string tableQuery = string.IsNullOrEmpty(searchFilter)
                        ? "SELECT id AS 'ID', vehicle_number AS 'Vehicle Number', movement_type AS 'Type', DATE_FORMAT(timestamp, '%Y-%m-%d %h:%i %p') AS 'Timestamp', status AS 'Status' FROM vehicle_records ORDER BY id DESC LIMIT 50"
                        : "SELECT id AS 'ID', vehicle_number AS 'Vehicle Number', movement_type AS 'Type', DATE_FORMAT(timestamp, '%Y-%m-%d %h:%i %p') AS 'Timestamp', status AS 'Status' FROM vehicle_records WHERE vehicle_number LIKE @search ORDER BY id DESC";

                    using (MySqlCommand cmd = new MySqlCommand(tableQuery, conn))
                    {
                        if (!string.IsNullOrEmpty(searchFilter))
                            cmd.Parameters.AddWithValue("@search", $"%{searchFilter}%");

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvRecords.DataSource = dt;
                    }

                    lstQuickStats.Items.Clear();
                    string statsQuery = "SELECT id, vehicle_number, timestamp FROM vehicle_records ORDER BY id DESC LIMIT 4";
                    using (MySqlCommand cmd = new MySqlCommand(statsQuery, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32("id");
                            string vNum = reader.GetString("vehicle_number");
                            DateTime ts = reader.GetDateTime("timestamp");
                            lstQuickStats.Items.Add($"✔ Record #{id:D4} - {vNum}   ({ts:MMM dd, HH:mm})");
                        }
                    }

                    hourlyCounts.Clear();
                    for (int h = 8; h <= 19; h++) hourlyCounts[h] = 0;

                    string chartQuery = "SELECT HOUR(timestamp) AS hr, COUNT(*) AS cnt FROM vehicle_records GROUP BY hr";
                    using (MySqlCommand cmd = new MySqlCommand(chartQuery, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int hr = reader.GetInt32("hr");
                            int cnt = reader.GetInt32("cnt");
                            if (hourlyCounts.ContainsKey(hr)) hourlyCounts[hr] = cnt;
                        }
                    }
                    pnlChart.Invalidate();

                    lstAnomalies.Items.Clear();
                    string anomQuery = @"
                        SELECT vehicle_number, COUNT(*) AS cnt 
                        FROM vehicle_records 
                        WHERE timestamp >= NOW() - INTERVAL 1 HOUR 
                        GROUP BY vehicle_number 
                        HAVING cnt > 2";
                    using (MySqlCommand cmd = new MySqlCommand(anomQuery, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lstAnomalies.Items.Add($"⚠ {reader.GetString("vehicle_number")} ({reader.GetInt32("cnt")}x / hr)");
                        }
                    }
                    if (lstAnomalies.Items.Count == 0)
                        lstAnomalies.Items.Add("• No rapid entry anomalies");

                    string uniqueQuery = "SELECT COUNT(DISTINCT vehicle_number) FROM vehicle_records WHERE DATE(timestamp) = CURDATE()";
                    using (MySqlCommand cmd = new MySqlCommand(uniqueQuery, conn))
                    {
                        object res = cmd.ExecuteScalar();
                        lstAnomalies.Items.Add($"• Distinct today: {res ?? 0}");
                    }

                    lstFrequent.Items.Clear();
                    string freqQuery = "SELECT vehicle_number, COUNT(*) AS visits FROM vehicle_records GROUP BY vehicle_number ORDER BY visits DESC LIMIT 5";
                    using (MySqlCommand cmd = new MySqlCommand(freqQuery, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lstFrequent.Items.Add($"{reader.GetString("vehicle_number")}  —  {reader.GetInt32("visits")} visits");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard data:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            if (hourlyCounts.Count == 0) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int width = pnlChart.Width;
            int height = pnlChart.Height;
            int marginBottom = 25;
            int marginTop = 15;
            int chartHeight = height - marginBottom - marginTop;

            int maxVal = Math.Max(1, hourlyCounts.Values.Max());
            int barCount = hourlyCounts.Count;
            int slotWidth = width / barCount;
            int barWidth = Math.Max(10, slotWidth - 10);

            using (Brush barBrush = new SolidBrush(Color.FromArgb(29, 78, 216)))
            using (Brush textBrush = new SolidBrush(Color.FromArgb(71, 85, 105)))
            using (Font labelFont = new Font("Segoe UI", 7.5F))
            {
                int i = 0;
                foreach (var kvp in hourlyCounts)
                {
                    int barHeight = (int)((double)kvp.Value / maxVal * chartHeight);
                    int x = i * slotWidth + (slotWidth - barWidth) / 2;
                    int y = marginTop + (chartHeight - barHeight);

                    g.FillRectangle(barBrush, x, y, barWidth, barHeight);

                    string hrLabel = kvp.Key < 12 ? $"{kvp.Key}A" : (kvp.Key == 12 ? "12P" : $"{kvp.Key - 12}P");
                    g.DrawString(hrLabel, labelFont, textBrush, x, height - marginBottom + 4);

                    i++;
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadDashboardData(txtSearch.Text.Trim());
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}