using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PR4.ModelEF;
using System.IO;
namespace PR4
{
    public partial class FormShowMot : Form
    {
        public FormShowMot()
        {
            InitializeComponent();
        }
        public static ModelDB DB = new ModelDB();
        private void FormShowMot_Load(object sender, EventArgs e)
        {
            List<string> dictBrand = new List<string>();
            foreach (Motorbike TB in vsMotorbike)
                dictBrand.Add(TB.Brand);
            dictBrand = dictBrand.Distinct().ToList();  
            comboBox1.DataSource = dictBrand;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            motorbikeBindingSource.DataSource  = DB.Table_Motorbike.ToList();
            if (DB.Table_Motorbike.ToList().Count == 0) return;
            int ID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            pictureBox1.Image = Image.FromFile($@"Pictures\{DB.Table_Motorbike.Find(ID).Picture}");
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            this.Visible = false;
            form.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (DB.Table_Motorbike.ToList().Count == 0)
            {
                MessageBox.Show("Данные отсутствуют!");
                return;
            }
            Motorbike CurrentMoto = DB.Table_Motorbike.Find((int)dataGridView1.CurrentRow.Cells[0].Value);
            DialogResult result = MessageBox.Show(
                $@"Вы действительно хотите удалить обьект с ID - {CurrentMoto.ID}", "Сообщение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    DB.Table_Motorbike.Remove(CurrentMoto);
                    DB.SaveChanges();
                    File.Delete($@"Pictures\{CurrentMoto.Picture}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    motorbikeBindingSource.DataSource = DB.Table_Motorbike.ToList();
                    pictureBox1.Image = null;
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != ',' )
                e.Handled = true;
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46)
                e.Handled = true;
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46)
                e.Handled = true;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            FormShowMot form = new FormShowMot();
            form.Visible = true;
            this.Close();
        }
    }
}
