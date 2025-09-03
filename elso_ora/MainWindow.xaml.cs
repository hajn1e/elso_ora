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

namespace elso_ora
{
	///<summary>
	///InteractionlogicforMainWindow.xaml
	///</summary>
	public partial class MainWindow:Window
	{
		public MainWindow()
		{
			InitializeComponent();
			
		}
		private int szam=0;
		
		private void ClickHere(object sender,RoutedEventArgs e)
		{
			HelloText.Text="Hello World!";
			
		}

		private void ButtonTorles(object sender,RoutedEventArgs e)
		{
			HelloText.Text="";
			HelloText.FontSize=20;
		}

		private void ButtonNoveles(object sender,RoutedEventArgs e)
		{
			HelloText.FontSize+=1;
		
		}

		private void ButtonMinusz(object sender,RoutedEventArgs e)
		{
			szam-=1;
			ButtonPlus.IsEnabled = true;
			Szam.Text=$"{szam}";
			if (szam < 0)
			{
				Szam.Foreground = Brushes.Red;
			}
			if (szam == 0)
			{
				Szam.Foreground = Brushes.Black;
			}

			if (szam < -9)
			{
				ButtonMinus.IsEnabled = false;
			}

		}

		private void ButtonPlusz(object sender,RoutedEventArgs e)
		{
			szam+=1;
			ButtonMinus.IsEnabled=true;
			Szam.Text = $"{szam}";
			if (szam > 0)
			{
				Szam.Foreground=Brushes.Green;
			}
			if (szam == 0)
			{
				Szam.Foreground = Brushes.Black;
			}

			if (szam > 9)
			{
				ButtonPlus.IsEnabled=false;
			}
		}

		private void ButtonReset(object sender, RoutedEventArgs e)
		{
			szam=0;
			Szam.Text =$"{szam}";
			Szam.Foreground=Brushes.Black;
		}
	}
}