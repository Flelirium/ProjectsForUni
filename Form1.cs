using System.CodeDom.Compiler;
using System.Drawing.Text;
using static System.Net.Mime.MediaTypeNames;

namespace ShapeMaker
{
    public partial class Form1 : Form
    {
        private List<InterfaceShapes> shapes = new List<InterfaceShapes>();
        private Stack<InterfaceShapes> undoStack = new Stack<InterfaceShapes>();
        private Stack<InterfaceShapes> redoStack = new Stack<InterfaceShapes>();
        private string selectedShape = "Circle";
        private Color selectedColor = Color.Red;
        public static bool? resizeOrMove = null;

        InterfaceShapes? shapeOfChoice;
        Point lastMousePosition;
        bool isDragging = false;

        public Form1()
        {
            InitializeComponent();
            this.Paint += new PaintEventHandler(Form1_Paint);
            this.MouseClick += Form1_MouseClick;

        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            foreach (var shape in shapes)
            {
                shape.Draw(g);

            }
        }


        private void AddRectangle_Click(object sender, EventArgs e)
        {
            selectedShape = "Rectangle";
            resizeOrMove = null;
        }

        private void AddCircle_Click(object sender, EventArgs e)
        {
            selectedShape = "Circle";
            resizeOrMove = null;
        }

        private void AddTriangle_Click(object sender, EventArgs e)
        {
            selectedShape = "Triangle";
            resizeOrMove = null;
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            if (MouseButtons.Left == e.Button && resizeOrMove == null)
            {
                InterfaceShapes newShape = null;


                switch (selectedShape)
                {
                    case "Circle":

                        newShape = new Circle(e.Location, selectedColor, 100);
                        break;

                    case "Rectangle":

                        newShape = new Rectangle(e.Location, selectedColor, 100, 50);
                        break;

                    case "Triangle":

                        newShape = new Triangle(e.Location, selectedColor, 100, 100);
                        break;
                }

                if (newShape != null)
                {
                    shapes.Add(newShape);
                    undoStack.Push(newShape);
                    redoStack.Clear();
                    this.Invalidate();
                }
            }
        }

        private void colorButton_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                selectedColor = colorDialog1.Color;

