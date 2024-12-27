using System.IO.Compression;

namespace OptimateUpdateAssistant
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new OptimateUpdateAssistant());
        }
    }
    public class Functions
    {
        public string? location;
        public bool Verify(string source)
        {
            try
            {
                location = source;
                if (Path.HasExtension(location))
                {
                    if (File.Exists(location))
                    {
                        string dir = Directory.GetParent(location)!.FullName;
                        string file = Path.GetFileNameWithoutExtension(location);
                        string date = $"{DateTime.Now.Month}-{DateTime.Now.Day}-{DateTime.Now.Year}";
                        string time = $"{DateTime.Now.Hour}-{DateTime.Now.Minute}-{DateTime.Now.Second}";
                        string dst = Path.Combine(dir, $@"{file}_extract_{date}_{time}");
                        if (Directory.Exists(dst))
                        {
                            MessageBox.Show("Error: folder with same name as file",
                                "Please delete the folder which has the same name as the zip file and retry or select the folder option when prompted.",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                                );
                            return false;
                        }
                        else
                        {
                            ZipFile.ExtractToDirectory(location, dst);
                            location = dst;
                        }
                    }
                }
                string[] RT = Directory.GetDirectories(location, "RT", SearchOption.AllDirectories);
                bool isRT = location.Split('\\').Last().Equals("rt", StringComparison.InvariantCultureIgnoreCase);
                string[] INI = Directory.GetFiles(location, "project.ini", SearchOption.AllDirectories);

                if (isRT)
                {
                    RT = new string[1];
                    RT[0] = location;
                }

                if ((RT.Length > 0) && INI.Length > 0)
                {
                    if (!string.IsNullOrWhiteSpace(INI[0]) && !string.IsNullOrWhiteSpace(RT[0]))
                    {
                        if (File.Exists(INI[0]) && Directory.Exists(RT[0]))
                        {
                            if (INI[0].Contains(RT[0]))
                            {
                                location = INI[0];
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            catch(Exception e)
            {
                MessageBox.Show(e.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        public static void CopyDirectory(string source, string destination, bool recursive = true)
        {
            try
            {
                DirectoryInfo dir = new(source);
                if (dir.Exists)
                {
                    DirectoryInfo[] dirs = dir.GetDirectories();
                    Directory.CreateDirectory(destination);
                    foreach (FileInfo file in dir.GetFiles())
                    {
                        string fileDest = Path.Combine(destination, file.Name);
                        file.CopyTo(fileDest, true);
                    }
                    if (recursive)
                    {
                        foreach (DirectoryInfo subDir in dirs)
                        {
                            string newDir = Path.Combine(destination, subDir.Name);
                            CopyDirectory(subDir.FullName, newDir, true);
                        }
                    }
                }
            }
            catch(Exception e)
            {
                MessageBox.Show(
                    $"Error while moving directory {source} to {destination} with recursive movement set to {recursive}:\n{e}", 
                    "Directory Copy Error", 
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                return;
            }
        }
        public static void CopyFileArray(string[] filesToCopy, string newLocation, string oldLocation)
        {
            foreach (string file in filesToCopy)
            {
                string newName = Path.Combine(newLocation, file);
                string[] find = Directory.GetFiles(oldLocation, file, SearchOption.TopDirectoryOnly);
                if (find.Length > 0)
                {
                    string oldName = find[0];
                    File.Copy(oldName, newName, true);
                }
                else
                {
                    DialogResult errorResult = MessageBox.Show(
                        $"{file} missing or not found. Continue?",
                        "File Missing/Not Found",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                        );
                    if (errorResult == DialogResult.No) { throw new Exception("Operation cancelled by user."); }
                }
            }
        }
        public static void CopyFolderArray(string[] foldersToCopy, string newLocation, string oldLocation)
        {
            foreach (string folder in foldersToCopy)
            {
                string newName = Path.Combine(newLocation, folder);
                if (Directory.Exists(newName))
                {
                    Directory.Delete(newName, true);
                }
                string[] find = Directory.GetDirectories(oldLocation, folder, SearchOption.TopDirectoryOnly);
                if (find.Length > 0)
                {
                    string oldName = find[0];
                    CopyDirectory(oldName, newName);
                }
                else
                {
                    DialogResult errorResult = MessageBox.Show(
                        $"{folder} missing or not found. Continue?",
                        "File Missing/Not Found",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                        );
                    if (errorResult == DialogResult.No) { throw new Exception("Operation cancelled by user."); }
                }
            }
        }
        public static void RemoveReadOnly(string problemChild)
        {
            DirectoryInfo dir = new(problemChild);

            // fix the problem child at hand
            if (dir.Attributes.HasFlag(FileAttributes.ReadOnly))
            {
                dir.Attributes &= ~FileAttributes.ReadOnly;
            }

            // remove read only flag from all directories and subdirectories
            foreach (var sub in dir.GetDirectories("*", SearchOption.AllDirectories))
            {
                if (sub.Attributes.HasFlag(FileAttributes.ReadOnly))
                {
                    sub.Attributes &= ~FileAttributes.ReadOnly;
                }
            }

            // remove read only flag from all files in all subdirectories
            foreach (var file in dir.GetFiles("*", SearchOption.AllDirectories))
            {
                if (file.Attributes.HasFlag(FileAttributes.ReadOnly))
                {
                    file.Attributes &= ~FileAttributes.ReadOnly;
                }
            }
        }
    }
}
