using Microsoft.Office.Interop.PowerPoint;
using Microsoft.Office.Tools;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using Office = Microsoft.Office.Core;
using PowerPoint = Microsoft.Office.Interop.PowerPoint;

namespace PPClassPointAddin
{
    public partial class ThisAddIn
    {
        private PowerPoint.Application app;

        // ✅ Track active runs AND their viewer windows
        private Dictionary<int, int> activeRuns = new Dictionary<int, int>(); // slideId -> runId
        private Dictionary<int, ResponseViewerForm> activeViewers = new Dictionary<int, ResponseViewerForm>(); // runId -> viewer
        private int lastClickedSlideId = -1;
        private DateTime lastClickTime = DateTime.MinValue;
        private DateTime slideshowStartTime;

        // ✅ NEW: Track which slides have quiz buttons
        private Dictionary<int, bool> slidesWithQuizButtons = new Dictionary<int, bool>();

        private void ThisAddIn_Startup(object sender, EventArgs e)
        {
            try
            {
                app = Globals.ThisAddIn.Application;

                // Register events
                app.SlideShowNextClick += Application_SlideShowNextClick;
                app.SlideShowBegin += App_SlideShowBegin;
                app.SlideShowEnd += App_SlideShowEnd;
                app.SlideShowOnNext += Application_SlideShowOnNext;
                app.SlideShowOnPrevious += Application_SlideShowOnPrevious;

                System.Diagnostics.Debug.WriteLine("✅ ClassPoint Add-in loaded");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Startup Error: {ex.Message}");
            }
        }

        private void App_SlideShowBegin(PowerPoint.SlideShowWindow Wn)
        {
            System.Diagnostics.Debug.WriteLine("▶️ Slideshow started");

            // Set slideshow start time to prevent immediate clicks
            slideshowStartTime = DateTime.Now;

            // Clear active runs and viewers when slideshow starts
            CloseAllViewers();
            activeRuns.Clear();
            lastClickedSlideId = -1;

            // Scan all slides for quiz buttons
            ScanSlidesForQuizButtons();

            // DEBUG: Log shapes on first slide
            DebugSlideShapes(Wn.View.Slide);

            AddClassOverlay(Wn.View.Slide);
        }

        private void App_SlideShowEnd(PowerPoint.Presentation Pres)
        {
            System.Diagnostics.Debug.WriteLine("⏹️ Slideshow ended");

            // Close all viewer windows
            CloseAllViewers();
            activeRuns.Clear();
            lastClickedSlideId = -1;
            slidesWithQuizButtons.Clear();

            RemoveClassOverlay();
        }

