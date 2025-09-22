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
    public partial class Anggota : Form
    {
        string koneksiString = "server=localhost;database=dbperpustakaan;uid=root;pwd=;";
        MySqlConnection koneksi = null;
        public Anggota()
        {
            InitializeComponent();
        }

        private void refreshData()
        {
            MySqlConnection conn = new MySqlConnection(koneksiString);
            try
            {
                conn.Open();
                string query = "SELECT * FROM anggota";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                DataGridView.DataSource = dt; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Server Database MySQL error : " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }



        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void TampilData()
        {
            try
            {
                koneksi = new MySqlConnection(koneksiString);
                koneksi.Open();
                string query = "SELECT * FROM anggota";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, koneksi);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                DataGridView.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (koneksi != null)
                    koneksi.Close();
            }
        }
       


        private void Anggota_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Form Load");
            refreshData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string koneksiString = "server=localhost;database=dbperpustakaan;uid=root;pwd=;";
            MySqlConnection koneksi = null;

            string jk = rbLaki.Checked ? "Laki-laki" : "Perempuan";
            try
            {
                koneksi = new MySqlConnection(koneksiString);
                koneksi.Open();

                string query = "INSERT INTO anggota (id_anggota,nama,alamat,jenis_kelamin,tanggal_lahir,telepon,jurusan) " +
                    "VALUES (@id, @nama, @alamat, @jk, @tgl, @telepon, @jurusan)";

                MySqlCommand cmd = new MySqlCommand(query, koneksi);
                cmd.Parameters.AddWithValue("@id", txtID.Text);
                cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text);
                cmd.Parameters.AddWithValue("@jk", jk);
                cmd.Parameters.AddWithValue("@tgl", dtTanggalLahir.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@telepon", txtTelepon.Text); 
                cmd.Parameters.AddWithValue("@jurusan", cbJurusan.Text); 

                cmd.ExecuteNonQuery();
                MessageBox.Show("Data berhasil disimpan!", "Informasi");

                TampilData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }
            finally
            {
                if (koneksi != null)
                    koneksi.Close();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                if (DataGridView.SelectedRows.Count > 0)
                {
                    string id = DataGridView.SelectedRows[0].Cells["id_anggota"].Value.ToString();
                    try
                    {
                        koneksi = new MySqlConnection(koneksiString);
                        koneksi.Open();
                        string query = "DELETE FROM anggota WHERE id_anggota=@id";
                        MySqlCommand cmd = new MySqlCommand(query, koneksi);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Data berhasil dihapus!", "Informasi");
                        TampilData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                    finally
                    {
                        if (koneksi != null)
                            koneksi.Close();
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dtTanggalLahir_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
