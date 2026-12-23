using System.IO.Compression;

namespace CRAFT
{
    public static class ZipExtractor
    {
        public const String XmlExtension = ".BKP";
        public const String SavExtension = ".SAV";

        public static String ChangeExtensionToXml(String fullPath)
        {
            fullPath = System.IO.Path.ChangeExtension(fullPath, XmlExtension);
            return fullPath;
        }

        public static String ChangeExtensionToSav(String fullPath)
        {
            fullPath = System.IO.Path.ChangeExtension(fullPath, SavExtension);
            return fullPath;
        }

        public static bool isXmlFile(String fullPath)
        {
            return XmlExtension == (System.IO.Path.GetExtension(fullPath) ?? String.Empty);
        }

        public static String ExtractZipFile(String fullPath)
        {
            try
            {
                using (FileStream fInStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                {
                    fullPath = ChangeExtensionToXml(fullPath);

                    using (GZipStream gZip = new GZipStream(fInStream, CompressionMode.Decompress))
                    {
                        try
                        {
                            using (FileStream fOutStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
                            {
                                byte[] tempBytes = new byte[4096];
                                int i;
                                while ((i = gZip.Read(tempBytes, 0, tempBytes.Length)) != 0)
                                {
                                    fOutStream.Write(tempBytes, 0, i);
                                }
                            }
                            gZip.Close();
                        }

                        catch (Exception ex)
                        {
                            // not zipped
                            if (ex.Message == "The archive entry was compressed using an unsupported compression method.")
                            {
                                fInStream.Seek(0, SeekOrigin.Begin);

                                using (FileStream fOutStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
                                {
                                    byte[] tempBytes = new byte[4096];
                                    int i;
                                    while ((i = fInStream.Read(tempBytes, 0, tempBytes.Length)) != 0)
                                    {
                                        fOutStream.Write(tempBytes, 0, i);
                                    }
                                }
                            }
                            else
                                throw new Exception($"An unexpected error occurred: {ex.Message}");
                        }
                    }

                    fInStream.Close();
                    return fullPath;
                }
            }
            catch (FileNotFoundException)
            {
                throw new Exception($"Error: The ZIP file '{fullPath}' was not found.");
            }
            catch (DirectoryNotFoundException)
            {
                throw new Exception($"Error: The destination directory '{fullPath}' is invalid.");
            }
        }
    }
}
