using System;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;

namespace PazymiuSistema
{    
    public class PazymiuPerziurejimoForma : Form
    {
        private string studentasId;
        private string dalykasId;
        private string dalykoPavadinimas;
        private DataGridView dgv;
        private BindingSource bs = new BindingSource();

        public PazymiuPerziurejimoForma(string studentasId, string dalykasId, string dalykoPavadinimas)
        {
            this.studentasId = studentasId;
            this.dalykasId = dalykasId;
            this.dalykoPavadinimas = dalykoPavadinimas;

            Text = $"{dalykoPavadinimas} – pažymiai";
            Width = 600;
            Height = 400;
            StartPosition = FormStartPosition.CenterParent;

            dgv = new DataGridView { Left = 10, Top = 10, Width = 560, Height = 200, ReadOnly = true, AutoGenerateColumns = false, AllowUserToAddRows = false };            
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Aprašymas", DataPropertyName = "Aprasymas", Width = 380 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pažymys", DataPropertyName = "Reiksme", Width = 100 });

            dgv.DataSource = bs;

            
            var btnClose = new Button { Text = "Uždaryti", Left = 470, Top = 320, Width = 100 };
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { dgv, btnClose });

            LoadPazymiai();
        }

        private void LoadPazymiai()
        {
            var pazymiai = Db.GautiPazymius(studentasId, dalykasId);
            bs.DataSource = pazymiai;
        }
    }
}
