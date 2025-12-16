using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeMaker
{
    public abstract class Shapes : InterfaceShapes
    {
        private Point Pos;
        private Color colorOfChoice;

        public Point A
        {
            get
            {
                return Pos;
            }
            set
            {
             Pos.X = value.X;
             Pos.Y = value.Y;
            }
        }
   
        public Color colorOfShape
        {
            get
            {
               return colorOfChoice;
            }
            set
            {
                colorOfChoice = value;
            }
        }


        public Shapes(Point Pos, Color color)
        {
            A = Pos;
            
            colorOfShape = color; ; 
        }

        public abstract double CalculateArea();

        public abstract int GetParametersOne();
        public abstract (int, int) GetParametersTwo();

        public abstract void Draw(Graphics g);

        public virtual void ColorChange(Color newColor)
        {
            colorOfShape = newColor;
        }

        public virtual Color ColorChange()
        {
            return colorOfShape;
        }
        public abstract bool Contains(Point point);

        public abstract void Move(int dx,int dy);
    }
}
