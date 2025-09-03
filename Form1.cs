namespace form_konversi_uanggg
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtRupiah_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnKonversi_Click(object sender, EventArgs e)
        {

            try
            {
                double rupiah = Convert.ToDouble(txtRupiah.Text);
                double hasil = 0;

                double kursUSD = 16405;
                double kursEUR = 19303;
                double kursJPY = 111.93;
                double kursSGD = 12779;

                string mataUang = cmbMataUang.SelectedItem.ToString();

                if (mataUang == "USD")
                    hasil = rupiah / kursUSD;
                else if (mataUang == "EUR")
                    hasil = rupiah / kursEUR;
                else if (mataUang == "JPY")
                    hasil = rupiah / kursJPY;
                else if (mataUang == "SGD")
                    hasil = rupiah / kursSGD;

                lblHasil.Text = "Hasil: " + hasil.ToString("N2") + " " + mataUang;
            }
            catch
            {
                MessageBox.Show("Masukkan angka yang valid!");
            }



        }

        private void cmbMataUang_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
