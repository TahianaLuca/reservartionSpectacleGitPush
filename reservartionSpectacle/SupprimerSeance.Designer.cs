namespace reservartionSpectacle
{
    partial class SupprimerSeance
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
            progressBarSupSeance = new ProgressBar();
            label1 = new Label();
            supDefinitiveSeance = new Button();
            annulSupSeance = new Button();
            labelidSeance = new Label();
            labelLoading = new Label();
            SuspendLayout();
            // 
            // progressBarSupSeance
            // 
            progressBarSupSeance.Location = new Point(135, 207);
            progressBarSupSeance.Name = "progressBarSupSeance";
            progressBarSupSeance.Size = new Size(209, 30);
            progressBarSupSeance.TabIndex = 11;
            progressBarSupSeance.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(78, 23);
            label1.Name = "label1";
            label1.Size = new Size(327, 24);
            label1.TabIndex = 9;
            label1.Text = "Voulez-vous vraiement supprimer  ?";
            // 
            // supDefinitiveSeance
            // 
            supDefinitiveSeance.BackColor = SystemColors.HotTrack;
            supDefinitiveSeance.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            supDefinitiveSeance.ForeColor = Color.FromArgb(224, 224, 224);
            supDefinitiveSeance.Location = new Point(78, 128);
            supDefinitiveSeance.Name = "supDefinitiveSeance";
            supDefinitiveSeance.Size = new Size(101, 40);
            supDefinitiveSeance.TabIndex = 8;
            supDefinitiveSeance.Text = "Oui";
            supDefinitiveSeance.UseVisualStyleBackColor = false;
            supDefinitiveSeance.Click += supDefinitiveSeance_Click;
            // 
            // annulSupSeance
            // 
            annulSupSeance.BackColor = SystemColors.HotTrack;
            annulSupSeance.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            annulSupSeance.ForeColor = Color.FromArgb(224, 224, 224);
            annulSupSeance.Location = new Point(297, 128);
            annulSupSeance.Name = "annulSupSeance";
            annulSupSeance.Size = new Size(98, 40);
            annulSupSeance.TabIndex = 7;
            annulSupSeance.Text = "Non";
            annulSupSeance.UseVisualStyleBackColor = false;
            annulSupSeance.Click += annulSupSeance_Click;
            // 
            // labelidSeance
            // 
            labelidSeance.AutoSize = true;
            labelidSeance.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelidSeance.ForeColor = Color.Indigo;
            labelidSeance.Location = new Point(211, 72);
            labelidSeance.Name = "labelidSeance";
            labelidSeance.Size = new Size(0, 30);
            labelidSeance.TabIndex = 12;
            // 
            // labelLoading
            // 
            labelLoading.AutoSize = true;
            labelLoading.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLoading.Location = new Point(211, 174);
            labelLoading.Name = "labelLoading";
            labelLoading.Size = new Size(0, 17);
            labelLoading.TabIndex = 13;
            // 
            // SupprimerSeance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(510, 290);
            Controls.Add(labelLoading);
            Controls.Add(labelidSeance);
            Controls.Add(progressBarSupSeance);
            Controls.Add(label1);
            Controls.Add(supDefinitiveSeance);
            Controls.Add(annulSupSeance);
            Name = "SupprimerSeance";
            Text = "SupprimerSeance";
            Load += SupprimerSeance_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar progressBarSupSeance;
        private Label label1;
        private Button supDefinitiveSeance;
        private Button annulSupSeance;
        private Label labelidSeance;
        private Label labelLoading;
    }
}