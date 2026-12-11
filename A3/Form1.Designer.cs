namespace A3
{
    partial class Form1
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
            lblReviewInput = new Label();
            txtReviewInput = new TextBox();
            btnEvaluate = new Button();
            lblConfidence = new Label();
            txtToxicConfidence = new TextBox();
            txtNonToxicConfidence = new TextBox();
            txtRetrainInput = new TextBox();
            btnRetrain = new Button();
            rbToxic = new RadioButton();
            rbNonToxic = new RadioButton();
            txtOriginalAccuracy = new TextBox();
            txtNewAccuracy = new TextBox();
            lblToxic = new Label();
            lblNonToxic = new Label();
            lblOriginalAccuracy = new Label();
            lblNewAccuracy = new Label();
            SuspendLayout();
            // 
            // lblReviewInput
            // 
            lblReviewInput.AutoSize = true;
            lblReviewInput.Location = new Point(45, 39);
            lblReviewInput.Name = "lblReviewInput";
            lblReviewInput.Size = new Size(75, 15);
            lblReviewInput.TabIndex = 0;
            lblReviewInput.Text = "Review Input";
            // 
            // txtReviewInput
            // 
            txtReviewInput.Location = new Point(45, 57);
            txtReviewInput.Name = "txtReviewInput";
            txtReviewInput.Size = new Size(282, 23);
            txtReviewInput.TabIndex = 1;
            // 
            // btnEvaluate
            // 
            btnEvaluate.Location = new Point(333, 57);
            btnEvaluate.Name = "btnEvaluate";
            btnEvaluate.Size = new Size(75, 23);
            btnEvaluate.TabIndex = 2;
            btnEvaluate.Text = "Evaluate";
            btnEvaluate.UseVisualStyleBackColor = true;
            btnEvaluate.Click += btnEvaluate_Click;
            // 
            // lblConfidence
            // 
            lblConfidence.AutoSize = true;
            lblConfidence.Location = new Point(692, 39);
            lblConfidence.Name = "lblConfidence";
            lblConfidence.Size = new Size(68, 15);
            lblConfidence.TabIndex = 3;
            lblConfidence.Text = "Confidence";
            // 
            // txtToxicConfidence
            // 
            txtToxicConfidence.Location = new Point(660, 58);
            txtToxicConfidence.Name = "txtToxicConfidence";
            txtToxicConfidence.ReadOnly = true;
            txtToxicConfidence.Size = new Size(100, 23);
            txtToxicConfidence.TabIndex = 4;
            txtToxicConfidence.TextChanged += txtGoodConfidence_TextChanged;
            // 
            // txtNonToxicConfidence
            // 
            txtNonToxicConfidence.Location = new Point(660, 99);
            txtNonToxicConfidence.Name = "txtNonToxicConfidence";
            txtNonToxicConfidence.ReadOnly = true;
            txtNonToxicConfidence.Size = new Size(100, 23);
            txtNonToxicConfidence.TabIndex = 5;
            // 
            // txtRetrainInput
            // 
            txtRetrainInput.Location = new Point(45, 183);
            txtRetrainInput.Name = "txtRetrainInput";
            txtRetrainInput.ReadOnly = true;
            txtRetrainInput.Size = new Size(282, 23);
            txtRetrainInput.TabIndex = 6;
            // 
            // btnRetrain
            // 
            btnRetrain.Location = new Point(333, 183);
            btnRetrain.Name = "btnRetrain";
            btnRetrain.Size = new Size(75, 23);
            btnRetrain.TabIndex = 7;
            btnRetrain.Text = "Retrain";
            btnRetrain.UseVisualStyleBackColor = true;
            btnRetrain.Click += btnRetrain_Click;
            // 
            // rbToxic
            // 
            rbToxic.AutoSize = true;
            rbToxic.Location = new Point(132, 225);
            rbToxic.Name = "rbToxic";
            rbToxic.Size = new Size(58, 19);
            rbToxic.TabIndex = 8;
            rbToxic.TabStop = true;
            rbToxic.Text = "TOXIC";
            rbToxic.UseVisualStyleBackColor = true;
            // 
            // rbNonToxic
            // 
            rbNonToxic.AutoSize = true;
            rbNonToxic.Location = new Point(218, 225);
            rbNonToxic.Name = "rbNonToxic";
            rbNonToxic.Size = new Size(90, 19);
            rbNonToxic.TabIndex = 9;
            rbNonToxic.TabStop = true;
            rbNonToxic.Text = "NON-TOXIC";
            rbNonToxic.UseVisualStyleBackColor = true;
            // 
            // txtOriginalAccuracy
            // 
            txtOriginalAccuracy.Location = new Point(660, 183);
            txtOriginalAccuracy.Name = "txtOriginalAccuracy";
            txtOriginalAccuracy.ReadOnly = true;
            txtOriginalAccuracy.Size = new Size(100, 23);
            txtOriginalAccuracy.TabIndex = 10;
            // 
            // txtNewAccuracy
            // 
            txtNewAccuracy.Location = new Point(660, 225);
            txtNewAccuracy.Name = "txtNewAccuracy";
            txtNewAccuracy.ReadOnly = true;
            txtNewAccuracy.Size = new Size(100, 23);
            txtNewAccuracy.TabIndex = 11;
            // 
            // lblToxic
            // 
            lblToxic.AutoSize = true;
            lblToxic.Location = new Point(611, 65);
            lblToxic.Name = "lblToxic";
            lblToxic.Size = new Size(34, 15);
            lblToxic.TabIndex = 12;
            lblToxic.Text = "Toxic";
            // 
            // lblNonToxic
            // 
            lblNonToxic.AutoSize = true;
            lblNonToxic.Location = new Point(583, 107);
            lblNonToxic.Name = "lblNonToxic";
            lblNonToxic.Size = new Size(62, 15);
            lblNonToxic.TabIndex = 13;
            lblNonToxic.Text = "Non-Toxic";
            // 
            // lblOriginalAccuracy
            // 
            lblOriginalAccuracy.AutoSize = true;
            lblOriginalAccuracy.Location = new Point(544, 186);
            lblOriginalAccuracy.Name = "lblOriginalAccuracy";
            lblOriginalAccuracy.Size = new Size(101, 15);
            lblOriginalAccuracy.TabIndex = 14;
            lblOriginalAccuracy.Text = "Original Accuracy";
            // 
            // lblNewAccuracy
            // 
            lblNewAccuracy.AutoSize = true;
            lblNewAccuracy.Location = new Point(562, 233);
            lblNewAccuracy.Name = "lblNewAccuracy";
            lblNewAccuracy.Size = new Size(83, 15);
            lblNewAccuracy.TabIndex = 15;
            lblNewAccuracy.Text = "New Accuracy";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 308);
            Controls.Add(lblNewAccuracy);
            Controls.Add(lblOriginalAccuracy);
            Controls.Add(lblNonToxic);
            Controls.Add(lblToxic);
            Controls.Add(txtNewAccuracy);
            Controls.Add(txtOriginalAccuracy);
            Controls.Add(rbNonToxic);
            Controls.Add(rbToxic);
            Controls.Add(btnRetrain);
            Controls.Add(txtRetrainInput);
            Controls.Add(txtNonToxicConfidence);
            Controls.Add(txtToxicConfidence);
            Controls.Add(lblConfidence);
            Controls.Add(btnEvaluate);
            Controls.Add(txtReviewInput);
            Controls.Add(lblReviewInput);
            Name = "Form1";
            Text = "ML Toxic and Non-Toxic Comments Dataset";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblReviewInput;
        private TextBox txtReviewInput;
        private Button btnEvaluate;
        private Label lblConfidence;
        private TextBox txtToxicConfidence;
        private TextBox txtNonToxicConfidence;
        private TextBox txtRetrainInput;
        private Button btnRetrain;
        private RadioButton rbToxic;
        private RadioButton rbNonToxic;
        private TextBox txtOriginalAccuracy;
        private TextBox txtNewAccuracy;
        private Label lblToxic;
        private Label lblNonToxic;
        private Label lblOriginalAccuracy;
        private Label lblNewAccuracy;
    }
}