        // ✅ NEW: Scan all slides for quiz buttons
        private void ScanSlidesForQuizButtons()
        {
            slidesWithQuizButtons.Clear();
            try
            {
                foreach (PowerPoint.Slide slide in app.ActivePresentation.Slides)
                {
                    bool hasQuizButton = false;
                    foreach (PowerPoint.Shape shape in slide.Shapes)
                    {
                        try
                        {
                            string isQuiz = shape.Tags["IsQuiz"];
                            if (isQuiz == "true")
                            {
                                hasQuizButton = true;
                                break;
                            }
                        }
                        catch { }
                    }
                    slidesWithQuizButtons[slide.SlideIndex] = hasQuizButton;
                    System.Diagnostics.Debug.WriteLine($"🔍 Slide {slide.SlideIndex}: {(hasQuizButton ? "HAS QUIZ BUTTON" : "No quiz button")}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error scanning slides: {ex.Message}");
            }
        }

        private void CloseAllViewers()
        {
            foreach (var viewer in activeViewers.Values.ToList())
            {
                try
                {
                    if (viewer != null && !viewer.IsDisposed)
                    {
                        viewer.Close();
                        viewer.Dispose();
                    }
                }
                catch { }
            }
            activeViewers.Clear();
        }

        // ✅ SIMPLIFIED: Only check for quiz buttons on slides that have them
        // ✅ FIXED: Consistent quiz button click detection
        // ✅ SIMPLE & RELIABLE: Quiz button click detection
        // ✅ IMPROVED: Only trigger when clicking directly on quiz button
        // ✅ SIMPLE & RELIABLE: Use PowerPoint's built-in click detection
        // ✅ COMBINED APPROACH: Use both hyperlink detection and simple area check
        private bool IsClickOnQuizButton(PowerPoint.Slide slide, PowerPoint.SlideShowWindow Wn)
        {
            try
            {
                // Quick check: does this slide have quiz buttons?
                if (!slidesWithQuizButtons.ContainsKey(slide.SlideIndex) || !slidesWithQuizButtons[slide.SlideIndex])
                {
                    return false;
                }

                System.Diagnostics.Debug.WriteLine($"🔍 Checking for quiz button clicks on slide {slide.SlideIndex}");

                // APPROACH 1: Check for hyperlink actions
                foreach (PowerPoint.Shape shape in slide.Shapes)
                {
                    try
                    {
                        string isQuiz = shape.Tags["IsQuiz"];
                        if (isQuiz == "true")
                        {
                            var action = shape.ActionSettings[PowerPoint.PpMouseActivation.ppMouseClick].Action;
                            if (action == PowerPoint.PpActionType.ppActionHyperlink)
                            {
                                System.Diagnostics.Debug.WriteLine($"🎯 Found clickable quiz button with hyperlink");
                                return true;
                            }
                        }
                    }
                    catch { /* Ignore shape errors */ }
                }

                // APPROACH 2: Simple area-based check
                if (IsClickNearQuizButton(slide, Wn))
                {
                    System.Diagnostics.Debug.WriteLine($"🎯 Click detected near quiz button area");
                    return true;
                }

                System.Diagnostics.Debug.WriteLine($"❌ No quiz button interaction detected");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error in button detection: {ex.Message}");
                return false;
            }
        }

        // ✅ FALLBACK: Simple coordinate check for debugging
        private bool IsClickNearQuizButton(PowerPoint.Slide slide, PowerPoint.SlideShowWindow Wn)
        {
            try
            {
                // Get mouse position
                System.Drawing.Point mousePos = System.Windows.Forms.Cursor.Position;

                // Get window bounds
                int windowLeft = (int)Wn.Left;
                int windowTop = (int)Wn.Top;
                int windowWidth = (int)Wn.Width;
                int windowHeight = (int)Wn.Height;

                // Simple check: is click in the general area where buttons are placed?
                // Buttons are typically at top-left (50,50) with size (200,80)
                float buttonAreaLeft = 50;
                float buttonAreaTop = 50;
                float buttonAreaRight = 250;
                float buttonAreaBottom = 130;

                // Convert to screen coordinates (approximate)
                int screenButtonLeft = windowLeft + (int)(buttonAreaLeft * windowWidth / slide.Parent.PageSetup.SlideWidth);
                int screenButtonTop = windowTop + (int)(buttonAreaTop * windowHeight / slide.Parent.PageSetup.SlideHeight);
                int screenButtonRight = windowLeft + (int)(buttonAreaRight * windowWidth / slide.Parent.PageSetup.SlideWidth);
                int screenButtonBottom = windowTop + (int)(buttonAreaBottom * windowHeight / slide.Parent.PageSetup.SlideHeight);

                bool isNearButton = mousePos.X >= screenButtonLeft && mousePos.X <= screenButtonRight &&
                                   mousePos.Y >= screenButtonTop && mousePos.Y <= screenButtonBottom;

                System.Diagnostics.Debug.WriteLine($"📍 Simple area check: Click at ({mousePos.X}, {mousePos.Y}), Button area: ({screenButtonLeft}, {screenButtonTop}) to ({screenButtonRight}, {screenButtonBottom}) - Near: {isNearButton}");

                return isNearButton;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error in simple area check: {ex.Message}");
                return false;
            }
        }

        private void Application_SlideShowNextClick(PowerPoint.SlideShowWindow Wn, PowerPoint.Effect nEffect)
        {
            try
            {
                // ✅ Prevent clicks for first 1 second after slideshow starts
                if ((DateTime.Now - slideshowStartTime).TotalSeconds < 1.0)
                {
                    System.Diagnostics.Debug.WriteLine("⏳ Ignoring click - slideshow just started");
                    return;
                }

                PowerPoint.Slide currentSlide = Wn.View.Slide;

                // Update last click time for tracking
                lastClickTime = DateTime.Now;

                System.Diagnostics.Debug.WriteLine($"🖱️ Click detected on slide {currentSlide.SlideIndex}");

                // ✅ Check if this click is directly on a quiz button
                if (IsClickOnQuizButton(currentSlide, Wn))
                {
                    System.Diagnostics.Debug.WriteLine("🎯 Quiz button click detected! Processing...");

                    // Find and process the quiz button
                    ProcessQuizButtonClick(currentSlide);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⏭️ Click not directly on quiz button, ignoring");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ SlideShowNextClick error: {ex.Message}");
            }
        }

        // ✅ NEW: Separate method to process quiz button click
        private void ProcessQuizButtonClick(PowerPoint.Slide currentSlide)
        {
            foreach (PowerPoint.Shape shape in currentSlide.Shapes)
            {
                string isQuiz = "";
                try { isQuiz = shape.Tags["IsQuiz"]; } catch { }

                if (isQuiz == "true")
                {
                    string slideIdTag = shape.Tags["SlideId"];
                    string classCode = shape.Tags["ClassCode"];

                    if (string.IsNullOrEmpty(slideIdTag) || !int.TryParse(slideIdTag, out int slideId))
                    {
                        MessageBox.Show("❌ Invalid slide ID in quiz button", "Error");
                        return;
                    }

                    lastClickTime = DateTime.Now;

                    // ✅ Check if we already have an active run for this slide
                    if (activeRuns.ContainsKey(slideId))
                    {
                        int existingRunId = activeRuns[slideId];
                        System.Diagnostics.Debug.WriteLine($"♻️ Run {existingRunId} already active for slide {slideId}");

                        // ✅ Check if viewer window is still open
                        if (activeViewers.ContainsKey(existingRunId))
                        {
                            var existingViewer = activeViewers[existingRunId];

                            if (existingViewer != null && !existingViewer.IsDisposed)
                            {
                                // Bring existing window to front
                                System.Diagnostics.Debug.WriteLine($"🔼 Bringing existing viewer to front");

                                try
                                {
                                    if (existingViewer.WindowState == FormWindowState.Minimized)
                                    {
                                        existingViewer.WindowState = FormWindowState.Normal;
                                    }
                                    existingViewer.BringToFront();
                                    existingViewer.Activate();
                                }
                                catch { }

                                return; // Don't create new run or viewer
                            }
                            else
                            {
                                // Viewer was closed, remove it
                                activeViewers.Remove(existingRunId);
                                System.Diagnostics.Debug.WriteLine($"🗑️ Removed closed viewer for run {existingRunId}");
                            }
                        }

                        // Viewer closed but run still active - reopen viewer with same run
                        System.Diagnostics.Debug.WriteLine($"📊 Reopening viewer for existing run {existingRunId}");
                        ShowResponseViewer(existingRunId, classCode, viewOnlyMode: false, slideId: slideId);
                        return;
                    }

                    // ✅ NEW RUN: Create fresh run and viewer
                    lastClickedSlideId = slideId;

                    int runId = CreateQuizRun(slideId, classCode);

                    if (runId > 0)
                    {
                        // Store the run ID
                        activeRuns[slideId] = runId;

                        // Open new viewer
                        ShowResponseViewer(runId, classCode, viewOnlyMode: false, slideId: slideId);
                    }

                    return; // Only handle first quiz button
                }
            }
        }

        // ✅ DEBUG: Log all shapes and their positions
        private void DebugSlideShapes(PowerPoint.Slide slide)
        {
            System.Diagnostics.Debug.WriteLine($"=== DEBUG SLIDE {slide.SlideIndex} SHAPES ===");
            foreach (PowerPoint.Shape shape in slide.Shapes)
            {
                try
                {
                    string isQuiz = shape.Tags["IsQuiz"] ?? "false";
                    string text = shape.HasTextFrame == Office.MsoTriState.msoTrue ?
                        shape.TextFrame.TextRange.Text : "No text";

                    System.Diagnostics.Debug.WriteLine($"Shape: '{text}', IsQuiz: {isQuiz}, Pos: ({shape.Left}, {shape.Top}), Size: ({shape.Width}x{shape.Height})");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Shape error: {ex.Message}");
                }
            }
            System.Diagnostics.Debug.WriteLine("=== END DEBUG ===");
        }

        // Navigation events - for debugging
        private void Application_SlideShowOnNext(PowerPoint.SlideShowWindow Wn)
        {
            System.Diagnostics.Debug.WriteLine($"➡️ Navigated to next slide: {Wn.View.Slide.SlideIndex}");
        }

        private void Application_SlideShowOnPrevious(PowerPoint.SlideShowWindow Wn)
        {
            System.Diagnostics.Debug.WriteLine($"⬅️ Navigated to previous slide: {Wn.View.Slide.SlideIndex}");
        }

        private int CreateQuizRun(int slideId, string classCode)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(10);

                    var payload = new
                    {
                        slide_id = slideId,
                        class_code = classCode
                    };

                    var json = JsonConvert.SerializeObject(payload);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    System.Diagnostics.Debug.WriteLine($"[API] 🆕 Creating NEW quiz run: Slide={slideId}, Class={classCode}");

                    var response = client.PostAsync("http://127.0.0.1:5000/api/quiz/start_run", content).Result;
                    var responseBody = response.Content.ReadAsStringAsync().Result;

                    System.Diagnostics.Debug.WriteLine($"[API] Response: {response.StatusCode}");

                    if (response.IsSuccessStatusCode)
                    {
                        var result = JObject.Parse(responseBody);
                        int runId = result["run_id"].Value<int>();
                        System.Diagnostics.Debug.WriteLine($"[API] ✅ Run created successfully: RunId={runId}");
                        return runId;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"[API] ❌ Failed: {responseBody}");
                        MessageBox.Show($"Server error:\n{responseBody}", "Quiz Start Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[API] ❌ Exception: {ex.Message}");
                MessageBox.Show(
                    $"Connection error: {ex.Message}\n\n" +
                    "Make sure backend server is running on http://127.0.0.1:5000",
                    "Backend Connection Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            return 0;
        }

        public void ShowResponseViewer(int runId, string classCode, bool viewOnlyMode = false, int slideId = 0)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"📊 Opening viewer for run {runId} (ViewOnly: {viewOnlyMode})");

