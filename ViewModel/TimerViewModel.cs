using Eiko.Pomodoro.Command;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using System.Windows.Threading;

namespace Eiko.Pomodoro.ViewModel
{
    public class TimerViewModel : INotifyPropertyChanged
    {
        // -----------------------------------------------------------
        // 1. INotifyPropertyChanged Implementation (Para Data Binding)
        // -----------------------------------------------------------
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        // -----------------------------------------------------------
        // 2. Variáveis Internas (Lógica do Timer)
        // -----------------------------------------------------------

        private DispatcherTimer _timer;
        private TimeSpan _tempoRestanteTS;
        private bool _estaRodando = false;

        // Tempos Padrão Internos (atualizados pelas configurações)
        private TimeSpan _tempoTrabalho = TimeSpan.FromMinutes(25);
        private TimeSpan _tempoCurto = TimeSpan.FromMinutes(5);
        private TimeSpan _tempoLongo = TimeSpan.FromMinutes(15);

        // -----------------------------------------------------------
        // 3. Propriedades Públicas (Display)
        // -----------------------------------------------------------

        private string _tempoRestante = "25:00";
        public string TempoRestante
        {
            get { return _tempoRestante; }
            set
            {
                if (_tempoRestante != value)
                {
                    _tempoRestante = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _estadoAtual = "Pronto";
        public string EstadoAtual
        {
            get { return _estadoAtual; }
            set
            {
                if (_estadoAtual != value)
                {
                    _estadoAtual = value;
                    OnPropertyChanged();
                }
            }
        }

        // -----------------------------------------------------------
        // 4. Propriedades de Configuração (Binding com Sliders)
        // -----------------------------------------------------------

        private int _configTrabalhoMinutos = 25;
        public int ConfigTrabalhoMinutos
        {
            get { return _configTrabalhoMinutos; }
            set { _configTrabalhoMinutos = value; OnPropertyChanged(); }
        }

        private int _configCurtoMinutos = 5;
        public int ConfigCurtoMinutos
        {
            get { return _configCurtoMinutos; }
            set { _configCurtoMinutos = value; OnPropertyChanged(); }
        }

        private int _configLongoMinutos = 15;
        public int ConfigLongoMinutos
        {
            get { return _configLongoMinutos; }
            set { _configLongoMinutos = value; OnPropertyChanged(); }
        }

        private bool _displayVisivel = true;
        public bool DisplayVisivel
        {
            get { return _displayVisivel; }
            set { _displayVisivel = value; OnPropertyChanged(); }
        }

        // -----------------------------------------------------------
        // 5. Comandos (Botões)
        // -----------------------------------------------------------

        public ICommand IniciarPausarCommand { get; private set; }
        public ICommand ReiniciarCommand { get; private set; }
        public ICommand AbrirConfiguracoesCommand { get; private set; }
        public ICommand SalvarConfigCommand { get; private set; }

        // -----------------------------------------------------------
        // 6. Eventos para a View (Animações da Janela)
        // -----------------------------------------------------------

        // Disparado ao clicar em "⚙" (abre a animação do tomate)
        public event Action ConfigAnimacaoRequisitada;

        // Disparado ao salvar as configurações (fecha a animação do tomate)
        public event Action ConfigFechamentoRequisitado;

        // -----------------------------------------------------------
        // 7. Construtor e Inicialização
        // -----------------------------------------------------------

        public TimerViewModel()
        {
            // Inicializa o tempo e o display
            _tempoRestanteTS = _tempoTrabalho;
            TempoRestante = _tempoRestanteTS.ToString(@"mm\:ss");

            // Inicializa os Comandos
            IniciarPausarCommand = new RelayCommand(ExecutarIniciarPausar);
            ReiniciarCommand = new RelayCommand(ExecutarReiniciar);
            AbrirConfiguracoesCommand = new RelayCommand(ExecutarAbrirConfiguracoes);
            SalvarConfigCommand = new RelayCommand(ExecutarSalvarConfig);

            // Inicializa o Timer do WPF
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
        }

        // -----------------------------------------------------------
        // Lógica do Timer e Comandos
        // -----------------------------------------------------------

        private void ExecutarIniciarPausar(object obj)
        {
            if (!_estaRodando)
            {
                _timer.Start();
                _estaRodando = true;
                EstadoAtual = "Foco! Foco!";
            }
            else
            {
                _timer.Stop();
                _estaRodando = false;
                EstadoAtual = "Pausado";
            }
        }

        private void ExecutarReiniciar(object obj)
        {
            _timer.Stop();
            _estaRodando = false;

            // Reseta para o tempo de trabalho
            _tempoRestanteTS = _tempoTrabalho;
            TempoRestante = _tempoRestanteTS.ToString(@"mm\:ss");
            EstadoAtual = "Pronto";
        }

        private void ExecutarAbrirConfiguracoes(object obj)
        {
            // 1. Esconde o display principal
            DisplayVisivel = false;

            // 2. Notifica a View (MainWindow) para iniciar a animação de abertura
            ConfigAnimacaoRequisitada?.Invoke();
        }

        private void ExecutarSalvarConfig(object obj)
        {
            // 1. Atualiza as variáveis internas de tempo
            _tempoTrabalho = TimeSpan.FromMinutes(_configTrabalhoMinutos);
            _tempoCurto = TimeSpan.FromMinutes(_configCurtoMinutos);
            _tempoLongo = TimeSpan.FromMinutes(_configLongoMinutos);

            // 2. Reinicia o timer com o novo tempo de trabalho
            ExecutarReiniciar(null);

            // 3. Notifica a View para fechar a animação do tomate
            DisplayVisivel = true;
            ConfigFechamentoRequisitado?.Invoke();
        }

        // -----------------------------------------------------------
        // 9. Lógica do Timer Tick
        // -----------------------------------------------------------

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_tempoRestanteTS > TimeSpan.Zero)
            {
                _tempoRestanteTS = _tempoRestanteTS.Subtract(TimeSpan.FromSeconds(1));
                TempoRestante = _tempoRestanteTS.ToString(@"mm\:ss");
            }
            else
            {
                _timer.Stop();
                _estaRodando = false;
                EstadoAtual = "Fim do Ciclo!";
                // Aqui adicionaremos o alerta sonoro e a transição para o Descanso
            }
        }

        
    }
}
