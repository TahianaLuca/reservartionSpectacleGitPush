namespace reservartionSpectacle
{
    partial class ModifierSeance
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            comboBoxidSpectacleMod = new ComboBox();
            comboBoxidSalMod = new ComboBox();
            heureseanceMod = new TextBox();
            label5 = new Label();
            ModifiSeance = new Button();
            dateseanceMod = new DateTimePicker();
            label6 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            idSeanceMod = new TextBox();
            label1 = new Label();
            AnnulModifSeance = new Button();
            SuspendLayout();
            // 
            // comboBoxidSpectacleMod
            // 
            comboBoxidSpectacleMod.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxidSpectacleMod.FormattingEnabled = true;
            comboBoxidSpectacleMod.Location = new Point(142, 213);
            comboBoxidSpectacleMod.Name = "comboBoxidSpectacleMod";
            comboBoxidSpectacleMod.Size = new Size(209, 28);
            comboBoxidSpectacleMod.TabIndex = 42;
            // 
            // comboBoxidSalMod
            // 
            comboBoxidSalMod.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxidSalMod.FormattingEnabled = true;
            comboBoxidSalMod.Location = new Point(606, 134);
            comboBoxidSalMod.Name = "comboBoxidSalMod";
            comboBoxidSalMod.Size = new Size(206, 28);
            comboBoxidSalMod.TabIndex = 41;
            // 
            // heureseanceMod
            // 
            heureseanceMod.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            heureseanceMod.Location = new Point(384, 287);
            heureseanceMod.Name = "heureseanceMod";
            heureseanceMod.Size = new Size(196, 27);
            heureseanceMod.TabIndex = 40;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("NSimSun", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(218, 292);
            label5.Name = "label5";
            label5.Size = new Size(160, 16);
            label5.TabIndex = 39;
            label5.Text = "Heure de Seance :";
            // 
            // ModifiSeance
            // 
            ModifiSeance.BackColor = Color.SeaGreen;
            ModifiSeance.FlatStyle = FlatStyle.Flat;
            ModifiSeance.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            ModifiSeance.ForeColor = Color.White;
            ModifiSeance.Location = new Point(218, 343);
            ModifiSeance.Name = "ModifiSeance";
            ModifiSeance.Size = new Size(148, 53);
            ModifiSeance.TabIndex = 38;
            ModifiSeance.Text = "Modifier";
            ModifiSeance.UseVisualStyleBackColor = false;
            ModifiSeance.Click += ModifiSeance_Click;
            // 
            // dateseanceMod
            // 
            dateseanceMod.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateseanceMod.Location = new Point(606, 219);
            dateseanceMod.Name = "dateseanceMod";
            dateseanceMod.Size = new Size(206, 27);
            dateseanceMod.TabIndex = 37;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Red;
            label6.Location = new Point(229, 41);
            label6.Name = "label6";
            label6.Size = new Size(418, 29);
            label6.TabIndex = 36;
            label6.Text = "Modifier des Informations de Seances";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("NSimSun", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(507, 226);
            label4.Name = "label4";
            label4.Size = new Size(61, 16);
            label4.TabIndex = 35;
            label4.Text = "Date :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("NSimSun", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(503, 139);
            label3.Name = "label3";
            label3.Size = new Size(97, 16);
            label3.TabIndex = 34;
            label3.Text = "Id Salle :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("NSimSun", 12F, FontStyle.Bold);
            label2.Location = new Point(26, 219);
            label2.Name = "label2";
            label2.Size = new Size(133, 16);
            label2.TabIndex = 33;
            label2.Text = "ID Spectacle :";
            // 
            // idSeanceMod
            // 
            idSeanceMod.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            idSeanceMod.Location = new Point(142, 136);
            idSeanceMod.Name = "idSeanceMod";
            idSeanceMod.Size = new Size(209, 27);
            idSeanceMod.TabIndex = 32;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("NSimSun", 12F, FontStyle.Bold);
            label1.Location = new Point(26, 135);
            label1.Name = "label1";
            label1.Size = new Size(106, 16);
            label1.TabIndex = 31;
            label1.Text = "ID Séance :";
            // 
            // AnnulModifSeance
            // 
            AnnulModifSeance.BackColor = Color.SeaGreen;
            AnnulModifSeance.FlatStyle = FlatStyle.Flat;
            AnnulModifSeance.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            AnnulModifSeance.ForeColor = Color.Red;
            AnnulModifSeance.Location = new Point(517, 343);
            AnnulModifSeance.Name = "AnnulModifSeance";
            AnnulModifSeance.Size = new Size(144, 53);
            AnnulModifSeance.TabIndex = 43;
            AnnulModifSeance.Text = "Annuler";
            AnnulModifSeance.UseVisualStyleBackColor = false;
            AnnulModifSeance.Click += AnnulModifSeance_Click;
            // 
            // ModifierSeance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(884, 461);
            Controls.Add(AnnulModifSeance);
            Controls.Add(comboBoxidSpectacleMod);
            Controls.Add(comboBoxidSalMod);
            Controls.Add(heureseanceMod);
            Controls.Add(label5);
            Controls.Add(ModifiSeance);
            Controls.Add(dateseanceMod);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(idSeanceMod);
            Controls.Add(label1);
            MaximumSize = new Size(900, 500);
            MinimumSize = new Size(900, 500);
            Name = "ModifierSeance";
            Text = "ModifierSeance";
            Load += ModifierSeance_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxidSpectacleMod;
        private ComboBox comboBoxidSalMod;
        private TextBox heureseanceMod;
        private Label label5;
        private Button ModifiSeance;
        private DateTimePicker dateseanceMod;
        private Label label6;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox idSeanceMod;
        private Label label1;
        private Button AnnulModifSeance;
    }
}