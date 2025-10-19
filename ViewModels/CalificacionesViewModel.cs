using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using System.Threading.Tasks;

namespace jmendezS2T1.ViewModels
{
    public class CalificacionesViewModel : INotifyPropertyChanged
    {
        // Constantes de Ponderación
        private const double PONDERACION_SEGUIMIENTO = 0.3;
        private const double PONDERACION_EXAMEN = 0.2;
        private const double NOTA_MINIMA = 0.0;
        private const double NOTA_MAXIMA = 10.0;

        // Propiedades de la UI (Binding)
        public List<string> Estudiantes { get; } = new List<string>
        {
            "Méndez Mafla Jorge Alejandro", "Medranda Zambrano Elvis Enrique", "Puga Loor Eduaro Xavier","Collahuazo Collahuazo Anthony Gabriel ",
            "Jaramillo Sanchez Esteban David", "Jimenez Estrada Sofía Belén"
        };

        private string _selectedStudent;
        public string SelectedStudent
        {
            get => _selectedStudent;
            set => SetProperty(ref _selectedStudent, value);
        }

        private DateTime _selectedDate = DateTime.Today;
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set => SetProperty(ref _selectedDate, value);
        }

        // --- Notas Parcial 1 ---
        private string _nSeguimiento1;
        public string NSeguimiento1
        {
            get => _nSeguimiento1;
            set
            {
                if (ValidateAndSetNote(ref _nSeguimiento1, value))
                {
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(NotaParcial1Display));
                    OnPropertyChanged(nameof(NotaFinalDisplay));
                    OnPropertyChanged(nameof(Estado)); // actualizar el estado en la UI
                }
            }
        }

        private string _nExamen1;
        public string NExamen1
        {
            get => _nExamen1;
            set
            {
                if (ValidateAndSetNote(ref _nExamen1, value))
                {
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(NotaParcial1Display));
                    OnPropertyChanged(nameof(NotaFinalDisplay));
                    OnPropertyChanged(nameof(Estado));
                }
            }
        }

        // --- Notas Parcial 2 ---
        private string _nSeguimiento2;
        public string NSeguimiento2
        {
            get => _nSeguimiento2;
            set
            {
                if (ValidateAndSetNote(ref _nSeguimiento2, value))
                {
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(NotaParcial2Display));
                    OnPropertyChanged(nameof(NotaFinalDisplay));
                    OnPropertyChanged(nameof(Estado));
                }
            }
        }

        private string _nExamen2;
        public string NExamen2
        {
            get => _nExamen2;
            set
            {
                if (ValidateAndSetNote(ref _nExamen2, value))
                {
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(NotaParcial2Display));
                    OnPropertyChanged(nameof(NotaFinalDisplay));
                    OnPropertyChanged(nameof(Estado));
                }
            }
        }

        // Propiedades calculadas para mostrar en tiempo real (Display)
        public string NotaParcial1Display => CalcularParcial(NSeguimiento1, NExamen1).ToString("F2");
        public string NotaParcial2Display => CalcularParcial(NSeguimiento2, NExamen2).ToString("F2");
        public string NotaFinalDisplay => CalcularNotaFinal().ToString("F2");
        public string Estado => ObtenerEstado(CalcularNotaFinal());


        // Comando para el botón
        public ICommand CalcularCommand { get; }

        public CalificacionesViewModel()
        {
            CalcularCommand = new Command(async () => await ExecuteCalcularCommand());
        }

        // --- Lógica de Validación y Cálculo ---
        private bool ValidateAndSetNote(ref string field, string newValue)
        {
            if (string.IsNullOrEmpty(newValue))
            {
                field = newValue;
                return true;
            }

            // Validación de formato numérico y rango (0 a 10)
            if (double.TryParse(newValue, out double note))
            {
                // Permite hasta dos decimales y asegura que el valor está en el rango
                if (note >= NOTA_MINIMA && note <= NOTA_MAXIMA && Math.Round(note * 100) == note * 100)
                {
                    field = newValue;
                    return true;
                }
            }
            return false;
        }

        private double ParseNote(string noteString)
        {
            return double.TryParse(noteString, out double result) ? result : 0.0;
        }

        private double CalcularParcial(string seguimientoStr, string examenStr)
        {
            double seguimiento = ParseNote(seguimientoStr);
            double examen = ParseNote(examenStr);

            double parcial = (seguimiento * PONDERACION_SEGUIMIENTO) + (examen * PONDERACION_EXAMEN);
            return parcial;
        }

        private double CalcularNotaFinal()
        {
            double parcial1 = CalcularParcial(NSeguimiento1, NExamen1);
            double parcial2 = CalcularParcial(NSeguimiento2, NExamen2);
            // La nota final es la suma simple de los dos parciales (P1 + P2)
            return parcial1 + parcial2;
        }

        private string ObtenerEstado(double notaFinal)
        {
            if (notaFinal >= 7.0)
                return "APROBADO (>=7)";
            else if (notaFinal >= 5.0 && notaFinal < 7.0)
                return "COMPLEMENTARIO (5 - 6.9)";
            else
                return "REPROBADO (<5)";
        }

        // --- Ejecución del Comando de Cálculo ---
        private async Task ExecuteCalcularCommand()
        {
            // 1. Validaciones
            if (string.IsNullOrEmpty(SelectedStudent))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Debe seleccionar un estudiante.", "Aceptar");
                return;
            }

            // Validar que todos los campos obligatorios de notas estén llenos
            if (string.IsNullOrEmpty(NSeguimiento1) || string.IsNullOrEmpty(NExamen1) ||
                string.IsNullOrEmpty(NSeguimiento2) || string.IsNullOrEmpty(NExamen2))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Debe ingresar notas válidas para los 4 campos obligatorios (0 a 10).", "Aceptar");
                return;
            }

            // 2. Cálculos
            double notaP1 = CalcularParcial(NSeguimiento1, NExamen1);
            double notaP2 = CalcularParcial(NSeguimiento2, NExamen2);
            double notaFinal = CalcularNotaFinal();
            string estado = ObtenerEstado(notaFinal);

            // 3. Formato del mensaje (con "\n" para saltos de línea)
            string mensaje =
                $"Nombre: {SelectedStudent}\n" +
                $"Fecha: {SelectedDate:dd/MM/yyyy}\n" +
                $"Nota Parcial 1: {notaP1:F2}\n" +
                $"Nota Parcial 2: {notaP2:F2}\n" +
                $"Nota Final: {notaFinal:F2}\n" +
                $"Estado: {estado}";

            // 4. Mostrar el resultado (simulando Display Alert)
            await Application.Current.MainPage.DisplayAlert("Resultado de Calificaciones", mensaje, "Aceptar");
        }


        // --- Implementación de INotifyPropertyChanged (Necesario para MVVM) ---
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
