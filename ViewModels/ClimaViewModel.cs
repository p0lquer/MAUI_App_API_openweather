using Practica8_Clima.Models;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Windows.Input;
namespace Practica8_Clima.ViewModels
{
    public class ClimaViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private readonly HttpClient httpClient;
        private const string API_KEY = "a50bdb7350183dfb8e2ddc046af3d704"; 
        private const string BASE_URL = "https://api.openweathermap.org/data/2.5/weather";
        // Propiedad para la ciudad a buscar
        private string ciudadBusqueda;
        public string CiudadBusqueda
        {
            get => ciudadBusqueda;
            set
            {
                ciudadBusqueda = value;
                OnPropertyChanged();
            }
        }
        // Indicador de carga
        private bool estaCargando;
        public bool EstaCargando
        {
            get => estaCargando;
            set
            {
                estaCargando = value;
                OnPropertyChanged();
            }
        }
        // Propiedades para mostrar los datos
        private string nombreCiudad;
        public string NombreCiudad
        {
            get => nombreCiudad;
            set
            {
                nombreCiudad = value;
                OnPropertyChanged();
            }
        }
        private string temperatura;
        public string Temperatura
        {
            get => temperatura;
            set
            {
                temperatura = value;
                OnPropertyChanged();
            }
        }
        private string sensacionTermica;
        public string SensacionTermica
        {
            get => sensacionTermica;
            set
            {
                sensacionTermica = value;
                OnPropertyChanged();
            }
        }
        private string descripcion;
        public string Descripcion
        {
            get => descripcion;
            set
            {
                descripcion = value;
                OnPropertyChanged();
            }
        }
        private string humedad;
        public string Humedad
        {
            get => humedad;
            set
            {
                humedad = value;
                OnPropertyChanged();
            }
        }
        private string velocidadViento;
        public string VelocidadViento
        {
            get => velocidadViento;
            set
            {
                velocidadViento = value;
                OnPropertyChanged();
            }
        }
        // Command para buscar
        public ICommand BuscarClimaCommand { get; set; }
        public ClimaViewModel()
        {
            httpClient = new HttpClient();
            BuscarClimaCommand = new Command(async () => await BuscarClima());
        }
        private async Task BuscarClima()
        {
            
            if (string.IsNullOrWhiteSpace(CiudadBusqueda))
            {
                await Application.Current.MainPage.DisplayAlert(
                "Error",
                "Por favor ingresa una ciudad",
                "OK");
                return;
            }
            EstaCargando = true;
            
            try
            {
                string url = $"{BASE_URL}?q={CiudadBusqueda}&appid={API_KEY}&units=metric&lang=es";
            
                var response = await httpClient.GetFromJsonAsync<WeatherResponse>(url);
                if (response != null)
                {
                    NombreCiudad = response.CityName;
                    Temperatura = $"{response.Main.Temperature:F1}°C";
                    SensacionTermica = $"Sensación: {response.Main.FeelsLike:F1}°C";
                    Descripcion = response.Weather[0].Description;
                    Humedad = $"Humedad: {response.Main.Humidity}%";
                    VelocidadViento = $"Viento: {response.Wind.Speed} m/s";
                }
            }
            catch (HttpRequestException ex)
            {
                await Application.Current.MainPage.DisplayAlert(
                "Error de Red",
                $"No se pudo conectar a la API: {ex.Message}",
                "OK");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert(
                "Error",
                $"Ocurrió un error: {ex.Message}",
                "OK");
            }
            finally
            {
                EstaCargando = false;
            }
        }
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}