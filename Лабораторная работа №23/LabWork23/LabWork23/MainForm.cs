using System.IO;
namespace LabWork23

{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        public static string GetFileSizeString(long bytes)
        {
            string[] units = { "Б", "КБ", "МБ", "ГБ" };

            double size = bytes;
            int unitIndex = 0;

            while (size >= 1024 && unitIndex < units.Length - 1)
            {
                size /= 1024;
                unitIndex++;
            }

            return $"{size:0.##} {units[unitIndex]}";
        }
        private void LoadDirectory(string path)
        {
            FilesListView.Items.Clear();
            FilesListView.Items.Add("..", 0);
            try
            {
                DirectoryInfo currentDir = new DirectoryInfo(path);
                DirectoryInfo[] dirs = currentDir.GetDirectories();
                foreach (var folder in dirs)
                {
                    ListViewItem item = new ListViewItem(folder.Name, 0);
                    FilesListView.Items.Add(item);
                }
                FileInfo[] files = currentDir.GetFiles();
                foreach (var file in files)
                {
                    int index = 5;
                    string ext = file.Extension.ToLower();
                    if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".gif" || ext == ".bmp")
                    {
                        index = 1;
                    }
                    else if (ext == ".mp4" || ext == ".avi" || ext == ".mov" || ext == ".mkv")
                    {
                        index = 2;
                    }
                    else if (ext == ".mp3" || ext == ".wav")
                    {
                        index = 3;
                    }
                    else if (ext == ".zip" || ext == ".7z" || ext == ".rar")
                    {
                        index = 4;
                    }
                    ListViewItem item = new ListViewItem(file.Name, index);
                    item.SubItems.Add(file.LastWriteTime.ToShortDateString());
                    item.SubItems.Add(GetFileSizeString(file.Length));
                    FilesListView.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка. {ex.Message}");
            }
        }

        private void pathTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string path = pathTextBox.Text;
                if (Directory.Exists(path))
                {
                    LoadDirectory(path);
                }
                else
                {
                    MessageBox.Show("Папки не существует");
                }
            }
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            string path = pathTextBox.Text;
            if (Directory.Exists(path))
            {
                LoadDirectory(path);
            }
            LoadDrive();
        }
        private void LoadDrive()
        {
            DirectoriesTreeView.Nodes.Clear();
            DriveInfo[] drives = DriveInfo.GetDrives();
            foreach (DriveInfo drive in drives)
            {
                TreeNode node = new TreeNode(drive.Name);
                node.Tag = drive.RootDirectory.FullName;
                node.Nodes.Add(new TreeNode());
                DirectoriesTreeView.Nodes.Add(node);
            }
        }

        private void detailsStripButton_Click(object sender, EventArgs e)
        {
            FilesListView.View = View.Details;
            largeIconStripButton.Checked = false;
            ListStripButton.Checked = false;
            smailIconStripButton.Checked = false;
            TileStripButton.Checked = false;
        }

        private void largeIconStripButton_Click(object sender, EventArgs e)
        {
            FilesListView.View = View.LargeIcon;
            detailsStripButton.Checked = false;
            ListStripButton.Checked = false;
            smailIconStripButton.Checked = false;
            TileStripButton.Checked = false;
        }

        private void ListStripButton_Click(object sender, EventArgs e)
        {
            FilesListView.View = View.List;
            detailsStripButton.Checked = false;
            largeIconStripButton.Checked = false;
            smailIconStripButton.Checked = false;
            TileStripButton.Checked = false;
        }

        private void smailIconStripButton_Click(object sender, EventArgs e)
        {
            FilesListView.View = View.SmallIcon;
            detailsStripButton.Checked = false;
            largeIconStripButton.Checked = false;
            ListStripButton.Checked = false;
            TileStripButton.Checked = false;
        }

        private void TileStripButton_Click(object sender, EventArgs e)
        {
            FilesListView.View = View.Tile;
            detailsStripButton.Checked = false;
            largeIconStripButton.Checked = false;
            ListStripButton.Checked = false;
            smailIconStripButton.Checked = false;
        }

        private void DirectoriesTreeView_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            if (e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Tag == null)
            {
                string path = (string)e.Node.Tag;

                e.Node.Nodes.Clear();

                foreach (string directory in Directory.GetDirectories(path))
                {
                    TreeNode childNode = new TreeNode(Path.GetFileName(directory));
                    childNode.Tag = directory;
                    childNode.Nodes.Add(new TreeNode());
                    e.Node.Nodes.Add(childNode);
                }
            }
        }

        private void DirectoriesTreeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag != null)
            {
                pathTextBox.Text = e.Node.Tag.ToString();
            }
        }

        private void FilesListView_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var item = FilesListView.GetItemAt(e.X, e.Y);
            if (item != null)
            {
                pathTextBox.Text = Path.GetFullPath(Path.Combine(pathTextBox.Text, item.Text));
                LoadDirectory(pathTextBox.Text);
            }
        }
    }
}