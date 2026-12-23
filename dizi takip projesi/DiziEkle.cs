using dizi_takip_projesi.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dizi_takip_projesi
{
    public partial class DiziEkle : Form
    {
        public Dizi EklenenDizi { get; private set; }
        public DiziEkle()
        {
            InitializeComponent();
            cmbTur.Items.Add("Aksiyon");
            cmbTur.Items.Add("Komedi");
            cmbTur.Items.Add("Dram");
            cmbTur.Items.Add("Bilim Kurgu");
            cmbTur.Items.Add("Romantik");
            cmbTur.Items.Add("Gerilim");
            cmbTur.Items.Add("Fantastik");
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {

            if (txtDiziAdi.Text == "" || cmbTur.Text == "")
            {
                MessageBox.Show("Dizi adı ve tür boş bırakılamaz!");
                return;
            }

            int yil, sezon, bolum;

            if (!int.TryParse(txtYil.Text, out yil) ||
                !int.TryParse(txtSezon.Text, out sezon) ||
                !int.TryParse(txtBolum.Text, out bolum))
            {
                MessageBox.Show("Lütfen sayısal değerler girin!");
                return;
            }

            Dizi yeniDizi = new Dizi(
                txtDiziAdi.Text,
                cmbTur.Text,
                yil,
                sezon,
                bolum
            );

            EklenenDizi = yeniDizi;

            MessageBox.Show("Dizi başarıyla eklendi!");

            DialogResult = DialogResult.OK;
            Close();

        }
    }
}
