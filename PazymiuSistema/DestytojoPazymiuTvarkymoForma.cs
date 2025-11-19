using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PazymiuSistema
{
    
    public class DestytojoPazymiuTvarkymoForma : Form
    {
        private string studentasId;
        private string dalykasId;
        private string studentasVardas;
        private string dalykoPavadinimas;
        private DataGridView dgv;
        private BindingSource bs = new BindingSource();

        public DestytojoPazymiuTvarkymoForma(string studentasId, string dalykasId, string studentasVardas, string dalykoPavadinimas)
        {
            this.studentasId = studentasId;
            this.dalykasId = dalykasId;
            this.studentasVardas = studentasVardas;
            this.dalykoPavadinimas = dalykoPavadinimas;

            Text = $"{dalykoPavadinimas} - {studentasVardas}";
            Width = 700;
            Height = 450;
            StartPosition = FormStartPosition.CenterParent;

            dgv = new DataGridView { Left = 10, Top = 10, Width = 570, Height = 300, ReadOnly = true, AutoGenerateColumns = false, AllowUserToAddRows = false };            
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Aprašymas", DataPropertyName = "Aprasymas", Width = 420 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pažymys", DataPropertyName = "Reiksme", Width = 100 });

            dgv.DataSource = bs;

            var btnAdd = new Button { Text = "Pridėti", Left = 10, Top = 330, Width = 100 };
            var btnEdit = new Button { Text = "Redaguoti", Left = 120, Top = 330, Width = 100 };
            var btnDelete = new Button { Text = "Pašalinti", Left = 230, Top = 330, Width = 100 };
            var btnClose = new Button { Text = "Uždaryti", Left = 470, Top = 330, Width = 100 };

            btnAdd.Click += (s, e) => AddGrade();
            btnEdit.Click += (s, e) => EditGrade();
            btnDelete.Click += (s, e) => DeleteGrade();
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { dgv, btnAdd, btnEdit, btnDelete, btnClose });

            LoadPazymiai();
        }

        private void LoadPazymiai()
        {
            var pazymiai = Db.GautiPazymius(studentasId, dalykasId);
            bs.DataSource = pazymiai;
        }

        private void AddGrade()
        {
            var dlg = new PazymiuTvarkymoForma();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                Db.PridetiPazymi(studentasId, dalykasId, dlg.Aprasymas, dlg.Reiksme);
                LoadPazymiai();
            }
        }

        private void EditGrade()
        {
            if (dgv.CurrentRow == null) return;
            var pazymys = (Pazymys)bs.Current;
            var dlg = new PazymiuTvarkymoForma(pazymys.Aprasymas, pazymys.Reiksme);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                Db.AtnaujintiPazymi(pazymys.PazymysId, dlg.Reiksme);
                LoadPazymiai();
            }
        }

        private void DeleteGrade()
        {
            if (dgv.CurrentRow == null) return;
            var pazymys = (Pazymys)bs.Current;
            if (MessageBox.Show("Ar tikrai norite pašalinti pažymį?", "Patvirtinti", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Db.PasalintiPazymi(pazymys.PazymysId);
                LoadPazymiai();
            }
        }
    }
}
