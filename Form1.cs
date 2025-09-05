using System;
using System.Drawing; // biar bisa pakai Image
using System.Windows.Forms;
using System.IO; // biar bisa pakai File.Read, File.Write, dll


namespace project_ulanganharian_mk_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); // manggil desain dari Form1.Designer.cs
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // isi combo kode buku
            cmbkodebuku.Items.AddRange(new string[] { "BK001", "BK002", "BK003", "BK004", "BK005" });

            // isi combo nama
            cmbnama.Items.AddRange(new string[] { "Andi", "Budi", "Citra", "Dedi", "Eko" });

            // isi combo status
            cmbstatus.Items.AddRange(new string[] { "Dipinjam", "Dikembalikan" });

            // set default tanggal
            dtptanggalpinjam.Value = DateTime.Now;
            dtptanggalkembali.Value = DateTime.Now.AddDays(7);

            // biar gambar fit di picturebox
            pcbgambar.SizeMode = PictureBoxSizeMode.Zoom;

            // set default pilihan kode buku biar nggak null
            cmbkodebuku.SelectedIndex = 0;

        }

        // event: kode buku dipilih
        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbkodebuku.SelectedItem == null) return; // biar nggak error NullReference

            string kode = cmbkodebuku.SelectedItem.ToString();
            pcbgambar.SizeMode = PictureBoxSizeMode.Zoom;

            try
            {
                if (kode == "BK001")
                {
                    tbjudul.Text = "Pemrograman C# Dasar";
                    tbpengarang.Text = "Andi Pratama";
                    tbtahun.Text = "2020";
                    tbstokbuku.Text = "5";
                    tbkategori.Text = "Teknologi";
                    pcbgambar.Image = Image.FromFile(@"image\BK001.jpg");
                }
                else if (kode == "BK002")
                {
                    tbjudul.Text = "Algoritma & Struktur Data";
                    tbpengarang.Text = "Budi Santoso";
                    tbtahun.Text = "2019";
                    tbstokbuku.Text = "2";
                    tbkategori.Text = "Teknologi";
                    pcbgambar.Image = Image.FromFile(@"image\BK002.jpg");
                }
                else if (kode == "BK003")
                {
                    tbjudul.Text = "Matematika Diskrit";
                    tbpengarang.Text = "Citra Dewi";
                    tbtahun.Text = "2018";
                    tbstokbuku.Text = "3";
                    tbkategori.Text = "Pendidikan";
                    pcbgambar.Image = Image.FromFile(@"image\BK003.jpeg");
                }
                else if (kode == "BK004")
                {
                    tbjudul.Text = "Fisika Modern";
                    tbpengarang.Text = "Dedi Kurniawan";
                    tbtahun.Text = "2021";
                    tbstokbuku.Text = "4";
                    tbkategori.Text = "Sains";
                    pcbgambar.Image = Image.FromFile(@"image\BK004.jpg");
                }
                else if (kode == "BK005")
                {
                    tbjudul.Text = "Sejarah Indonesia";
                    tbpengarang.Text = "Eko Nugroho";
                    tbtahun.Text = "2017";
                    tbstokbuku.Text = "6";
                    tbkategori.Text = "Sejarah";
                    pcbgambar.Image = Image.FromFile(@"image\BK005.jpg");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal load gambar: " + ex.Message);
            }
        }


        // event: nama dipilih
        private void cmbnama_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbnama.SelectedItem == null) return;

            string nama = cmbnama.SelectedItem.ToString();

            switch (nama)
            {
                case "Ghozi":
                    tbnim.Text = "22001";
                    rblakilaki.Checked = true;
                    rbperempuan.Checked = false;
                    break;
                case "Aksa":
                    tbnim.Text = "22002";
                    rblakilaki.Checked = true;
                    rbperempuan.Checked = false;
                    break;
                case "Luna":
                    tbnim.Text = "22003";
                    rbperempuan.Checked = true;
                    rblakilaki.Checked = false;
                    break;
                case "Nando":
                    tbnim.Text = "22004";
                    rblakilaki.Checked = true;
                    rbperempuan.Checked = false;
                    break;
                case "Dion":
                    tbnim.Text = "22005";
                    rblakilaki.Checked = true;
                    rbperempuan.Checked = false;
                    break;
            }
        }

        // event: pinjam
        private void btnpinjam_Click(object sender, EventArgs e)
        {
            string nama = cmbnama.SelectedItem?.ToString() ?? "-";
            string nim = tbnim.Text;
            string jk = rbperempuan.Checked ? "Perempuan" : rblakilaki.Checked ? "Laki-laki" : "-";
            string tglpinjam = dtptanggalpinjam.Value.ToString("dd MMMM yyyy");
            string tglkembali = dtptanggalkembali.Value.ToString("dd MMMM yyyy");
            string status = cmbstatus.SelectedItem?.ToString() ?? "-";

            // pesan untuk ditampilkan
            string pesan = $"Nama: {nama}\nNIM: {nim}\nJenis Kelamin: {jk}\n" +
                           $"Tanggal Pinjam: {tglpinjam}\nTanggal Kembali: {tglkembali}\nStatus: {status}";

            MessageBox.Show(pesan, "Data Peminjaman", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // simpan ke file CSV
            try
            {
                string filePath = "data_peminjaman.csv";
                string data = $"{nama},{nim},{jk},{tglpinjam},{tglkembali},{status}";

                // kalau file belum ada → bikin header dulu
                if (!File.Exists(filePath))
                {
                    File.WriteAllText(filePath, "Nama,NIM,JenisKelamin,TanggalPinjam,TanggalKembali,Status\n");
                }

                // tambah data ke file
                File.AppendAllText(filePath, data + Environment.NewLine);

                MessageBox.Show("Data berhasil disimpan ke CSV!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // event: reset
        private void btnReset_Click(object sender, EventArgs e)
        {
            cmbkodebuku.SelectedIndex = -1;
            tbjudul.Clear();
            tbpengarang.Clear();
            tbtahun.Clear();
            tbstokbuku.Clear();
            tbkategori.Clear();
            pcbgambar.Image = null;

            cmbnama.SelectedIndex = -1;
            tbnim.Clear();
            rbperempuan.Checked = false;
            rblakilaki.Checked = false;
            cmbstatus.SelectedIndex = -1;

            dtptanggalpinjam.Value = DateTime.Now;
            dtptanggalkembali.Value = DateTime.Now.AddDays(7);
        }

        private void pcbgambar_Click(object sender, EventArgs e)
        {

        }

        private void tbnim_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbstatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}


