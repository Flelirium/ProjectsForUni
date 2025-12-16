namespace ShapeMaker
{
    partial class ResizerTri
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
            BaseTri = new TextBox();
            submitForTriangle = new Button();
            HeightTri = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // BaseTri
            // 
            BaseTri.Location = new Point(121, 47);
            BaseTri.Name = "BaseTri";
            BaseTri.Size = new Size(125, 27);
            BaseTri.TabIndex = 0;
            // 
            // submitForTriangle
            // 
            submitForTriangle.Location = new Point(138, 206);
            submitForTriangle.Name = "submitForTriangle";
            submitForTriangle.Size = new Size(94, 29);
            submitForTriangle.TabIndex = 1;
            submitForTriangle.Text = "Submit";
            submitForTriangle.UseVisualStyleBackColor = true;
            submitForTriangle.Click += submitForTriangle_Click;
            // 
            // HeightTri
            // 
            HeightTri.Location = new Point(121, 123);
            HeightTri.Name = "HeightTri";
            HeightTri.Size = new Size(125, 27);
            HeightTri.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 50);
            label1.Name = "label1";
            label1.Size = new Size(40, 20);
            label1.TabIndex = 3;
            label1.Text = "Base";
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
            // ResizerTri
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(375, 281);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(HeightTri);
            Controls.Add(submitForTriangle);
            Controls.Add(BaseTri);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ResizerTri";
            Text = "Resizer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox BaseTri;
        private Button submitForTriangle;
        private TextBox HeightTri;
        private Label label1;
        private Label label2;
    }
}