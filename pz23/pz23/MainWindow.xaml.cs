using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pz23
{
    public partial class MainWindow : Window
    {
        private int value = 5;
        private DoubleAnimation moveAnim;
        private Storyboard moveStory;
        private RotateTransform rotateTransform;
        private DoubleAnimation rotateAnim;
        private Storyboard rotateStory;

        public MainWindow()
        {
            InitializeComponent();
            InitAnimations();
        }

        private void ClickBtn_Click(object sender, RoutedEventArgs e)
        {
            int count = int.Parse(CounterText.Text);
            CounterText.Text = (count + 1).ToString();
        }

        private void UpBtn_Click(object sender, RoutedEventArgs e)
        {
            if (value < 10)
            {
                value++;
                ValueText.Text = value.ToString();
            }
        }

        private void DownBtn_Click(object sender, RoutedEventArgs e)
        {
            if (value > 0)
            {
                value--;
                ValueText.Text = value.ToString();
            }
        }

        private void PowerBtn_Click(object sender, RoutedEventArgs e)
        {
            if (PowerBtn.IsChecked == true)
            {
                PowerBtn.Content = "Включено";
                Background = new SolidColorBrush(Colors.LightGreen);
            }
            else
            {
                PowerBtn.Content = "Выключено";
                Background = new SolidColorBrush(Colors.LightGray);
            }
        }

        private void FormatChk_Click(object sender, RoutedEventArgs e)
        {
            if (BoldChk.IsChecked == true)
                SampleTxt.FontWeight = FontWeights.Bold;
            else
                SampleTxt.FontWeight = FontWeights.Normal;

            if (ItalicChk.IsChecked == true)
                SampleTxt.FontStyle = FontStyles.Italic;
            else
                SampleTxt.FontStyle = FontStyles.Normal;
        }

        private void LevelRb_Click(object sender, RoutedEventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb != null)
                LevelText.Text = "Выбран: " + rb.Content.ToString();
        }

        private void Filter_Click(object sender, RoutedEventArgs e)
        {
            string result = "";
            bool isFruits = FruitsRb.IsChecked == true;
            bool isRed = RedChk.IsChecked == true;
            bool isRound = RoundChk.IsChecked == true;

            if (isFruits)
            {
                if (isRed && isRound) result = "Яблоко";
                else if (isRed) result = "Вишня";
                else if (isRound) result = "Апельсин";
                else result = "Банан";
            }
            else
            {
                if (isRed && isRound) result = "Помидор";
                else if (isRed) result = "Перец";
                else if (isRound) result = "Лук";
                else result = "Огурец";
            }

            FilterResult.Text = result;
        }

        private void InitAnimations()
        {
            moveAnim = new DoubleAnimation();
            moveAnim.From = 10;
            moveAnim.To = 700;
            moveAnim.Duration = TimeSpan.FromSeconds(2);
            moveAnim.AutoReverse = true;
            moveAnim.RepeatBehavior = RepeatBehavior.Forever;

            moveStory = new Storyboard();
            Storyboard.SetTarget(moveAnim, MyShape);
            Storyboard.SetTargetProperty(moveAnim, new PropertyPath("(Canvas.Left)"));
            moveStory.Children.Add(moveAnim);

            rotateTransform = new RotateTransform();
            MyShape.RenderTransform = rotateTransform;
            MyShape.RenderTransformOrigin = new Point(0.5, 0.5);

            rotateAnim = new DoubleAnimation();
            rotateAnim.From = 0;
            rotateAnim.To = 360;
            rotateAnim.Duration = TimeSpan.FromSeconds(0.8);
            rotateAnim.RepeatBehavior = RepeatBehavior.Forever;

            rotateStory = new Storyboard();
            Storyboard.SetTarget(rotateAnim, rotateTransform);
            Storyboard.SetTargetProperty(rotateAnim, new PropertyPath(RotateTransform.AngleProperty));
            rotateStory.Children.Add(rotateAnim);
        }

        private void MoveBtn_Click(object sender, RoutedEventArgs e)
        {
            moveStory.Begin();
        }

        private void RotateBtn_Click(object sender, RoutedEventArgs e)
        {
            rotateStory.Begin();
            System.Windows.Input.Mouse.Capture(RotateBtn);
            RotateBtn.PreviewMouseLeftButtonUp += (s, args) =>
            {
                rotateStory.Stop();
                System.Windows.Input.Mouse.Capture(null);
            };
        }

        private void VisibleBtn_Click(object sender, RoutedEventArgs e)
        {
            if (VisibleBtn.IsChecked == true)
            {
                MyShape.Visibility = Visibility.Collapsed;
                VisibleBtn.Content = "Показать";
            }
            else
            {
                MyShape.Visibility = Visibility.Visible;
                VisibleBtn.Content = "Скрыть";
            }
        }

        private void ShadowChk_Click(object sender, RoutedEventArgs e)
        {
            if (ShadowChk.IsChecked == true)
                MyShape.Effect = new System.Windows.Media.Effects.DropShadowEffect();
            else
                MyShape.Effect = null;
        }

        private void ColorRb_Click(object sender, RoutedEventArgs e)
        {
            if (RedColorRb.IsChecked == true)
                MyShape.Fill = new SolidColorBrush(Colors.Red);
            else if (BlueColorRb.IsChecked == true)
                MyShape.Fill = new SolidColorBrush(Colors.Blue);
            else if (GreenColorRb.IsChecked == true)
                MyShape.Fill = new SolidColorBrush(Colors.Green);
        }
    }
}