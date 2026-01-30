using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultiPictureBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] ficheiros = System.IO.Directory.GetFiles(@"Imagens/");
            MessageBox.Show("Encontrei " + ficheiros.Length);
            int linha = 100;
            foreach(string ficheiro in ficheiros)
            {
                PictureBox pb=new PictureBox();
                pb.ImageLocation = ficheiro;
                pb.Size = new Size(100, 150);
                pb.Location = new Point(14, linha);
                pb.SizeMode = PictureBoxSizeMode.Zoom;
                linha += 175;
                pb.Visible= true;
                this.panel1.Controls.Add(pb);
            }
        }
    }
}
