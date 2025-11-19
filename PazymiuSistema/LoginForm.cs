using System;
using System.Drawing;
using System.Windows.Forms;

namespace PazymiuSistema
{
    public class LoginForm : Form
    {
        private TextBox txtVardas;
        private TextBox txtPavarde;
        private Button btnPrisijungti;
        private Label txtInfo;

        public LoginForm()
        {
            Text = "Studentų pažymių sistema - Prisijungimas";
            Width = 420;
            Height = 220;
            StartPosition = FormStartPosition.CenterScreen;

            var lbl1 = new Label { Text = "Vardas:", Left = 20, Top = 20, Width = 80 };
            txtVardas = new TextBox { Left = 110, Top = 18, Width = 250 };

            var lbl2 = new Label { Text = "Slaptažodis:", Left = 20, Top = 60, Width = 80 };
            txtPavarde = new TextBox { Left = 110, Top = 58, Width = 250 };

            btnPrisijungti = new Button { Text = "Prisijungti", Left = 110, Top = 100, Width = 120 };
            btnPrisijungti.Click += BtnLogin_Click;

            txtInfo = new Label { Left = 20, Top = 140, Width = 360, ForeColor = Color.DarkRed };

            Controls.AddRange(new Control[] { lbl1, txtVardas, lbl2, txtPavarde, btnPrisijungti, txtInfo });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string vardas = txtVardas.Text.Trim();
            string pavarde = txtPavarde.Text.Trim();
            if (string.IsNullOrEmpty(vardas) || string.IsNullOrEmpty(pavarde))
            {
                txtInfo.Text = "Įveskite vardą ir pavardę.";
                return;
            }
            string pilnasVardas = $"{vardas} {pavarde}";

            try
            {
                var naudotojas = Db.GautiNaudotojaPagalPilnaVarda(pilnasVardas);
                if (naudotojas == null)
                {
                    txtInfo.Text = "Tokio naudotojo nėra.";
                    return;
                }

                
                if (naudotojas.Role == "Studentas")
                {
                    var studentas = Db.GautiStudentaPagalNaudotojoId(naudotojas.Id);
                    if (studentas == null)
                    {
                        txtInfo.Text = "Studento profilis nerastas.";
                        return;
                    }
                    var f = new StudentoForma(naudotojas, studentas);
                    Hide();
                    f.FormClosed += (s, args) => Show();
                    f.Show();
                }
                else if (naudotojas.Role == "Destytojas")
                {
                    var f = new DestytojoForma(naudotojas);
                    Hide();
                    f.FormClosed += (s, args) => Show();
                    f.Show();
                }
                else if (naudotojas.Role == "Administratorius")
                {
                    var f = new AdministratoriausForma(naudotojas);
                    Hide();
                    f.FormClosed += (s, args) => Show();
                    f.Show();
                }
                else
                {
                    txtInfo.Text = "Nežinoma rolė.";
                }
            }
            catch (Exception ex)
            {
                txtInfo.Text = ex.Message;
            }
        }
    }
}

