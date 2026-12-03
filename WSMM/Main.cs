using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.IO.Packaging;
using System.Net;
using System.Numerics;
using System.Reflection;
using System.Resources;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using UAssetAPI;
using UAssetAPI.Kismet.Bytecode.Expressions;
using UAssetAPI.UnrealTypes;
using UAssetAPI.Unversioned;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WSMM
{
    public partial class Main : Form
    {
        private bool mouseDown = false;
        private Point lastLocation;

        private string LoadedWLVersion = string.Empty;
        private string LoadedUEVersion = string.Empty;
        private string LoadedWLPath = string.Empty;

        private int ChangesMade = 0;
        private bool StartingUp = true;
        private bool HasOldChanges = false;

        private string WLMM_Version = "1.6.1";
        private string Datatable_Version = string.Empty;
        private string DLSS5_BaseFilesVersion = string.Empty;
        private string DLSS5_BaseFilesLatestVersion = string.Empty;
        private Uri DLSS5_BaseFilesURL;
        private string DLSS5_BaseFilesDLS = string.Empty;
        private string DLSS5_BaseFilesDLSize = string.Empty;
        private string DLSS5_AddonVersion = string.Empty;
        private string DLSS5_AddonLatestVersion = string.Empty;
        private Uri DLSS5_AddonURL;
        private string DLSS5_AddonDLS = string.Empty;
        private string DLSS5_AddonDLSize = string.Empty;
        string BuildLog = string.Empty;

        public string prevIconPath = string.Empty;
        public string prevPakPath = string.Empty;
        public string prevAutoModPath = string.Empty;
        public string prevModPath = string.Empty;
        List<string> LoadedMods = new List<string>();
        List<string> SavedChanges = new List<string>();

        int SelectedModID = 0;

        string DTVersion = "";
        string DTLink = "";
        string SupVers = "";
        bool SkippedDTs = false;

        bool MMMode = false;

        Uri LuckyUpdateLink;
        Uri UpdateDataLink;

        string ModPackPath = string.Empty;

        bool TutorialEnabled = true;

        public bool DeleteWLMMAfterDownload = false;
        bool SaveSessionOnExit = true;

        string LastSuccessfullBuild = "Never";
        bool MoviesDisabled = false;
        bool WriteDebugFiles = false;

        // In memory DT Generation
        string InMem_ClothesJSON = string.Empty;
        string InMem_OutfitsJSON = string.Empty;
        string InMem_CustomizationJSON = string.Empty;
        string InMem_GFurJSON = string.Empty;
        string InMem_PropsJSON = string.Empty;
        string InMem_TattoosJSON = string.Empty;
        string InMem_NPCData_SandboxJSON = string.Empty;
        string InMem_NPCStaticDataJSON = string.Empty;

        //Panel, Picturebox, Label(Name), Label(Error), Label(Version), Label(SupportedVersions), Label(Author), LinkLabel(Remove), LinkLabel(Link), Checkbox
        Panel[] Mod_Panel = new Panel[500];
        PictureBox[] Mod_Icon = new PictureBox[500];
        Label[] Mod_NameLabel = new Label[500];
        Label[] Mod_ErrorLabel = new Label[500];
        Label[] Mod_VersionLabel = new Label[500];
        Label[] Mod_SupportedVersionsLabel = new Label[500];
        Label[] Mod_CharactersLabel = new Label[500];
        LinkLabel[] Mod_ContainsLabel = new LinkLabel[500];
        Label[] Mod_AuthorLabel = new Label[500];
        LinkLabel[] Mod_RemoveButton = new LinkLabel[500];
        LinkLabel[] Mod_ReloadButton = new LinkLabel[500];
        LinkLabel[] Mod_EditButton = new LinkLabel[500];
        LinkLabel[] Mod_LinkButton = new LinkLabel[500];
        CheckBox[] Mod_EnabledCB = new CheckBox[500];
        string[] Mod_WLMMPath = new string[500];
        string[] Mod_Categories = new string[500];
        List<string>[] Mod_Dependencies = new List<string>[500];
        List<string>[] Mod_Incompatibilities = new List<string>[500];

        List<int> Mod_Entries = new List<int>();
        int Mod_CurrentEntryID = 0;

        System.Windows.Forms.Button[] Cat_Button = new System.Windows.Forms.Button[20];
        FlowLayoutPanel[] Cat_Flow = new FlowLayoutPanel[20];
        int Cat_CurrentEntryID = 0;
        List<int> Cat_Entries = new List<int>();

        public List<string> Categories_List = new List<string>();

        List<string> MarketplaceMods = new List<string>();

        List<string> PakWhitelist = new List<string>();

        List<string> ExternalMods = new List<string>();
        Dictionary<string, string> ExternalModsPaths = new Dictionary<string, string>();
        Dictionary<string, string> ExternalModsWLs = new Dictionary<string, string>();

        public Main()
        {
            InitializeComponent();
        }

        private void Close_Button_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Close_Button_MouseEnter(object sender, EventArgs e)
        {
            Close_Button.Image = Properties.Resources.Close_Icon_Hover;
        }

        private void Close_Button_MouseLeave(object sender, EventArgs e)
        {
            Close_Button.Image = Properties.Resources.Close_Icon;
        }

        private void TitlePanel_MouseDown(object sender, MouseEventArgs e)
        {
            mouseDown = true;
            lastLocation = e.Location;
        }

        private void TitlePanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (mouseDown)
            {
                this.Location = new Point(
                    (this.Location.X - lastLocation.X) + e.X, (this.Location.Y - lastLocation.Y) + e.Y);
                this.Update();
            }
        }

        private void TitlePanel_MouseUp(object sender, MouseEventArgs e)
        {
            mouseDown = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, ClientRectangle, Color.Black, ButtonBorderStyle.Solid);
        }

        public static void CopyDirectory(string sourceDirectory, string targetDirectory)
        {
            DirectoryInfo diSource = new DirectoryInfo(sourceDirectory);
            DirectoryInfo diTarget = new DirectoryInfo(targetDirectory);

            CopyAll(diSource, diTarget);
        }

        public static void CopyAll(DirectoryInfo source, DirectoryInfo target)
        {
            Directory.CreateDirectory(target.FullName);

            foreach (FileInfo fi in source.GetFiles())
            {
                fi.CopyTo(Path.Combine(target.FullName, fi.Name), true);
            }

            foreach (DirectoryInfo diSourceSubDir in source.GetDirectories())
            {
                DirectoryInfo nextTargetSubDir =
                    target.CreateSubdirectory(diSourceSubDir.Name);
                CopyAll(diSourceSubDir, nextTargetSubDir);
            }
        }

        private void ModCreator_Button_Click(object sender, EventArgs e)
        {
            ModCreator ModCreator_Form = new ModCreator();
            ModCreator_Form.Show();
            ModCreator_Form.TransferInfo(LoadedWLPath, LoadedWLVersion, LoadedUEVersion, this);
        }

        private void Mod_RemoveButtonClick(object sender, EventArgs e)
        {
            LinkLabel? Casted = sender as LinkLabel;
        }
        private void Mod_LinkButtonClick(object sender, EventArgs e)
        {
            LinkLabel? Casted = sender as LinkLabel;
        }

        private void LoadGame_Button_Click(object sender, EventArgs e)
        {
            SelectWLVersion_Panel.Show();
            SelectWLVersionPath_TB.Text = "None";
            SelectWLVersion_CB.Text = "Please specify version...";
            SelectWLVersionUEV_TB.Text = "None";
            SelectWLVersion_Panel.BringToFront();
            Tutorial_1.Hide();
        }

        private void SelectWLVersion_CloseButton_MouseEnter(object sender, EventArgs e)
        {
            SelectWLVersion_CloseButton.Image = Properties.Resources.Close_Icon_Hover;
        }

        private void SelectWLVersion_CloseButton_MouseLeave(object sender, EventArgs e)
        {
            SelectWLVersion_CloseButton.Image = Properties.Resources.Close_Icon;
        }

        private void SelectWLVersionBrowse_Button_Click(object sender, EventArgs e)
        {
            if (openFileDialog2.ShowDialog() == DialogResult.OK)
            {
                if (openFileDialog2.FileName.EndsWith(".exe"))
                {
                    string CleanFileName = Path.GetFileName(openFileDialog2.FileName);
                    string CleanPath = Path.GetDirectoryName(openFileDialog2.FileName);

                    if (File.Exists(CleanPath + @"\WildLifeC\Content\Paks\WildLifeC-Windows.pak"))
                    {
                        bool FoundVersion = false;
                        bool NotSupported = true;
                        string Version = string.Empty;
                        string Version_Creation = string.Empty;
                        string Version_Edit = string.Empty;
                        foreach (string S in SelectWLVersion_CB.Items)
                        {
                            if (openFileDialog2.FileName.Contains(S))
                            {
                                MessageBox.Show("Found Wild Life version.", "Wild Life Mod Manager", MessageBoxButtons.OK);
                                SelectWLVersion_CB.Text = S.ToString();
                                Version = S.ToString();
                                FoundVersion = true;
                                NotSupported = false;
                                break;
                            }
                        }

                        if (FoundVersion == false)
                        {
                            DateTime CreationDate = File.GetCreationTime(CleanPath + @"\WildLifeC\Content\Paks\WildLifeC-Windows.pak");
                            string zeroPadded_Month = CreationDate.Month.ToString();
                            if (zeroPadded_Month.Length == 1) { zeroPadded_Month = zeroPadded_Month.Insert(0, "0"); }
                            string zeroPadded_Day = CreationDate.Day.ToString();
                            if (zeroPadded_Day.Length == 1) { zeroPadded_Day = zeroPadded_Day.Insert(0, "0"); }
                            Version_Creation = CreationDate.Year.ToString() + "." + zeroPadded_Month + "." + zeroPadded_Day + "_Shipping_Full_Build_1";

                            DateTime EditDate = File.GetLastWriteTime(CleanPath + @"\WildLifeC\Content\Paks\WildLifeC-Windows.pak");
                            zeroPadded_Month = EditDate.Month.ToString();
                            if (zeroPadded_Month.Length == 1) { zeroPadded_Month = zeroPadded_Month.Insert(0, "0"); }
                            zeroPadded_Day = EditDate.Day.ToString();
                            if (zeroPadded_Day.Length == 1) { zeroPadded_Day = zeroPadded_Day.Insert(0, "0"); }
                            Version_Edit = EditDate.Year.ToString() + "." + zeroPadded_Month + "." + zeroPadded_Day + "_Shipping_Full_Build_1";

                            FoundVersion = true;
                        }

                        foreach (string S in SelectWLVersion_CB.Items)
                        {
                            if (S == Version_Creation)
                            {
                                Version = Version_Creation;
                                FoundVersion = true;
                                NotSupported = false;
                            }
                            else if (S == Version_Edit)
                            {
                                Version = Version_Edit;
                                FoundVersion = true;
                                NotSupported = false;
                            }
                        }

                        SelectWLVersionPath_TB.Text = openFileDialog2.FileName.ToString();
                        if (FoundVersion == false)
                        {
                            MessageBox.Show("Couldn't find Wild Life version.\nPlease manually specify version.", "Wild Life Mod Manager", MessageBoxButtons.OK);
                            SelectWLVersion_CB.Text = "Please specify version...";
                        }
                        else if (NotSupported == true)
                        {
                            MessageBox.Show("This version of Wild Life is not supported.\nPlease manually specify version." + Version, "Wild Life Mod Manager", MessageBoxButtons.OK);
                            SelectWLVersion_CB.Text = "Please specify version...";
                        }
                    }
                    else
                    {
                        MessageBox.Show("Couldn't find a Wild Life instance.\nMake sure you select the WildLifeC.exe in the root folder.", "Wild Life Mod Manager", MessageBoxButtons.OK);
                    }
                }
            }
        }

        private void SelectWLVersion_CloseButton_Click(object sender, EventArgs e)
        {
            SelectWLVersion_Panel.Hide();
        }

        private void SelectWLVersionConfirm_Button_Click(object sender, EventArgs e)
        {
            if (SelectWLVersionPath_TB.Text.EndsWith(".exe") && SelectWLVersion_CB.Text != "Please specify version...")
            {
                SelectWLVersion_Panel.Hide();

                //Clear Mods
                foreach (int EntryID in Mod_Entries)
                {
                    AddChange("Cleared mod: " + Mod_NameLabel[EntryID].Text);

                    Mod_Icon[EntryID].Dispose();
                    Mod_NameLabel[EntryID].Dispose();
                    Mod_ErrorLabel[EntryID].Dispose();
                    Mod_VersionLabel[EntryID].Dispose();
                    Mod_SupportedVersionsLabel[EntryID].Dispose();
                    Mod_CharactersLabel[EntryID].Dispose();
                    Mod_ContainsLabel[EntryID].Dispose();
                    Mod_AuthorLabel[EntryID].Dispose();
                    Mod_RemoveButton[EntryID].Dispose();
                    Mod_ReloadButton[EntryID].Dispose();
                    Mod_EditButton[EntryID].Dispose();
                    Mod_LinkButton[EntryID].Dispose();
                    Mod_EnabledCB[EntryID].Dispose();
                    Mod_Panel[EntryID].Dispose();
                    Mod_WLMMPath[EntryID] = string.Empty;
                    Mod_Categories[EntryID] = string.Empty;
                }
                Mod_Entries.Clear();
                Mod_CurrentEntryID = 0;

                //Clear Cats
                foreach (int EntryID in Cat_Entries)
                {
                    Cat_Button[EntryID].Dispose();
                    if (Cat_Flow[EntryID] != null)
                    {
                        Cat_Flow[EntryID].Dispose();
                    }
                }
                Cat_Entries.Clear();
                Cat_CurrentEntryID = 0;

                NoModsFound_Label.Show();

                LoadGameVersion(Path.GetDirectoryName(SelectWLVersionPath_TB.Text), SelectWLVersion_CB.Text, SelectWLVersionUEV_TB.Text);
            }
        }

        private void LoadGameVersion(string Path, string Version, string UEV)
        {
            LoadedWLPath = Path;
            LoadedWLVersion = Version;
            LoadedUEVersion = UEV;

            // Check UE version if empty
            if (LoadedUEVersion == string.Empty)
            {
                LoadedUEVersion = GetVersionInfo(LoadedWLVersion, "Engine");
            }

            WLVersionLoaded_Label.Text = LoadedWLVersion + " - " + LoadedUEVersion;
            LoadDataTables();
            LoadMappings();
            LoadCategories();

            LoadBuildSettings();

            CreateCoreFiles();

            //Enable Buttons
            ToggleButtons(true);

            NoGameLoaded_Panel.Visible = false;
            ModFlow_Panel.AllowDrop = true;

            StartingUp = false;
            SaveSession();
            SaveBuildSettings();

            //Load Mods
            NoModsFound_Label.Visible = true;
            LoadMods();

            LoadExternalMods();

            if (DT_Updater_Panel.Visible == true)
            {
                ToggleButtons(false);
            }
        }

        private void CreateCoreFiles()
        {
            if (Directory.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion) == false)
            {
                Directory.CreateDirectory(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Staging");
                Directory.CreateDirectory(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Mod Creator");
                Directory.CreateDirectory(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Mod Creator\AutoMod");
                Directory.CreateDirectory(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded");
                Directory.CreateDirectory(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod");
            }
        }

        private void LoadCategories()
        {
            Categories_List.Clear();
            if (File.Exists(Application.StartupPath + @"System\Categories.ini"))
            {
                Categories_List.AddRange(File.ReadAllLines(Application.StartupPath + @"System\Categories.ini"));
            }
            else
            {
                Categories_List.Add("Other");
            }
        }

        private void Main_Load(object sender, EventArgs e)
        {
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
            Application.EnableVisualStyles();
            //Set title
            this.Text = "Wild Life Mod Manager - v." + WLMM_Version;
            TitleLabel.Text = "Wild Life Mod Manager - v." + WLMM_Version;

            if (HasMissingDLLS() == true)
            {
                MessageBox.Show("Missing core DLLs.\nPlease re-extract the .zip file.", "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }

            CreateMissingFolders();

            //Version Check
            CheckForUpdate();
            LoadSupportedVersions();

            Debug.WriteLine(Application.StartupPath + @"System\External");
            Debug.WriteLine(Application.StartupPath);
            Debug.WriteLine(@"System\External");
        }

        private void LoadSupportedVersions()
        {
            if (File.Exists(Application.StartupPath + @"System\SupportedVersions.ini"))
            {
                SelectWLVersion_CB.Items.Clear();
                string[] Temp = File.ReadAllLines(Application.StartupPath + @"System\SupportedVersions.ini");
                foreach (string s in Temp)
                {
                    SelectWLVersion_CB.Items.Add(GetSlice(s, "#", 0));
                }
            }
            else
            {
                SelectWLVersion_CB.Items.Clear();
                SelectWLVersion_CB.Items.Add("All Versions");
            }
        }

        private void LoadDatatableVersion()
        {
            if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\Version.dat"))
            {
                Datatable_Version = LoadedWLVersion + " - " + File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\Version.dat");
            }
        }

        private async void GetDTDownloadAmount(string DTName)
        {
            if (DT_Updater_DownloadsLabel.Text != "Downloaded many times")
            {
                return;
            }
            try
            {
                string ModInfo = "";

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("WLMM");
                    HttpResponseMessage response = await client.GetAsync("https://wlmm-worker.luckybot.one/?action=GET&" + "modName=" + DTName);
                    response.EnsureSuccessStatusCode();
                    ModInfo = await response.Content.ReadAsStringAsync();
                }
                string DLAmount = GetSlice(ModInfo, ":", 999).TrimEnd('}');
                DT_Updater_DownloadsLabel.Text = "Downloaded " + DLAmount + " times";
            }
            catch (Exception ex)
            {
                DT_Updater_DownloadsLabel.Text = "Downloaded many times";
            }
        }

        private async void IncrementDownloadAmount(string DTName)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("WLMM");
                    HttpResponseMessage response = await client.GetAsync("https://wlmm-worker.luckybot.one/?action=DL&" + "modName=" + DTName);
                    response.EnsureSuccessStatusCode();
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message, "WLMM DATABASE Error");
            }
        }

        private async void CheckForUpdate()
        {
            try
            {
                string ThisVersion = WLMM_Version;
                string Data = "";
                string LatestVersion = "";
                string MM = "";
                string MMInfo = "";
                string MMMessage = "";
                string GithubLink = "";
                string Categories = "";
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("WildLifeModManager");
                    HttpResponseMessage response = await client.GetAsync("https://gist.githubusercontent.com/Lucky-ImF/cb6aa813b89cb5f73708a487968efeac/raw/WLMM_Data2.0.txt");
                    response.EnsureSuccessStatusCode();
                    Data = await response.Content.ReadAsStringAsync();
                }

                string[] TempArray = Data.Split(new string[] { "\r\n", "\r", "\n" }, StringSplitOptions.TrimEntries);
                foreach (string line in TempArray)
                {
                    if (line.StartsWith("LatestVersion:"))
                    {
                        LatestVersion = line.Replace("LatestVersion:", "").Trim();
                    }
                    else if (line.StartsWith("LatestGithub:"))
                    {
                        GithubLink = line.Replace("LatestGithub:", "").Trim();
                    }
                    else if (line.StartsWith("WS_Invite:"))
                    {
                        WildSanctum_Link.Tag = line.Replace("WS_Invite:", "").Trim();
                    }
                    else if (line.StartsWith("WS_Post:"))
                    {
                        WLMMPost_Link.Tag = line.Replace("WS_Post:", "").Trim();
                    }
                    else if (line.StartsWith("Maintenance:"))
                    {
                        MM = line.Replace("Maintenance:", "").Trim();
                    }
                    else if (line.StartsWith("MaintenanceTitle:"))
                    {
                        MMInfo = line.Replace("MaintenanceTitle:", "").Trim();
                    }
                    else if (line.StartsWith("MaintenanceMsg:"))
                    {
                        MMMessage = line.Replace("MaintenanceMsg:", "").Trim();
                    }
                    else if (line.StartsWith("SupportedVersions:"))
                    {
                        SupVers = line.Replace("SupportedVersions:", "").Trim();
                        // Check if supported versions file is same or exists
                        string LiveVersions = "";
                        foreach (string s in SupVers.Split("*", StringSplitOptions.TrimEntries))
                        {
                            LiveVersions += s + "\r\n";
                        }
                        LiveVersions = LiveVersions.Trim();
                        if (File.Exists(Application.StartupPath + @"System\SupportedVersions.ini"))
                        {
                            string CurrentVersionFile = File.ReadAllText(Application.StartupPath + @"System\SupportedVersions.ini");
                            if (LiveVersions != CurrentVersionFile)
                            {
                                File.WriteAllText(Application.StartupPath + @"System\SupportedVersions.ini", LiveVersions);
                                Debug.WriteLine("Writing new SupportedVersions.ini");
                            }
                        }
                        else
                        {
                            File.WriteAllText(Application.StartupPath + @"System\SupportedVersions.ini", LiveVersions);
                            Debug.WriteLine("Creating new SupportedVersions.ini");
                        }
                    }
                    else if (line.StartsWith("UpdaterDownload:"))
                    {
                        LuckyUpdateLink = new Uri(line.Replace("UpdaterDownload:", "").Trim());
                    }
                    else if (line.StartsWith("UpdaterData:"))
                    {
                        UpdateDataLink = new Uri(line.Replace("UpdaterData:", "").Trim());
                    }
                    else if (line.StartsWith("Categories:"))
                    {
                        Categories = line.Replace("Categories:", "").Trim();
                        // Check if categories are same
                        string LiveCategories = "";
                        foreach (string s in Categories.Split("*", StringSplitOptions.TrimEntries))
                        {
                            LiveCategories += s + "\r\n";
                        }
                        LiveCategories = LiveCategories.Trim();
                        if (File.Exists(Application.StartupPath + @"System\Categories.ini"))
                        {
                            string CurrentCatFile = File.ReadAllText(Application.StartupPath + @"System\Categories.ini");
                            if (LiveCategories != CurrentCatFile)
                            {
                                File.WriteAllText(Application.StartupPath + @"System\Categories.ini", LiveCategories);
                                Debug.WriteLine("Writing new Categories.ini");
                            }
                        }
                        else
                        {
                            File.WriteAllText(Application.StartupPath + @"System\Categories.ini", LiveCategories);
                            Debug.WriteLine("Creating new Categories.ini");
                        }
                    }
                    else if (line.StartsWith("DLSS5BaseVersion:"))
                    {
                        DLSS5_BaseFilesLatestVersion = line.Replace("DLSS5BaseVersion:", "").Trim();
                        DLSS5_BaseFilesLatest.Text = DLSS5_BaseFilesLatestVersion;
                    }
                    else if (line.StartsWith("DLSS5BaseURL:"))
                    {
                        DLSS5_BaseFilesURL = new Uri(line.Replace("DLSS5BaseURL:", "").Trim());
                    }
                    else if (line.StartsWith("DLSS5AddonVersion:"))
                    {
                        DLSS5_AddonLatestVersion = line.Replace("DLSS5AddonVersion:", "").Trim();
                        DLSS5_AddonLatest.Text = DLSS5_AddonLatestVersion;
                    }
                    else if (line.StartsWith("DLSS5AddonURL:"))
                    {
                        DLSS5_AddonURL = new Uri(line.Replace("DLSS5AddonURL:", "").Trim());
                    }
                    else if (line.StartsWith("DLSS5AddonDevURL:"))
                    {
                        DLSS5_AddonDevLink.Tag = new Uri(line.Replace("DLSS5AddonDevURL:", "").Trim());
                    }
                }

                if (ThisVersion != LatestVersion)
                {
                    UpdateLink.Text = "New version " + LatestVersion + " available! Click here to update!";
                    UpdateLink.Show();

                    System.Windows.Forms.Timer HidePanelTimer = new System.Windows.Forms.Timer();
                    HidePanelTimer.Interval = 3000;
                    HidePanelTimer.Tick += (s, ev) =>
                    {
                        HidePanelTimer.Stop();
                        ProgressPanel.Hide();
                        HidePanelTimer.Dispose();
                    };
                    if (!File.Exists("LuckyUpdater.exe"))
                    {
                        HidePanelTimer.Start();
                        ProgressPanel.Show();
                        ProgressInfo_Label.Text = "Downloading LuckyUpdater...";
                        BuildModProgress_PB.Value = 0;
                        BuildModProgress_PB.Maximum = 100;
                        await DownloadFileAsync(LuckyUpdateLink, "LuckyUpdater.exe", pct =>
                        {
                            BuildModProgress_PB.Invoke((System.Windows.Forms.MethodInvoker)(() => BuildModProgress_PB.Value = Math.Min(100, Math.Max(0, pct))));
                        });
                    }
                    if (!File.Exists("UpdateData.ini"))
                    {
                        HidePanelTimer.Start();
                        ProgressPanel.Show();
                        ProgressInfo_Label.Text = "Downloading Update Data...";
                        BuildModProgress_PB.Value = 0;
                        BuildModProgress_PB.Maximum = 100;
                        await DownloadFileAsync(UpdateDataLink, "UpdateData.ini", pct =>
                        {
                            BuildModProgress_PB.Invoke((System.Windows.Forms.MethodInvoker)(() => BuildModProgress_PB.Value = Math.Min(100, Math.Max(0, pct))));
                        });
                    }
                }
                else
                {
                    if (File.Exists("LuckyUpdater.exe"))
                    {
                        File.Delete("LuckyUpdater.exe");
                    }
                    if (File.Exists("UpdateData.ini"))
                    {
                        File.Delete("UpdateData.ini");
                    }
                }

                if (MM == "True")
                {
                    MM_Panel.Show();
                    MM_Info.Text = MMInfo;
                    MM_Message.Text = MMMessage.Replace("(nl)", "\r\n");
                    Marketplace_Button.Enabled = false;
                    DT_Updater_DownloadButton.Enabled = false;
                    MMMode = true;
                    MM_Panel.BringToFront();
                }
            }
            catch (Exception ex)
            {
                UpdateLink.Text = "Unable to check for new version.";
                UpdateLink.LinkColor = Color.LightCoral;
                UpdateLink.VisitedLinkColor = Color.LightCoral;

                MM_Panel.Show();
                MM_Info.Text = "Unable to check for new version.";
                MM_Message.Text = "Is your network down or firewall blocking WLMM?\r\nIf not, check the WLMM post on Discord for info/help.\r\nException:\r\n" + ex.Message;
            }

            LoadSupportedVersions();

            LoadSession();
        }

        private void ToggleButtons(bool State)
        {
            ReloadMods_Button.Visible = State;
            EnableMods_Button.Visible = State;
            DisableMods_Button.Visible = State;
            RemoveMods_Button.Visible = State;
            AddMod_Button.Visible = State;

            BuildSettings_Button.Enabled = State;
            ModCreator_Button.Enabled = State;
            MetaDataPatcher_Button.Enabled = State;
            OpenWLFolder_Button.Enabled = State;
            LaunchWL_Button.Enabled = State;
            RefreshBuildSettings_Button.Enabled = State;
            ReloadMods_Button.Enabled = State;
            EnableMods_Button.Enabled = State;
            DisableMods_Button.Enabled = State;
            RemoveMods_Button.Enabled = State;
            AddMod_Button.Enabled = State;
            if (MMMode == false)
            {
                Marketplace_Button.Enabled = State;
            }
            MarketplaceEditor_Button.Enabled = State;
            TransferModsOpen_Button.Enabled = State;
            ModCreator_Button.Enabled = State;
            BuildMods_Button.Enabled = State;
            CreateBuildLog_Button.Enabled = State;
            OpenBuildLog_Button.Enabled = State;
            LoadGame_Button.Enabled = State;
            CreateModPack_Button.Enabled = State;
            ModPack_Add_Button.Enabled = State;
            ModPack_Close_Button.Enabled = State;
        }

        private async Task DownloadFileAsync(Uri uri, string destinationPath, Action<int> progress)
        {
            using (var client = new HttpClient())
            using (var response = await client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                var contentLength = response.Content.Headers.ContentLength ?? -1L;
                using (var contentStream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                using (var fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true))
                {
                    var buffer = new byte[81920];
                    long totalRead = 0;
                    int read;
                    while ((read = await contentStream.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false)) > 0)
                    {
                        await fileStream.WriteAsync(buffer, 0, read).ConfigureAwait(false);
                        totalRead += read;

                        if (contentLength > 0)
                        {
                            var percent = (int)((totalRead * 100) / contentLength);
                            progress?.Invoke(percent);
                        }
                    }
                    if (contentLength <= 0) progress?.Invoke(100);
                }
            }
        }

        async void DownloadDatatables(string url, string version)
        {
            DTDownload_Progress.Value = 0;
            DT_Updater_ProgressLabel.Text = "Downloading DataTables..";

            string DTFileName = "DT_" + LoadedWLVersion + ".zip";
            try
            {
                string tempDir = Path.Combine(Application.StartupPath, "Temp");
                if (!Directory.Exists(tempDir))
                {
                    Directory.CreateDirectory(tempDir);
                }

                Uri fileLink = new Uri(url);
                string destPath = Path.Combine(tempDir, DTFileName);

                if (File.Exists(destPath))
                {
                    File.Delete(destPath);
                }

                await DownloadFileAsync(fileLink, destPath, pct =>
                {
                    DTDownload_Progress.Invoke((System.Windows.Forms.MethodInvoker)(() => DTDownload_Progress.Value = Math.Min(100, Math.Max(0, pct))));
                });

                DT_Updater_ProgressLabel.Invoke((System.Windows.Forms.MethodInvoker)(() => DT_Updater_ProgressLabel.Text = "Installing DataTables.."));
                DTDownload_Progress.Invoke((System.Windows.Forms.MethodInvoker)(() => DTDownload_Progress.Value = 100));
                Application.DoEvents();

                if (File.Exists(destPath))
                {
                    InstallDatatables(destPath, version);
                }
            }
            catch (Exception ex)
            {
                string tempDir = Path.Combine(Application.StartupPath, "Temp");
                if (Directory.Exists(tempDir))
                {
                    try
                    {
                        Directory.Delete(tempDir, true);
                    }
                    catch
                    {

                    }
                }

                DT_Updater_Panel.Hide();
                MessageBox.Show(ex.Message, "WLMM Download Error\n" + ex.Message);
                ToggleButtons(true);
            }
        }

        private void BuildSettings_Button_Click(object sender, EventArgs e)
        {
            BuildSettings_Panel.Show();
            if (BuildSettings_Button.Text == "Close")
            {
                BuildSettings_Button.Text = "Build Settings";
                BuildSettings_Panel.Hide();
                SaveBuildSettings();
            }
            else
            {
                BuildSettings_Button.Text = "Close";
                BuildSettings_Panel.Show();
            }
        }

        private void BuildSettingsDTFolder_Button_Click(object sender, EventArgs e)
        {
            Process.Start("explorer.exe", Application.StartupPath + @"DataTables\" + LoadedWLVersion);
        }

        private void LoadMappings()
        {
            BS_Mappings.Items.Clear();
            BS_Mappings.Text = "";
            try
            {
                foreach (string file in Directory.EnumerateFiles(Application.StartupPath + @"Mappings", "*.usmap"))
                {
                    BS_Mappings.Items.Add(Path.GetFileName(file));
                    if (BS_Mappings.Text == "" && Path.GetFileName(file) == LoadedWLVersion + ".usmap")
                    {
                        BS_Mappings.Text = Path.GetFileName(file);
                        SaveBuildSettings();
                    }
                }
            }
            catch (Exception)
            {
                BS_Mappings.Text = "";
            }
        }

        private void LoadDataTables()
        {
            bool OverwriteExistingBS = false;
            BS_BaseClothesOutfitFile.Items.Clear();
            BS_BaseClothesOutfitFile.Text = "";
            BS_BaseGameCharacterOutfitFile.Items.Clear();
            BS_BaseGameCharacterOutfitFile.Text = "";
            BS_BaseGameCharacterCustomizationFile.Items.Clear();
            BS_BaseGameCharacterCustomizationFile.Text = "";
            BS_BaseGameSandboxPropsFile.Items.Clear();
            BS_BaseGameSandboxPropsFile.Text = "";
            BS_BaseGameTattooFile.Items.Clear();
            BS_BaseGameTattooFile.Text = "";

            string CurrentDTVersion = "None";
            string LatestDTVersion = "None";

            if (Directory.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion))
            {
                if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\Version.dat"))
                {
                    CurrentDTVersion = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\Version.dat");
                }
                if (File.Exists(Application.StartupPath + @"System\SupportedVersions.ini"))
                {
                    LatestDTVersion = GetVersionInfo(LoadedWLVersion, "DataTableVersion");
                    DTLink = GetVersionInfo(LoadedWLVersion, "DataTableURL");
                    DTVersion = LatestDTVersion;
                }
                if (CurrentDTVersion != LatestDTVersion && SkippedDTs == false)
                {
                    GetDTDownloadAmount("DT_" + LoadedWLVersion);
                    ToggleButtons(false);
                    DT_Updater_Panel.Show();
                    DT_Updater_Panel.BringToFront();
                    DT_Updater_VersionLabel.Text = CurrentDTVersion + " > " + LatestDTVersion;
                    if (TutorialEnabled == true)
                    {
                        Tutorial_0.Show();
                        Tutorial_0.BringToFront();
                        Tutorial_1.Hide();
                    }
                    return;
                }

                try
                {
                    foreach (string file in Directory.EnumerateFiles(Application.StartupPath + @"DataTables\" + LoadedWLVersion, "DT_ClothesOutfit_*.json"))
                    {
                        if (file.Contains("DT_ClothesOutfit_Generated") == false && file.Contains("DT_ClothesOutfit_Entry_Default") == false && file.Contains("DT_ClothesOutfit_Entry_FurMask") == false && file.Contains("DT_ClothesOutfit_Debug") == false)
                        {
                            BS_BaseClothesOutfitFile.Items.Add(Path.GetFileName(file));
                        }
                    }
                    if (BS_BaseClothesOutfitFile.Items.Count >= 1 && BS_BaseClothesOutfitFile.Text == "")
                    {
                        BS_BaseClothesOutfitFile.Text = BS_BaseClothesOutfitFile.Items[0].ToString();
                        OverwriteExistingBS = true;
                    }
                }
                catch (Exception)
                {
                    BS_BaseClothesOutfitFile.Text = "";
                }

                try
                {
                    foreach (string file in Directory.EnumerateFiles(Application.StartupPath + @"DataTables\" + LoadedWLVersion, "DT_GameCharacterOutfits_*.json"))
                    {
                        if (file.Contains("DT_GameCharacterOutfits_Generated") == false && file.Contains("DT_GameCharacterOutfits_Entry_Default") == false && file.Contains("DT_GameCharacterOutfits_Debug") == false)
                        {
                            BS_BaseGameCharacterOutfitFile.Items.Add(Path.GetFileName(file));
                        }
                    }
                    if (BS_BaseGameCharacterOutfitFile.Items.Count >= 1 && BS_BaseGameCharacterOutfitFile.Text == "")
                    {
                        BS_BaseGameCharacterOutfitFile.Text = BS_BaseGameCharacterOutfitFile.Items[0].ToString();
                        OverwriteExistingBS = true;
                    }
                }
                catch (Exception)
                {
                    BS_BaseGameCharacterOutfitFile.Text = "";
                }

                try
                {
                    foreach (string file in Directory.EnumerateFiles(Application.StartupPath + @"DataTables\" + LoadedWLVersion, "DT_GameCharacterCustomization_*.json"))
                    {
                        if (file.Contains("DT_GameCharacterCustomization_Generated") == false && file.Contains("DT_GameCharacterCustomization_Entry_Default") == false && file.Contains("DT_GameCharacterCustomization_Debug") == false && file.Contains("DT_GameCharacterCustomization_HairEntry_Default") == false)
                        {
                            BS_BaseGameCharacterCustomizationFile.Items.Add(Path.GetFileName(file));
                        }
                    }
                    if (BS_BaseGameCharacterCustomizationFile.Items.Count >= 1 && BS_BaseGameCharacterCustomizationFile.Text == "")
                    {
                        BS_BaseGameCharacterCustomizationFile.Text = BS_BaseGameCharacterCustomizationFile.Items[0].ToString();
                        OverwriteExistingBS = true;
                    }
                }
                catch (Exception)
                {
                    BS_BaseGameCharacterCustomizationFile.Text = "";
                }

                try
                {
                    foreach (string file in Directory.EnumerateFiles(Application.StartupPath + @"DataTables\" + LoadedWLVersion, "DT_SandboxProps_*.json"))
                    {
                        if (file.Contains("DT_SandboxProps_Generated") == false && file.Contains("DT_SandboxProps_Entry_Default") == false && file.Contains("DT_SandboxProps_Debug") == false)
                        {
                            BS_BaseGameSandboxPropsFile.Items.Add(Path.GetFileName(file));
                        }
                    }
                    if (BS_BaseGameSandboxPropsFile.Items.Count >= 1 && BS_BaseGameSandboxPropsFile.Text == "")
                    {
                        BS_BaseGameSandboxPropsFile.Text = BS_BaseGameSandboxPropsFile.Items[0].ToString();
                        OverwriteExistingBS = true;
                    }
                }
                catch (Exception)
                {
                    BS_BaseGameSandboxPropsFile.Text = "";
                }

                try
                {
                    foreach (string file in Directory.EnumerateFiles(Application.StartupPath + @"DataTables\" + LoadedWLVersion, "DT_Tattoo_*.json"))
                    {
                        if (file.Contains("DT_Tattoo_Generated") == false && file.Contains("DT_Tattoo_Entry_Default") == false && file.Contains("DT_Tattoo_Debug") == false)
                        {
                            BS_BaseGameTattooFile.Items.Add(Path.GetFileName(file));
                        }
                    }
                    if (BS_BaseGameTattooFile.Items.Count >= 1 && BS_BaseGameTattooFile.Text == "")
                    {
                        BS_BaseGameTattooFile.Text = BS_BaseGameTattooFile.Items[0].ToString();
                        OverwriteExistingBS = true;
                    }
                }
                catch (Exception)
                {
                    BS_BaseGameTattooFile.Text = "";
                }

                if (OverwriteExistingBS == true)
                {
                    SaveBuildSettings();
                }
            }
            else
            {
                if (SkippedDTs == false)
                {
                    if (File.Exists(Application.StartupPath + @"System\SupportedVersions.ini"))
                    {
                        LatestDTVersion = GetVersionInfo(LoadedWLVersion, "DataTableVersion");
                        DTLink = GetVersionInfo(LoadedWLVersion, "DataTableURL");
                        DTVersion = LatestDTVersion;
                    }
                    GetDTDownloadAmount("DT_" + LoadedWLVersion);
                    ToggleButtons(false);
                    DT_Updater_Panel.Show();
                    DT_Updater_Panel.BringToFront();
                    DT_Updater_VersionLabel.Text = CurrentDTVersion + " > " + LatestDTVersion;
                    if (TutorialEnabled == true)
                    {
                        Tutorial_0.Show();
                        Tutorial_0.BringToFront();
                        Tutorial_1.Hide();
                    }
                }
            }
        }

        private void LoadSession()
        {
            if (File.Exists(Application.StartupPath + @"System\Session.dat"))
            {
                //WL_Path = C:\Games\Wild Life\2024.08.15_Shipping_Test_Build_1\Windows
                //WL_Version = 2024.08.15_Shipping_Test_Build_1
                var FileContents = File.ReadAllLines(Application.StartupPath + @"System\Session.dat");
                foreach (string file in FileContents)
                {
                    if (file.StartsWith("WL_Path"))
                    {
                        LoadedWLPath = GetSlice(file, "=", 1);
                    }
                    else if (file.StartsWith("WL_Version"))
                    {
                        LoadedWLVersion = GetSlice(file, "=", 1);
                    }
                    else if (file.StartsWith("UE_Version"))
                    {
                        LoadedUEVersion = GetSlice(file, "=", 1);
                        if (LoadedUEVersion.Contains("_"))
                        {
                            LoadedUEVersion = LoadedUEVersion.Replace("_", ".");
                        }
                    }
                    else if (file.StartsWith("ChangesMade"))
                    {
                        ChangesMade = int.Parse(GetSlice(file, "=", 1));
                        if (ChangesMade > 0)
                        {
                            //HasOldChanges = true;
                            ChangesMade_Label.Text = "Changes Made: " + ChangesMade.ToString();
                        }
                    }
                    else if (file.StartsWith("prevIconPath"))
                    {
                        prevIconPath = GetSlice(file, "=", 1);
                    }
                    else if (file.StartsWith("prevPakPath"))
                    {
                        prevPakPath = GetSlice(file, "=", 1);
                    }
                    else if (file.StartsWith("prevAutoModPath"))
                    {
                        prevAutoModPath = GetSlice(file, "=", 1);
                    }
                    else if (file.StartsWith("prevModPath"))
                    {
                        prevModPath = GetSlice(file, "=", 1);
                    }
                    else if (file.StartsWith("Tutorial"))
                    {
                        if (GetSlice(file, "=", 1) == "True")
                        {
                            TutorialEnabled = true;
                        }
                        else
                        {
                            TutorialEnabled = false;
                        }
                    }
                    else if (file.StartsWith("DeleteAfterDownload"))
                    {
                        if (GetSlice(file, "=", 1) == "True")
                        {
                            DeleteWLMMAfterDownload = true;
                        }
                        else
                        {
                            DeleteWLMMAfterDownload = false;
                        }
                    }
                    else if (file.StartsWith("SkippedDTs"))
                    {
                        if (GetSlice(file, "=", 1) == "True")
                        {
                            SkippedDTs = true;
                        }
                        else
                        {
                            SkippedDTs = false;
                        }
                    }
                    else if (file.StartsWith("SavedChanges"))
                    {
                        SavedChanges = new List<string>(GetSlice(file, "=", 1).Split(','));
                        ChangesLB.Items.AddRange(SavedChanges.ToArray());
                    }
                    else if (file.StartsWith("LastBuild"))
                    {
                        LastSuccessfullBuild = GetSlice(file, "=", 1);
                        ChangesPanel_LastBuildLabel.Text = "Last Build: " + LastSuccessfullBuild;
                    }
                    else if (file.StartsWith("PakWL"))
                    {
                        PakWhitelist = new List<string>(GetSlice(file, "=", 1).Split('*'));
                    }
                }

                if (LoadedWLPath != "" && LoadedWLPath != string.Empty)
                {
                    if (LoadedWLVersion != "" && LoadedWLVersion != string.Empty)
                    {
                        LoadGameVersion(LoadedWLPath, LoadedWLVersion, LoadedUEVersion);
                    }
                    else
                    {
                        if (TutorialEnabled == true)
                        {
                            Tutorial_1.Show();
                        }
                    }
                }
                else
                {
                    if (TutorialEnabled == true)
                    {
                        Tutorial_1.Show();
                    }
                }
            }
            else
            {
                if (TutorialEnabled == true)
                {
                    Tutorial_1.Show();
                    Tutorial_1.BringToFront();
                }
            }

            LoadDatatableVersion();
        }

        private void SaveSession()
        {
            string ChangesMadeString = "";
            foreach (string save in ChangesLB.Items)
            {
                ChangesMadeString += save + ",";
            }
            ChangesMadeString = ChangesMadeString.TrimEnd(',');
            string PakWL = "";
            foreach (string item in PakWhitelist)
            {
                PakWL += item + "*";
            }
            PakWL = PakWL.TrimEnd('*');
            string SaveFile = "WL_Path = " + LoadedWLPath + "\nWL_Version = " + LoadedWLVersion + "\nUE_Version = " + LoadedUEVersion + "\nChangesMade = " + ChangesMade.ToString() + "\nprevIconPath = " + prevIconPath + "\nprevPakPath = " + prevPakPath + "\nprevAutoModPath = " + prevAutoModPath + "\nprevModPath = " + prevModPath + "\nTutorial = " + TutorialEnabled.ToString() + "\nDeleteAfterDownload = " + DeleteWLMMAfterDownload.ToString() + "\nSkippedDTs = " + SkippedDTs.ToString() + "\nSavedChanges = " + ChangesMadeString + "\nLastBuild = " + LastSuccessfullBuild + "\nPakWL = " + PakWL;
            File.WriteAllText(Application.StartupPath + @"System\Session.dat", SaveFile);
        }

        private void LoadBuildSettings()
        {
            if (File.Exists(Application.StartupPath + @"System\" + LoadedWLVersion + @"_BuildSettings.ini"))
            {
                var FileContents = File.ReadAllLines(Application.StartupPath + @"System\" + LoadedWLVersion + @"_BuildSettings.ini");
                foreach (string file in FileContents)
                {
                    if (file.StartsWith("DT_ClothesOutfit"))
                    {
                        BS_BaseClothesOutfitFile.Text = GetSlice(file, "=", 1);
                    }
                    else if (file.StartsWith("DT_GameCharacterOutfits"))
                    {
                        BS_BaseGameCharacterOutfitFile.Text = GetSlice(file, "=", 1);
                    }
                    else if (file.StartsWith("DT_GameCharacterCustomization"))
                    {
                        BS_BaseGameCharacterCustomizationFile.Text = GetSlice(file, "=", 1);
                    }
                    else if (file.StartsWith("DT_SandboxProps"))
                    {
                        BS_BaseGameSandboxPropsFile.Text = GetSlice(file, "=", 1);
                    }
                    else if (file.StartsWith("DT_Tattoo"))
                    {
                        BS_BaseGameTattooFile.Text = GetSlice(file, "=", 1);
                    }
                    else if (file.StartsWith("Mappings"))
                    {
                        BS_Mappings.Text = GetSlice(file, "=", 1);
                    }
                    else if (file.StartsWith("VerifyIntegrity"))
                    {
                        if (GetSlice(file, "=", 1) == "Checked")
                        {
                            BS_VerifyFI_CB.Checked = true;
                        }
                        else
                        {
                            BS_VerifyFI_CB.Checked = false;
                        }
                    }
                    else if (file.StartsWith("LaunchParams"))
                    {
                        BS_LaunchParams.Text = GetSlice(file, "=", 1);
                    }
                    else if (file.StartsWith("MoviesDisabled"))
                    {
                        if (GetSlice(file, "=", 1) == "Checked")
                        {
                            DisableIntroMovies.Checked = true;
                            ToggleIntroMovies(true);
                        }
                        else
                        {
                            DisableIntroMovies.Checked = false;
                            ToggleIntroMovies(false);
                        }
                    }
                    else if (file.StartsWith("WriteDebugFiles"))
                    {
                        if (GetSlice(file, "=", 1) == "Checked")
                        {
                            BS_WriteDebugFiles.Checked = true;
                            WriteDebugFiles = true;
                        }
                        else
                        {
                            BS_WriteDebugFiles.Checked = false;
                            WriteDebugFiles = false;
                        }
                    }
                }
                if (BS_BaseGameSandboxPropsFile.Text == "" && BS_BaseGameSandboxPropsFile.Items.Count >= 1 || BS_BaseGameSandboxPropsFile.Text == "Unsupported" && BS_BaseGameSandboxPropsFile.Items.Count >= 1)
                {
                    BS_BaseGameSandboxPropsFile.Text = BS_BaseGameSandboxPropsFile.Items[0].ToString();
                }
                else if (BS_BaseGameSandboxPropsFile.Text == "" || BS_BaseGameSandboxPropsFile.Text == "Unsupported")
                {
                    BS_BaseGameSandboxPropsFile.Text = "Unsupported";
                }

                if (BS_BaseGameTattooFile.Text == "" && BS_BaseGameTattooFile.Items.Count >= 1 || BS_BaseGameTattooFile.Text == "Unsupported" && BS_BaseGameTattooFile.Items.Count >= 1)
                {
                    BS_BaseGameTattooFile.Text = BS_BaseGameTattooFile.Items[0].ToString();
                }
                else if (BS_BaseGameTattooFile.Text == "" || BS_BaseGameTattooFile.Text == "Unsupported")
                {
                    BS_BaseGameTattooFile.Text = "Unsupported";
                }
            }
            else
            {
                try
                {
                    BS_BaseClothesOutfitFile.Text = BS_BaseClothesOutfitFile.Items[0].ToString();
                    BS_BaseGameCharacterOutfitFile.Text = BS_BaseGameCharacterOutfitFile.Items[0].ToString();
                    BS_BaseGameCharacterCustomizationFile.Text = BS_BaseGameCharacterCustomizationFile.Items[0].ToString();
                    BS_BaseGameSandboxPropsFile.Text = BS_BaseGameSandboxPropsFile.Items[0].ToString();
                    BS_BaseGameTattooFile.Text = BS_BaseGameTattooFile.Items[0].ToString();
                    foreach (string M in BS_Mappings.Items)
                    {
                        if (M.Contains(LoadedWLVersion))
                        {
                            BS_Mappings.Text = M;
                        }
                    }
                }
                catch (Exception ex)
                {
                    BS_BaseClothesOutfitFile.Text = "";
                    BS_BaseGameCharacterOutfitFile.Text = "";
                    BS_BaseGameCharacterCustomizationFile.Text = "";
                    BS_BaseGameSandboxPropsFile.Text = "";
                    BS_BaseGameTattooFile.Text = "";
                    //MessageBox.Show("DataTable error. " + ex.Message, "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveBuildSettings()
        {
            if (StartingUp == true)
            {
                return;
            }

            string SaveFile = "DT_ClothesOutfit = " + BS_BaseClothesOutfitFile.Text + "\nDT_GameCharacterOutfits = " + BS_BaseGameCharacterOutfitFile.Text +
                "\nDT_GameCharacterCustomization = " + BS_BaseGameCharacterCustomizationFile.Text + "\nMappings = " + BS_Mappings.Text + "\nVerifyIntegrity = " + BS_VerifyFI_CB.CheckState.ToString() +
                "\nLaunchParams = " + BS_LaunchParams.Text + "\nDT_SandboxProps = " + BS_BaseGameSandboxPropsFile.Text + "\nDT_Tattoo = " + BS_BaseGameTattooFile.Text + "\nMoviesDisabled = " + DisableIntroMovies.CheckState.ToString() +
                "\nWriteDebugFiles = " + BS_WriteDebugFiles.CheckState.ToString();
            File.WriteAllText(Application.StartupPath + @"System\" + LoadedWLVersion + @"_BuildSettings.ini", SaveFile);
        }

        private string GetSlice(string Txt, string Delimiter, int slice)
        {
            string[] TempArray = Txt.Split(Delimiter);
            if (slice == 999)
            {
                return TempArray[TempArray.Length - 1].Trim();
            }
            else
            {
                return TempArray[slice].Trim();
            }
        }

        private void BS_Mappings_SelectedValueChanged(object sender, EventArgs e)
        {
            if (StartingUp == false)
            {
                SaveBuildSettings();
            }
        }

        private void RefreshBuildSettings_Button_Click(object sender, EventArgs e)
        {
            LoadDataTables();
            LoadMappings();
        }

        private void AddMod_Button_Click(object sender, EventArgs e)
        {
            if (prevModPath != string.Empty)
            {
                openFileDialog1.InitialDirectory = prevModPath;
            }

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string[] Mods = openFileDialog1.FileNames;
                List<string> ValidMods = new List<string>();
                List<string> ValidModPacks = new List<string>();
                List<string> ValidMSMods = new List<string>();
                foreach (string Mod in Mods)
                {
                    if (Mod.EndsWith(".wlmm"))
                    {
                        ValidMods.Add(Mod);
                    }
                    else if (Mod.EndsWith(".wlmp"))
                    {
                        ValidModPacks.Add(Mod);
                    }
                    else if (Mod.EndsWith(".mod"))
                    {
                        ValidMSMods.Add(Mod);
                    }
                }
                if (ValidMods.Count > 0)
                {
                    ProgressPanel.Show();
                    ProgressTitle_Label.Text = "Loading Mods...";
                    ProgressInfo_Label.Text = "Initializing...";
                    BuildModProgress_PB.Value = 0;
                    BuildModProgress_PB.Maximum = ValidMods.Count;

                    // Create a thread and call a background method
                    Thread backgroundThread = new Thread(() => AddMods(ValidMods));
                    // Start thread
                    backgroundThread.Start();
                }
                else if (ValidModPacks.Count > 0)
                {
                    ModPackPath = ValidModPacks[0];
                    LoadModPack();
                }
                else if (ValidMSMods.Count > 0)
                {
                    ProgressPanel.Show();
                    ProgressTitle_Label.Text = "Converting Mods...";
                    ProgressInfo_Label.Text = "Initializing...";
                    BuildModProgress_PB.Value = 0;
                    BuildModProgress_PB.Maximum = ValidMSMods.Count;

                    // Create a thread and call a background method
                    Thread backgroundThread = new Thread(() => ConvertMods(ValidMSMods));
                    // Start thread
                    backgroundThread.Start();
                }
                prevModPath = Path.GetDirectoryName(openFileDialog1.FileName);
            }
        }

        public void AddMods(List<string> Mods)
        {
            BuildModProgress_PB.Invoke((System.Windows.Forms.MethodInvoker)delegate
            {
                BuildModProgress_PB.Value = 0;
                BuildModProgress_PB.Maximum = Mods.Count;
            });
            foreach (string Mod in Mods)
            {
                //Unzip to Loaded\Mod Name
                ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    ProgressInfo_Label.Text = "Unpacking " + Path.GetFileName(Mod) + "...";
                });
                if (Directory.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Path.GetFileNameWithoutExtension(Mod)))
                {
                    Directory.Delete(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Path.GetFileNameWithoutExtension(Mod), true);
                }
                ZipFile.ExtractToDirectory(Mod, Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Path.GetFileNameWithoutExtension(Mod), true);

                //Calculate hash for each .pak
                string Hashes = string.Empty;
                foreach (string file in Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Path.GetFileNameWithoutExtension(Mod) + @"\Paks", "*.pak"))
                {
                    ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                    {
                        ProgressInfo_Label.Text = "Calculating MD5 hash for " + Path.GetFileName(file) + "...";
                    });
                    string Md5Hash = CalculateMD5(file);
                    Hashes += Path.GetFileName(file) + " = " + Md5Hash + "\n";
                }
                Hashes = Hashes.Trim();
                File.WriteAllText(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Path.GetFileNameWithoutExtension(Mod) + @"\Integrity.dat", Hashes);
                File.WriteAllText(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Path.GetFileNameWithoutExtension(Mod) + @"\WLMM.dat", Mod);
                ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    BuildModProgress_PB.Value++;
                });

                LoadedMods.Add(Path.GetFileNameWithoutExtension(Mod));
                AddChange("Added mod: " + Path.GetFileNameWithoutExtension(Mod));
            }
            //Load Mods
            ProgressPanel.Invoke((System.Windows.Forms.MethodInvoker)delegate
            {
                ProgressPanel.Hide();
                BuildModProgress_PB.Value = 0;
            });
            LoadMods();
            LoadExternalMods();
        }

        public void ConvertMods(List<string> Mods)
        {
            List<string> ValidMods = new List<string>();
            foreach (string Mod in Mods)
            {
                string ModID = Path.GetFileNameWithoutExtension(Mod);
                //Unzip to Temp\Mod Name
                ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    BuildModProgress_PB.Value = 0;
                    BuildModProgress_PB.Maximum = 6;
                    ProgressInfo_Label.Text = "Unpacking " + Path.GetFileName(Mod) + "...";
                });
                if (Directory.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Temp\" + ModID))
                {
                    Directory.Delete(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Temp\" + ModID, true);
                }

                ZipFile.ExtractToDirectory(Mod, Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Temp\" + ModID, true);
                ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    BuildModProgress_PB.Value++;
                });
                string[] ModDirs = Directory.GetDirectories(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Temp\" + ModID, "*");
                if (ModDirs.Length > 0)
                {
                    string ModName = Path.GetFileNameWithoutExtension(ModDirs[0]);
                    string ModPath = Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Temp\" + ModID + @"\" + ModName;
                    if (ModName.Contains("WildLifeC"))
                    {
                        ModName = ModID;
                        ModPath = Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Temp\" + ModName;
                        //Using no subfolder structure
                    }
                    ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                    {
                        ProgressInfo_Label.Text = "Converting " + ModName + "...";
                    });
                    //Create Folders
                    Directory.CreateDirectory(ModPath + @"\Paks");
                    Directory.CreateDirectory(ModPath + @"\AutoMod");
                    //Move .txt files to AutoMod
                    foreach (string AMs in Directory.EnumerateFiles(ModPath, "*.txt"))
                    {
                        File.Move(AMs, ModPath + @"\AutoMod\" + Path.GetFileName(AMs));
                    }
                    if (File.Exists(ModPath + @"\meta.json"))
                    {
                        File.Delete(ModPath + @"\meta.json");
                    }
                    ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                    {
                        BuildModProgress_PB.Value++;
                    });
                    if (File.Exists(ModPath + @"\mod.dat"))
                    {
                        File.Move(ModPath + @"\mod.dat", ModPath + @"\Metadata.dat");
                        string contents = File.ReadAllText(ModPath + @"\Metadata.dat");
                        contents = contents.Replace("SupportedWLVersions = ", "SupportedWLVersions = UE5.4");
                        File.WriteAllText(ModPath + @"\Metadata.dat", contents);
                    }
                    else
                    {
                        //Guess categories from automod files
                        string Categories = "";
                        //Guess characters from automod files
                        string Characters = "";
                        foreach (string AMs in Directory.EnumerateFiles(ModPath + @"\AutoMod", "*.txt"))
                        {
                            string[] contents;
                            contents = File.ReadAllLines(AMs);
                            foreach (string line in contents)
                            {
                                if (GetSlice(line, ":", 0) == "Character")
                                {
                                    if (Characters.Contains(GetSlice(line, ":", 1)) == false)
                                    {
                                        if (Characters == "")
                                        {
                                            Characters += GetSlice(line, ":", 1);
                                        }
                                        else
                                        {
                                            Characters += "," + GetSlice(line, ":", 1);
                                        }
                                    }
                                }
                                else if (GetSlice(line, ":", 0) == "Variant")
                                {
                                    if (GetSlice(line, ":", 1) == "Add" || GetSlice(line, ":", 1) == "Port")
                                    {
                                        Categories = "Outfit";
                                    }
                                    else if (GetSlice(line, ":", 1) == "Character Customization")
                                    {
                                        Categories = "Other";
                                    }
                                    else if (GetSlice(line, ":", 1) == "Fur Customization")
                                    {
                                        Categories = "Fur";
                                    }
                                    else
                                    {
                                        Categories = GetSlice(line, ":", 1);
                                    }
                                }
                            }
                        }
                        if (Characters == "")
                        {
                            Characters = "All";
                        }
                        if (Categories == "")
                        {
                            Categories = "Other";
                        }

                        //Write MetaData
                        string Metadata = "ModName = " + ModName + "\nModAuthor = " + "Unknown" +
                        "\nModVersion = " + "?" + "\nSupportedWLVersions = " + "UE5.4" +
                        "\nModURL = " + "" + "\nCategories = " + Categories +
                        "\nCharacters = " + Characters + "\nDependencies = " + "" + "\nIncompatibilities = " + "";
                        File.WriteAllText(ModPath + @"\Metadata.dat", Metadata);
                    }

                    File.WriteAllText(ModPath + @"\Enabled.dat", "Checked");
                    ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                    {
                        BuildModProgress_PB.Value++;
                    });
                    //Icon
                    bool IconFound = false;
                    foreach (string Img in Directory.EnumerateFiles(ModPath, "*.jpg"))
                    {
                        File.Move(Img, ModPath + @"\Icon.png", true);
                        IconFound = true;
                    }
                    //Fix for .mod files that already have a png icon
                    if (IconFound == false && File.Exists(ModPath + @"\Icon.png"))
                    {
                        IconFound = true;
                    }
                    if (IconFound == false)
                    {
                        ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                        {
                            ProgressInfo_Label.Text = "Fetching Icon...";
                        });
                        //Attempt to fetch icon from Minervha API
                        string ImgState = DownloadImageWithHttpClient("https://minervha.shop/api/products/image/" + ModID + "_image.jpg", ModPath + @"\Icon.png");
                        if (ImgState == "Fail")
                        {
                            ImgState = DownloadImageWithHttpClient("https://minervha.shop/api/products/image/" + ModName + ".jpg", ModPath + @"\Icon.png");
                            if (ImgState == "Fail")
                            {
                                File.Copy(Application.StartupPath + @"System\Minervha_Icon.png", ModPath + @"\Icon.png");
                            }
                        }
                    }
                    ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                    {
                        ProgressInfo_Label.Text = "Packaging loose .uasset files...";
                        BuildModProgress_PB.Value++;
                    });

                    try
                    {
                        using (FileStream stream = new FileStream(ModPath + @"\Paks\" + ModName + "_P.pak", FileMode.Create))
                        {
                            var builder = new PakBuilder();
                            builder.Compression(new PakCompression[] { PakCompression.Zlib });
                            var pak_writer = builder.Writer(stream);

                            // Write all mod files to .pak
                            foreach (string file in Directory.EnumerateFiles(ModPath + @"\WildLifeC", "*.*", SearchOption.AllDirectories))
                            {
                                string relativePath = Path.GetRelativePath(ModPath, file);
                                string pakPath = relativePath.Replace('\\', '/');
                                pak_writer.WriteFile(pakPath, File.ReadAllBytes(file));
                            }

                            pak_writer.WriteIndex();
                        }

                        ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                        {
                            ProgressInfo_Label.Text = "Cleaning up loose .uasset files...";
                            BuildModProgress_PB.Value++;
                        });
                        //Remove Loose Files
                        if (Directory.Exists(ModPath + @"\WildLifeC"))
                        {
                            Directory.Delete(ModPath + @"\WildLifeC", true);
                        }

                        ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                        {
                            ProgressInfo_Label.Text = "Packaging mod as .wlmm...";
                            BuildModProgress_PB.Value++;
                        });
                        if (File.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Mod Creator\" + ModName + ".wlmm"))
                        {
                            File.Delete(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Mod Creator\" + ModName + ".wlmm");
                        }
                        ZipFile.CreateFromDirectory(ModPath, Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Mod Creator\" + ModName + ".wlmm");

                        ValidMods.Add(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Mod Creator\" + ModName + ".wlmm");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while packaging " + ModName + ". Skipping this mod. Error: " + ex.Message, "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Expected .mod structure not detected for " + Path.GetFileName(Mod) + ". Skipping conversion for this mod.", "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            ProgressPanel.Invoke((System.Windows.Forms.MethodInvoker)delegate
            {
                ProgressPanel.Hide();
                BuildModProgress_PB.Value = 0;
            });
            //Run AddMods() with a new list of the converted .wlmm's
            AddMods(ValidMods);
        }

        public string DownloadImageWithHttpClient(string url, string fileName)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("WLMM");
                    using (var response = client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead).GetAwaiter().GetResult())
                    {
                        if (response.StatusCode == HttpStatusCode.NotFound)
                        {
                            Debug.WriteLine("Image not found at URL: " + url);
                            return "Fail";
                        }

                        response.EnsureSuccessStatusCode();
                        var imageBytes = response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();

                        using (var ms = new MemoryStream(imageBytes))
                        using (var image = new Bitmap(ms))
                        {
                            image.Save(fileName, System.Drawing.Imaging.ImageFormat.Png);
                        }
                        return "Success";
                    }
                }
            }
            catch (HttpRequestException hre) when (hre.StatusCode == HttpStatusCode.NotFound)
            {
                Debug.WriteLine("Image not found at URL: " + url);
                return "Fail";
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Failed to download image from URL: " + url + ". Error: " + ex.Message);
                return "Fail";
            }
        }

        private FlowLayoutPanel GetCategoryFlow(string category)
        {
            int FoundID = 0;
            foreach (int i in Cat_Entries)
            {
                if (Cat_Flow[i].Tag.ToString() == category)
                {
                    FoundID = i;
                    break;
                }
            }
            return Cat_Flow[FoundID];
        }

        private void CheckCategories()
        {
            foreach (int i in Cat_Entries)
            {
                if (Cat_Flow[i].Controls.Count == 0)
                {
                    this.Invoke((System.Windows.Forms.MethodInvoker)delegate
                    {
                        Cat_Flow[i].Hide();
                        Cat_Button[i].Hide();
                        Cat_Button[i].Image = Properties.Resources.ArrowSmall_R;
                    });
                }
                else
                {
                    this.Invoke((System.Windows.Forms.MethodInvoker)delegate
                    {
                        Cat_Flow[i].Show();
                        Cat_Button[i].Show();
                        Cat_Button[i].Image = Properties.Resources.ArrowSmall_D;
                    });
                }
            }
        }

        public void LoadMods()
        {
            //Clear ModFlow
            ModFlow_Panel.Invoke((System.Windows.Forms.MethodInvoker)delegate
            {
                ModFlow_Panel.Controls.Clear();
                Mod_Entries.Clear();
                Mod_CurrentEntryID = 0;
                Cat_CurrentEntryID = 0;
                Cat_Entries.Clear();
            });

            if (TutorialEnabled == true && Tutorial_0.Visible == false)
            {
                Tutorial_2.Show();
            }

            // Create Categories
            foreach (string cat in Categories_List)
            {
                Cat_Button[Cat_CurrentEntryID] = new System.Windows.Forms.Button();
                Cat_Button[Cat_CurrentEntryID].Text = cat;
                Cat_Button[Cat_CurrentEntryID].BackColor = Color.FromArgb(75, 68, 138);
                Cat_Button[Cat_CurrentEntryID].FlatStyle = FlatStyle.Flat;
                Cat_Button[Cat_CurrentEntryID].Size = new System.Drawing.Size(ModFlow_Panel.Width - SystemInformation.VerticalScrollBarWidth - ModFlow_Panel.Margin.Right * 3, ModFlow_Panel.ClientSize.Height / 16);
                Cat_Button[Cat_CurrentEntryID].ForeColor = SystemColors.ActiveCaption;
                Cat_Button[Cat_CurrentEntryID].Font = new Font(Cat_Button[Cat_CurrentEntryID].Font.FontFamily, 14, FontStyle.Bold);
                Cat_Button[Cat_CurrentEntryID].ImageAlign = ContentAlignment.MiddleLeft;
                Cat_Button[Cat_CurrentEntryID].Image = Properties.Resources.ArrowSmall_R;
                Cat_Button[Cat_CurrentEntryID].TextImageRelation = TextImageRelation.ImageBeforeText;
                Cat_Button[Cat_CurrentEntryID].Tag = Cat_CurrentEntryID;
                Cat_Button[Cat_CurrentEntryID].Click += Cat_Button_Click;

                Cat_Flow[Cat_CurrentEntryID] = new FlowLayoutPanel();
                Cat_Flow[Cat_CurrentEntryID].AutoSize = true;
                Cat_Flow[Cat_CurrentEntryID].Tag = cat;
                Cat_Flow[Cat_CurrentEntryID].Visible = false;

                ModFlow_Panel.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    ModFlow_Panel.Controls.Add(Cat_Button[Cat_CurrentEntryID]);
                    ModFlow_Panel.Controls.Add(Cat_Flow[Cat_CurrentEntryID]);
                });

                Cat_Entries.Add(Cat_CurrentEntryID);
                Cat_CurrentEntryID++;
            }

            // Get all folders in Loaded
            foreach (string ModPath in Directory.EnumerateDirectories(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded", "*"))
            {
                string ModName = Path.GetFileName(ModPath);
                if (ModName == "AutoMod") { continue; }
                //Create Integrity.dat if missing
                if (File.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\Integrity.dat") == false)
                {
                    //Calculate hash for each .pak
                    string Hashes = string.Empty;
                    foreach (string pak in Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\Paks", "*.pak"))
                    {
                        this.Invoke((System.Windows.Forms.MethodInvoker)delegate
                        {
                            ProgressPanel.Show();
                            ProgressTitle_Label.Text = "Patching...";
                            ProgressInfo_Label.Text = "Calculating MD5 hash for " + Path.GetFileName(pak) + "...";
                        });
                        string Md5Hash = CalculateMD5(pak);
                        Hashes += Path.GetFileName(pak) + " = " + Md5Hash + "\n";
                    }
                    Hashes = Hashes.Trim();
                    File.WriteAllText(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\Integrity.dat", Hashes);
                    ProgressPanel.Invoke((System.Windows.Forms.MethodInvoker)delegate
                    {
                        ProgressPanel.Hide();
                    });
                }

                if (File.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\LoadEdit.dat") == false)
                {
                    string LoadEdit_String = string.Empty;
                    foreach (string pak in Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\Paks", "*.pak"))
                    {
                        LoadEdit_String += Path.GetFileName(pak) + "\n";
                    }
                    foreach (string AM in Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\AutoMod", "*.txt"))
                    {
                        LoadEdit_String += Path.GetFileName(AM) + "\n";
                    }
                    LoadEdit_String = LoadEdit_String.Trim();

                    File.WriteAllText(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\LoadEdit.dat", LoadEdit_String);
                }

                CreateModEntry(ModName);
                NoModsFound_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    NoModsFound_Label.Hide();
                    Tutorial_2.Hide();
                    if (TutorialEnabled == true && Tutorial_0.Visible == false)
                    {
                        Tutorial_3.Show();
                    }
                });
            }

            // Conflict Check
            ConflictCheck();
            DependenciesCheck();
            IncompatibilitiesCheck();

            GetMarketplaceMods();
            CheckCategories();

            if (Mod_CurrentEntryID >= 501)
            {
                MessageBox.Show("Mod limit reached.");
            }
        }

        private void Main_Click(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CreateModEntry(string ModName)
        {
            if (Mod_CurrentEntryID >= 501)
            {
                return;
            }
            string ModAuthor = string.Empty;
            string ModVersion = string.Empty;
            string SupportedVersions = string.Empty;
            string ModURL = string.Empty;
            string Categories = string.Empty;
            string FirstCategory = string.Empty;
            string Characters = string.Empty;
            string Dependencies = string.Empty;
            string Incompatibilities = string.Empty;
            int PakCount = 0;
            int AutoModCount = 0;

            //Read MetaData
            string[] MetaData = File.ReadAllLines(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\Metadata.dat");
            foreach (string meta in MetaData)
            {
                if (meta.StartsWith("ModAuthor"))
                {
                    ModAuthor = GetSlice(meta, "=", 1);
                }
                else if (meta.StartsWith("ModVersion"))
                {
                    ModVersion = GetSlice(meta, "=", 1);
                }
                else if (meta.StartsWith("SupportedWLVersions"))
                {
                    SupportedVersions = GetSlice(meta, "=", 1);
                    SupportedVersions = SupportedVersions.Replace(",", ", ");
                }
                else if (meta.StartsWith("ModURL"))
                {
                    ModURL = GetSlice(meta, "=", 1);
                }
                else if (meta.StartsWith("Categories"))
                {
                    Categories = GetSlice(meta, "=", 1);
                }
                else if (meta.StartsWith("Characters"))
                {
                    Characters = GetSlice(meta, "=", 1);
                    Characters = Characters.Replace(",", ", ");
                }
                else if (meta.StartsWith("Dependencies"))
                {
                    Dependencies = GetSlice(meta, "=", 1);
                }
                else if (meta.StartsWith("Incompatibilities"))
                {
                    Incompatibilities = GetSlice(meta, "=", 1);
                }
            }

            //Read Enabled.dat
            string isEnabled = File.ReadAllText(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\Enabled.dat");

            PakCount = Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\Paks", "*.pak").Count();
            AutoModCount = Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\AutoMod", "*.txt").Count();
            AutoModCount += Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\AutoMod", "*.collection").Count();
            // Perhaps add a check if directories exist

            int EntryID = Mod_CurrentEntryID;

            Mod_Categories[EntryID] = Categories;
            if (Categories.Contains(","))
            {
                FirstCategory = GetSlice(Categories, ",", 0);
            }
            else
            {
                FirstCategory = Categories;
            }
            //Read WLMM.dat
            if (File.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\WLMM.dat"))
            {
                Mod_WLMMPath[EntryID] = File.ReadAllText(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\WLMM.dat");
            }
            //Panel[] Mod_Panel = new Panel[50];
            Mod_Panel[EntryID] = new Panel();
            Size PanelSize = new Size(ModFlow_Panel.Width - SystemInformation.VerticalScrollBarWidth - ModFlow_Panel.Margin.Right * 6, (int)Math.Floor(ModFlow_Panel.Height * 0.2));
            Mod_Panel[EntryID].Size = new System.Drawing.Size(PanelSize.Width, PanelSize.Height);
            Mod_Panel[EntryID].BackColor = System.Drawing.Color.FromArgb(32, 34, 81);
            Mod_Panel[EntryID].BorderStyle = BorderStyle.Fixed3D;
            //PictureBox[] Mod_Icon = new PictureBox[50];
            Mod_Icon[EntryID] = new PictureBox();
            int IconSize = (int)Math.Floor(PanelSize.Height - PanelSize.Height * 0.1);
            Mod_Icon[EntryID].Size = new System.Drawing.Size(IconSize, IconSize);
            Mod_Icon[EntryID].Location = new Point(5, 5);
            Mod_Icon[EntryID].BackColor = System.Drawing.Color.FromArgb(32, 34, 81);
            Mod_Icon[EntryID].BorderStyle = BorderStyle.FixedSingle;
            Mod_Icon[EntryID].SizeMode = PictureBoxSizeMode.Zoom;
            if (File.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\Icon.png"))
            {
                Mod_Icon[EntryID].ImageLocation = Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\Icon.png";
            }
            else
            {
                Mod_Icon[EntryID].ImageLocation = Application.StartupPath + @"System\Default_Icon.png";
            }
            //Label[] Mod_NameLabel = new Label[50];
            Mod_NameLabel[EntryID] = new Label();
            Mod_NameLabel[EntryID].BackColor = System.Drawing.Color.FromArgb(32, 34, 81);
            Mod_NameLabel[EntryID].ForeColor = System.Drawing.SystemColors.ActiveCaption;
            Mod_NameLabel[EntryID].Font = new Font(Mod_NameLabel[EntryID].Font.FontFamily, 16);
            Mod_NameLabel[EntryID].Text = ModName;
            Mod_NameLabel[EntryID].AutoSize = true;
            Mod_NameLabel[EntryID].Location = new Point(Mod_Icon[EntryID].Left + IconSize, Mod_Icon[EntryID].Top);
            //Label[] Mod_VersionLabel = new Label[50];
            Mod_VersionLabel[EntryID] = new Label();
            Mod_VersionLabel[EntryID].BackColor = System.Drawing.Color.FromArgb(32, 34, 81);
            Mod_VersionLabel[EntryID].ForeColor = System.Drawing.SystemColors.ActiveCaption;
            Mod_VersionLabel[EntryID].Font = new Font(Mod_NameLabel[EntryID].Font.FontFamily, 16);
            Mod_VersionLabel[EntryID].Text = ModVersion;
            Mod_VersionLabel[EntryID].AutoSize = true;
            Graphics g = CreateGraphics();
            SizeF LabelSize = g.MeasureString(Mod_VersionLabel[EntryID].Text, Mod_VersionLabel[EntryID].Font);
            Mod_VersionLabel[EntryID].Location = new Point(PanelSize.Width - (int)LabelSize.Width - (int)Math.Floor(PanelSize.Width * 0.02), Mod_Icon[EntryID].Top);
            //Label[] Mod_ErrorLabel = new Label[50];
            Mod_ErrorLabel[EntryID] = new Label();
            Mod_ErrorLabel[EntryID].BackColor = System.Drawing.Color.FromArgb(32, 34, 81);
            Mod_ErrorLabel[EntryID].ForeColor = System.Drawing.Color.LightCoral;
            Mod_ErrorLabel[EntryID].Font = new Font(Mod_NameLabel[EntryID].Font.FontFamily, 12);
            Mod_ErrorLabel[EntryID].Text = string.Empty;
            Mod_ErrorLabel[EntryID].Visible = false;
            Mod_ErrorLabel[EntryID].AutoSize = true;
            //LinkLabel[] Mod_RemoveButton = new LinkLabel[50];
            Mod_RemoveButton[EntryID] = new LinkLabel();
            Mod_RemoveButton[EntryID].Text = "Remove";
            Mod_RemoveButton[EntryID].LinkColor = System.Drawing.Color.LightCoral;
            Mod_RemoveButton[EntryID].VisitedLinkColor = System.Drawing.Color.LightCoral;
            Mod_RemoveButton[EntryID].ActiveLinkColor = System.Drawing.Color.Red;
            Mod_RemoveButton[EntryID].Tag = EntryID;
            Mod_RemoveButton[EntryID].Click += Mod_RemoveButton_Click;
            Mod_RemoveButton[EntryID].AutoSize = true;
            Mod_RemoveButton[EntryID].Font = new Font(Mod_RemoveButton[EntryID].Font.FontFamily, 12);
            LabelSize = g.MeasureString(Mod_RemoveButton[EntryID].Text, Mod_RemoveButton[EntryID].Font);
            int ButtonSpacing = (int)Math.Floor(LabelSize.Width * 0.1);
            Mod_RemoveButton[EntryID].Location = new System.Drawing.Point(Mod_NameLabel[EntryID].Left, (int)Math.Floor(Mod_Icon[EntryID].Top + IconSize - LabelSize.Height));
            //LinkLabel[] Mod_ReloadButton = new LinkLabel[50];
            Mod_ReloadButton[EntryID] = new LinkLabel();
            Mod_ReloadButton[EntryID].Text = "Reload";
            Mod_ReloadButton[EntryID].LinkColor = System.Drawing.SystemColors.Highlight;
            Mod_ReloadButton[EntryID].VisitedLinkColor = System.Drawing.SystemColors.Highlight;
            Mod_ReloadButton[EntryID].ActiveLinkColor = System.Drawing.SystemColors.ActiveCaption;
            Mod_ReloadButton[EntryID].Tag = EntryID;
            Mod_ReloadButton[EntryID].Click += Mod_ReloadButton_Click;
            Mod_ReloadButton[EntryID].AutoSize = true;
            Mod_ReloadButton[EntryID].Font = new Font(Mod_ReloadButton[EntryID].Font.FontFamily, 12);
            Mod_ReloadButton[EntryID].Location = new System.Drawing.Point((int)Math.Floor(Mod_RemoveButton[EntryID].Left + LabelSize.Width + ButtonSpacing), Mod_RemoveButton[EntryID].Top);
            LabelSize = g.MeasureString(Mod_ReloadButton[EntryID].Text, Mod_ReloadButton[EntryID].Font);
            if (Mod_WLMMPath[EntryID] != string.Empty && File.Exists(Mod_WLMMPath[EntryID]))
            {
                Mod_ReloadButton[EntryID].Enabled = true;
            }
            else
            {
                Mod_ReloadButton[EntryID].Enabled = false;
            }
            //LinkLabel[] Mod_EditButton = new LinkLabel[50];
            Mod_EditButton[EntryID] = new LinkLabel();
            Mod_EditButton[EntryID].Text = "Edit";
            Mod_EditButton[EntryID].LinkColor = System.Drawing.SystemColors.Highlight;
            Mod_EditButton[EntryID].VisitedLinkColor = System.Drawing.SystemColors.Highlight;
            Mod_EditButton[EntryID].ActiveLinkColor = System.Drawing.SystemColors.ActiveCaption;
            Mod_EditButton[EntryID].Tag = EntryID;
            Mod_EditButton[EntryID].LinkClicked += Mod_EditButton_Click;
            Mod_EditButton[EntryID].AutoSize = true;
            Mod_EditButton[EntryID].Font = new Font(Mod_EditButton[EntryID].Font.FontFamily, 12);
            Mod_EditButton[EntryID].Location = new System.Drawing.Point((int)Math.Floor(Mod_ReloadButton[EntryID].Left + LabelSize.Width + ButtonSpacing), Mod_RemoveButton[EntryID].Top);
            LabelSize = g.MeasureString(Mod_EditButton[EntryID].Text, Mod_EditButton[EntryID].Font);

            if (Mod_WLMMPath[EntryID] != string.Empty && File.Exists(Mod_WLMMPath[EntryID]))
            {
                Mod_EditButton[EntryID].Enabled = true;
            }
            else
            {
                Mod_EditButton[EntryID].Enabled = false;
            }
            //Label[] Mod_ContainsLabel = new Label[50];
            Mod_ContainsLabel[EntryID] = new LinkLabel();
            Mod_ContainsLabel[EntryID].Font = new Font(Mod_NameLabel[EntryID].Font.FontFamily, 10);
            Mod_ContainsLabel[EntryID].AutoSize = true;
            Mod_ContainsLabel[EntryID].Location = new System.Drawing.Point((int)Math.Floor(Mod_EditButton[EntryID].Left + LabelSize.Width + ButtonSpacing * 2), (int)Math.Floor(Mod_RemoveButton[EntryID].Top + LabelSize.Height * 0.1));
            Mod_ContainsLabel[EntryID].Tag = EntryID;
            Mod_ContainsLabel[EntryID].Click += Mod_ContainsLabel_Click;
            if (File.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\LoadEdit_Mod.dat"))
            {
                int Mod_PakCount = 0;
                int Mod_AutoModCount = 0;
                var LE_Mod_Content = File.ReadAllLines(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\LoadEdit_Mod.dat");
                foreach (string line in LE_Mod_Content)
                {
                    if (line.EndsWith(".pak"))
                    {
                        Mod_PakCount++;
                    }
                    else if (line.EndsWith(".txt"))
                    {
                        Mod_AutoModCount++;
                    }
                }

                Mod_ContainsLabel[EntryID].LinkColor = Color.PaleGreen;
                Mod_ContainsLabel[EntryID].VisitedLinkColor = Color.PaleGreen;
                Mod_ContainsLabel[EntryID].ActiveLinkColor = Color.Green;
                Mod_ContainsLabel[EntryID].Text = "| Paks: " + Mod_PakCount.ToString() + "(" + PakCount.ToString() + ") | AutoMod: " + Mod_AutoModCount.ToString() + "(" + AutoModCount.ToString() + ") |";
            }
            else
            {
                Mod_ContainsLabel[EntryID].LinkColor = System.Drawing.SystemColors.GradientActiveCaption;
                Mod_ContainsLabel[EntryID].VisitedLinkColor = System.Drawing.SystemColors.GradientActiveCaption;
                Mod_ContainsLabel[EntryID].ActiveLinkColor = System.Drawing.SystemColors.Highlight;
                Mod_ContainsLabel[EntryID].Text = "| Paks: " + PakCount.ToString() + " | AutoMod: " + AutoModCount.ToString() + " |";
            }
            LabelSize = g.MeasureString(Mod_ContainsLabel[EntryID].Text, Mod_ContainsLabel[EntryID].Font);
            //LinkLabel[] Mod_LinkButton = new LinkLabel[50];
            Mod_LinkButton[EntryID] = new LinkLabel();
            Mod_LinkButton[EntryID].Text = "Link";
            Mod_LinkButton[EntryID].LinkColor = System.Drawing.SystemColors.Highlight;
            Mod_LinkButton[EntryID].VisitedLinkColor = System.Drawing.SystemColors.Highlight;
            Mod_LinkButton[EntryID].ActiveLinkColor = System.Drawing.SystemColors.ActiveCaption;
            Mod_LinkButton[EntryID].Location = new System.Drawing.Point((int)Math.Floor(Mod_ContainsLabel[EntryID].Left + LabelSize.Width + ButtonSpacing * 3), Mod_RemoveButton[EntryID].Top);
            Mod_LinkButton[EntryID].Tag = ModURL;
            Mod_LinkButton[EntryID].Click += Mod_LinkButton_Click;
            Mod_LinkButton[EntryID].AutoSize = true;
            Mod_LinkButton[EntryID].Font = new Font(Mod_LinkButton[EntryID].Font.FontFamily, 12);
            if (ModURL == string.Empty || ModURL == "None")
            {
                Mod_LinkButton[EntryID].Visible = false;
            }
            //CheckBox[] Mod_EnabledCB = new CheckBox[50];
            Mod_EnabledCB[EntryID] = new CheckBox();
            if (isEnabled == "Checked")
            {
                Mod_EnabledCB[EntryID].Checked = true;
            }
            else
            {
                Mod_EnabledCB[EntryID].Checked = false;
            }
            Mod_EnabledCB[EntryID].ForeColor = SystemColors.ActiveCaption;
            Mod_EnabledCB[EntryID].Font = new Font(Mod_EnabledCB[EntryID].Font.FontFamily, 12);
            Mod_EnabledCB[EntryID].AutoSize = true;
            Mod_EnabledCB[EntryID].Text = "Enabled";
            Mod_EnabledCB[EntryID].Tag = EntryID;
            LabelSize = g.MeasureString(Mod_EnabledCB[EntryID].Text, Mod_EnabledCB[EntryID].Font);
            Mod_EnabledCB[EntryID].Location = new Point(PanelSize.Width - (int)Math.Floor(LabelSize.Width * 1.4), Mod_RemoveButton[EntryID].Top);
            Mod_EnabledCB[EntryID].CheckStateChanged += ModEnabledCB_CheckStateChanged;
            //Label[] Mod_AuthorLabel = new Label[50];
            Mod_AuthorLabel[EntryID] = new Label();
            Mod_AuthorLabel[EntryID].BackColor = System.Drawing.Color.FromArgb(32, 34, 81);
            Mod_AuthorLabel[EntryID].ForeColor = System.Drawing.SystemColors.ActiveCaption;
            Mod_AuthorLabel[EntryID].Font = new Font(Mod_NameLabel[EntryID].Font.FontFamily, 12);
            Mod_AuthorLabel[EntryID].Text = "By: " + ModAuthor;
            Mod_AuthorLabel[EntryID].AutoSize = true;
            LabelSize = g.MeasureString(Mod_AuthorLabel[EntryID].Text, Mod_AuthorLabel[EntryID].Font);
            Mod_AuthorLabel[EntryID].Location = new Point(Mod_EnabledCB[EntryID].Left - (int)Math.Floor(LabelSize.Width + ButtonSpacing * 2), Mod_RemoveButton[EntryID].Top);
            //Label[] Mod_SupportedVersionsLabel = new Label[50];
            Mod_SupportedVersionsLabel[EntryID] = new Label();
            Mod_SupportedVersionsLabel[EntryID].BackColor = System.Drawing.Color.FromArgb(32, 34, 81);
            Mod_SupportedVersionsLabel[EntryID].ForeColor = System.Drawing.SystemColors.ActiveCaption;
            Mod_SupportedVersionsLabel[EntryID].Font = new Font(Mod_NameLabel[EntryID].Font.FontFamily, 10);
            Mod_SupportedVersionsLabel[EntryID].Text = SupportedVersions;
            Mod_SupportedVersionsLabel[EntryID].AutoSize = true;
            Mod_SupportedVersionsLabel[EntryID].Location = new Point(Mod_NameLabel[EntryID].Left, Mod_NameLabel[EntryID].Bottom + ButtonSpacing * 2);
            toolTip1.SetToolTip(Mod_SupportedVersionsLabel[EntryID], Mod_SupportedVersionsLabel[EntryID].Text);
            if (isVersionValid(SupportedVersions) == false)
            {
                Mod_ErrorLabel[EntryID].Text = "Version Mismatch";
                Mod_ErrorLabel[EntryID].Visible = true;
                Mod_ErrorLabel[EntryID].BringToFront();
                Mod_SupportedVersionsLabel[EntryID].ForeColor = System.Drawing.Color.LightCoral;
                Mod_EnabledCB[EntryID].Enabled = false;
                Mod_EnabledCB[EntryID].Checked = false;
            }
            else if (RequiresDataTables(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName) == true)
            {
                if (SkippedDTs == true)
                {
                    Mod_ErrorLabel[EntryID].Text = "Missing DataTables";
                    Mod_ErrorLabel[EntryID].Visible = true;
                    Mod_ErrorLabel[EntryID].BringToFront();
                    Mod_SupportedVersionsLabel[EntryID].ForeColor = System.Drawing.Color.LightCoral;
                    Mod_EnabledCB[EntryID].Enabled = false;
                    Mod_EnabledCB[EntryID].Checked = false;
                }
            }
            LabelSize = g.MeasureString(Mod_ErrorLabel[EntryID].Text, Mod_ErrorLabel[EntryID].Font);
            Mod_ErrorLabel[EntryID].Location = new Point(Mod_VersionLabel[EntryID].Left - (int)Math.Floor(LabelSize.Width * 1.05), Mod_Icon[EntryID].Top + (int)Math.Floor(LabelSize.Height * 0.25));

            //Label[] Mod_CharactersLabel = new Label[50];
            Mod_CharactersLabel[EntryID] = new Label();
            Mod_CharactersLabel[EntryID].BackColor = System.Drawing.Color.FromArgb(32, 34, 81);
            Mod_CharactersLabel[EntryID].ForeColor = System.Drawing.SystemColors.GradientActiveCaption;
            Mod_CharactersLabel[EntryID].Font = new Font(Mod_NameLabel[EntryID].Font.FontFamily, 10);
            Mod_CharactersLabel[EntryID].Text = Characters;
            toolTip1.SetToolTip(Mod_CharactersLabel[EntryID], Mod_CharactersLabel[EntryID].Text);
            Mod_CharactersLabel[EntryID].AutoSize = true;
            Mod_CharactersLabel[EntryID].Location = new Point(Mod_NameLabel[EntryID].Left, Mod_SupportedVersionsLabel[EntryID].Bottom);

            Mod_Panel[EntryID].Controls.Add(Mod_Icon[EntryID]);
            Mod_Panel[EntryID].Controls.Add(Mod_NameLabel[EntryID]);
            Mod_Panel[EntryID].Controls.Add(Mod_ErrorLabel[EntryID]);
            Mod_Panel[EntryID].Controls.Add(Mod_VersionLabel[EntryID]);
            Mod_Panel[EntryID].Controls.Add(Mod_SupportedVersionsLabel[EntryID]);
            Mod_Panel[EntryID].Controls.Add(Mod_CharactersLabel[EntryID]);
            Mod_Panel[EntryID].Controls.Add(Mod_ContainsLabel[EntryID]);
            Mod_Panel[EntryID].Controls.Add(Mod_AuthorLabel[EntryID]);
            Mod_Panel[EntryID].Controls.Add(Mod_RemoveButton[EntryID]);
            Mod_Panel[EntryID].Controls.Add(Mod_ReloadButton[EntryID]);
            Mod_Panel[EntryID].Controls.Add(Mod_EditButton[EntryID]);
            Mod_Panel[EntryID].Controls.Add(Mod_LinkButton[EntryID]);
            Mod_Panel[EntryID].Controls.Add(Mod_EnabledCB[EntryID]);

            if (Dependencies.Contains(","))
            {
                Mod_Dependencies[EntryID] = new List<string>();
                string[] SplitChars = Dependencies.Split(",");
                foreach (string s in SplitChars)
                {
                    string TrimmedS = s.Trim();
                    Mod_Dependencies[EntryID].Add(TrimmedS);
                }
            }
            else
            {
                Mod_Dependencies[EntryID] = new List<string>();
                string TrimmedS = Dependencies.Trim();
                if (TrimmedS != string.Empty)
                {
                    Mod_Dependencies[EntryID].Add(TrimmedS);
                }
            }

            if (Incompatibilities.Contains(","))
            {
                Mod_Incompatibilities[EntryID] = new List<string>();
                string[] SplitChars = Incompatibilities.Split(",");
                foreach (string s in SplitChars)
                {
                    string TrimmedS = s.Trim();
                    Mod_Incompatibilities[EntryID].Add(TrimmedS);
                }
            }
            else
            {
                Mod_Incompatibilities[EntryID] = new List<string>();
                string TrimmedS = Incompatibilities.Trim();
                if (TrimmedS != string.Empty)
                {
                    Mod_Incompatibilities[EntryID].Add(TrimmedS);
                }
            }

            if (FirstCategory == string.Empty)
            {
                FirstCategory = "Other";
            }

            ModFlow_Panel.Invoke((System.Windows.Forms.MethodInvoker)delegate
            {
                //ModFlow_Panel.Controls.Add(Mod_Panel[EntryID]);
                GetCategoryFlow(FirstCategory).Controls.Add(Mod_Panel[EntryID]);
                Mod_Entries.Add(EntryID);
                Mod_CurrentEntryID += 1;
            });
        }

        private bool isVersionValid(string Supported)
        {
            if (Supported.Contains(LoadedWLVersion) || Supported.Contains("All Versions") || Supported.Contains(LoadedUEVersion))
            {
                return true;
            }
            else { return false; }
        }

        private bool RequiresDataTables(string Path)
        {
            if (Directory.GetFiles(Path + @"\AutoMod").Length != 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void ModFlow_Panel_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
        }

        private void ModFlow_Panel_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            List<string> Mods = new List<string>();
            List<string> Modpacks = new List<string>();
            List<string> MSMods = new List<string>();
            foreach (string file in files)
            {
                if (file.EndsWith(".wlmm"))
                {
                    Mods.Add(file);
                }
                else if (file.EndsWith(".wlmp"))
                {
                    Modpacks.Add(file);
                }
                else if (file.EndsWith(".mod"))
                {
                    MSMods.Add(file);
                }
            }
            if (Mods.Count > 0)
            {
                ProgressPanel.Show();
                ProgressTitle_Label.Text = "Loading Mods...";
                ProgressInfo_Label.Text = "Initializing...";
                BuildModProgress_PB.Value = 0;
                BuildModProgress_PB.Maximum = Mods.Count;

                // Create a thread and call a background method
                Thread backgroundThread = new Thread(() => AddMods(Mods));
                // Start thread
                backgroundThread.Start();
            }
            else if (Modpacks.Count > 0)
            {
                ModPackPath = Modpacks[0];
                LoadModPack();
            }
            else if (MSMods.Count > 0)
            {
                ProgressPanel.Show();
                ProgressTitle_Label.Text = "Converting Mods...";
                ProgressInfo_Label.Text = "Initializing...";
                BuildModProgress_PB.Value = 0;
                BuildModProgress_PB.Maximum = MSMods.Count;

                // Create a thread and call a background method
                Thread backgroundThread = new Thread(() => ConvertMods(MSMods));
                // Start thread
                backgroundThread.Start();
            }
        }

        private void Mod_RemoveButton_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to remove this mod?", "Wild Life Mod Manager", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                LinkLabel Casted = sender as LinkLabel;
                int EntryID = int.Parse(Casted.Tag.ToString());

                //Remove the mod files
                Directory.Delete(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Mod_NameLabel[EntryID].Text, true);
                if (File.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Mod_NameLabel[EntryID].Text + ".wlmm"))
                {
                    File.Delete(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Mod_NameLabel[EntryID].Text + ".wlmm");
                }

                AddChange("Removed mod: " + Mod_NameLabel[EntryID].Text);

                Mod_Icon[EntryID].Dispose();
                Mod_NameLabel[EntryID].Dispose();
                Mod_ErrorLabel[EntryID].Dispose();
                Mod_VersionLabel[EntryID].Dispose();
                Mod_SupportedVersionsLabel[EntryID].Dispose();
                Mod_CharactersLabel[EntryID].Dispose();
                Mod_ContainsLabel[EntryID].Dispose();
                Mod_AuthorLabel[EntryID].Dispose();
                Mod_RemoveButton[EntryID].Dispose();
                Mod_ReloadButton[EntryID].Dispose();
                Mod_EditButton[EntryID].Dispose();
                Mod_LinkButton[EntryID].Dispose();
                Mod_EnabledCB[EntryID].Dispose();
                Mod_Panel[EntryID].Dispose();
                Mod_WLMMPath[EntryID] = string.Empty;
                Mod_Categories[EntryID] = string.Empty;

                Mod_Entries.Remove(EntryID);

                if (Mod_Entries.Count == 0)
                {
                    Mod_CurrentEntryID = 0;
                    NoModsFound_Label.Show();
                }

                ConflictCheck();
                DependenciesCheck();
            }
        }

        private void Mod_LinkButton_Click(object sender, EventArgs e)
        {
            LinkLabel Casted = sender as LinkLabel;
            //Process.Start("explorer", Casted.Tag.ToString());
            ExpandedLink_Panel.Show();
            ExpandedLink_LL.Text = Casted.Tag.ToString();
        }

        private void Mod_ContainsLabel_Click(object sender, EventArgs e)
        {
            LinkLabel Casted = sender as LinkLabel;
            int EntryID = int.Parse(Casted.Tag.ToString());
            SelectedModID = EntryID;
            LoadEdit_Panel.Show();
            Load_LoadEdit(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Mod_NameLabel[EntryID].Text);
        }

        private void Mod_ReloadButton_Click(object sender, EventArgs e)
        {
            LinkLabel Casted = sender as LinkLabel;
            int EntryID = int.Parse(Casted.Tag.ToString());
            List<string> ValidMods = new List<string>();
            ValidMods.Add(Mod_WLMMPath[EntryID]);
            Directory.Delete(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Path.GetFileNameWithoutExtension(Mod_WLMMPath[EntryID]), true);
            AddMods(ValidMods);
        }

        private void Mod_EditButton_Click(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LinkLabel Casted = sender as LinkLabel;
            int EntryID = int.Parse(Casted.Tag.ToString());

            if (e.Button == MouseButtons.Left)
            {
                ModCreator ModCreator_Form = new ModCreator();
                ModCreator_Form.Show();
                ModCreator_Form.TransferInfo(LoadedWLPath, LoadedWLVersion, LoadedUEVersion, this);
                ModCreator_Form.LoadMod(Mod_WLMMPath[EntryID]);
            }
            else if (e.Button == MouseButtons.Right)
            {
                Process.Start("explorer.exe", Path.GetDirectoryName(Mod_WLMMPath[EntryID]));
            }

        }

        private void ModEnabledCB_CheckStateChanged(object sender, EventArgs e)
        {
            CheckBox Casted = sender as CheckBox;
            int EntryID = int.Parse(Casted.Tag.ToString());
            File.WriteAllText(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Mod_NameLabel[EntryID].Text + @"\Enabled.dat", Casted.CheckState.ToString());
            AddChange("Changed " + Mod_NameLabel[EntryID].Text + " Enabled to: " + Casted.CheckState.ToString());
        }

        private void Cat_Button_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Button Casted = sender as System.Windows.Forms.Button;
            int EntryID = int.Parse(Casted.Tag.ToString());

            if (Cat_Flow[EntryID].Visible == false)
            {
                Cat_Flow[EntryID].Show();
                Cat_Button[EntryID].Image = Properties.Resources.ArrowSmall_D;
            }
            else
            {
                Cat_Flow[EntryID].Hide();
                Cat_Button[EntryID].Image = Properties.Resources.ArrowSmall_R;
            }
        }

        private void RemoveMods_Button_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to remove ALL mods?", "Wild Life Mod Manager", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                AddChange("Removing all mods.");
                foreach (int EntryID in Mod_Entries)
                {
                    //Remove the mod files
                    Directory.Delete(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Mod_NameLabel[EntryID].Text, true);
                    if (File.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Mod_NameLabel[EntryID].Text + ".wlmm"))
                    {
                        File.Delete(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Mod_NameLabel[EntryID].Text + ".wlmm");
                    }
                    AddChange("Removed mod: " + Mod_NameLabel[EntryID].Text);

                    Mod_Icon[EntryID].Dispose();
                    Mod_NameLabel[EntryID].Dispose();
                    Mod_ErrorLabel[EntryID].Dispose();
                    Mod_VersionLabel[EntryID].Dispose();
                    Mod_SupportedVersionsLabel[EntryID].Dispose();
                    Mod_CharactersLabel[EntryID].Dispose();
                    Mod_ContainsLabel[EntryID].Dispose();
                    Mod_AuthorLabel[EntryID].Dispose();
                    Mod_RemoveButton[EntryID].Dispose();
                    Mod_ReloadButton[EntryID].Dispose();
                    Mod_EditButton[EntryID].Dispose();
                    Mod_LinkButton[EntryID].Dispose();
                    Mod_EnabledCB[EntryID].Dispose();
                    Mod_Panel[EntryID].Dispose();
                    Mod_WLMMPath[EntryID] = string.Empty;
                    Mod_Categories[EntryID] = string.Empty;
                }
                Mod_Entries.Clear();
                Mod_CurrentEntryID = 0;

                //Clear Cats
                foreach (int EntryID in Cat_Entries)
                {
                    Cat_Button[EntryID].Dispose();
                    if (Cat_Flow[EntryID] != null)
                    {
                        Cat_Flow[EntryID].Dispose();
                    }
                }
                Cat_Entries.Clear();
                Cat_CurrentEntryID = 0;

                NoModsFound_Label.Show();
            }
        }

        private void AddChange(String ChangeString)
        {
            this.Invoke((System.Windows.Forms.MethodInvoker)delegate
            {
                if (HasOldChanges == false && DT_Updater_Panel.Visible == false)
                {
                    ChangesMade++;
                    BuildMods_Button.Enabled = true;
                    ChangesMade_Label.Text = "Changes Made: " + ChangesMade.ToString();
                    ChangesLB.Items.Insert(0, ChangeString);
                    Debug.WriteLine(ChangeString);
                }
            });

            SaveSession();
        }

        private void BuildMods_Button_Click(object sender, EventArgs e)
        {
            ProgressPanel.Show();
            ProgressTitle_Label.Text = "Building Mods...";
            ProgressInfo_Label.Text = "Initializing...";
            BuildModProgress_PB.Value = 0;
            BuildModProgress_PB.Maximum = Mod_Entries.Count + 2;
            BuildMods_Button.Enabled = false;
            Tutorial_3.Hide();
            TutorialEnabled = false;

            // Create a thread and call a background method
            Thread backgroundThread = new Thread(() => BuildMods());
            // Start thread
            backgroundThread.Start();
        }

        private void BuildMods()
        {
            BuildLog = "WLMM - " + WLMM_Version + " - Build Log\n";
            BuildLog += "DataTable Version: " + Datatable_Version + "\n";
            BuildLog += "Initializing...\n";

            bool HasAutoMod = false;
            List<string> ActiveMods = new List<string>();
            Dictionary<string, string> HashDict = new Dictionary<string, string>();
            //ActiveMods.Add("AutoMod_P.pak");
            ActiveMods.Add("WildLifeC-Windows.pak");
            //Clear files in AutoMod
            BuildLog += "Clearing AutoMod...\n";
            if (Directory.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod"))
            {
                foreach (string file in Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod"))
                {
                    BuildLog += "- " + Path.GetFileName(file) + ".\n";
                    File.Delete(file);
                }
            }
            else
            {
                Directory.CreateDirectory(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod");
            }

            // External Mods
            // Extract .wlmms
            //List<string> ExternalMods = new List<string>();
            //Dictionary<string, string> ExternalModsPaths = new Dictionary<string, string>();
            //Dictionary<string, string> ExternalModsWLs = new Dictionary<string, string>();
            foreach (string EXM in ExternalMods)
            {
                if (Directory.Exists(ExternalModsPaths[EXM]))
                {
                    if (Directory.Exists(ExternalModsPaths[EXM] + @"\Extracted"))
                    {
                        Directory.Delete(ExternalModsPaths[EXM] + @"\Extracted", true);
                    }
                    Directory.CreateDirectory(ExternalModsPaths[EXM] + @"\Extracted");
                    foreach (string modpath in Directory.EnumerateFiles(ExternalModsPaths[EXM], "*.wlmm"))
                    {
                        //Unzip to ExternalModsPaths\Extracted\Mod Name
                        ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                        {
                            ProgressInfo_Label.Text = "Unpacking External Mod " + Path.GetFileName(modpath) + "...";
                        });

                        ZipFile.ExtractToDirectory(modpath, ExternalModsPaths[EXM] + @"\Extracted\" + Path.GetFileNameWithoutExtension(modpath), true);

                        //Calculate hash for each .pak
                        string Hashes = string.Empty;
                        foreach (string file in Directory.EnumerateFiles(ExternalModsPaths[EXM] + @"\Extracted\" + Path.GetFileNameWithoutExtension(modpath) + @"\Paks", "*.pak"))
                        {
                            ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                            {
                                ProgressInfo_Label.Text = "Calculating MD5 hash for " + Path.GetFileName(file) + "...";
                            });
                            string Md5Hash = CalculateMD5(file);
                            Hashes += Path.GetFileName(file) + " = " + Md5Hash + "\n";
                        }
                        Hashes = Hashes.Trim();
                        File.WriteAllText(ExternalModsPaths[EXM] + @"\Extracted\" + Path.GetFileNameWithoutExtension(modpath) + @"\Integrity.dat", Hashes);
                        File.WriteAllText(ExternalModsPaths[EXM] + @"\Extracted\" + Path.GetFileNameWithoutExtension(modpath) + @"\WLMM.dat", modpath);
                    }
                    // Move .paks to Game and .txt to AutoMod
                    BuildLog += "Copying external .paks and AutoMod files...\n";
                    ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                    {
                        ProgressInfo_Label.Text = "Copying external .pak files to Wild Life..."; //1
                    });
                    // Get all folders in Extracted
                    string FCMessage = string.Empty;
                    foreach (string ModPath in Directory.EnumerateDirectories(ExternalModsPaths[EXM] + @"\Extracted\", "*"))
                    {
                        string ModName = Path.GetFileName(ModPath);
                        if (ModName == "AutoMod") { continue; }
                        BuildLog += "+ " + ModName + "\n";
                        string isEnabled = File.ReadAllText(ExternalModsPaths[EXM] + @"\Extracted\" + ModName + @"\Enabled.dat");
                        List<string> EnabledPaks = new List<string>();
                        List<string> EnabledAutoMod = new List<string>();
                        if (isEnabled == "Checked")
                        {
                            if (File.Exists(ExternalModsPaths[EXM] + @"\Extracted\" + ModName + @"\LoadEdit_Mod.dat"))
                            {
                                BuildLog += "+ " + "Load Edit Modified" + "\n";
                                var LE_Mod_Content = File.ReadAllLines(ExternalModsPaths[EXM] + @"\Extracted\" + ModName + @"\LoadEdit_Mod.dat");
                                foreach (string line in LE_Mod_Content)
                                {
                                    if (line.EndsWith(".pak"))
                                    {
                                        EnabledPaks.Add(line.Trim());
                                    }
                                    else if (line.EndsWith(".txt"))
                                    {
                                        EnabledAutoMod.Add(line.Trim());
                                    }
                                }
                            }

                            try
                            {
                                //Copy .paks to Game
                                foreach (string pak in Directory.EnumerateFiles(ExternalModsPaths[EXM] + @"\Extracted\" + ModName + @"\Paks", "*.pak"))
                                {
                                    if (EnabledPaks.Count == 0)
                                    {
                                        BuildLog += "+ + " + Path.GetFileName(pak) + "\n";
                                        File.Copy(pak, LoadedWLPath + @"\WildLifeC\Content\Paks\" + Path.GetFileName(pak), true);
                                        ActiveMods.Add(Path.GetFileName(pak));
                                    }
                                    else
                                    {
                                        if (EnabledPaks.Contains(Path.GetFileName(pak)))
                                        {
                                            BuildLog += "+ + " + Path.GetFileName(pak) + "\n";
                                            File.Copy(pak, LoadedWLPath + @"\WildLifeC\Content\Paks\" + Path.GetFileName(pak), true);
                                            ActiveMods.Add(Path.GetFileName(pak));
                                        }
                                        else
                                        {
                                            BuildLog += "+ - [Disabled] " + Path.GetFileName(pak) + "\n";
                                        }
                                    }
                                }

                                //Copy .txt and .collection to AutoMod
                                foreach (string AMFile in Directory.EnumerateFiles(ExternalModsPaths[EXM] + @"\Extracted\" + ModName + @"\AutoMod", "*.txt"))
                                {
                                    if (EnabledAutoMod.Count == 0)
                                    {
                                        BuildLog += "+ + " + Path.GetFileName(AMFile) + "\n";
                                        File.Copy(AMFile, Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod\" + Path.GetFileName(AMFile), true);
                                        HasAutoMod = true;
                                    }
                                    else
                                    {
                                        if (EnabledAutoMod.Contains(Path.GetFileName(AMFile)))
                                        {
                                            BuildLog += "+ + " + Path.GetFileName(AMFile) + "\n";
                                            File.Copy(AMFile, Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod\" + Path.GetFileName(AMFile), true);
                                            HasAutoMod = true;
                                        }
                                        else
                                        {
                                            BuildLog += "+ - [Disabled] " + Path.GetFileName(AMFile) + "\n";
                                        }
                                    }
                                }
                                foreach (string AMFile in Directory.EnumerateFiles(ExternalModsPaths[EXM] + @"\Extracted\" + ModName + @"\AutoMod", "*.collection"))
                                {
                                    BuildLog += "+ + " + Path.GetFileName(AMFile) + "\n";
                                    File.Copy(AMFile, Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod\" + Path.GetFileName(AMFile), true);
                                    HasAutoMod = true;
                                }

                                //Read Integrity.dat
                                if (BS_VerifyFI_CB.Checked)
                                {
                                    if (File.Exists(ExternalModsPaths[EXM] + @"\Extracted\" + ModName + @"\Integrity.dat"))
                                    {
                                        string[] Integrity = File.ReadAllLines(ExternalModsPaths[EXM] + @"\Extracted\" + ModName + @"\Integrity.dat");
                                        foreach (string hash in Integrity)
                                        {
                                            if (HashDict.ContainsKey(GetSlice(hash, "=", 0)) == false)
                                            {
                                                HashDict.Add(GetSlice(hash, "=", 0), GetSlice(hash, "=", 1));
                                            }
                                            else
                                            {
                                                BuildLog += "+ - " + GetSlice(hash, "=", 0) + " already exists in HashDict.\n";
                                            }
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                FCMessage = ex.Message;
                                BuildLog += "+ - Failed deploying external mod: " + ModName + "\n";
                                BuildLog += "+ - ex: " + FCMessage + "\n";
                                MessageBox.Show("Failed deploying external mod: " + ModName + "\nCheck build log for detailed info.", "Wild Life Mod Manager");
                                ResetFromBuilding("Failure");
                                return;
                            }
                        }
                        else
                        {
                            BuildLog += "+ - Disabled\n";
                        }
                        //BuildModProgress_PB.Invoke((System.Windows.Forms.MethodInvoker)delegate
                        //{
                        //    BuildModProgress_PB.Value++;
                        //});
                    }
                }
            }



            BuildLog += "Copying .paks and AutoMod files...\n";
            ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
            {
                ProgressInfo_Label.Text = "Copying .pak files to Wild Life..."; //1
            });

            // Get all folders in Loaded
            string FileCopyMessage = string.Empty;
            foreach (string ModPath in Directory.EnumerateDirectories(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded", "*"))
            {
                string ModName = Path.GetFileName(ModPath);
                if (ModName == "AutoMod") { continue; }
                BuildLog += "+ " + ModName + "\n";
                string isEnabled = File.ReadAllText(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\Enabled.dat");
                List<string> EnabledPaks = new List<string>();
                List<string> EnabledAutoMod = new List<string>();
                if (isEnabled == "Checked")
                {
                    if (File.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\LoadEdit_Mod.dat"))
                    {
                        BuildLog += "+ " + "Load Edit Modified" + "\n";
                        var LE_Mod_Content = File.ReadAllLines(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\LoadEdit_Mod.dat");
                        foreach (string line in LE_Mod_Content)
                        {
                            if (line.EndsWith(".pak"))
                            {
                                EnabledPaks.Add(line.Trim());
                            }
                            else if (line.EndsWith(".txt"))
                            {
                                EnabledAutoMod.Add(line.Trim());
                            }
                        }
                    }

                    try
                    {
                        //Copy .paks to Game
                        foreach (string pak in Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\Paks", "*.pak"))
                        {
                            if (EnabledPaks.Count == 0)
                            {
                                BuildLog += "+ + " + Path.GetFileName(pak) + "\n";
                                File.Copy(pak, LoadedWLPath + @"\WildLifeC\Content\Paks\" + Path.GetFileName(pak), true);
                                ActiveMods.Add(Path.GetFileName(pak));
                            }
                            else
                            {
                                if (EnabledPaks.Contains(Path.GetFileName(pak)))
                                {
                                    BuildLog += "+ + " + Path.GetFileName(pak) + "\n";
                                    File.Copy(pak, LoadedWLPath + @"\WildLifeC\Content\Paks\" + Path.GetFileName(pak), true);
                                    ActiveMods.Add(Path.GetFileName(pak));
                                }
                                else
                                {
                                    BuildLog += "+ - [Disabled] " + Path.GetFileName(pak) + "\n";
                                }
                            }
                        }

                        //Copy .txt and .collection to AutoMod
                        foreach (string AMFile in Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\AutoMod", "*.txt"))
                        {
                            if (EnabledAutoMod.Count == 0)
                            {
                                BuildLog += "+ + " + Path.GetFileName(AMFile) + "\n";
                                File.Copy(AMFile, Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod\" + Path.GetFileName(AMFile), true);
                                HasAutoMod = true;
                            }
                            else
                            {
                                if (EnabledAutoMod.Contains(Path.GetFileName(AMFile)))
                                {
                                    BuildLog += "+ + " + Path.GetFileName(AMFile) + "\n";
                                    File.Copy(AMFile, Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod\" + Path.GetFileName(AMFile), true);
                                    HasAutoMod = true;
                                }
                                else
                                {
                                    BuildLog += "+ - [Disabled] " + Path.GetFileName(AMFile) + "\n";
                                }
                            }
                        }
                        foreach (string AMFile in Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\AutoMod", "*.collection"))
                        {
                            BuildLog += "+ + " + Path.GetFileName(AMFile) + "\n";
                            File.Copy(AMFile, Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod\" + Path.GetFileName(AMFile), true);
                            HasAutoMod = true;
                        }

                        //Read Integrity.dat
                        if (BS_VerifyFI_CB.Checked)
                        {
                            if (File.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\Integrity.dat"))
                            {
                                string[] Integrity = File.ReadAllLines(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\Integrity.dat");
                                foreach (string hash in Integrity)
                                {
                                    if (HashDict.ContainsKey(GetSlice(hash, "=", 0)) == false)
                                    {
                                        HashDict.Add(GetSlice(hash, "=", 0), GetSlice(hash, "=", 1));
                                    }
                                    else
                                    {
                                        BuildLog += "+ - " + GetSlice(hash, "=", 0) + " already exists in HashDict.\n";
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        FileCopyMessage = ex.Message;
                        BuildLog += "+ - Failed deploying mod: " + ModName + "\n";
                        BuildLog += "+ - ex: " + FileCopyMessage + "\n";
                        MessageBox.Show("Failed deploying mod: " + ModName + "\nCheck build log for detailed info.", "Wild Life Mod Manager");
                        ResetFromBuilding("Failure");
                        return;
                    }
                }
                else
                {
                    BuildLog += "+ - Disabled\n";
                }
                BuildModProgress_PB.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    BuildModProgress_PB.Value++;
                });
            }

            //Check for files in AutoMod folder
            if (HasAutoMod || BS_AlwaysRunAM_CB.Checked == true)
            {
                ActiveMods.Add("AutoMod_P.pak");
            }

            //Check what .paks are not in the active mods
            FileCopyMessage = string.Empty;
            bool KeepAll = false;
            bool RememberAll = false;
            bool RemoveAll = false;
            foreach (string pak in Directory.EnumerateFiles(LoadedWLPath + @"\WildLifeC\Content\Paks", "*.pak"))
            {
                bool Found = false;
                foreach (string am in ActiveMods)
                {
                    if (Path.GetFileName(pak) == am)
                    {
                        Found = true;
                    }
                }
                if (Found == false)
                {
                    BuildLog += "Found mod outside of active mods: " + Path.GetFileName(pak) + "\n";

                    string Result = "Keep";
                    if (RemoveAll == true)
                    {
                        Result = "RemoveAll";
                    }
                    else if (KeepAll == true)
                    {
                        if (RememberAll == true)
                        {
                            Result = "KeepAllRemember";
                        }
                        else
                        {
                            continue;
                        }
                    }
                    else if (PakWhitelist.Contains(Path.GetFileNameWithoutExtension(pak)))
                    {
                        BuildLog += "Mod found in whitelist\n";
                    }
                    else
                    {
                        this.Invoke((System.Windows.Forms.MethodInvoker)delegate
                        {
                            this.Enabled = false;
                        });
                        CustomMsgBox CustomMsgBox_Form = new CustomMsgBox();
                        CustomMsgBox_Form.InactiveMod(Path.GetFileNameWithoutExtension(pak), this);
                        DialogResult dialogResult = CustomMsgBox_Form.ShowDialog();
                        if (dialogResult == DialogResult.Yes)
                        {
                            //Keep
                            Result = "Keep";
                        }
                        else if (dialogResult == DialogResult.OK)
                        {
                            //Keep Remember
                            Result = "KeepRemember";
                        }
                        else if (dialogResult == DialogResult.Continue)
                        {
                            //Keep All
                            Result = "KeepAll";
                        }
                        else if (dialogResult == DialogResult.Abort)
                        {
                            //Keep All Remember
                            Result = "KeepAllRemember";
                        }
                        else if (dialogResult == DialogResult.No)
                        {
                            //Remove
                            Result = "Remove";
                        }
                        else if (dialogResult == DialogResult.Cancel)
                        {
                            //Remove All
                            Result = "RemoveAll";
                        }
                    }

                    try
                    {
                        if (Result == "Keep")
                        {
                            //Keep
                            BuildLog += "+ Keeping\n";
                        }
                        else if (Result == "KeepRemember")
                        {
                            //Keep Remember
                            BuildLog += "+ Keeping and remembering\n";
                            ManagePakWhitelist("Add", Path.GetFileNameWithoutExtension(pak));
                        }
                        else if (Result == "KeepAllRemember")
                        {
                            //Keep All Remember
                            KeepAll = true;
                            RememberAll = true;
                            BuildLog += "+ Keeping and remembering\n";
                            ManagePakWhitelist("Add", Path.GetFileNameWithoutExtension(pak));
                        }
                        else if (Result == "KeepAll")
                        {
                            //Keep All
                            KeepAll = true;
                            BuildLog += "+ Keeping\n";
                        }
                        else if (Result == "Remove")
                        {
                            //Remove
                            BuildLog += "- Deleting.\n";
                            File.Delete(pak);
                        }
                        else if (Result == "RemoveAll")
                        {
                            //Remove All
                            BuildLog += "- Deleting.\n";
                            File.Delete(pak);
                            RemoveAll = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        FileCopyMessage = ex.Message;
                        BuildLog += "- Failed removing inactive .pak: " + Path.GetFileName(pak) + "\n";
                        BuildLog += "- ex: " + FileCopyMessage + "\n";
                        MessageBox.Show("Failed removing inactive .pak: " + Path.GetFileName(pak) + "\nIs the file in use?", "Wild Life Mod Manager");
                        ResetFromBuilding("Failure");
                        return;
                    }
                }
            }

            if (HasAutoMod || BS_AlwaysRunAM_CB.Checked == true)
            {
                BuildLog += "AutoMod Process...\n";
                if (BS_AlwaysRunAM_CB.Checked == true)
                {
                    BuildLog += "(AutoMod Process Forced)\n";
                }
                BuildLog += "+ Generating .JSON files...\n";
                //AutoMod Process
                //Generate .json files //2
                string JSON_Message = GenerateJSON();
                if (JSON_Message != "Success")
                {
                    BuildLog += "+ - Failed .JSON generation.\n";
                    BuildLog += "+ - ex: " + JSON_Message + "\n";
                    MessageBox.Show(JSON_Message, "Wild Life Mod Manager");
                    ResetFromBuilding("Failure");
                    return;
                }
                BuildLog += "+ + " + JSON_Message + ".\n";
                BuildModProgress_PB.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    BuildModProgress_PB.Value++;
                });
                BuildLog += "+ Serializing files...\n";
                //Serialize to .uasset //3
                string UAsset_Message = SerializeToUAsset();
                if (UAsset_Message != "Success")
                {
                    BuildLog += "+ - Failed serialization.\n";
                    BuildLog += "+ - ex: " + UAsset_Message + "\n";
                    MessageBox.Show(UAsset_Message, "Wild Life Mod Manager");
                    ResetFromBuilding("Failure");
                    return;
                }
                BuildLog += "+ + " + UAsset_Message + ".\n";
                BuildModProgress_PB.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    BuildModProgress_PB.Value++;
                });
                BuildLog += "+ Packaging AutoMod_P.pak...\n";
                //Pack to AutoMod_P.pak //4
                string Repak_Message = PackageAutoMod();
                if (Repak_Message != "Success")
                {
                    BuildLog += "+ - Failed packaging.\n";
                    BuildLog += "+ - ex: " + Repak_Message + "\n";
                    MessageBox.Show(Repak_Message, "Wild Life Mod Manager");
                    ResetFromBuilding("Failure");
                    return;
                }
                BuildLog += "+ + " + Repak_Message + ".\n";
                //Copy AutoMod_P.pak to Game //5
                BuildLog += "+ Moving AutoMod_P.pak to Game...\n";
                try
                {
                    File.Move(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P.pak", LoadedWLPath + @"\WildLifeC\Content\Paks\AutoMod_P.pak", true);
                }
                catch (Exception ex)
                {
                    FileCopyMessage = ex.Message;
                    BuildLog += "- Failed moving AutoMod_P.pak to Game Directory\n";
                    BuildLog += "- ex: " + FileCopyMessage + "\n";
                    MessageBox.Show("Failed moving AutoMod_P.pak to Game Directory\nIs the file in use?", "Wild Life Mod Manager");
                    ResetFromBuilding("Failure");
                    return;
                }
                BuildLog += "+ AutoMod Process Success.\n";
            }
            else
            {
                BuildLog += "Skipping AutoMod Process.\n";
            }

            //Verify integrity of .paks
            if (BS_VerifyFI_CB.Checked)
            {
                ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    ProgressInfo_Label.Text = "Verifying file integrity...";
                });
                BuildLog += "Verifying file integrity...\n";
                foreach (string pak in Directory.EnumerateFiles(LoadedWLPath + @"\WildLifeC\Content\Paks", "*.pak"))
                {
                    if (HashDict.ContainsKey(Path.GetFileName(pak)))
                    {
                        string CalculatedHash = CalculateMD5(pak);
                        string OriginalHash = HashDict[Path.GetFileName(pak)];
                        if (CalculatedHash == OriginalHash)
                        {
                            BuildLog += "+ " + Path.GetFileName(pak) + " valid.\n";
                            BuildLog += "+ + " + CalculatedHash + " = " + OriginalHash + "\n";
                        }
                        else
                        {
                            BuildLog += "- " + Path.GetFileName(pak) + " invalid.\n";
                            BuildLog += "- - " + CalculatedHash + " != " + OriginalHash + "\n";
                            MessageBox.Show(Path.GetFileName(pak) + " failed file verification.\nTry re-building mods or updating the affected mod.", "Wild Life Mod Manager");
                        }
                    }
                    else
                    {
                        BuildLog += "- " + Path.GetFileName(pak) + " skipped verification.\n";
                    }
                }
                BuildLog += "Verification completed.\n";
            }

            BuildLog += "Mods successfully deployed.\n";

            ChangesMade = 0;
            LastSuccessfullBuild = DateTime.Now.ToString();

            ChangesPanel_LastBuildLabel.Invoke((System.Windows.Forms.MethodInvoker)delegate
            {
                ChangesPanel_LastBuildLabel.Text = "Last Build: " + LastSuccessfullBuild;
                ChangesLB.Items.Clear();
            });

            ResetFromBuilding("Success");
        }

        private void ResetFromBuilding(string Status)
        {
            InMem_ClothesJSON = string.Empty;
            InMem_OutfitsJSON = string.Empty;
            InMem_CustomizationJSON = string.Empty;
            InMem_GFurJSON = string.Empty;
            InMem_PropsJSON = string.Empty;
            InMem_TattoosJSON = string.Empty;

            this.Invoke((System.Windows.Forms.MethodInvoker)delegate
            {
                ProgressPanel.Hide();
                ProgressTitle_Label.Text = "Building Mods...";
                ProgressInfo_Label.Text = "Initializing...";
                BuildModProgress_PB.Value = 0;
                BuildModProgress_PB.Maximum = 100;
                ChangesMade_Label.Text = "Build Finished: " + Status;
                ChangesMade = 0;
                ChangesLB.Items.Clear();
                BuildMods_Button.Enabled = true;

                File.WriteAllText(Application.StartupPath + @"System\LatestBuildLog.txt", BuildLog);
                BuildLog = string.Empty;
            });
        }

        private string GenerateJSON()
        {
            //This needs a rewrite
            int OutfitNR = 0;
            int CustomNR = 0;
            string ClothesOutfit = string.Empty;
            string GameCharacterOutfits = string.Empty;
            string GameCharacterCustom = string.Empty;
            string SandboxProps = string.Empty;
            string Tattoos = string.Empty;

            string NPCData_Sandbox = string.Empty;
            string NPCStaticData = string.Empty;

            

            try
            {
                BS_BaseClothesOutfitFile.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    ClothesOutfit = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseClothesOutfitFile.Text);
                    BuildLog += "+ + Loading ClothesOutfit JSON: " + Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseClothesOutfitFile.Text + "\n";
                });
            }
            catch (Exception)
            {
                return "Base DT_ClothesOutfit was not found.";
            }

            try
            {
                BS_BaseGameCharacterOutfitFile.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    GameCharacterOutfits = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseGameCharacterOutfitFile.Text);
                    BuildLog += "+ + Loading GameCharacterOutfits JSON: " + Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseGameCharacterOutfitFile.Text + "\n";
                });
            }
            catch (Exception)
            {
                return "Base DT_GameCharacterOutfits was not found.";
            }

            try
            {
                BS_BaseGameCharacterCustomizationFile.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    GameCharacterCustom = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseGameCharacterCustomizationFile.Text);
                    BuildLog += "+ + Loading GameCharacterCustomization JSON: " + Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseGameCharacterCustomizationFile.Text + "\n";
                });
            }
            catch (Exception)
            {
                return "Base DT_GameCharacterCustomization was not found.";
            }

            try
            {
                BS_BaseGameSandboxPropsFile.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseGameSandboxPropsFile.Text))
                    {
                        SandboxProps = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseGameSandboxPropsFile.Text);
                        BuildLog += "+ + Loading SandboxProps JSON: " + Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseGameSandboxPropsFile.Text + "\n";
                    }
                    else
                    {
                        BuildLog += "+ - DT_SandboxProps not found. Skipping prop mods.\n";
                        SandboxProps = "";
                        //Skipping Props
                        if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_SandboxProps_Generated.json"))
                        {
                            File.Delete(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_SandboxProps_Generated.json");
                        }
                    }
                });
                
            }
            catch (Exception ex)
            {
                BuildLog += "+ - ERROR: DT_SandboxProps not found. Skipping prop mods. Exception: " + ex.Message + "\n";
                SandboxProps = "";
                //Skipping Props
                if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_SandboxProps_Generated.json"))
                {
                    File.Delete(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_SandboxProps_Generated.json");
                }
            }

            try
            {
                BS_BaseGameTattooFile.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseGameTattooFile.Text))
                    {
                        Tattoos = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseGameTattooFile.Text);
                        BuildLog += "+ + Loading Tattoo JSON: " + Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseGameTattooFile.Text + "\n";
                    }
                    else
                    {
                        BuildLog += "+ - DT_Tattoo not found. Skipping tattoo mods.\n";
                        Tattoos = "";
                        //Skipping Tattoos
                        if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_Tattoo_Generated.json"))
                        {
                            File.Delete(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_Tattoo_Generated.json");
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                BuildLog += "+ - ERROR: DT_Tattoo not found. Skipping tattoo mods. Exception: " + ex.Message + "\n";
                Tattoos = "";
                //Skipping Tattoos
                if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_Tattoo_Generated.json"))
                {
                    File.Delete(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_Tattoo_Generated.json");
                }
            }

            try
            {
                bool NotFound = false;
                if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + "DT_NPCData_Sandbox_Default.json"))
                {
                    NPCData_Sandbox = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + "DT_NPCData_Sandbox_Default.json");
                    BuildLog += "+ + Loading NPCData_Sandbox JSON: " + Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + "DT_NPCData_Sandbox_Default.json" + "\n";
                    if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + "DT_NPCStaticData_Default.json"))
                    {
                        NPCStaticData = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + "DT_NPCStaticData_Default.json");
                        BuildLog += "+ + Loading NPCStaticData JSON: " + Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + "DT_NPCStaticData_Default.json" + "\n";
                    }
                    else
                    {
                        NotFound = true;
                    }
                }
                else
                {
                    NotFound = true;
                }
                if (NotFound == true)
                {
                    BuildLog += "+ - DT_NPCData_Sandbox_Default or DT_NPCStaticData_Default not found. Skipping character mods.\n";
                    if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCData_Sandbox_Generated.json"))
                    {
                        File.Delete(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCData_Sandbox_Generated.json");
                    }
                    if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCStaticData_Generated.json"))
                    {
                        File.Delete(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCStaticData_Generated.json");
                    }
                    NPCData_Sandbox = "";
                    NPCStaticData = "";
                }
            }
            catch (Exception ex)
            {
                BuildLog += "+ - ERROR: DT_NPCData_Sandbox_Default or DT_NPCStaticData_Default not found. Skipping character mods. Exception: " + ex.Message + "\n";
                if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCData_Sandbox_Generated.json"))
                {
                    File.Delete(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCData_Sandbox_Generated.json");
                }
                if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCStaticData_Generated.json"))
                {
                    File.Delete(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCStaticData_Generated.json");
                }
                NPCData_Sandbox = "";
                NPCStaticData = "";
            }

            List<string> Entries = new List<string>();
            List<string> NameMap = new List<string>();
            List<string> OutfitsNameMap = new List<string>();
            List<string> CustomNameMap = new List<string>();
            List<string> SandboxPropsNameMap = new List<string>();
            List<string> TattoosNameMap = new List<string>();
            List<string> NPCData_SandboxNameMap = new List<string>();
            List<string> NPCStaticDataNameMap = new List<string>();
            List<string> Outfits = new List<string>();
            List<string> Hair = new List<string>();
            List<string> Beard = new List<string>();
            List<string> Skin = new List<string>();
            List<string> PubicHair = new List<string>();
            List<string> Eyes = new List<string>();
            List<string> EyeLiner = new List<string>();
            List<string> EyeShadow = new List<string>();
            List<string> Lipstick = new List<string>();
            List<string> Tanlines = new List<string>();
            List<string> Props = new List<string>();
            List<string> TattoosList = new List<string>();
            List<string> NPCData_Sandbox_List = new List<string>();
            List<string> NPCStaticData_List = new List<string>();
            bool CustomEdited = false;
            bool FurEdited = false;
            bool UseNewHairJSON = true;

            var CharacterFile = File.ReadAllLines(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\Characters.txt");
            List<string> Characters = new List<string>(CharacterFile);
            CharacterFile = File.ReadAllLines(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\CustomizerCharacters.txt");
            List<string> CustomizerCharacters = new List<string>(CharacterFile);

            StringBuilder stringBuilder = new StringBuilder();
            var FurFile = File.ReadAllLines(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GFur_Default.json");
            var FurList = new List<string>(FurFile);


            string ClothesOutfitNameMap_Path = string.Empty;
            BS_BaseClothesOutfitFile.Invoke((System.Windows.Forms.MethodInvoker)delegate
            {
                ClothesOutfitNameMap_Path = Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseClothesOutfitFile.Text.Replace(".json", "_NameMap.txt");
            });
            if (File.Exists(ClothesOutfitNameMap_Path) == false)
            {
                ClothesOutfitNameMap_Path = Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_ClothesOutfit_Default_NameMap.txt";
            }
            BuildLog += "+ + Loading ClothesOutfit NameMap: " + ClothesOutfitNameMap_Path + "\n";

            string OutfitFileNameMap_Path = string.Empty;
            BS_BaseGameCharacterOutfitFile.Invoke((System.Windows.Forms.MethodInvoker)delegate
            {
                OutfitFileNameMap_Path = Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseGameCharacterOutfitFile.Text.Replace(".json", "_NameMap.txt");
            });
            if (File.Exists(OutfitFileNameMap_Path) == false)
            {
                OutfitFileNameMap_Path = Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GameCharacterOutfits_Default_NameMap.txt";
            }
            BuildLog += "+ + Loading GameCharacterOutfits NameMap: " + OutfitFileNameMap_Path + "\n";

            string GameCharacterCustNameMap_Path = string.Empty;
            BS_BaseGameCharacterCustomizationFile.Invoke((System.Windows.Forms.MethodInvoker)delegate
            {
                GameCharacterCustNameMap_Path = Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseGameCharacterCustomizationFile.Text.Replace(".json", "_NameMap.txt");
            });
            if (File.Exists(GameCharacterCustNameMap_Path) == false)
            {
                GameCharacterCustNameMap_Path = Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GameCharacterCustomization_Default_NameMap.txt";
            }
            BuildLog += "+ + Loading GameCharacterCustomization NameMap: " + GameCharacterCustNameMap_Path + "\n";

            string[] NameMap_ClothesOutfit_Defaults = File.ReadAllLines(ClothesOutfitNameMap_Path);
            string[] NameMap_Defaults = File.ReadAllLines(OutfitFileNameMap_Path);
            string[] CustomNameMap_Defaults = File.ReadAllLines(GameCharacterCustNameMap_Path);
            string[] SandboxPropsNameMap_Defaults = null;
            if (SandboxProps != "")
            {
                string SandboxPropsNameMap_Path = string.Empty;
                BS_BaseGameSandboxPropsFile.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    SandboxPropsNameMap_Path = Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseGameSandboxPropsFile.Text.Replace(".json", "_NameMap.txt");
                });
                if (File.Exists(SandboxPropsNameMap_Path) == false)
                {
                    SandboxPropsNameMap_Path = Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_SandboxProps_Default_NameMap.txt";
                }
                BuildLog += "+ + Loading Sandbox Props NameMap: " + SandboxPropsNameMap_Path + "\n";

                SandboxPropsNameMap_Defaults = File.ReadAllLines(SandboxPropsNameMap_Path);
            }
            string[] TattooNameMap_Defaults = null;
            if (Tattoos != "")
            {
                string TattooNameMap_Path = string.Empty;
                BS_BaseGameTattooFile.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    TattooNameMap_Path = Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseGameTattooFile.Text.Replace(".json", "_NameMap.txt");
                });
                if (File.Exists(TattooNameMap_Path) == false)
                {
                    TattooNameMap_Path = Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_Tattoo_Default_NameMap.txt";
                }
                BuildLog += "+ + Loading Tattoo NameMap: " + TattooNameMap_Path + "\n";

                TattooNameMap_Defaults = File.ReadAllLines(TattooNameMap_Path);
            }

            string[] NPCData_SandboxNameMap_Defaults = null;
            if (NPCData_Sandbox != "")
            {
                NPCData_SandboxNameMap_Defaults = File.ReadAllLines(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCData_Sandbox_Default_NameMap.txt");
                BuildLog += "+ + Loading NPCData_Sandbox NameMap: " + Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCData_Sandbox_Default_NameMap.txt" + "\n";
            }
            string[] NPCStaticDataNameMap_Defaults = null;
            if (NPCStaticData != "")
            {
                NPCStaticDataNameMap_Defaults = File.ReadAllLines(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCStaticData_Default_NameMap.txt");
                BuildLog += "+ + Loading NPCStaticData NameMap: " + Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCStaticData_Default_NameMap.txt" + "\n";
            }

            string Original_Entry = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_ClothesOutfit_Entry_Default.json");
            string Original_FurmaskEntry = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_ClothesOutfit_Entry_FurMask.json");
            string Original_OutfitEntry = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GameCharacterOutfits_Entry_Default.json");
            string Original_CustomEntry = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GameCharacterCustomization_Entry_Default.json");
            string Original_SandboxPropsEntry = "";
            if (SandboxProps != "")
            {
                Original_SandboxPropsEntry = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_SandboxProps_Entry_Default.json");
            }
            string Original_TattooEntry = "";
            if (Tattoos != "")
            {
                Original_TattooEntry = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_Tattoo_Entry_Default.json");
            }
            string Original_CustomHairEntry = "";
            if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GameCharacterCustomization_HairEntry_Default.json"))
            {
                Original_CustomHairEntry = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GameCharacterCustomization_HairEntry_Default.json");
                UseNewHairJSON = true;
            }
            else
            {
                Original_CustomHairEntry = Original_CustomEntry;
                UseNewHairJSON = false;
            }

            string Original_NPCData_SandboxEntry = "";
            if (NPCData_Sandbox != "")
            {
                Original_NPCData_SandboxEntry = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCData_Sandbox_Entry_Default.json");
            }
            string Original_NPCStaticDataEntry = "";
            if (NPCStaticData != "")
            {
                Original_NPCStaticDataEntry = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCStaticData_Entry_Default.json");
            }

            Directory.CreateDirectory(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod\Unzipped");
            foreach (string file in Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod", "*.collection"))
            {
                ZipFile.ExtractToDirectory(file, Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod\Unzipped");
            }
            int UnzippedIndex = 0;
            foreach (string file in Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod\Unzipped", "*.txt"))
            {
                string NewFileName = Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod\Temp_" + UnzippedIndex.ToString() + ".txt";
                File.Move(file, NewFileName);
                UnzippedIndex++;
            }

            foreach (string file in Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod", "*.txt"))
            {
                string Entry = Original_Entry;
                string OutfitEntry = Original_OutfitEntry;
                string CustomEntry = Original_CustomEntry;
                string SandboxPropsEntry = Original_SandboxPropsEntry;
                string TattooEntry = Original_TattooEntry;
                string NPCData_SandboxEntry = Original_NPCData_SandboxEntry;
                string NPCStaticDataEntry = Original_NPCStaticDataEntry;
                string[] contents;
                bool UsingFurMask = false;
                contents = File.ReadAllLines(file);
                ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
                {
                    ProgressInfo_Label.Text = "Generating .JSON...";
                });

                //Check for furmask entries
                foreach (string x in contents)
                {
                    if (x.Contains("_FURMASK_PATH]"))
                    {
                        Entry = Original_FurmaskEntry;
                        UsingFurMask = true;
                        break;
                    }
                }

                if (GetCleanString(contents, "Variant") == "Add")
                {
                    OutfitEntry = OutfitEntry.Replace("[OUTFIT_NR]", "Mod_" + OutfitNR.ToString());
                    OutfitsNameMap.Add("Mod_" + OutfitNR.ToString());
                    OutfitEntry = OutfitEntry.Replace("[CLOTHING_ID]", GetCleanString(contents, "[CLOTHING_ID]"));
                    OutfitEntry += "," + "\n";
                    OutfitEntry = OutfitEntry.Insert(0, GetCleanString(contents, "Character") + "¤");

                    bool DupeFound = false;
                    foreach (string itm in NameMap_Defaults)
                    {
                        if (itm == GetCleanString(contents, "[CLOTHING_ID]"))
                        {
                            DupeFound = true;
                            break;
                        }
                    }
                    if (DupeFound == false)
                    {
                        foreach (string itm in OutfitsNameMap)
                        {
                            if (itm == GetCleanString(contents, "[CLOTHING_ID]"))
                            {
                                DupeFound = true;
                                break;
                            }
                        }
                    }
                    if (DupeFound == false)
                    {
                        OutfitsNameMap.Add(GetCleanString(contents, "[CLOTHING_ID]"));
                    }
                    Outfits.Add(OutfitEntry);

                    Entry = Entry.Replace("[CLOTHING_ID]", GetCleanString(contents, "[CLOTHING_ID]"));
                    Entry = Entry.Replace("[CLOTHING_NAME]", GetCleanString(contents, "[CLOTHING_NAME]"));
                    Entry = Entry.Replace("[HEAD_MESH_PATH]", GetCleanString(contents, "[HEAD_MESH_PATH]"));
                    Entry = Entry.Replace("[HEAD_MESH_NAME]", GetCleanString(contents, "[HEAD_MESH_NAME]"));
                    Entry = Entry.Replace("[HEAD_SEX_MESH_PATH]", GetCleanString(contents, "[HEAD_SEX_MESH_PATH]"));
                    Entry = Entry.Replace("[HEAD_SEX_MESH_NAME]", GetCleanString(contents, "[HEAD_SEX_MESH_NAME]"));
                    Entry = Entry.Replace("[HEAD_ICON_PATH]", GetCleanString(contents, "[HEAD_ICON_PATH]"));
                    Entry = Entry.Replace("[HEAD_ICON_NAME]", GetCleanString(contents, "[HEAD_ICON_NAME]"));
                    if (UsingFurMask == true)
                    {
                        Entry = Entry.Replace("[HEAD_FURMASK_PATH]", GetCleanString(contents, "[HEAD_FURMASK_PATH]"));
                        Entry = Entry.Replace("[HEAD_FURMASK_NAME]", GetCleanString(contents, "[HEAD_FURMASK_NAME]"));
                        Entry = Entry.Replace("[HEAD_SEX_FURMASK_PATH]", GetCleanString(contents, "[HEAD_SEX_FURMASK_PATH]"));
                        Entry = Entry.Replace("[HEAD_SEX_FURMASK_NAME]", GetCleanString(contents, "[HEAD_SEX_FURMASK_NAME]"));
                    }

                    Entry = Entry.Replace("[HEAD_PHYSICSAREAS]", GetCleanString(contents, "[HEAD_PHYSICSAREAS]"));
                    Entry = Entry.Replace("[HEAD_MORPHTARGET]", GetCleanString(contents, "[HEAD_MORPHTARGET]", true));
                    Entry = Entry.Replace("[HEAD_MORPHTARGETVALUE]", GetCleanString(contents, "[HEAD_MORPHTARGETVALUE]"));
                    Entry = Entry.Replace("[HEAD_CONSTRAINTPROFILE]", GetCleanString(contents, "[HEAD_CONSTRAINTPROFILE]", true));
                    Entry = Entry.Replace("[HEAD_AROUSALBLEND]", GetCleanString(contents, "[HEAD_AROUSALBLEND]"));
                    Entry = Entry.Replace("[HEAD_FLEXREGIONS]", GetCleanString(contents, "[HEAD_FLEXREGIONS]"));

                    Entry = Entry.Replace("[CHEST_MESH_PATH]", GetCleanString(contents, "[CHEST_MESH_PATH]"));
                    Entry = Entry.Replace("[CHEST_MESH_NAME]", GetCleanString(contents, "[CHEST_MESH_NAME]"));
                    Entry = Entry.Replace("[CHEST_SEX_MESH_PATH]", GetCleanString(contents, "[CHEST_SEX_MESH_PATH]"));
                    Entry = Entry.Replace("[CHEST_SEX_MESH_NAME]", GetCleanString(contents, "[CHEST_SEX_MESH_NAME]"));
                    Entry = Entry.Replace("[CHEST_ICON_PATH]", GetCleanString(contents, "[CHEST_ICON_PATH]"));
                    Entry = Entry.Replace("[CHEST_ICON_NAME]", GetCleanString(contents, "[CHEST_ICON_NAME]"));
                    if (UsingFurMask == true)
                    {
                        Entry = Entry.Replace("[CHEST_FURMASK_PATH]", GetCleanString(contents, "[CHEST_FURMASK_PATH]"));
                        Entry = Entry.Replace("[CHEST_FURMASK_NAME]", GetCleanString(contents, "[CHEST_FURMASK_NAME]"));
                        Entry = Entry.Replace("[CHEST_SEX_FURMASK_PATH]", GetCleanString(contents, "[CHEST_SEX_FURMASK_PATH]"));
                        Entry = Entry.Replace("[CHEST_SEX_FURMASK_NAME]", GetCleanString(contents, "[CHEST_SEX_FURMASK_NAME]"));
                    }

                    Entry = Entry.Replace("[CHEST_PHYSICSAREAS]", GetCleanString(contents, "[CHEST_PHYSICSAREAS]"));
                    Entry = Entry.Replace("[CHEST_MORPHTARGET]", GetCleanString(contents, "[CHEST_MORPHTARGET]", true));
                    Entry = Entry.Replace("[CHEST_MORPHTARGETVALUE]", GetCleanString(contents, "[CHEST_MORPHTARGETVALUE]"));
                    Entry = Entry.Replace("[CHEST_CONSTRAINTPROFILE]", GetCleanString(contents, "[CHEST_CONSTRAINTPROFILE]", true));
                    Entry = Entry.Replace("[CHEST_AROUSALBLEND]", GetCleanString(contents, "[CHEST_AROUSALBLEND]"));
                    Entry = Entry.Replace("[CHEST_FLEXREGIONS]", GetCleanString(contents, "[CHEST_FLEXREGIONS]"));

                    Entry = Entry.Replace("[HANDS_MESH_PATH]", GetCleanString(contents, "[HANDS_MESH_PATH]"));
                    Entry = Entry.Replace("[HANDS_MESH_NAME]", GetCleanString(contents, "[HANDS_MESH_NAME]"));
                    Entry = Entry.Replace("[HANDS_SEX_MESH_PATH]", GetCleanString(contents, "[HANDS_SEX_MESH_PATH]"));
                    Entry = Entry.Replace("[HANDS_SEX_MESH_NAME]", GetCleanString(contents, "[HANDS_SEX_MESH_NAME]"));
                    Entry = Entry.Replace("[HANDS_ICON_PATH]", GetCleanString(contents, "[HANDS_ICON_PATH]"));
                    Entry = Entry.Replace("[HANDS_ICON_NAME]", GetCleanString(contents, "[HANDS_ICON_NAME]"));
                    if (UsingFurMask == true)
                    {
                        Entry = Entry.Replace("[HANDS_FURMASK_PATH]", GetCleanString(contents, "[HANDS_FURMASK_PATH]"));
                        Entry = Entry.Replace("[HANDS_FURMASK_NAME]", GetCleanString(contents, "[HANDS_FURMASK_NAME]"));
                        Entry = Entry.Replace("[HANDS_SEX_FURMASK_PATH]", GetCleanString(contents, "[HANDS_SEX_FURMASK_PATH]"));
                        Entry = Entry.Replace("[HANDS_SEX_FURMASK_NAME]", GetCleanString(contents, "[HANDS_SEX_FURMASK_NAME]"));
                    }

                    Entry = Entry.Replace("[HANDS_PHYSICSAREAS]", GetCleanString(contents, "[HANDS_PHYSICSAREAS]"));
                    Entry = Entry.Replace("[HANDS_MORPHTARGET]", GetCleanString(contents, "[HANDS_MORPHTARGET]", true));
                    Entry = Entry.Replace("[HANDS_MORPHTARGETVALUE]", GetCleanString(contents, "[HANDS_MORPHTARGETVALUE]"));
                    Entry = Entry.Replace("[HANDS_CONSTRAINTPROFILE]", GetCleanString(contents, "[HANDS_CONSTRAINTPROFILE]", true));
                    Entry = Entry.Replace("[HANDS_AROUSALBLEND]", GetCleanString(contents, "[HANDS_AROUSALBLEND]"));
                    Entry = Entry.Replace("[HANDS_FLEXREGIONS]", GetCleanString(contents, "[HANDS_FLEXREGIONS]"));

                    Entry = Entry.Replace("[LEGS_MESH_PATH]", GetCleanString(contents, "[LEGS_MESH_PATH]"));
                    Entry = Entry.Replace("[LEGS_MESH_NAME]", GetCleanString(contents, "[LEGS_MESH_NAME]"));
                    Entry = Entry.Replace("[LEGS_SEX_MESH_PATH]", GetCleanString(contents, "[LEGS_SEX_MESH_PATH]"));
                    Entry = Entry.Replace("[LEGS_SEX_MESH_NAME]", GetCleanString(contents, "[LEGS_SEX_MESH_NAME]"));
                    Entry = Entry.Replace("[LEGS_ICON_PATH]", GetCleanString(contents, "[LEGS_ICON_PATH]"));
                    Entry = Entry.Replace("[LEGS_ICON_NAME]", GetCleanString(contents, "[LEGS_ICON_NAME]"));
                    if (UsingFurMask == true)
                    {
                        Entry = Entry.Replace("[LEGS_FURMASK_PATH]", GetCleanString(contents, "[LEGS_FURMASK_PATH]"));
                        Entry = Entry.Replace("[LEGS_FURMASK_NAME]", GetCleanString(contents, "[LEGS_FURMASK_NAME]"));
                        Entry = Entry.Replace("[LEGS_SEX_FURMASK_PATH]", GetCleanString(contents, "[LEGS_SEX_FURMASK_PATH]"));
                        Entry = Entry.Replace("[LEGS_SEX_FURMASK_NAME]", GetCleanString(contents, "[LEGS_SEX_FURMASK_NAME]"));
                    }

                    Entry = Entry.Replace("[LEGS_PHYSICSAREAS]", GetCleanString(contents, "[LEGS_PHYSICSAREAS]"));
                    Entry = Entry.Replace("[LEGS_MORPHTARGET]", GetCleanString(contents, "[LEGS_MORPHTARGET]", true));
                    Entry = Entry.Replace("[LEGS_MORPHTARGETVALUE]", GetCleanString(contents, "[LEGS_MORPHTARGETVALUE]"));
                    Entry = Entry.Replace("[LEGS_CONSTRAINTPROFILE]", GetCleanString(contents, "[LEGS_CONSTRAINTPROFILE]", true));
                    Entry = Entry.Replace("[LEGS_AROUSALBLEND]", GetCleanString(contents, "[LEGS_AROUSALBLEND]"));
                    Entry = Entry.Replace("[LEGS_FLEXREGIONS]", GetCleanString(contents, "[LEGS_FLEXREGIONS]"));

                    Entry = Entry.Replace("[FEET_MESH_PATH]", GetCleanString(contents, "[FEET_MESH_PATH]"));
                    Entry = Entry.Replace("[FEET_MESH_NAME]", GetCleanString(contents, "[FEET_MESH_NAME]"));
                    Entry = Entry.Replace("[FEET_SEX_MESH_PATH]", GetCleanString(contents, "[FEET_SEX_MESH_PATH]"));
                    Entry = Entry.Replace("[FEET_SEX_MESH_NAME]", GetCleanString(contents, "[FEET_SEX_MESH_NAME]"));
                    Entry = Entry.Replace("[FEET_ICON_PATH]", GetCleanString(contents, "[FEET_ICON_PATH]"));
                    Entry = Entry.Replace("[FEET_ICON_NAME]", GetCleanString(contents, "[FEET_ICON_NAME]"));
                    if (UsingFurMask == true)
                    {
                        Entry = Entry.Replace("[FEET_FURMASK_PATH]", GetCleanString(contents, "[FEET_FURMASK_PATH]"));
                        Entry = Entry.Replace("[FEET_FURMASK_NAME]", GetCleanString(contents, "[FEET_FURMASK_NAME]"));
                        Entry = Entry.Replace("[FEET_SEX_FURMASK_PATH]", GetCleanString(contents, "[FEET_SEX_FURMASK_PATH]"));
                        Entry = Entry.Replace("[FEET_SEX_FURMASK_NAME]", GetCleanString(contents, "[FEET_SEX_FURMASK_NAME]"));
                    }

                    Entry = Entry.Replace("[FEET_PHYSICSAREAS]", GetCleanString(contents, "[FEET_PHYSICSAREAS]"));
                    Entry = Entry.Replace("[FEET_MORPHTARGET]", GetCleanString(contents, "[FEET_MORPHTARGET]", true));
                    Entry = Entry.Replace("[FEET_MORPHTARGETVALUE]", GetCleanString(contents, "[FEET_MORPHTARGETVALUE]"));
                    Entry = Entry.Replace("[FEET_CONSTRAINTPROFILE]", GetCleanString(contents, "[FEET_CONSTRAINTPROFILE]", true));
                    Entry = Entry.Replace("[FEET_AROUSALBLEND]", GetCleanString(contents, "[FEET_AROUSALBLEND]"));
                    Entry = Entry.Replace("[FEET_FLEXREGIONS]", GetCleanString(contents, "[FEET_FLEXREGIONS]"));
                    Entry += "," + "\n";

                    Entries.Add(Entry);

                    string NM = GetCleanString(contents, "NameMap");

                    if (NM == "")
                    {
                        Debug.WriteLine("No namemap provided. Generating from clothing data.");
                        NM = GetCleanString(contents, "[CLOTHING_ID]") + "," + GetCleanString(contents, "[CLOTHING_NAME]") + "," +
                            GetCleanString(contents, "[HEAD_MESH_PATH]") + "," + GetCleanString(contents, "[HEAD_MESH_NAME]") + "," +
                            GetCleanString(contents, "[HEAD_SEX_MESH_PATH]") + "," + GetCleanString(contents, "[HEAD_SEX_MESH_NAME]") + "," +
                            GetCleanString(contents, "[HEAD_ICON_PATH]") + "," + GetCleanString(contents, "[HEAD_ICON_NAME]") + "," +
                            GetCleanString(contents, "[HEAD_FURMASK_PATH]") + "," + GetCleanString(contents, "[HEAD_FURMASK_NAME]") + "," +
                            GetCleanString(contents, "[HEAD_SEX_FURMASK_PATH]") + "," + GetCleanString(contents, "[HEAD_SEX_FURMASK_NAME]") + "," +
                            GetCleanString(contents, "[CHEST_MESH_PATH]") + "," + GetCleanString(contents, "[CHEST_MESH_NAME]") + "," +
                            GetCleanString(contents, "[CHEST_SEX_MESH_PATH]") + "," + GetCleanString(contents, "[CHEST_SEX_MESH_NAME]") + "," +
                            GetCleanString(contents, "[CHEST_ICON_PATH]") + "," + GetCleanString(contents, "[CHEST_ICON_NAME]") + "," +
                            GetCleanString(contents, "[CHEST_FURMASK_PATH]") + "," + GetCleanString(contents, "[CHEST_FURMASK_NAME]") + "," +
                            GetCleanString(contents, "[CHEST_SEX_FURMASK_PATH]") + "," + GetCleanString(contents, "[CHEST_SEX_FURMASK_NAME]") + "," +
                            GetCleanString(contents, "[HANDS_MESH_PATH]") + "," + GetCleanString(contents, "[HANDS_MESH_NAME]") + "," +
                            GetCleanString(contents, "[HANDS_SEX_MESH_PATH]") + "," + GetCleanString(contents, "[HANDS_SEX_MESH_NAME]") + "," +
                            GetCleanString(contents, "[HANDS_ICON_PATH]") + "," + GetCleanString(contents, "[HANDS_ICON_NAME]") + "," +
                            GetCleanString(contents, "[HANDS_FURMASK_PATH]") + "," + GetCleanString(contents, "[HANDS_FURMASK_NAME]") + "," +
                            GetCleanString(contents, "[HANDS_SEX_FURMASK_PATH]") + "," + GetCleanString(contents, "[HANDS_SEX_FURMASK_NAME]") + "," +
                            GetCleanString(contents, "[LEGS_MESH_PATH]") + "," + GetCleanString(contents, "[LEGS_MESH_NAME]") + "," +
                            GetCleanString(contents, "[LEGS_SEX_MESH_PATH]") + "," + GetCleanString(contents, "[LEGS_SEX_MESH_NAME]") + "," +
                            GetCleanString(contents, "[LEGS_ICON_PATH]") + "," + GetCleanString(contents, "[LEGS_ICON_NAME]") + "," +
                            GetCleanString(contents, "[LEGS_FURMASK_PATH]") + "," + GetCleanString(contents, "[LEGS_FURMASK_NAME]") + "," +
                            GetCleanString(contents, "[LEGS_SEX_FURMASK_PATH]") + "," + GetCleanString(contents, "[LEGS_SEX_FURMASK_NAME]") + "," +
                            GetCleanString(contents, "[FEET_MESH_PATH]") + "," + GetCleanString(contents, "[FEET_MESH_NAME]") + "," +
                            GetCleanString(contents, "[FEET_SEX_MESH_PATH]") + "," + GetCleanString(contents, "[FEET_SEX_MESH_NAME]") + "," +
                            GetCleanString(contents, "[FEET_ICON_PATH]") + "," + GetCleanString(contents, "[FEET_ICON_NAME]") + "," +
                            GetCleanString(contents, "[FEET_FURMASK_PATH]") + "," + GetCleanString(contents, "[FEET_FURMASK_NAME]") + "," +
                            GetCleanString(contents, "[FEET_SEX_FURMASK_PATH]") + "," + GetCleanString(contents, "[FEET_SEX_FURMASK_NAME]");
                    }

                    string[] TempArray = NM.Split(',');
                    foreach (string temp in TempArray)
                    {
                        bool isDupe = false;
                        foreach (string itm in NameMap)
                        {
                            if (itm == temp)
                            {
                                isDupe = true;
                                break;
                            }
                        }
                        if (isDupe == false)
                        {
                            foreach (string itm in NameMap_ClothesOutfit_Defaults)
                            {
                                if (itm == temp)
                                {
                                    isDupe = true;
                                    break;
                                }
                            }
                        }
                        if (isDupe == false)
                        {
                            NameMap.Add(temp);
                        }
                    }

                    OutfitNR += 1;
                }
                else if (GetCleanString(contents, "Variant") == "Port")
                {
                    OutfitEntry = OutfitEntry.Replace("[OUTFIT_NR]", "Mod_" + OutfitNR.ToString());
                    OutfitsNameMap.Add("Mod_" + OutfitNR.ToString());
                    OutfitEntry = OutfitEntry.Replace("[CLOTHING_ID]", GetCleanString(contents, "[CLOTHING_ID]"));
                    OutfitEntry += "," + "\n";
                    OutfitEntry = OutfitEntry.Insert(0, GetCleanString(contents, "Character") + "¤");
                    Outfits.Add(OutfitEntry);

                    OutfitNR += 1;
                    //Outfit Port processed
                }
                else if (GetCleanString(contents, "Variant") == "Character Customization")
                {
                    CustomEdited = true;
                    foreach (string S in contents)
                    {
                        CustomEntry = Original_CustomEntry;
                        CustomEntry = CustomEntry.Replace("[CUSTOM_NR]", "Mod_" + CustomNR.ToString());
                        string[] TempArray = S.Split(':');

                        if (TempArray[0] == "Hair")
                        {
                            if (UseNewHairJSON == true)
                            {
                                CustomEntry = Original_CustomHairEntry;
                                CustomEntry = CustomEntry.Replace("[CUSTOM_NR]", "Mod_" + CustomNR.ToString());
                            }
                            string[] PathNameArray = TempArray[1].Split(',');
                            CustomEntry = CustomEntry.Replace("[PACKAGE_PATH]", PathNameArray[0].Trim());
                            CustomEntry = CustomEntry.Replace("[PACKAGE_NAME]", PathNameArray[1].Trim());
                            if (UseNewHairJSON == true)
                            {
                                if (PathNameArray.Count() > 2)
                                {
                                    if (PathNameArray[2].Trim() == "None")
                                    {
                                        CustomEntry = CustomEntry.Replace("[PHYSICS_ZERO]", "true");
                                    }
                                    else
                                    {
                                        CustomEntry = CustomEntry.Replace("[PHYSICS_ZERO]", "false");
                                    }
                                    CustomEntry = CustomEntry.Replace("[PHYSICS_PACKAGE_PATH]", PathNameArray[2].Trim());
                                    CustomEntry = CustomEntry.Replace("[PHYSICS_PACKAGE_NAME]", PathNameArray[3].Trim());
                                }
                                else
                                {
                                    CustomEntry = CustomEntry.Replace("[PHYSICS_ZERO]", "true");
                                    CustomEntry = CustomEntry.Replace("[PHYSICS_PACKAGE_PATH]", "None");
                                    CustomEntry = CustomEntry.Replace("[PHYSICS_PACKAGE_NAME]", "None");
                                }
                            }
                            CustomEntry = CustomEntry.Insert(0, GetCleanString(contents, "Character") + "¤");
                            Hair.Add(CustomEntry);
                            CustomNameMap.Add("Mod_" + CustomNR.ToString());
                            CustomNR += 1;
                        }
                        else if (TempArray[0] == "Beard")
                        {
                            string[] PathNameArray = TempArray[1].Split(',');
                            CustomEntry = CustomEntry.Replace("[PACKAGE_PATH]", PathNameArray[0].Trim());
                            CustomEntry = CustomEntry.Replace("[PACKAGE_NAME]", PathNameArray[1].Trim());
                            CustomEntry = CustomEntry.Insert(0, GetCleanString(contents, "Character") + "¤");
                            Beard.Add(CustomEntry);
                            CustomNameMap.Add("Mod_" + CustomNR.ToString());
                            CustomNR += 1;
                        }
                        else if (TempArray[0] == "Skin")
                        {
                            string[] PathNameArray = TempArray[1].Split(',');
                            CustomEntry = CustomEntry.Replace("[PACKAGE_PATH]", PathNameArray[0].Trim());
                            CustomEntry = CustomEntry.Replace("[PACKAGE_NAME]", PathNameArray[1].Trim());
                            CustomEntry = CustomEntry.Insert(0, GetCleanString(contents, "Character") + "¤");
                            Skin.Add(CustomEntry);
                            CustomNameMap.Add("Mod_" + CustomNR.ToString());
                            CustomNR += 1;
                        }
                        else if (TempArray[0] == "PubicHair")
                        {
                            string[] PathNameArray = TempArray[1].Split(',');
                            CustomEntry = CustomEntry.Replace("[PACKAGE_PATH]", PathNameArray[0].Trim());
                            CustomEntry = CustomEntry.Replace("[PACKAGE_NAME]", PathNameArray[1].Trim());
                            CustomEntry = CustomEntry.Insert(0, GetCleanString(contents, "Character") + "¤");
                            PubicHair.Add(CustomEntry);
                            CustomNameMap.Add("Mod_" + CustomNR.ToString());
                            CustomNR += 1;
                        }
                        else if (TempArray[0] == "Eyes")
                        {
                            string[] PathNameArray = TempArray[1].Split(',');
                            CustomEntry = CustomEntry.Replace("[PACKAGE_PATH]", PathNameArray[0].Trim());
                            CustomEntry = CustomEntry.Replace("[PACKAGE_NAME]", PathNameArray[1].Trim());
                            CustomEntry = CustomEntry.Insert(0, GetCleanString(contents, "Character") + "¤");
                            Eyes.Add(CustomEntry);
                            CustomNameMap.Add("Mod_" + CustomNR.ToString());
                            CustomNR += 1;
                        }
                        else if (TempArray[0] == "EyeLiner")
                        {
                            string[] PathNameArray = TempArray[1].Split(',');
                            CustomEntry = CustomEntry.Replace("[PACKAGE_PATH]", PathNameArray[0].Trim());
                            CustomEntry = CustomEntry.Replace("[PACKAGE_NAME]", PathNameArray[1].Trim());
                            CustomEntry = CustomEntry.Insert(0, GetCleanString(contents, "Character") + "¤");
                            EyeLiner.Add(CustomEntry);
                            CustomNameMap.Add("Mod_" + CustomNR.ToString());
                            CustomNR += 1;
                        }
                        else if (TempArray[0] == "EyeShadow")
                        {
                            string[] PathNameArray = TempArray[1].Split(',');
                            CustomEntry = CustomEntry.Replace("[PACKAGE_PATH]", PathNameArray[0].Trim());
                            CustomEntry = CustomEntry.Replace("[PACKAGE_NAME]", PathNameArray[1].Trim());
                            CustomEntry = CustomEntry.Insert(0, GetCleanString(contents, "Character") + "¤");
                            EyeShadow.Add(CustomEntry);
                            CustomNameMap.Add("Mod_" + CustomNR.ToString());
                            CustomNR += 1;
                        }
                        else if (TempArray[0] == "Lipstick")
                        {
                            string[] PathNameArray = TempArray[1].Split(',');
                            CustomEntry = CustomEntry.Replace("[PACKAGE_PATH]", PathNameArray[0].Trim());
                            CustomEntry = CustomEntry.Replace("[PACKAGE_NAME]", PathNameArray[1].Trim());
                            CustomEntry = CustomEntry.Insert(0, GetCleanString(contents, "Character") + "¤");
                            Lipstick.Add(CustomEntry);
                            CustomNameMap.Add("Mod_" + CustomNR.ToString());
                            CustomNR += 1;
                        }
                        else if (TempArray[0] == "Tanlines")
                        {
                            string[] PathNameArray = TempArray[1].Split(',');
                            CustomEntry = CustomEntry.Replace("[PACKAGE_PATH]", PathNameArray[0].Trim());
                            CustomEntry = CustomEntry.Replace("[PACKAGE_NAME]", PathNameArray[1].Trim());
                            CustomEntry = CustomEntry.Insert(0, GetCleanString(contents, "Character") + "¤");
                            Tanlines.Add(CustomEntry);
                            CustomNameMap.Add("Mod_" + CustomNR.ToString());
                            CustomNR += 1;
                        }

                        string NM = GetCleanString(contents, "NameMap");
                        string[] TempArray2 = NM.Split(',');
                        foreach (string temp in TempArray2)
                        {
                            bool isDupe = false;
                            foreach (string itm in CustomNameMap)
                            {
                                if (itm == temp)
                                {
                                    isDupe = true;
                                    break;
                                }
                            }
                            if (isDupe == false)
                            {
                                foreach (string itm in CustomNameMap_Defaults)
                                {
                                    if (itm == temp)
                                    {
                                        isDupe = true;
                                        break;
                                    }
                                }
                            }
                            if (isDupe == false)
                            {
                                CustomNameMap.Add(temp);
                            }
                        }
                    }
                    //Customizer processed
                }
                else if (GetCleanString(contents, "Variant") == "Fur Customization")
                {
                    string State = "FindCharacter";
                    for (var i = 0; i < FurList.Count; i++)
                    {
                        string line = FurList[i];

                        if (State == "FindCharacter")
                        {
                            if (line.Contains("\"Name\": \"" + GetCleanString(contents, "Character") + "\","))
                            {
                                State = "FindShowHairMesh";
                            }
                        }
                        else if (State == "FindShowHairMesh")
                        {
                            if (line.Contains("\"Name\": \"bShowHairMesh\","))
                            {
                                State = "FoundShowHairMesh";
                            }
                        }
                        else if (State == "FoundShowHairMesh")
                        {
                            if (line.Contains("\"Value\":"))
                            {
                                FurList[i] = "\"Value\": " + GetCleanString(contents, "bShowHairMesh");
                                State = "FindShowBeardMesh";
                            }
                        }
                        else if (State == "FindShowBeardMesh")
                        {
                            if (line.Contains("\"Name\": \"bShowBeardMesh\","))
                            {
                                State = "FoundShowBeardMesh";
                            }
                        }
                        else if (State == "FoundShowBeardMesh")
                        {
                            if (line.Contains("\"Value\":"))
                            {
                                FurList[i] = "\"Value\": " + GetCleanString(contents, "bShowBeardMesh");
                                State = "FindLayerCount";
                            }
                        }
                        else if (State == "FindLayerCount")
                        {
                            if (line.Contains("\"Name\": \"LayerCount\","))
                            {
                                State = "FoundLayerCount";
                            }
                        }
                        else if (State == "FoundLayerCount")
                        {
                            if (line.Contains("\"Value\":"))
                            {
                                FurList[i] = "\"Value\": " + GetCleanString(contents, "LayerCount");
                                State = "FindLODS";
                            }
                        }
                        else if (State == "FindLODS")
                        {
                            if (line.Contains("\"Name\": \"Lods\","))
                            {
                                State = "FindLODLayerCount";
                            }
                        }
                        else if (State == "FindLODLayerCount")
                        {
                            if (line.Contains("\"Name\": \"LayerCount\","))
                            {
                                State = "FoundLODLayerCount";
                            }
                        }
                        else if (State == "FoundLODLayerCount")
                        {
                            if (line.Contains("\"Value\":"))
                            {
                                FurList[i] = "\"Value\": " + GetCleanString(contents, "LOD_LayerCount");
                                State = "FindLODPhysics";
                            }
                        }
                        else if (State == "FindLODPhysics")
                        {
                            if (line.Contains("\"Name\": \"physicsEnabled\","))
                            {
                                State = "FoundLODPhysics";
                            }
                        }
                        else if (State == "FoundLODPhysics")
                        {
                            if (line.Contains("\"Value\":"))
                            {
                                FurList[i] = "\"Value\": " + GetCleanString(contents, "LOD_physicsEnabled");
                                State = "FindFurLength";
                            }
                        }
                        else if (State == "FindFurLength")
                        {
                            if (line.Contains("\"Name\": \"FurLength\","))
                            {
                                FurList[i - 1] = "\"Value\": " + GetCleanString(contents, "FurLength") + ",";
                                State = "FindMinFurLength";
                            }
                        }
                        else if (State == "FindMinFurLength")
                        {
                            if (line.Contains("\"Name\": \"MinFurLength\","))
                            {
                                FurList[i - 1] = "\"Value\": " + GetCleanString(contents, "MinFurLength") + ",";
                                State = "FindPhysics";
                            }
                        }
                        else if (State == "FindPhysics")
                        {
                            if (line.Contains("\"Name\": \"bPhysicsEnabled\","))
                            {
                                State = "FoundPhysics";
                            }
                        }
                        else if (State == "FoundPhysics")
                        {
                            if (line.Contains("\"Value\":"))
                            {
                                FurList[i] = "\"Value\": " + GetCleanString(contents, "bPhysicsEnabled");
                                State = "FindForceDistribution";
                            }
                        }
                        else if (State == "FindForceDistribution")
                        {
                            if (line.Contains("\"Name\": \"ForceDistribution\","))
                            {
                                FurList[i - 1] = "\"Value\": " + GetCleanString(contents, "ForceDistribution") + ",";
                                State = "FindStiffness";
                            }
                        }
                        else if (State == "FindStiffness")
                        {
                            if (line.Contains("\"Name\": \"Stiffness\","))
                            {
                                FurList[i - 1] = "\"Value\": " + GetCleanString(contents, "Stiffness") + ",";
                                State = "FindDamping";
                            }
                        }
                        else if (State == "FindDamping")
                        {
                            if (line.Contains("\"Name\": \"Damping\","))
                            {
                                FurList[i - 1] = "\"Value\": " + GetCleanString(contents, "Damping") + ",";
                                State = "FindConstantForce";
                            }
                        }
                        else if (State == "FindConstantForce")
                        {
                            if (line.Contains("\"Name\": \"ConstantForce\","))
                            {
                                State = "FoundConstantForce";
                            }
                        }
                        else if (State == "FoundConstantForce")
                        {
                            if (line.Contains("\"X\":"))
                            {
                                FurList[i] = "\"X\": " + GetCleanString(contents, "ConstForce_X") + ",";
                            }
                            else if (line.Contains("\"Y\":"))
                            {
                                FurList[i] = "\"Y\": " + GetCleanString(contents, "ConstForce_Y") + ",";
                            }
                            else if (line.Contains("\"Z\":"))
                            {
                                FurList[i] = "\"Z\": " + GetCleanString(contents, "ConstForce_Z");
                                State = "FindMaxForce";
                            }
                        }
                        else if (State == "FindMaxForce")
                        {
                            if (line.Contains("\"Name\": \"MaxForce\","))
                            {
                                FurList[i - 1] = "\"Value\": " + GetCleanString(contents, "MaxForce") + ",";
                                State = "FindMaxForceTorqueFactor";
                            }
                        }
                        else if (State == "FindMaxForceTorqueFactor")
                        {
                            if (line.Contains("\"Name\": \"MaxForceTorqueFactor\","))
                            {
                                FurList[i - 1] = "\"Value\": " + GetCleanString(contents, "MaxForceTorqueFactor") + ",";
                                State = "FindReferenceHairBias";
                            }
                        }
                        else if (State == "FindReferenceHairBias")
                        {
                            if (line.Contains("\"Name\": \"ReferenceHairBias\","))
                            {
                                FurList[i - 1] = "\"Value\": " + GetCleanString(contents, "ReferenceHairBias") + ",";
                                State = "FindHairLengthForceUniformity";
                            }
                        }
                        else if (State == "FindHairLengthForceUniformity")
                        {
                            if (line.Contains("\"Name\": \"HairLengthForceUniformity\","))
                            {
                                FurList[i - 1] = "\"Value\": " + GetCleanString(contents, "HairLengthForceUniformity") + ",";
                                State = "Done";
                            }
                        }

                        if (State == "Done")
                        {
                            FurEdited = true;
                            //Fur processed
                            break;
                        }
                    }
                }
                else if (GetCleanString(contents, "Variant") == "Props" && SandboxProps != "")
                {
                    foreach (string S in contents)
                    {
                        string CleanString = GetSlice(S, ":", 1).Trim();
                        if (GetSlice(S, ":", 0).Trim() == "Prop")
                        {
                            SandboxPropsEntry = Original_SandboxPropsEntry;
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PROP_ID]", GetSlice(CleanString, " | ", 0));
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PROP_NAME]", GetSlice(CleanString, " | ", 1));
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PROP_CATEGORY]", GetSlice(CleanString, " | ", 2));
                            string PropIconPath = GetSlice(CleanString, " | ", 3);
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PROP_ICON_PATH]", PropIconPath);
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PROP_ICON_NAME]", GetSlice(PropIconPath, "/", 999));
                            string PropMeshPath = GetSlice(CleanString, " | ", 4);
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PROP_MESH_PATH]", PropMeshPath);
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PROP_MESH_NAME]", GetSlice(PropMeshPath, "/", 999));
                            string PropSkelMeshPath = GetSlice(CleanString, " | ", 5);
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PROP_SKELETON_PATH]", PropSkelMeshPath);
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PROP_SKELETON_NAME]", GetSlice(PropSkelMeshPath, "/", 999));
                            string PropActorPath = GetSlice(CleanString, " | ", 6);
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PROP_ACTOR_PATH]", PropActorPath);
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PROP_ACTOR_NAME]", GetSlice(PropActorPath, "/", 999));
                            string[] PivotOffset = GetSlice(CleanString, " | ", 7).Split(",");
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PIVOTOFFSET_X]", PivotOffset[0].Trim());
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PIVOTOFFSET_Y]", PivotOffset[1].Trim());
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PIVOTOFFSET_Z]", PivotOffset[2].Trim());
                            string[] PlacementOffset = GetSlice(CleanString, " | ", 8).Split(",");
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PLACEMENTOFFSET_X]", PlacementOffset[0].Trim());
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PLACEMENTOFFSET_Y]", PlacementOffset[1].Trim());
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PLACEMENTOFFSET_Z]", PlacementOffset[2].Trim());
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[PLACEMENTCOLLISION]", GetSlice(CleanString, " | ", 9).Trim());
                            string[] ColOffset = GetSlice(CleanString, " | ", 10).Split(",");
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[COLLISIONOFFSET_X]", ColOffset[0].Trim());
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[COLLISIONOFFSET_Y]", ColOffset[1].Trim());
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[COLLISIONOFFSET_Z]", ColOffset[2].Trim());
                            string[] ColRotation = GetSlice(CleanString, " | ", 11).Split(",");
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[COLLISIONROTATION_PITCH]", ColRotation[0].Trim());
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[COLLISIONROTATION_YAW]", ColRotation[1].Trim());
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[COLLISIONROTATION_ROLL]", ColRotation[2].Trim());
                            string[] ColExtents = GetSlice(CleanString, " | ", 12).Split(",");
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[COLLISIONEXTENTS_X]", ColExtents[0].Trim());
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[COLLISIONEXTENTS_Y]", ColExtents[1].Trim());
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[COLLISIONEXTENTS_Z]", ColExtents[2].Trim());
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[BLUEPRINT_PATH]", GetSlice(CleanString, " | ", 13));
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[BLUEPRINT_NAME]", GetSlice(CleanString, " | ", 14));
                            SandboxPropsEntry = SandboxPropsEntry.Replace("[ADFL]", GetSlice(CleanString, " | ", 15).Trim());

                            Props.Add(SandboxPropsEntry);
                        }
                    }
                    string NM = GetCleanString(contents, "NameMap");
                    string[] TempArray = NM.Split(',');
                    foreach (string temp in TempArray)
                    {
                        bool isDupe = false;
                        foreach (string itm in SandboxPropsNameMap)
                        {
                            if (itm == temp)
                            {
                                isDupe = true;
                                break;
                            }
                        }
                        if (isDupe == false)
                        {
                            foreach (string itm in SandboxPropsNameMap_Defaults)
                            {
                                if (itm == temp)
                                {
                                    isDupe = true;
                                    break;
                                }
                            }
                        }
                        if (isDupe == false)
                        {
                            SandboxPropsNameMap.Add(temp);
                        }
                    }
                }
                else if (GetCleanString(contents, "Variant") == "Tattoos" && Tattoos != "")
                {
                    foreach (string S in contents)
                    {
                        string CleanString = GetSlice(S, ":", 1).Trim();
                        if (GetSlice(S, ":", 0).Trim() == "Tattoo")
                        {
                            TattooEntry = Original_TattooEntry;
                            TattooEntry = TattooEntry.Replace("[TATTOO_ID]", GetSlice(CleanString, ",", 0));
                            TattooEntry = TattooEntry.Replace("[TATTOO_NAME]", GetSlice(CleanString, ",", 1));
                            TattooEntry = TattooEntry.Replace("[TATTOO_TEXTURE_PATH]", GetSlice(CleanString, ",", 2));
                            TattooEntry = TattooEntry.Replace("[TATTOO_TEXTURE_NAME]", GetSlice(CleanString, ",", 3));
                            TattooEntry = TattooEntry.Replace("[TATTOO_ICON_PATH]", GetSlice(CleanString, ",", 4));
                            TattooEntry = TattooEntry.Replace("[TATTOO_ICON_NAME]", GetSlice(CleanString, ",", 5));

                            TattoosList.Add(TattooEntry);
                        }
                    }
                    string NM = GetCleanString(contents, "NameMap");
                    string[] TempArray = NM.Split(',');
                    foreach (string temp in TempArray)
                    {
                        bool isDupe = false;
                        foreach (string itm in TattoosNameMap)
                        {
                            if (itm == temp)
                            {
                                isDupe = true;
                                break;
                            }
                        }
                        if (isDupe == false)
                        {
                            foreach (string itm in TattooNameMap_Defaults)
                            {
                                if (itm == temp)
                                {
                                    isDupe = true;
                                    break;
                                }
                            }
                        }
                        if (isDupe == false)
                        {
                            TattoosNameMap.Add(temp);
                        }
                    }
                }
                else if (GetCleanString(contents, "Variant") == "Characters" && NPCData_Sandbox != "" && NPCStaticData != "")
                {
                    NPCData_SandboxEntry = NPCData_SandboxEntry.Replace("[CHAR_NAME]", GetCleanString(contents, "[CHAR_NAME]", true));
                    NPCData_SandboxEntry = NPCData_SandboxEntry.Replace("[CUST_PROFILE]", GetCleanString(contents, "[CUST_PROFILE]", true));
                    NPCData_SandboxEntry = NPCData_SandboxEntry.Replace("[SOUND]", GetCleanString(contents, "[SOUND]", true));
                    NPCData_SandboxEntry = NPCData_SandboxEntry.Replace("[VOICE]", GetCleanString(contents, "[VOICE]", true));
                    NPCData_SandboxEntry = NPCData_SandboxEntry.Replace("[AI]", GetCleanString(contents, "[AI]", true));

                    NPCStaticDataEntry = NPCStaticDataEntry.Replace("[CHAR_NAME]", GetCleanString(contents, "[CHAR_NAME]", true));
                    NPCStaticDataEntry = NPCStaticDataEntry.Replace("[GENDER]", GetCleanString(contents, "[GENDER]", true));
                    NPCStaticDataEntry = NPCStaticDataEntry.Replace("[EJACULATION]", GetCleanString(contents, "[EJACULATION]", true));
                    NPCStaticDataEntry = NPCStaticDataEntry.Replace("[FLYING]", GetCleanString(contents, "[FLYING]", false));
                    NPCStaticDataEntry = NPCStaticDataEntry.Replace("[MESH_PATH]", GetCleanString(contents, "[MESH_PATH]", true));
                    NPCStaticDataEntry = NPCStaticDataEntry.Replace("[MESH_NAME]", GetCleanString(contents, "[MESH_NAME]", true));
                    NPCStaticDataEntry = NPCStaticDataEntry.Replace("[PHYSICS_PATH]", GetCleanString(contents, "[PHYSICS_PATH]", true));
                    NPCStaticDataEntry = NPCStaticDataEntry.Replace("[PHYSICS_NAME]", GetCleanString(contents, "[PHYSICS_NAME]", true));
                    NPCStaticDataEntry = NPCStaticDataEntry.Replace("[ANIMATIONS]", GetCleanString(contents, "[ANIMATIONS]", true));
                    NPCStaticDataEntry = NPCStaticDataEntry.Replace("[CHAR_CUST]", GetCleanString(contents, "[CHAR_CUST]", true));
                    NPCStaticDataEntry = NPCStaticDataEntry.Replace("[OUTFITS]", GetCleanString(contents, "[OUTFITS]", true));
                    NPCStaticDataEntry = NPCStaticDataEntry.Replace("[POSER]", GetCleanString(contents, "[POSER]", true));
                    NPCStaticDataEntry = NPCStaticDataEntry.Replace("[ANIMATIONS]", GetCleanString(contents, "[ANIMATIONS]", true));

                    NPCData_SandboxEntry += "," + "\n";
                    NPCStaticDataEntry += "," + "\n";

                    NPCData_Sandbox_List.Add(NPCData_SandboxEntry);
                    NPCStaticData_List.Add(NPCStaticDataEntry);

                    string NM = GetCleanString(contents, "NameMap");
                    string[] TempArray = NM.Split(',');
                    foreach (string temp in TempArray)
                    {
                        bool isDupe = false;
                        foreach (string itm in NPCData_SandboxNameMap)
                        {
                            if (itm == temp)
                            {
                                isDupe = true;
                                break;
                            }
                        }
                        if (isDupe == false)
                        {
                            foreach (string itm in NPCData_SandboxNameMap_Defaults)
                            {
                                if (itm == temp)
                                {
                                    isDupe = true;
                                    break;
                                }
                            }
                        }
                        if (isDupe == false)
                        {
                            NPCData_SandboxNameMap.Add(temp);
                        }

                        isDupe = false;
                        foreach (string itm in NPCStaticDataNameMap)
                        {
                            if (itm == temp)
                            {
                                isDupe = true;
                                break;
                            }
                        }
                        if (isDupe == false)
                        {
                            foreach (string itm in NPCStaticDataNameMap_Defaults)
                            {
                                if (itm == temp)
                                {
                                    isDupe = true;
                                    break;
                                }
                            }
                        }
                        if (isDupe == false)
                        {
                            NPCStaticDataNameMap.Add(temp);
                        }
                    }
                }
            }

            //Remove Temp files
            foreach (string filename in Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\AutoMod", "*.txt"))
            {
                if (Path.GetFileName(filename).StartsWith("Temp_"))
                {
                    File.Delete(filename);
                }
            }

            string CompiledEntries = string.Empty;
            string CompiledNameMap = string.Empty;
            try
            {
                foreach (string Ent in Entries)
                {
                    CompiledEntries += Ent;
                }
                CompiledEntries = CompiledEntries.TrimEnd(',');

                foreach (string Ent in NameMap)
                {
                    CompiledNameMap += "\"" + Ent + "\"" + "," + "\n";
                }
                CompiledNameMap = CompiledNameMap.TrimEnd(',');

                ClothesOutfit = ClothesOutfit.Replace("[ENTRYSTART]", CompiledEntries);
                ClothesOutfit = ClothesOutfit.Replace("[NAMEMAPSTART]", CompiledNameMap);
                if (WriteDebugFiles)
                {
                    File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_ClothesOutfit_Debug.json", ClothesOutfit);
                }

                dynamic ClothesArray = JsonConvert.DeserializeObject(ClothesOutfit);
                InMem_ClothesJSON = JsonConvert.SerializeObject(ClothesArray, Newtonsoft.Json.Formatting.Indented);
                if (WriteDebugFiles)
                {
                    File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_ClothesOutfit_Generated.json", InMem_ClothesJSON);
                }

                //ClothesOutfit Done
            }
            catch (Exception ex)
            {
                return "DT_ClothesOutfit json error: " + ex.Message;
            }

            //Write DT_GameCharacterOutfits
            try
            {
                foreach (string GameChar in Characters)
                {
                    CompiledEntries = string.Empty;
                    foreach (string Ent in Outfits)
                    {
                        //Trim out the Character
                        string[] TempArray = Ent.Split('¤');
                        if (TempArray[0] == GameChar)
                        {
                            CompiledEntries += TempArray[1];
                        }
                    }
                    CompiledEntries = CompiledEntries.TrimEnd(',');

                    if (CompiledEntries == string.Empty) { GameCharacterOutfits = GameCharacterOutfits.Replace(",[" + GameChar.ToUpper() + "_OUTFITADD]", ""); }
                    else
                    {
                        CompiledEntries = CompiledEntries.Insert(0, "\n");
                        GameCharacterOutfits = GameCharacterOutfits.Replace("[" + GameChar.ToUpper() + "_OUTFITADD]", CompiledEntries);

                    }
                }

                CompiledNameMap = string.Empty;
                foreach (string Ent in OutfitsNameMap)
                {
                    CompiledNameMap += "\"" + Ent + "\"" + "," + "\n";
                }
                CompiledNameMap = CompiledNameMap.TrimEnd(',');

                GameCharacterOutfits = GameCharacterOutfits.Replace("[NAMEMAPSTART]", CompiledNameMap);
                if (WriteDebugFiles)
                {
                    File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GameCharacterOutfits_Debug.json", GameCharacterOutfits);
                }
                dynamic OutfitsArray = JsonConvert.DeserializeObject(GameCharacterOutfits);
                InMem_OutfitsJSON = JsonConvert.SerializeObject(OutfitsArray, Newtonsoft.Json.Formatting.Indented);
                if (WriteDebugFiles)
                {
                    File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GameCharacterOutfits_Generated.json", InMem_OutfitsJSON);
                }
                //Outfits Done
            }
            catch (Exception ex)
            {
                return "DT_GameCharacterOutfits json error: " + ex.Message;
            }

            try
            {
                if (CustomEdited == true)
                {
                    string CompiledHairEntries = string.Empty;
                    string CompiledBeardEntries = string.Empty;
                    string CompiledSkinEntries = string.Empty;
                    string CompiledPubicHairEntries = string.Empty;
                    string CompiledEyesEntries = string.Empty;
                    string CompiledEyeLinerEntries = string.Empty;
                    string CompiledEyeShadowEntries = string.Empty;
                    string CompiledLipstickEntries = string.Empty;
                    string CompiledTanlinesEntries = string.Empty;
                    string CompiledCustomNameMap = string.Empty;
                    try
                    {
                        string GameChar = "HUMANFEMALESTANDARD";
                        foreach (string Ent in Hair)
                        {
                            string[] TempArray = Ent.Split('¤');
                            GameChar = TempArray[0].ToUpper();
                            CompiledHairEntries = "\n" + TempArray[1].TrimEnd('\n') + ",[" + GameChar + "_HAIR]";
                            GameCharacterCustom = GameCharacterCustom.Replace("[" + GameChar + "_HAIR]", CompiledHairEntries);
                        }

                        foreach (string Ent in Beard)
                        {
                            string[] TempArray = Ent.Split('¤');
                            GameChar = TempArray[0].ToUpper();
                            CompiledBeardEntries = "\n" + TempArray[1].TrimEnd('\n') + ",[" + GameChar + "_BEARD]";
                            GameCharacterCustom = GameCharacterCustom.Replace("[" + GameChar + "_BEARD]", CompiledBeardEntries);
                        }

                        foreach (string Ent in Skin)
                        {
                            string[] TempArray = Ent.Split('¤');
                            GameChar = TempArray[0].ToUpper();
                            CompiledSkinEntries = "\n" + TempArray[1].TrimEnd('\n') + ",[" + GameChar + "_SKIN]";
                            GameCharacterCustom = GameCharacterCustom.Replace("[" + GameChar + "_SKIN]", CompiledSkinEntries);
                        }

                        foreach (string Ent in PubicHair)
                        {
                            string[] TempArray = Ent.Split('¤');
                            GameChar = TempArray[0].ToUpper();
                            CompiledPubicHairEntries = "\n" + TempArray[1].TrimEnd('\n') + ",[" + GameChar + "_PUBICHAIR]";
                            GameCharacterCustom = GameCharacterCustom.Replace("[" + GameChar + "_PUBICHAIR]", CompiledPubicHairEntries);
                        }

                        foreach (string Ent in Eyes)
                        {
                            string[] TempArray = Ent.Split('¤');
                            GameChar = TempArray[0].ToUpper();
                            CompiledEyesEntries = "\n" + TempArray[1].TrimEnd('\n') + ",[" + GameChar + "_EYES]";
                            GameCharacterCustom = GameCharacterCustom.Replace("[" + GameChar + "_EYES]", CompiledEyesEntries);
                        }

                        foreach (string Ent in EyeLiner)
                        {
                            string[] TempArray = Ent.Split('¤');
                            GameChar = TempArray[0].ToUpper();
                            CompiledEyeLinerEntries = "\n" + TempArray[1].TrimEnd('\n') + ",[" + GameChar + "_EYELINER]";
                            GameCharacterCustom = GameCharacterCustom.Replace("[" + GameChar + "_EYELINER]", CompiledEyeLinerEntries);
                        }

                        foreach (string Ent in EyeShadow)
                        {
                            string[] TempArray = Ent.Split('¤');
                            GameChar = TempArray[0].ToUpper();
                            CompiledEyeShadowEntries = "\n" + TempArray[1].TrimEnd('\n') + ",[" + GameChar + "_EYESHADOW]";
                            GameCharacterCustom = GameCharacterCustom.Replace("[" + GameChar + "_EYESHADOW]", CompiledEyeShadowEntries);
                        }

                        foreach (string Ent in Lipstick)
                        {
                            string[] TempArray = Ent.Split('¤');
                            GameChar = TempArray[0].ToUpper();
                            CompiledLipstickEntries = "\n" + TempArray[1].TrimEnd('\n') + ",[" + GameChar + "_LIPSTICK]";
                            GameCharacterCustom = GameCharacterCustom.Replace("[" + GameChar + "_LIPSTICK]", CompiledLipstickEntries);
                        }

                        foreach (string Ent in Tanlines)
                        {
                            string[] TempArray = Ent.Split('¤');
                            GameChar = TempArray[0].ToUpper();
                            CompiledTanlinesEntries = "\n" + TempArray[1].TrimEnd('\n') + ",[" + GameChar + "_TANLINES]";
                            GameCharacterCustom = GameCharacterCustom.Replace("[" + GameChar + "_TANLINES]", CompiledTanlinesEntries);
                        }

                        // Remove Markers
                        foreach (string GmCh in CustomizerCharacters)
                        {
                            GameCharacterCustom = GameCharacterCustom.Replace(",[" + GmCh.ToUpper() + "_HAIR]", "");
                            GameCharacterCustom = GameCharacterCustom.Replace(",[" + GmCh.ToUpper() + "_BEARD]", "");
                            GameCharacterCustom = GameCharacterCustom.Replace(",[" + GmCh.ToUpper() + "_SKIN]", "");
                            GameCharacterCustom = GameCharacterCustom.Replace(",[" + GmCh.ToUpper() + "_PUBICHAIR]", "");
                            GameCharacterCustom = GameCharacterCustom.Replace(",[" + GmCh.ToUpper() + "_EYES]", "");
                            GameCharacterCustom = GameCharacterCustom.Replace(",[" + GmCh.ToUpper() + "_EYELINER]", "");
                            GameCharacterCustom = GameCharacterCustom.Replace(",[" + GmCh.ToUpper() + "_EYESHADOW]", "");
                            GameCharacterCustom = GameCharacterCustom.Replace(",[" + GmCh.ToUpper() + "_LIPSTICK]", "");
                            GameCharacterCustom = GameCharacterCustom.Replace(",[" + GmCh.ToUpper() + "_TANLINES]", "");
                        }

                        foreach (string Ent in CustomNameMap)
                        {
                            CompiledCustomNameMap += "\"" + Ent + "\"" + "," + "\n";
                        }
                        CompiledCustomNameMap = CompiledCustomNameMap.TrimEnd('\n');
                        CompiledCustomNameMap = CompiledCustomNameMap.TrimEnd(',');

                        GameCharacterCustom = GameCharacterCustom.Replace("[NAMEMAPSTART]", CompiledCustomNameMap);
                        if (WriteDebugFiles)
                        {
                            File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GameCharacterCustomization_Debug.json", GameCharacterCustom);
                        }

                        dynamic CustomArray = JsonConvert.DeserializeObject(GameCharacterCustom);
                        InMem_CustomizationJSON = JsonConvert.SerializeObject(CustomArray, Newtonsoft.Json.Formatting.Indented);
                        if (WriteDebugFiles)
                        {
                            File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GameCharacterCustomization_Generated.json", InMem_CustomizationJSON);
                        }
                        //Customization Done
                    }
                    catch (Exception ex)
                    {
                        return "DT_GameCharacterCustomization json error: " + ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                return "DT_GameCharacterCustomization json error: " + ex.Message;
            }

            try
            {
                if (FurEdited == true)
                {
                    foreach (string line in FurList)
                    {
                        stringBuilder.AppendLine(line);
                    }
                    if (WriteDebugFiles)
                    {
                        File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GFur_Debug.json", stringBuilder.ToString());
                    }

                    dynamic CustomArray = JsonConvert.DeserializeObject(stringBuilder.ToString());
                    InMem_GFurJSON = JsonConvert.SerializeObject(CustomArray, Newtonsoft.Json.Formatting.Indented);
                    if (WriteDebugFiles)
                    {
                        File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GFur_Generated.json", InMem_GFurJSON);
                    }
                    //GFur Done
                }
            }
            catch (Exception ex)
            {
                return "DT_GFur json error: " + ex.Message;
            }

            string CompiledPropEntries = string.Empty;
            string CompiledPropNameMap = string.Empty;
            if (SandboxProps != "")
            {
                try
                {
                    foreach (string Ent in Props)
                    {
                        CompiledPropEntries += Ent + ",\n";
                    }
                    CompiledPropEntries = CompiledPropEntries.TrimEnd('\n');
                    CompiledPropEntries = CompiledPropEntries.TrimEnd(',');

                    foreach (string Ent in SandboxPropsNameMap)
                    {
                        CompiledPropNameMap += "\"" + Ent + "\"" + "," + "\n";
                    }
                    CompiledPropNameMap = CompiledPropNameMap.TrimEnd('\n');
                    CompiledPropNameMap = CompiledPropNameMap.TrimEnd(',');

                    SandboxProps = SandboxProps.Replace("[ENTRYSTART]", CompiledPropEntries);
                    SandboxProps = SandboxProps.Replace("[NAMEMAPSTART]", CompiledPropNameMap);
                    if (WriteDebugFiles)
                    {
                        File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_SandboxProps_Debug.json", SandboxProps);
                    }
                    dynamic PropsArray = JsonConvert.DeserializeObject(SandboxProps);
                    InMem_PropsJSON = JsonConvert.SerializeObject(PropsArray, Newtonsoft.Json.Formatting.Indented);
                    if (WriteDebugFiles)
                    {
                        File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_SandboxProps_Generated.json", InMem_PropsJSON);
                    }
                }
                catch (Exception ex)
                {
                    return "DT_SandboxProps json error: " + ex.Message;
                }
            }

            string CompiledTattooEntries = string.Empty;
            string CompiledTattooNameMap = string.Empty;
            if (Tattoos != "")
            {
                try
                {
                    foreach (string Ent in TattoosList)
                    {
                        CompiledTattooEntries += Ent + ",\n";
                    }
                    CompiledTattooEntries = CompiledTattooEntries.TrimEnd('\n');
                    CompiledTattooEntries = CompiledTattooEntries.TrimEnd(',');

                    foreach (string Ent in TattoosNameMap)
                    {
                        CompiledTattooNameMap += "\"" + Ent + "\"" + "," + "\n";
                    }
                    CompiledTattooNameMap = CompiledTattooNameMap.TrimEnd('\n');
                    CompiledTattooNameMap = CompiledTattooNameMap.TrimEnd(',');

                    Tattoos = Tattoos.Replace("[ENTRYSTART]", CompiledTattooEntries);
                    Tattoos = Tattoos.Replace("[NAMEMAPSTART]", CompiledTattooNameMap);

                    if (WriteDebugFiles)
                    {
                        File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_Tattoo_Debug.json", Tattoos);
                    }
                    dynamic TattooArray = JsonConvert.DeserializeObject(Tattoos);
                    InMem_TattoosJSON = JsonConvert.SerializeObject(TattooArray, Newtonsoft.Json.Formatting.Indented);
                    if (WriteDebugFiles)
                    {
                        File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_Tattoo_Generated.json", InMem_TattoosJSON);
                    }
                }
                catch (Exception ex)
                {
                    return "DT_Tattoo json error: " + ex.Message;
                }
            }

            string CompiledNPCData_SandboxEntries = string.Empty;
            string CompiledNPCData_SandboxNameMap = string.Empty;
            if (NPCData_Sandbox != "")
            {
                try
                {
                    foreach (string Ent in NPCData_Sandbox_List)
                    {
                        CompiledNPCData_SandboxEntries += Ent;
                    }
                    CompiledNPCData_SandboxEntries = CompiledNPCData_SandboxEntries.TrimEnd('\n');
                    CompiledNPCData_SandboxEntries = CompiledNPCData_SandboxEntries.TrimEnd(',');

                    foreach (string Ent in NPCData_SandboxNameMap)
                    {
                        CompiledNPCData_SandboxNameMap += "\"" + Ent + "\"" + "," + "\n";
                    }
                    CompiledNPCData_SandboxNameMap = CompiledNPCData_SandboxNameMap.TrimEnd('\n');
                    CompiledNPCData_SandboxNameMap = CompiledNPCData_SandboxNameMap.TrimEnd(',');

                    NPCData_Sandbox = NPCData_Sandbox.Replace("[ENTRYSTART]", CompiledNPCData_SandboxEntries);
                    NPCData_Sandbox = NPCData_Sandbox.Replace("[NAMEMAPSTART]", CompiledNPCData_SandboxNameMap);

                    if (WriteDebugFiles)
                    {
                        File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCData_Sandbox_Debug.json", NPCData_Sandbox);
                    }
                    dynamic NPCArray = JsonConvert.DeserializeObject(NPCData_Sandbox);
                    InMem_NPCData_SandboxJSON = JsonConvert.SerializeObject(NPCArray, Newtonsoft.Json.Formatting.Indented);
                    if (WriteDebugFiles)
                    {
                        File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCData_Sandbox_Generated.json", InMem_NPCData_SandboxJSON);
                    }
                }
                catch (Exception ex)
                {
                    return "DT_NPCData_Sandbox json error: " + ex.Message;
                }
            }

            string CompiledNPCStaticDataEntries = string.Empty;
            string CompiledNPCStaticDataNameMap = string.Empty;
            if (NPCStaticData != "")
            {
                try
                {
                    foreach (string Ent in NPCStaticData_List)
                    {
                        CompiledNPCStaticDataEntries += Ent;
                    }
                    CompiledNPCStaticDataEntries = CompiledNPCStaticDataEntries.TrimEnd('\n');
                    CompiledNPCStaticDataEntries = CompiledNPCStaticDataEntries.TrimEnd(',');

                    foreach (string Ent in NPCStaticDataNameMap)
                    {
                        CompiledNPCStaticDataNameMap += "\"" + Ent + "\"" + "," + "\n";
                    }
                    CompiledNPCStaticDataNameMap = CompiledNPCStaticDataNameMap.TrimEnd('\n');
                    CompiledNPCStaticDataNameMap = CompiledNPCStaticDataNameMap.TrimEnd(',');

                    NPCStaticData = NPCStaticData.Replace("[ENTRYSTART]", CompiledNPCStaticDataEntries);
                    NPCStaticData = NPCStaticData.Replace("[NAMEMAPSTART]", CompiledNPCStaticDataNameMap);

                    if (WriteDebugFiles)
                    {
                        File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCStaticData_Debug.json", NPCStaticData);
                    }
                    dynamic NPCArray = JsonConvert.DeserializeObject(NPCStaticData);
                    InMem_NPCStaticDataJSON = JsonConvert.SerializeObject(NPCArray, Newtonsoft.Json.Formatting.Indented);
                    if (WriteDebugFiles)
                    {
                        File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_NPCStaticData_Generated.json", InMem_NPCStaticDataJSON);
                    }
                }
                catch (Exception ex)
                {
                    return "DT_NPCStaticData json error: " + ex.Message;
                }
            }

            ClothesOutfit = string.Empty;
            GameCharacterOutfits = string.Empty;
            GameCharacterCustom = string.Empty;
            SandboxProps = string.Empty;
            Tattoos = string.Empty;
            NPCData_Sandbox = string.Empty;
            NPCStaticData = string.Empty;

            return "Success";
        }

        private string GetCleanString(string[] contents, string txt, bool WrapInQuotes = false)
        {
            foreach (string S in contents)
            {
                if (S.StartsWith(txt))
                {
                    string CleanString = S;
                    string[] TempArray = CleanString.Split(':');
                    CleanString = TempArray[1].Trim(' ');

                    //Fix for values that start with a + sign, which will break the JSON if not wrapped in quotes
                    if (WrapInQuotes == false && CleanString.StartsWith("+"))
                    {
                        WrapInQuotes = true;
                    }

                    if (WrapInQuotes && CleanString.StartsWith("\"") == false && CleanString.EndsWith("\"") == false && CleanString != "null")
                    {
                        CleanString = "\"" + CleanString + "\"";
                    }

                    return CleanString;
                }
            }
            Debug.WriteLine("ERROR: Can't find entry.");
            return "";
        }

        private string SerializeToUAsset()
        {
            ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
            {
                ProgressInfo_Label.Text = "Serializing .uassets...";
            });

            Usmap mappings = new Usmap(Application.StartupPath + @"Mappings\" + LoadedWLVersion + ".usmap");

            var DT_ClothesOutfit = new UAsset();
            try
            {
                DT_ClothesOutfit = UAsset.DeserializeJson(new MemoryStream(Encoding.UTF8.GetBytes(InMem_ClothesJSON)));
                DT_ClothesOutfit.Mappings = mappings;

                DT_ClothesOutfit.Write(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\DT_ClothesOutfit.uasset");
            }
            catch (Exception ex)
            {
                return "DT_ClothesOutfit Serialization Error: " + ex.Message;
            }

            var DT_GameCharacterOutfits = new UAsset();
            try
            {
                DT_GameCharacterOutfits = UAsset.DeserializeJson(new MemoryStream(Encoding.UTF8.GetBytes(InMem_OutfitsJSON)));
                DT_GameCharacterOutfits.Mappings = mappings;

                DT_GameCharacterOutfits.Write(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_GameCharacterOutfits.uasset");
            }
            catch (Exception ex)
            {
                return "DT_GameCharacterOutfits Serialization Error: " + ex.Message;
            }

            if (InMem_CustomizationJSON != "")
            {
                var DT_GameCharacterCustomization = new UAsset();
                try
                {
                    DT_GameCharacterCustomization = UAsset.DeserializeJson(new MemoryStream(Encoding.UTF8.GetBytes(InMem_CustomizationJSON)));
                    DT_GameCharacterCustomization.Mappings = mappings;

                    DT_GameCharacterCustomization.Write(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_GameCharacterCustomization.uasset");
                }
                catch (Exception ex)
                {
                    return "DT_GameCharacterCustomization Serialization Error: " + ex.Message;
                }
            }

            if (InMem_GFurJSON != "")
            {
                var DT_GFur = new UAsset();
                try
                {
                    DT_GFur = UAsset.DeserializeJson(new MemoryStream(Encoding.UTF8.GetBytes(InMem_GFurJSON)));
                    DT_GFur.Mappings = mappings;

                    DT_GFur.Write(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\DT_GFur.uasset");
                }
                catch (Exception ex)
                {
                    return "DT_GFur Serialization Error: " + ex.Message;
                }
            }

            if (InMem_PropsJSON != "")
            {
                var DT_SandboxProps = new UAsset();
                try
                {
                    DT_SandboxProps = UAsset.DeserializeJson(new MemoryStream(Encoding.UTF8.GetBytes(InMem_PropsJSON)));
                    DT_SandboxProps.Mappings = mappings;

                    DT_SandboxProps.Write(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\Sandbox\DT_SandboxProps.uasset");
                }
                catch (Exception ex)
                {
                    return "DT_SandboxProps Serialization Error: " + ex.Message;
                }
            }

            if (InMem_TattoosJSON != "")
            {
                var DT_Tattoo = new UAsset();
                try
                {
                    DT_Tattoo = UAsset.DeserializeJson(new MemoryStream(Encoding.UTF8.GetBytes(InMem_TattoosJSON)));
                    DT_Tattoo.Mappings = mappings;

                    DT_Tattoo.Write(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\DT_Tattoo.uasset");
                }
                catch (Exception ex)
                {
                    return "DT_Tattoo Serialization Error: " + ex.Message;
                }
            }

            if (InMem_NPCData_SandboxJSON != "")
            {
                var DT_NPCData_Sandbox = new UAsset();
                try
                {
                    DT_NPCData_Sandbox = UAsset.DeserializeJson(new MemoryStream(Encoding.UTF8.GetBytes(InMem_NPCData_SandboxJSON)));
                    DT_NPCData_Sandbox.Mappings = mappings;

                    DT_NPCData_Sandbox.Write(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_NPCData_Sandbox.uasset");
                }
                catch (Exception ex)
                {
                    return "DT_NPCData_Sandbox Serialization Error: " + ex.Message;
                }
            }

            if (InMem_NPCStaticDataJSON != "")
            {
                var DT_NPCStaticData = new UAsset();
                try
                {
                    DT_NPCStaticData = UAsset.DeserializeJson(new MemoryStream(Encoding.UTF8.GetBytes(InMem_NPCStaticDataJSON)));
                    DT_NPCStaticData.Mappings = mappings;

                    DT_NPCStaticData.Write(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_NPCStaticData.uasset");
                }
                catch (Exception ex)
                {
                    return "DT_NPCStaticData Serialization Error: " + ex.Message;
                }
            }

            return "Success";
        }

        private string PackageAutoMod()
        {
            ProgressInfo_Label.Invoke((System.Windows.Forms.MethodInvoker)delegate
            {
                ProgressInfo_Label.Text = "Packaging AutoMod_P.pak...";
            });

            try
            {
                using (FileStream stream = new FileStream(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P.pak", FileMode.Create))
                {
                    var builder = new PakBuilder();
                    var pak_writer = builder.Writer(stream);
                    pak_writer.WriteFile("WildLifeC/Content/DataTables/DT_ClothesOutfit.uasset", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\DT_ClothesOutfit.uasset"));
                    pak_writer.WriteFile("WildLifeC/Content/DataTables/DT_ClothesOutfit.uexp", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\DT_ClothesOutfit.uexp"));
                    if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\DT_GFur.uasset"))
                    {
                        pak_writer.WriteFile("WildLifeC/Content/DataTables/DT_GFur.uasset", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\DT_GFur.uasset"));
                        pak_writer.WriteFile("WildLifeC/Content/DataTables/DT_GFur.uexp", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\DT_GFur.uexp"));
                    }
                    pak_writer.WriteFile("WildLifeC/Content/DataTables/NPC/DT_GameCharacterOutfits.uasset", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_GameCharacterOutfits.uasset"));
                    pak_writer.WriteFile("WildLifeC/Content/DataTables/NPC/DT_GameCharacterOutfits.uexp", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_GameCharacterOutfits.uexp"));
                    if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_GameCharacterCustomization.uasset"))
                    {
                        pak_writer.WriteFile("WildLifeC/Content/DataTables/NPC/DT_GameCharacterCustomization.uasset", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_GameCharacterCustomization.uasset"));
                        pak_writer.WriteFile("WildLifeC/Content/DataTables/NPC/DT_GameCharacterCustomization.uexp", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_GameCharacterCustomization.uexp"));
                    }
                    if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\Sandbox\DT_SandboxProps.uasset"))
                    {
                        pak_writer.WriteFile("WildLifeC/Content/DataTables/Sandbox/DT_SandboxProps.uasset", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\Sandbox\DT_SandboxProps.uasset"));
                        pak_writer.WriteFile("WildLifeC/Content/DataTables/Sandbox/DT_SandboxProps.uexp", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\Sandbox\DT_SandboxProps.uexp"));
                    }
                    if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\DT_Tattoo.uasset"))
                    {
                        pak_writer.WriteFile("WildLifeC/Content/DataTables/DT_Tattoo.uasset", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\DT_Tattoo.uasset"));
                        pak_writer.WriteFile("WildLifeC/Content/DataTables/DT_Tattoo.uexp", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\DT_Tattoo.uexp"));
                    }
                    if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_NPCData_Sandbox.uasset"))
                    {
                        pak_writer.WriteFile("WildLifeC/Content/DataTables/NPC/DT_NPCData_Sandbox.uasset", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_NPCData_Sandbox.uasset"));
                        pak_writer.WriteFile("WildLifeC/Content/DataTables/NPC/DT_NPCData_Sandbox.uexp", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_NPCData_Sandbox.uexp"));
                    }
                    if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_NPCStaticData.uasset"))
                    {
                        pak_writer.WriteFile("WildLifeC/Content/DataTables/NPC/DT_NPCStaticData.uasset", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_NPCStaticData.uasset"));
                        pak_writer.WriteFile("WildLifeC/Content/DataTables/NPC/DT_NPCStaticData.uexp", File.ReadAllBytes(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\AutoMod_P\WildLifeC\Content\DataTables\NPC\DT_NPCStaticData.uexp"));
                    }
                    pak_writer.WriteIndex();
                }
            }
            catch (Exception ex)
            {
                return "Packaging Error: " + ex.Message;
            }

            return "Success";
        }

        private void EnableMods_Button_Click(object sender, EventArgs e)
        {
            AddChange("Enabling All Mods.");
            foreach (int EntryID in Mod_Entries)
            {
                if (Mod_EnabledCB[EntryID].Enabled == true)
                {
                    Mod_EnabledCB[EntryID].Checked = true;
                }
            }
        }

        private void DisableMods_Button_Click(object sender, EventArgs e)
        {
            AddChange("Disabling All Mods.");
            foreach (int EntryID in Mod_Entries)
            {
                Mod_EnabledCB[EntryID].Checked = false;
            }
        }

        private async void UpdateLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (File.Exists("LuckyUpdater.exe") && File.Exists("UpdateData.ini"))
            {
                if (MessageBox.Show("An update is available. Clicking \"Yes\" will close WLMM and open Lucky Updater.", "Update Available", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    using (Process p = new Process())
                    {
                        p.StartInfo = new ProcessStartInfo("LuckyUpdater.exe") { UseShellExecute = true };
                        p.StartInfo.WorkingDirectory = Application.StartupPath;
                        p.Start();
                    }
                    Application.Exit();
                }
            }
            else
            {
                if (MessageBox.Show("An update is available. Clicking \"Yes\" will close WLMM and open Lucky Updater.", "Update Available", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    if (!File.Exists("LuckyUpdater.exe"))
                    {
                        await DownloadFileAsync(LuckyUpdateLink, "LuckyUpdater.exe", pct =>
                        {
                            BuildModProgress_PB.Invoke((System.Windows.Forms.MethodInvoker)(() => BuildModProgress_PB.Value = Math.Min(100, Math.Max(0, pct))));
                        });
                    }
                    if (!File.Exists("UpdateData.ini"))
                    {
                        await DownloadFileAsync(UpdateDataLink, "UpdateData.ini", pct =>
                        {
                            BuildModProgress_PB.Invoke((System.Windows.Forms.MethodInvoker)(() => BuildModProgress_PB.Value = Math.Min(100, Math.Max(0, pct))));
                        });
                    }
                    using (Process p = new Process())
                    {
                        p.StartInfo = new ProcessStartInfo("LuckyUpdater.exe") { UseShellExecute = true };
                        p.StartInfo.WorkingDirectory = Application.StartupPath;
                        p.Start();
                    }
                    Application.Exit();
                }
            }
        }

        private void Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (SaveSessionOnExit == true)
            {
                SaveSession();
            }
            SaveBuildSettings();
        }

        private void BugReportLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            BugReport_Panel.Show();
        }

        private void BugReport_CloseButton_Click(object sender, EventArgs e)
        {
            BugReport_Panel.Hide();
        }

        private void BugReport_CloseButton_MouseEnter(object sender, EventArgs e)
        {
            BugReport_CloseButton.Image = Properties.Resources.Close_Icon_Hover;
        }

        private void BugReport_CloseButton_MouseLeave(object sender, EventArgs e)
        {
            BugReport_CloseButton.Image = Properties.Resources.Close_Icon;
        }

        private void WildSanctum_Link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                if (WildSanctum_Link.Tag.ToString() != "null")
                {
                    Process.Start("explorer", WildSanctum_Link.Tag.ToString().Trim('\r'));
                }
            }
            catch
            {
                MessageBox.Show("Error: Could not open your default webbrowser.");
            }
        }

        private void WLMMPost_Link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                if (WLMMPost_Link.Tag.ToString() != "null")
                {
                    Process.Start("explorer", WLMMPost_Link.Tag.ToString().Trim('\r'));
                }
            }
            catch
            {
                MessageBox.Show("Error: Could not open your default webbrowser.");
            }
        }

        private void OpenWLFolder_Button_Click(object sender, EventArgs e)
        {
            Process.Start("explorer.exe", LoadedWLPath);
        }

        private void CreateBuildLog_Button_Click(object sender, EventArgs e)
        {
            //Clear Folder
            if (Directory.Exists(Application.StartupPath + @"System\BuildLog"))
            {
                foreach (string file in Directory.EnumerateFiles(Application.StartupPath + @"System\BuildLog"))
                {
                    File.Delete(file);
                }
            }
            //Create Folder
            Directory.CreateDirectory(Application.StartupPath + @"System\BuildLog");
            //Get all Debug files
            if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_ClothesOutfit_Debug.json"))
            {
                File.Copy(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_ClothesOutfit_Debug.json", Application.StartupPath + @"System\BuildLog\DT_ClothesOutfit_Debug.json");
            }
            if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GameCharacterOutfits_Debug.json"))
            {
                File.Copy(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GameCharacterOutfits_Debug.json", Application.StartupPath + @"System\BuildLog\DT_GameCharacterOutfits_Debug.json");
            }
            if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GameCharacterCustomization_Debug.json"))
            {
                File.Copy(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GameCharacterCustomization_Debug.json", Application.StartupPath + @"System\BuildLog\DT_GameCharacterCustomization_Debug.json");
            }
            if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GFur_Debug.json"))
            {
                File.Copy(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_GFur_Debug.json", Application.StartupPath + @"System\BuildLog\DT_GFur_Debug.json");
            }
            //Get Buildlog
            if (File.Exists(Application.StartupPath + @"System\LatestBuildLog.txt"))
            {
                File.Copy(Application.StartupPath + @"System\LatestBuildLog.txt", Application.StartupPath + @"System\BuildLog\LatestBuildLog.txt");
            }
            //Zip it up
            if (File.Exists(Application.StartupPath + @"System\BuildLog.zip"))
            {
                File.Delete(Application.StartupPath + @"System\BuildLog.zip");
            }
            ZipFile.CreateFromDirectory(Application.StartupPath + @"System\BuildLog", Application.StartupPath + @"System\BuildLog.zip");
            //Open folder
            Process.Start("explorer.exe", Application.StartupPath + @"System");
        }

        private void MetaDataPatcher_Button_Click(object sender, EventArgs e)
        {
            MetaDataPatcher MetaDataPatcher_Form = new MetaDataPatcher();
            MetaDataPatcher_Form.Show();
            MetaDataPatcher_Form.TransferInfo(LoadedWLPath, LoadedWLVersion, LoadedUEVersion);
        }

        private void ExpandedLink_CloseButton_MouseEnter(object sender, EventArgs e)
        {
            ExpandedLink_CloseButton.Image = Properties.Resources.Close_Icon_Hover;
        }

        private void ExpandedLink_CloseButton_MouseLeave(object sender, EventArgs e)
        {
            ExpandedLink_CloseButton.Image = Properties.Resources.Close_Icon;
        }

        private void ExpandedLink_CloseButton_Click(object sender, EventArgs e)
        {
            ExpandedLink_Panel.Hide();
        }

        private void ExpandedLink_LL_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("explorer", ExpandedLink_LL.Text);
            ExpandedLink_Panel.Hide();
        }

        private void ExpandedLinkCopy_LL_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Clipboard.SetText(ExpandedLink_LL.Text);
            ExpandedLink_Panel.Hide();
        }

        static string CalculateMD5(string filename)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(filename))
                {
                    var hash = md5.ComputeHash(stream);
                    return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                }
            }
        }

        private void BS_VerifyFI_CB_CheckedChanged(object sender, EventArgs e)
        {
            if (StartingUp == false)
            {
                SaveBuildSettings();
            }
        }

        private void OpenBuildLog_Button_Click(object sender, EventArgs e)
        {
            if (File.Exists(Application.StartupPath + @"System\LatestBuildLog.txt"))
            {
                Process.Start("explorer.exe", Application.StartupPath + @"System\LatestBuildLog.txt");
            }
        }

        private void Marketplace_Button_Click(object sender, EventArgs e)
        {
            Marketplace Marketplace_Form = new Marketplace();
            Marketplace_Form.Show();
            Marketplace_Form.TransferInfo(LoadedWLPath, LoadedWLVersion, LoadedUEVersion, DeleteWLMMAfterDownload, this);
        }

        private string GetUEVersion(string version)
        {
            if (File.Exists(Application.StartupPath + @"System\SupportedVersions.ini"))
            {
                foreach (string line in File.ReadLines(Application.StartupPath + @"System\SupportedVersions.ini"))
                {
                    if (version == GetSlice(line, "#", 0))
                    {
                        return GetSlice(line, "#", 1);
                    }
                }
            }
            return "None";
        }

        private string GetVersionInfo(string WLBuild, string Info)
        {
            if (File.Exists(Application.StartupPath + @"System\SupportedVersions.ini"))
            {
                foreach (string line in File.ReadLines(Application.StartupPath + @"System\SupportedVersions.ini"))
                {
                    if (WLBuild == GetSlice(line, "#", 0))
                    {
                        if (Info == "Engine")
                        {
                            return GetSlice(line, "#", 1);
                        }
                        else if (Info == "DataTableURL")
                        {
                            return GetSlice(line, "#", 2);
                        }
                        else if (Info == "DataTableSize")
                        {
                            return GetSlice(line, "#", 3);
                        }
                        else if (Info == "DataTableVersion")
                        {
                            return GetSlice(line, "#", 4);
                        }
                    }
                }
            }
            return "";
        }

        private void SelectWLVersion_CB_TextChanged(object sender, EventArgs e)
        {
            // Check Engine version
            if (SelectWLVersion_CB.Text == "All Versions")
            {
                SelectWLVersionUEV_TB.Text = "All";
                return;
            }
            SelectWLVersionUEV_TB.Text = GetVersionInfo(SelectWLVersion_CB.Text, "Engine");
        }

        public string GetActiveModByName(string ModName)
        {
            foreach (int ModID in Mod_Entries)
            {
                if (ModName == Mod_NameLabel[ModID].Text)
                {
                    return Mod_VersionLabel[ModID].Text;
                }
            }
            return string.Empty;
        }

        private void BS_AllowOutdated_CB_CheckedChanged(object sender, EventArgs e)
        {
            foreach (int ModID in Mod_Entries)
            {
                if (BS_AllowOutdated_CB.Checked == true)
                {
                    if (Mod_EnabledCB[ModID].Enabled == false)
                    {
                        Mod_EnabledCB[ModID].Enabled = true;
                    }
                }
                else
                {
                    if (Mod_ErrorLabel[ModID].Text == "Version Mismatch")
                    {
                        Mod_EnabledCB[ModID].Enabled = false;
                    }
                }
            }
        }

        private void MarketplaceEditor_Button_Click(object sender, EventArgs e)
        {
            MarketplaceEditor MarketplaceEditor_Form = new MarketplaceEditor();
            MarketplaceEditor_Form.Show();
            MarketplaceEditor_Form.TransferInfo(LoadedWLPath, LoadedWLVersion, LoadedUEVersion);
        }

        private void TransferModsClose_Button_Click(object sender, EventArgs e)
        {
            TransferMods_Panel.Hide();
            TransferModsFromUEV_TB.Text = "None";
            TransferModsFrom_CB.Text = "Please specify version...";
            TransferModsList_LB.Items.Clear();
            TransferMods_Button.Enabled = false;
            TransferAllMods_RB.Enabled = false;
            TransferCompatMods_RB.Enabled = false;
        }

        private void TransferModsClose_Button_MouseEnter(object sender, EventArgs e)
        {
            TransferModsClose_Button.Image = Properties.Resources.Close_Icon_Hover;
        }

        private void TransferModsClose_Button_MouseLeave(object sender, EventArgs e)
        {
            TransferModsClose_Button.Image = Properties.Resources.Close_Icon;
        }

        private void TransferModsOpen_Button_Click(object sender, EventArgs e)
        {
            TransferMods_Panel.Show();

            // Load existing versions
            TransferModsFrom_CB.Items.Clear();
            foreach (string Vers in Directory.EnumerateDirectories(Application.StartupPath + @"Mods", "*"))
            {
                if (Path.GetFileName(Vers) != LoadedWLVersion)
                {
                    TransferModsFrom_CB.Items.Add(Path.GetFileName(Vers));
                }
            }
        }

        private void TransferModsFrom_CB_SelectedIndexChanged(object sender, EventArgs e)
        {
            TransferModsFromUEV_TB.Text = GetVersionInfo(TransferModsFrom_CB.Text, "Engine");
            TransferModsList_LB.Items.Clear();
            TransferMods_Button.Enabled = false;

            // Load all folders in Loaded
            foreach (string ModPath in Directory.EnumerateDirectories(Application.StartupPath + @"Mods\" + TransferModsFrom_CB.Text + @"\Loaded", "*"))
            {
                string ModName = Path.GetFileName(ModPath);
                if (ModName == "AutoMod") { continue; }
                TransferModsList_LB.Items.Add(ModName);
            }
            if (TransferModsList_LB.Items.Count > 0)
            {
                TransferMods_Button.Enabled = true;
                TransferAllMods_RB.Enabled = true;
                TransferCompatMods_RB.Enabled = true;
            }
        }

        private void TransferMods_Button_Click(object sender, EventArgs e)
        {
            List<string> ValidMods = new List<string>();

            foreach (string ModPath in Directory.EnumerateDirectories(Application.StartupPath + @"Mods\" + TransferModsFrom_CB.Text + @"\Loaded", "*"))
            {
                string ModName = Path.GetFileName(ModPath);
                if (ModName == "AutoMod" || TransferModsList_LB.Items.Contains(ModName) == false) { continue; }
                ValidMods.Add(ModPath);
            }

            TransferMods_Panel.Hide();
            TransferModsFromUEV_TB.Text = "None";
            TransferModsFrom_CB.Text = "Please specify version...";
            TransferModsList_LB.Items.Clear();
            TransferAllMods_RB.Checked = true;
            TransferMods_Button.Enabled = false;
            TransferAllMods_RB.Enabled = false;
            TransferCompatMods_RB.Enabled = false;

            if (ValidMods.Count > 0)
            {
                foreach (string ModPath in ValidMods)
                {
                    CopyDirectory(ModPath, Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Path.GetFileName(ModPath));
                }
            }

            LoadMods();
            LoadExternalMods();
        }

        private void ConflictCheck()
        {
            foreach (int ModID_X in Mod_Entries)
            {
                bool ConflictFound = false;
                foreach (int ModID_Y in Mod_Entries)
                {
                    if (ModID_X != ModID_Y)
                    {
                        foreach (string pak_X in Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Mod_NameLabel[ModID_X].Text + @"\Paks", "*.pak"))
                        {
                            foreach (string pak_Y in Directory.EnumerateFiles(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Mod_NameLabel[ModID_Y].Text + @"\Paks", "*.pak"))
                            {
                                if (Path.GetFileName(pak_X) == Path.GetFileName(pak_Y))
                                {
                                    // Conflict Found
                                    ConflictFound = true;
                                    Mod_ErrorLabel[ModID_X].Invoke((System.Windows.Forms.MethodInvoker)delegate
                                    {
                                        Mod_ErrorLabel[ModID_X].Text = "Conflicting with: " + Mod_NameLabel[ModID_Y].Text;
                                        Mod_ErrorLabel[ModID_X].ForeColor = Color.Gold;
                                        Mod_ErrorLabel[ModID_X].Visible = true;
                                        Mod_ErrorLabel[ModID_X].BringToFront();
                                        Graphics g = CreateGraphics();
                                        SizeF LabelSize = g.MeasureString(Mod_ErrorLabel[ModID_X].Text, Mod_ErrorLabel[ModID_X].Font);
                                        Mod_ErrorLabel[ModID_X].Location = new Point(Mod_VersionLabel[ModID_X].Left - ((int)LabelSize.Width) - 5, 11);
                                    });
                                    break;
                                }
                            }
                            if (ConflictFound == true)
                            {
                                break;
                            }
                        }
                    }
                    if (ConflictFound == true)
                    {
                        break;
                    }
                }
                if (ConflictFound == false)
                {
                    //Mod_ErrorLabel[ModID_X].Invoke((System.Windows.Forms.MethodInvoker)delegate
                    //{
                    //    Mod_ErrorLabel[ModID_X].Visible = false;
                    //});
                }
            }
        }

        private void DependenciesCheck()
        {
            foreach (int ModID_X in Mod_Entries)
            {
                bool AllDependenciesFound = true;
                string DependenciesMissing = string.Empty;

                if (Mod_Dependencies[ModID_X].Count != 0)
                {
                    foreach (string DependingOn in Mod_Dependencies[ModID_X])
                    {
                        bool CurrentDependencyFound = false;
                        foreach (int ModID_Y in Mod_Entries)
                        {
                            if (Mod_NameLabel[ModID_Y].Text == DependingOn)
                            {
                                CurrentDependencyFound = true;
                                break;
                            }
                        }
                        if (CurrentDependencyFound == false)
                        {
                            AllDependenciesFound = false;
                            DependenciesMissing += DependingOn + ", ";
                        }
                    }

                    if (AllDependenciesFound == false)
                    {
                        DependenciesMissing = DependenciesMissing.TrimEnd(' ', ',');
                        Mod_ErrorLabel[ModID_X].Invoke((System.Windows.Forms.MethodInvoker)delegate
                        {
                            Mod_ErrorLabel[ModID_X].Text = "Dependencies Missing: " + DependenciesMissing;
                            Mod_ErrorLabel[ModID_X].ForeColor = System.Drawing.Color.LightCoral;
                            Mod_ErrorLabel[ModID_X].Visible = true;
                            Mod_EnabledCB[ModID_X].Enabled = false;
                            Mod_EnabledCB[ModID_X].Checked = false;
                            Graphics g = CreateGraphics();
                            SizeF LabelSize = g.MeasureString(Mod_ErrorLabel[ModID_X].Text, Mod_ErrorLabel[ModID_X].Font);
                            Mod_ErrorLabel[ModID_X].Location = new Point(Mod_VersionLabel[ModID_X].Left - ((int)LabelSize.Width) - 5, 11);
                            Mod_ErrorLabel[ModID_X].BringToFront();
                        });
                    }
                    else
                    {
                        if (Mod_ErrorLabel[ModID_X].Visible == false)
                        {
                            Mod_ErrorLabel[ModID_X].Visible = false;
                            Mod_EnabledCB[ModID_X].Enabled = true;
                        }
                    }
                }
            }
        }

        private void IncompatibilitiesCheck()
        {
            foreach (int ModID_X in Mod_Entries)
            {
                string Conflicts = string.Empty;
                bool ConflictFound = false;

                if (Mod_Incompatibilities[ModID_X].Count != 0)
                {
                    foreach (string Incompat in Mod_Incompatibilities[ModID_X])
                    {
                        // Check if loaded build is incompatible
                        if (Incompat == LoadedWLVersion)
                        {
                            Conflicts += "Incompatible with WL Build " + LoadedWLVersion;
                            ConflictFound = true;
                            break;
                        }
                        if (ConflictFound == false)
                        {
                            foreach (int ModID_Y in Mod_Entries)
                            {
                                if (Mod_NameLabel[ModID_Y].Text == Incompat)
                                {
                                    Conflicts += "Incompatible mod found: " + Incompat;
                                    ConflictFound = true;
                                    break;
                                }
                            }
                        }
                    }

                    if (ConflictFound == true)
                    {
                        Mod_ErrorLabel[ModID_X].Invoke((System.Windows.Forms.MethodInvoker)delegate
                        {
                            Mod_ErrorLabel[ModID_X].Text = Conflicts;
                            Mod_ErrorLabel[ModID_X].ForeColor = System.Drawing.Color.LightCoral;
                            Mod_ErrorLabel[ModID_X].Visible = true;
                            Mod_EnabledCB[ModID_X].Enabled = false;
                            Mod_EnabledCB[ModID_X].Checked = false;
                            Graphics g = CreateGraphics();
                            SizeF LabelSize = g.MeasureString(Mod_ErrorLabel[ModID_X].Text, Mod_ErrorLabel[ModID_X].Font);
                            Mod_ErrorLabel[ModID_X].Location = new Point(Mod_VersionLabel[ModID_X].Left - ((int)LabelSize.Width) - 5, 11);
                            Mod_ErrorLabel[ModID_X].BringToFront();
                        });
                    }
                    else
                    {
                        if (Mod_ErrorLabel[ModID_X].Visible == false)
                        {
                            Mod_ErrorLabel[ModID_X].Visible = false;
                            Mod_EnabledCB[ModID_X].Enabled = true;
                        }
                    }
                }
            }
        }

        private void TransferAllMods_RB_CheckedChanged(object sender, EventArgs e)
        {
            if (TransferAllMods_RB.Checked == true)
            {
                TransferModsList_LB.Items.Clear();
                TransferMods_Button.Enabled = false;

                // Load all folders in Loaded
                if (Directory.Exists(Application.StartupPath + @"Mods\" + TransferModsFrom_CB.Text + @"\Loaded"))
                {
                    foreach (string ModPath in Directory.EnumerateDirectories(Application.StartupPath + @"Mods\" + TransferModsFrom_CB.Text + @"\Loaded", "*"))
                    {
                        string ModName = Path.GetFileName(ModPath);
                        if (ModName == "AutoMod") { continue; }
                        TransferModsList_LB.Items.Add(Path.GetFileNameWithoutExtension(ModName));
                    }
                    if (TransferModsList_LB.Items.Count > 0)
                    {
                        TransferMods_Button.Enabled = true;
                    }
                    else
                    {
                        TransferModsList_LB.Enabled = false;
                    }
                }
            }
        }

        private void TransferCompatMods_RB_CheckedChanged(object sender, EventArgs e)
        {
            if (TransferCompatMods_RB.Checked == true)
            {
                TransferModsList_LB.Items.Clear();
                TransferMods_Button.Enabled = false;

                // Load all folders in Loaded
                if (Directory.Exists(Application.StartupPath + @"Mods\" + TransferModsFrom_CB.Text + @"\Loaded"))
                {
                    foreach (string ModPath in Directory.EnumerateDirectories(Application.StartupPath + @"Mods\" + TransferModsFrom_CB.Text + @"\Loaded", "*"))
                    {
                        string ModName = Path.GetFileName(ModPath);
                        if (ModName == "AutoMod") { continue; }
                        //Read MetaData
                        string SupVers = string.Empty;
                        string[] MetaData = File.ReadAllLines(Application.StartupPath + @"Mods\" + TransferModsFrom_CB.Text + @"\Loaded\" + ModName + @"\Metadata.dat");
                        foreach (string meta in MetaData)
                        {
                            if (meta.StartsWith("SupportedWLVersions"))
                            {
                                SupVers = GetSlice(meta, "=", 1);
                                if (isVersionValid(SupVers))
                                {
                                    TransferModsList_LB.Items.Add(ModName);
                                    break;
                                }
                            }
                        }
                    }
                    if (TransferModsList_LB.Items.Count > 0)
                    {
                        TransferMods_Button.Enabled = true;
                    }
                    else
                    {
                        TransferModsList_LB.Enabled = false;
                    }
                }
            }
        }

        public void ReloadAffectedMod(string WLMMPath, string NewPath)
        {
            List<string> ValidMods = new List<string>();
            ValidMods.Add(WLMMPath);

            bool FoundMatch = false;
            // Load all folders in Loaded
            foreach (string ModPath in Directory.EnumerateDirectories(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded", "*"))
            {
                string ModName = Path.GetFileName(ModPath);
                if (ModName == "AutoMod") { continue; }
                //Read WLMM.dat
                if (File.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\WLMM.dat"))
                {
                    if (File.ReadAllText(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + ModName + @"\WLMM.dat") == WLMMPath)
                    {
                        // Match, reload
                        FoundMatch = true;
                        ValidMods.Clear();
                        ValidMods.Add(NewPath);
                        break;
                    }
                }
            }

            if (FoundMatch)
            {
                Directory.Delete(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Path.GetFileNameWithoutExtension(WLMMPath), true);
                AddMods(ValidMods);
            }
        }

        private void ReloadMods_Button_Click(object sender, EventArgs e)
        {
            LoadMods();
            LoadExternalMods();
        }

        private static bool HasMissingDLLS()
        {
            if (File.Exists(Application.StartupPath + @"Newtonsoft.Json.dll") == false)
            {
                return true;
            }
            if (File.Exists(Application.StartupPath + @"UAssetAPI.dll") == false)
            {
                return true;
            }
            if (File.Exists(Application.StartupPath + @"WSMM.dll") == false)
            {
                return true;
            }
            if (File.Exists(Application.StartupPath + @"ZstdSharp.dll") == false)
            {
                return true;
            }
            return false;
        }

        private void CreateMissingFolders()
        {
            if (Directory.Exists(Application.StartupPath + @"DataTables") == false)
            {
                Directory.CreateDirectory(Application.StartupPath + @"DataTables");
            }
            if (Directory.Exists(Application.StartupPath + @"Mappings") == false)
            {
                Directory.CreateDirectory(Application.StartupPath + @"Mappings");
            }
            if (Directory.Exists(Application.StartupPath + @"Mods") == false)
            {
                Directory.CreateDirectory(Application.StartupPath + @"Mods");
            }
            if (Directory.Exists(Application.StartupPath + @"System") == false)
            {
                Directory.CreateDirectory(Application.StartupPath + @"System");
            }
        }

        private void LoadEdit_CloseButton_Click(object sender, EventArgs e)
        {
            LoadEdit_Panel.Hide();
        }

        private void LoadEdit_CloseButton_MouseEnter(object sender, EventArgs e)
        {
            LoadEdit_CloseButton.Image = Properties.Resources.Close_Icon_Hover;
        }

        private void LoadEdit_CloseButton_MouseLeave(object sender, EventArgs e)
        {
            LoadEdit_CloseButton.Image = Properties.Resources.Close_Icon;
        }

        private void Load_LoadEdit(string ModPath)
        {
            LoadEdit_Paks_CLB.Items.Clear();
            LoadEdit_AutoMod_CLB.Items.Clear();

            LoadEdit_ModName_Label.Text = Path.GetFileName(ModPath);

            var LE_Content = File.ReadAllLines(ModPath + @"\LoadEdit.dat");
            foreach (string line in LE_Content)
            {
                if (line.EndsWith(".pak"))
                {
                    LoadEdit_Paks_CLB.Items.Add(line, false);
                }
                else if (line.EndsWith(".txt"))
                {
                    LoadEdit_AutoMod_CLB.Items.Add(line, false);
                }
            }

            // Check if modified LoadEdit exists
            if (File.Exists(ModPath + @"\LoadEdit_Mod.dat"))
            {
                var LE_Mod_Content = File.ReadAllLines(ModPath + @"\LoadEdit_Mod.dat");
                foreach (string line in LE_Mod_Content)
                {
                    if (line.EndsWith(".pak"))
                    {
                        for (int i = 0; i <= (LoadEdit_Paks_CLB.Items.Count - 1); i++)
                        {
                            if (line.Trim() == LoadEdit_Paks_CLB.Items[i].ToString().Trim())
                            {
                                LoadEdit_Paks_CLB.SetItemChecked(i, true);
                            }
                        }
                    }
                    else if (line.EndsWith(".txt"))
                    {
                        for (int i = 0; i <= (LoadEdit_AutoMod_CLB.Items.Count - 1); i++)
                        {
                            if (line.Trim() == LoadEdit_AutoMod_CLB.Items[i].ToString().Trim())
                            {
                                LoadEdit_AutoMod_CLB.SetItemChecked(i, true);
                            }
                        }
                    }
                }
            }
            else
            {
                //Enable All
                for (int i = 0; i <= (LoadEdit_Paks_CLB.Items.Count - 1); i++)
                {
                    LoadEdit_Paks_CLB.SetItemChecked(i, true);
                }
                for (int i = 0; i <= (LoadEdit_AutoMod_CLB.Items.Count - 1); i++)
                {
                    LoadEdit_AutoMod_CLB.SetItemChecked(i, true);
                }
            }
        }

        private void LoadEdit_SaveButton_Click(object sender, EventArgs e)
        {
            if (LoadEdit_Paks_CLB.CheckedItems.Count != LoadEdit_Paks_CLB.Items.Count || LoadEdit_AutoMod_CLB.CheckedItems.Count != LoadEdit_AutoMod_CLB.Items.Count)
            {
                //Is modified
                string LoadEdit_String = string.Empty;
                foreach (string pak in LoadEdit_Paks_CLB.CheckedItems)
                {
                    LoadEdit_String += pak + "\n";
                }
                foreach (string AM in LoadEdit_AutoMod_CLB.CheckedItems)
                {
                    LoadEdit_String += AM + "\n";
                }
                LoadEdit_String = LoadEdit_String.Trim();

                File.WriteAllText(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + LoadEdit_ModName_Label.Text + @"\LoadEdit_Mod.dat", LoadEdit_String);
                Mod_ContainsLabel[SelectedModID].LinkColor = Color.PaleGreen;
                Mod_ContainsLabel[SelectedModID].VisitedLinkColor = Color.PaleGreen;
                Mod_ContainsLabel[SelectedModID].ActiveLinkColor = Color.Green;
                Mod_ContainsLabel[SelectedModID].Text = "| Paks: " + LoadEdit_Paks_CLB.CheckedItems.Count.ToString() + "(" + LoadEdit_Paks_CLB.Items.Count.ToString() + ") | AutoMod: " + LoadEdit_AutoMod_CLB.CheckedItems.Count.ToString() + "(" + LoadEdit_AutoMod_CLB.Items.Count.ToString() + ") |";
                LoadEdit_Panel.Hide();

                AddChange("Modified Mod Specific Pak/AutoMod: " + LoadEdit_ModName_Label.Text);
            }
            else
            {
                if (File.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + LoadEdit_ModName_Label.Text + @"\LoadEdit_Mod.dat"))
                {
                    File.Delete(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + LoadEdit_ModName_Label.Text + @"\LoadEdit_Mod.dat");
                }
                Mod_ContainsLabel[SelectedModID].LinkColor = System.Drawing.SystemColors.GradientActiveCaption;
                Mod_ContainsLabel[SelectedModID].VisitedLinkColor = System.Drawing.SystemColors.GradientActiveCaption;
                Mod_ContainsLabel[SelectedModID].ActiveLinkColor = System.Drawing.SystemColors.Highlight;
                Mod_ContainsLabel[SelectedModID].Text = "| Paks: " + LoadEdit_Paks_CLB.CheckedItems.Count.ToString() + " | AutoMod: " + LoadEdit_AutoMod_CLB.CheckedItems.Count.ToString() + " |";
                LoadEdit_Panel.Hide();
                AddChange("Modified Mod Specific Pak/AutoMod: " + LoadEdit_ModName_Label.Text);
            }
        }

        private void LaunchWL_Button_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(LoadedWLPath + @"\WildLifeC.exe", BS_LaunchParams.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("WildLifeC.exe not found in root...", "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void DT_Updater_DownloadButton_Click(object sender, EventArgs e)
        {
            DT_Updater_DownloadButton.Hide();
            DT_Updater_CloseButton.Hide();
            DTDownload_Progress.Show();
            DT_Updater_ProgressLabel.Show();
            Tutorial_0.Hide();
            DownloadDatatables(DTLink, DTVersion);
            SkippedDTs = false;
        }

        private void DT_Updater_CloseButton_Click(object sender, EventArgs e)
        {
            DT_Updater_Panel.Hide();
            ToggleButtons(true);
            if (!Directory.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion))
            {
                SkippedDTs = true;
            }
            LoadMods();
            LoadExternalMods();
            Tutorial_0.Hide();
        }

        private void DT_Updater_CloseButton_MouseEnter(object sender, EventArgs e)
        {
            DT_Updater_CloseButton.Image = Properties.Resources.Close_Icon_Hover;
        }

        private void DT_Updater_CloseButton_MouseLeave(object sender, EventArgs e)
        {
            DT_Updater_CloseButton.Image = Properties.Resources.Close_Icon;
        }

        private void CreateModPack_Button_Click(object sender, EventArgs e)
        {
            ModPackCreator ModPackCreator_Form = new ModPackCreator();
            ModPackCreator_Form.Show();
            ModPackCreator_Form.TransferInfo(LoadedWLPath, LoadedWLVersion, LoadedUEVersion);
        }

        private void ModPack_Close_Button_Click(object sender, EventArgs e)
        {
            ModPack_Panel.Hide();
        }

        private void ModPack_Close_Button_MouseEnter(object sender, EventArgs e)
        {
            ModPack_Close_Button.Image = Properties.Resources.Close_Icon_Hover;
        }

        private void ModPack_Close_Button_MouseLeave(object sender, EventArgs e)
        {
            ModPack_Close_Button.Image = Properties.Resources.Close_Icon;
        }

        private void LoadModPack()
        {
            ModPack_Panel.Show();
            ModPack_ModList_LB.Items.Clear();
            ModPack_SupVers_LB.Items.Clear();
            ModPack_KeepCurrent_RB.Checked = true;
            using (ZipArchive archive = ZipFile.OpenRead(ModPackPath))
            {
                foreach (ZipArchiveEntry entry in archive.Entries.Where(e => e.FullName == "Metadata.dat"))
                {
                    entry.ExtractToFile(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Temp\Metadata.dat", true);
                    break;
                }
            }
            string SupVers = string.Empty;
            string ModList = string.Empty;
            string[] MetaData = File.ReadAllLines(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Temp\Metadata.dat");
            foreach (string meta in MetaData)
            {
                if (meta.StartsWith("ModAuthor"))
                {
                    ModPack_Author_Label.Text = GetSlice(meta, "=", 1);
                }
                else if (meta.StartsWith("ModName"))
                {
                    ModPack_Name_Label.Text = GetSlice(meta, "=", 1);
                }
                else if (meta.StartsWith("ModDescription"))
                {
                    ModPack_Description_TB.Text = GetSlice(meta, "=", 1);
                    ModPack_Description_TB.Text = ModPack_Description_TB.Text.Replace("(nl)", "\r\n");
                }
                else if (meta.StartsWith("SupportedWLVersions"))
                {
                    SupVers = GetSlice(meta, "=", 1);
                }
                else if (meta.StartsWith("ModList"))
                {
                    ModList = GetSlice(meta, "=", 1);
                }
            }
            string[] SplitString = SupVers.Split(',');
            foreach (string vers in SplitString)
            {
                ModPack_SupVers_LB.Items.Add(vers);
            }
            SplitString = ModList.Split(',');
            foreach (string mod in SplitString)
            {
                ModPack_ModList_LB.Items.Add(mod);
            }
        }

        private void ModPack_Add_Button_Click(object sender, EventArgs e)
        {
            try
            {
                ToggleButtons(false);
                if (ModPack_DisableCurrent_RB.Checked == true)
                {
                    foreach (int EntryID in Mod_Entries)
                    {
                        Mod_EnabledCB[EntryID].Checked = false;
                    }
                }
                else if (ModPack_RemoveCurrent_RB.Checked == true)
                {
                    foreach (int EntryID in Mod_Entries)
                    {
                        //Remove the mod files
                        Directory.Delete(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Mod_NameLabel[EntryID].Text, true);
                        if (File.Exists(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Mod_NameLabel[EntryID].Text + ".wlmm"))
                        {
                            File.Delete(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\" + Mod_NameLabel[EntryID].Text + ".wlmm");
                        }

                        AddChange("Removed mod: " + Mod_NameLabel[EntryID].Text);

                        Mod_Icon[EntryID].Dispose();
                        Mod_NameLabel[EntryID].Dispose();
                        Mod_ErrorLabel[EntryID].Dispose();
                        Mod_VersionLabel[EntryID].Dispose();
                        Mod_SupportedVersionsLabel[EntryID].Dispose();
                        Mod_CharactersLabel[EntryID].Dispose();
                        Mod_ContainsLabel[EntryID].Dispose();
                        Mod_AuthorLabel[EntryID].Dispose();
                        Mod_RemoveButton[EntryID].Dispose();
                        Mod_ReloadButton[EntryID].Dispose();
                        Mod_EditButton[EntryID].Dispose();
                        Mod_LinkButton[EntryID].Dispose();
                        Mod_EnabledCB[EntryID].Dispose();
                        Mod_Panel[EntryID].Dispose();
                        Mod_WLMMPath[EntryID] = string.Empty;
                        Mod_Categories[EntryID] = string.Empty;
                    }
                    Mod_Entries.Clear();
                    Mod_CurrentEntryID = 0;

                    //Clear Cats
                    foreach (int EntryID in Cat_Entries)
                    {
                        Cat_Button[EntryID].Dispose();
                        if (Cat_Flow[EntryID] != null)
                        {
                            Cat_Flow[EntryID].Dispose();
                        }
                    }
                    Cat_Entries.Clear();
                    Cat_CurrentEntryID = 0;
                }

                ZipFile.ExtractToDirectory(ModPackPath, Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded");
                File.Delete(Application.StartupPath + @"Mods\" + LoadedWLVersion + @"\Loaded\Metadata.dat");

                ToggleButtons(true);
                ModPack_Panel.Hide();
                LoadMods();
                LoadExternalMods();
                MessageBox.Show("Mod Pack added successfully.", "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding modpack.\nEx: " + ex.Message.ToString(), "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MM_CloseButton_Click(object sender, EventArgs e)
        {
            MM_Panel.Hide();
        }

        private void MM_CloseButton_MouseEnter(object sender, EventArgs e)
        {
            MM_CloseButton.Image = Properties.Resources.Close_Icon_Hover;
        }

        private void MM_CloseButton_MouseLeave(object sender, EventArgs e)
        {
            MM_CloseButton.Image = Properties.Resources.Close_Icon;
        }

        private void InstallDatatables(string filename, string version)
        {
            ZipFile.ExtractToDirectory(filename, Application.StartupPath, true);
            File.WriteAllText(Path.Combine(Application.StartupPath, "DataTables", LoadedWLVersion, "Version.dat"), version);

            try
            {
                Directory.Delete(Path.Combine(Application.StartupPath, "Temp"), true);
            }
            catch
            {

            }

            DT_Updater_Panel.Hide();
            DT_Updater_CloseButton.Enabled = true;
            DTDownload_Progress.Value = 0;
            DT_Updater_DownloadButton.Show();
            DT_Updater_CloseButton.Show();
            DTDownload_Progress.Hide();
            DT_Updater_ProgressLabel.Hide();
            DT_Updater_DownloadsLabel.Text = "Downloaded many times";

            DT_Updater_DownloadButton.Enabled = false;
            DTUpdateCooldown.Start();

            IncrementDownloadAmount("DT_" + LoadedWLVersion);

            MessageBox.Show("DataTables updated!", "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (LoadedWLVersion != string.Empty)
            {
                ToggleButtons(true);
            }
            else
            {
                ToggleButtons(false);
                LoadGame_Button.Enabled = true;
            }
            LoadDataTables();
            LoadMappings();

            LoadMods();
            LoadExternalMods();
        }

        private void BuildSettingsDTUpdater_Button_Click(object sender, EventArgs e)
        {
            GetDTDownloadAmount("DT_" + LoadedWLVersion);

            string CurrentDTVersion = "None";
            string LatestDTVersion = "None";

            if (File.Exists(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\Version.dat"))
            {
                CurrentDTVersion = File.ReadAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\Version.dat");
            }
            if (File.Exists(Application.StartupPath + @"System\SupportedVersions.ini"))
            {
                LatestDTVersion = GetVersionInfo(LoadedWLVersion, "DataTableVersion");
                DTLink = GetVersionInfo(LoadedWLVersion, "DataTableURL");
                DTVersion = LatestDTVersion;
            }
            if (CurrentDTVersion != LatestDTVersion)
            {
                GetDTDownloadAmount("DT_" + LoadedWLVersion);
                ToggleButtons(false);
                DT_Updater_Panel.Show();
                DT_Updater_Panel.BringToFront();
                DT_Updater_VersionLabel.Text = CurrentDTVersion + " > " + LatestDTVersion;
                DT_Updater_DownloadButton.Enabled = true;
            }
            else
            {
                DT_Updater_Header.Text = "You are up to date.";
                DT_Updater_VersionLabel.Text = CurrentDTVersion + " = " + LatestDTVersion;
                DT_Updater_DownloadButton.Enabled = false;
            }

            DT_Updater_Panel.Show();
            DT_Updater_Panel.BringToFront();

            if (TutorialEnabled == true)
            {
                Tutorial_0.Show();
                Tutorial_0.BringToFront();
                Tutorial_1.Hide();
            }
        }

        private void DTUpdateCooldown_Tick(object sender, EventArgs e)
        {
            DT_Updater_DownloadButton.Enabled = true;
        }

        private void DisableTutorial_1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            TutorialEnabled = false;
            Tutorial_1.Hide();
        }

        private void DisableTutorial_2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            TutorialEnabled = false;
            Tutorial_2.Hide();
        }

        private void DisableTutorial_3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            TutorialEnabled = false;
            Tutorial_3.Hide();
        }

        private void DisableTutorial_0_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            TutorialEnabled = false;
            Tutorial_0.Hide();
        }

        public static string DecompressString(string compressedString)
        {
            byte[] decompressedBytes;

            var compressedStream = new MemoryStream(Convert.FromBase64String(compressedString));

            using (var decompressorStream = new DeflateStream(compressedStream, CompressionMode.Decompress))
            {
                using (var decompressedStream = new MemoryStream())
                {
                    decompressorStream.CopyTo(decompressedStream);

                    decompressedBytes = decompressedStream.ToArray();
                }
            }

            return Encoding.UTF8.GetString(decompressedBytes);
        }

        private async void GetMarketplaceMods()
        {
            if (MarketplaceMods.Count == 0)
            {
                try
                {
                    string VersionInfo = "";
                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.UserAgent.ParseAdd("WildLifeModManager");
                        HttpResponseMessage response = await client.GetAsync("https://gist.githubusercontent.com/Lucky-ImF/cb6aa813b89cb5f73708a487968efeac/raw/WLMM_Marketplace_Data.txt");
                        response.EnsureSuccessStatusCode();
                        VersionInfo = await response.Content.ReadAsStringAsync();
                    }
                    string Decompressed_MP_Data = DecompressString(VersionInfo);

                    string[] TempArray = Decompressed_MP_Data.Split('\r');
                    foreach (string temp in TempArray)
                    {
                        MarketplaceMods.Add(temp.Trim('\n'));
                        CheckModUpdate(temp.Trim('\n'));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "WLMM Marketplace Error");
                }
            }
            else
            {
                foreach (string mod in MarketplaceMods)
                {
                    CheckModUpdate(mod);
                }
            }
        }

        private void CheckModUpdate(string ModString)
        {
            string ModName = string.Empty;
            string ModAuthor = string.Empty;
            string ModVersion = string.Empty;
            string SupportedVersions = string.Empty;
            string ModURL = string.Empty;
            string ModIcon = string.Empty;
            string ModSize = string.Empty;
            string Category = string.Empty;
            string LastUpdate = string.Empty;
            string ModDescription = string.Empty;
            string ModDownloadLink = string.Empty;
            string ModScreenshots = string.Empty;

            //Read MetaData
            string[] MetaData = ModString.Split(",");
            foreach (string meta in MetaData)
            {
                if (meta.StartsWith("ModAuthor"))
                {
                    ModAuthor = meta.Replace(GetSlice(meta, ":", 0) + ":", "");
                }
                else if (meta.StartsWith("ModVersion"))
                {
                    ModVersion = meta.Replace(GetSlice(meta, ":", 0) + ":", "");
                }
                else if (meta.StartsWith("SupportedVersions"))
                {
                    SupportedVersions = meta.Replace(GetSlice(meta, ":", 0) + ":", "");
                    SupportedVersions = SupportedVersions.Replace("*", ", ");
                }
                else if (meta.StartsWith("ModLink"))
                {
                    ModURL = meta.Replace(GetSlice(meta, ":", 0) + ":", "");
                }
                else if (meta.StartsWith("ModName"))
                {
                    ModName = meta.Replace(GetSlice(meta, ":", 0) + ":", "");
                }
                else if (meta.StartsWith("ModSize"))
                {
                    ModSize = meta.Replace(GetSlice(meta, ":", 0) + ":", "");
                }
                else if (meta.StartsWith("ModIcon"))
                {
                    ModIcon = meta.Replace(GetSlice(meta, ":", 0) + ":", "");
                }
                else if (meta.StartsWith("Category"))
                {
                    Category = meta.Replace(GetSlice(meta, ":", 0) + ":", "");
                }
                else if (meta.StartsWith("LastUpdate"))
                {
                    LastUpdate = meta.Replace(GetSlice(meta, ":", 0) + ":", "");
                }
                else if (meta.StartsWith("ModDescription"))
                {
                    ModDescription = meta.Replace(GetSlice(meta, ":", 0) + ":", "");
                }
                else if (meta.StartsWith("DownloadLink"))
                {
                    ModDownloadLink = meta.Replace(GetSlice(meta, ":", 0) + ":", "");
                }
                else if (meta.StartsWith("Screenshots"))
                {
                    ModScreenshots = meta.Replace(GetSlice(meta, ":", 0) + ":", "");
                }
            }

            // Check if this mod is in active mods
            string ActiveModVersion = GetActiveModByName(ModName);
            if (ActiveModVersion != ModVersion && ActiveModVersion != string.Empty)
            {
                foreach (int ModID in Mod_Entries)
                {
                    if (ModName == Mod_NameLabel[ModID].Text && Mod_ErrorLabel[ModID].Text == "")
                    {
                        Mod_ErrorLabel[ModID].Text = "Update available!";
                        Mod_ErrorLabel[ModID].ForeColor = Color.ForestGreen;
                        Mod_ErrorLabel[ModID].Visible = true;
                        Mod_ErrorLabel[ModID].BringToFront();
                        Graphics g = CreateGraphics();
                        SizeF LabelSize = g.MeasureString(Mod_ErrorLabel[ModID].Text, Mod_ErrorLabel[ModID].Font);
                        Mod_ErrorLabel[ModID].Location = new Point(Mod_VersionLabel[ModID].Left - ((int)LabelSize.Width) - 5, 11);
                    }
                }
            }
        }

        private void BS_BaseGameSandboxPropsFile_SelectedValueChanged(object sender, EventArgs e)
        {
            if (StartingUp == false)
            {
                SaveBuildSettings();
            }
        }

        private bool IsFileLocked(FileInfo file)
        {
            FileStream stream = null;

            try
            {
                stream = file.Open(FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException)
            {
                return true;
            }
            finally
            {
                if (stream != null)
                    stream.Close();
            }

            //file is not locked
            return false;
        }

        private void BuildManager_Close_Click(object sender, EventArgs e)
        {
            BuildManager_Panel.Hide();
            BuildManager_BuildList.Items.Clear();
            BuildManager_ModsLB.Text = "0 Files - 0 MB";
            BuildManager_DTsLB.Text = "0 Files - 0 MB";
            BuildManager_BuildSettingsLB.Text = "No";
        }

        private void BuildManager_Close_MouseEnter(object sender, EventArgs e)
        {
            BuildManager_Close.Image = Properties.Resources.Close_Icon_Hover;
        }

        private void BuildManager_Close_MouseLeave(object sender, EventArgs e)
        {
            BuildManager_Close.Image = Properties.Resources.Close_Icon;
        }

        private void BuildSettingsBuildManager_Button_Click(object sender, EventArgs e)
        {
            BuildManager_Panel.Show();

            BuildManager_LoadBuilds();

            BuildManager_BuildList.SelectedIndex = BuildManager_BuildList.FindStringExact(LoadedWLVersion);
        }

        private void BuildManager_LoadBuilds()
        {
            BuildManager_BuildList.Items.Clear();
            BuildManager_ModsLB.Text = "0 Files - 0 MB";
            BuildManager_DTsLB.Text = "0 Files - 0 MB";
            BuildManager_BuildSettingsLB.Text = "No";

            string[] Mods = Directory.GetDirectories(Application.StartupPath + @"Mods");
            foreach (var mod in Mods)
            {
                BuildManager_BuildList.Items.Add(Path.GetFileName(mod));
            }
            string[] Dts = Directory.GetDirectories(Application.StartupPath + @"DataTables");
            foreach (var dt in Dts)
            {
                if (!BuildManager_BuildList.Items.Contains(Path.GetFileName(dt)))
                {
                    BuildManager_BuildList.Items.Add(Path.GetFileName(dt));
                }
            }
            string[] Bss = Directory.GetFiles(Application.StartupPath + @"System");
            foreach (var bs in Bss)
            {
                if (bs.EndsWith("_BuildSettings.ini") == false) { continue; }
                if (!BuildManager_BuildList.Items.Contains(Path.GetFileName(bs).Replace("_BuildSettings.ini", "")))
                {
                    BuildManager_BuildList.Items.Add(Path.GetFileName(bs).Replace("_BuildSettings.ini", ""));
                }
            }
        }

        private void ProcessDirectory(DirectoryInfo dir, ref int count, ref long size)
        {
            try
            {
                foreach (FileInfo file in dir.EnumerateFiles())
                {
                    count++;
                    size += file.Length;
                }
            }
            catch (Exception)
            {

            }

            try
            {
                foreach (DirectoryInfo subDir in dir.EnumerateDirectories())
                {
                    ProcessDirectory(subDir, ref count, ref size);
                }
            }
            catch (Exception)
            {

            }

        }

        private string FormatBytes(long bytes)
        {
            string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
            int counter = 0;
            decimal number = (decimal)bytes;

            while (Math.Round(number / 1024) >= 1)
            {
                number = number / 1024;
                counter++;
            }
            return string.Format("{0:n1} {1}", number, suffixes[counter]);
        }

        private void BuildManager_SessionDelete_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to reset the current session and restart?", "Reset Session?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SaveSessionOnExit = false;
                if (File.Exists(Application.StartupPath + @"System\Session.dat"))
                {
                    File.Delete(Application.StartupPath + @"System\Session.dat");
                }
                Application.Restart();
            }
        }

        private void BuildManager_BuildList_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ModCount = 0;
            long ModSize = 0;
            int DTCount = 0;
            long DTSize = 0;
            if (BuildManager_BuildList.SelectedIndex == -1)
            {
                return;
            }
            ProcessDirectory(new DirectoryInfo(Application.StartupPath + @"Mods\" + BuildManager_BuildList.SelectedItem.ToString()), ref ModCount, ref ModSize);
            ProcessDirectory(new DirectoryInfo(Application.StartupPath + @"DataTables\" + BuildManager_BuildList.SelectedItem.ToString()), ref DTCount, ref DTSize);
            BuildManager_ModsLB.Text = ModCount.ToString() + " Files - " + FormatBytes(ModSize);
            BuildManager_DTsLB.Text = DTCount.ToString() + " Files - " + FormatBytes(DTSize);
            if (File.Exists(Application.StartupPath + @"System\" + BuildManager_BuildList.SelectedItem.ToString() + "_BuildSettings.ini"))
            {
                BuildManager_BuildSettingsLB.Text = "Yes";
            }
            else
            {
                BuildManager_BuildSettingsLB.Text = "No";
            }
        }

        private void BuildManager_ModsLB_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("explorer.exe", Application.StartupPath + @"Mods\" + LoadedWLVersion);
        }

        private void BuildManager_DTsLB_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("explorer.exe", Application.StartupPath + @"DataTables\" + LoadedWLVersion);
        }

        private void BuildManager_BuildSettingsLB_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("explorer.exe", Application.StartupPath + @"System");
        }

        private void BuildManager_ModsDelete_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete all Mods for '" + BuildManager_BuildList.SelectedItem.ToString() + "'?", "Delete All Mods?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string SelectedBuild = BuildManager_BuildList.SelectedItem.ToString();
                if (Directory.Exists(Application.StartupPath + @"Mods\" + SelectedBuild))
                {
                    Directory.Delete(Application.StartupPath + @"Mods\" + SelectedBuild, true);
                }

                BuildManager_LoadBuilds();

                BuildManager_BuildList.SelectedIndex = BuildManager_BuildList.FindStringExact(SelectedBuild);
            }
        }

        private void BuildManager_DTsDelete_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete all DataTables for '" + BuildManager_BuildList.SelectedItem.ToString() + "'?", "Delete All DataTables?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string SelectedBuild = BuildManager_BuildList.SelectedItem.ToString();
                if (Directory.Exists(Application.StartupPath + @"DataTables\" + SelectedBuild))
                {
                    Directory.Delete(Application.StartupPath + @"DataTables\" + SelectedBuild, true);
                }
                if (SelectedBuild == LoadedWLVersion)
                {
                    BuildManager_Panel.Hide();
                    LoadDataTables();
                    SkippedDTs = true;
                    LoadMods();
                    LoadExternalMods();
                }
                BuildManager_LoadBuilds();

                BuildManager_BuildList.SelectedIndex = BuildManager_BuildList.FindStringExact(SelectedBuild);
            }
        }

        private void BuildManager_BuildSettingsDelete_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete the Build Settings for '" + BuildManager_BuildList.SelectedItem.ToString() + "'?", "Delete Build Settings?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string SelectedBuild = BuildManager_BuildList.SelectedItem.ToString();
                if (File.Exists(Application.StartupPath + @"System\" + SelectedBuild + "_BuildSettings.ini"))
                {
                    File.Delete(Application.StartupPath + @"System\" + SelectedBuild + "_BuildSettings.ini");
                }
                if (SelectedBuild == LoadedWLVersion)
                {
                    LoadBuildSettings();
                }
                BuildManager_LoadBuilds();

                BuildManager_BuildList.SelectedIndex = BuildManager_BuildList.FindStringExact(SelectedBuild);
            }
        }

        private void BuildManager_Delete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete EVERYTHING for '" + BuildManager_BuildList.SelectedItem.ToString() + "'?", "Delete Everything?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string SelectedBuild = BuildManager_BuildList.SelectedItem.ToString();
                if (Directory.Exists(Application.StartupPath + @"Mods\" + SelectedBuild))
                {
                    Directory.Delete(Application.StartupPath + @"Mods\" + SelectedBuild, true);
                }
                if (Directory.Exists(Application.StartupPath + @"DataTables\" + SelectedBuild))
                {
                    Directory.Delete(Application.StartupPath + @"DataTables\" + SelectedBuild, true);
                }
                if (File.Exists(Application.StartupPath + @"System\" + SelectedBuild + "_BuildSettings.ini"))
                {
                    File.Delete(Application.StartupPath + @"System\" + SelectedBuild + "_BuildSettings.ini");
                }
                if (SelectedBuild == LoadedWLVersion)
                {
                    SaveSessionOnExit = false;
                    if (File.Exists(Application.StartupPath + @"System\Session.dat"))
                    {
                        File.Delete(Application.StartupPath + @"System\Session.dat");
                    }
                    Application.Restart();
                }
                BuildManager_BuildList.Items.Remove(SelectedBuild);

                BuildManager_BuildList.SelectedIndex = BuildManager_BuildList.FindStringExact(LoadedWLVersion);
            }
        }

        private void Changes_Close_Click(object sender, EventArgs e)
        {
            ChangesPanel.Hide();
        }

        private void Changes_Close_MouseEnter(object sender, EventArgs e)
        {
            Changes_Close.Image = Properties.Resources.Close_Icon_Hover;
        }

        private void Changes_Close_MouseLeave(object sender, EventArgs e)
        {
            Changes_Close.Image = Properties.Resources.Close_Icon;
        }

        private void ChangesMade_Label_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (ChangesPanel.Visible == true)
            {
                ChangesPanel.Hide();
            }
            else
            {
                ChangesPanel.Show();
            }
        }

        private void BS_BaseGameTattooFile_SelectedValueChanged(object sender, EventArgs e)
        {
            if (StartingUp == false)
            {
                SaveBuildSettings();
            }
        }

        private void DisableIntroMovies_CheckedChanged(object sender, EventArgs e)
        {
            MoviesDisabled = DisableIntroMovies.Checked;
            ToggleIntroMovies(DisableIntroMovies.Checked);
        }

        private void ToggleIntroMovies(bool toggle)
        {
            bool IncludeInChanges = false;
            if (toggle == true)
            {
                if (File.Exists(LoadedWLPath + @"\WildLifeC\Content\Movies\cvn-splash.mp4") == true)
                {
                    File.Move(LoadedWLPath + @"\WildLifeC\Content\Movies\cvn-splash.mp4", LoadedWLPath + @"\WildLifeC\Content\Movies\cvn-splash.mp4_DISABLED");
                    IncludeInChanges = true;
                }
                if (File.Exists(LoadedWLPath + @"\WildLifeC\Content\Movies\UE_moving_logo_v04_4k.mp4") == true)
                {
                    File.Move(LoadedWLPath + @"\WildLifeC\Content\Movies\UE_moving_logo_v04_4k.mp4", LoadedWLPath + @"\WildLifeC\Content\Movies\UE_moving_logo_v04_4k.mp4_DISABLED");
                    IncludeInChanges = true;
                }
                if (File.Exists(LoadedWLPath + @"\WildLifeC\Content\Movies\Kiiroo-Splash.mp4") == true)
                {
                    File.Move(LoadedWLPath + @"\WildLifeC\Content\Movies\Kiiroo-Splash.mp4", LoadedWLPath + @"\WildLifeC\Content\Movies\Kiiroo-Splash.mp4_DISABLED");
                    IncludeInChanges = true;
                }
                if (IncludeInChanges == true)
                {
                    AddChange("Disabled intro movies.");
                }
            }
            else
            {
                if (File.Exists(LoadedWLPath + @"\WildLifeC\Content\Movies\cvn-splash.mp4_DISABLED") == true)
                {
                    File.Move(LoadedWLPath + @"\WildLifeC\Content\Movies\cvn-splash.mp4_DISABLED", LoadedWLPath + @"\WildLifeC\Content\Movies\cvn-splash.mp4");
                    IncludeInChanges = true;
                }
                if (File.Exists(LoadedWLPath + @"\WildLifeC\Content\Movies\UE_moving_logo_v04_4k.mp4_DISABLED") == true)
                {
                    File.Move(LoadedWLPath + @"\WildLifeC\Content\Movies\UE_moving_logo_v04_4k.mp4_DISABLED", LoadedWLPath + @"\WildLifeC\Content\Movies\UE_moving_logo_v04_4k.mp4");
                    IncludeInChanges = true;
                }
                if (File.Exists(LoadedWLPath + @"\WildLifeC\Content\Movies\Kiiroo-Splash.mp4_DISABLED") == true)
                {
                    File.Move(LoadedWLPath + @"\WildLifeC\Content\Movies\Kiiroo-Splash.mp4_DISABLED", LoadedWLPath + @"\WildLifeC\Content\Movies\Kiiroo-Splash.mp4");
                    IncludeInChanges = true;
                }
                if (IncludeInChanges == true)
                {
                    AddChange("Enabled intro movies.");
                }
            }
        }

        private void BS_WriteDebugFiles_CheckedChanged(object sender, EventArgs e)
        {
            if (StartingUp == false)
            {
                WriteDebugFiles = BS_WriteDebugFiles.Checked;
                SaveBuildSettings();
            }
        }

        private void LoadExternalMods()
        {
            if (Directory.Exists(Application.StartupPath + @"System\External"))
            {
                foreach (string file in Directory.EnumerateFiles(Application.StartupPath + @"System\External", "*.txt"))
                {
                    //AppName: My Cool App
                    //ModLoadPath: C:/CoolApp/Mods
                    //PakWhitelist: App*Cool*MyMod
                    //Enabled: True/False
                    string AppName = string.Empty;
                    string ModLoadPath = string.Empty;
                    string PakWL = string.Empty;
                    string Enabled = "True";
                    int ModCount = 0;
                    foreach (string line in File.ReadLines(file))
                    {
                        if (GetSlice(line, ":", 0) == "AppName")
                        {
                            AppName = GetSlice(line, ":", 1).Trim();
                        }
                        else if (GetSlice(line, ":", 0) == "ModLoadPath")
                        {
                            ModLoadPath = line.Replace("ModLoadPath:", "").Trim();
                        }
                        else if (GetSlice(line, ":", 0) == "PakWhitelist")
                        {
                            PakWL = GetSlice(line, ":", 1).Trim();
                        }
                        else if (GetSlice(line, ":", 0) == "Enabled")
                        {
                            Enabled = GetSlice(line, ":", 1).Trim();
                        }
                    }

                    if (Enabled != "True")
                    {
                        continue;
                    }

                    if (Directory.Exists(ModLoadPath))
                    {
                        ModCount = Directory.EnumerateFiles(ModLoadPath, "*.wlmm").Count();
                    }

                    Cat_Button[Cat_CurrentEntryID] = new System.Windows.Forms.Button();
                    Cat_Button[Cat_CurrentEntryID].Text = "[External] " + AppName + ": " + ModCount.ToString();
                    Cat_Button[Cat_CurrentEntryID].BackColor = Color.FromArgb(75, 68, 138);
                    Cat_Button[Cat_CurrentEntryID].FlatStyle = FlatStyle.Flat;
                    Cat_Button[Cat_CurrentEntryID].Size = new System.Drawing.Size(ModFlow_Panel.Width - SystemInformation.VerticalScrollBarWidth - ModFlow_Panel.Margin.Right * 3, ModFlow_Panel.ClientSize.Height / 16);
                    Cat_Button[Cat_CurrentEntryID].ForeColor = SystemColors.ActiveCaption;
                    Cat_Button[Cat_CurrentEntryID].Font = new Font(Cat_Button[Cat_CurrentEntryID].Font.FontFamily, 14, FontStyle.Bold);
                    Cat_Button[Cat_CurrentEntryID].Tag = ModLoadPath;
                    Cat_Button[Cat_CurrentEntryID].Click += Cat_Button_ExternalClick;

                    ModFlow_Panel.Invoke((System.Windows.Forms.MethodInvoker)delegate
                    {
                        ModFlow_Panel.Controls.Add(Cat_Button[Cat_CurrentEntryID]);
                    });

                    Cat_Entries.Add(Cat_CurrentEntryID);
                    Cat_CurrentEntryID++;

                    ExternalMods.Add(AppName);
                    ExternalModsPaths[AppName] = ModLoadPath;
                    if (PakWL != string.Empty)
                    {
                        ExternalModsWLs[AppName] = PakWL;
                        string[] PakWLArray = PakWL.Split('*');
                        foreach (string pak in PakWLArray)
                        {
                            ManagePakWhitelist("Add", pak);
                        }
                    }
                }
            }
        }

        private void Cat_Button_ExternalClick(object sender, EventArgs e)
        {
            System.Windows.Forms.Button Casted = sender as System.Windows.Forms.Button;
            string ModPath = Casted.Tag.ToString();

            Process.Start("explorer.exe", ModPath);
        }

        private void ManagePakWhitelist(string Opt, string Name)
        {
            if (Opt == "Add")
            {
                if (PakWhitelist.Contains(Name) == false)
                {
                    PakWhitelist.Add(Name);
                }
            }
            else if (Opt == "Remove")
            {
                if (PakWhitelist.Contains(Name) == true)
                {
                    PakWhitelist.Remove(Name);
                }
            }
        }

        private void BuildSettingsGenerateSexVarReplace_Button_Click(object sender, EventArgs e)
        {
            try
            {
                string NewJSON = "";
                string State = "";
                string PackageName = "";
                string AssetName = "";
                StringBuilder stringBuilder = new StringBuilder();

                var logFile = File.ReadAllLines(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\" + BS_BaseClothesOutfitFile.Text);
                var logList = new List<string>(logFile);
                //StreamReader sr = new StreamReader(SexVarPath.Text);

                foreach (string line in logList)
                {
                    string ModifiedLine = line;
                    if (State == "")
                    {
                        if (line.Contains("Name") && line.Contains("Meshes"))
                        {
                            // Found Meshes
                            State = "FindPackage";
                        }
                    }
                    else if (State == "FindPackage")
                    {
                        if (line.Contains("PackageName"))
                        {
                            // Found PackageName
                            PackageName = line;
                            State = "FindAsset";
                        }
                    }
                    else if (State == "FindAsset")
                    {
                        if (line.Contains("AssetName"))
                        {
                            // Found AssetName
                            AssetName = line;
                            State = "FindPackageSex";
                        }
                    }
                    else if (State == "FindPackageSex")
                    {
                        if (line.Contains("PackageName"))
                        {
                            // Found PackageName
                            ModifiedLine = PackageName;
                            State = "FindAssetSex";
                        }
                    }
                    else if (State == "FindAssetSex")
                    {
                        if (line.Contains("AssetName"))
                        {
                            // Found AssetName
                            ModifiedLine = AssetName;
                            State = "";
                        }
                    }

                    stringBuilder.AppendLine(ModifiedLine);
                }

                File.WriteAllText(Application.StartupPath + @"DataTables\" + LoadedWLVersion + @"\DT_ClothesOutfit_SexVarReplaced.json", stringBuilder.ToString());
                LoadDataTables();
                MessageBox.Show("Datatable Generated Successfully!", "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed generating datatable. \nError:\n" + ex.Message, "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DLSS5_Close_Button_MouseEnter(object sender, EventArgs e)
        {
            DLSS5_Close_Button.Image = Properties.Resources.Close_Icon_Hover;
        }

        private void DLSS5_Close_Button_MouseLeave(object sender, EventArgs e)
        {
            DLSS5_Close_Button.Image = Properties.Resources.Close_Icon;
        }

        private void DLSS5_Close_Button_Click(object sender, EventArgs e)
        {
            DLSS5_Panel.Visible = false;
        }

        private async void BuildSettingsDLSS5_Button_Click(object sender, EventArgs e)
        {
            DLSS5_Panel.Visible = true;

            //Get new download amounts
            if (DLSS5_BaseFilesLatest.Text.Contains("⇩") == false)
            {
                DLSS5_BaseFilesDLS = await Generic_GetDownloadAmount("DLSS5_BaseFiles_" + DLSS5_BaseFilesLatestVersion);
                DLSS5_BaseFilesDLSize = await GetDownloadSize(DLSS5_BaseFilesURL);
                DLSS5_BaseFilesLatest.Text = DLSS5_BaseFilesLatestVersion + " (" + DLSS5_BaseFilesDLSize + " ⇩" + DLSS5_BaseFilesDLS + ")";
            }
            if (DLSS5_AddonLatest.Text.Contains("⇩") == false)
            {
                DLSS5_AddonDLS = await Generic_GetDownloadAmount("DLSS5_Addon_" + DLSS5_AddonLatestVersion);
                DLSS5_AddonDLSize = await GetDownloadSize(DLSS5_AddonURL);
                DLSS5_AddonLatest.Text = DLSS5_AddonLatestVersion + " (" + DLSS5_AddonDLSize + " ⇩" + DLSS5_AddonDLS + ")";
            }

            // Check if DLSS5 is installed
            if (CheckDLSS5BaseFilesInstalled() == true)
            {
                DLSS5_BaseFilesStatus.Text = File.ReadAllText(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dlss5_BaseVersion.txt");
            }
            else
            {
                DLSS5_BaseFilesStatus.Text = "No";
                DLSS5_BaseFilesStatus.ForeColor = Color.White;
            }

            if (CheckDLSS5AddonInstalled() == true)
            {
                DLSS5_AddonStatus.Text = File.ReadAllText(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dlss5_AddonVersion.txt");
            }
            else
            {
                DLSS5_AddonStatus.Text = "No";
            }

            if (DLSS5_AddonStatus.Text != "No" && DLSS5_BaseFilesStatus.Text != "No")
            {
                DLSS5_InstallButton.Text = "Uninstall";
                DLSS5_Enabled_CB.Show();
                DLSS5_Enabled_CB.Checked = isDLSS5Enabled();
            }
            else if (DLSS5_AddonStatus.Text == "No" && DLSS5_BaseFilesStatus.Text != "No" || DLSS5_AddonStatus.Text != "No" && DLSS5_BaseFilesStatus.Text == "No")
            {
                DLSS5_InstallButton.Text = "Repair";
                DLSS5_Enabled_CB.Hide();
            }
            else
            {
                DLSS5_InstallButton.Text = "Install";
                DLSS5_Enabled_CB.Hide();
            }

            // Check if updates are available
            if (DLSS5_BaseFilesStatus.Text != "No" && DLSS5_BaseFilesStatus.Text != DLSS5_BaseFilesLatestVersion)
            {
                DLSS5_BaseFilesLatest.ForeColor = Color.Lime;
                DLSS5_BaseFilesUpdate.Show();
            }
            else
            {
                DLSS5_BaseFilesLatest.ForeColor = Color.White;
                DLSS5_BaseFilesUpdate.Hide();
            }
            if (DLSS5_AddonStatus.Text != "No" && DLSS5_AddonStatus.Text != DLSS5_AddonLatestVersion)
            {
                DLSS5_AddonLatest.ForeColor = Color.Lime;
                DLSS5_AddonUpdate.Show();
            }
            else
            {
                DLSS5_AddonLatest.ForeColor = Color.White;
                DLSS5_AddonUpdate.Hide();
            }
        }

        private bool CheckDLSS5BaseFilesInstalled()
        {
            if (File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dll") && File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\sl.dlss.dll") && File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\nvngx_dlssnr.dll") && File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dlss5_BaseVersion.txt"))
            {
                return true;
            }
            else if (File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dllx") && File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\sl.dlss.dll") && File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\nvngx_dlssnr.dll") && File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dlss5_BaseVersion.txt"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool CheckDLSS5AddonInstalled()
        {
            if (File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\renodx-dlss5.addon64") && File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dlss5_AddonVersion.txt"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool isDLSS5Enabled()
        {
            if (File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dll"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void DLSS5_ReShadeLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("explorer", "https://reshade.me/");
        }

        private void DLSS5_NVIDIASLLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("explorer", "https://github.com/NVIDIA-RTX/Streamline");
        }

        private void DLSS5_AddonDevLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("explorer", DLSS5_AddonDevLink.Tag.ToString());
        }

        private async void DLSS5_InstallButton_Click(object sender, EventArgs e)
        {
            if (DLSS5_InstallButton.Text == "Install")
            {
                await DLSS5_InstallDLSS5();
            }
            else if (DLSS5_InstallButton.Text == "Repair")
            {
                await DLSS5_RepairDLSS5();
            }
            else if (DLSS5_InstallButton.Text == "Uninstall")
            {
                DLSS5_UninstallDLSS5();
            }
        }

        private async void DLSS5_BaseFilesUpdate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DLSS5_BaseFilesUpdate.Hide();
            DLSS5_InstallButton.Hide();
            DLSS5_Enabled_CB.Hide();
            DLSS5_ProgressBar.Show();
            DLSS5_ProgressBar.Value = 0;
            await DLSS5_InstallBaseFiles();
            DLSS5_InstallButton.Show();
            DLSS5_ProgressBar.Hide();
            DLSS5_BaseFilesLatest.ForeColor = Color.White;
            if (CheckDLSS5AddonInstalled() == true)
            {
                DLSS5_Enabled_CB.Show();
            }
        }

        private async void DLSS5_AddonUpdate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DLSS5_AddonUpdate.Hide();
            DLSS5_InstallButton.Hide();
            DLSS5_Enabled_CB.Hide();
            DLSS5_ProgressBar.Show();
            DLSS5_ProgressBar.Value = 0;
            await DLSS5_InstallAddon();
            DLSS5_InstallButton.Show();
            DLSS5_ProgressBar.Hide();
            DLSS5_AddonLatest.ForeColor = Color.White;
            if (CheckDLSS5BaseFilesInstalled() == true)
            {
                DLSS5_Enabled_CB.Show();
            }
        }

        private async Task DLSS5_InstallDLSS5()
        {
            DLSS5_InstallButton.Hide();
            DLSS5_ProgressBar.Show();
            DLSS5_ProgressBar.Value = 0;
            if (DLSS5_BaseFilesStatus.Text == "No")
            {
                // Install Base Files
                await DLSS5_InstallBaseFiles();
            }
            if (DLSS5_AddonStatus.Text == "No")
            {
                // Install Addon
                await DLSS5_InstallAddon();
            }
            DLSS5_InstallButton.Show();
            DLSS5_Enabled_CB.Show();
            DLSS5_Enabled_CB.Checked = true;
            DLSS5_InstallButton.Text = "Uninstall";
            DLSS5_ProgressBar.Hide();
        }

        private async Task DLSS5_RepairDLSS5()
        {
            DLSS5_InstallButton.Hide();
            DLSS5_Enabled_CB.Hide();
            DLSS5_ProgressBar.Show();
            DLSS5_ProgressBar.Value = 0;
            if (DLSS5_BaseFilesStatus.Text == "No")
            {
                // Install Base Files
                await DLSS5_InstallBaseFiles();
            }
            if (DLSS5_AddonStatus.Text == "No")
            {
                // Install Addon
                await DLSS5_InstallAddon();
            }
            DLSS5_InstallButton.Show();
            DLSS5_Enabled_CB.Show();
            DLSS5_Enabled_CB.Checked = true;
            DLSS5_InstallButton.Text = "Uninstall";
            DLSS5_ProgressBar.Hide();
            DLSS5_BaseFilesLatest.ForeColor = Color.White;
            DLSS5_AddonLatest.ForeColor = Color.White;
        }

        private void DLSS5_UninstallDLSS5()
        {
            DLSS5_InstallButton.Hide();
            DLSS5_Enabled_CB.Hide();
            try
            {
                // Uninstall DLSS5 Base Files
                if (CheckDLSS5BaseFilesInstalled() == true)
                {
                    if (MessageBox.Show("Do you want to delete ReShade? (dxgi.dll)", "Delete ReShade?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dll");
                        File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dllx");
                        File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\ReShade.LICENSE.md");
                        File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\ReShade.log");
                        if (MessageBox.Show("Do you want to delete the ReShade configuration files as well? (ReShade.ini, ReShadePreset.ini)", "Delete ReShade Config Files?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\ReShade.ini");
                            File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\ReShadePreset.ini");
                        }
                    }
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\nvngx_dlss.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\nvngx_dlssd.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\nvngx_dlssg.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\nvngx_dlssnr.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\sl.common.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\sl.deepdvc.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\sl.dlss.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\sl.dlss_d.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\sl.dlss_g.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\sl.dlss_nr.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\sl.interposer.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\sl.nis.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\sl.pcl.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\sl.reflex.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\NVIDIA.LICENSE.txt");
                    File.Delete(LoadedWLPath + @"\Engine\Plugins\Marketplace\nvidia\StreamlineCore\Binaries\ThirdParty\Win64\sl.dlss_d.dll");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dlss5_BaseVersion.txt");
                    DLSS5_BaseFilesStatus.Text = "No";
                }
                // Uninstall DLSS5 Addon
                if (CheckDLSS5AddonInstalled() == true)
                {
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\renodx-dlss5.addon64");
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dlss5_AddonVersion.txt");
                    DLSS5_AddonStatus.Text = "No";
                }
                DLSS5_InstallButton.Show();
                DLSS5_AddonUpdate.Hide();
                DLSS5_BaseFilesUpdate.Hide();
                DLSS5_Enabled_CB.Hide();
                DLSS5_InstallButton.Text = "Install";
                DLSS5_BaseFilesLatest.ForeColor = Color.White;
                DLSS5_AddonLatest.ForeColor = Color.White;
            }
            catch (Exception)
            {
                DLSS5_InstallButton.Show();
                DLSS5_Enabled_CB.Show();
                MessageBox.Show("Failed uninstalling DLSS5. Please make sure the game is not running and try again.", "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task DLSS5_InstallBaseFiles()
        {
            try
            {
                // Download and install DLSS5 Base Files
                await DownloadFileAsync(DLSS5_BaseFilesURL, LoadedWLPath + @"\WildLifeC\Binaries\Win64\DLSS5_BaseFiles.zip", pct =>
                {
                    DLSS5_ProgressBar.Invoke((System.Windows.Forms.MethodInvoker)(() => DLSS5_ProgressBar.Value = Math.Min(100, Math.Max(0, pct))));
                });
                IncrementDownloadAmount("DLSS5_BaseFiles_" + DLSS5_BaseFilesLatestVersion);
                if (DLSS5_BaseFilesDLS != "∞")
                {
                    DLSS5_BaseFilesDLS = (Convert.ToInt32(DLSS5_BaseFilesDLS) + 1).ToString();
                }
                DLSS5_BaseFilesLatest.Text = DLSS5_BaseFilesLatestVersion + " (" + DLSS5_BaseFilesDLSize + " ⇩" + DLSS5_BaseFilesDLS + ")";
                // Extract the zip
                ZipFile.ExtractToDirectory(LoadedWLPath + @"\WildLifeC\Binaries\Win64\DLSS5_BaseFiles.zip", LoadedWLPath + @"\WildLifeC\Binaries\Win64\", true);
                // Copy sl.dlss_d.dll to Streamline Plugin
                File.Copy(LoadedWLPath + @"\WildLifeC\Binaries\Win64\sl.dlss_d.dll", LoadedWLPath + @"\Engine\Plugins\Marketplace\nvidia\StreamlineCore\Binaries\ThirdParty\Win64\sl.dlss_d.dll", true);
                // Read the version from the version file
                if (File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dlss5_BaseVersion.txt"))
                {
                    DLSS5_BaseFilesStatus.Invoke((System.Windows.Forms.MethodInvoker)delegate
                    {
                        DLSS5_BaseFilesStatus.Text = File.ReadAllText(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dlss5_BaseVersion.txt");
                    });
                }
                //Delete the zip file
                if (File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\DLSS5_BaseFiles.zip"))
                {
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\DLSS5_BaseFiles.zip");
                }
                // Delete the dxgi.dllx file if it exists
                if (File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dllx"))
                {
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dllx");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed installing DLSS5 Base Files.\n" + ex.Message, "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task DLSS5_InstallAddon()
        {
            try
            {
                // Download and install DLSS5 Addon
                await DownloadFileAsync(DLSS5_AddonURL, LoadedWLPath + @"\WildLifeC\Binaries\Win64\DLSS5_Addon.zip", pct =>
                {
                    DLSS5_ProgressBar.Invoke((System.Windows.Forms.MethodInvoker)(() => DLSS5_ProgressBar.Value = Math.Min(100, Math.Max(0, pct))));
                });
                IncrementDownloadAmount("DLSS5_Addon_" + DLSS5_AddonLatestVersion);
                if (DLSS5_AddonDLS != "∞")
                {
                    DLSS5_AddonDLS = (Convert.ToInt32(DLSS5_AddonDLS) + 1).ToString();
                }
                DLSS5_AddonLatest.Text = DLSS5_AddonLatestVersion + " (" + DLSS5_AddonDLSize + " ⇩" + DLSS5_AddonDLS + ")";

                // Extract the zip
                ZipFile.ExtractToDirectory(LoadedWLPath + @"\WildLifeC\Binaries\Win64\DLSS5_Addon.zip", LoadedWLPath + @"\WildLifeC\Binaries\Win64\", true);
                // Read the version from the version file
                if (File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dlss5_AddonVersion.txt"))
                {
                    DLSS5_AddonStatus.Invoke((System.Windows.Forms.MethodInvoker)delegate
                    {
                        DLSS5_AddonStatus.Text = File.ReadAllText(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dlss5_AddonVersion.txt");
                    });
                }
                // Delete the zip file
                if (File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\DLSS5_Addon.zip"))
                {
                    File.Delete(LoadedWLPath + @"\WildLifeC\Binaries\Win64\DLSS5_Addon.zip");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed installing DLSS5 Addon.\n" + ex.Message, "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DLSS5_Enabled_CB_CheckedChanged(object sender, EventArgs e)
        {
            Debug.WriteLine(DLSS5_Enabled_CB.Checked);
            if (DLSS5_Enabled_CB.Checked == true)
            {
                // Enable DLSS5
                if (File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dll") == false && File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dllx"))
                {
                    try
                    {
                        File.Move(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dllx", LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dll");
                    }
                    catch (Exception)
                    {
                        DLSS5_Enabled_CB.CheckedChanged -= DLSS5_Enabled_CB_CheckedChanged;
                        DLSS5_Enabled_CB.Checked = false;
                        DLSS5_Enabled_CB.CheckedChanged += DLSS5_Enabled_CB_CheckedChanged;
                        MessageBox.Show("Failed enabling DLSS5. Please make sure the game is not running and try again.", "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dll"))
                {
                    // Don't do shit
                }
                else
                {
                    DLSS5_BaseFilesStatus.Text = "No";
                    DLSS5_InstallButton.Text = "Repair";
                    DLSS5_Enabled_CB.Hide();
                    MessageBox.Show("Failed enabling DLSS5. File not found. Try repairing install.", "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Disable DLSS5
                if (File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dll"))
                {
                    try
                    {
                        File.Move(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dll", LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dllx");
                    }
                    catch (Exception)
                    {
                        DLSS5_Enabled_CB.CheckedChanged -= DLSS5_Enabled_CB_CheckedChanged;
                        DLSS5_Enabled_CB.Checked = true;
                        DLSS5_Enabled_CB.CheckedChanged += DLSS5_Enabled_CB_CheckedChanged;
                        MessageBox.Show("Failed disabling DLSS5. Please make sure the game is not running and try again.", "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (File.Exists(LoadedWLPath + @"\WildLifeC\Binaries\Win64\dxgi.dllx"))
                {
                    // Don't do shit
                }
                else
                {
                    DLSS5_BaseFilesStatus.Text = "No";
                    DLSS5_InstallButton.Text = "Repair";
                    DLSS5_Enabled_CB.Hide();
                    MessageBox.Show("Failed disabling DLSS5. File not found. Try repairing install.", "Wild Life Mod Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async Task<string> Generic_GetDownloadAmount(string Target)
        {
            try
            {
                string Raw = "";

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("WLMM");
                    HttpResponseMessage response = await client.GetAsync("https://wlmm-worker.luckybot.one/?action=GET&" + "modName=" + Target);
                    response.EnsureSuccessStatusCode();
                    Raw = await response.Content.ReadAsStringAsync();
                }
                string DLAmount = GetSlice(Raw, ":", 999).TrimEnd('}');
                return DLAmount;
            }
            catch (Exception ex)
            {
                
                return "∞";
            }
        }

        private async Task<string> GetDownloadSize(Uri TargetURL)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var request = new HttpRequestMessage(HttpMethod.Head, TargetURL))
                    using (var response = await httpClient.SendAsync(request))
                    {
                        response.EnsureSuccessStatusCode();

                        if (response.Content.Headers.ContentLength.HasValue)
                        {
                            long bytes = response.Content.Headers.ContentLength.Value;
                            return ($"{bytes / (1024.0 * 1024.0):N2} MB");
                        }
                        else
                        {
                            return("?");
                        }
                    }
                }
            }
            catch (Exception)
            {
                return ("?");
            }
        }
    }
}
