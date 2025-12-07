using System;
using System.Windows.Forms;
using WindowsForms_ArchSpiral;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab12_add
{
    public partial class Form1 : Form
    {
        double al = 0;  // ліва межа φ
        double bl = 0;  // права межа φ
        int ne = 0;     // кількість точок спіралі
        int ngr = 0;    // тут не обов'язково використовувати

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Refresh();

            try
            {
                al = Convert.ToDouble(textBox1.Text);
                bl = Convert.ToDouble(textBox2.Text);
                ne = Convert.ToInt32(textBox3.Text);
                ngr = Convert.ToInt32(textBox4.Text);   // можемо просто зчитати, але не використовувати
            }
            catch
            {
                MessageBox.Show("Параметри задано некоректно",
                                "Помилка",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            if (ne < 2)
            {
                MessageBox.Show("Ne має бути ≥ 2", "Помилка",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            Draw d = new Draw();
            d.Build(al, bl, ne, ngr, pictureBox1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Дійсно завершити роботу програми?",
                                "Вихід",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
