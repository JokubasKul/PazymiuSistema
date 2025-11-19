using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace PazymiuSistema
{
    public class AdministratoriausForma : Form
    {
        private Naudotojas admin;
        private Button btnPridetiGrupe;
        private Button btnPasalintiGrupe;
        private Button btnPridetiStudenta;
        private Button btnPasalintiStudenta;
        private Button btnPridetiDestytoja;
        private Button btnPasalintiDestytoja;
        private Button btnPridetiDalyka;
        private Button btnPasalintiDalyka;
        private Button btnClose;

        public AdministratoriausForma(Naudotojas admin)
        {
            this.admin = admin;
            Text = $"Administratorius: {admin.Vardas} {admin.Pavarde}";
            Width = 700;
            Height = 520;
            StartPosition = FormStartPosition.CenterScreen;

            
            btnPridetiGrupe = new Button { Text = " Sukurti grupę", Left = 30, Top = 20, Width = 240, Height = 40 };
            btnPasalintiGrupe = new Button { Text = " Pašalinti grupę", Left = 300, Top = 20, Width = 240, Height = 40 };
            btnPridetiStudenta = new Button { Text = " Pridėti studentą", Left = 30, Top = 80, Width = 240, Height = 40 };
            btnPasalintiStudenta = new Button { Text = " Pašalinti studentą", Left = 300, Top = 80, Width = 240, Height = 40 };
            btnPridetiDestytoja = new Button { Text = " Pridėti dėstytoją", Left = 30, Top = 140, Width = 240, Height = 40 };
            btnPasalintiDestytoja = new Button { Text = " Pašalinti dėstytoją", Left = 300, Top = 140, Width = 240, Height = 40 };
            btnPridetiDalyka = new Button { Text = " Pridėti dalyką", Left = 30, Top = 200, Width = 240, Height = 40 };
            btnPasalintiDalyka = new Button { Text = " Pašalinti dalyką", Left = 300, Top = 200, Width = 240, Height = 40 };

            btnPridetiGrupe.Click += BtnPridetiGrupe_Click;
            btnPasalintiGrupe.Click += BtnPasalintiGrupe_Click;
            btnPridetiStudenta.Click += BtnPridetiStudenta_Click;
            btnPasalintiStudenta.Click += BtnPasalintiStudenta_Click;
            btnPridetiDestytoja.Click += BtnPridetiDestytoja_Click;
            btnPasalintiDestytoja.Click += BtnPasalintiDestytoja_Click;
            btnPridetiDalyka.Click += BtnPridetiDalyka_Click;
            btnPasalintiDalyka.Click += BtnPasalintiDalyka_Click;

            btnClose = new Button { Text = "Atsijungti", Left = 520, Top = 420, Width = 120, Height = 40 };
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                btnPridetiGrupe, btnPasalintiGrupe, btnPridetiStudenta, btnPasalintiStudenta,
                btnPridetiDestytoja, btnPasalintiDestytoja, btnPridetiDalyka, btnPasalintiDalyka, btnClose
            });
        }

        
        private List<string> GetAllGroups()
        {
            return Db.QueryList("SELECT DISTINCT priklausancios_grupes AS g FROM priklausanciugrupiusarasas;", null, r => r["g"].ToString());
        }

        private void BtnPridetiGrupe_Click(object sender, EventArgs e)
        {
            var name = Prompt.ShowDialog("Įveskite naujos grupės pavadinimą:", "Sukurti grupę");

            if (string.IsNullOrWhiteSpace(name)) return;

            Db.SukurtiGrupe(name.Trim());
            MessageBox.Show("Grupė sukurta.");
        }

        private void BtnPasalintiGrupe_Click(object sender, EventArgs e)
        {
            var groups = GetAllGroups();

            if (!groups.Any()) {
                MessageBox.Show("Nėra grupių."); return; 
            }

            int sel = Prompt.ShowSelectionDialog("Pašalinti grupę", "Pasirinkite grupę, kurią norite pašalinti:", groups);
            if (sel < 0) return;
            string gr = groups[sel];

            if (!Prompt.Confirm($"Ar tikrai norite pašalinti grupę '{gr}'? Visa jos duomenų dalis bus ištrinta.")) return;

            Db.SalintiGrupe(gr);
            MessageBox.Show("Grupė pašalinta.");
        }

        private void BtnPridetiStudenta_Click(object sender, EventArgs e)
        {
            var groups = GetAllGroups();

            if (!groups.Any()) { 
                MessageBox.Show("Nėra grupių. Sukurkite grupę pirmiausia."); return; 
            }

            int gSel = Prompt.ShowSelectionDialog("Pridėti studentą", "Pasirinkite grupę, į kurią pridėti studentą:", groups);
            if (gSel < 0) return;
            string gr = groups[gSel];

            var vard = Prompt.ShowDialog("Vardas:", "Pridėti studentą");
            if (string.IsNullOrWhiteSpace(vard)) return;
            var pav = Prompt.ShowDialog("Pavardė:", "Pridėti studentą");
            if (string.IsNullOrWhiteSpace(pav)) return;

            var uid = Db.PridetiNaudotoja(vard.Trim(), pav.Trim(), "Studentas");
            Db.PridetiStudenta(uid, gr);
            MessageBox.Show("Studentas pridėtas.");
        }

        private void BtnPasalintiStudenta_Click(object sender, EventArgs e)
        {
            var groups = GetAllGroups();

            if (!groups.Any()) { 
                MessageBox.Show("Nėra grupių."); return; 
            }

            int gSel = Prompt.ShowSelectionDialog("Pašalinti studentą", "Pasirinkite grupę:", groups);
            if (gSel < 0) return;
            string gr = groups[gSel];

            var students = Db.GautiStudentusGrupeje(gr);

            if (!students.Any()) { 
                MessageBox.Show("Šioje grupėje nėra studentų."); return;
            }

            var items = students.Select(st => $"{st.Vardas} {st.Pavarde}").ToList();

            int sel = Prompt.ShowSelectionDialog("Pašalinti studentą", "Pasirinkite studentą:", items);
            if (sel < 0) return;
            var selectedStudent = students[sel];

            if (!Prompt.Confirm($"Ar tikrai norite pašalinti studentą {selectedStudent.Vardas} {selectedStudent.Pavarde}?")) return;

            Db.SalintiStudenta(selectedStudent.StudentasId);
            MessageBox.Show("Studentas pašalintas.");
        }

        private void BtnPridetiDestytoja_Click(object sender, EventArgs e)
        {
            var vard = Prompt.ShowDialog("Vardas:", "Pridėti dėstytoją");
            if (string.IsNullOrWhiteSpace(vard)) return;
            var pav = Prompt.ShowDialog("Pavardė:", "Pridėti dėstytoją");
            if (string.IsNullOrWhiteSpace(pav)) return;

            Db.PridetiNaudotoja(vard.Trim(), pav.Trim(), "Destytojas");
            MessageBox.Show("Dėstytojas pridėtas.");
        }

        private void BtnPasalintiDestytoja_Click(object sender, EventArgs e)
        {
            var teachers = Db.QueryList("SELECT naudotojai_id, vardas, pavarde FROM naudotojusarasas WHERE role = 'Destytojas';", null,
                r => new { uid = r["naudotojai_id"].ToString(), vard = r["vardas"].ToString(), pav = r["pavarde"].ToString() });

            if (!teachers.Any()) { 
                MessageBox.Show("Nėra dėstytojų."); return;             
            }

            var list = teachers.Select(t => $"{t.vard} {t.pav}").ToList();

            int sel = Prompt.ShowSelectionDialog("Pašalinti dėstytoją", "Pasirinkite dėstytoją:", list);
            if (sel < 0) return;
            var selected = teachers[sel];

            if (!Prompt.Confirm($"Ar tikrai norite pašalinti dėstytoją {selected.vard} {selected.pav}?")) return;

            Db.SalintiDestytoja(selected.uid);
            MessageBox.Show("Dėstytojas pašalintas.");
        }

        private void BtnPridetiDalyka_Click(object sender, EventArgs e)
        {
            var teachers = Db.QueryList("SELECT naudotojai_id, vardas, pavarde FROM naudotojusarasas WHERE role = 'Destytojas';", null,
                r => new { uid = r["naudotojai_id"].ToString(), vard = r["vardas"].ToString(), pav = r["pavarde"].ToString() });

            if (!teachers.Any()) {
                MessageBox.Show("Nėra dėstytojų."); return;
            }

            int tSel = Prompt.ShowSelectionDialog("Pridėti dalyką", "Pasirinkite dėstytoją:", teachers.Select(t => $"{t.vard} {t.pav}").ToList());
            if (tSel < 0) return;
            string destUid = teachers[tSel].uid;

            var groups = GetAllGroups();

            if (!groups.Any()) { 
                MessageBox.Show("Nėra grupių."); return; 
            }

            int gSel = Prompt.ShowSelectionDialog("Pridėti dalyką", "Pasirinkite grupę:", groups);
            if (gSel < 0) return;
            string grupesPavadinimas = groups[gSel];

            var dalykas = Prompt.ShowDialog("Naujo dalyko pavadinimas:", "Pridėti dalyką");
            if (string.IsNullOrWhiteSpace(dalykas)) return;

            Db.PridetiDalyka(destUid, grupesPavadinimas, dalykas.Trim());
            Db.UztikrintiDestytojoGrupeMapping(destUid, grupesPavadinimas);
            MessageBox.Show("Dalykas pridėtas.");
        }

        private void BtnPasalintiDalyka_Click(object sender, EventArgs e)
        {
            var groups = Db.QueryList("SELECT DISTINCT grupes_pavadinimas AS g FROM grupiudalykai;", null, r => r["g"].ToString());

            if (!groups.Any()) {
                MessageBox.Show("Nėra grupių."); return;
            }

            int gSel = Prompt.ShowSelectionDialog("Pašalinti dalyką", "Pasirinkite grupę:", groups);

            if (gSel < 0) return;
            string chosenGroup = groups[gSel];

            var dalykai = Db.QueryList("SELECT dalykai_id, dalykas FROM grupiudalykai WHERE grupes_pavadinimas = @g;", cmd => cmd.Parameters.AddWithValue("@g", chosenGroup),
                r => new { id = r["dalykai_id"].ToString(), name = r["dalykas"].ToString() });

            if (!dalykai.Any()) {
                MessageBox.Show("Šioje grupėje nėra dalykų."); return;
            }
            var list = dalykai.Select(d => d.name).ToList();

            int sel = Prompt.ShowSelectionDialog("Pašalinti dalyką", "Pasirinkite dalyką:", list);
            if (sel < 0) return;
            string did = dalykai[sel].id;

            if (!Prompt.Confirm("Ar tikrai norite pašalinti dalyką?")) return;

            Db.SalintiDalyka(did);
            MessageBox.Show("Dalykas pašalintas.");
        }
    }
}

