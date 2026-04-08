using Event_handling.Objects;
using System.Drawing.Drawing2D;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;
namespace Event_handling
{
    public partial class Form1 : Form
    {
        List<BaseObject> objects = new();
        Player player;
        Marker marker;
        Image background;
        Objects.Rectangle obj_to_die;
        int coints;
        public Form1()
        {
            InitializeComponent();

            player = new Player(pictureBox1.Width / 2, pictureBox1.Height / 2, 0);
            obj_to_die = new Objects.Rectangle(pictureBox1.Width, pictureBox1.Height);

            player.OnOverlap += (p, obj) =>
            {
                //txtLog.Text = $"[{DateTime.Now:HH:mm:ss:ff}] Игрок пересекся с {obj}\n" + txtLog.Text;
            };

            player.OnMarkerOverlap += (m) =>
            {
                objects.Remove(m);
                marker = null;
            };

            player.OnObjToDieOverlap += (r) =>
            {
                r.MoveToRandom();
                coints++;
                countCoint.Text = $"Очки: {coints} =D";
                txtLog.Text = $"[{DateTime.Now:HH:mm:ss:ff}] Игрок пересекся с {obj_to_die}\n" + txtLog.Text;
                happyTxt.Visible = true;
                r.ResetTimer();
            };

            obj_to_die.OnTimeOut += (t) =>
            {
                txtLog.Text = $"[{DateTime.Now:HH:mm:ss:ff}] Игрок не успел пересечь {obj_to_die}\n" + txtLog.Text;
            };

            marker = new Marker(pictureBox1.Width / 2 + 50, pictureBox1.Height / 2 + 50, 0);

            objects.Add(player);
            objects.Add(marker);
            objects.Add(obj_to_die);
            background = Image.FromFile("C:\\Users\\Othersis\\Desktop\\ИРНИТУ\\2 курс\\Технологии программирования\\Event handling\\Event handling\\Properties\\i.jpg");
        }

        private void pbMain_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.DrawImage(background, 0, 0, pictureBox1.Width, pictureBox1.Height);

            updatePlayer();

            foreach (var obj in objects.ToList())
            {
                if (obj != player && player.Overlaps(obj, g))
                {
                    player.Overlap(obj);
                    obj.Overlap(player);

                }
            }

            foreach (var obj in objects)
            {
                if (obj is Objects.Rectangle rect)
                {
                    rect.UpdateMyRecatngle();
                }
                g.Transform = obj.GetTransform();
                obj.Render(g);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            pictureBox1.Invalidate();
        }

        private void updatePlayer()
        {
            if (marker != null)
            {
                float dx = marker.X - player.X;
                float dy = marker.Y - player.Y;
                float length = MathF.Sqrt(dx * dx + dy * dy);
                dx /= length;
                dy /= length;
                player.vX += dx * 0.5f;
                player.vY += dy * 0.5f;
            }
            player.Angle = 90 - MathF.Atan2(player.vX, player.vY) * 180 / MathF.PI;
            player.vX *= 0.9f;
            player.vY *= 0.9f;
            player.X += player.vX;
            player.Y += player.vY;
        }


        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            happyTxt.Visible = false;
            if (marker == null)
            {
                marker = new Marker(0, 0, 0);
                objects.Add(marker);
            }

            marker.X = e.X;
            marker.Y = e.Y;
        }

        private void happyTxt_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
