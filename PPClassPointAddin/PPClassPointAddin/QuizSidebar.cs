using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using PowerPoint = Microsoft.Office.Interop.PowerPoint;

namespace PPClassPointAddin
{
    public partial class QuizSidebar : System.Windows.Forms.UserControl
    {
        public int NbChoices { get; private set; }
        public bool AllowMultiple { get; private set; }
        public bool HasCorrectAnswers { get; private set; }
        public string CorrectChoices { get; private set; }
        public string QuestionType { get; private set; } = "multiple_choice";

        public string QuestionText { get; set; }
        public int SlideNumber { get; set; }
        public int ClassId { get; set; }

        // ✅ ADD THESE NEW PROPERTIES
        private int savedSlideId = 0;
        private string currentClassCode = "";

        private List<CheckBox> correctAnswerChecks = new List<CheckBox>();
        public event EventHandler QuizSaved;

        public QuizSidebar()
        {
            InitializeComponent();
        }

        // ✅ Internal class for editable choices
        private class Choice
        {
            public string label { get; set; }
            public string text { get; set; }
            public bool is_correct { get; set; }
        }

        private void QuizSidebar_Load(object sender, EventArgs e)
        {
            cmbNbChoices.SelectedIndex = 2; // default 4
            GenerateChoiceSelectors(4);
        }

        private void cmbNbChoices_SelectedIndexChanged(object sender, EventArgs e)
        {
            int nb = int.Parse(cmbNbChoices.SelectedItem.ToString());
            GenerateChoiceSelectors(nb);
        }

        private void chkAllowMultiple_CheckedChanged(object sender, EventArgs e)
        {
            AllowMultiple = chkAllowMultiple.Checked;
        }

        private void chkHasCorrectAnswers_CheckedChanged(object sender, EventArgs e)
        {
            HasCorrectAnswers = chkHasCorrectAnswers.Checked;
            int nb = int.Parse(cmbNbChoices.SelectedItem.ToString());
            GenerateChoiceSelectors(nb);
        }

        private void GenerateChoiceSelectors(int count)
        {
            panelChoices.Controls.Clear();
            correctAnswerChecks.Clear();
            bool showCorrect = chkHasCorrectAnswers.Checked;

            // ✅ Calculate dynamic height based on number of choices
            int itemHeight = 35; // Height per choice item (increased from 30 for more spacing)
            int padding = 20; // Top and bottom padding combined
            int calculatedHeight = (count * itemHeight) + padding;

            // Set minimum and maximum heights
            int minHeight = 120;
            int maxHeight = 250;
            int newHeight = Math.Max(minHeight, Math.Min(calculatedHeight, maxHeight));

            panelChoices.Height = newHeight;

            // ✅ Adjust positions of controls below panelChoices
            int yOffset = panelChoices.Bottom + 22; // 22px gap after panel
            btnSave.Top = yOffset;
            btnViewResponses.Top = btnSave.Bottom + 15; // 15px gap between buttons

            for (int i = 0; i < count; i++)
            {
                Label lbl = new Label
                {
                    Text = $"{(char)('A' + i)}.",
                    Left = 10, // ✅ Respects panel padding
                    Top = (i * itemHeight) + 10, // ✅ 10px top padding + spacing
                    AutoSize = true,
                    Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(217, 83, 79)
                };

                CheckBox chk = new CheckBox
                {
                    Left = 35, // ✅ More space from label
                    Top = (i * itemHeight) + 8, // ✅ Aligned with label
                    Width = 195, // ✅ Adjusted width for padding
                    Text = showCorrect ? "Correct Answer" : "",
                    Enabled = showCorrect,
                    Font = new System.Drawing.Font("Segoe UI", 9F),
                    ForeColor = System.Drawing.Color.FromArgb(60, 60, 60)
                };

                panelChoices.Controls.Add(lbl);
                panelChoices.Controls.Add(chk);
                correctAnswerChecks.Add(chk);
            }
        }

