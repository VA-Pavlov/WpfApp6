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

namespace WpfApp6
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List <Dog> dogs = new List <Dog> (); 
        public MainWindow()
        {
            InitializeComponent();
            dogs.Add(new Dog() { Name = "Бобик", Age = 30, Description = "УХАхаха", ImagePath = "/правки алины.png" });
            dogs.Add(new Dog() { Name = "Боdfgdfgбик", Age = 30, Description = "УХАхаха", ImagePath = "/правки алины.png" });
            dogs.Add(new Dog() { Name = "Боdfgdfgdfбик", Age = 30, Description = "УХАхаха", ImagePath = "/правки алины.png" });
            ListBoxDogs.ItemsSource = dogs;    
        }
    }
}
