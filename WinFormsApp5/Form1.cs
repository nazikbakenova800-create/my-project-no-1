using System.Collections;

namespace WinFormsApp5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            benimdizim.Add(textBox1.Text);
            textBox1.Clear();
            textBox1.Focus();
        }
        ArrayList benimdizim = new ArrayList();
        private void Form1_Load(object sender, EventArgs e)
        {
         
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnYazdir_Click(object sender, EventArgs e)
        {
            foreach (var eleman in benimdizim)
            {
                listBox1.Items.Add(eleman);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
        }
    }
}
