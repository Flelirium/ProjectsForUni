using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeMaker
{
    public interface InterfaceShapes
    {
        abstract double CalculateArea();
        abstract int GetParametersOne();
        abstract (int, int) GetParametersTwo();
        abstract void Draw(Graphics g);
        abstract void ColorChange(Color newColor);
        abstract Color ColorChange();
        abstract bool Contains(Point point);

        abstract Point A { get; set; }

        abstract void Move(int dx, int dy);
    }
}
