using System.Windows.Forms;
using System.Drawing;
using System;

namespace PPClassPointAddin
{
    partial class QuizSidebar
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblNbChoices;
        private ComboBox cmbNbChoices;
        private CheckBox chkAllowMultiple;
        private CheckBox chkHasCorrectAnswers;
        private Panel panelChoices;
        private Button btnSave;
        private Button btnViewResponses;
        private Label lblQuestionType;
        private ComboBox cmbQuestionType;
        private Panel headerPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblNbChoices = new System.Windows.Forms.Label();
            this.cmbNbChoices = new System.Windows.Forms.ComboBox();
            this.chkAllowMultiple = new System.Windows.Forms.CheckBox();
            this.chkHasCorrectAnswers = new System.Windows.Forms.CheckBox();
            this.lblQuestionType = new System.Windows.Forms.Label();
            this.cmbQuestionType = new System.Windows.Forms.ComboBox();
            this.panelChoices = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnViewResponses = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(83)))), ((int)(((byte)(79)))));
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(343, 80);
            this.headerPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(247, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Configure Your Quiz";
            // 
            // lblNbChoices
            // 
            this.lblNbChoices.AutoSize = true;
            this.lblNbChoices.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNbChoices.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblNbChoices.Location = new System.Drawing.Point(18, 105);
            this.lblNbChoices.Name = "lblNbChoices";
            this.lblNbChoices.Size = new System.Drawing.Size(147, 20);
            this.lblNbChoices.TabIndex = 1;
            this.lblNbChoices.Text = "Number of Choices:";
            // 
            // cmbNbChoices
            // 
            this.cmbNbChoices.BackColor = System.Drawing.Color.White;
            this.cmbNbChoices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNbChoices.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbNbChoices.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.cmbNbChoices.FormattingEnabled = true;
            this.cmbNbChoices.Items.AddRange(new object[] {
            "2",
            "3",
            "4",
            "5",
            "6"});
            this.cmbNbChoices.Location = new System.Drawing.Point(21, 128);
            this.cmbNbChoices.Name = "cmbNbChoices";
            this.cmbNbChoices.Size = new System.Drawing.Size(250, 28);
            this.cmbNbChoices.TabIndex = 2;
            this.cmbNbChoices.SelectedIndexChanged += new System.EventHandler(this.cmbNbChoices_SelectedIndexChanged);
            // 
            // chkAllowMultiple
            // 
            this.chkAllowMultiple.AutoSize = true;
            this.chkAllowMultiple.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkAllowMultiple.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.chkAllowMultiple.Location = new System.Drawing.Point(21, 172);
            this.chkAllowMultiple.Name = "chkAllowMultiple";
            this.chkAllowMultiple.Size = new System.Drawing.Size(247, 24);
            this.chkAllowMultiple.TabIndex = 3;
            this.chkAllowMultiple.Text = "Allow selecting multiple answers";
            this.chkAllowMultiple.UseVisualStyleBackColor = true;
            this.chkAllowMultiple.CheckedChanged += new System.EventHandler(this.chkAllowMultiple_CheckedChanged);
            // 
            // chkHasCorrectAnswers
            // 
            this.chkHasCorrectAnswers.AutoSize = true;
            this.chkHasCorrectAnswers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkHasCorrectAnswers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.chkHasCorrectAnswers.Location = new System.Drawing.Point(21, 202);
            this.chkHasCorrectAnswers.Name = "chkHasCorrectAnswers";
            this.chkHasCorrectAnswers.Size = new System.Drawing.Size(172, 24);
            this.chkHasCorrectAnswers.TabIndex = 4;
            this.chkHasCorrectAnswers.Text = "Has correct answer(s)";
            this.chkHasCorrectAnswers.UseVisualStyleBackColor = true;
            this.chkHasCorrectAnswers.CheckedChanged += new System.EventHandler(this.chkHasCorrectAnswers_CheckedChanged);
            // 
            // lblQuestionType
            // 
            this.lblQuestionType.AutoSize = true;
            this.lblQuestionType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQuestionType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblQuestionType.Location = new System.Drawing.Point(18, 246);
            this.lblQuestionType.Name = "lblQuestionType";
            this.lblQuestionType.Size = new System.Drawing.Size(113, 20);
            this.lblQuestionType.TabIndex = 5;
            this.lblQuestionType.Text = "Question Type:";
            // 
            // cmbQuestionType
            // 
            this.cmbQuestionType.BackColor = System.Drawing.Color.White;
            this.cmbQuestionType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQuestionType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbQuestionType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.cmbQuestionType.FormattingEnabled = true;
            this.cmbQuestionType.Items.AddRange(new object[] {
            "multiple_choice",
            "true_false",
            "short_answer"});
            this.cmbQuestionType.Location = new System.Drawing.Point(21, 269);
            this.cmbQuestionType.Name = "cmbQuestionType";
            this.cmbQuestionType.Size = new System.Drawing.Size(250, 28);
            this.cmbQuestionType.TabIndex = 6;
            this.cmbQuestionType.SelectedIndexChanged += new System.EventHandler(this.cmbQuestionType_SelectedIndexChanged);
            // 
            // panelChoices
            // 
            this.panelChoices.AutoScroll = true;
            this.panelChoices.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelChoices.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelChoices.Location = new System.Drawing.Point(21, 313);
            this.panelChoices.Name = "panelChoices";
            this.panelChoices.Padding = new System.Windows.Forms.Padding(10);
            this.panelChoices.Size = new System.Drawing.Size(250, 120);
            this.panelChoices.TabIndex = 7;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(83)))), ((int)(((byte)(79)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(21, 515);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(250, 40);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save Quiz";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.MouseEnter += new System.EventHandler(this.btnSave_MouseEnter);
            this.btnSave.MouseLeave += new System.EventHandler(this.btnSave_MouseLeave);
            // 
            // btnViewResponses
            // 
            this.btnViewResponses.BackColor = System.Drawing.Color.White;
            this.btnViewResponses.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(83)))), ((int)(((byte)(79)))));
            this.btnViewResponses.FlatAppearance.BorderSize = 2;
            this.btnViewResponses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewResponses.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnViewResponses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(83)))), ((int)(((byte)(79)))));
            this.btnViewResponses.Location = new System.Drawing.Point(21, 570);
            this.btnViewResponses.Name = "btnViewResponses";
            this.btnViewResponses.Size = new System.Drawing.Size(250, 40);
            this.btnViewResponses.TabIndex = 10;
            this.btnViewResponses.Text = "View Live Responses";
            this.btnViewResponses.UseVisualStyleBackColor = false;
            this.btnViewResponses.Visible = false;
            this.btnViewResponses.Click += new System.EventHandler(this.btnViewResponses_Click);
            this.btnViewResponses.MouseEnter += new System.EventHandler(this.btnViewResponses_MouseEnter);
            this.btnViewResponses.MouseLeave += new System.EventHandler(this.btnViewResponses_MouseLeave);
            // 
            // QuizSidebar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnViewResponses);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.panelChoices);
            this.Controls.Add(this.cmbQuestionType);
            this.Controls.Add(this.lblQuestionType);
            this.Controls.Add(this.chkHasCorrectAnswers);
            this.Controls.Add(this.chkAllowMultiple);
            this.Controls.Add(this.cmbNbChoices);
            this.Controls.Add(this.lblNbChoices);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "QuizSidebar";
            this.Size = new System.Drawing.Size(343, 630);
            this.Load += new System.EventHandler(this.QuizSidebar_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void btnSave_MouseEnter(object sender, EventArgs e)
        {
            btnSave.BackColor = System.Drawing.Color.FromArgb(197, 63, 59);
        }

        private void btnSave_MouseLeave(object sender, EventArgs e)
        {
            btnSave.BackColor = System.Drawing.Color.FromArgb(217, 83, 79);
        }

        private void btnViewResponses_MouseEnter(object sender, EventArgs e)
        {
            btnViewResponses.BackColor = System.Drawing.Color.FromArgb(250, 240, 240);
        }

        private void btnViewResponses_MouseLeave(object sender, EventArgs e)
        {
            btnViewResponses.BackColor = System.Drawing.Color.White;
        }
    }
}