                // ✅ Create new viewer
                ResponseViewerForm viewer = new ResponseViewerForm(runId, classCode, viewOnlyMode, slideId);

                // ✅ Track the viewer window
                if (!viewOnlyMode)
                {
                    activeViewers[runId] = viewer;

                    // ✅ Handle viewer close event
                    viewer.FormClosed += (s, e) => {
                        System.Diagnostics.Debug.WriteLine($"🗑️ Viewer closed for run {runId}");

                        // Remove from tracking
                        if (activeViewers.ContainsKey(runId))
                        {
                            activeViewers.Remove(runId);
                        }

                        // Remove run from active runs if it was for this slide
                        if (slideId > 0 && activeRuns.ContainsKey(slideId) && activeRuns[slideId] == runId)
                        {
                            activeRuns.Remove(slideId);
                            System.Diagnostics.Debug.WriteLine($"🗑️ Removed active run for slide {slideId}");
                        }
                    };
                }

                // ✅ Show as non-modal so slideshow continues
                viewer.Show();

                System.Diagnostics.Debug.WriteLine($"✅ Viewer window displayed");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening viewer:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddClassOverlay(PowerPoint.Slide slide)
        {
            try
            {
                string classCode = "N/A";
                int studentCount = 0;

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(5);
                    var response = client.GetAsync("http://127.0.0.1:5000/api/class/current").Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var json = response.Content.ReadAsStringAsync().Result;
                        using (var doc = JsonDocument.Parse(json))
                        {
                            classCode = doc.RootElement.GetProperty("class_code").GetString() ?? "N/A";
                            studentCount = doc.RootElement.GetProperty("student_count").GetInt32();
                        }
                    }
                }

