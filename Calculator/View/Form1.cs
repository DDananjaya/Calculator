using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;
using System.Collections.Generic;
using Tesseract; // Added Tesseract for Image AI

namespace Calculator
{
    public partial class Form1 : Form
    {
        private Logic calcLogic = new Logic();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ApplyPastelTheme();

            foreach (Control control in this.Controls)
            {
                if (control is ModernButton btn)
                {
                    btn.Click += UniversalCalculatorButton_Click;
                }
            }
        }

        private void ApplyPastelTheme()
        {
            this.BackColor = ColorTranslator.FromHtml("#F0F4F8");

            if (modernCardPanel1 != null)
            {
                modernCardPanel1.BackColor = Color.White;
                modernCardPanel1.BorderColor = ColorTranslator.FromHtml("#D1D5DB");
            }

            if (lblDisplay != null)
            {
                lblDisplay.ForeColor = ColorTranslator.FromHtml("#1E293B");
            }

            int buttonWidth = 65;
            int buttonHeight = 50;

            foreach (Control control in this.Controls)
            {
                if (control is ModernButton btn)
                {
                    if (btn.Name != "btnminimize" && btn.Name != "btnclose" && btn.Name != "button3")
                    {
                        btn.Size = new Size(buttonWidth, buttonHeight);
                        btn.BorderRadius = 18;
                        btn.Font = new Font("Segoe UI Semibold", 12F);

                        string t = btn.Text;

                        if (int.TryParse(t, out _) || t == ".")
                        {
                            btn.BackColor = ColorTranslator.FromHtml("#E2E8F0");
                            btn.ForeColor = ColorTranslator.FromHtml("#334155");
                        }
                        else if (t == "=")
                        {
                            btn.BackColor = ColorTranslator.FromHtml("#6EE7B7");
                            btn.ForeColor = ColorTranslator.FromHtml("#064E3B");
                        }
                        else if (t == "⌫" || t == "C")
                        {
                            btn.BackColor = ColorTranslator.FromHtml("#FDA4AF");
                            btn.ForeColor = ColorTranslator.FromHtml("#450A0A");
                        }
                        else if (t == "+" || t == "-" || t == "×" || t == "÷" || t == "*" || t == "/")
                        {
                            btn.BackColor = ColorTranslator.FromHtml("#C4B5FD");
                            btn.ForeColor = ColorTranslator.FromHtml("#2E1065");
                        }
                        else
                        {
                            btn.BackColor = ColorTranslator.FromHtml("#BAE6FD");
                            btn.ForeColor = ColorTranslator.FromHtml("#1E3A8A");
                        }
                    }

                    if (btn.Name == "button3")
                    {
                        btn.BackColor = ColorTranslator.FromHtml("#FDE047");
                        btn.ForeColor = ColorTranslator.FromHtml("#713F12");
                        btn.Font = new Font("Segoe UI Semibold", 10F);
                    }
                }
                else if (control is Button btn2 && btn2.Name == "btnscan")
                {
                    btn2.BackColor = ColorTranslator.FromHtml("#FDE047");
                    btn2.ForeColor = ColorTranslator.FromHtml("#713F12");
                    btn2.Font = new Font("Segoe UI Semibold", 10F);
                }
            }
        }

        private void UniversalCalculatorButton_Click(object sender, EventArgs e)
        {
            ModernButton clickedButton = sender as ModernButton;
            if (clickedButton != null)
            {
                string updatedDisplay = calcLogic.ProcessInput(clickedButton.Text);
                lblDisplay.Text = updatedDisplay;
            }
        }

        private void btnminimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private async void btnscan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Scan PDF or Image feature is coming soon!", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.InitialDirectory = "c:\\";
                // UPDATED FILTER: Now accepts PDF, PNG, JPG, JPEG
                openFileDialog.Filter = "Supported Files (*.pdf;*.png;*.jpg;*.jpeg)|*.pdf;*.png;*.jpg;*.jpeg|PDF files (*.pdf)|*.pdf|Images (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|All files (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;

                    if (lblScanPdfHint != null)
                    {
                        lblScanPdfHint.Text = "⏳ AI Scanning File & Calculating... Please wait.";
                        lblScanPdfHint.ForeColor = Color.Orange;
                    }
                    this.Cursor = Cursors.WaitCursor;

