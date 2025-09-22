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
    public partial class FormDataBuku : Form
    {
        public FormDataBuku()
        {
            InitializeComponent();
        }

        private void refreshData()
        {
            MySqlConnection conn = new MySqlConnection("server = localhost;database =dbperpustakaan; uid = root; pwd =;");
            try
            {
                conn.Open();
                string query = "Select * From Buku";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvBuku.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Server Database mysql error : " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void FormDataBuku_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Form Load");
            refreshData();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection("server = localhost;database =dbperpustakaan; uid = root; pwd =;");
            try
            {
                conn.Open();
                string query = "INSERT INTO BUKU (ISBN,Pengarang,Judul_buku,Penerbit,Tahun_terbit) " +
               "VALUES (@ISBN,@Pengarang,@Judul_buku,@Penerbit,@Tahun_terbit)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ISBN", txtIsbn.Text);
                cmd.Parameters.AddWithValue("@Pengarang", txtPengarang.Text);
                cmd.Parameters.AddWithValue("@Judul_buku", txtJudulBuku.Text);
                cmd.Parameters.AddWithValue("@Penerbit", txtPenerbit.Text);
                cmd.Parameters.AddWithValue("@Tahun_terbit", txttahunTerbit.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Berhasil Disimpan");
                refreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal: " + ex.Message);
                refreshData();
            }
            finally
            {
                conn.Close();
            }
                MessageBox.Show("Koneksi Berhasil");

            conn.Close();

 
            if (txtIsbn.Text == "")
            {
                MessageBox.Show("Silahkan Isi ISBN!!");
                txtIsbn.Focus();
                return;
            }
            if (txtPengarang.Text == "")
            {
                MessageBox.Show("Silahkan Isi Pengarang!!");
                txtPengarang.Focus();
                return;
            }
            if (txtJudulBuku.Text == "")
            {
                MessageBox.Show("Silahkan Isi Judul Buku!!");
                txtJudulBuku.Focus();
                return;
            }
            if (txtPenerbit.Text == "")
            {
                MessageBox.Show("Silahkan Isi Penerbit!!");
                txtPenerbit.Focus();
                return;
            }
            if (txttahunTerbit.Text == "")
            {
                MessageBox.Show("Silahkan Isi Tahun Terbit!!");
                txttahunTerbit.Focus();
                return;
            }
            {
                string[] data = {
                txtId.Text,
                txtIsbn.Text,
                txtJudulBuku.Text,
                txtPengarang.Text,
                txtPenerbit.Text,
                txttahunTerbit.Text  
            };
                dgvBuku.Rows.Add(data);
                MessageBox.Show("Data berhasil di Submit!");

                txtId.Clear();
                txtIsbn.Clear();
                txtPengarang.Clear();
                txtJudulBuku.Clear();
                txtPenerbit.Clear();
                txttahunTerbit.Clear();

                txtId.Focus();

            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var pilihan = MessageBox.Show("Yakin nih formnya mau di tutup bang?!!",
                "Konfirmasi", MessageBoxButtons.YesNo);

            if (pilihan == DialogResult.Yes)
            {
                Close();
            }

            if (pilihan == DialogResult.No)
            {

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (txtId.Text == "")
            {
                MessageBox.Show("Isi ID dulu bang, biar tau data mana yang mau dihapus!");
                txtId.Focus();
                return;
            }

            var konfirmasi = MessageBox.Show(
                "Yakin mau hapus data dengan ID: " + txtIsbn.Text + " ?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (konfirmasi == DialogResult.Yes)
            {
                MySqlConnection conn = new MySqlConnection("server=localhost;database=dbperpustakaan;uid=root;pwd=;");
                try
                {
                    conn.Open();
                    string query = "DELETE FROM Buku WHERE ISBN=@ISBN";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ISBN", txtIsbn.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Data berhasil dihapus!");
                        refreshData(); // update DataGridView biar langsung hilang
                    }
                    else
                    {
                        MessageBox.Show("Data dengan ID tersebut tidak ditemukan!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus data: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }

            // setelah delete, clear form
            txtId.Clear();
            txtIsbn.Clear();
            txtPengarang.Clear();
            txtJudulBuku.Clear();
            txtPenerbit.Clear();
            txttahunTerbit.Clear();
            txtId.Focus();
        }


        private void txtId_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
