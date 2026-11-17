
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FindItFoundIt
{
    public class Form2 : Form
    {
        public Form2()
        {
            Text = "FIFI - Drugi formular";
            Size = new Size(800, 600);
            StartPosition = FormStartPosition.CenterScreen;

            Label naslov = new Label();
            naslov.Text = "Dobrodosli u drugi formular!";
            naslov.Font = new Font("Segoe UI", 18);
            naslov.AutoSize = true;
            naslov.Location = new Point(30, 30);
            Controls.Add(naslov);

            Button nazad = new Button();
            nazad.Text = "Zatvori";
            nazad.Size = new Size(120, 40);
            nazad.Location = new Point(30, 100);
            nazad.Click += (sender, e) => this.Close();
            Controls.Add(nazad);
        }
    }
}
