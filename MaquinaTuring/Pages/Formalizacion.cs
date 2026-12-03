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
        public string Comentarios { get; set; } = "";
    }
    
    public class MaquinaTuringFormalizacion
    {
        public List<string> Q { get; set; } = new List<string>(); // Conjunto de estados de la máquina de Turing.
        public static List<string> E { get; set; } = new List<string>(); // Alfabeto de símbolos de entrada (Σ o E).
        public List<string> T { get; set; } = new List<string>(); // Alfabeto de símbolos de cinta (T o Γ).
        public static string q0 { get; set; } = ""; // Estado inicial de la máquina.
        public static string B { get; set; } = ""; // Carácter blanco usado para expandir la cinta cuando sea necesario.
        public static List<string> F { get; set; } = new List<string>(); // Conjunto de estados finales o de aceptación.
        public static List<TransicionMT> Transiciones { get; set; } = []; // Lista de transiciones δ cargadas para la máquina.
        public bool EstaCargada { get; private set; } = false; // Indica si la última formalización cargada está lista para ejecutarse.
        public string ResumenDepuracion { get; set; } = ""; // Mensaje auxiliar para pruebas o diagnóstico rápido.
        
        // Carga y organiza los datos de formalización y transiciones a partir de texto ya validado.
        public void GuardarFormalizacion(string formalizacion, string formulas)
        {
            Q.Clear();
            E.Clear();
            T.Clear();
            F.Clear();
            Transiciones.Clear();
            q0 = "";
            B = "";
            EstaCargada = false;
            ResumenDepuracion = "";
            
            if (string.IsNullOrWhiteSpace(formalizacion))
            {
                ResumenDepuracion = "El parametro 'formalizacion' llego vacio. Revise el dato enviado desde la interfaz.";
                return;
            }
            
            // Divide el texto por saltos de línea eliminando espacios y líneas vacías.
            foreach (string linea in formalizacion.Split(['\r', '\n'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                if (linea.StartsWith("Q="))
                    Q = ExtraerElementos(linea);
                else if (linea.StartsWith("Σ=") || linea.StartsWith("E="))
                    E = ExtraerElementos(linea);
                else if (linea.StartsWith("T=") || linea.StartsWith("Γ="))
                    T = ExtraerElementos(linea);
                else if (linea.StartsWith("q0="))
                    // Extrae el valor posterior a "q0=" y elimina espacios sobrantes.
                    q0 = linea[3..].Trim();
                else if (linea.StartsWith("B="))
                    // Extrae el valor posterior a "B=" y elimina espacios sobrantes.
                    B = linea[2..].Trim();
                else if (linea.StartsWith("F="))
                    F = ExtraerElementos(linea);
            }
            
            if (!string.IsNullOrWhiteSpace(formulas))
            {
                foreach (string linea in formulas.Split(['\r', '\n'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                {
                    if (linea.StartsWith("δ"))
                    {
                        TransicionMT? transicion = ExtraerTransiciones(linea);
                        if (transicion is not null)
                        {
                            Transiciones.Add(transicion);
                        }
                    }
                }
            }

            EstaCargada = !string.IsNullOrWhiteSpace(q0) && !string.IsNullOrWhiteSpace(B) && Transiciones.Count > 0;
        }
        
        private static List<string> ExtraerElementos(string linea)
        {
            // es para agregar los elementos limpios
            var resultado = new List<string>();
            
            // Separa el identificador izquierdo del contenido asignado.
            var partes = linea.Split('=', 2);
            if (partes.Length < 2)
                return resultado;

            // Quita las llaves exteriores para analizar los elementos internos.
            string limpio = partes[1].Trim().Trim('{', '}');
            if (string.IsNullOrWhiteSpace(limpio))
                return resultado;

            foreach (string elemento in limpio.Split(','))
            {
                string item = elemento.Trim();
                if (item.Length > 0)
                    resultado.Add(item);
            }

            return resultado;
        }
        
        // Convierte una línea de transición δ en un objeto TransicionMT, con o sin espacio tras δ.
        private static TransicionMT? ExtraerTransiciones(string linea)
        {
            if (string.IsNullOrWhiteSpace(linea) || !linea.TrimStart().StartsWith("δ"))
                return null;
            
            string contenido = linea.TrimStart()[1..].Trim();
            string compacta = contenido.Replace(" ", "");
            
            // Separa la condición de entrada (izquierda) del resultado de transición (derecha).
            var partes = compacta.Split('=', 2);
            if (partes.Length < 2)
                return null;

            string izq = partes[0].Trim('(', ')');
            string der = partes[1].Trim('(', ')');

            string[] elemIzq = izq.Split(',');
            string[] elemDer = der.Split(',');
            
            if (elemIzq.Length < 2 || elemDer.Length < 3)
                return null;

            return new TransicionMT
            {
                EstadoActual = elemIzq[0].Trim(),
                SimboloEntrada = elemIzq[1].Trim(),
                EstadoSiguiente = elemDer[0].Trim(),
                SimboloCinta = elemDer[1].Trim(),
                MoverA = elemDer[2].Trim()
            };
        }
    }
}
