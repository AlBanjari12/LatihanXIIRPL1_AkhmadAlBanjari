using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LatihanXIIRPL1_AkhmadAlBanjari
{
    public partial class Peminjaman : Form
    {
        string koneksiString = "server=localhost;database=dbperpustakaan;uid=root;pwd=;";
        MySqlConnection koneksi = null;
        public Peminjaman()
        {
            InitializeComponent();
        }

        private void Peminjaman_Load(object sender, EventArgs e)
        {

        }
    }
}
