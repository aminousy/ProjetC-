using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1Project
{
    public partial class Form1 : Form
    {

        List<Personne> liste_Personnes = new List<Personne>();



        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //this.Close();
            

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbClasse.SelectedIndex = 0;
            this.load_table();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("test Ajout");
           Personne p = new Personne();
            p.Prenom =txtPrenom.Text;
            p.Nom=txtNom.Text;
            p.Age=int.Parse(txtAge.Text);
            p.Sexe = (rbFemme.Checked == true) ? "Femme" : "Homme";
            string temp = "";
            if (cbFr.Checked)
            {
                temp += " FR";

            }

            if (cbEsp.Checked)
            {
                temp += " ESP";

            }
            if (cbEn.Checked)
            {
                temp += " EN";

            }
            if (cbAr.Checked)
            {
                temp += " AR";

            }
            p.Langue = temp;
            p.Classe=cmbClasse.Text;
            p.Id = liste_Personnes.Count+1;
            liste_Personnes.Add(p);
            MessageBox.Show("Personne ajoute ", "Enregistrement ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Vider();
           this.load_table();

        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Vider();
        }
        private void Vider()
        {
            txtPrenom.Text="";
            txtNom.Text="";
            txtAge.Text=string.Empty;
            rbFemme.Checked = false;
            rbHomme.Checked = false;

            cbFr.Checked = false;
            cbEn.Checked = false;
            cbEsp.Checked = false;
            cbAr.Checked = false;
            cmbClasse.SelectedIndex = 0;
        }

        private void load_table()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = liste_Personnes;
        }

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if(e.RowIndex>=0 && e.RowIndex <= liste_Personnes.Count)
            {
                MessageBox.Show("test");
            }
        }
    }
}