                if (shapeOfChoice != null)
                {
                    shapeOfChoice.ColorChange(selectedColor);
                    Invalidate();
                }
            }
        }

        private void undo_Click(object sender, EventArgs e)
        {
            resizeOrMove = null;
            if (shapes.Count <= 0)
            {
                MessageBox.Show("Can't undo anymore");
            }
            else if (shapes.Count > 0)
            {
                InterfaceShapes shape = shapes[^1];
                shapes.RemoveAt(shapes.Count - 1);
                redoStack.Push(shape);
                Invalidate();
            }
        }

        private void redo_Click(object sender, EventArgs e)
        {
            resizeOrMove = null;
            if (redoStack.Count > 0)
            {
                InterfaceShapes shape = redoStack.Pop();
                shapes.Add(shape);
                undoStack.Push(shape);
                Invalidate();
            }
            else if (redoStack.Count <= 0)
            {
                MessageBox.Show("Can't redo anymore");
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (MouseButtons.Right == e.Button && resizeOrMove == false)
            {
                shapeOfChoice = shapes
              .Where(shape => shape.Contains(e.Location))
              .LastOrDefault();

                if (shapeOfChoice != null)
                {
                    lastMousePosition = e.Location;
                    isDragging = true;
                }
            }
            else if (MouseButtons.Right == e.Button && resizeOrMove == true)
            {
                shapeOfChoice = shapes
              .Where(shape => shape.Contains(e.Location))
              .LastOrDefault();
                if (shapeOfChoice != null)
                {
                    switch (shapeOfChoice.GetType().Name)
                    {
                        case "Circle":

                            if (shapeOfChoice is Circle circle)
                            {
                                ResizerCir resizerCir = new ResizerCir(circle);
                                if (resizerCir.ShowDialog() == DialogResult.OK)
                                {
                                    shapeOfChoice = null;
                                    Invalidate();
                                }
                            }
                            break;

                        case "Rectangle":

                            if (shapeOfChoice is Rectangle rectangle)
                            {
                                ResizerRec resizerRec = new ResizerRec(rectangle);
                                if (resizerRec.ShowDialog() == DialogResult.OK)
                                {
                                    shapeOfChoice = null;
                                    Invalidate();
                                }
                            }
                            break;

                        case "Triangle":

                            if (shapeOfChoice is Triangle triangle)
                            {
                                ResizerTri resizerTri = new ResizerTri(triangle);
                                if (resizerTri.ShowDialog() == DialogResult.OK)
                                {
                                    shapeOfChoice = null;
                                    Invalidate();
                                }
                            }
                            break;
                        default:
                            MessageBox.Show("Invalid Shape");
                            break;
                    }
                }
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (MouseButtons.Right == e.Button && resizeOrMove == false)
            {
                if (isDragging && shapeOfChoice != null)
                {
                    int dx = e.X - lastMousePosition.X;
                    int dy = e.Y - lastMousePosition.Y;

                    shapeOfChoice.Move(dx, dy);
                    lastMousePosition = e.Location;
                    this.Invalidate();
                }
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (MouseButtons.Right == e.Button && resizeOrMove == false)
            {
                if (shapeOfChoice != null)
                {
                    shapeOfChoice = null;
                }
                isDragging = false;
            }
        }

        private void move_Click(object sender, EventArgs e)
        {
            if (resizeOrMove == null)
            {
                resizeOrMove = false;
            }
            else
            {
                resizeOrMove = null;
            }
        }

        private void Resize_Click(object sender, EventArgs e)
        {
            if (resizeOrMove == null)
            {
                resizeOrMove = true;
            }
            else
            {
                resizeOrMove = null;
            }
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            shapes.Clear();
            Invalidate();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            string fileContent = "";
            foreach (var shape in shapes)
            {
                fileContent += shape.GetType().Name + '\n';
                fileContent += shape.A.X.ToString() + '\n';
                fileContent += shape.A.Y.ToString() + '\n';
                fileContent += shape.ColorChange().ToArgb().ToString() + '\n';

                switch (shape.GetType().Name.ToString())
                {
                    case "Triangle":

                        (int, int) tempTri = shape.GetParametersTwo();
                        fileContent += tempTri.Item1.ToString() + '\n';
                        fileContent += tempTri.Item2.ToString() + '\n';
                        break;

                    case "Rectangle":

                        (int, int) tempRec = shape.GetParametersTwo();
                        fileContent += tempRec.Item1.ToString() + '\n';
                        fileContent += tempRec.Item2.ToString() + '\n';
                        break;

                    case "Circle":

                        fileContent += shape.GetParametersOne().ToString() + '\n';
                        break;
                    default:
                        MessageBox.Show("Not Working");
                        break;

                }
            }
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text File|*.txt";
            saveFileDialog.Title = "Save the file";
            saveFileDialog.ShowDialog();

            if (saveFileDialog.FileName != "")
            {

                File.Create(saveFileDialog.FileName).Close();
                using (StreamWriter writer = File.AppendText(saveFileDialog.FileName))
                {
                    writer.Write(fileContent);
                }
            }
        }

        private void openButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Open the file";

            string[] rawData;
            string[] data;
            string filePath = "";

            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog.FileName;
                rawData = File.ReadAllLines(filePath);
                data = rawData;
                
                shapes.Clear();
                undoStack.Clear();
                redoStack.Clear();
                Invalidate();

                for(int i = 0; i < data.Length;)
                {
                    InterfaceShapes importShape;
                    switch (data[i])
                    {
                        case "Triangle":

                            Point pointTri = new Point(int.Parse(data[i+1]), int.Parse(data[i+2]));
                            selectedColor = Color.FromArgb(int.Parse(data[i+3]));
                            int _baseTri = int.Parse(data[i+4]);
                            int _heightTri = int.Parse(data[i+5]);
                            importShape = new Triangle(pointTri, selectedColor, _baseTri, _heightTri);
                            shapes.Add(importShape);
                            i += 6;
                            break;
                        case "Rectangle":

                            Point pointRec = new Point(int.Parse(data[i + 1]), int.Parse(data[i + 2]));
                            selectedColor = Color.FromArgb(int.Parse(data[i + 3]));
                            int _widthRec = int.Parse(data[i + 4]);
                            int _heightRec = int.Parse(data[i + 5]);
                            importShape = new Rectangle(pointRec, selectedColor, _widthRec, _heightRec);
                            shapes.Add(importShape);
                            i += 6;
                            break;
                        case "Circle":

                            Point pointCir = new Point(int.Parse(data[i + 1]), int.Parse(data[i + 2]));
                            selectedColor = Color.FromArgb(int.Parse(data[i + 3]));
                            int _radiusCir = int.Parse(data[i + 4]);
                            importShape = new Circle(pointCir, selectedColor, _radiusCir);
                            shapes.Add(importShape);
                            i += 5;
                            break;
                        default:
                            i++;
                            break;
                    }
                    Invalidate();
                }
            }
        }
    }
}