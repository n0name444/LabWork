namespace LabWork23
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            toolStrip1 = new ToolStrip();
            pathTextBox = new ToolStripTextBox();
            detailsStripButton = new ToolStripButton();
            largeIconStripButton = new ToolStripButton();
            ListStripButton = new ToolStripButton();
            smailIconStripButton = new ToolStripButton();
            TileStripButton = new ToolStripButton();
            splitContainer1 = new SplitContainer();
            DirectoriesTreeView = new TreeView();
            imageList1 = new ImageList(components);
            FilesListView = new ListView();
            NameColumn = new ColumnHeader();
            DataColumn = new ColumnHeader();
            SizeColumn = new ColumnHeader();
            imageList2 = new ImageList(components);
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { pathTextBox, detailsStripButton, largeIconStripButton, ListStripButton, smailIconStripButton, TileStripButton });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 25);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // pathTextBox
            // 
            pathTextBox.Name = "pathTextBox";
            pathTextBox.Size = new Size(200, 25);
            pathTextBox.Text = "C:\\Users\\221\\";
            pathTextBox.KeyDown += pathTextBox_KeyDown;
            // 
            // detailsStripButton
            // 
            detailsStripButton.CheckOnClick = true;
            detailsStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            detailsStripButton.Image = (Image)resources.GetObject("detailsStripButton.Image");
            detailsStripButton.ImageTransparentColor = Color.Magenta;
            detailsStripButton.Name = "detailsStripButton";
            detailsStripButton.Size = new Size(23, 22);
            detailsStripButton.Text = "toolStripButton1";
            detailsStripButton.Click += detailsStripButton_Click;
            // 
            // largeIconStripButton
            // 
            largeIconStripButton.CheckOnClick = true;
            largeIconStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            largeIconStripButton.Image = (Image)resources.GetObject("largeIconStripButton.Image");
            largeIconStripButton.ImageTransparentColor = Color.Magenta;
            largeIconStripButton.Name = "largeIconStripButton";
            largeIconStripButton.Size = new Size(23, 22);
            largeIconStripButton.Text = "toolStripButton2";
            largeIconStripButton.Click += largeIconStripButton_Click;
            // 
            // ListStripButton
            // 
            ListStripButton.CheckOnClick = true;
            ListStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ListStripButton.Image = (Image)resources.GetObject("ListStripButton.Image");
            ListStripButton.ImageTransparentColor = Color.Magenta;
            ListStripButton.Name = "ListStripButton";
            ListStripButton.Size = new Size(23, 22);
            ListStripButton.Text = "toolStripButton3";
            ListStripButton.Click += ListStripButton_Click;
            // 
            // smailIconStripButton
            // 
            smailIconStripButton.CheckOnClick = true;
            smailIconStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            smailIconStripButton.Image = (Image)resources.GetObject("smailIconStripButton.Image");
            smailIconStripButton.ImageTransparentColor = Color.Magenta;
            smailIconStripButton.Name = "smailIconStripButton";
            smailIconStripButton.Size = new Size(23, 22);
            smailIconStripButton.Text = "toolStripButton4";
            smailIconStripButton.Click += smailIconStripButton_Click;
            // 
            // TileStripButton
            // 
            TileStripButton.CheckOnClick = true;
            TileStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            TileStripButton.Image = (Image)resources.GetObject("TileStripButton.Image");
            TileStripButton.ImageTransparentColor = Color.Magenta;
            TileStripButton.Name = "TileStripButton";
            TileStripButton.Size = new Size(23, 22);
            TileStripButton.Text = "toolStripButton5";
            TileStripButton.Click += TileStripButton_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 25);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(DirectoriesTreeView);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(FilesListView);
            splitContainer1.Size = new Size(800, 425);
            splitContainer1.SplitterDistance = 227;
            splitContainer1.TabIndex = 1;
            // 
            // DirectoriesTreeView
            // 
            DirectoriesTreeView.Dock = DockStyle.Fill;
            DirectoriesTreeView.ImageIndex = 0;
            DirectoriesTreeView.ImageList = imageList1;
            DirectoriesTreeView.Location = new Point(0, 0);
            DirectoriesTreeView.Name = "DirectoriesTreeView";
            DirectoriesTreeView.SelectedImageIndex = 0;
            DirectoriesTreeView.Size = new Size(227, 425);
            DirectoriesTreeView.TabIndex = 0;
            DirectoriesTreeView.BeforeExpand += DirectoriesTreeView_BeforeExpand;
            DirectoriesTreeView.AfterSelect += DirectoriesTreeView_AfterSelect;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "folder_24.png");
            imageList1.Images.SetKeyName(1, "image_24.png");
            imageList1.Images.SetKeyName(2, "audio_24.png");
            imageList1.Images.SetKeyName(3, "video_24.png");
            imageList1.Images.SetKeyName(4, "archive_24.png");
            imageList1.Images.SetKeyName(5, "file_24.png");
            // 
            // FilesListView
            // 
            FilesListView.Columns.AddRange(new ColumnHeader[] { NameColumn, DataColumn, SizeColumn });
            FilesListView.Dock = DockStyle.Fill;
            FilesListView.LargeImageList = imageList2;
            FilesListView.Location = new Point(0, 0);
            FilesListView.Name = "FilesListView";
            FilesListView.Size = new Size(569, 425);
            FilesListView.SmallImageList = imageList1;
            FilesListView.TabIndex = 0;
            FilesListView.UseCompatibleStateImageBehavior = false;
            FilesListView.View = View.Details;
            FilesListView.MouseDoubleClick += FilesListView_MouseDoubleClick;
            // 
            // NameColumn
            // 
            NameColumn.Text = "Имя";
            NameColumn.Width = 200;
            // 
            // DataColumn
            // 
            DataColumn.Text = "Дата изменения";
            DataColumn.Width = 150;
            // 
            // SizeColumn
            // 
            SizeColumn.Text = "Размер";
            SizeColumn.Width = 100;
            // 
            // imageList2
            // 
            imageList2.ColorDepth = ColorDepth.Depth32Bit;
            imageList2.ImageStream = (ImageListStreamer)resources.GetObject("imageList2.ImageStream");
            imageList2.TransparentColor = Color.Transparent;
            imageList2.Images.SetKeyName(0, "folder_64.png");
            imageList2.Images.SetKeyName(1, "image_64.png");
            imageList2.Images.SetKeyName(2, "video_64.png");
            imageList2.Images.SetKeyName(3, "audio_64.png");
            imageList2.Images.SetKeyName(4, "archive_64.png");
            imageList2.Images.SetKeyName(5, "file_64.png");
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(splitContainer1);
            Controls.Add(toolStrip1);
            Name = "MainForm";
            Text = "Форма";
            Load += MainForm_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private SplitContainer splitContainer1;
        private TreeView DirectoriesTreeView;
        private ListView FilesListView;
        private ImageList imageList1;
        private ImageList imageList2;
        private ColumnHeader NameColumn;
        private ColumnHeader DataColumn;
        private ColumnHeader SizeColumn;
        private ToolStripTextBox pathTextBox;
        private ToolStripButton detailsStripButton;
        private ToolStripButton largeIconStripButton;
        private ToolStripButton ListStripButton;
        private ToolStripButton smailIconStripButton;
        private ToolStripButton TileStripButton;
    }
}
