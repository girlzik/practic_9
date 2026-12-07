using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практика_7
{
    /// <summary>
    /// Класс спортсмена
    /// </summary>
    class Sportman
    {
        public string Name; //имя
        public string Sport; //вид спорта
        int win = 0; //кол-во побед
        double state = 80; //физическое состояние
        double energy = 100; //энергия
        //автоматически устанавливает 0 при отрицательном значении
        public int Win
        {
            get { return win;}
            set
            {
                if (value < 0)
                    win = 0;
                else win = value;
            }
        }
        //также устанавливает и 100 при бОльшем значении
        public double State
        {
            get { return state; }
            set
            {
                if (value < 0)
                    state = 0;
                else if (value > 100)
                    state = 100;
                else state = value;
            }
        }
        public double Energy
        {
            get { return energy; }
            set
            {
                if (value < 0)
                    energy = 0;
                else if (value > 100)
                    energy = 100;
                else energy = value;
            }
        }
        /// <summary>
        /// Конструктор класса
        /// </summary>
        /// <param name="n">Имя</param>
        /// <param name="s">Спорт</param>
        /// <param name="w">Победы</param>
        /// <param name="st">Физическое состояние</param>
        /// <param name="en">Энергия</param>
        public Sportman(string n, string s, int w, double st, double en)
        {
            Name = n;
            Sport = s;
            Win = w;
            State = st;
            Energy = en;
        }
        /// <summary>
        /// Информация о спортсмене
        /// </summary>
        /// <returns>возвращает строку с информацией</returns>
        public string Info()
        {
            return $"Имя: {Name}\nСпорт: {Sport}\nКол-во побед: {Win}\nФизическое состояние: {State}\nЭнергия: {Energy}";
        }
        /// <summary>
        /// Тренировки
        /// </summary>
        /// <param name="hours">кол-во часов тренировки </param>
        public void Traning(int hours)
        {
            State += 0.1 * hours;
            Energy -= 5;
            Info();
        }
        /// <summary>
        /// Участие в соревнованиях
        /// </summary>
        public void Sorev()
        {
            State += 15;
            Win++;
            Energy -= 10;
            Info();
        }
        /// <summary>
        /// Отдых
        /// </summary>
        public void Rest()
        {
            Energy += 20;
            State -= 5;
            Info();
        }
        /// <summary>
        /// Перезагрузка
        /// </summary>
        public void Overload()
        {
            Name = "Александр Попов";
            Sport = "Плавание";
            Win = 0;
            State = 50;
            Energy = 100;
            Info();
        }
        /// <summary>
        /// Реабилитация
        /// </summary>
        public void FullRest()
        {
            State += 20;
            Energy -= 10;
            Info();
        }
    }
}
