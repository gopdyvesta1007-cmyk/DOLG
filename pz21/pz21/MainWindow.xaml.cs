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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pz21
{
    public partial class MainWindow : Window
    {
        // Для задания 5
        private bool isWhiteBackground = true;

        // Для задания 8
        private bool isOriginalText = true;

        // Для задания 10 - заполняем список примерами
        public MainWindow()
        {
            InitializeComponent();

            // Заполняем ListBox для задания 10 примерами
            for (int i = 1; i <= 5; i++)
            {
                lbDeleteList.Items.Add($"Элемент {i}");
            }
        }

        // Задание 1: Кнопка-приветствие
        private void btnHello_Click(object sender, RoutedEventArgs e)
        {
            this.Title = "Привет!";
        }

        // Задание 2: Копирование текста
        private void btnCopy_Click(object sender, RoutedEventArgs e)
        {
            txtCopyDestination.Text = txtCopySource.Text;
        }

        // Задание 3: Очистить всё
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            txtClear1.Text = "";
            txtClear2.Text = "";
            txtClear3.Text = "";
        }

        // Задание 4: Скрывающаяся кнопка
        private void btnHide_Click(object sender, RoutedEventArgs e)
        {
            btnHide.Visibility = Visibility.Hidden;
        }

        // Задание 5: Переключатель цвета фона
        private void btnColorToggle_Click(object sender, RoutedEventArgs e)
        {
            var parentGrid = (sender as Button).Parent as Grid;
            if (isWhiteBackground)
            {
                parentGrid.Background = new SolidColorBrush(Colors.LightGray);
                isWhiteBackground = false;
            }
            else
            {
                parentGrid.Background = new SolidColorBrush(Colors.White);
                isWhiteBackground = true;
            }
        }

        // Задание 6: Сумма двух чисел
        private void btnSum_Click(object sender, RoutedEventArgs e)
        {
            double num1, num2;

            if (double.TryParse(txtNum1.Text, out num1) && double.TryParse(txtNum2.Text, out num2))
            {
                double sum = num1 + num2;
                tbResult.Text = $"Результат: {sum}";
            }
            else
            {
                tbResult.Text = "Результат: Ошибка! Введите числа";
            }
        }

        // Задание 7: Включи/выключи
        private void chkEnable_Changed(object sender, RoutedEventArgs e)
        {
            btnAction.IsEnabled = chkEnable.IsChecked == true;
        }

        // Задание 8: Смена текста на кнопке
        private void btnToggleText_Click(object sender, RoutedEventArgs e)
        {
            if (isOriginalText)
            {
                btnToggleText.Content = "Спасибо!";
                isOriginalText = false;
            }
            else
            {
                btnToggleText.Content = "Нажми меня";
                isOriginalText = true;
            }
        }

        // Задание 9: Список покупок
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtNewItem.Text))
            {
                lbShoppingList.Items.Add(txtNewItem.Text);
                txtNewItem.Text = "";
            }
        }

        // Задание 10: Удалить последнее
        private void btnDeleteLast_Click(object sender, RoutedEventArgs e)
        {
            if (lbDeleteList.Items.Count > 0)
            {
                lbDeleteList.Items.RemoveAt(lbDeleteList.Items.Count - 1);
            }
        }
    }
}