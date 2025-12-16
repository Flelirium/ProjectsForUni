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
    public partial class ResizerTri : Form
    {
        private Triangle target;
        public ResizerTri(Triangle triangle)
        {
            InitializeComponent();
            this.target = triangle;
        }

        private void submitForTriangle_Click(object sender, EventArgs e)
        {
            int newBase, newHeight;

            if (int.TryParse(BaseTri.Text, out newBase) && int.TryParse(HeightTri.Text, out newHeight) && newBase > 0 && newHeight > 0)
            {
                target.Base = newBase;
                target.Height = newHeight;

                Form1.resizeOrMove = null;
                this.DialogResult = DialogResult.OK;
            }
            MessageBox.Show("The Area is: " + this.target.CalculateArea().ToString("F2"), "Triangle Area");
            this.Close();
        }
    }
}
