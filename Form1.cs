using System.Text;

namespace IdazmahairakoInterfazea
{
    public partial class Form1 : Form
    {

        string esaldiak = "";   


        public Form1()
        {
            InitializeComponent();
        }   

        private void BtnEsaldi1_Click(object sender, EventArgs e)
        {
            esaldiak = esaldiak + " " + TbTextua.Text;
            BtnEsaldi1.Enabled = false;
            BtnEsaldi2.Enabled = true;
            BtnGarbitu.Enabled = true;
            TbTextua.Clear();
        }

        private void BtnEsaldi2_Click(object sender, EventArgs e)
        {
            esaldiak = esaldiak + " " + TbTextua.Text;
            BtnEsaldi2.Enabled = false;
            BtnEsaldi3.Enabled = true;
            BtnGarbitu.Enabled = true;
            TbTextua.Clear();
        }

        private void BtnEsaldi3_Click(object sender, EventArgs e)
        {
            esaldiak = esaldiak + " " + TbTextua.Text;
            BtnEsaldi3.Enabled = false;
            BtnEsaldi4.Enabled = true;
            BtnGarbitu.Enabled = true;
            TbTextua.Clear();
        }

        private void BtnEsaldi4_Click(object sender, EventArgs e)
        {
            esaldiak = esaldiak + " " + TbTextua.Text;
            BtnEsaldi4.Enabled = false;
            BtnEsaldi5.Enabled = true;
            BtnGarbitu.Enabled = true;
            TbTextua.Clear();
        }

        private void BtnEsaldi5_Click(object sender, EventArgs e)
        {
            esaldiak = esaldiak + " " + TbTextua.Text;
            BtnEsaldi5.Enabled = false;
            BtnLotu.Enabled = true;
            BtnGarbitu.Enabled = true;
            TbTextua.Clear();
        }

        private void BtnLotu_Click(object sender, EventArgs e)
        {
            MessageBox.Show(esaldiak);
        }

        private void BtnGarbitu_Click(object sender, EventArgs e)
        {
            TbTextua.Clear();
            esaldiak = "";
            BtnGarbitu.Enabled = true;
            BtnEsaldi1.Enabled = true;
            BtnEsaldi2.Enabled = false;
            BtnEsaldi3.Enabled = false;
            BtnEsaldi4.Enabled = false;
            BtnEsaldi5.Enabled = false;
            BtnLotu.Enabled = false;

        }
    }
}
