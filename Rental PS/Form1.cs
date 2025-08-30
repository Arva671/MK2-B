using System;
using System.Windows.Forms;

namespace Rental_PS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Rental PlayStation";
            this.BackColor = System.Drawing.Color.LightGray;

            InitializeComboBoxData();

            dtpmulai.Value = DateTime.Now;
        }

        private void InitializeComboBoxData()
        {
            cmbpilih.Items.Clear();
            cmbpilih.Items.Add("PlayStation 2");
            cmbpilih.Items.Add("PlayStation 3");
            cmbpilih.Items.Add("PlayStation 4");
            cmbpilih.Items.Add("PlayStation 5");

            // ✅ Durasi mulai dari 0.5 jam (30 menit)
            nuddurasi.Minimum = 0.5m;
            nuddurasi.Maximum = 999m;
            nuddurasi.Value = 0.5m;
            nuddurasi.Increment = 0.5m;
            nuddurasi.DecimalPlaces = 1;
        }

        private void DateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            if (dtpmulai.Value.Date < DateTime.Now.Date)
            {
                MessageBox.Show("Tidak dapat memilih tanggal yang sudah berlalu!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpmulai.Value = DateTime.Now;
            }
        }

        private void BtnSewa_Click(object sender, EventArgs e)
        {
            // --- VALIDASI ---
            if (cmbpilih.SelectedIndex == -1)
            {
                MessageBox.Show("Silakan pilih konsol terlebih dahulu!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal durasi = nuddurasi.Value;
            if (durasi < 0.5m)
            {
                MessageBox.Show("Durasi bermain minimal 30 menit!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- HITUNG TOTAL ---
            int hargaPerJam = GetHargaPerJam(cmbpilih.SelectedItem?.ToString() ?? "");
            int total = (int)(durasi * hargaPerJam);

            // --- TAMPILKAN INFORMASI ---
            string info = $"Sewa Berhasil!\n\n" +
                          $"Konsol: {cmbpilih.SelectedItem}\n" +
                          $"Durasi: {durasi} jam\n" +
                          $"Tanggal Mulai: {dtpmulai.Value.ToShortDateString()}\n" +
                          $"Total: Rp {total:N0}";
            MessageBox.Show(info, "Informasi Sewa", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // --- RESET FORM ---
            BtnReset_Click(sender, e);
        }

        private int GetHargaPerJam(string konsol)
        {
            return konsol switch
            {
                "PlayStation 2" => 4000,
                "PlayStation 3" => 6000,
                "PlayStation 4" => 10000,
                "PlayStation 5" => 15000,
                _ => 0
            };
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            cmbpilih.SelectedIndex = 0;
            nuddurasi.Value = 0.5m;
            dtpmulai.Value = DateTime.Now;
            cmbpilih.Focus();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            string infoMessage = "=== INFORMASI HARGA RENTAL PLAYSTATION ===\n\n" +
                                 "PlayStation 2: Rp 4,000/jam\n" +
                                 "PlayStation 3: Rp 6,000/jam\n" +
                                 "PlayStation 4: Rp 10,000/jam\n" +
                                 "PlayStation 5: Rp 15,000/jam\n\n" +
                                 "Durasi minimal: 30 menit\n" +
                                 "Kelipatan waktu: 30 menit\n\n" +
                                 "Cara penggunaan:\n" +
                                 "1. Pilih konsol\n" +
                                 "2. Atur durasi bermain\n" +
                                 "3. Pilih tanggal bermain\n" +
                                 "4. Klik tombol SEWA untuk konfirmasi";

            MessageBox.Show(infoMessage, "Informasi Harga & Cara Penggunaan",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

