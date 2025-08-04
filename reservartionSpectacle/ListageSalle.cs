using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reservartionSpectacle
{
    internal class ListageSalle : Form
    {
        public ListageSalle()
        {

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Labelsallelibre = new Label();
            label1 = new Label();
            dateTimePicker1dateseance = new DateTimePicker();
            textBox1heureseance = new TextBox();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            SuspendLayout();
            // 
            // Labelsallelibre
            // 
            Labelsallelibre.AutoSize = true;
            Labelsallelibre.Font = new Font("Sitka Text", 12F, FontStyle.Bold);
            Labelsallelibre.Location = new Point(118, 204);
            Labelsallelibre.Name = "Labelsallelibre";
            Labelsallelibre.Size = new Size(99, 23);
            Labelsallelibre.TabIndex = 0;
            Labelsallelibre.Text = "Salle libre ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Text", 12F, FontStyle.Bold);
            label1.Location = new Point(591, 204);
            label1.Name = "label1";
            label1.Size = new Size(130, 23);
            label1.TabIndex = 0;
            label1.Text = "Salle Non libre";
            // 
            // dateTimePicker1dateseance
            // 
            dateTimePicker1dateseance.Location = new Point(351, 80);
            dateTimePicker1dateseance.Name = "dateTimePicker1dateseance";
            dateTimePicker1dateseance.Size = new Size(200, 23);
            dateTimePicker1dateseance.TabIndex = 1;
            // 
            // textBox1heureseance
            // 
            textBox1heureseance.Location = new Point(351, 125);
            textBox1heureseance.Name = "textBox1heureseance";
            textBox1heureseance.Size = new Size(191, 23);
            textBox1heureseance.TabIndex = 2;
            // 
            // button1
            // 
            button1.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Navy;
            button1.Location = new Point(387, 166);
            button1.Name = "button1";
            button1.Size = new Size(117, 38);
            button1.TabIndex = 3;
            button1.Text = "Effectuer";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 64, 0);
            label2.Location = new Point(118, 19);
            label2.Name = "label2";
            label2.Size = new Size(733, 33);
            label2.TabIndex = 4;
            label2.Text = "Situation des salles par dates et heures de seances";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Lucida Console", 9.75F, FontStyle.Bold);
            label3.Location = new Point(191, 88);
            label3.Name = "label3";
            label3.Size = new Size(133, 13);
            label3.TabIndex = 5;
            label3.Text = "Date de seance";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Lucida Console", 9.75F, FontStyle.Bold);
            label4.Location = new Point(191, 130);
            label4.Name = "label4";
            label4.Size = new Size(142, 13);
            label4.TabIndex = 5;
            label4.Text = "Heure de seance";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 30F);
            label5.Location = new Point(131, 272);
            label5.Name = "label5";
            label5.Size = new Size(0, 54);
            label5.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15F);
            label6.Location = new Point(98, 242);
            label6.Name = "label6";
            label6.Size = new Size(0, 28);
            label6.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 15F);
            label7.Location = new Point(577, 253);
            label7.Name = "label7";
            label7.Size = new Size(0, 28);
            label7.TabIndex = 8;
            // 
            // ListageSalle
            // 
            BackColor = Color.White;
            ClientSize = new Size(984, 561);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(textBox1heureseance);
            Controls.Add(dateTimePicker1dateseance);
            Controls.Add(label1);
            Controls.Add(Labelsallelibre);
            MaximumSize = new Size(1000, 600);
            MinimumSize = new Size(1000, 600);
            Name = "ListageSalle";
            Load += ListageSalle_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        private void ListageSalle_Load(object sender, EventArgs e)
        {
            
        }

        private Label Labelsallelibre;
        private Label label1;
        private DateTimePicker dateTimePicker1dateseance;
        private TextBox textBox1heureseance;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button button1;

        private void button1_Click(object sender, EventArgs e)
        {
            SeanceModel mod = new SeanceModel();
            label6.Text = mod.sallelibreDehors(dateTimePicker1dateseance.Value, textBox1heureseance.Text)+"\n"+ mod.sallelibreinterne(dateTimePicker1dateseance.Value.ToString("yyyy-MM-dd"), textBox1heureseance.Text) + "\n";
            label7.Text = mod.sallenonlibre(dateTimePicker1dateseance.Value.ToString("yyyy-MM-dd"), textBox1heureseance.Text);
        }
    }
}
