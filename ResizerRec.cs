using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ShapeMaker
{
    public partial class ResizerRec : Form
    {
        private Rectangle target;

        public ResizerRec(Rectangle rectangle)
        {
            InitializeComponent();
            this.target = rectangle;
        }

        private void submitForRectangle_Click(object sender, EventArgs e)
        {
            int newWidth, newHeight;

            if (int.TryParse(WidthRec.Text, out newWidth) && int.TryParse(HeightRec.Text, out newHeight) && newWidth > 0 && newWidth > 0)
            {
                target.Width = newWidth;
                target.Height = newHeight;

                Form1.resizeOrMove = null;
                this.DialogResult = DialogResult.OK;
            }
            MessageBox.Show("The Area is: " + this.target.CalculateArea().ToString("F2"), "Rectangle Area");
            this.Close();
        }
    }
}
