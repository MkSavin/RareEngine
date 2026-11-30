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

namespace RareEngine{
    public partial class MainWindow : Window{
		public Window close;
        public MainWindow(){
            InitializeComponent();
			
			//Application.Current.MainWindow.Style=new Style();
        }

		private void quit(object sender, System.Windows.RoutedEventArgs e){
			Application.Current.Shutdown(0);
		}
		private void min(object sender, System.Windows.RoutedEventArgs e){
			//Application.Current.MainWindow.
			//Application.Current.MainWindow.Hide();
			//max(sender, e);
		}
		private void max(object sender, System.Windows.RoutedEventArgs e){
			//Application.Current.MainWindow.Show();
		}

		private void opn(object sender, System.Windows.RoutedEventArgs e){
			//
			//System.IO.File.Open("rareEngineConsole.exe", System.IO.FileMode.Open);
		}
    }
}
