using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace PPClassPointAddin
{
    partial class ResponseViewerForm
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
            this.lblResponseCount = new System.Windows.Forms.Label();
            this.btnCloseSubmission = new System.Windows.Forms.Button();
            this.btnShowCorrectAnswer = new System.Windows.Forms.Button();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.lblClassCode = new System.Windows.Forms.Label();
            this.lblQuestionText = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblStudentCount = new System.Windows.Forms.Label();
            this.lblTimer = new System.Windows.Forms.Label();
            this.pnlLoading = new System.Windows.Forms.Panel();
            this.lblLoadingMessage = new System.Windows.Forms.Label();
            this.pictureBoxSpinner = new System.Windows.Forms.PictureBox();
            this.pnlHeader.SuspendLayout();
            this.pnlLoading.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSpinner)).BeginInit();
            this.SuspendLayout();
            // 
            // lblResponseCount
            // 
            this.lblResponseCount.AutoSize = true;
            this.lblResponseCount.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResponseCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblResponseCount.Location = new System.Drawing.Point(40, 25);
            this.lblResponseCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblResponseCount.Name = "lblResponseCount";
            this.lblResponseCount.Size = new System.Drawing.Size(296, 62);
            this.lblResponseCount.TabIndex = 0;
            this.lblResponseCount.Text = "0 Responses";
            // 
            // btnCloseSubmission
            // 
            this.btnCloseSubmission.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCloseSubmission.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnCloseSubmission.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCloseSubmission.FlatAppearance.BorderSize = 0;
            this.btnCloseSubmission.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseSubmission.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCloseSubmission.ForeColor = System.Drawing.Color.White;
            this.btnCloseSubmission.Location = new System.Drawing.Point(742, 648);
            this.btnCloseSubmission.Margin = new System.Windows.Forms.Padding(4);
            this.btnCloseSubmission.Name = "btnCloseSubmission";
            this.btnCloseSubmission.Size = new System.Drawing.Size(220, 54);
            this.btnCloseSubmission.TabIndex = 2;
            this.btnCloseSubmission.Text = "Close Submission";
            this.btnCloseSubmission.UseVisualStyleBackColor = false;
            this.btnCloseSubmission.Click += new System.EventHandler(this.btnCloseSubmission_Click);
            // 
            // btnShowCorrectAnswer
            // 
            this.btnShowCorrectAnswer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnShowCorrectAnswer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnShowCorrectAnswer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowCorrectAnswer.FlatAppearance.BorderSize = 0;
            this.btnShowCorrectAnswer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowCorrectAnswer.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowCorrectAnswer.ForeColor = System.Drawing.Color.White;
            this.btnShowCorrectAnswer.Location = new System.Drawing.Point(40, 648);
            this.btnShowCorrectAnswer.Margin = new System.Windows.Forms.Padding(4);
            this.btnShowCorrectAnswer.Name = "btnShowCorrectAnswer";
            this.btnShowCorrectAnswer.Size = new System.Drawing.Size(260, 54);
            this.btnShowCorrectAnswer.TabIndex = 9;
            this.btnShowCorrectAnswer.Text = "Show Correct Answer";
            this.btnShowCorrectAnswer.UseVisualStyleBackColor = false;
            this.btnShowCorrectAnswer.Visible = false;
            this.btnShowCorrectAnswer.Click += new System.EventHandler(this.btnShowCorrectAnswer_Click);
            // 
            // pnlChart
            // 
            this.pnlChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlChart.BackColor = System.Drawing.Color.White;
            this.pnlChart.Location = new System.Drawing.Point(40, 235);
            this.pnlChart.Margin = new System.Windows.Forms.Padding(4);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Size = new System.Drawing.Size(922, 390);
            this.pnlChart.TabIndex = 4;
            this.pnlChart.Visible = false;
            this.pnlChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChart_Paint);
            // 
            // lblClassCode
            // 
            this.lblClassCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblClassCode.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClassCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(126)))), ((int)(((byte)(234)))));
            this.lblClassCode.Location = new System.Drawing.Point(600, 31);
            this.lblClassCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblClassCode.Name = "lblClassCode";
            this.lblClassCode.Size = new System.Drawing.Size(307, 37);
            this.lblClassCode.TabIndex = 5;
            this.lblClassCode.Text = "Class: ABC123";
            this.lblClassCode.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblClassCode.Click += new System.EventHandler(this.lblClassCode_Click);
            // 
            // lblQuestionText
            // 
            this.lblQuestionText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(255)))));
            this.lblQuestionText.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblQuestionText.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestionText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblQuestionText.Location = new System.Drawing.Point(0, 135);
            this.lblQuestionText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQuestionText.Name = "lblQuestionText";
            this.lblQuestionText.Padding = new System.Windows.Forms.Padding(33, 18, 33, 18);
            this.lblQuestionText.Size = new System.Drawing.Size(1002, 95);
            this.lblQuestionText.TabIndex = 7;
            this.lblQuestionText.Text = "Question will appear here";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblStudentCount);
            this.pnlHeader.Controls.Add(this.lblResponseCount);
            this.pnlHeader.Controls.Add(this.lblTimer);
            this.pnlHeader.Controls.Add(this.lblClassCode);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1002, 135);
            this.pnlHeader.TabIndex = 6;
            // 
            // lblStudentCount
            // 
            this.lblStudentCount.AutoSize = true;
            this.lblStudentCount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblStudentCount.Location = new System.Drawing.Point(320, 55);
            this.lblStudentCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStudentCount.Name = "lblStudentCount";
            this.lblStudentCount.Size = new System.Drawing.Size(98, 25);
            this.lblStudentCount.TabIndex = 6;
            this.lblStudentCount.Text = "0 students";
            // 
            // lblTimer
            // 
            this.lblTimer.AutoSize = true;
            this.lblTimer.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTimer.Location = new System.Drawing.Point(44, 95);
            this.lblTimer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(96, 25);
            this.lblTimer.TabIndex = 1;
            this.lblTimer.Text = "Time: 0:00";
            // 
            // pnlLoading
            // 
            this.pnlLoading.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLoading.BackColor = System.Drawing.Color.White;
            this.pnlLoading.Controls.Add(this.lblLoadingMessage);
            this.pnlLoading.Controls.Add(this.pictureBoxSpinner);
            this.pnlLoading.Location = new System.Drawing.Point(40, 235);
            this.pnlLoading.Margin = new System.Windows.Forms.Padding(4);
            this.pnlLoading.Name = "pnlLoading";
            this.pnlLoading.Size = new System.Drawing.Size(922, 390);
            this.pnlLoading.TabIndex = 8;
            // 
            // lblLoadingMessage
            // 
            this.lblLoadingMessage.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblLoadingMessage.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoadingMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblLoadingMessage.Location = new System.Drawing.Point(180, 240);
            this.lblLoadingMessage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLoadingMessage.Name = "lblLoadingMessage";
            this.lblLoadingMessage.Size = new System.Drawing.Size(562, 75);
            this.lblLoadingMessage.TabIndex = 1;
            this.lblLoadingMessage.Text = "Waiting for first response...\r\nChart will appear automatically";
            this.lblLoadingMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBoxSpinner
            // 
            this.pictureBoxSpinner.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pictureBoxSpinner.Location = new System.Drawing.Point(414, 135);
            this.pictureBoxSpinner.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBoxSpinner.Name = "pictureBoxSpinner";
            this.pictureBoxSpinner.Size = new System.Drawing.Size(95, 90);
            this.pictureBoxSpinner.TabIndex = 0;
            this.pictureBoxSpinner.TabStop = false;
            // 
            // ResponseViewerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1002, 730);
            this.Controls.Add(this.btnShowCorrectAnswer);
            this.Controls.Add(this.pnlLoading);
            this.Controls.Add(this.lblQuestionText);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlChart);
            this.Controls.Add(this.btnCloseSubmission);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1020, 777);
            this.Name = "ResponseViewerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quiz Responses - ClassPoint";
            this.Load += new System.EventHandler(this.ResponseViewerForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlLoading.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSpinner)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblResponseCount;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Button btnCloseSubmission;
        private System.Windows.Forms.Button btnShowCorrectAnswer;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.Label lblClassCode;
        private System.Windows.Forms.Label lblQuestionText;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblStudentCount;
        private System.Windows.Forms.Panel pnlLoading;
        private System.Windows.Forms.Label lblLoadingMessage;
        private System.Windows.Forms.PictureBox pictureBoxSpinner;
    }
}