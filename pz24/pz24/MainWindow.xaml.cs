using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace pz24
{
    public partial class MainWindow : Window
    {
        private DateTime lastClickTime;
        private const double doubleClickTime = 300;

        public MainWindow()
        {
            InitializeComponent();
            GenerateRandomText();
            LoadSampleTasks();
            CreateTestImage();
        }

        private void CreateTestImage()
        {
            DrawingVisual drawingVisual = new DrawingVisual();
            using (DrawingContext drawingContext = drawingVisual.RenderOpen())
            {
                drawingContext.DrawRectangle(Brushes.LightBlue, new Pen(Brushes.Blue, 2), new Rect(0, 0, 200, 150));
                FormattedText text = new FormattedText("Тестовое изображение", System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 14, Brushes.Black, 96);
                drawingContext.DrawText(text, new Point(20, 60));
            }
            RenderTargetBitmap bitmap = new RenderTargetBitmap(200, 150, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(drawingVisual);
            myImage.Source = bitmap;

            StackPanel tooltipPanel = new StackPanel();
            tooltipPanel.Children.Add(new TextBlock { Text = "Важно!", Foreground = Brushes.Red, FontWeight = FontWeights.Bold });
            tooltipPanel.Children.Add(new TextBlock { Text = "Это важное изображение с переносом текста", TextWrapping = TextWrapping.Wrap, Width = 150 });
            myImage.ToolTip = tooltipPanel;
        }

        private void GenerateRandomText()
        {
            Random random = new Random();
            for (int i = 0; i < 20; i++)
            {
                TextBlock textBlock = new TextBlock();
                textBlock.Text = i + 1 + ". Строка текста номер " + (i + 1) + " со случайным числом " + random.Next(1000);
                textBlock.Margin = new Thickness(5);
                textBlock.TextWrapping = TextWrapping.Wrap;
                stackPanelContent.Children.Add(textBlock);
            }
        }

        private void LoadSampleTasks()
        {
            listBoxTasks.Items.Add("Купить молоко (Средний)");
            listBoxTasks.Items.Add("Сделать отчет (Высокий)");
            listBoxTasks.Items.Add("Позвонить маме (Низкий)");
            listBoxTasks.Items.Add("Записаться к врачу (Высокий)");
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            popupMessage.IsOpen = true;
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(2);
            timer.Tick += (s, args) =>
            {
                popupMessage.IsOpen = false;
                timer.Stop();
            };
            timer.Start();
        }

        private void Expander_Expanded(object sender, RoutedEventArgs e)
        {
            groupBox.Background = Brushes.LightGray;
        }

        private void Expander_Collapsed(object sender, RoutedEventArgs e)
        {
            groupBox.Background = Brushes.White;
        }

        private void BtnScrollToTop_Click(object sender, RoutedEventArgs e)
        {
            scrollViewer.ScrollToTop();
        }

        private void ScrollViewer_MouseEnter(object sender, MouseEventArgs e)
        {
            ScrollBar scrollBar = scrollViewer.Template.FindName("PART_VerticalScrollBar", scrollViewer) as ScrollBar;
            if (scrollBar != null)
            {
                scrollBar.Width = 20;
            }
        }

        private void ScrollViewer_MouseLeave(object sender, MouseEventArgs e)
        {
            ScrollBar scrollBar = scrollViewer.Template.FindName("PART_VerticalScrollBar", scrollViewer) as ScrollBar;
            if (scrollBar != null)
            {
                scrollBar.Width = double.NaN;
            }
        }

        private void UpdateStats()
        {
            TextRange textRange = new TextRange(richTextBox.Document.ContentStart, richTextBox.Document.ContentEnd);
            string text = textRange.Text;

            int charCount = 0;
            int wordCount = 0;

            if (!string.IsNullOrEmpty(text))
            {
                charCount = text.Replace("\r", "").Replace("\n", "").Replace("\t", "").Replace(" ", "").Length;

                string[] words = text.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                wordCount = words.Length;
            }

            txtStats.Text = "Символов: " + charCount + ", Слов: " + wordCount;
        }

        private void RichTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateStats();
        }

        private void RichTextBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (!richTextBox.Selection.IsEmpty)
            {
                bool isBold = richTextBox.Selection.GetPropertyValue(TextElement.FontWeightProperty).Equals(FontWeights.Bold);
                bool isItalic = richTextBox.Selection.GetPropertyValue(TextElement.FontStyleProperty).Equals(FontStyles.Italic);
                btnBold.IsChecked = isBold;
                btnItalic.IsChecked = isItalic;
            }
        }

        private void BtnGetPlainText_Click(object sender, RoutedEventArgs e)
        {
            TextRange textRange = new TextRange(richTextBox.Document.ContentStart, richTextBox.Document.ContentEnd);
            MessageBox.Show(textRange.Text, "Простой текст");
        }

        private void BtnBold_Click(object sender, RoutedEventArgs e)
        {
            if (!richTextBox.Selection.IsEmpty)
            {
                if (richTextBox.Selection.GetPropertyValue(TextElement.FontWeightProperty).Equals(FontWeights.Bold))
                {
                    richTextBox.Selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Normal);
                    btnBold.IsChecked = false;
                }
                else
                {
                    richTextBox.Selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Bold);
                    btnBold.IsChecked = true;
                }
                richTextBox.Focus();
            }
        }

        private void BtnItalic_Click(object sender, RoutedEventArgs e)
        {
            if (!richTextBox.Selection.IsEmpty)
            {
                if (richTextBox.Selection.GetPropertyValue(TextElement.FontStyleProperty).Equals(FontStyles.Italic))
                {
                    richTextBox.Selection.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Normal);
                    btnItalic.IsChecked = false;
                }
                else
                {
                    richTextBox.Selection.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Italic);
                    btnItalic.IsChecked = true;
                }
                richTextBox.Focus();
            }
        }

        private void TxtStats_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if ((DateTime.Now - lastClickTime).TotalMilliseconds < doubleClickTime)
            {
                Clipboard.SetText(txtStats.Text);
                MessageBox.Show("Статистика скопирована");
            }
            lastClickTime = DateTime.Now;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            string task = txtNewTask.Text.Trim();
            if (string.IsNullOrEmpty(task))
            {
                MessageBox.Show("Введите задачу");
                return;
            }
            ComboBoxItem item = cmbPriority.SelectedItem as ComboBoxItem;
            string priority = item.Content.ToString();
            listBoxTasks.Items.Add(task + " (" + priority + ")");
            txtNewTask.Clear();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (listBoxTasks.SelectedItem != null)
            {
                listBoxTasks.Items.Remove(listBoxTasks.SelectedItem);
            }
            else
            {
                MessageBox.Show("Выберите задачу");
            }
        }
    }
}