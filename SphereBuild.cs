using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using SharpGL;
using SharpGL.SceneGraph;
using SharpGL.SceneGraph.Effects;
using SharpGL.SceneGraph.Quadrics;

namespace SphereBuilder
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            Thread t = new Thread(new ThreadStart(StartForm));
            t.Start();
            Thread.Sleep(3000);
            InitializeComponent();
            readFromFile();
            t.Abort();
        }

        public void StartForm()
        {
            Application.Run(new splashScreen());
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            StreamWriter f = new StreamWriter("C:\\Users\\medve\\OneDrive\\Desktop\\SphereBuilder\\result.txt");
            f.WriteLine(agent);
            f.WriteLine(style);
            f.WriteLine(slicesCounter);
            f.WriteLine(stacksCounter);
            f.Close();

            Bitmap printscreen = new Bitmap(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);
            Graphics graphics = Graphics.FromImage(printscreen as Image);
            graphics.CopyFromScreen(520, 380, 630, 350, new Size(570,430));
            printscreen.Save(@"C:\Users\medve\OneDrive\Desktop\SphereBuilder\printscreen.jpg", System.Drawing.Imaging.ImageFormat.Jpeg);

            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        Point StatePoint;
        private void label1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left = this.Left + e.X - StatePoint.X;
                this.Top = this.Top + e.Y - StatePoint.Y;
            }
        }
        private void label1_MouseDown(object sender, MouseEventArgs e)
        {
            StatePoint = new Point(e.X, e.Y);
        }
        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left = this.Left + e.X - StatePoint.X;
                this.Top = this.Top + e.Y - StatePoint.Y;
            }
        }
        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            StatePoint = new Point(e.X, e.Y);
        }
        private void button2_MouseEnter(object sender, EventArgs e)
        {
            button2.ForeColor = Color.Black;
        }
        private void button2_MouseLeave(object sender, EventArgs e)
        {
            button2.ForeColor = Color.White;
        }

        private float rot = 10.0f;
        
        private int style = 0; // Стиль отображения сферы (точечный, линейный)
        private int stacksCounter = 20; // Кол-во поперечных линий, строящие плотность сферы
        private int slicesCounter = 20; // Кол-во продольных линий, строящие плтность сферы
        private float[] colorarr = { 0.1f, 0.7f, 0.1f }; // Цвет сферы
        private int agent = 13; // Радиус сферы


        void readFromFile() //Чтение параметров сферы, сохраненных после последнего закрытия сферы
        {
            StreamReader r = new StreamReader("result.txt");

            string line = r.ReadLine();
            bool success = int.TryParse(line, out agent);
            line = r.ReadLine();
            bool successs = int.TryParse(line, out style);
            line = r.ReadLine();
            bool successss = int.TryParse(line, out slicesCounter);
            line = r.ReadLine();
            bool successsss = int.TryParse(line, out stacksCounter);
            r.Close();
        }


        private void openGLControl1_Load(object sender, EventArgs e)
        {

        }
        private void openGLControl1_OpenGLDraw(object sender, SharpGL.RenderEventArgs args) // Динамическое слушание изменений сферы
        {

         

            OpenGL gl = openGLControl1.OpenGL;

            gl.Clear(OpenGL.GL_COLOR_BUFFER_BIT | OpenGL.GL_DEPTH_BUFFER_BIT);
            gl.LoadIdentity();


            gl.Translate(0.0f, 0.0f, -10.0f);
            gl.Rotate(rot, 0.0f, 0.1f, 0.0f);

            draw_sphere(gl, agent, style, stacksCounter, slicesCounter, colorarr);

            //draw_triangle(gl);



            gl.Flush();
            rot -= 3.0f;
        }

        string gg = "Линейный";
        public void draw_sphere(OpenGL gl, double agent, int style, int stacksCounter, int slicesCounter, float[] arrColor) // Метод для формирования и отображения сферы
        {

            GLColor glClr = new GLColor(0.0f, 0.0f, 1.0f, 0.1f);

            Sphere sphere = new SharpGL.SceneGraph.Quadrics.Sphere();

            sphere.Radius = agent/5;
            OpenGLAttributesEffect glEffect = new OpenGLAttributesEffect();
            glEffect.ColorBufferAttributes.ColorModeClearColor = glClr;
            glEffect.ColorBufferAttributes.ColorModeWriteMask = glClr;

            gl.Color(arrColor[0], arrColor[1], arrColor[2]);


            sphere.NormalGeneration = SharpGL.SceneGraph.Quadrics.Normals.Smooth;
            sphere.NormalOrientation = SharpGL.SceneGraph.Quadrics.Orientation.Outside;
            sphere.QuadricDrawStyle = SharpGL.SceneGraph.Quadrics.DrawStyle.Point;
            if (style == 1)
            {
                sphere.QuadricDrawStyle = SharpGL.SceneGraph.Quadrics.DrawStyle.Point;
                gg = "Точечный";
            }
            if (style == 2)
            {
                sphere.QuadricDrawStyle = SharpGL.SceneGraph.Quadrics.DrawStyle.Line;
                gg = "Линейный";
            }
            sphere.AddEffect(glEffect);


            sphere.CreateInContext(gl);

            sphere.Slices = slicesCounter;
            sphere.Stacks = stacksCounter;
            sphere.TextureCoords = false;

            sphere.PushObjectSpace(gl);
            sphere.Render(gl, SharpGL.SceneGraph.Core.RenderMode.Render);
            sphere.PopObjectSpace(gl);

            gl.End();
        }

        public void draw_triangle(OpenGL gl)
        {
            gl.Clear(OpenGL.GL_COLOR_BUFFER_BIT | OpenGL.GL_DEPTH_BUFFER_BIT);

           
            // Сдвигаем перо влево от центра и вглубь экрана
            //gl.Translate(0.0f, 0.0f, -5.0f);
            // Вращаем пирамиду вокруг ее оси Y

            // Рисуем треугольники - грани пирамиды
            gl.Begin(OpenGL.GL_TRIANGLES);

            // Front
            gl.Color(1.0f, 0.0f, 0.0f);
            gl.Vertex(0.0f, 1.0f, 0.0f);
            gl.Color(0.0f, 1.0f, 0.0f);
            gl.Vertex(-1.0f, -1.0f, 1.0f);
            gl.Color(0.0f, 0.0f, 1.0f);
            gl.Vertex(1.0f, -1.0f, 1.0f);
            // Right
            gl.Color(1.0f, 0.0f, 0.0f);
            gl.Vertex(0.0f, 1.0f, 0.0f);
            gl.Color(0.0f, 1.0f, 0.0f);
            gl.Vertex(1.0f, -1.0f, -1.0f);
            gl.Color(0.0f, 0.0f, 1.0f);
            gl.Vertex(1.0f, -1.0f, 1.0f);
            // Back
            gl.Color(1.0f, 0.0f, 0.0f);
            gl.Vertex(0.0f, 1.0f, 0.0f);
            gl.Color(0.0f, 1.0f, 0.0f);
            gl.Vertex(1.0f, -1.0f, -1.0f);
            gl.Color(0.0f, 0.0f, 1.0f);
            gl.Vertex(-1.0f, -1.0f, -1.0f);
            // Left
            gl.Color(1.0f, 0.0f, 0.0f);
            gl.Vertex(0.0f, 1.0f, 0.0f);
            gl.Color(0.0f, 1.0f, 0.0f);
            gl.Vertex(-1.0f, -1.0f, 1.0f);
            gl.Color(0.0f, 0.0f, 1.0f);
            gl.Vertex(-1.0f, -1.0f, -1.0f);

            gl.End();
        }

        public void drawTriangle(ref OpenGL glScene, float[] arrColor)
        {
            glScene.Begin(OpenGL.GL_TRIANGLES);


            glScene.Color(arrColor[0], arrColor[1], arrColor[2]);

            glScene.Vertex(1.2, 1.0, 2.0);


            glScene.End();
        }

        private void buttonPoint_Click(object sender, EventArgs e)
        {
            style = 1;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            style = 2;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            stacksCounter = trackBar1.Value;
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            slicesCounter = trackBar2.Value;
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            colorarr[0] = 0.1f;
            colorarr[1] = 0.1f;
            colorarr[2] = 0.9f;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            colorarr[0] = 0.1f;
            colorarr[1] = 0.9f;
            colorarr[2] = 0.1f;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            colorarr[0] = 0.9f;
            colorarr[1] = 0.1f;
            colorarr[2] = 0.1f;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            colorarr[0] = 0.9f;
            colorarr[1] = 0.9f;
            colorarr[2] = 0.1f;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            colorarr[0] = 0.9f;
            colorarr[1] = 0.9f;
            colorarr[2] = 0.9f;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            colorarr[0] = 0.9f;
            colorarr[1] = 0.1f;
            colorarr[2] = 0.9f;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string input = textBox1.Text;
            try
            {
                if (input != "")
                {
                    int chislo = Convert.ToInt32(input);
                }
            }
            catch
            {
                MessageBox.Show("Введено не число!", "Ошибка!");
                textBox1.Text = "";
            }
            
        }

        private void button10_Click(object sender, EventArgs e)
        {
            int radius = 1;
            if (textBox1 != null)
            {
                bool success = int.TryParse(textBox1.Text, out radius);
                if (success && radius != 0 && radius < 51) agent = radius;
            } 
            if(textBox1 == null || textBox1.Text == "")
            {
                MessageBox.Show("Field is empty!!!");
            }
            if(radius > 50)
            {
                MessageBox.Show("Радиус не может принимать значения больше 50");
                textBox1.Text = "";
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            
            var helper = new WordHelper("resultSphere.docx");

            var items = new Dictionary<string, string>
            {
                {"ORG", agent.ToString() },
                {"OOO", gg },
            };
            string imagePath = @"C:\Users\medve\OneDrive\Desktop\SphereBuilder\printscreen.jpg";

            helper.Process(items, imagePath);

            MessageBox.Show("Сохранено успешно");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            ServerAPI serv = new ServerAPI();
            int[] r = ServerAPI.GetMessageFromSocket(11000);
            if (r[0] != 228)
            {
                agent = r[0];
                
            }
            else
            {
                MessageBox.Show("Somethin is wrong with server");
                return;
            }

            if (r[1] == 1)
            {
                colorarr[0] = 0.9f;
                colorarr[1] = 0.1f;
                colorarr[2] = 0.9f;
            }
            stacksCounter = r[2];
            slicesCounter = r[3];
            MessageBox.Show("We get from Server : \nSphere Radius = " + r[0] + "\nSphere Color = Purple" + "\nSphere Stacks = " + r[2] + "\nSphere Slices = " + r[3]);

        }

        private void button13_Click(object sender, EventArgs e)
        {
            Process process = Process.Start("help.chm");
            int id = process.Id;
            Process tempProc = Process.GetProcessById(id);
            this.Visible = false;
            tempProc.WaitForExit();
            this.Visible = true;
        }
    }
}
