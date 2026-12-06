namespace GateCheckInSystem
{
    partial class EntryForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblDbStatus = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbSpecialChars = new System.Windows.Forms.GroupBox();
            this.rbSri = new System.Windows.Forms.RadioButton();
            this.rbGuha = new System.Windows.Forms.RadioButton();
            this.rbNaha = new System.Windows.Forms.RadioButton();
            this.rbYuhu = new System.Windows.Forms.RadioButton();
            this.rbNone = new System.Windows.Forms.RadioButton();
            this.lblLetters = new System.Windows.Forms.Label();
            this.txtLetters = new System.Windows.Forms.TextBox();
            this.lblDigits = new System.Windows.Forms.Label();
            this.txtDigits = new System.Windows.Forms.TextBox();
            this.lblFeedback = new System.Windows.Forms.Label();
            this.btnEnter = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnFind = new System.Windows.Forms.Button();
            this.btnShowMore = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.gbSpecialChars.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.pnlHeader.Controls.Add(this.lblDbStatus);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(524, 75);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblDbStatus
            // 
            this.lblDbStatus.AutoSize = true;
            this.lblDbStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDbStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(197)))), ((int)(((byte)(253)))));
            this.lblDbStatus.Location = new System.Drawing.Point(22, 46);
            this.lblDbStatus.Name = "lblDbStatus";
            this.lblDbStatus.Size = new System.Drawing.Size(119, 15);
            this.lblDbStatus.TabIndex = 1;
            this.lblDbStatus.Text = "Database: Checking...";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(277, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Gate Vehicle Check-in System";
            // 
            // gbSpecialChars
            // 
            this.gbSpecialChars.Controls.Add(this.rbSri);
            this.gbSpecialChars.Controls.Add(this.rbGuha);
            this.gbSpecialChars.Controls.Add(this.rbNaha);
            this.gbSpecialChars.Controls.Add(this.rbYuhu);
            this.gbSpecialChars.Controls.Add(this.rbNone);
            this.gbSpecialChars.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.gbSpecialChars.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.gbSpecialChars.Location = new System.Drawing.Point(25, 95);
            this.gbSpecialChars.Name = "gbSpecialChars";
            this.gbSpecialChars.Size = new System.Drawing.Size(475, 70);
            this.gbSpecialChars.TabIndex = 1;
            this.gbSpecialChars.TabStop = false;
            this.gbSpecialChars.Text = " Sri Lankan Special Categories ";
            // 
            // rbSri
            // 
            this.rbSri.AutoSize = true;
            this.rbSri.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rbSri.Location = new System.Drawing.Point(375, 28);
            this.rbSri.Name = "rbSri";
            this.rbSri.Size = new System.Drawing.Size(46, 21);
            this.rbSri.TabIndex = 4;
            this.rbSri.Text = "ශ්‍රී";
            this.rbSri.UseVisualStyleBackColor = true;
            // 
            // rbGuha
            // 
            this.rbGuha.AutoSize = true;
            this.rbGuha.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rbGuha.Location = new System.Drawing.Point(280, 28);
            this.rbGuha.Name = "rbGuha";
            this.rbGuha.Size = new System.Drawing.Size(47, 21);
            this.rbGuha.TabIndex = 3;
            this.rbGuha.Text = "ගුහ";
            this.rbGuha.UseVisualStyleBackColor = true;
            // 
            // rbNaha
            // 
            this.rbNaha.AutoSize = true;
            this.rbNaha.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rbNaha.Location = new System.Drawing.Point(190, 28);
            this.rbNaha.Name = "rbNaha";
            this.rbNaha.Size = new System.Drawing.Size(50, 21);
            this.rbNaha.TabIndex = 2;
            this.rbNaha.Text = "නාහ";
            this.rbNaha.UseVisualStyleBackColor = true;
            // 
            // rbYuhu
            // 
            this.rbYuhu.AutoSize = true;
            this.rbYuhu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rbYuhu.Location = new System.Drawing.Point(100, 28);
            this.rbYuhu.Name = "rbYuhu";
            this.rbYuhu.Size = new System.Drawing.Size(48, 21);
            this.rbYuhu.TabIndex = 1;
            this.rbYuhu.Text = "යුහ";
            this.rbYuhu.UseVisualStyleBackColor = true;
            // 
            // rbNone
            // 
            this.rbNone.AutoSize = true;
            this.rbNone.Checked = true;
            this.rbNone.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rbNone.Location = new System.Drawing.Point(16, 28);
            this.rbNone.Name = "rbNone";
            this.rbNone.Size = new System.Drawing.Size(58, 21);
            this.rbNone.TabIndex = 0;
            this.rbNone.TabStop = true;
            this.rbNone.Text = "None";
            this.rbNone.UseVisualStyleBackColor = true;
            // 
            // lblLetters
            // 
            this.lblLetters.AutoSize = true;
            this.lblLetters.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLetters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblLetters.Location = new System.Drawing.Point(25, 185);
            this.lblLetters.Name = "lblLetters";
            this.lblLetters.Size = new System.Drawing.Size(147, 15);
            this.lblLetters.TabIndex = 2;
            this.lblLetters.Text = "Letters (e.g. WP ABC / AB):";
            // 
            // txtLetters
            // 
            this.txtLetters.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtLetters.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtLetters.Location = new System.Drawing.Point(25, 206);
            this.txtLetters.Name = "txtLetters";
            this.txtLetters.Size = new System.Drawing.Size(225, 29);
            this.txtLetters.TabIndex = 3;
            // 
            // lblDigits
            // 
            this.lblDigits.AutoSize = true;
            this.lblDigits.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDigits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDigits.Location = new System.Drawing.Point(275, 185);
            this.lblDigits.Name = "lblDigits";
            this.lblDigits.Size = new System.Drawing.Size(96, 15);
            this.lblDigits.TabIndex = 4;
            this.lblDigits.Text = "Digits (e.g. 1234):";
            // 
            // txtDigits
            // 
            this.txtDigits.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtDigits.Location = new System.Drawing.Point(275, 206);
            this.txtDigits.MaxLength = 4;
            this.txtDigits.Name = "txtDigits";
            this.txtDigits.Size = new System.Drawing.Size(225, 29);
            this.txtDigits.TabIndex = 5;
            // 
            // lblFeedback
            // 
            this.lblFeedback.AutoSize = true;
            this.lblFeedback.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblFeedback.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblFeedback.Location = new System.Drawing.Point(25, 255);
            this.lblFeedback.Name = "lblFeedback";
            this.lblFeedback.Size = new System.Drawing.Size(94, 15);
            this.lblFeedback.TabIndex = 6;
            this.lblFeedback.Text = "Ready for input.";
            // 
            // btnEnter
            // 
            this.btnEnter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnEnter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnter.FlatAppearance.BorderSize = 0;
            this.btnEnter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnEnter.ForeColor = System.Drawing.Color.White;
            this.btnEnter.Location = new System.Drawing.Point(25, 295);
            this.btnEnter.Name = "btnEnter";
            this.btnEnter.Size = new System.Drawing.Size(150, 42);
            this.btnEnter.TabIndex = 7;
            this.btnEnter.Text = "Enter (Check-In)";
            this.btnEnter.UseVisualStyleBackColor = false;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(187, 295);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(150, 42);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "Exit (Check-Out)";
            this.btnExit.UseVisualStyleBackColor = false;
            // 
            // btnFind
            // 
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnFind.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFind.FlatAppearance.BorderSize = 0;
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.Location = new System.Drawing.Point(350, 295);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(150, 42);
            this.btnFind.TabIndex = 9;
            this.btnFind.Text = "Find Vehicle";
            this.btnFind.UseVisualStyleBackColor = false;
            // 
            // btnShowMore
            // 
            this.btnShowMore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnShowMore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowMore.FlatAppearance.BorderSize = 0;
            this.btnShowMore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowMore.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnShowMore.ForeColor = System.Drawing.Color.White;
            this.btnShowMore.Location = new System.Drawing.Point(25, 360);
            this.btnShowMore.Name = "btnShowMore";
            this.btnShowMore.Size = new System.Drawing.Size(475, 45);
            this.btnShowMore.TabIndex = 10;
            this.btnShowMore.Text = "Show More Details (Dashboard)";
            this.btnShowMore.UseVisualStyleBackColor = false;
            // 
            // EntryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(524, 435);
            this.Controls.Add(this.btnShowMore);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnEnter);
            this.Controls.Add(this.lblFeedback);
            this.Controls.Add(this.txtDigits);
            this.Controls.Add(this.lblDigits);
            this.Controls.Add(this.txtLetters);
            this.Controls.Add(this.lblLetters);
            this.Controls.Add(this.gbSpecialChars);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "EntryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gate Check-in Record Keeping System";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.gbSpecialChars.ResumeLayout(false);
            this.gbSpecialChars.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblDbStatus;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbSpecialChars;
        private System.Windows.Forms.RadioButton rbSri;
        private System.Windows.Forms.RadioButton rbGuha;
        private System.Windows.Forms.RadioButton rbNaha;
        private System.Windows.Forms.RadioButton rbYuhu;
        private System.Windows.Forms.RadioButton rbNone;
        private System.Windows.Forms.Label lblLetters;
        private System.Windows.Forms.TextBox txtLetters;
        private System.Windows.Forms.Label lblDigits;
        private System.Windows.Forms.TextBox txtDigits;
        private System.Windows.Forms.Label lblFeedback;
        private System.Windows.Forms.Button btnEnter;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Button btnShowMore;
    }
}