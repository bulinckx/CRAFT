using System.ComponentModel;
using System.Text;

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

            //teste
            foreach (var g in this.LoadedSaveGame.ChunkGobjects.Gids)
            {
                if (g.IsContainer())
                    txtLog.Text += "-" + g.Text + Environment.NewLine;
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
            }
        }

        private void btnSetPlayer_Click(object sender, EventArgs e)
        {
            this.LoadedSaveGame.ChunkPlayer.PlayerPosition = this.LoadedSaveGame.ChunkPlayer._PlayerPosition.Update(txtPlayer_x.Text, txtPlayer_y.Text, txtPlayer_z.Text);
        }
    }
}