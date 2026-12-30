using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        Button[] buttons = new Button[10];
        //Image currentWidget = new();

        public MainWindow()
        {
            InitializeComponent();
            buttons = [_1, _2, _3, _4, _5, _6, _7];
        }

        private void OpenFileManager(object sender, RoutedEventArgs e)
        {
            var fileContent = string.Empty;
            var filePath = string.Empty;

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png, *.jpg, *.gif)|*.png;*.jpg;*.gif";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() == true)
            {
                //Get the path of specified file
                filePath = openFileDialog.FileName;

                //Read the contents of the file into a stream
                var fileStream = openFileDialog.OpenFile();

                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.StreamSource = fileStream;
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();
                ImageBrush imagebrush = new ImageBrush(bitmap);

                foreach (Button button in buttons)
                {
                    if (button.Background == null)
                    {
                        button.Background = imagebrush;
                        break;
                    }
                }
            }
        }

        private void UseImage(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if(button?.Background != null)
            {
                ImageBrush imageBrush = (ImageBrush)button.Background;

                SpawnWidget(imageBrush.ImageSource);

                

            }
        }

        private void SpawnWidget(ImageSource imagePath)
        {
            Widget widget = new Widget(imagePath);

            widget.Left = 500;
            widget.Top = 300;

            widget.Show();
        }

        // Source - https://stackoverflow.com/a/15779942
        // Posted by Erti-Chris Eelmaa
        // Retrieved 2026-12-28, License - CC BY-SA 3.0

        private static BitmapFrame CreateResizedImage(ImageSource source, int width, int height, int margin)
        {
            var rect = new Rect(margin, margin, width - margin * 2, height - margin * 2);

            var group = new DrawingGroup();
            RenderOptions.SetBitmapScalingMode(group, BitmapScalingMode.HighQuality);
            group.Children.Add(new ImageDrawing(source, rect));

            var drawingVisual = new DrawingVisual();
            using (var drawingContext = drawingVisual.RenderOpen())
                drawingContext.DrawDrawing(group);

            var resizedImage = new RenderTargetBitmap(
                width, height,         // Resized dimensions
                96, 96,                // Default DPI values
                PixelFormats.Default); // Default pixel format
            resizedImage.Render(drawingVisual);

            return BitmapFrame.Create(resizedImage);
        }


    }
}
