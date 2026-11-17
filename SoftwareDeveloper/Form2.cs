
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FindItFoundIt
{
    public class Form2 : Form
    {
        public Form2()
        {
            Text = "FIFI - Pretraga predmeta";
            Size = new Size(700, 500);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 11);

            Label naslov = new Label();
            naslov.Text = "PRETRAGA PREDMETA";
            naslov.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            naslov.Location = new Point(30, 30);
            naslov.AutoSize = true;
            Controls.Add(naslov);

            Label lblNaziv = new Label();
            lblNaziv.Text = "Unesi naziv predmeta:";
            lblNaziv.Location = new Point(30, 110);
            lblNaziv.AutoSize = true;
            Controls.Add(lblNaziv);

            TextBox txtNaziv = new TextBox();
            txtNaziv.Location = new Point(30, 145);
            txtNaziv.Width = 350;
            Controls.Add(txtNaziv);

            Button btnPretraga = new Button();
            btnPretraga.Text = "Pretrazi";
            btnPretraga.Location = new Point(30, 200);
            btnPretraga.Size = new Size(150, 40);
            Controls.Add(btnPretraga);

            btnPretraga.Click += (sender, e) =>
            {
                MessageBox.Show("Pretraga za: " + txtNaziv.Text);
            };

            Button btnNazad = new Button();
            btnNazad.Text = "Nazad";
            btnNazad.Location = new Point(200, 200);
            btnNazad.Size = new Size(150, 40);
            Controls.Add(btnNazad);

            btnNazad.Click += (sender, e) =>
            {
                this.Close();
            };
        }
    }
}


