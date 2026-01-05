using Eiko.Pomodoro.ViewModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Eiko.Pomodoro
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private TimerViewModel _viewModel;
        private bool _configAberta = false;

        public MainWindow()
        {
            InitializeComponent();

            // 1. Instancia o ViewModel
            _viewModel = new TimerViewModel();

            // 2. Define o DataContext para ligar o XAML ao C# (MVVM)
            this.DataContext = _viewModel;

            // Assina o evento do ViewModel para iniciar a animação
            _viewModel.ConfigAnimacaoRequisitada += ToggleConfiguracoes;
        }

        // Funcionalidade de Arrastar (ligada ao MouseDown="Window_MouseDown" no XAML)
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        // Funcionalidade de Fechar (ligada ao Click="FecharApp_Click" no XAML)
        private void FecharApp_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void ToggleConfiguracoes()
        {
            _configAberta = !_configAberta;

            // O deslocamento (distância da abertura)
            double deslocamento = 80;

            // Define o valor alvo do deslocamento
            double topTarget = _configAberta ? -deslocamento : 0;
            double bottomTarget = _configAberta ? deslocamento : 0;

            // Cria a animação de deslocamento para a metade superior
            var topAnimation = new DoubleAnimation
            {
                To = topTarget,
                Duration = TimeSpan.FromSeconds(0.3) // Duração suave
            };

            // Cria a animação de deslocamento para a metade inferior
            var bottomAnimation = new DoubleAnimation
            {
                To = bottomTarget,
                Duration = TimeSpan.FromSeconds(0.3)
            };

            // LIGA a animação do painel de configurações (visibilidade)
            if (_configAberta)
            {
                SettingsPanel.Visibility = Visibility.Visible;
            }
            else
            {
                // Esconde o painel após a animação de fechamento
                bottomAnimation.Completed += (s, e) => SettingsPanel.Visibility = Visibility.Collapsed;
            }

            // Inicia as animações
            TopTransform.BeginAnimation(TranslateTransform.YProperty, topAnimation);
            BottomTransform.BeginAnimation(TranslateTransform.YProperty, bottomAnimation);
        }
    }
}