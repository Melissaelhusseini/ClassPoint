
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Http;
using System.Windows.Forms;

namespace PPClassPointAddin
{
    public partial class ResponseViewerForm : Form
    {
        private static readonly HttpClient client = new HttpClient();
        private int runId;
        private string classCode;
        private Timer updateTimer;
        private Timer displayTimer;
        private Timer animationTimer;
        private JObject currentStats;
        private int maxCount = 1;
        private bool hasResponses = false;

        private int lastResponseCount = -1;
        private int lastUniqueStudents = -1;
        private string lastQuestionText = "";
        private bool isViewOnlyMode = false;
        private int slideId = 0;

        private DateTime? quizStartTime = null;
        private int elapsedSeconds = 0;
        private bool isQuizRunning = false;
        private bool useBackendTime = true;

        private bool showCorrectAnswer = false;
        private List<ChartBar> chartBars = new List<ChartBar>();

        private Color[] rainbowColors = new Color[]
        {
            Color.FromArgb(102, 126, 234),  // Blue
            Color.FromArgb(255, 152, 0),    // Orange
            Color.FromArgb(156, 39, 176),   // Purple
            Color.FromArgb(0, 150, 136),    // Teal
            Color.FromArgb(233, 30, 99),    // Pink
            Color.FromArgb(76, 175, 80),    // Green
            Color.FromArgb(255, 193, 7),    // Amber
            Color.FromArgb(244, 67, 54)     // Red
        };

        private class ChartBar
        {
            public Rectangle Bounds { get; set; }
            public string Label { get; set; }
            public string Text { get; set; }
            public int Count { get; set; }
            public bool IsCorrect { get; set; }
            public List<string> StudentNames { get; set; }
            public Color Color { get; set; }
        }

        public ResponseViewerForm(int runId, string classCode, bool viewOnlyMode = false, int slideId = 0)
        {
            InitializeComponent();
            this.runId = runId;
            this.classCode = classCode;
            this.isViewOnlyMode = viewOnlyMode;
            this.slideId = slideId;

            // Set class code text - this is the key fix!
            this.lblClassCode.Text = $"Class: {classCode}";
            this.BackColor = Color.FromArgb(245, 247, 250);

            pnlChart.MouseClick += PnlChart_MouseClick;

            // Setup spinner paint event
            pictureBoxSpinner.Paint += PictureBoxSpinner_Paint;
        }

        private void ResponseViewerForm_Load(object sender, EventArgs e)
        {
            InitializeTimers();

            // Ensure class code is visible
            if (!string.IsNullOrEmpty(classCode))
            {
                lblClassCode.Text = $"Class: {classCode}";
                lblClassCode.Visible = true;
            }

            if (isViewOnlyMode)
            {
                SetupViewOnlyMode();
            }
            else
            {
                SetupLiveMode();
            }

            _ = UpdateResponses();
        }

        private void InitializeTimers()
        {
            updateTimer?.Stop();
            displayTimer?.Stop();
            animationTimer?.Stop();

            updateTimer?.Dispose();
            displayTimer?.Dispose();
            animationTimer?.Dispose();

            if (pnlLoading != null && pnlLoading.Controls.Count > 0)
            {
                animationTimer = new Timer { Interval = 50 };
                animationTimer.Tick += AnimationTimer_Tick;
                animationTimer.Start();
            }
        }

        private void SetupViewOnlyMode()
        {
            this.Text = "Quiz Results - ClassPoint";
            btnCloseSubmission.Text = "Run Again";
            btnCloseSubmission.BackColor = Color.FromArgb(76, 175, 80);
            btnCloseSubmission.Enabled = true;
            isQuizRunning = false;

            updateTimer = new Timer { Interval = 3000 };
            updateTimer.Tick += UpdateTimer_Tick;
            updateTimer.Start();

            displayTimer = null;
        }

        private void SetupLiveMode()
        {
            this.Text = "Quiz Responses - ClassPoint";
            btnCloseSubmission.Text = "Close Submission";
            btnCloseSubmission.BackColor = Color.FromArgb(244, 67, 54);
            isQuizRunning = true;
            useBackendTime = true;

            updateTimer = new Timer { Interval = 2000 };
            updateTimer.Tick += UpdateTimer_Tick;
            updateTimer.Start();

            displayTimer = new Timer { Interval = 1000 };
            displayTimer.Tick += DisplayTimer_Tick;
            displayTimer.Start();
        }

