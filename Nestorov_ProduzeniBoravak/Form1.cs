using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace Nestorov_ProduzeniBoravak
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textBoxSifra.Enabled = false;
        }

        SqlConnection Kon = new SqlConnection(@"Data Source=localhost;Initial Catalog=4EIT_A5_ProduzeniBoravak;Integrated Security=True"); /* MM 2 sp*/

        SqlCommand kom = new SqlCommand();

        SqlDataReader dr;

        int id = 0;
        private void PuniLV()
        {
            listView1.Items.Clear();

            Kon.Open();

            SqlCommand cmd = new SqlCommand("PuniListView", Kon);
            cmd.CommandType = CommandType.StoredProcedure;

            dr = cmd.ExecuteReader();

            while (dr.Read())
            {

                ListViewItem red = new ListViewItem(dr[0].ToString());
                for (int i = 1; i < 5; i++) /* i IDE DO KOLIKO POLJA VRACA PROCEDURA*/
                    red.SubItems.Add(dr[i].ToString());
                listView1.Items.Add(red);
            }
            Kon.Close();


        }

        private void SaLV_NaKontrole()
        {
            foreach (ListViewItem item in listView1.SelectedItems)
            {
                id = Convert.ToInt32(item.SubItems[0].Text);

                textBoxSifra.Text = id.ToString();
                textBoxNaziv.Text = item.SubItems[1].Text;
                comboBoxDUN.Text = item.SubItems[2].Text;
                textBoxVP.Text = item.SubItems[3].Text;
                textBoxVZ.Text = item.SubItems[4].Text;

            }

        }

        private void UnosNovoga()
        {
            Kon.Open();
            SqlCommand cmd = new SqlCommand("UnesiAktivnost", Kon);
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Parameters.AddWithValue("@NazivAktivnosti", SqlDbType.VarChar).Value = textBoxNaziv.Text.ToString();
            cmd.Parameters.AddWithValue("@Dan", SqlDbType.VarChar).Value = comboBoxDUN.Text.ToString();
            cmd.Parameters.AddWithValue("@Pocetak", SqlDbType.VarChar).Value = textBoxVP.Text.ToString();
            cmd.Parameters.AddWithValue("@Zavrsetak", SqlDbType.VarChar).Value = textBoxVZ.Text.ToString();

            cmd.ExecuteNonQuery();

            Kon.Close();

        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void oAplikacijiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }

        private void buttonIzadji_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SaLV_NaKontrole();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PuniLV();
           
        }

        private void buttonUnesi_Click(object sender, EventArgs e)
        {
            UnosNovoga();
            PuniLV();
        }

        private void comboBoxDUN_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
