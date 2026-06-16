using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VidoProgram
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Rental_btn_Click(object sender, EventArgs e)
        {
            //Rentar.cs폼으로 이동
            Rentar rentarForm = new Rentar();
            rentarForm.Show();
        }

        private void Video_btn_Click(object sender, EventArgs e)
        {
            //Video.cs폼으로 이동
            Video videoForm = new Video();
            videoForm.Show();
        }

        private void cust_btn_Click(object sender, EventArgs e)
        {
            //Customr.cs폼으로 이동
            Customr customrForm = new Customr();
            customrForm.Show();
        }

        private void select_btn_Click(object sender, EventArgs e)
        {

        }

        private void setting_btn_Click(object sender, EventArgs e)
        {

        }

        private void 비디오정보ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Video.cs폼으로 이동
            Video videoForm = new Video();
            videoForm.Show();
        }
    }
}
