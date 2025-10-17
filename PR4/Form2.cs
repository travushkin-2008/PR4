using PR4.ModelEF;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PR4
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        private string Pic_Name;
        private List<Motorbike> vsMotorbike = FormShowMot.DB.Table_Motorbike.ToList();

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
