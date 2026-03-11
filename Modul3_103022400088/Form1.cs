using System.Linq.Expressions;

namespace Modul3_103022400088
{
    public partial class Form1 : Form
    {
        private String input = "";
        private double number = 0;
        private bool convert = false;

        public Form1()
        {
            InitializeComponent();
        }
        
        private void comboBox1_select(object sender, EventArgs e) 
        {
            String[] satuan = { "Celcius", "Fahrenheit", "Kelvin", "Reamur" };
            comboBox1.Items.AddRange(satuan);
            comboBox2.Items.AddRange(satuan);

            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 1;
        }

        private double konversiSuhu(double nilai, String dari, String ke) 
        {
            double celcius = 0;
            switch (dari) 
            {
                case "Celcius":
                    celcius = nilai;
                    break;

                case "Fahrenheit":
                    celcius = (nilai - 32) * 5.0 / 9.0;
                    break;

                case "Kelvin":
                    celcius = nilai - 273.15;
                    break;
                case "Reamur":
                    celcius = nilai * 5.0 / 4.0;
                    break;
            }

            switch (ke) 
            {
                case "Celcius":
                    return celcius;
                case "Fahrenheit":
                    return (celcius * 9.0 / 5.0) + 32;
                case "Kelvin":
                    return (celcius + 237.15);
                case "Reamur":
                    return (celcius * 4.0 / 5.0);
                default:
                    return celcius;
            }
        }
        private void btn_press(object sender, EventArgs e)
        {
            input = textBox1.Text;

            if (!double.TryParse(input, out number))
            {
                MessageBox.Show("Masukkan angka yang valid", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            convert = true;

            String satuanAWal = comboBox1.SelectedItem.ToString();
            String satuanAkhir = comboBox2.SelectedItem.ToString();

            double hasil = konversiSuhu(number, satuanAWal, satuanAkhir);

            textBox2.Text = hasil.ToString(".");
        }
        private void textBox2_satuanAkhir(object sender, EventArgs e) 
        {
            
        }
        private void textBox1_TextConvert(Object sender, EventArgs e)
        {
            
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        
        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
