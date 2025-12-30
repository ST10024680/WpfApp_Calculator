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

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        double storedValue;
        double currentValue;
        string currentOperator;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void NumberButton_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            

            if (Display.Text == "0")

                Display.Text = btn.Content.ToString();
            else
                Display.Text += btn.Content.ToString();
        }
        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            storedValue = double.Parse(Display.Text);

           

            currentOperator = button.Content.ToString();

            Display.Text = "0";


        }


        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            Display.Text = "0";
        }
        private void AnswerButton_Click(object sender, RoutedEventArgs e)
        {
            
            

            Calculate();
        }
        private void Calculate()
        {
            currentValue = double.Parse(Display.Text);

            switch (currentOperator)
            {
                case "+":
                    storedValue += currentValue;
                    break;
                case "-":
                    storedValue -= currentValue;
                    break;
                case "×":
                    storedValue *= currentValue;
                    break;
                case "÷":
                    if (currentValue == 0)
                    {
                        Display.Text = "Error";
                        
                        return;
                    }
                    storedValue /= currentValue;
                    break;
                default:
                    storedValue = currentValue;
                    break;
            }

            Display.Text = storedValue.ToString();
        }

    }
}