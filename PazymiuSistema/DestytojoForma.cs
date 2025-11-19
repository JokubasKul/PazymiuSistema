using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace PazymiuSistema
{
    public class DestytojoForma : Form
    {
        private Naudotojas destytojas;
        private ListBox lbGrupe;
        private DataGridView dgvDalykai;
        private DataGridView dgvStudentai;
        private BindingSource bsDalykai = new BindingSource();
        private BindingSource bsStudentai = new BindingSource();
        private List<string> grupes = new List<string>();

        public DestytojoForma(Naudotojas destytojas)
        {
            this.destytojas = destytojas;
            Text = $"Dėstytojas: {destytojas.Vardas} {destytojas.Pavarde}";
            Width = 800;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;

            lbGrupe = new ListBox { Left = 10, Top = 10, Width = 100, Height = 500 };
            lbGrupe.SelectedIndexChanged += LbGrupe_SelectedIndexChanged;

            dgvDalykai = new DataGridView { Left = 120, Top = 10, Width = 450, Height = 220, ReadOnly = true, AutoGenerateColumns = false, AllowUserToAddRows = false };            
            dgvDalykai.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Dalykas", DataPropertyName = "Pavadinimas", Width = 400 });
            dgvDalykai.DataSource = bsDalykai;
            dgvDalykai.SelectionChanged += DgvDalykai_SelectionChanged;

            dgvStudentai = new DataGridView { Left = 120, Top = 240, Width = 450, Height = 230, ReadOnly = true, AutoGenerateColumns = false, AllowUserToAddRows = false };            
            dgvStudentai.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Vardas", DataPropertyName = "Vardas", Width = 200 });
            dgvStudentai.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pavardė", DataPropertyName = "Pavarde", Width = 200 });
            dgvStudentai.DataSource = bsStudentai;

            var btnManageGrades = new Button { Text = "Tvarkyti pažymius", Left = 120, Top = 480, Width = 140 };
            btnManageGrades.Click += BtnManageGrades_Click;

            var btnClose = new Button { Text = "Atsijungti", Left = 430, Top = 480, Width = 140 };
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { lbGrupe, dgvDalykai, dgvStudentai, btnManageGrades, btnClose });

            LoadGrupe();
        }

        private void LoadGrupe()
        {
            grupes = Db.GautiDestytojoGrupes(destytojas.Id);
            lbGrupe.Items.Clear();
            foreach (var g in grupes) lbGrupe.Items.Add(g);
            if (lbGrupe.Items.Count > 0) lbGrupe.SelectedIndex = 0;
        }

        private void LbGrupe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbGrupe.SelectedItem == null) return;
            string pasirinktaGrupe = lbGrupe.SelectedItem.ToString();
            var dalykai = Db.GautiDalykusGrupeiIrDestytojui(pasirinktaGrupe, destytojas.Id);
            bsDalykai.DataSource = dalykai;
            bsStudentai.DataSource = null;
        }

        private void DgvDalykai_SelectionChanged(object sender, EventArgs e)
        {
            bsStudentai.DataSource = null;
            if (dgvDalykai.CurrentRow == null) return;
            if (lbGrupe.SelectedItem == null) return;
            var dalykas = (Dalykas)bsDalykai.Current;
            var studentai = Db.GautiStudentusGrupeje(lbGrupe.SelectedItem.ToString());
            bsStudentai.DataSource = studentai;
        }

        private void BtnManageGrades_Click(object sender, EventArgs e)
        {
            if (dgvDalykai.CurrentRow == null)
            {
                MessageBox.Show("Pasirinkite dalyką.");
                return;
            }
            if (dgvStudentai.CurrentRow == null)
            {
                MessageBox.Show("Pasirinkite studentą.");
                return;
            }

            var dalykas = (Dalykas)bsDalykai.Current;
            var student = (StudentListItem)bsStudentai.Current;
            var f = new DestytojoPazymiuTvarkymoForma(student.StudentasId, dalykas.DalykasId, $"{student.Vardas} {student.Pavarde}", dalykas.Pavadinimas);
            f.ShowDialog(this);
            
            DgvDalykai_SelectionChanged(null, EventArgs.Empty);
        }
    }
}