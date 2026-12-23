using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace CRAFT
{    
    public class BaseIniFile
    {
        private String Path;
        private String EXE = Assembly.GetExecutingAssembly().GetName().Name;

        [DllImport("kernel32", CharSet = CharSet.Unicode)]
        static extern long WritePrivateProfileString(String? Section, String? Key, String? Value, String FilePath);

        [DllImport("kernel32", CharSet = CharSet.Unicode)]
        static extern int GetPrivateProfileString(String Section, String Key, String Default, StringBuilder RetVal, Int32 Size, String FilePath);

        public BaseIniFile(String? IniPath = null)
        {
            Path = new FileInfo(IniPath ?? EXE + ".ini").FullName;
        }

        public String Read(String Key, String? Section = null)
        {
            var RetVal = new StringBuilder(255);
            GetPrivateProfileString(Section ?? EXE, Key, String.Empty, RetVal, 255, Path);
            return RetVal.ToString();
        }

        public void Write(String? Key, String? Value, String? Section = null)
        {
            WritePrivateProfileString(Section ?? EXE, Key, Value, Path);
        }

        public void DeleteKey(String Key, String? Section = null)
        {
            Write(Key, null, Section ?? EXE);
        }

        public void DeleteSection(String? Section = null)
        {
            Write(null, null, Section ?? EXE);
        }

        public bool KeyExists(String Key, String? Section = null)
        {
            return Read(Key, Section).Length > 0;
        }
    }
}