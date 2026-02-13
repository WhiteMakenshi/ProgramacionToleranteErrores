namespace FormFallback
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtDollar = new TextBox();
            txtPeso = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 22);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 0;
            label1.Text = "Dólares";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 55);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 1;
            label2.Text = "Pesos";
            label2.Click += label2_Click;
            // 
            // txtDollar
            // 
            txtDollar.Location = new Point(88, 19);
            txtDollar.Name = "txtDollar";
            txtDollar.Size = new Size(220, 23);
            txtDollar.TabIndex = 2;
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(88, 52);
            txtPeso.Name = "txtPeso";
            txtPeso.ReadOnly = true;
            txtPeso.Size = new Size(220, 23);
            txtPeso.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(335, 19);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 4;
            button1.Text = "Convertir";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(txtPeso);
            Controls.Add(txtDollar);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtDollar;
        private TextBox txtPeso;
        private Button button1;
    }
}
