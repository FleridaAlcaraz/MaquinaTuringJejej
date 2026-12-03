using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Formalizacion
{
    public class TransicionMT
    {
        public string EstadoActual { get; set; } = "";
        public string SimboloEntrada { get; set; } = "";
        public string EstadoSiguiente { get; set; } = "";
        public string SimboloCinta { get; set; } = "";
        public string MoverA { get; set; } = "";
    }
    public class DatosGuardados
    {
        public string NombreArchivo { get; set; } = "";
        public string TextoArchivo { get; set; } = "";
        public string Alfabeto { get; set; } = "";
        public string Formulas { get; set; } = "";
    }
    
    public class MaquinaTuringFormalizacion
    {
        // Estados de la máquina de Turing
        public List<string> Q { get; set; } = new List<string>();

        // Alfabeto de símbolos de entrada
        public static List<string> E { get; set; } = new List<string>();

        // Alfabeto de cinta 
        public List<string> T { get; set; } = new List<string>();

        // Estado inicial
        public static string q0 { get; set; } = "";

        // Carácter blanco
        public static string B { get; set; } = "";

        // Conjunto de estados de aceptación
        public static List<string> F { get; set; } = new List<string>();
        public static List<TransicionMT> Transiciones { get; set; } = [];
        //solo para pruebas
        public string ResumenDepuracion { get; set; } = "";
        public void GuardarFormalizacion(string formalizacion, string formulas)
        {
            Q.Clear();
            E.Clear();
            T.Clear();
            F.Clear();
            Transiciones.Clear();
            q0 = "";
            B = "";
            if (string.IsNullOrWhiteSpace(formalizacion))
            {
                ResumenDepuracion = "LLEGO VACIO el parámetro 'formalizacion'. Revisa qué variable pasas desde Home.razor.";
                return;
            }
            //si es diferente de cualquier espacio o nulo inicia
            if (!string.IsNullOrWhiteSpace(formalizacion)) {
                // Me lo va a dividir por saltos de linea quitando cualquier espacio
                // como si fuera un arreglo 
                foreach (string linea in formalizacion.Split(['\r', '\n'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)) {
                    // cada uno revisa si la linea empieza por dichos simbolos, si lo hace
                    // extrae todo y deja los elementos en la lista
                    if (linea.StartsWith("Q="))
                        Q = ExtraerElementos(linea);
                    else if (linea.StartsWith("Σ=") || linea.StartsWith("E="))
                        E = ExtraerElementos(linea);
                    else if (linea.StartsWith("T=") || linea.StartsWith("Γ="))
                        T = ExtraerElementos(linea);
                    else if (linea.StartsWith("q0="))
                        // extrae desde el 3 hasta el final y quita espacios
                        q0 = linea[3..].Trim();
                    else if (linea.StartsWith("B="))
                        B = linea[2..].Trim();
                    else if (linea.StartsWith("F="))
                        F = ExtraerElementos(linea);
                }

                foreach (string linea in formulas.Split(['\r', '\n'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)) {
                    if (linea.StartsWith("δ"))
                        Console.WriteLine("LINEA TRANSICION: " + linea);
                        Transiciones.Add(ExtraerTransiciones(linea));
                }
            }

        }
        private static List<string> ExtraerElementos(string linea)
        {
            // es para agregar los elementos limpios
            var resultado = new List<string>();
            // usa como separador el =
            var partes = linea.Split('=', 2);
            //si no hay igual esta mal y se retorna
            if (partes.Length < 2) return resultado;
            //limpia la segunda mitad de las llaves 
            string limpio = partes[1].Trim().Trim('{', '}');
            //va recorriendo dependiendo de las comas
            // y añadinedo a la lista el elemento que sea
            Console.WriteLine("ELEMENTOS:");
            foreach (string elemento in limpio.Split(','))
            {
                string item = elemento.Trim();
                Console.WriteLine(item);
                if (item.Length > 0)
                    resultado.Add(item);
            }

            return resultado;
        }
        
        private static TransicionMT ExtraerTransiciones(string linea)
        {
            // es para agregar los elementos limpios
            TransicionMT transicion = new TransicionMT();
            var partes = linea.Split(' ', 2);
            //si no hay igual esta mal y se retorna
            if (partes.Length < 2) return transicion;
            string limpio = partes[1].Replace(" ", "").Replace("(", "").Replace(")", "");
            //va recorriendo dependiendo de las comas
            // y añadinedo a la lista el elemento que sea
            List<String> strItems = new List<string>(limpio.Split(',', '='));
            Console.WriteLine("TRANSICIONES:");
            foreach (string item in strItems) {
                Console.WriteLine(item);
            }
            transicion.EstadoActual = strItems[0].Trim();
            transicion.SimboloEntrada = strItems[1].Trim();
            transicion.EstadoSiguiente = strItems[2].Trim();
            transicion.SimboloCinta = strItems[3].Trim();
            transicion.MoverA = strItems[4].Trim();

            return transicion;
        }
    }
}