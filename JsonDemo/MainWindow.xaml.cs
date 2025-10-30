using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace JsonDemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string FilePath = "person.json";
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            NameTextBox.Clear();
            AgeTextBox.Clear();
            EmailTextBox.Clear();
            JsonOutputTextBox.Clear();
            StatusTextBlock.Text= string.Empty;
        }
        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    StatusTextBlock.Text = "No saved file found";
                    StatusTextBlock.Foreground = Brushes.Orange;
                    return;
                }
                string jsonString = File.ReadAllText(FilePath);
                var person = JsonSerializer.Deserialize<Person>(jsonString);
                if( person != null)
                {
                    NameTextBox.Text = person.Name;
                    AgeTextBox.Text = person.Age.ToString();
                    EmailTextBox.Text = person.Email;

                    JsonOutputTextBox.Text= jsonString;
                    StatusTextBlock.Text = $"Loaded from {FilePath}";
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "Something went wrong";
                StatusTextBlock.Foreground= Brushes.Red;

            }
        }
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var person = new Person
                {
                    Name = NameTextBox.Text,
                    Age = int.TryParse(AgeTextBox.Text, out int age) ? age : 0,
                    Email = EmailTextBox.Text
                };

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

               
                string jsonString = JsonSerializer.Serialize(person, options);

                
                File.WriteAllText(FilePath, jsonString);

                
                JsonOutputTextBox.Text = jsonString;

                
                StatusTextBlock.Text = $"Saved to {FilePath}";
                StatusTextBlock.Foreground = Brushes.Green;
            }
            catch (FormatException ex)
            {
                StatusTextBlock.Text = $"Error: {ex.Message}";
                StatusTextBlock.Foreground = Brushes.Red;
            }
        }

    }
}