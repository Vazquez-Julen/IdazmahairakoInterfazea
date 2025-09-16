namespace IdazmahairakoInterfazea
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
            TbTextua = new RichTextBox();
            BtnEsaldi1 = new Button();
            BtnEsaldi4 = new Button();
            BtnEsaldi2 = new Button();
            BtnEsaldi5 = new Button();
            BtnEsaldi3 = new Button();
            BtnLotu = new Button();
            BtnGarbitu = new Button();
            SuspendLayout();
            // 
            // TbTextua
            // 
            TbTextua.Location = new Point(202, 45);
            TbTextua.Name = "TbTextua";
            TbTextua.Size = new Size(529, 185);
            TbTextua.TabIndex = 1;
            TbTextua.Text = "";
            // 
            // BtnEsaldi1
            // 
            BtnEsaldi1.Location = new Point(108, 286);
            BtnEsaldi1.Name = "BtnEsaldi1";
            BtnEsaldi1.Size = new Size(139, 55);
            BtnEsaldi1.TabIndex = 2;
            BtnEsaldi1.Text = "Esaldi 1";
            BtnEsaldi1.UseVisualStyleBackColor = true;
            BtnEsaldi1.Click += BtnEsaldi1_Click;
            // 
            // BtnEsaldi4
            // 
            BtnEsaldi4.Enabled = false;
            BtnEsaldi4.Location = new Point(108, 413);
            BtnEsaldi4.Name = "BtnEsaldi4";
            BtnEsaldi4.Size = new Size(139, 55);
            BtnEsaldi4.TabIndex = 3;
            BtnEsaldi4.Text = "Esaldi 4";
            BtnEsaldi4.UseVisualStyleBackColor = true;
            BtnEsaldi4.Click += BtnEsaldi4_Click;
            // 
            // BtnEsaldi2
            // 
            BtnEsaldi2.Enabled = false;
            BtnEsaldi2.Location = new Point(396, 286);
            BtnEsaldi2.Name = "BtnEsaldi2";
            BtnEsaldi2.Size = new Size(139, 55);
            BtnEsaldi2.TabIndex = 4;
            BtnEsaldi2.Text = "Esaldi 2";
            BtnEsaldi2.UseVisualStyleBackColor = true;
            BtnEsaldi2.Click += BtnEsaldi2_Click;
            // 
            // BtnEsaldi5
            // 
            BtnEsaldi5.Enabled = false;
            BtnEsaldi5.Location = new Point(396, 414);
            BtnEsaldi5.Name = "BtnEsaldi5";
            BtnEsaldi5.Size = new Size(139, 55);
            BtnEsaldi5.TabIndex = 5;
            BtnEsaldi5.Text = "Esaldi 5";
            BtnEsaldi5.UseVisualStyleBackColor = true;
            BtnEsaldi5.Click += BtnEsaldi5_Click;
            // 
            // BtnEsaldi3
            // 
            BtnEsaldi3.Enabled = false;
            BtnEsaldi3.Location = new Point(666, 286);
            BtnEsaldi3.Name = "BtnEsaldi3";
            BtnEsaldi3.Size = new Size(139, 56);
            BtnEsaldi3.TabIndex = 6;
            BtnEsaldi3.Text = "Esaldi 3";
            BtnEsaldi3.UseVisualStyleBackColor = true;
            BtnEsaldi3.Click += BtnEsaldi3_Click;
            // 
            // BtnLotu
            // 
            BtnLotu.Enabled = false;
            BtnLotu.Location = new Point(666, 413);
            BtnLotu.Name = "BtnLotu";
            BtnLotu.Size = new Size(139, 56);
            BtnLotu.TabIndex = 7;
            BtnLotu.Text = "Lotu";
            BtnLotu.UseVisualStyleBackColor = true;
            BtnLotu.Click += BtnLotu_Click;
            // 
            // BtnGarbitu
            // 
            BtnGarbitu.Location = new Point(244, 498);
            BtnGarbitu.Name = "BtnGarbitu";
            BtnGarbitu.Size = new Size(449, 56);
            BtnGarbitu.TabIndex = 8;
            BtnGarbitu.Text = "Garbitu";
            BtnGarbitu.UseVisualStyleBackColor = true;
            BtnGarbitu.Click += BtnGarbitu_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(931, 566);
            Controls.Add(BtnGarbitu);
            Controls.Add(BtnLotu);
            Controls.Add(BtnEsaldi3);
            Controls.Add(BtnEsaldi5);
            Controls.Add(BtnEsaldi2);
            Controls.Add(BtnEsaldi4);
            Controls.Add(BtnEsaldi1);
            Controls.Add(TbTextua);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox TbTextua;
        private Button BtnEsaldi1;
        private Button BtnEsaldi4;
        private Button BtnEsaldi2;
        private Button BtnEsaldi5;
        private Button BtnEsaldi3;
        private Button BtnLotu;
        private Button BtnGarbitu;
    }
}
