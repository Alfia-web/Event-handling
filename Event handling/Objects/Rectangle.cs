using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace Event_handling.Objects
{
    class Rectangle : BaseObject
    {
        private static Random rnd = new Random();
        private int fieldWidth;
        private int fieldHeight;
        private double time_end = 10;

        public Action<Rectangle> OnTimeOut;

        public Rectangle(float x, float y, float angle) : base(x, y, angle)
        {
        }
        public Rectangle(int fieldWidth, int fieldHeight) : base(0, 0, 0)
        {
            this.fieldWidth = fieldWidth;
            this.fieldHeight = fieldHeight;
            MoveToRandom();
        }

        public void MoveToRandom()
        {
            X = rnd.Next(20, fieldWidth - 50);
            Y = rnd.Next(20, fieldHeight - 50);
            Angle = rnd.Next(0, 360);
        }

        public override void Render(Graphics g)
        {
            g.FillRectangle(new SolidBrush(Color.FloralWhite), 0, 0, 50, 30);
            g.DrawRectangle(new Pen(Color.Wheat, 2), 0, 0, 50, 30);

            g.DrawString(
                ((int)time_end).ToString(),
                new Font("Verdana", 8),
                new SolidBrush(Color.Black), 
                10, 5 
            );
        }

        public override GraphicsPath GetGraphicsPath()
        {
            var path = base.GetGraphicsPath();
            path.AddRectangle(new RectangleF(0, 0, 50, 30));
            return path;
        }

        public void UpdateMyRecatngle()
        {
            time_end -= 0.05;
            if(time_end < 0)
            {
                time_end = 10;
                MoveToRandom();
                if (this.OnTimeOut != null)
                {
                    this.OnTimeOut(this);
                }
            }
        }

        public void ResetTimer()
        {
            time_end = 10;
        }
    }
}