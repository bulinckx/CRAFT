namespace CRAFT
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlFileMenu = new Panel();
            txtfileName = new TextBox();
            btnOpenFile = new Button();
            pnlMenu = new Panel();
            btnSalvar = new Button();
            pnlText = new Panel();
            txtLog = new TextBox();
            openSaveFileDialog = new OpenFileDialog();
            pnlFileMenu.SuspendLayout();
            pnlMenu.SuspendLayout();
            pnlText.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFileMenu
            // 
            pnlFileMenu.Controls.Add(txtfileName);
            pnlFileMenu.Controls.Add(btnOpenFile);
            pnlFileMenu.Dock = DockStyle.Top;
            pnlFileMenu.Location = new Point(0, 0);
            pnlFileMenu.Name = "pnlFileMenu";
            pnlFileMenu.Size = new Size(800, 49);
            pnlFileMenu.TabIndex = 0;
            // 
            // txtfileName
            // 
            txtfileName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtfileName.Location = new Point(12, 12);
            txtfileName.Name = "txtfileName";
            txtfileName.Size = new Size(707, 23);
            txtfileName.TabIndex = 1;
            // 
            // btnOpenFile
            // 
            btnOpenFile.Dock = DockStyle.Right;
            btnOpenFile.Location = new Point(725, 0);
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.Size = new Size(75, 49);
            btnOpenFile.TabIndex = 0;
            btnOpenFile.Text = "Open";
            btnOpenFile.UseVisualStyleBackColor = true;
            btnOpenFile.Click += btnOpenFile_Click;
            // 
            // pnlMenu
            // 
            pnlMenu.Controls.Add(btnSalvar);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 49);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(82, 401);
            pnlMenu.TabIndex = 1;
            // 
            // button2
            // 
            btnSalvar.Location = new Point(4, 189);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(75, 23);
            btnSalvar.TabIndex = 1;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // pnlText
            // 
            pnlText.Controls.Add(txtLog);
            pnlText.Dock = DockStyle.Fill;
            pnlText.Location = new Point(82, 49);
            pnlText.Name = "pnlText";
            pnlText.Size = new Size(718, 401);
            pnlText.TabIndex = 2;
            // 
            // txtLog
            // 
            txtLog.Dock = DockStyle.Fill;
            txtLog.Location = new Point(0, 0);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ScrollBars = ScrollBars.Both;
            txtLog.Size = new Size(718, 401);
            txtLog.TabIndex = 0;
            // 
            // openSaveFileDialog
            // 
            openSaveFileDialog.FileName = "*.json";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlText);
            Controls.Add(pnlMenu);
            Controls.Add(pnlFileMenu);
            Name = "MainForm";
            Text = "CRAFT";
            pnlFileMenu.ResumeLayout(false);
            pnlFileMenu.PerformLayout();
            pnlMenu.ResumeLayout(false);
            pnlText.ResumeLayout(false);
            pnlText.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFileMenu;
        private Panel pnlMenu;
        private TextBox txtfileName;
        private Button btnOpenFile;
        private Button btnSalvar;
        private Panel pnlText;
        private TextBox txtLog;
        private OpenFileDialog openSaveFileDialog;
    }
}