        private async void btnViewResponses_Click(object sender, EventArgs e)
        {
            if (savedSlideId == 0)
            {
                MessageBox.Show("Please save the quiz first!", "Not Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Get the most recent run for this slide
                using (var client = new System.Net.Http.HttpClient())
                {
                    var response = await client.GetAsync(
                        $"http://127.0.0.1:5000/api/quiz/get_latest_run/{savedSlideId}"
                    );

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var result = Newtonsoft.Json.Linq.JObject.Parse(json);

                        int runId = result["run_id"]?.Value<int>() ?? 0;

                        if (runId > 0)
                        {
                            // ✅ Open response viewer in VIEW-ONLY mode
                            ResponseViewerForm viewer = new ResponseViewerForm(
                                runId,
                                currentClassCode,
                                viewOnlyMode: true,  // ✅ Enable view-only mode
                                slideId: savedSlideId  // ✅ Pass slide ID for "Run Again"
                            );
                            viewer.ShowDialog();
                        }
                        else
                        {
                            MessageBox.Show("No quiz run found. Start the quiz first!",
                                "No Run Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void PreFillSlideInfo(string questionText, int slideNumber)
        {
            this.QuestionText = questionText;
            this.SlideNumber = slideNumber;
        }

        public object[] GetChoices()
        {
            int expected = panelChoices.Controls.OfType<CheckBox>().Count();
            try
            {
                var extracted = ExtractChoicesFromSlide(expected);

                // ✅ Now we can safely assign since Choice is mutable
                for (int i = 0; i < extracted.Count && i < correctAnswerChecks.Count; i++)
                {
                    extracted[i].is_correct = HasCorrectAnswers && correctAnswerChecks[i].Checked;
                }

                return extracted.Cast<object>().ToArray();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error extracting choices from slide: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var fallback = new List<object>();
                for (int i = 0; i < expected; i++)
                {
                    fallback.Add(new Choice { label = ((char)('A' + i)).ToString(), text = "", is_correct = false });
                }
                return fallback.ToArray();
            }
        }

        private List<Choice> ExtractChoicesFromSlide(int count)
        {
            var results = new List<Choice>();
            PowerPoint.Slide slide = null;
            try
            {
                slide = Globals.ThisAddIn.Application.ActiveWindow.View.Slide;
            }
            catch
            {
                throw new InvalidOperationException("No active slide available.");
            }

            if (slide == null)
                throw new InvalidOperationException("No active slide available.");

            PowerPoint.Shape candidate = null;
            int bestParagraphMatch = 0;

            foreach (PowerPoint.Shape shape in slide.Shapes)
            {
                try
                {
                    if (shape.HasTextFrame == Microsoft.Office.Core.MsoTriState.msoTrue &&
                        shape.TextFrame.HasText == Microsoft.Office.Core.MsoTriState.msoTrue)
                    {
                        var tr = shape.TextFrame.TextRange;
                        int paragraphs = tr.Paragraphs().Count;
                        if (paragraphs >= count)
                        {
                            candidate = shape;
                            bestParagraphMatch = paragraphs;
                            break;
                        }
                        if (paragraphs > bestParagraphMatch)
                        {
                            candidate = shape;
                            bestParagraphMatch = paragraphs;
                        }
                    }
                }
                catch { }
            }

            if (candidate == null)
                throw new InvalidOperationException("Could not find a text shape on the slide to extract choices from.");

            var textRange = candidate.TextFrame.TextRange;
            int paraCount = textRange.Paragraphs().Count;
            int toTake = Math.Min(paraCount, count);

            // ✅ Improved regex handles "A.hello", "A. hello", "A)hello", "A) hello"
            Regex labelRegex = new Regex(@"^\s*([A-Za-z])[\.\)\:\-]\s*(.+)$");

            for (int i = 1; i <= toTake; i++)
            {
                var p = textRange.Paragraphs(i);
                string pText = p.Text?.Trim() ?? "";

                string label = ((char)('A' + (i - 1))).ToString();
                string content = pText;

                var m = labelRegex.Match(pText);
                if (m.Success)
                {
                    label = m.Groups[1].Value.ToUpper();
                    content = (m.Groups[2].Value ?? "").Trim();
                }

                results.Add(new Choice
                {
                    label = label,
                    text = content,
                    is_correct = false
                });
            }

            // fill any missing empty placeholders if fewer paragraphs
            for (int j = toTake; j < count; j++)
            {
                results.Add(new Choice
                {
                    label = ((char)('A' + j)).ToString(),
                    text = "",
                    is_correct = false
                });
            }

            // ✅ update sidebar checkbox texts
            try
            {
                var checks = panelChoices.Controls.OfType<CheckBox>().ToArray();
                for (int idx = 0; idx < checks.Length && idx < results.Count; idx++)
                {
                    checks[idx].Text = results[idx].text;
                }
            }
            catch { }

            return results;
        }


        private void cmbQuestionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            QuestionType = cmbQuestionType.SelectedItem.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                PowerPoint.Slide slide = Globals.ThisAddIn.Application.ActiveWindow.View.Slide;

                QuestionText = slide.Shapes[1].TextFrame.TextRange.Text.Trim();
                SlideNumber = slide.SlideIndex;

                NbChoices = panelChoices.Controls.OfType<CheckBox>().Count();
                AllowMultiple = chkAllowMultiple.Checked;
                HasCorrectAnswers = chkHasCorrectAnswers.Checked;

                if (HasCorrectAnswers)
                {
                    var correctIndices = correctAnswerChecks
                        .Select((chk, idx) => chk.Checked ? idx : -1)
                        .Where(idx => idx >= 0)
                        .Select(idx => ((char)('A' + idx)).ToString())
                        .ToArray();

                    CorrectChoices = string.Join(",", correctIndices);
                }
                else
                {
                    CorrectChoices = null;
                }

                // ✅ Trigger save event (ClassPointRibbon will handle saving to backend)
                QuizSaved?.Invoke(this, EventArgs.Empty);

                // ✅ The slide ID will be set by ClassPointRibbon after successful save
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving quiz: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ ADD THIS NEW PUBLIC METHOD
        public void SetSavedSlideInfo(int slideId, string classCode)
        {
            savedSlideId = slideId;
            currentClassCode = classCode;

            // Show the View Responses button
            btnViewResponses.Visible = true;
        }
    }
}