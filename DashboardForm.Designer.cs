namespace GateCheckInSystem
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnNavSettings = new System.Windows.Forms.Button();
            this.btnNavAnomalies = new System.Windows.Forms.Button();
            this.btnNavInsights = new System.Windows.Forms.Button();
            this.btnNavEntry = new System.Windows.Forms.Button();
            this.btnNavFind = new System.Windows.Forms.Button();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnAddNew = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblDbBadge = new System.Windows.Forms.Label();
            this.lblDashTitle = new System.Windows.Forms.Label();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.gbQuickStats = new System.Windows.Forms.GroupBox();
            this.lstQuickStats = new System.Windows.Forms.ListBox();
            this.gbChart = new System.Windows.Forms.GroupBox();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.gbResults = new System.Windows.Forms.GroupBox();
            this.dgvRecords = new System.Windows.Forms.DataGridView();
            this.pnlBottomRight = new System.Windows.Forms.Panel();
            this.gbFrequent = new System.Windows.Forms.GroupBox();
            this.lstFrequent = new System.Windows.Forms.ListBox();
            this.gbAnomalies = new System.Windows.Forms.GroupBox();
            this.lstAnomalies = new System.Windows.Forms.ListBox();
            this.pnlSidebar.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.gbQuickStats.SuspendLayout();
            this.gbChart.SuspendLayout();
            this.gbResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).BeginInit();
            this.pnlBottomRight.SuspendLayout();
            this.gbFrequent.SuspendLayout();
            this.gbAnomalies.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(72)))), ((int)(((byte)(138)))));
            this.pnlSidebar.Controls.Add(this.btnNavSettings);
            this.pnlSidebar.Controls.Add(this.btnNavAnomalies);
            this.pnlSidebar.Controls.Add(this.btnNavInsights);
            this.pnlSidebar.Controls.Add(this.btnNavEntry);
            this.pnlSidebar.Controls.Add(this.btnNavFind);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(190, 720);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(20, 20);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(102, 30);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = " Gate check-in system";
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(94)))), ((int)(((byte)(168)))));
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(0, 80);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(190, 42);
            this.btnNavDashboard.TabIndex = 1;
            this.btnNavDashboard.Text = "⊞  Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            // 
            // btnNavFind
            // 
            this.btnNavFind.FlatAppearance.BorderSize = 0;
            this.btnNavFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavFind.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavFind.ForeColor = System.Drawing.Color.White;
            this.btnNavFind.Location = new System.Drawing.Point(0, 125);
            this.btnNavFind.Name = "btnNavFind";
            this.btnNavFind.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnNavFind.Size = new System.Drawing.Size(190, 42);
            this.btnNavFind.TabIndex = 2;
            this.btnNavFind.Text = "🔍 Find Records";
            this.btnNavFind.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnNavEntry
            // 
            this.btnNavEntry.FlatAppearance.BorderSize = 0;
            this.btnNavEntry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavEntry.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavEntry.ForeColor = System.Drawing.Color.White;
            this.btnNavEntry.Location = new System.Drawing.Point(0, 170);
            this.btnNavEntry.Name = "btnNavEntry";
            this.btnNavEntry.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnNavEntry.Size = new System.Drawing.Size(190, 42);
            this.btnNavEntry.TabIndex = 3;
            this.btnNavEntry.Text = "📝 Data Entry";
            this.btnNavEntry.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavEntry.Click += new System.EventHandler(this.btnAddNew_Click);
            // 
            // btnNavInsights
            // 
            this.btnNavInsights.FlatAppearance.BorderSize = 0;
            this.btnNavInsights.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavInsights.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavInsights.ForeColor = System.Drawing.Color.White;
            this.btnNavInsights.Location = new System.Drawing.Point(0, 215);
            this.btnNavInsights.Name = "btnNavInsights";
            this.btnNavInsights.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnNavInsights.Size = new System.Drawing.Size(190, 42);
            this.btnNavInsights.TabIndex = 4;
            this.btnNavInsights.Text = "📊 Insights";
            this.btnNavInsights.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnNavAnomalies
            // 
            this.btnNavAnomalies.FlatAppearance.BorderSize = 0;
            this.btnNavAnomalies.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAnomalies.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavAnomalies.ForeColor = System.Drawing.Color.White;
            this.btnNavAnomalies.Location = new System.Drawing.Point(0, 260);
            this.btnNavAnomalies.Name = "btnNavAnomalies";
            this.btnNavAnomalies.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnNavAnomalies.Size = new System.Drawing.Size(190, 42);
            this.btnNavAnomalies.TabIndex = 5;
            this.btnNavAnomalies.Text = "⚠  Anomalies";
            this.btnNavAnomalies.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnNavSettings
            // 
            this.btnNavSettings.FlatAppearance.BorderSize = 0;
            this.btnNavSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSettings.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavSettings.ForeColor = System.Drawing.Color.White;
            this.btnNavSettings.Location = new System.Drawing.Point(0, 305);
            this.btnNavSettings.Name = "btnNavSettings";
            this.btnNavSettings.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnNavSettings.Size = new System.Drawing.Size(190, 42);
            this.btnNavSettings.TabIndex = 6;
            this.btnNavSettings.Text = "⚙  Settings";
            this.btnNavSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(249)))));
            this.pnlTop.Controls.Add(this.btnAddNew);
            this.pnlTop.Controls.Add(this.btnSearch);
            this.pnlTop.Controls.Add(this.txtSearch);
            this.pnlTop.Controls.Add(this.lblDbBadge);
            this.pnlTop.Controls.Add(this.lblDashTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(190, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(994, 70);
            this.pnlTop.TabIndex = 1;
            // 
            // lblDashTitle
            // 
            this.lblDashTitle.AutoSize = true;
            this.lblDashTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblDashTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblDashTitle.Location = new System.Drawing.Point(18, 18);
            this.lblDashTitle.Name = "lblDashTitle";
            this.lblDashTitle.Size = new System.Drawing.Size(296, 32);
            this.lblDashTitle.TabIndex = 0;
            this.lblDashTitle.Text = "Visitor Record Dashboard";
            // 
            // lblDbBadge
            // 
            this.lblDbBadge.AutoSize = true;
            this.lblDbBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.lblDbBadge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDbBadge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDbBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblDbBadge.Location = new System.Drawing.Point(330, 26);
            this.lblDbBadge.Name = "lblDbBadge";
            this.lblDbBadge.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblDbBadge.Size = new System.Drawing.Size(185, 21);
            this.lblDbBadge.TabIndex = 1;
            this.lblDbBadge.Text = "Current Database: Connected";
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(600, 22);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 25);
            this.txtSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(72)))), ((int)(((byte)(138)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(804, 22);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(36, 26);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "🔍";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnAddNew
            // 
            this.btnAddNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnAddNew.FlatAppearance.BorderSize = 0;
            this.btnAddNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNew.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddNew.ForeColor = System.Drawing.Color.White;
            this.btnAddNew.Location = new System.Drawing.Point(852, 21);
            this.btnAddNew.Name = "btnAddNew";
            this.btnAddNew.Size = new System.Drawing.Size(124, 28);
            this.btnAddNew.TabIndex = 4;
            this.btnAddNew.Text = "+ Add New Record";
            this.btnAddNew.UseVisualStyleBackColor = false;
            this.btnAddNew.Click += new System.EventHandler(this.btnAddNew_Click);
            // 
            // tlpMain
            // 
            this.tlpMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(249)))));
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.tlpMain.Controls.Add(this.gbQuickStats, 0, 0);
            this.tlpMain.Controls.Add(this.gbChart, 1, 0);
            this.tlpMain.Controls.Add(this.gbResults, 0, 1);
            this.tlpMain.Controls.Add(this.pnlBottomRight, 1, 1);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(190, 70);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.Padding = new System.Windows.Forms.Padding(15, 5, 15, 15);
            this.tlpMain.RowCount = 2;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpMain.Size = new System.Drawing.Size(994, 650);
            this.tlpMain.TabIndex = 2;
            // 
            // gbQuickStats
            // 
            this.gbQuickStats.BackColor = System.Drawing.Color.White;
            this.gbQuickStats.Controls.Add(this.lstQuickStats);
            this.gbQuickStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbQuickStats.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbQuickStats.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.gbQuickStats.Location = new System.Drawing.Point(18, 8);
            this.gbQuickStats.Name = "gbQuickStats";
            this.gbQuickStats.Padding = new System.Windows.Forms.Padding(10);
            this.gbQuickStats.Size = new System.Drawing.Size(514, 277);
            this.gbQuickStats.TabIndex = 0;
            this.gbQuickStats.TabStop = false;
            this.gbQuickStats.Text = " Quick Stats & \'New Added Numbers\' ";
            // 
            // lstQuickStats
            // 
            this.lstQuickStats.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstQuickStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstQuickStats.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstQuickStats.FormattingEnabled = true;
            this.lstQuickStats.ItemHeight = 28;
            this.lstQuickStats.Location = new System.Drawing.Point(10, 28);
            this.lstQuickStats.Name = "lstQuickStats";
            this.lstQuickStats.Size = new System.Drawing.Size(494, 239);
            this.lstQuickStats.TabIndex = 0;
            // 
            // gbChart
            // 
            this.gbChart.BackColor = System.Drawing.Color.White;
            this.gbChart.Controls.Add(this.pnlChart);
            this.gbChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbChart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbChart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.gbChart.Location = new System.Drawing.Point(538, 8);
            this.gbChart.Name = "gbChart";
            this.gbChart.Padding = new System.Windows.Forms.Padding(10);
            this.gbChart.Size = new System.Drawing.Size(438, 277);
            this.gbChart.TabIndex = 1;
            this.gbChart.TabStop = false;
            this.gbChart.Text = " Busy Hours (Gate Activity Trends) ";
            // 
            // pnlChart
            // 
            this.pnlChart.BackColor = System.Drawing.Color.White;
            this.pnlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChart.Location = new System.Drawing.Point(10, 28);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Size = new System.Drawing.Size(418, 239);
            this.pnlChart.TabIndex = 0;
            this.pnlChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChart_Paint);
            // 
            // gbResults
            // 
            this.gbResults.BackColor = System.Drawing.Color.White;
            this.gbResults.Controls.Add(this.dgvRecords);
            this.gbResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbResults.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbResults.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.gbResults.Location = new System.Drawing.Point(18, 291);
            this.gbResults.Name = "gbResults";
            this.gbResults.Padding = new System.Windows.Forms.Padding(10);
            this.gbResults.Size = new System.Drawing.Size(514, 341);
            this.gbResults.TabIndex = 2;
            this.gbResults.TabStop = false;
            this.gbResults.Text = " Record Find Results ";
            // 
            // dgvRecords
            // 
            this.dgvRecords.AllowUserToAddRows = false;
            this.dgvRecords.AllowUserToDeleteRows = false;
            this.dgvRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecords.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecords.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecords.Location = new System.Drawing.Point(10, 28);
            this.dgvRecords.Name = "dgvRecords";
            this.dgvRecords.ReadOnly = true;
            this.dgvRecords.RowHeadersVisible = false;
            this.dgvRecords.Size = new System.Drawing.Size(494, 303);
            this.dgvRecords.TabIndex = 0;
            // 
            // pnlBottomRight
            // 
            this.pnlBottomRight.Controls.Add(this.gbFrequent);
            this.pnlBottomRight.Controls.Add(this.gbAnomalies);
            this.pnlBottomRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBottomRight.Location = new System.Drawing.Point(538, 291);
            this.pnlBottomRight.Name = "pnlBottomRight";
            this.pnlBottomRight.Size = new System.Drawing.Size(438, 341);
            this.pnlBottomRight.TabIndex = 3;
            // 
            // gbAnomalies
            // 
            this.gbAnomalies.BackColor = System.Drawing.Color.White;
            this.gbAnomalies.Controls.Add(this.lstAnomalies);
            this.gbAnomalies.Dock = System.Windows.Forms.DockStyle.Left;
            this.gbAnomalies.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbAnomalies.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.gbAnomalies.Location = new System.Drawing.Point(0, 0);
            this.gbAnomalies.Name = "gbAnomalies";
            this.gbAnomalies.Padding = new System.Windows.Forms.Padding(8);
            this.gbAnomalies.Size = new System.Drawing.Size(215, 341);
            this.gbAnomalies.TabIndex = 0;
            this.gbAnomalies.TabStop = false;
            this.gbAnomalies.Text = " Insights / Anomalies ";
            // 
            // lstAnomalies
            // 
            this.lstAnomalies.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstAnomalies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstAnomalies.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstAnomalies.FormattingEnabled = true;
            this.lstAnomalies.ItemHeight = 20;
            this.lstAnomalies.Location = new System.Drawing.Point(8, 26);
            this.lstAnomalies.Name = "lstAnomalies";
            this.lstAnomalies.Size = new System.Drawing.Size(199, 307);
            this.lstAnomalies.TabIndex = 0;
            // 
            // gbFrequent
            // 
            this.gbFrequent.BackColor = System.Drawing.Color.White;
            this.gbFrequent.Controls.Add(this.lstFrequent);
            this.gbFrequent.Dock = System.Windows.Forms.DockStyle.Right;
            this.gbFrequent.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbFrequent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.gbFrequent.Location = new System.Drawing.Point(223, 0);
            this.gbFrequent.Name = "gbFrequent";
            this.gbFrequent.Padding = new System.Windows.Forms.Padding(8);
            this.gbFrequent.Size = new System.Drawing.Size(215, 341);
            this.gbFrequent.TabIndex = 1;
            this.gbFrequent.TabStop = false;
            this.gbFrequent.Text = " Frequent Visitors ";
            // 
            // lstFrequent
            // 
            this.lstFrequent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstFrequent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstFrequent.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lstFrequent.FormattingEnabled = true;
            this.lstFrequent.ItemHeight = 22;
            this.lstFrequent.Location = new System.Drawing.Point(8, 26);
            this.lstFrequent.Name = "lstFrequent";
            this.lstFrequent.Size = new System.Drawing.Size(199, 307);
            this.lstFrequent.TabIndex = 0;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 720);
            this.Controls.Add(this.tlpMain);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Record Keeper Dashboard";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tlpMain.ResumeLayout(false);
            this.gbQuickStats.ResumeLayout(false);
            this.gbChart.ResumeLayout(false);
            this.gbResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).EndInit();
            this.pnlBottomRight.ResumeLayout(false);
            this.gbFrequent.ResumeLayout(false);
            this.gbAnomalies.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavFind;
        private System.Windows.Forms.Button btnNavEntry;
        private System.Windows.Forms.Button btnNavInsights;
        private System.Windows.Forms.Button btnNavAnomalies;
        private System.Windows.Forms.Button btnNavSettings;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblDashTitle;
        private System.Windows.Forms.Label lblDbBadge;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnAddNew;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.GroupBox gbQuickStats;
        private System.Windows.Forms.ListBox lstQuickStats;
        private System.Windows.Forms.GroupBox gbChart;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.GroupBox gbResults;
        private System.Windows.Forms.DataGridView dgvRecords;
        private System.Windows.Forms.Panel pnlBottomRight;
        private System.Windows.Forms.GroupBox gbAnomalies;
        private System.Windows.Forms.ListBox lstAnomalies;
        private System.Windows.Forms.GroupBox gbFrequent;
        private System.Windows.Forms.ListBox lstFrequent;
    }
}