                    try
                    {
                        var answers = await System.Threading.Tasks.Task.Run(() => ProcessFileAndCalculate(filePath));

                        ResetLoadingState();

                        if (answers.Count > 0)
                        {
                            AnswerSheetForm answerForm = new AnswerSheetForm(answers);
                            answerForm.ShowDialog();
                        }
                        else
                        {
                            MessageBox.Show("No mathematical expressions were found by the AI.", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        if (lblScanPdfHint != null)
                        {
                            lblScanPdfHint.Text = "❌ Scan stopped due to an error.";
                            lblScanPdfHint.ForeColor = Color.Red;
                        }
                        this.Cursor = Cursors.Default;

                        MessageBox.Show("AI Scanning Error: " + ex.Message, "Scan Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ResetLoadingState()
        {
            if (lblScanPdfHint != null)
            {
                lblScanPdfHint.Text = "📄 Scan PDF or Image to extract math";
                lblScanPdfHint.ForeColor = ColorTranslator.FromHtml("#64748B");
            }
            this.Cursor = Cursors.Default;
        }

                    
        private List<Tuple<string, string>> ProcessFileAndCalculate(string filePath)
        {
            string extractedText = "";
            string extension = System.IO.Path.GetExtension(filePath).ToLower();

            if (extension == ".pdf")
            {
                extractedText = ExtractTextFromPdf(filePath);
            }
            else if (extension == ".png" || extension == ".jpg" || extension == ".jpeg")
            {
                extractedText = ExtractTextFromImage(filePath);
            }

            return FindAndCalculateExpressionsList(extractedText);
        }

        private string ExtractTextFromPdf(string filePath)
        {
            string fullText = "";
            using (PdfDocument document = PdfDocument.Open(filePath))
            {
                foreach (var page in document.GetPages())
                {
                    var text = ContentOrderTextExtractor.GetText(page);
                    fullText += text + "\n";
                }
            }
            return fullText;
        }

        
        // --- NEW IMAGE AI OCR METHOD ---
        private string ExtractTextFromImage(string filePath)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string tessDataPath = System.IO.Path.Combine(baseDir, "tessdata");
            string trainedDataPath = System.IO.Path.Combine(tessDataPath, "eng.traineddata");

            // Explicitly check file structure to provide a clear error
            if (!System.IO.Directory.Exists(tessDataPath))
            {
                throw new System.IO.DirectoryNotFoundException($"The 'tessdata' folder is missing from: {tessDataPath}");
            }
            if (!System.IO.File.Exists(trainedDataPath))
            {
                 throw new System.IO.FileNotFoundException($"The 'eng.traineddata' file is missing from: {trainedDataPath}");
            }

            try
            {
                using (var engine = new TesseractEngine(tessDataPath, "eng", EngineMode.Default))
                {
                    using (var img = Pix.LoadFromFile(filePath))
                    {
                        using (var page = engine.Process(img))
                        {
                            return page.GetText();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"AI Engine Error: {ex.Message}. Ensure 'eng.traineddata' is correct.", ex);
            }
        }

        private List<Tuple<string, string>> FindAndCalculateExpressionsList(string text)
        {
            var results = new List<Tuple<string, string>>();

            string mathPattern = @"(?:(?:sin|cos|tan|log|sqrt)\s*\()?[0-9]+(?:\.[0-9]+)?(?:(?:\s*)[+\-*/^xX×÷](?:\s*)[0-9]+(?:\.[0-9]+)?)*\)?";
            MatchCollection matches = Regex.Matches(text, mathPattern, RegexOptions.IgnoreCase);

            foreach (Match match in matches)
            {
                string expression = match.Value.Trim();

                if (Regex.IsMatch(expression, @"^[0-9]+(?:\.[0-9]+)?$")) continue;

                string answer = "Error";

                try
                {
                    string formatted = expression
                        .Replace("×", "*")
                        .Replace("÷", "/")
                        .Replace("x", "*")
                        .Replace("X", "*");

                    double val = calcLogic.Evaluate(formatted);
                    answer = val.ToString(System.Globalization.CultureInfo.InvariantCulture);
                }
                catch
                {
                    answer = "Unable to compute";
                }

                results.Add(new Tuple<string, string>(expression, answer));
            }

            return results;
        }
    }
}