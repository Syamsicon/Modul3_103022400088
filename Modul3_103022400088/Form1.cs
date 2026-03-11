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
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btn_press(object sender, EventArgs e) 
        {
            Button cvrtPress = (Button)sender;
            String numbers = textBox1.Text;
            convert = true;
            
                
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
