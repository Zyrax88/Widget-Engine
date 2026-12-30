using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;


namespace WpfApp1
{
    public partial class Widget : Window
    {

        bool isRezising = false;

        Point previousMousePosition = new Point(0,0);

        private enum ResizeSnapPoints
        {
           TopLeft,
           Up,
           TopRight,
           Left,
           BottomLeft,
           Down,
           BottomRight,
           Right,
        }

        private ResizeSnapPoints snapPoint;


        public Widget(ImageSource imagePath)
        {
            InitializeComponent();

            CharacterImage.Source = imagePath;

            CharacterImage.MouseMove += Widget_MouseMove;
            CharacterImage.MouseUp += Widget_MouseUp;
            CharacterImage.MouseDown += Widget_MouseDown;
        }

        private void Widget_MouseMove(object sender, MouseEventArgs e)
        {

            Point mousePos = e.GetPosition(CharacterImage);

            double width = CharacterImage.ActualWidth;
            double height = CharacterImage.ActualHeight;

            double borderSize = 10d;

            bool left = mousePos.X <= borderSize;
            bool right = mousePos.X >= width - borderSize;

            bool up = mousePos.Y <= borderSize;
            bool down = mousePos.Y >= height - borderSize;

            CharacterImage.Cursor = Cursors.Arrow;

            if (left || right)
            {
                CharacterImage.Cursor = Cursors.SizeWE;
            }

            if (up || down)
            {
                CharacterImage.Cursor = Cursors.SizeNS;
            }

            if ((up & right) || (down && left))
            {
                CharacterImage.Cursor = Cursors.SizeNESW;
            }
            else if((up & left) || (down & right))
            {
                CharacterImage.Cursor = Cursors.SizeNWSE;
            }


            if (e.LeftButton != MouseButtonState.Pressed) return;


            if (!isRezising)
            {
                DragMove();
                return;
            }

            ResizeWidget();
        }

        private void ResizeWidget()
        {
            Point currentMousePos = PointToScreen(Mouse.GetPosition(this));

            Vector movement = currentMousePos - previousMousePosition;

            previousMousePosition = currentMousePos;

            switch (snapPoint)
            {
                case ResizeSnapPoints.TopLeft:
                    Left += movement.X;
                    Top += movement.Y;
                    Width -= movement.X;
                    Height -= movement.Y;
                    break;

                case ResizeSnapPoints.Up:
                    Top += movement.Y;
                    Height -= movement.Y;
                    break;

                case ResizeSnapPoints.TopRight:
                    Top += movement.Y;
                    Width += movement.X;
                    Height -= movement.Y;
                    break;

                case ResizeSnapPoints.Left:
                    Left += movement.X;
                    Width -= movement.X;
                    break;

                case ResizeSnapPoints.Right:
                    Width += movement.X;
                    break;

                case ResizeSnapPoints.BottomLeft:
                    Left += movement.X;
                    Width -= movement.X;
                    Height += movement.Y;
                    break;

                case ResizeSnapPoints.Down:
                    Height += movement.Y;
                    break;

                case ResizeSnapPoints.BottomRight:
                    Width += movement.X;
                    Height += movement.Y;
                    break;
            }
        }

        private void Widget_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point mousePos = e.GetPosition(CharacterImage);

            double width = CharacterImage.ActualWidth;
            double height = CharacterImage.ActualHeight;

            double borderSize = 10d;

            bool left = mousePos.X <= borderSize;
            bool right = mousePos.X >= width - borderSize;

            bool up = mousePos.Y <= borderSize;
            bool down = mousePos.Y >= height - borderSize;

            isRezising = right || left || down || up;
            CharacterImage.CaptureMouse();

            if (!isRezising) return;

            previousMousePosition = PointToScreen(Mouse.GetPosition(this));

            if (left && up)
            {
                snapPoint = ResizeSnapPoints.TopLeft;
                return;
            }
            else if (right & up)
            {
                snapPoint = ResizeSnapPoints.TopRight;
                return;
            }
            else if (left & down)
            {
                snapPoint = ResizeSnapPoints.BottomLeft;
                return;
            }
            else if (right & down)
            {
                snapPoint = ResizeSnapPoints.BottomRight;
                return;
            }
            else if (right)
            {
                snapPoint = ResizeSnapPoints.Right;
                return;
            }
            else if (left)
            {
                snapPoint = ResizeSnapPoints.Left;
                return;
            }
            else if (up)
            {
                snapPoint = ResizeSnapPoints.Up;
                return;
            }
            else if (down)
            {
                snapPoint = ResizeSnapPoints.Down;
                return;
            }

        }

        private void Widget_MouseUp(object sender, MouseButtonEventArgs e)
        {
            CharacterImage.ReleaseMouseCapture();
            isRezising = false;
        }

    }
}
