namespace reservartionSpectacle
{
    partial class modifiClient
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
            btnUpdateClient = new Button();
            contactUpdate = new TextBox();
            mailUpdate = new TextBox();
            prenomUpdate = new TextBox();
            nomUpdate = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            idUpdate = new TextBox();
            label6 = new Label();
            AnnulModification = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnUpdateClient
            // 
            btnUpdateClient.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnUpdateClient.BackColor = Color.MediumSeaGreen;
            btnUpdateClient.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnUpdateClient.ForeColor = Color.White;
            btnUpdateClient.Location = new Point(288, 352);
            btnUpdateClient.Name = "btnUpdateClient";
            btnUpdateClient.Size = new Size(156, 54);
            btnUpdateClient.TabIndex = 21;
            btnUpdateClient.Text = "Modifier";
            btnUpdateClient.UseVisualStyleBackColor = false;
            btnUpdateClient.Click += btnUpdateClient_Click;
            // 
            // contactUpdate
            // 
            contactUpdate.BackColor = Color.White;
            contactUpdate.Font = new Font("NSimSun", 12F, FontStyle.Bold);
            contactUpdate.Location = new Point(365, 300);
            contactUpdate.Name = "contactUpdate";
            contactUpdate.Size = new Size(212, 26);
            contactUpdate.TabIndex = 20;
            // 
            // mailUpdate
            // 
            mailUpdate.BackColor = Color.White;
            mailUpdate.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mailUpdate.Location = new Point(554, 216);
            mailUpdate.Name = "mailUpdate";
            mailUpdate.Size = new Size(211, 27);
            mailUpdate.TabIndex = 19;
            // 
            // prenomUpdate
            // 
            prenomUpdate.BackColor = Color.White;
            prenomUpdate.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            prenomUpdate.Location = new Point(180, 216);
            prenomUpdate.Name = "prenomUpdate";
            prenomUpdate.Size = new Size(204, 27);
            prenomUpdate.TabIndex = 18;
            // 
            // nomUpdate
            // 
            nomUpdate.BackColor = Color.White;
            nomUpdate.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nomUpdate.Location = new Point(554, 148);
            nomUpdate.Name = "nomUpdate";
            nomUpdate.Size = new Size(211, 27);
            nomUpdate.TabIndex = 17;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("NSimSun", 12F, FontStyle.Bold);
            label5.Location = new Point(271, 303);
            label5.Name = "label5";
            label5.Size = new Size(88, 16);
            label5.TabIndex = 16;
            label5.Text = "Contact :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("NSimSun", 12F, FontStyle.Bold);
            label4.Location = new Point(463, 219);
            label4.Name = "label4";
            label4.Size = new Size(79, 16);
            label4.TabIndex = 15;
            label4.Text = "E-mail :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("NSimSun", 12F, FontStyle.Bold);
            label3.Location = new Point(77, 219);
            label3.Name = "label3";
            label3.Size = new Size(79, 16);
            label3.TabIndex = 14;
            label3.Text = "Prenom :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("NSimSun", 12F, FontStyle.Bold);
            label2.Location = new Point(463, 151);
            label2.Name = "label2";
            label2.Size = new Size(52, 16);
            label2.TabIndex = 13;
            label2.Text = "Nom :";
            // 
            // idUpdate
            // 
            idUpdate.BackColor = Color.White;
            idUpdate.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            idUpdate.Location = new Point(180, 148);
            idUpdate.Name = "idUpdate";
            idUpdate.Size = new Size(204, 27);
            idUpdate.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("NSimSun", 12F, FontStyle.Bold);
            label6.Location = new Point(77, 151);
            label6.Name = "label6";
            label6.Size = new Size(106, 16);
            label6.TabIndex = 11;
            label6.Text = "ID Client :";
            // 
            // AnnulModification
            // 
            AnnulModification.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            AnnulModification.BackColor = Color.SeaGreen;
            AnnulModification.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            AnnulModification.ForeColor = Color.Red;
            AnnulModification.Location = new Point(504, 352);
            AnnulModification.Name = "AnnulModification";
            AnnulModification.Size = new Size(140, 54);
            AnnulModification.TabIndex = 22;
            AnnulModification.Text = "Annuler";
            AnnulModification.UseVisualStyleBackColor = false;
            AnnulModification.Click += AnnulModification_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Trebuchet MS", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(192, 0, 0);
            label1.Location = new Point(200, 57);
            label1.Name = "label1";
            label1.Size = new Size(486, 35);
            label1.TabIndex = 0;
            label1.Text = "Modification informations des Clients";
            // 
            // modifiClient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(863, 450);
            Controls.Add(AnnulModification);
            Controls.Add(btnUpdateClient);
            Controls.Add(contactUpdate);
            Controls.Add(mailUpdate);
            Controls.Add(prenomUpdate);
            Controls.Add(nomUpdate);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(idUpdate);
            Controls.Add(label6);
            Controls.Add(label1);
            Name = "modifiClient";
            Text = "modifiClient";
            Load += modifiClient_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnUpdateClient;
        private TextBox contactUpdate;
        private TextBox mailUpdate;
        private TextBox prenomUpdate;
        private TextBox nomUpdate;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox idUpdate;
        private Label label6;
        private Button AnnulModification;
        private Label label1;
    }
}