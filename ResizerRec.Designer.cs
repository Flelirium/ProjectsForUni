namespace ShapeMaker
{
    partial class ResizerRec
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
            WidthRec = new TextBox();
            submitForRectangle = new Button();
            HeightRec = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // WidthRec
            // 
            WidthRec.Location = new Point(121, 47);
            WidthRec.Name = "WidthRec";
            WidthRec.Size = new Size(125, 27);
            WidthRec.TabIndex = 0;
            // 
            // submitForRectangle
            // 
            submitForRectangle.Location = new Point(138, 206);
            submitForRectangle.Name = "submitForRectangle";
            submitForRectangle.Size = new Size(94, 29);
            submitForRectangle.TabIndex = 1;
            submitForRectangle.Text = "Submit";
            submitForRectangle.UseVisualStyleBackColor = true;
            submitForRectangle.Click += submitForRectangle_Click;
            // 
            // HeightRec
            // 
            HeightRec.Location = new Point(121, 123);
            HeightRec.Name = "HeightRec";
            HeightRec.Size = new Size(125, 27);
            HeightRec.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 50);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 3;
            label1.Text = "Width";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 126);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 4;
            label2.Text = "Height";
            // 
            // ResizerRec
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(375, 281);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(HeightRec);
            Controls.Add(submitForRectangle);
            Controls.Add(WidthRec);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ResizerRec";
            Text = "Resizer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox WidthRec;
        private Button submitForRectangle;
        private TextBox HeightRec;
        private Label label1;
        private Label label2;
    }
}