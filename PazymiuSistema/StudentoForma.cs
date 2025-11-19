using System;
using System.Windows.Forms;
using System.Linq;

namespace PazymiuSistema
{
    public class StudentoForma : Form
    {
        private Naudotojas naudotojas;
        private Studentas studentas;
        private DataGridView dgvDalykai;
        private BindingSource bsDalykai = new BindingSource();

        public StudentoForma(Naudotojas naudotojas, Studentas studentas)
        {
            this.naudotojas = naudotojas;
            this.studentas = studentas;

            Text = $"Studentas: {naudotojas.Vardas} {naudotojas.Pavarde}";
            Width = 550;
            Height = 400;
            StartPosition = FormStartPosition.CenterScreen;

            var lblGrupe = new Label { Text = $"Grupė: {studentas.Grupe}", Left = 10, Top = 10, Width = 300 };

            dgvDalykai = new DataGridView { Left = 10, Top = 40, Width = 470, Height = 220, ReadOnly = true, AutoGenerateColumns = false, AllowUserToAddRows = false };            
            dgvDalykai.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Dalykas", DataPropertyName = "Pavadinimas", Width = 400 });
            dgvDalykai.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Dėstytojo Id", DataPropertyName = "NaudotojasId", Visible = false });

            dgvDalykai.DataSource = bsDalykai;
            dgvDalykai.CellDoubleClick += DgvDalykai_CellDoubleClick;
                      

            var btnClose = new Button { Text = "Atsijungti", Left = 370, Top = 310, Width = 100 };
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { lblGrupe, dgvDalykai, btnClose });

            LoadDalykai();
        }

        private void LoadDalykai()
        {
            var dalykai = Db.GautiDalykusGrupei(studentas.Grupe);
            bsDalykai.DataSource = dalykai;
        }

        private void DgvDalykai_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = (Dalykas)bsDalykai.Current;
            var f = new PazymiuPerziurejimoForma(studentas.StudentasId, row.DalykasId, row.Pavadinimas);
            f.ShowDialog(this);
        }
    }
}
