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
using Microsoft.VisualBasic;

namespace Практика_7
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {        
        Sportman sportman; //экземпляр класса Спортсмен
        public MainWindow()
        {
            InitializeComponent();
            //отключаем кнопочки, чтобы раньше времени не работали
            Training_btn.IsEnabled = false;
            Sorev_btn.IsEnabled = false;
            Rest_btn.IsEnabled = false;
            Overload_btn.IsEnabled = false;
            FullRest_btn.IsEnabled = false;            
        }
        /// <summary>
        /// Создание спортсмена
        /// </summary>
        private void Info_btn_Click(object sender, RoutedEventArgs e)
        {
            //если строки пустые или пробелы
            if(string.IsNullOrWhiteSpace(Fio_tb.Text) || string.IsNullOrWhiteSpace(Sport_tb.Text) ||
                string.IsNullOrWhiteSpace(Win_tb.Text) || string.IsNullOrWhiteSpace(State_tb.Text) ||
                string.IsNullOrWhiteSpace(Energy_tb.Text) )
            {
                MessageBox.Show("Неверный ввод!");
                return;
            }
            //если введено не число
            if(!int.TryParse(Win_tb.Text, out int win) ||
                !double.TryParse(State_tb.Text, out double state) ||
                !double.TryParse(Energy_tb.Text, out double energy))
            {
                MessageBox.Show("Неверный ввод!");
                return;
            }
            //если значения вышли из диапазона
            if(win<0 || state<0 || state>100 || energy <0 || energy>100)
            {
                MessageBox.Show("Неверный ввод!\nЗначения установлены по умолчанию");
            }
            sportman = new Sportman(Fio_tb.Text, Sport_tb.Text, win, state, energy);
            Info_lb.Content = sportman.Info();
            Training_btn.IsEnabled = true;
            Sorev_btn.IsEnabled = true;
            Rest_btn.IsEnabled = true;
            Overload_btn.IsEnabled = true;
            FullRest_btn.IsEnabled = true;
            //отключение ввода параметров
            Fio_tb.IsEnabled = false;
            Sport_tb.IsEnabled = false;
            Win_tb.IsEnabled = false;
            State_tb.IsEnabled = false;
            Energy_tb.IsEnabled = false;
        }
        /// <summary>
        /// Отдых
        /// </summary>
        private void Rest_btn_Click(object sender, RoutedEventArgs e)
        {
            if (sportman.State <= 5)
            {
                MessageBox.Show("Хватит отдыхать!\nИди тренируйся!!!");
                return;
            }
            else if (sportman.Energy >=100)
            {
                MessageBox.Show("Ты полон сил!\nИди тренируйся!!!");
                return;
            }
            sportman.Rest();
            Info_lb.Content = sportman.Info();
        }
        /// <summary>
        /// Тренировка
        /// </summary>
        private void Training_btn_Click(object sender, RoutedEventArgs e)
        {
            if (sportman.Energy < 5)
            {
                MessageBox.Show("Энергии нет!\nИди отдохни!!!");
                return;
            }
            string input = Interaction.InputBox("Введите количество часов тренировки:", "Тренировка", "1");
            if (string.IsNullOrWhiteSpace(input))
            {
                return; 
            }
            if (!int.TryParse(input, out int hours) || hours <= 0)
            {
                MessageBox.Show("Неверный ввод!");
                return;
            }
            sportman.Traning(hours);
            Info_lb.Content = sportman.Info();
        }
        /// <summary>
        /// Участие в соревнованиях
        /// </summary>
        private void Sorev_btn_Click(object sender, RoutedEventArgs e)
        {
            if(sportman.Energy<10)
            {
                MessageBox.Show("Энергии нет!\nИди отдохни!!!");
                return;
            }
            sportman.Sorev();
            Info_lb.Content = sportman.Info();
        }
        /// <summary>
        /// Перезагрузка спортсмена
        /// </summary>
        private void Overload_btn_Click(object sender, RoutedEventArgs e)
        {
            sportman.Overload();
            Info_lb.Content = sportman.Info();
        }
        /// <summary>
        /// Реабилитация
        /// </summary>
        private void FullRest_btn_Click(object sender, RoutedEventArgs e)
        {
            if (sportman.Energy < 10)
            {
                MessageBox.Show("Энергии нет!\nИди отдохни!!!");
                return;
            }
            sportman.FullRest();
            Info_lb.Content = sportman.Info();
        }
    }
}
