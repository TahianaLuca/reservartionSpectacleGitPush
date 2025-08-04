using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reservartionSpectacle
{
    internal class DescriptionSeances : Form
    {
        public DescriptionSeances()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DescriptionSeances));
            label1 = new Label();
            dataGridViewDescriptionSeance = new DataGridView();
            dateTimePickerdateA = new DateTimePicker();
            dateTimePickerdateB = new DateTimePicker();
            button1 = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDescriptionSeance).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(312, 25);
            label1.Name = "label1";
            label1.Size = new Size(298, 37);
            label1.TabIndex = 0;
            label1.Text = "Description des seances";
            // 
            // dataGridViewDescriptionSeance
            // 
            dataGridViewDescriptionSeance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewDescriptionSeance.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllHeaders;
            dataGridViewDescriptionSeance.BackgroundColor = Color.White;
            dataGridViewDescriptionSeance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDescriptionSeance.Location = new Point(120, 144);
            dataGridViewDescriptionSeance.Name = "dataGridViewDescriptionSeance";
            dataGridViewDescriptionSeance.Size = new Size(849, 354);
            dataGridViewDescriptionSeance.TabIndex = 1;
            // 
            // dateTimePickerdateA
            // 
            dateTimePickerdateA.Location = new Point(446, 106);
            dateTimePickerdateA.Name = "dateTimePickerdateA";
            dateTimePickerdateA.Size = new Size(200, 23);
            dateTimePickerdateA.TabIndex = 2;
            // 
            // dateTimePickerdateB
            // 
            dateTimePickerdateB.Location = new Point(675, 106);
            dateTimePickerdateB.Name = "dateTimePickerdateB";
            dateTimePickerdateB.Size = new Size(200, 23);
            dateTimePickerdateB.TabIndex = 3;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 192, 192);
            button1.ForeColor = Color.White;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(894, 87);
            button1.Name = "button1";
            button1.Size = new Size(131, 51);
            button1.TabIndex = 4;
            button1.Text = "Rechercher";
            button1.TextImageRelation = TextImageRelation.ImageBeforeText;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(0, 192, 192);
            button2.Font = new Font("Segoe UI", 12F);
            button2.ForeColor = Color.White;
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(158, 78);
            button2.Name = "button2";
            button2.Size = new Size(149, 51);
            button2.TabIndex = 5;
            button2.Text = "Actualiser";
            button2.TextImageRelation = TextImageRelation.ImageBeforeText;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // DescriptionSeances
            // 
            BackColor = Color.White;
            ClientSize = new Size(1184, 561);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dateTimePickerdateB);
            Controls.Add(dateTimePickerdateA);
            Controls.Add(dataGridViewDescriptionSeance);
            Controls.Add(label1);
            MaximumSize = new Size(1200, 600);
            MinimumSize = new Size(1200, 600);
            Name = "DescriptionSeances";
            Load += DescriptionSeances_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewDescriptionSeance).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        private void DescriptionSeances_Load(object sender, EventArgs e)
        {
            SeanceModel mod = new SeanceModel();
            mod.afficherdescription(dataGridViewDescriptionSeance);
        }

        private Label label1;
        private DateTimePicker dateTimePickerdateA;
        private DateTimePicker dateTimePickerdateB;
        private Button button1;
        private Button button2;
        private DataGridView dataGridViewDescriptionSeance;

        private void button1_Click(object sender, EventArgs e)
        {
            SeanceModel mod = new SeanceModel();
            mod.rechercherpardate(dataGridViewDescriptionSeance, dateTimePickerdateA.Value.ToString("yyyy-MM-dd"), dateTimePickerdateB.Value.ToString("yyyy-MM-dd"));
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SeanceModel mod = new SeanceModel();
            mod.afficherdescription(dataGridViewDescriptionSeance);

        }
    }
}
