using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PazymiuSistema
{
    public static class Prompt
    {
        public static string ShowDialog(string text, string caption)
        {
            var prompt = new Form()
            {
                Width = 600,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterParent
            };
            var lb = new Label() { Left = 10, Top = 10, Text = text, Width = 560 };
            var txt = new TextBox() { Left = 10, Top = 40, Width = 560 };
            var ok = new Button() { Text = "OK", Left = 400, Width = 80, Top = 70, DialogResult = DialogResult.OK };
            var cancel = new Button() { Text = "Atšaukti", Left = 490, Width = 80, Top = 70, DialogResult = DialogResult.Cancel };
            prompt.Controls.AddRange(new Control[] { lb, txt, ok, cancel });
            prompt.AcceptButton = ok;
            return prompt.ShowDialog() == DialogResult.OK ? txt.Text : "";
        }

        
        public static int ShowSelectionDialog(string caption, string message, IList<string> items)
        {
            var dlg = new Form()
            {
                Width = 600,
                Height = 420,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterParent
            };
            var lbl = new Label { Left = 10, Top = 10, Width = 560, Text = message };
            var lb = new ListBox { Left = 10, Top = 40, Width = 560, Height = 300 };
            lb.SelectionMode = SelectionMode.One;
            lb.Items.AddRange(items.ToArray());
            var ok = new Button { Text = "OK", Left = 380, Top = 350, Width = 80, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Atšaukti", Left = 480, Top = 350, Width = 80, DialogResult = DialogResult.Cancel };
            dlg.Controls.AddRange(new Control[] { lbl, lb, ok, cancel });
            dlg.AcceptButton = ok;

            if (dlg.ShowDialog() != DialogResult.OK) return -1;
            return lb.SelectedIndex;
        }

        
        public static bool Confirm(string message, string caption = "Patvirtinti")
        {
            return MessageBox.Show(message, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
