using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Matrixdevelop
{
    public partial class Form1 : Form
    {
        private string currentFilePath = null;
        private bool isModified = false;
        private string[] csharpKeywords = {
            "abstract", "as", "base", "bool", "break", "byte", "case", "catch",
            "char", "checked", "class", "const", "continue", "decimal", "default",
            "delegate", "do", "double", "else", "enum", "event", "explicit",
            "extern", "false", "finally", "fixed", "float", "for", "foreach",
            "goto", "if", "implicit", "in", "int", "interface", "internal",
            "is", "lock", "long", "namespace", "new", "null", "object", "operator",
            "out", "override", "params", "private", "protected", "public", "readonly",
            "ref", "return", "sbyte", "sealed", "short", "sizeof", "stackalloc",
            "static", "string", "struct", "switch", "this", "throw", "true", "try",
            "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using",
            "virtual", "void", "volatile", "while"
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateTitle();
            ApplySyntaxHighlighting();
        }

        private void UpdateTitle()
        {
            string title = "C# IDE - Matrixdevelop";
            if (currentFilePath != null)
            {
                title += " - " + Path.GetFileName(currentFilePath);
            }
            if (isModified)
            {
                title += " *";
            }
            this.Text = title;
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CheckSaveChanges())
            {
                codeEditor.Clear();
                currentFilePath = null;
                isModified = false;
                UpdateTitle();
                outputPanel.Clear();
                outputPanel.Text = "Output:\n";
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CheckSaveChanges())
            {
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        codeEditor.Text = File.ReadAllText(openFileDialog1.FileName);
                        currentFilePath = openFileDialog1.FileName;
                        isModified = false;
                        UpdateTitle();
                        ApplySyntaxHighlighting();
                        statusLabel.Text = "File loaded: " + Path.GetFileName(currentFilePath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error opening file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentFilePath == null)
            {
                saveAsToolStripMenuItem_Click(sender, e);
            }
            else
            {
                SaveFile(currentFilePath);
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                SaveFile(saveFileDialog1.FileName);
                currentFilePath = saveFileDialog1.FileName;
                UpdateTitle();
            }
        }

        private void SaveFile(string path)
        {
            try
            {
                // Save without formatting to preserve original text
                string text = codeEditor.Text;
                File.WriteAllText(path, text);
                isModified = false;
                UpdateTitle();
                statusLabel.Text = "File saved: " + Path.GetFileName(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool CheckSaveChanges()
        {
            if (isModified)
            {
                DialogResult result = MessageBox.Show(
                    "The file has been modified. Do you want to save changes?",
                    "Save Changes",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    saveToolStripMenuItem_Click(null, null);
                    return !isModified;
                }
                else if (result == DialogResult.Cancel)
                {
                    return false;
                }
            }
            return true;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CheckSaveChanges())
            {
                Application.Exit();
            }
        }

        private void buildToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            BuildProject();
        }

        private void runToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (BuildProject())
            {
                RunProject();
            }
        }

        private bool BuildProject()
        {
            outputPanel.Clear();
            outputPanel.Text = "Building...\n\n";
            statusLabel.Text = "Building...";

            try
            {
                // Get the .NET Framework path
                string frameworkPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    "Microsoft.NET" + "Framework" + "v2.0.50727");

                string cscPath = Path.Combine(frameworkPath, "csc.exe");

                if (!File.Exists(cscPath))
                {
                    outputPanel.AppendText("ERROR: C# compiler (csc.exe) not found at: " + cscPath + "\n");
                    outputPanel.AppendText("Please ensure .NET Framework 2.0 is installed.\n");
                    statusLabel.Text = "Build failed - compiler not found";
                    return false;
                }

                // Create a temporary file for the code
                string tempFile = Path.Combine(Path.GetTempPath(), "temp_" + Guid.NewGuid().ToString() + ".cs");
                File.WriteAllText(tempFile, codeEditor.Text);

                // Determine output file name
                string outputFile = Path.Combine(Path.GetTempPath(), "temp_" + Guid.NewGuid().ToString() + ".exe");

                // Build command line arguments
                string arguments = "/out:\"" + outputFile + "\" \"" + tempFile + "\"";

                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = cscPath;
                psi.Arguments = arguments;
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.CreateNoWindow = true;

                Process process = Process.Start(psi);
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();

                outputPanel.AppendText(output);
                if (error.Length > 0)
                {
                    outputPanel.AppendText(error);
                }

                if (process.ExitCode == 0)
                {
                    outputPanel.AppendText("\nBuild succeeded!\n");
                    outputPanel.AppendText("Output: " + outputFile + "\n");
                    statusLabel.Text = "Build succeeded";
                    
                    // Store the output file path for running
                    this.Tag = outputFile;
                    
                    // Clean up temp source file
                    try { File.Delete(tempFile); } catch { }
                    
                    return true;
                }
                else
                {
                    outputPanel.AppendText("\nBuild failed with exit code: " + process.ExitCode + "\n");
                    statusLabel.Text = "Build failed";
                    
                    // Clean up temp files
                    try { File.Delete(tempFile); } catch { }
                    try { if (File.Exists(outputFile)) File.Delete(outputFile); } catch { }
                    
                    return false;
                }
            }
            catch (Exception ex)
            {
                outputPanel.AppendText("ERROR: " + ex.Message + "\n");
                outputPanel.AppendText(ex.StackTrace + "\n");
                statusLabel.Text = "Build error";
                return false;
            }
        }

        private void RunProject()
        {
            string exePath = this.Tag as string;
            if (exePath == null || !File.Exists(exePath))
            {
                outputPanel.AppendText("ERROR: Executable not found. Please build first.\n");
                return;
            }

            outputPanel.AppendText("\n--- Running Program ---\n");

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = exePath;
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.CreateNoWindow = true;

                Process process = Process.Start(psi);
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();

                if (output.Length > 0)
                {
                    outputPanel.AppendText(output);
                }
                if (error.Length > 0)
                {
                    outputPanel.AppendText("ERROR: " + error);
                }

                outputPanel.AppendText("\n--- Program exited with code: " + process.ExitCode + " ---\n");
                statusLabel.Text = "Program executed";
            }
            catch (Exception ex)
            {
                outputPanel.AppendText("ERROR running program: " + ex.Message + "\n");
                statusLabel.Text = "Run error";
            }
        }

        private void clearOutputToolStripMenuItem_Click(object sender, EventArgs e)
        {
            outputPanel.Clear();
            outputPanel.Text = "Output:\n";
        }

        private void codeEditor_TextChanged(object sender, EventArgs e)
        {
            isModified = true;
            UpdateTitle();
            
            // Apply syntax highlighting after a short delay to avoid performance issues
            // Note: In .NET 2.0, we'll do it immediately but keep it simple
            ApplySyntaxHighlighting();
        }

        private void ApplySyntaxHighlighting()
        {
            // Save current selection
            int selectionStart = codeEditor.SelectionStart;
            int selectionLength = codeEditor.SelectionLength;

            // Get current text
            string text = codeEditor.Text;
            
            // Reset to default color
            codeEditor.SelectAll();
            codeEditor.SelectionColor = Color.Black;
            codeEditor.SelectionBackColor = Color.White;
            codeEditor.DeselectAll();

            // Apply keyword highlighting
            foreach (string keyword in csharpKeywords)
            {
                string pattern = @"\b" + Regex.Escape(keyword) + @"\b";
                MatchCollection matches = Regex.Matches(text, pattern, RegexOptions.IgnoreCase);
                
                foreach (Match match in matches)
                {
                    codeEditor.Select(match.Index, match.Length);
                    codeEditor.SelectionColor = Color.Blue;
                    codeEditor.SelectionFont = new Font(codeEditor.Font, FontStyle.Bold);
                    codeEditor.DeselectAll();
                }
            }

            // Highlight string literals
            string stringPattern = @"""([^""\\]|\\.)*""";
            MatchCollection stringMatches = Regex.Matches(text, stringPattern);
            foreach (Match match in stringMatches)
            {
                codeEditor.Select(match.Index, match.Length);
                codeEditor.SelectionColor = Color.Red;
                codeEditor.DeselectAll();
            }

            // Highlight comments
            string commentPattern = @"//.*";
            MatchCollection commentMatches = Regex.Matches(text, commentPattern);
            foreach (Match match in commentMatches)
            {
                codeEditor.Select(match.Index, match.Length);
                codeEditor.SelectionColor = Color.Green;
                codeEditor.DeselectAll();
            }

            // Restore selection
            codeEditor.SelectionStart = selectionStart;
            codeEditor.SelectionLength = selectionLength;
        }
    }
}
