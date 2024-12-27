using System.Diagnostics.Eventing.Reader;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using Microsoft.WindowsAPICodePack.Dialogs;

namespace OptimateUpdateAssistant
{
    public partial class OptimateUpdateAssistant : Form
    {
        private readonly Functions func = new();
        public OptimateUpdateAssistant()
        {
            InitializeComponent();
        }
        public void SrcPick(object sender, EventArgs e)
        {
            DialogResult result =  MessageBox.Show(
                "Is the updated runtime extracted?\n(Not required)",
                "RT Folder Check",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question
                );

            CommonOpenFileDialog cofd = new()
            {
                InitialDirectory = "C:\\",
                EnsureFileExists = true,
                EnsurePathExists = true
            };

            if (result != DialogResult.Cancel)
            {
                if (result == DialogResult.Yes)
                {
                    cofd.IsFolderPicker = true;
                    cofd.Title = "Select the Extracted RT Folder";
                }
                else
                {
                    cofd.IsFolderPicker = false;
                    cofd.Title = "Select the RT Zip File";
                    cofd.Filters.Add(new CommonFileDialogFilter("Zip File", "*.zip"));
                }

                CommonFileDialogResult dialog = cofd.ShowDialog();
                if (dialog == CommonFileDialogResult.Ok)
                {
                    DisableForm();
                    srcText.Text = cofd.FileName;
                    bool verified = func.Verify(srcText.Text);
                    if (verified)
                    {
                        srcText.Text = func.location;
                        srcVerify.Checked = true;
                        srcVerify.CheckState = CheckState.Checked;
                    }
                    else
                    {
                        srcVerify.Checked = false;
                        srcVerify.CheckState = CheckState.Unchecked;
                    }
                    EnableForm();
                }
            }
        }

        private void DstPick(object sender, EventArgs e)
        {
            CommonOpenFileDialog cofd = new()
            {
                InitialDirectory = "C:\\",
                EnsureFileExists = true,
                EnsurePathExists = true,
                IsFolderPicker = true,
                Title = "Select the RT Folder to Update"
            };

            CommonFileDialogResult dialog = cofd.ShowDialog();
            if (dialog == CommonFileDialogResult.Ok)
            {
                DisableForm();
                dstText.Text = cofd.FileName;
                bool verified = func.Verify(dstText.Text);
                if (verified)
                {
                    dstText.Text = func.location;
                    dstVerify.Checked = true;
                    dstVerify.CheckState = CheckState.Checked;
                }
                else
                {
                    dstVerify.Checked = false;
                    dstVerify.CheckState = CheckState.Unchecked;
                }
                EnableForm();
            }
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void Confirm_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show(
                    "Are you certain the file paths are correct?",
                    "Confirm File Paths",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.ServiceNotification
                    );
                if (result == DialogResult.Yes)
                {
                    DisableForm();
                    string srcFolder = srcText.Text[..(srcText.Text.LastIndexOf("RT") + "RT".Length)];
                    string tmpFolder = Path.Combine(dstText.Text[..dstText.Text.LastIndexOf("RT")], ".tmp");
                    string dstFolder = dstText.Text[..(dstText.Text.LastIndexOf("RT") + "RT".Length)];
                    string RT = "\\FILES\\zenon\\system";
                    string oldRT = dstFolder + "\\" + RT;
                    string date = $"{DateTime.Now.Month}-{DateTime.Now.Day}-{DateTime.Now.Year}";
                    string time = $"{DateTime.Now.Hour}-{DateTime.Now.Minute}-{DateTime.Now.Second}";
                    string backupFolder = $@"{dstFolder}_backup_{date}_{time}.zip";
                    string[] filesToCopy = ["rezepturen.cmp", "password.cmp"];
                    string[] foldersToCopy = ["rgm_fb", "rt_profiles"];

                    // always create a backup. if more than 10 exist, delete the oldest.
                    ZipFile.CreateFromDirectory(dstFolder, backupFolder);
                    string[] backups = Directory.GetFiles(Path.GetDirectoryName(dstFolder)!, "*_backup_*", SearchOption.TopDirectoryOnly);
                    if (backups.Length > 10)
                    {
                        File.Delete(backups[0]);
                    }

                    Directory.CreateDirectory(tmpFolder);
                    Functions.CopyFileArray(filesToCopy, tmpFolder, oldRT);
                    Functions.CopyFolderArray(foldersToCopy, tmpFolder, oldRT);
                    Functions.RemoveReadOnly(dstFolder);
                    Directory.Delete(dstFolder, true);
                    Directory.Move(srcFolder, dstFolder);
                    Functions.CopyFileArray(filesToCopy, oldRT, tmpFolder);
                    Functions.CopyFolderArray(foldersToCopy, oldRT, tmpFolder);
                    Directory.Delete(tmpFolder, true);

                    string[] extractions = Directory.GetDirectories(Directory.GetParent(Directory.GetParent(srcFolder)!.FullName)!.FullName, "*_extract_*", SearchOption.AllDirectories);
                    if (extractions.Length > 0)
                    {
                        foreach (string extraction in extractions)
                        {
                            Directory.Delete(extraction, true);
                        }
                    }

                    MessageBox.Show(
                        "Update Completed. Please launch Optimate and verify the update was successful.",
                        "Update Completed.",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Asterisk
                        );

                    EnableForm();
                }
            }
            catch(Exception ex)
            {
                EnableForm();
                MessageBox.Show(ex.Message, "Critical Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisableForm()
        {
            UseWaitCursor = true;
            srcText.Enabled = false;
            dstText.Enabled = false;
            confirm.Enabled = false;
            cancel.Enabled = false;
            this.ControlBox = false;
        }

        private void EnableForm()
        {
            UseWaitCursor = false;
            srcText.Enabled = true;
            dstText.Enabled = true;
            confirm.Enabled = true;
            cancel.Enabled = true;
            this.ControlBox = true;
        }
    }
}
