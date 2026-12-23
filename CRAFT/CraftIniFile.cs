namespace CRAFT
{
    public class CraftIniFile : BaseIniFile
    {
        //const String DefaultFolder = "%USERPROFILE%\\AppData\\LocalLow\\MijuGames\\Planet Crafter";
        const String DefaultFolder = "CRAFT";
        const String fileName = "Settings.ini";

        const String SectionDefaultPaths = "Default Paths";
        const String KeySavesFolder = "Saves folder";
        const String KeyEditorPath = "Editor path";

        public String SavesFolder { get; set; }

        public CraftIniFile() : base(fileName)
        {
            Inicialize();
            this.SavesFolder = this.Read(KeySavesFolder, SectionDefaultPaths);
        }

        private String GetDefaultSaveFolder()
        {
            var path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var subFolderPath = System.IO.Path.Combine(path, DefaultFolder);

            return subFolderPath;            
        }

        private void Inicialize()
        {
            if (!this.KeyExists(KeySavesFolder, SectionDefaultPaths))
            {
                this.Write(KeySavesFolder, GetDefaultSaveFolder(), SectionDefaultPaths);
            }

            if (!this.KeyExists(KeyEditorPath, SectionDefaultPaths))
            {

                this.Write(KeyEditorPath, GetDefaultSaveFolder(), SectionDefaultPaths);
            }
        }

        public void SetDefaultSaveFolder(String? path)
        {
            this.Write(KeySavesFolder, path, SectionDefaultPaths);
        }
    }
}