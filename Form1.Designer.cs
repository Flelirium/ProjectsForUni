namespace ShapeMaker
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
            panel1 = new Panel();
            openButton = new Button();
            SaveButton = new Button();
            clearbutton = new Button();
            Resize = new Button();
            move = new Button();
            redo = new Button();
            undo = new Button();
            colorButton = new Button();
            AddTriangle = new Button();
            AddCircle = new Button();
            AddRectangle = new Button();
            colorDialog1 = new ColorDialog();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.Controls.Add(openButton);
            panel1.Controls.Add(SaveButton);
            panel1.Controls.Add(clearbutton);
            panel1.Controls.Add(Resize);
            panel1.Controls.Add(move);
            panel1.Controls.Add(redo);
            panel1.Controls.Add(undo);
            panel1.Controls.Add(colorButton);
            panel1.Controls.Add(AddTriangle);
            panel1.Controls.Add(AddCircle);
            panel1.Controls.Add(AddRectangle);
            panel1.Location = new Point(-1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1116, 109);
            panel1.TabIndex = 0;
            // 
            // openButton
            // 
            openButton.Location = new Point(861, 66);
            openButton.Name = "openButton";
            openButton.Size = new Size(94, 29);
            openButton.TabIndex = 10;
            openButton.Text = "Open";
            openButton.UseVisualStyleBackColor = true;
            openButton.Click += openButton_Click;
            // 
            // SaveButton
            // 
            SaveButton.Location = new Point(861, 19);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(94, 29);
            SaveButton.TabIndex = 9;
            SaveButton.Text = "Save";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            // 
            // clearbutton
            // 
            clearbutton.Location = new Point(749, 41);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(94, 29);
            clearbutton.TabIndex = 8;
            clearbutton.Text = "Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // Resize
            // 
            Resize.Location = new Point(13, 66);
            Resize.Name = "Resize";
            Resize.Size = new Size(94, 29);
            Resize.TabIndex = 7;
            Resize.Text = "Resize";
            Resize.UseVisualStyleBackColor = true;
            Resize.Click += Resize_Click;
            // 
            // move
            // 
            move.Location = new Point(113, 66);
            move.Name = "move";
            move.Size = new Size(94, 29);
            move.TabIndex = 6;
            move.Text = "Move";
            move.UseVisualStyleBackColor = true;
            move.Click += move_Click;
            // 
            // redo
            // 
            redo.Location = new Point(978, 66);
            redo.Name = "redo";
            redo.Size = new Size(94, 29);
            redo.TabIndex = 5;
            redo.Text = "Redo";
            redo.UseVisualStyleBackColor = true;
            redo.Click += redo_Click;
            // 
            // undo
            // 
            undo.Location = new Point(978, 19);
            undo.Name = "undo";
            undo.Size = new Size(94, 29);
            undo.TabIndex = 4;
            undo.Text = "Undo";
            undo.UseVisualStyleBackColor = true;
            undo.Click += undo_Click;
            // 
            // colorButton
            // 
            colorButton.Location = new Point(60, 12);
            colorButton.Name = "colorButton";
            colorButton.Size = new Size(94, 29);
            colorButton.TabIndex = 3;
            colorButton.Text = "Color";
            colorButton.UseVisualStyleBackColor = true;
            colorButton.Click += colorButton_Click;
            // 
            // AddTriangle
            // 
            AddTriangle.Location = new Point(521, 15);
            AddTriangle.Name = "AddTriangle";
            AddTriangle.Size = new Size(100, 80);
            AddTriangle.TabIndex = 2;
            AddTriangle.Text = "Add Triangle";
            AddTriangle.UseVisualStyleBackColor = true;
            AddTriangle.Click += AddTriangle_Click;
            // 
            // AddCircle
            // 
            AddCircle.Location = new Point(254, 15);
            AddCircle.Name = "AddCircle";
            AddCircle.Size = new Size(100, 80);
            AddCircle.TabIndex = 0;
            AddCircle.Text = "Add Circle";
            AddCircle.UseVisualStyleBackColor = true;
            AddCircle.Click += AddCircle_Click;
            // 
            // AddRectangle
            // 
            AddRectangle.Location = new Point(383, 15);
            AddRectangle.Name = "AddRectangle";
            AddRectangle.Size = new Size(100, 80);
            AddRectangle.TabIndex = 1;
            AddRectangle.Text = "Add Rectangle";
            AddRectangle.UseVisualStyleBackColor = true;
            AddRectangle.Click += AddRectangle_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1115, 718);
            Controls.Add(panel1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "ShapeMaker V1";
            MouseDown += Form1_MouseDown;
            MouseMove += Form1_MouseMove;
            MouseUp += Form1_MouseUp;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button AddTriangle;
        private Button AddRectangle;
        private Button AddCircle;
        private ColorDialog colorDialog1;
        private Button colorButton;
        private Button redo;
        private Button undo;
        private Button Resize;
        private Button move;
        private Button clearbutton;
        private Button SaveButton;
        private Button openButton;
    }
}