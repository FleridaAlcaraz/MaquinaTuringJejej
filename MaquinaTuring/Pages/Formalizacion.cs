using System;
using System.Collections.Generic;
using System.Diagnostics;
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
        public List<string> E { get; set; } = new List<string>();

        // Alfabeto de cinta 
        public List<string> T { get; set; } = new List<string>();

        // Estado inicial
        public string q0 { get; set; } = "";

        // Carácter blanco
        public string B { get; set; } = "";

        // Conjunto de estados de aceptación
        public List<string> F { get; set; } = new List<string>();
        public List<TransicionMT> Transiciones { get; set; } = [];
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
            if (!string.IsNullOrWhiteSpace(formalizacion))
            {
                // Me lo va a dividir por saltos de linea quitando cualquier espacio
                // como si fuera un arreglo 
                foreach (string linea in formalizacion.Split(['\r', '\n'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                {
                    // cada uno revisa si la linea empieza por dichos simbolos, si lo hace
                    // extrae todo y deja los elementos en la lista
                    if (linea.StartsWith("Q="))
                        Q = ExtraerElementos(linea);
                    else if (linea.StartsWith("Σ=") || linea.StartsWith("E="))
                        E = ExtraerElementos(linea);
                    else if (linea.StartsWith("T=") || linea.StartsWith("Γ="))
                        T = ExtraerElementos(linea);
                    else if (linea.StartsWith("q0="))
                        q0 = linea[3..].Trim();
                    else if (linea.StartsWith("B="))
                        B = linea[2..].Trim();
                    else if (linea.StartsWith("F="))
                        F = ExtraerElementos(linea);
                }
            }
            ResumenDepuracion = $"""
            Q: {string.Join(", ", Q)}
            E: {string.Join(", ", E)}
            T: {string.Join(", ", T)}
            q0: {q0}
            B: {B}
            F: {string.Join(", ", F)}
            """;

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
            // y a;adinedo a la lista el elemento que sea
            foreach (string elemento in limpio.Split(','))
            {
                string item = elemento.Trim();
                if (item.Length > 0)
                    resultado.Add(item);
            }

            return resultado;
        }
    }
}