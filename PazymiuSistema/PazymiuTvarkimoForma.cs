using System;
using System.Windows.Forms;

namespace PazymiuSistema
{
    public class PazymiuTvarkymoForma : Form
    {
        private TextBox txtAprasymas;
        private NumericUpDown PazymiuPasirinkimas;
        private Button btnOk;
        private Button btnAtsaukti;

        public string Aprasymas => txtAprasymas.Text.Trim();
        public int Reiksme => (int)PazymiuPasirinkimas.Value;

        public PazymiuTvarkymoForma(string aprasymas = "", int reiksme = 0)
        {
            Text = string.IsNullOrEmpty(aprasymas) ? "Pridėti pažymį" : "Redaguoti pažymį";
            Width = 420;
            Height = 180;
            StartPosition = FormStartPosition.CenterParent;

            var lbl1 = new Label { Text = "Aprašymas:", Left = 10, Top = 14, Width = 80 };
            txtAprasymas = new TextBox { Left = 100, Top = 12, Width = 280, Text = aprasymas };

            var lbl2 = new Label { Text = "Pažymys:", Left = 10, Top = 50, Width = 80 };
            PazymiuPasirinkimas = new NumericUpDown { Left = 100, Top = 48, Width = 120, Minimum = 0, Maximum = 10, Value = reiksme };

            btnOk = new Button { Text = "OK", Left = 200, Top = 90, Width = 80, DialogResult = DialogResult.OK };
            btnAtsaukti = new Button { Text = "Atšaukti", Left = 300, Top = 90, Width = 80, DialogResult = DialogResult.Cancel };

            Controls.AddRange(new Control[] { lbl1, txtAprasymas, lbl2, PazymiuPasirinkimas, btnOk, btnAtsaukti });

            AcceptButton = btnOk;
            CancelButton = btnAtsaukti;
        }
    }
}

