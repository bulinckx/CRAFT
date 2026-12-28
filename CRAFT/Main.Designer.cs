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
            grpContainer = new GroupBox();
            btnDeliver = new Button();
            lblFilter = new Label();
            txtFilter = new TextBox();
            lbxFrom = new CheckedListBox();
            lbxTo = new ListBox();
            gbxPlayer = new GroupBox();
            chkPlayerCheat = new CheckBox();
            btnSetPlayer = new Button();
            txtPlayer_z = new TextBox();
            txtPlayer_y = new TextBox();
            txtPlayer_x = new TextBox();
            lblplayer_y = new Label();
            lblplayer_z = new Label();
            lblplayer_x = new Label();
            btnSalvar = new Button();
            pnlText = new Panel();
            txtLog = new TextBox();
            openSaveFileDialog = new OpenFileDialog();
            pnlFileMenu.SuspendLayout();
            pnlMenu.SuspendLayout();
            grpContainer.SuspendLayout();
            gbxPlayer.SuspendLayout();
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
            pnlMenu.Controls.Add(grpContainer);
            pnlMenu.Controls.Add(gbxPlayer);
            pnlMenu.Controls.Add(btnSalvar);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 49);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(315, 401);
            pnlMenu.TabIndex = 1;
            // 
            // grpContainer
            // 
            grpContainer.Controls.Add(btnDeliver);
            grpContainer.Controls.Add(lblFilter);
            grpContainer.Controls.Add(txtFilter);
            grpContainer.Controls.Add(lbxFrom);
            grpContainer.Controls.Add(lbxTo);
            grpContainer.Location = new Point(7, 176);
            grpContainer.Name = "grpContainer";
            grpContainer.Size = new Size(302, 156);
            grpContainer.TabIndex = 3;
            grpContainer.TabStop = false;
            grpContainer.Text = "Container";
            // 
            // btnDeliver
            // 
            btnDeliver.Location = new Point(132, 22);
            btnDeliver.Name = "btnDeliver";
            btnDeliver.Size = new Size(24, 94);
            btnDeliver.TabIndex = 4;
            btnDeliver.Text = ">";
            btnDeliver.UseVisualStyleBackColor = true;
            btnDeliver.Click += btnDeliver_Click;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Location = new Point(12, 128);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(36, 15);
            lblFilter.TabIndex = 3;
            lblFilter.Text = "Filter:";
            // 
            // txtFilter
            // 
            txtFilter.Location = new Point(54, 125);
            txtFilter.Name = "txtFilter";
            txtFilter.PlaceholderText = "Use wildicards, like Seed* for all seeds";
            txtFilter.Size = new Size(233, 23);
            txtFilter.TabIndex = 2;
            txtFilter.Text = "*";
            // 
            // lbxFrom
            // 
            lbxFrom.FormattingEnabled = true;
            lbxFrom.Location = new Point(6, 22);
            lbxFrom.Name = "lbxFrom";
            lbxFrom.Size = new Size(120, 94);
            lbxFrom.TabIndex = 1;
            // 
            // lbxTo
            // 
            lbxTo.FormattingEnabled = true;
            lbxTo.Location = new Point(162, 22);
            lbxTo.Name = "lbxTo";
            lbxTo.Size = new Size(120, 94);
            lbxTo.TabIndex = 0;
            lbxTo.SelectedValueChanged += lbxTo_SelectedValueChanged;
            // 
            // gbxPlayer
            // 
            gbxPlayer.Controls.Add(chkPlayerCheat);
            gbxPlayer.Controls.Add(btnSetPlayer);
            gbxPlayer.Controls.Add(txtPlayer_z);
            gbxPlayer.Controls.Add(txtPlayer_y);
            gbxPlayer.Controls.Add(txtPlayer_x);
            gbxPlayer.Controls.Add(lblplayer_y);
            gbxPlayer.Controls.Add(lblplayer_z);
            gbxPlayer.Controls.Add(lblplayer_x);
            gbxPlayer.Location = new Point(3, 3);
            gbxPlayer.Name = "gbxPlayer";
            gbxPlayer.Size = new Size(256, 167);
            gbxPlayer.TabIndex = 2;
            gbxPlayer.TabStop = false;
            gbxPlayer.Text = "Player";
            // 
            // chkPlayerCheat
            // 
            chkPlayerCheat.AutoSize = true;
            chkPlayerCheat.Location = new Point(10, 107);
            chkPlayerCheat.Name = "chkPlayerCheat";
            chkPlayerCheat.Size = new Size(60, 19);
            chkPlayerCheat.TabIndex = 7;
            chkPlayerCheat.Text = "Cheat!";
            chkPlayerCheat.UseVisualStyleBackColor = true;
            // 
            // btnSetPlayer
            // 
            btnSetPlayer.Location = new Point(4, 132);
            btnSetPlayer.Name = "btnSetPlayer";
            btnSetPlayer.Size = new Size(250, 23);
            btnSetPlayer.TabIndex = 6;
            btnSetPlayer.Text = "Set";
            btnSetPlayer.UseVisualStyleBackColor = true;
            btnSetPlayer.Click += btnSetPlayer_Click;
            // 
            // txtPlayer_z
            // 
            txtPlayer_z.Location = new Point(28, 78);
            txtPlayer_z.Name = "txtPlayer_z";
            txtPlayer_z.Size = new Size(210, 23);
            txtPlayer_z.TabIndex = 5;
            // 
            // txtPlayer_y
            // 
            txtPlayer_y.Location = new Point(28, 49);
            txtPlayer_y.Name = "txtPlayer_y";
            txtPlayer_y.Size = new Size(210, 23);
            txtPlayer_y.TabIndex = 4;
            // 
            // txtPlayer_x
            // 
            txtPlayer_x.Location = new Point(28, 20);
            txtPlayer_x.Name = "txtPlayer_x";
            txtPlayer_x.Size = new Size(210, 23);
            txtPlayer_x.TabIndex = 3;
            // 
            // lblplayer_y
            // 
            lblplayer_y.AutoSize = true;
            lblplayer_y.Location = new Point(10, 52);
            lblplayer_y.Name = "lblplayer_y";
            lblplayer_y.Size = new Size(13, 15);
            lblplayer_y.TabIndex = 2;
            lblplayer_y.Text = "y";
            // 
            // lblplayer_z
            // 
            lblplayer_z.AutoSize = true;
            lblplayer_z.Location = new Point(10, 81);
            lblplayer_z.Name = "lblplayer_z";
            lblplayer_z.Size = new Size(12, 15);
            lblplayer_z.TabIndex = 1;
            lblplayer_z.Text = "z";
            // 
            // lblplayer_x
            // 
            lblplayer_x.AutoSize = true;
            lblplayer_x.Location = new Point(9, 23);
            lblplayer_x.Name = "lblplayer_x";
            lblplayer_x.Size = new Size(13, 15);
            lblplayer_x.TabIndex = 0;
            lblplayer_x.Text = "x";
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(3, 375);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(257, 23);
            btnSalvar.TabIndex = 1;
            btnSalvar.Text = "Save hacked file";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // pnlText
            // 
            pnlText.Controls.Add(txtLog);
            pnlText.Dock = DockStyle.Fill;
            pnlText.Location = new Point(315, 49);
            pnlText.Name = "pnlText";
            pnlText.Size = new Size(485, 401);
            pnlText.TabIndex = 2;
            // 
            // txtLog
            // 
            txtLog.Dock = DockStyle.Fill;
            txtLog.Location = new Point(0, 0);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ScrollBars = ScrollBars.Both;
            txtLog.Size = new Size(485, 401);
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
            Load += MainForm_Load;
            pnlFileMenu.ResumeLayout(false);
            pnlFileMenu.PerformLayout();
            pnlMenu.ResumeLayout(false);
            grpContainer.ResumeLayout(false);
            grpContainer.PerformLayout();
            gbxPlayer.ResumeLayout(false);
            gbxPlayer.PerformLayout();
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
        private GroupBox gbxPlayer;
        private TextBox txtPlayer_y;
        private TextBox txtPlayer_x;
        private Label lblplayer_y;
        private Label lblplayer_z;
        private Label lblplayer_x;
        private TextBox txtPlayer_z;
        private Button btnSetPlayer;
        private CheckBox chkPlayerCheat;
        private GroupBox grpContainer;
        private CheckedListBox lbxFrom;
        private ListBox lbxTo;
        private Button btnDeliver;
        private Label lblFilter;
        private TextBox txtFilter;
    }
}
