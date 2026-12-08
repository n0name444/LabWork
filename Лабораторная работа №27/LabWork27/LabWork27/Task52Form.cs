using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text;
using System.Windows.Forms;

namespace LabWork27
{
    public partial class Task52Form : Form
    {
        private List<File> fileList;
        public Task52Form()
        {
            InitializeComponent();

            fileList = new List<File>()
            {
                new File {FileName = "Photo1", FilePath = @"C:\Photo1", FileSize = 50},
                new File {FileName = "Photo2", FilePath = @"C:\Photo2", FileSize = 40},
                new File {FileName = "Photo3", FilePath = @"C:\Photo3", FileSize = 820},
                new File {FileName = "Photo4", FilePath = @"C:\Photo4", FileSize = 80},
                new File {FileName = "Photo5", FilePath = @"C:\Photo5", FileSize = 60}
            };
            task52DataGridView.DataSource = fileList;
            task52DataGridView.Columns["FileName"].HeaderText = "Имя";
            task52DataGridView.Columns["FilePath"].HeaderText = "Путь";
            task52DataGridView.Columns["FileSize"].HeaderText = "Размер";
        }
    }
    public class File
    {
        public string FileName {  get; set; }
        public string FilePath { get; set; }
        public long FileSize { get; set; }
    }
}
