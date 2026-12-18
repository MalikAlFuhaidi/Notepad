using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Notepad
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.Undo();
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.Redo();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.Cut();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.Copy();
        }

        private void pastToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.Paste();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.Text = "";
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.SelectAll();
        }

        private void dateTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
           // MessageBox.Show(DateTime.Now.ToString());
            rtbEditor.Text += DateTime.Now.ToString();
        }

        private void leftToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void centerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void rightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.SelectionAlignment= HorizontalAlignment.Right;
        }

        private void rTLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.RightToLeft = RightToLeft.Yes;
        }

        private void lTRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.RightToLeft = RightToLeft.No;
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {

            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            saveFileDialog.DefaultExt = "*.txt";
            saveFileDialog.InitialDirectory = "E:";
            saveFileDialog.FileName = "New Text";

            File.WriteAllText(saveFileDialog.FileName, rtbEditor.Text);
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt";
            if(saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog.FileName, rtbEditor.Text);
            }
        }

        private void newWindowsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
