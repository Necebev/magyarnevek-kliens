using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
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
using System.Security.Policy;
using RestSharp;
using System.Text.Json.Serialization;

namespace magyarnevek_apikliens
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
     
    public partial class MainWindow : Window
    {
        string clientID = "boronkay";
        string APIkey = "356e3a0ecd646ce237b5780b6069903fbeeb1e1d08b30d6c";

        RestClient client = new RestClient("https://magyarnevek.hu/api/v1/");

        public MainWindow()
        {
            InitializeComponent();
            RestRequest request = new RestRequest($"names/{firstLetter.Text}", Method.Get);
            request.AddHeader("x-api-key", APIkey);
            request.AddHeader("x-client-id", clientID);
            var response = client.Execute(request);
            if (response.IsSuccessful)
            {
                responsetext.Text = response.Content;
            }
        }
        

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            var key = e.Key;
            if (key == Key.Enter)
            {
                ListBoxItem item = new ListBoxItem
                {
                    Content = firstLetter.Text,
                };
                item.Selected += Item_Selected;
                list.Items.Add(item);
                
            }
            
        }

        private void Item_Selected(object sender, RoutedEventArgs e)
        {
            ListBoxItem item = (ListBoxItem)sender;
            RestRequest request = new RestRequest($"names/{item.Content}", Method.Get);
            request.AddHeader("x-api-key", APIkey);
            request.AddHeader("x-client-id", clientID);
            var response = client.Execute(request);
            if (response.IsSuccessful)
            {
                responsetext.Text = response.Content;
            }
        }

        private void sex_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }

    class Data
    {

    }
}
