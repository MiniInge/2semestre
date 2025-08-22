using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;
using System.Drawing;
using System.Globalization;
using System.Text.Json.Serialization;
using System.Threading.Tasks;//agregado

namespace Celular
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        string[] colores = { "rojo", "azul", "amarrillo", "verde" };
        string[] usados = new string[7];
        Random random = new Random();
        bool jugar;
        int tamaño = 2;

        string opcionSeleccionada;
        //metodo que llama otro metodo para no bloquear el evento de este boton
        private async void Evento1(object sender, EventArgs e)
        {
            Conclusion.Text = " ";
            await RotacionColores();
        }
        //metodo asincrono para relentisar
        private async Task RotacionColores()
        {
            for (int i = 0; i < tamaño; i++)
            {
                int indiceAleatorio = random.Next(0, 4);
                opcionSeleccionada = colores[indiceAleatorio];
                usados[i] = opcionSeleccionada;
                if (opcionSeleccionada == "rojo")
                {
                    Color1.BackgroundColor = Colors.Red;//Cambio de color
                    await Task.Delay(310);
                    Color1.BackgroundColor = Colors.Indigo;
                    await Task.Delay(120);
                }
                else if (opcionSeleccionada == "azul")
                {
                    Color2.BackgroundColor = Colors.Blue;//Cambio de color
                    await Task.Delay(310);
                    Color2.BackgroundColor = Colors.Indigo;
                    await Task.Delay(120);
                }
                else if (opcionSeleccionada == "verde")
                {
                    Color3.BackgroundColor = Colors.Green;//Cambio de color
                    await Task.Delay(310);
                    Color3.BackgroundColor = Colors.Indigo;
                    await Task.Delay(120);
                }
                else if (opcionSeleccionada == "amarrillo")
                {
                    Color4.BackgroundColor = Colors.Yellow;//Cambio de color
                    await Task.Delay(310);
                    Color4.BackgroundColor = Colors.Indigo;
                    await Task.Delay(120);
                }
            }
        }

        string[] verificacion = new string[7];
        int contador = 0;

        public async void eleccion1(object sender, EventArgs e)
        {
            try
            {
                verificacion[contador] = "rojo";
                contador++;
                Color1.BackgroundColor = Colors.Red;//Cambio de color
                await Task.Delay(300);
                Color1.BackgroundColor = Colors.Indigo;
                await Task.Delay(120);
            }
            catch//nuevo metodo para saltar un mensaje
            {
                string mensajeError = "Ocurrió un error. Por favor, No sobrepase la secuencia.";
                await DisplayAlert("Error", mensajeError, "Aceptar");
            }
        }
        public async void eleccion2(object sender, EventArgs e)
        {
            try
            {
                verificacion[contador] = "azul";
                contador++;
                Color2.BackgroundColor = Colors.Blue;//Cambio de color
                await Task.Delay(300);
                Color2.BackgroundColor = Colors.Indigo;
                await Task.Delay(120);
            }
            catch
            {
                string mensajeError = "Ocurrió un error. Por favor, No sobrepase la secuencia.";
                await DisplayAlert("Error", mensajeError, "Aceptar");
            }
        }
        public async void eleccion3(object sender, EventArgs e)
        {
            try
            {
                verificacion[contador] = "verde";
                contador++;
                Color3.BackgroundColor = Colors.Green;//Cambio de color
                await Task.Delay(300);
                Color3.BackgroundColor = Colors.Indigo;
                await Task.Delay(120);
            }
            catch
            {
                string mensajeError = "Ocurrió un error. Por favor, No sobrepase la secuencia.";
                await DisplayAlert("Error", mensajeError, "Aceptar");
            }
        }
        public async void eleccion4(object sender, EventArgs e)
        {
            try
            {
                verificacion[contador] = "amarrillo";
                contador++;
                Color4.BackgroundColor = Colors.Yellow;//Cambio de color
                await Task.Delay(300);
                Color4.BackgroundColor = Colors.Indigo;
                await Task.Delay(120);
            }
            catch
            {
                string mensajeError = "Ocurrió un error. Por favor, No sobrepase la secuencia.";
                await DisplayAlert("Error", mensajeError, "Aceptar");
            }
        }

        private void Evento2(object sender, EventArgs e)
        {
            for (int j = 0; j < tamaño; j++)
            {
                if (verificacion[j] == usados[j])
                {
                    jugar = true;
                }
                else
                {
                    jugar = false;
                    break;
                }
            }
            if (jugar == true)
            {
                Conclusion.Text = "Muy Bien Hecho";
            }
            else if (jugar == false)
            {
                Conclusion.Text = "Fatal!!!";
            }
            contador = 0;
            for (int k = 0; k < tamaño; k++)
            {
                usados[k] = " ";
            }
            if (tamaño < 7)
            {
                tamaño++;
            }
            else
            {
                tamaño = 7;
            }
        }
    }
}
