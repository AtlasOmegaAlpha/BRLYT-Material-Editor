using NW4R.Layout;
using NW4R.Layout.BRLYTSections;

namespace BRLYT_Material_Editor
{
    public partial class Form1 : Form
    {
        private string filePath = "";
        private BRLYT? loadedBrlyt;

        public Form1()
        {
            InitializeComponent();
        }

        public void OpenFile(string fileName)
        {
            this.treeView1.Nodes[0].Nodes.Clear();
            this.propertyGrid1.SelectedObject = null;
            this.saveToolStripMenuItem.Enabled = false;
            this.saveAsToolStripMenuItem.Enabled = false;
            this.loadedBrlyt = null;
            this.filePath = "";
            this.Text = "BRLYT Material Editor v1.0";

            EndianReader reader = new EndianReader(new MemoryStream(File.ReadAllBytes(fileName)), Endianness.BigEndian);
            BRLYT brlyt = new BRLYT();
            brlyt.Read(reader);
            reader.Close();

            this.treeView1.Nodes[0].Text = Path.GetFileName(fileName);
            if (brlyt.Materials.Count > 0)
            {
                TreeNode rootTreeNode = new TreeNode("Materials") { Name = "Materials" };
                this.treeView1.Nodes[0].Nodes.Add(rootTreeNode);
                int i = 0;
                foreach (BRLYTMaterial material in brlyt.Materials)
                {
                    TreeNode node = new TreeNode(material.Name) { Name = material.Name, Tag = material };
                    this.treeView1.Nodes[0].Nodes["Materials"]?.Nodes.Add(node);
                    i++;
                }
            }

            this.propertyGrid1.SelectedObject = new TreeNodeInfo(1);
            this.treeView1.SelectedNode = treeView1.Nodes[0];
            this.treeView1.Nodes[0].Expand();
            this.loadedBrlyt = brlyt;
            this.filePath = fileName;
            this.saveToolStripMenuItem.Enabled = true;
            this.saveAsToolStripMenuItem.Enabled = true;
            this.Text = "BRLYT Material Editor v1.0 – " + this.filePath;
        }

        private void SaveFile(string path)
        {
            if (this.loadedBrlyt == null)
                return;

            EndianWriter writer = new EndianWriter(File.Open(path, FileMode.Create), Endianness.BigEndian);
            this.loadedBrlyt.Write(writer);
            MessageBox.Show("File saved to " + path, "Save completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.filePath = path;
            this.Text = "BRLYT Material Editor v1.0 – " + this.filePath;
            this.treeView1.Nodes[0].Text = Path.GetFileName(this.filePath);
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop, false);
            if (files != null)
                OpenFile(files[0]);
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "BRLYT files (*.brlyt)|*.brlyt";
            if (open.ShowDialog() == DialogResult.OK)
                OpenFile(open.FileName);
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.filePath))
                return;

            SaveFile(this.filePath);
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "BRLYT files (*.brlyt)|*.brlyt";
            sfd.FileName = Path.GetFileNameWithoutExtension(this.filePath) + ".brlyt";
            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            SaveFile(sfd.FileName);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is BRLYTMaterial material)
                this.propertyGrid1.SelectedObject = material;
            else
            {
                int childCount = e.Node?.Nodes.Count ?? 0;
                this.propertyGrid1.SelectedObject = new TreeNodeInfo(childCount);
            }
        }
    }
}
