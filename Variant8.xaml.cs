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
using System.Windows.Shapes;

namespace Практика_7
{
    /// <summary>
    /// Логика взаимодействия для Variant8.xaml
    /// </summary>
    public partial class Variant8 : Window
    {
        public Variant8()
        {
            InitializeComponent();
        }

        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            Lb.Content = null;
            if (!int.TryParse(Number_tb.Text, out int number))
            {
                MessageBox.Show("Неверный ввод!");
                return;
            }
            //другое какое-то изменение
            if (number < -999 || number > 999)
            {
                MessageBox.Show("Введите трехзначное число!");
                return;
            }
            if((number % 10) % 2 == 0)
            {
                Lb.Content = "Число четное";
            }
            else Lb.Content = "Число нечетное";
        }
    }
}