                float slideWidth = slide.Master.Width;
                var shape = slide.Shapes.AddTextbox(
                    Office.MsoTextOrientation.msoTextOrientationHorizontal,
                    slideWidth - 220, 20, 200, 50
                );

                shape.TextFrame.TextRange.Text = $"📚 {classCode}\n👥 {studentCount} students";
                shape.TextFrame.TextRange.Font.Size = 14;
                shape.TextFrame.TextRange.Font.Bold = Office.MsoTriState.msoTrue;
                shape.TextFrame.TextRange.Font.Color.RGB =
                    System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);

                shape.Fill.ForeColor.RGB =
                    System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(102, 126, 234));
                shape.Fill.Transparency = 0.1f;
                shape.Line.Visible = Office.MsoTriState.msoFalse;
                shape.Tags.Add("ClassOverlay", "true");

                System.Diagnostics.Debug.WriteLine($"✅ Overlay added: {classCode} with {studentCount} students");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Overlay Error] {ex.Message}");
            }
        }

        private void RemoveClassOverlay()
        {
            try
            {
                foreach (PowerPoint.Slide slide in app.ActivePresentation.Slides)
                {
                    foreach (PowerPoint.Shape shape in slide.Shapes)
                    {
                        if (shape.Tags["ClassOverlay"] == "true")
                        {
                            shape.Delete();
                        }
                    }
                }
            }
            catch { }
        }

        private void ThisAddIn_Shutdown(object sender, EventArgs e)
        {
            try
            {
                app.SlideShowNextClick -= Application_SlideShowNextClick;
                app.SlideShowBegin -= App_SlideShowBegin;
                app.SlideShowEnd -= App_SlideShowEnd;
                app.SlideShowOnNext -= Application_SlideShowOnNext;
                app.SlideShowOnPrevious -= Application_SlideShowOnPrevious;

                CloseAllViewers();
                activeRuns.Clear();
                slidesWithQuizButtons.Clear();
            }
            catch { }
        }

        #region VSTO generated code
        private void InternalStartup()
        {
            this.Startup += ThisAddIn_Startup;
            this.Shutdown += ThisAddIn_Shutdown;
        }
        #endregion
    }
}