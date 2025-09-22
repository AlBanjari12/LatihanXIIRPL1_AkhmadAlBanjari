using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LatihanXIIRPL1_AkhmadAlBanjari
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void bukuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDataBuku fs = new FormDataBuku();
            fs.ShowDialog();

                
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void anggotaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Anggota fs = new Anggota();
            fs.ShowDialog();
        }

        private void peminjamanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Peminjaman fs = new Peminjaman();
            fs.ShowDialog();
        }
    }
}
