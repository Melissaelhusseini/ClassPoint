using Microsoft.Office.Tools;
using Microsoft.Office.Tools.Ribbon;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using Office = Microsoft.Office.Core;
using PowerPoint = Microsoft.Office.Interop.PowerPoint;

namespace PPClassPointAddin
{
    public partial class ClassPointRibbon : RibbonBase
    {
        // Class-level fields
        private int loggedInTeacherId = 0;
        private string loggedInTeacherFullName = "";
        private string currentClassCode = "";
        private int currentClassId = 0;
        private CustomTaskPane quizTaskPane;

        private void ClassPointRibbon_Load(object sender, RibbonUIEventArgs e)
        {
            // Initial state before login
            bttnSignIn.Visible = true;
            btnCopyClassCode.Visible = false;
            lblUserInfo.Visible = false;
            bttnStartClass.Visible = false;
            bttnCloseClass.Visible = false;
            quizGrp.Visible = false;
            bttnAddQuiz.Enabled = false;
        }

        private void bttnSignIn_Click(object sender, RibbonControlEventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            var result = loginForm.ShowDialog();

            if (result == DialogResult.OK)
            {
                // Store teacher info
                loggedInTeacherId = loginForm.UserId;
                loggedInTeacherFullName = loginForm.UserFullName;

                // Update UI
                lblUserInfo.Label = $"👤 {loggedInTeacherFullName}";
                lblUserInfo.Visible = true;

                // Show Start Class button
                bttnStartClass.Visible = true;

                // Show quiz group and enable Add Quiz button
                quizGrp.Visible = true;
                bttnAddQuiz.Enabled = true;

                // Hide Sign In button
                bttnSignIn.Visible = false;
            }
        }

        private void bttnStartClass_Click(object sender, RibbonControlEventArgs e)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var content = new StringContent(JsonConvert.SerializeObject(new { teacher_id = loggedInTeacherId }), Encoding.UTF8, "application/json");
                    var response = client.PostAsync("http://127.0.0.1:5000/api/class/start", content).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var json = response.Content.ReadAsStringAsync().Result;
                        using (JsonDocument doc = JsonDocument.Parse(json))
                        {
                            currentClassCode = doc.RootElement.GetProperty("class_code").GetString();
                            currentClassId = doc.RootElement.GetProperty("class_id").GetInt32();
                        }

                        // Update UI
                        bttnStartClass.Visible = false;
                        bttnCloseClass.Visible = true;
                        lblUserInfo.Label = $"👤 {loggedInTeacherFullName}";
                        lblUserInfo.Visible = true;

                        // Show copy button
                        btnCopyClassCode.Label = $"Class Code: {currentClassCode}";
                        btnCopyClassCode.Visible = true;

