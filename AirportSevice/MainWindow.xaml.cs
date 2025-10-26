using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AirportSevice
{
    //Электронный сервис аэропорта.
    //Приложение WPF.
    //Необходимая информация для хранения.
    //Рейсы, города, пасажиры и билеты, аэропорты.
    //Необходимый результат:
    //Сформировать основные сущности приложения.
    //Настроить контекст БД с использованием FluentApi и Configuration.
    //Приложение должно иметь возможность отображать основную информацию и бд,
    //применить механизм Lazy Loading.
    //Обязательно использовать асинхронность.
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}