        private void DisplayTimer_Tick(object sender, EventArgs e)
        {
            if (isQuizRunning && quizStartTime.HasValue && !useBackendTime)
            {
                TimeSpan elapsed = DateTime.Now - quizStartTime.Value;
                elapsedSeconds = (int)elapsed.TotalSeconds;

                if (elapsedSeconds < 0) elapsedSeconds = 0;

                UpdateTimerDisplay();
            }
        }

        private void UpdateTimerDisplay()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(UpdateTimerDisplay));
                return;
            }

            int minutes = elapsedSeconds / 60;
            int seconds = elapsedSeconds % 60;

            string statusText = isQuizRunning ? "" : " (CLOSED)";
            lblTimer.Text = $"Time: {minutes}:{seconds:D2}{statusText}";
        }

        private async void UpdateTimer_Tick(object sender, EventArgs e)
        {
            await UpdateResponses();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if (pnlLoading != null && pnlLoading.Visible && !IsDisposed)
            {
                pictureBoxSpinner.Invalidate();
            }
        }

        private void PnlChart_MouseClick(object sender, MouseEventArgs e)
        {
            foreach (var bar in chartBars)
            {
                if (bar.Bounds.Contains(e.Location))
                {
                    ShowStudentsForChoice(bar);
                    break;
                }
            }
        }

        private void ShowStudentsForChoice(ChartBar bar)
        {
            if (bar.StudentNames == null || bar.StudentNames.Count == 0)
            {
                MessageBox.Show($"No students selected {bar.Label}. {bar.Text}",
                    "No Responses",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            string studentList = string.Join("\n", bar.StudentNames.Select((name, index) => $"{index + 1}. {name}"));

            MessageBox.Show(
                $"Students who selected:\n\n{bar.Label}. {bar.Text}\n\n" +
                $"Total: {bar.Count} student{(bar.Count != 1 ? "s" : "")}\n\n" +
                $"{studentList}",
                $"Choice {bar.Label} - Student List",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnShowCorrectAnswer_Click(object sender, EventArgs e)
        {
            showCorrectAnswer = !showCorrectAnswer;

            if (showCorrectAnswer)
            {
                btnShowCorrectAnswer.Text = "Hide Correct Answer";
                btnShowCorrectAnswer.BackColor = Color.FromArgb(156, 39, 176);
            }
            else
            {
                btnShowCorrectAnswer.Text = "Show Correct Answer";
                btnShowCorrectAnswer.BackColor = Color.FromArgb(102, 126, 234);
            }

            pnlChart.Invalidate();
        }

        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            DrawChart(e.Graphics);
        }

        private void DrawChart(Graphics graphics)
        {
            graphics.Clear(Color.White);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            if (currentStats == null || currentStats["chart_data"] == null)
            {
                return;
            }

            var chartData = currentStats["chart_data"] as JArray;
            if (chartData == null || chartData.Count == 0)
            {
                return;
            }

            int totalResponses = currentStats["total_responses"]?.Value<int>() ?? 0;
            if (totalResponses == 0)
            {
                return;
            }

            bool hasCorrectAnswers = chartData.Any(item => item["is_correct"]?.Value<bool>() ?? false);

            if (hasCorrectAnswers && !btnShowCorrectAnswer.Visible)
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() => {
                        btnShowCorrectAnswer.Visible = true;
                    }));
                }
                else
                {
                    btnShowCorrectAnswer.Visible = true;
                }
            }

            // Professional chart rendering
            int padding = 40;
            int barWidth = 60;
            int spacing = 30;
            int chartHeight = pnlChart.Height - 120;
            int chartBottom = pnlChart.Height - 70;

            var labelFont = new Font("Segoe UI", 11, FontStyle.Bold);
            var countFont = new Font("Segoe UI", 14, FontStyle.Bold);
            var percentFont = new Font("Segoe UI", 9, FontStyle.Regular);
            var textFont = new Font("Segoe UI", 8, FontStyle.Regular);
            var textBrush = new SolidBrush(Color.FromArgb(51, 51, 51));
            var grayBrush = new SolidBrush(Color.FromArgb(150, 150, 150));

            int totalWidth = chartData.Count * (barWidth + spacing) - spacing;
            int startX = (pnlChart.Width - totalWidth) / 2;

            chartBars.Clear();

            // Draw title
            var titleFont = new Font("Segoe UI", 12, FontStyle.Bold);
            graphics.DrawString("Response Distribution", titleFont, textBrush, 20, 15);

            for (int i = 0; i < chartData.Count; i++)
            {
                var item = chartData[i];
                string label = item["label"]?.Value<string>() ?? "";
                string text = item["text"]?.Value<string>() ?? "";
                int count = item["count"]?.Value<int>() ?? 0;
                double percentage = item["percentage"]?.Value<double>() ?? 0;
                bool isCorrect = item["is_correct"]?.Value<bool>() ?? false;

                int x = startX + i * (barWidth + spacing);

                int barHeight = maxCount > 0 ? (int)((double)count / maxCount * chartHeight) : 0;
                int barY = chartBottom - barHeight;

                Color barColor = rainbowColors[i % rainbowColors.Length];

                var studentNames = GetStudentNamesForChoice(item["label"]?.Value<string>());

                chartBars.Add(new ChartBar
                {
                    Bounds = new Rectangle(x, barY, barWidth, barHeight),
                    Label = label,
                    Text = text,
                    Count = count,
                    IsCorrect = isCorrect,
                    StudentNames = studentNames,
                    Color = barColor
                });

                DrawRoundedBar(graphics, x, barY, barWidth, barHeight, barColor);

                if (isCorrect && showCorrectAnswer)
                {
                    // NEW: Draw checkmark ON the bar itself in the middle
                    DrawCorrectCheckmarkOnBar(graphics, x, barY, barWidth, barHeight);
                }

                string countText = count.ToString();
                var countSize = graphics.MeasureString(countText, countFont);
                graphics.DrawString(countText, countFont, textBrush,
                    x + (barWidth - countSize.Width) / 2, barY - 28);

                string percentText = $"{percentage:F1}%";
                var percentSize = graphics.MeasureString(percentText, percentFont);
                graphics.DrawString(percentText, percentFont, grayBrush,
                    x + (barWidth - percentSize.Width) / 2, barY - 12);

                DrawLabelCircle(graphics, x, chartBottom, barWidth, label, barColor);

                if (!string.IsNullOrEmpty(text))
                {
                    var truncatedText = text.Length > 15 ? text.Substring(0, 15) + "..." : text;
                    var textSize = graphics.MeasureString(truncatedText, textFont);
                    graphics.DrawString(truncatedText, textFont, grayBrush,
                        x + (barWidth - textSize.Width) / 2, chartBottom + 35);
                }
            }
        }

        private void DrawCorrectCheckmarkOnBar(Graphics g, int x, int barY, int barWidth, int barHeight)
        {
            if (barHeight < 30) return; // Don't draw checkmark if bar is too small

            int checkSize = Math.Min(30, barHeight - 10); // Adjust size based on bar height
            int checkX = x + (barWidth - checkSize) / 2;

            // Position checkmark in the middle of the bar vertically
            int checkY = barY + (barHeight - checkSize) / 2;

            // Draw green background circle
            using (var greenBrush = new SolidBrush(Color.FromArgb(76, 175, 80)))
            {
                g.FillEllipse(greenBrush, checkX, checkY, checkSize, checkSize);
            }

            // Draw white checkmark
            using (var whitePen = new Pen(Color.White, 3))
            {
                whitePen.StartCap = LineCap.Round;
                whitePen.EndCap = LineCap.Round;

                // Adjust checkmark size based on the circle size
                int offset = checkSize / 4;
                g.DrawLine(whitePen,
                    checkX + offset, checkY + checkSize / 2,
                    checkX + checkSize / 2, checkY + checkSize - offset);
                g.DrawLine(whitePen,
                    checkX + checkSize / 2, checkY + checkSize - offset,
                    checkX + checkSize - offset, checkY + offset);
            }
        }

        private List<string> GetStudentNamesForChoice(string choiceLabel)
        {
            var studentNames = new List<string>();

            if (currentStats == null) return studentNames;

            var chartData = currentStats["chart_data"] as JArray;
            if (chartData == null) return studentNames;

            var choiceData = chartData.FirstOrDefault(item =>
                item["label"]?.Value<string>() == choiceLabel);

            if (choiceData != null && choiceData["student_names"] != null)
            {
                var names = choiceData["student_names"] as JArray;
                if (names != null)
                {
                    studentNames = names.Select(n => n.Value<string>()).ToList();
                }
            }

            return studentNames;
        }

        private void DrawRoundedBar(Graphics g, int x, int y, int width, int height, Color color)
        {
            if (height <= 0) return;

            int radius = 8;
            var rect = new Rectangle(x, y, width, height);

            var darkColor = Color.FromArgb(255,
                Math.Max(0, color.R - 30),
                Math.Max(0, color.G - 30),
                Math.Max(0, color.B - 30));

            var gradientBrush = new LinearGradientBrush(
                rect, color, darkColor,
                LinearGradientMode.Vertical
            );

            var path = new GraphicsPath();
            path.AddArc(x, y, radius, radius, 180, 90);
            path.AddArc(x + width - radius, y, radius, radius, 270, 90);
            path.AddLine(x + width, y + radius, x + width, y + height);
            path.AddLine(x + width, y + height, x, y + height);
            path.AddLine(x, y + height, x, y + radius);

            g.FillPath(gradientBrush, path);

            using (var borderPen = new Pen(Color.FromArgb(50, 0, 0, 0), 1))
            {
                g.DrawPath(borderPen, path);
            }
        }

        private void DrawLabelCircle(Graphics g, int x, int chartBottom, int barWidth, string label, Color color)
        {
            int circleSize = 35;
            int circleX = x + (barWidth - circleSize) / 2;
            int circleY = chartBottom + 5;

            using (var shadowBrush = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
            {
                g.FillEllipse(shadowBrush, circleX + 2, circleY + 2, circleSize, circleSize);
            }

            using (var circleBrush = new SolidBrush(color))
            {
                g.FillEllipse(circleBrush, circleX, circleY, circleSize, circleSize);
            }

            var labelFont = new Font("Segoe UI", 14, FontStyle.Bold);
            var labelSize = g.MeasureString(label, labelFont);
            using (var whiteBrush = new SolidBrush(Color.White))
            {
                g.DrawString(label, labelFont, whiteBrush,
                    circleX + (circleSize - labelSize.Width) / 2,
                    circleY + (circleSize - labelSize.Height) / 2);
            }
        }

        private void PictureBoxSpinner_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var centerX = pictureBoxSpinner.Width / 2;
            var centerY = pictureBoxSpinner.Height / 2;
            var radius = 25;

            using (var pen = new Pen(Color.FromArgb(102, 126, 234), 4))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                var angle = (DateTime.Now.Millisecond / 1000.0) * 360;
                g.DrawArc(pen, centerX - radius, centerY - radius, radius * 2, radius * 2,
                    (float)angle, 270);
            }
        }

        private async void btnCloseSubmission_Click(object sender, EventArgs e)
        {
            if (isViewOnlyMode)
            {
                await RunQuizAgain();
            }
            else
            {
                await CloseQuizSubmission();
            }
        }

        private async System.Threading.Tasks.Task CloseQuizSubmission()
        {
            try
            {
                var response = await client.PostAsync($"http://127.0.0.1:5000/api/quiz/deactivate/{runId}", null);
                if (response.IsSuccessStatusCode)
                {
                    if (this.InvokeRequired)
                    {
                        this.Invoke(new Action(() => UpdateUIAfterClose()));
                    }
                    else
                    {
                        UpdateUIAfterClose();
                    }
                }
            }
            catch (Exception ex)
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() => MessageBox.Show($"Error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)));
                }
                else
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateUIAfterClose()
        {
            updateTimer?.Stop();
            displayTimer?.Stop();
            isQuizRunning = false;
            useBackendTime = true;

            UpdateUIForClosedQuiz();

            MessageBox.Show("Quiz closed. Students can no longer submit answers.",
                "Quiz Closed", MessageBoxButtons.OK, MessageBoxIcon.Information);

            isViewOnlyMode = true;

            if (updateTimer != null)
            {
                updateTimer.Interval = 3000;
                updateTimer.Start();
            }
        }

        private async System.Threading.Tasks.Task RunQuizAgain()
        {
            try
            {
                var result = MessageBox.Show(
                    "Start this quiz again?\n\nThis will create a new quiz session. Previous results will be saved.",
                    "Run Quiz Again", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result != DialogResult.Yes) return;

                var payload = new { slide_id = this.slideId, class_code = this.classCode };
                var jsonPayload = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                var content = new System.Net.Http.StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");

                var response = await client.PostAsync("http://127.0.0.1:5000/api/quiz/start_run", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var newRunData = Newtonsoft.Json.Linq.JObject.Parse(json);
                    int newRunId = newRunData["run_id"]?.Value<int>() ?? 0;

                    if (newRunId > 0)
                    {
                        if (this.InvokeRequired)
                        {
                            this.Invoke(new Action(() => UpdateUIForNewRun(newRunId)));
                        }
                        else
                        {
                            UpdateUIForNewRun(newRunId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() => MessageBox.Show($"Error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)));
                }
                else
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateUIForNewRun(int newRunId)
        {
            MessageBox.Show("New quiz session started!\n\nStudents can now submit answers.",
                "Quiz Started", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.runId = newRunId;
            this.isViewOnlyMode = false;
            this.isQuizRunning = true;
            this.lastResponseCount = -1;
            this.lastUniqueStudents = -1;
            this.hasResponses = false;
            this.showCorrectAnswer = false;
            this.useBackendTime = true;

            InitializeTimers();
            SetupLiveMode();

            btnCloseSubmission.Text = "Close Submission";
            btnCloseSubmission.BackColor = Color.FromArgb(244, 67, 54);
            btnShowCorrectAnswer.Visible = false;
            this.Text = "Quiz Responses - ClassPoint";

            pnlLoading.Visible = true;
            pnlChart.Visible = false;
            lblResponseCount.Text = "0 Responses";
            lblStudentCount.Text = "0 students";
            lblTimer.Text = "Time: 0:00";

            _ = UpdateResponses();
        }

        private async System.Threading.Tasks.Task UpdateResponses()
        {
            try
            {
                var response = await client.GetAsync($"http://127.0.0.1:5000/api/quiz/run_live_stats/{runId}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var newStats = JObject.Parse(result);

                    if (this.InvokeRequired)
                    {
                        this.Invoke(new Action(() => ProcessStatsUpdate(newStats)));
                    }
                    else
                    {
                        ProcessStatsUpdate(newStats);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Update error: {ex.Message}");
            }
        }

        private void ProcessStatsUpdate(JObject newStats)
        {
            int totalResponses = newStats["total_responses"]?.Value<int>() ?? 0;
            int uniqueStudents = newStats["unique_students"]?.Value<int>() ?? 0;
            bool nowHasResponses = newStats["has_responses"]?.Value<bool>() ?? false;
            string status = newStats["status"]?.Value<string>() ?? "open";

            if (newStats["elapsed_seconds"] != null)
            {
                int backendElapsed = newStats["elapsed_seconds"].Value<int>();
                elapsedSeconds = backendElapsed;

                if (status.ToLower() == "closed" && isQuizRunning)
                {
                    isQuizRunning = false;
                    displayTimer?.Stop();
                    useBackendTime = true;

                    if (this.InvokeRequired)
                    {
                        this.Invoke(new Action(UpdateUIForClosedQuiz));
                    }
                    else
                    {
                        UpdateUIForClosedQuiz();
                    }
                }

                UpdateTimerDisplay();
            }

            if (totalResponses != lastResponseCount)
            {
                lastResponseCount = totalResponses;
                lblResponseCount.Text = $"{totalResponses} Response{(totalResponses != 1 ? "s" : "")}";
            }

            if (uniqueStudents != lastUniqueStudents)
            {
                lastUniqueStudents = uniqueStudents;
                lblStudentCount.Text = $"{uniqueStudents} student{(uniqueStudents != 1 ? "s" : "")}";
            }

            string questionText = newStats["question_text"]?.Value<string>() ?? "";
            if (string.IsNullOrEmpty(lastQuestionText) || lastQuestionText != questionText)
            {
                lastQuestionText = questionText;
                lblQuestionText.Text = questionText;
            }

            if (!hasResponses && nowHasResponses)
            {
                hasResponses = true;
                pnlLoading.Visible = false;
                pnlChart.Visible = true;
            }

            bool dataChanged = false;
            if (currentStats == null)
            {
                dataChanged = true;
            }
            else
            {
                int oldTotal = currentStats["total_responses"]?.Value<int>() ?? 0;
                if (oldTotal != totalResponses)
                {
                    dataChanged = true;
                }
            }

            if (dataChanged)
            {
                currentStats = newStats;

                var chartData = currentStats["chart_data"] as JArray;
                if (chartData != null && chartData.Count > 0)
                {
                    maxCount = chartData.Max(item => item["count"]?.Value<int>() ?? 0);
                    if (maxCount == 0) maxCount = 1;
                }

                if (pnlChart.Visible)
                {
                    pnlChart.Invalidate();
                }
            }
        }

        private void UpdateUIForClosedQuiz()
        {
            btnCloseSubmission.Text = "Run Again";
            btnCloseSubmission.BackColor = Color.FromArgb(76, 175, 80);
            this.Text = "Quiz Results - ClassPoint";

            UpdateTimerDisplay();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                updateTimer?.Stop();
                displayTimer?.Stop();
                animationTimer?.Stop();

                updateTimer?.Dispose();
                displayTimer?.Dispose();
                animationTimer?.Dispose();

                updateTimer = null;
                displayTimer = null;
                animationTimer = null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error during form closing: {ex.Message}");
            }

            base.OnFormClosing(e);
        }

        private void lblClassCode_Click(object sender, EventArgs e)
        {

        }
    }
}