                        // Attach click event to copy code
                        btnCopyClassCode.Click += (s, ev) =>
                        {
                            if (!string.IsNullOrEmpty(currentClassCode))
                            {
                                Clipboard.SetText(currentClassCode);
                                MessageBox.Show($"Class Code {currentClassCode} copied to clipboard!", "Copied",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        };
                    }
                    else
                    {
                        MessageBox.Show("Failed to start class");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void bttnCloseClass_Click(object sender, RibbonControlEventArgs e)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var content = new StringContent(JsonConvert.SerializeObject(new { class_id = currentClassId }), Encoding.UTF8, "application/json");
                    var response = client.PostAsync("http://127.0.0.1:5000/api/class/close", content).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        // Reset class info
                        currentClassCode = "";
                        currentClassId = 0;

                        // Update UI: show teacher fullname + Start Class button
                        bttnCloseClass.Visible = false;
                        bttnStartClass.Visible = true;
                        btnCopyClassCode.Visible = false;
                        lblUserInfo.Label = $"👤 {loggedInTeacherFullName}";
                    }
                    else
                    {
                        MessageBox.Show("Failed to close class");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void bttnAddQuiz_Click(object sender, RibbonControlEventArgs e)
        {
            if (quizTaskPane == null)
            {
                QuizSidebar sidebar = new QuizSidebar();
                sidebar.QuizSaved += Sidebar_QuizSaved;

                quizTaskPane = Globals.ThisAddIn.CustomTaskPanes.Add(sidebar, "Interactive Quiz");
                quizTaskPane.Width = 320;
                quizTaskPane.Visible = true;
            }
            else
            {
                quizTaskPane.Visible = !quizTaskPane.Visible;
            }
        }

        private void Sidebar_QuizSaved(object sender, EventArgs e)
        {
            QuizSidebar sidebar = sender as QuizSidebar;
            if (sidebar == null) return;

            // ✅ Check if class is active
            if (currentClassId == 0 || string.IsNullOrEmpty(currentClassCode))
            {
                MessageBox.Show("⚠️ Please start a class first!",
                    "No Active Class", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var client = new HttpClient())
                {
                    var choices = sidebar.GetChoices();
                    var payload = new
                    {
                        class_id = currentClassId,
                        slide_number = sidebar.SlideNumber,
                        question_text = sidebar.QuestionText,
                        question_type = sidebar.QuestionType,
                        num_choices = sidebar.NbChoices,
                        allow_multiple = sidebar.AllowMultiple,
                        has_correct_answer = sidebar.HasCorrectAnswers,
                        correct_choices = sidebar.CorrectChoices,
                        choices = choices
                    };

                    var content = new StringContent(
                        JsonConvert.SerializeObject(payload),
                        Encoding.UTF8,
                        "application/json"
                    );

                    var response = client.PostAsync(
                        "http://127.0.0.1:5000/api/slides/add",
                        content
                    ).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var json = response.Content.ReadAsStringAsync().Result;
                        using (JsonDocument doc = JsonDocument.Parse(json))
                        {
                            int slideId = doc.RootElement.GetProperty("slide_id").GetInt32();

                            // ✅ Store slide_id in current slide
                            var currentSlide = Globals.ThisAddIn.Application.ActiveWindow.View.Slide;
                            currentSlide.Tags.Add("SlideId", slideId.ToString());

                            // ✅ Pass info back to sidebar so it can show View Responses button
                            sidebar.SetSavedSlideInfo(slideId, currentClassCode);

                            // ✅ Add quiz button WITH HYPERLINK (this makes it clickable)
                            AddQuizButtonWithHyperlink(currentSlide, slideId);

                            MessageBox.Show($"✅ Quiz slide saved!\nSlide ID: {slideId}\n\n" +
                                           "Click the LARGE BLUE button during presentation to start the quiz.",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("❌ Failed to save slide.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ WORKING METHOD: Add quiz button with hyperlink
        // ✅ WORKING METHOD: Add quiz button with reliable hyperlink
        // ✅ WORKING METHOD: Add quiz button with reliable hyperlink
        private void AddQuizButtonWithHyperlink(PowerPoint.Slide slide, int slideId)
        {
            try
            {
                // Create LARGE prominent button
                PowerPoint.Shape button = slide.Shapes.AddShape(
                    Office.MsoAutoShapeType.msoShapeRoundedRectangle,
                    50, 50, 200, 80  // Large size for easy clicking
                );

                // Button styling - VERY VISIBLE
                button.TextFrame.TextRange.Text = "🎯 START QUIZ";
                button.TextFrame.TextRange.Font.Name = "Segoe UI";
                button.TextFrame.TextRange.Font.Size = 18;  // Large font
                button.TextFrame.TextRange.Font.Bold = Office.MsoTriState.msoTrue;
                button.TextFrame.TextRange.Font.Color.RGB = System.Drawing.Color.White.ToArgb();
                button.TextFrame.HorizontalAnchor = Office.MsoHorizontalAnchor.msoAnchorCenter;
                button.TextFrame.VerticalAnchor = Office.MsoVerticalAnchor.msoAnchorMiddle;

                // Bright orange color for high visibility
                button.Fill.ForeColor.RGB = System.Drawing.Color.FromArgb(255, 140, 0).ToArgb(); // Orange
                button.Fill.Solid();
                button.Line.ForeColor.RGB = System.Drawing.Color.FromArgb(205, 110, 0).ToArgb(); // Darker orange
                button.Line.Weight = 3f;

                // Prominent shadow
                button.Shadow.Visible = Office.MsoTriState.msoTrue;
                button.Shadow.OffsetX = 4;
                button.Shadow.OffsetY = 4;
                button.Shadow.Blur = 8;
                button.Shadow.Transparency = 0.3f;

                // ✅ Store metadata in tags
                button.Tags.Add("IsQuiz", "true");
                button.Tags.Add("SlideId", slideId.ToString());
                button.Tags.Add("ClassCode", currentClassCode);

                // ✅ CRITICAL: Add hyperlink to make it clickable in slideshow
                // Use a simple hyperlink that points to the same slide
                button.ActionSettings[PowerPoint.PpMouseActivation.ppMouseClick].Action =
                    PowerPoint.PpActionType.ppActionHyperlink;
                button.ActionSettings[PowerPoint.PpMouseActivation.ppMouseClick].Hyperlink.SubAddress = $"{slide.SlideIndex}";

                System.Diagnostics.Debug.WriteLine($"✅ CLICKABLE QUIZ BUTTON CREATED: Slide {slide.SlideIndex}, ID {slideId}");
                System.Diagnostics.Debug.WriteLine($"🎯 Button position: Left={button.Left}, Top={button.Top}, Width={button.Width}, Height={button.Height}");
                System.Diagnostics.Debug.WriteLine($"🔗 Hyperlink action set: {button.ActionSettings[PowerPoint.PpMouseActivation.ppMouseClick].Action}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating button: {ex.Message}");
            }
        }

        private void Application_SlideShowNextSlide(PowerPoint.SlideShowWindow Wn)
        {
            // Not used - handled in ThisAddIn
        }
    }
}