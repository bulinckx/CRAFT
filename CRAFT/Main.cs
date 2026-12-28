using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;
using ToolTip = System.Windows.Forms.ToolTip;

namespace CRAFT
{
    public partial class MainForm : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public CraftIniFile IniFile { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Savegame? LoadedSaveGame { get; set; }

        public MainForm()
        {
            InitializeComponent();
            this.IniFile = Business.GetIniFile();
            StartUI();
        }

        private void StartUI()
        {
            txtfileName.Text = this.IniFile.SavesFolder;
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            openSaveFileDialog.InitialDirectory = txtfileName.Text;
            if (openSaveFileDialog.ShowDialog() == DialogResult.OK)
                OpenFile(openSaveFileDialog.FileName);
        }

        private void OpenFile(String fileName)
        {
            String folder = SetDefaultSaveFolder(fileName);

            try
            {
                if (!ZipExtractor.isXmlFile(fileName))
                    fileName = ZipExtractor.ExtractZipFile(fileName);
            }
            catch (Exception ex)
            {
                throw new Exception($"Fail to open de .ZIP file:{fileName}. Error:{ex.Message}");
            }

            LoadFile(fileName);
            LoadPlayer();
            LoadContainers();
        }

        private void LoadContainers()
        {
            lbxFrom.Items.Clear();
            lbxTo.Items.Clear();

            lbxFrom.DisplayMember = "Text";
            lbxFrom.ValueMember = "Id";
            lbxTo.DisplayMember = "Text";
            lbxTo.ValueMember = "Id";

            foreach (Gobjects ct in this.LoadedSaveGame.ChunkGobjects.Containers)
            {
                lbxFrom.Items.Add(ct);
                lbxTo.Items.Add(ct);
            }
        }

        private void LoadPlayer()
        {
            Position pos = this.LoadedSaveGame.ChunkPlayer._PlayerPosition;
            txtPlayer_x.Text = pos.x.ToString();
            txtPlayer_y.Text = pos.y.ToString();
            txtPlayer_z.Text = pos.z.ToString();
        }

        private String SetDefaultSaveFolder(String fileName)
        {
            this.Text = openSaveFileDialog.FileName;
            String folder = System.IO.Path.GetDirectoryName(fileName) ?? String.Empty;
            this.IniFile?.SetDefaultSaveFolder(folder);

            return folder;
        }

        private void LoadFile(String fileName)
        {
            FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.None);

            Task<String> task = Task<String>.Run(async () => await ReplaceInStream(fileStream));
            String json = task.Result;
            ;
            this.LoadedSaveGame = new Savegame(Path.GetFileNameWithoutExtension(fileName), json);
        }

        private async Task<string> ReplaceInStream(Stream sourceStream)
        {
            var replacementTable = new Dictionary<string, string>
              {
                { "True", "true" },
                { "False", "false" },
                { "\r", ""},
                { "\n", ""},
              };

            await using var streamReader = new StringReplaceStreamReader(sourceStream, Encoding.UTF8, replacementTable);
            string text = await streamReader.ReadToEndAsync();

            return text;
        }
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (this.LoadedSaveGame == null)
                throw new Exception("Nothing to save!");
            else
            {
                String json = this.LoadedSaveGame.Zes();
                String path = Path.Combine(this.IniFile.SavesFolder, this.LoadedSaveGame.OriginalfileName + " - HACKED.json");
                File.WriteAllText(path, json, UTF7Encoding.ASCII);

                MessageBox.Show($"{path} saved!");
            }
        }

        private void btnSetPlayer_Click(object sender, EventArgs e)
        {
            this.LoadedSaveGame.ChunkPlayer.Cheat(chkPlayerCheat.Checked, txtPlayer_x.Text, txtPlayer_y.Text, txtPlayer_z.Text);
            String cheater = String.Empty;
            if (chkPlayerCheat.Checked)
                cheater = " CHEATER!";
            MessageBox.Show($"You are set!{cheater}");
        }

        private void btnDeliver_Click(object sender, EventArgs e)
        {
            if (this.LoadedSaveGame == null)
                throw new Exception("No save game file loaded!");

            List<Int64> lids = new List<Int64>(); // lids from gobjects containers
            foreach (Gobjects ct in lbxFrom.CheckedItems)
            {
                lids.Add(ct.LiId.GetValueOrDefault());
            }

            if (!lids.Any())
                return;

            var widsFrom = this.LoadedSaveGame.ChunkWobjects.GetWoids(lids); // list ids from the woid list of the gobjects container
            var guds = this.LoadedSaveGame.ChunkGobjects.GetGobjects(widsFrom); // get the gbojects (only useful for filtering)
            List<Int64> toMove = new List<Int64>();
            Gobjects containerTo = lbxTo.SelectedItem as Gobjects;

            foreach (Gobjects gob in guds)
            {
                if (gob.Gid.Like(txtFilter.Text))
                {
                    toMove.Add(gob.Id);
                    txtLog.AppendText($"{gob.Gid} >> {containerTo.Text}{Environment.NewLine}");
                }
            }

            // remove matching objetcs from checked containers
            foreach (Int64 lid in lids)
            {
                this.LoadedSaveGame.ChunkWobjects.RemoveWoids(lid, toMove);
            }

            // add objects          
            this.LoadedSaveGame.ChunkWobjects.AddWoids(containerTo.LiId.GetValueOrDefault(), toMove);

            LoadContainers();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ToolTip toolTip = new ToolTip();

            // Optional visual and timing settings
            toolTip.ToolTipTitle = "filter";
            toolTip.ToolTipIcon = ToolTipIcon.Info;
            toolTip.IsBalloon = true; // Gives it a speech-bubble shape
            toolTip.AutoPopDelay = 5000; // Stays visible for 5 seconds
            toolTip.InitialDelay = 100;  // Appears after 0.5 seconds

            // Attach the tip to your TextBox
            toolTip.SetToolTip(txtFilter, "Use wildcards and internal names: * = everything, Seed* = all seeds");
        }

        private void lbxTo_SelectedValueChanged(object sender, EventArgs e)
        {
            Gobjects x = ((sender as ListBox).SelectedItem as Gobjects);

            for (int i = 0; i < lbxFrom.Items.Count; i++)
            {
                Gobjects z = (lbxFrom.Items[i] as Gobjects);
                if (z.Id == x.Id)
                {
                    lbxFrom.SetItemChecked(i, false);
                }
            }
        }
    }

    public static class StringExtensions
    {
        public static bool Like(this string text, string pattern, bool ignoreCase = true)
        {
            if (text == null || pattern == null) return false;

            // Escape regex characters, then convert * and ? to regex equivalents
            string regexPattern = "^" + Regex.Escape(pattern)
                .Replace("\\*", ".*")
                .Replace("\\?", ".") + "$";

            var options = RegexOptions.Singleline; // Allows * to match newline characters
            if (ignoreCase) options |= RegexOptions.IgnoreCase;

            return Regex.IsMatch(text, regexPattern, options);
        }
    }
}