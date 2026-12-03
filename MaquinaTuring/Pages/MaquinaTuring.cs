using System;
using System.Collections.Generic;

namespace Formalizacion;

// Clase que maneja la lógica del recorrido de toda la máquina de turing, con su cinta incluída.
 public class MaquinaTuring 
 {
     // Límite máximo de transiciones permitido para evitar ciclos infinitos.
     public const ushort LimiteTransiciones = 65535; 
     // Transición actual para saber a dónde debe desplazarse.
     public TransicionMT transicionActual = new TransicionMT();
     // Cinta de símbolos de la máquina de Turing.
     public List<char> Cinta = new List<char>();
     // Posición actual del cabezal sobre la cinta.
     public int Cabezal = 0;
     // Cantidad de transiciones ejecutadas en el recorrido actual.
     public ushort TransicionesEjecutadas { get; private set; } = 0;
     // Indica si la cadena de entrada pasó la validación inicial.
     public bool EntradaValida { get; private set; } = false;
     // Indica si la máquina terminó en un estado de aceptación.
     public bool Aceptada { get; private set; } = false;
     // Indica si se detuvo por alcanzar el límite de transiciones.
     public bool LimiteAlcanzado { get; private set; } = false;
     // Mensaje de estado o resultado listo para mostrarse en la interfaz.
     public string MensajeResultado { get; private set; } = "";
     // Carácter blanco convertido desde la formalización.
     private char simboloBlanco;
     // Guarda el registro de cada iteración realizada sobre la cinta.
     public List<string> HistorialPasos { get; private set; } = new List<string>();
     
     // Inicializa la cinta y valida la entrada contra el alfabeto E.
     public MaquinaTuring(string entrada) { // Constructor de la clase. Se manda a llamar cuando la clase es instancia en un objeto, puede verse como un "inicializador".
         
         // Verifica que exista un carácter blanco válido en la formalización.
         if (string.IsNullOrEmpty(MaquinaTuringFormalizacion.B) || MaquinaTuringFormalizacion.B.Length != 1)
         {
             MensajeResultado = "Error: El caracter blanco B no esta definido correctamente en la formalizacion.";
             return;
         }

         // Verifica que exista un estado inicial válido.
         if (string.IsNullOrWhiteSpace(MaquinaTuringFormalizacion.q0))
         {
             MensajeResultado = "Error: El estado inicial q0 no esta definido en la formalizacion.";
             return;
         }
         simboloBlanco = MaquinaTuringFormalizacion.B[0];
         transicionActual.EstadoActual = MaquinaTuringFormalizacion.q0;
         Cabezal = 0;
         Cinta.Clear();

        string textoEntrada = entrada ?? "";

        // Valida cada carácter de la cadena de entrada frente al alfabeto E.
        foreach (char c in textoEntrada)
        {
            if (!MaquinaTuringFormalizacion.E.Contains(c.ToString()) && c.ToString() != MaquinaTuringFormalizacion.B)
            {
                MensajeResultado = $"ENTRADA CON CARACTERES INEXISTENTES EN LA MAQUINA DE TURING ('{c}').";
                return;
            }

            Cinta.Add(c);
        }

        // Si la entrada viene vacía, inicia la cinta con un símbolo blanco.
        if (Cinta.Count == 0)
        {
            Cinta.Add(simboloBlanco);
        }

        transicionActual.SimboloEntrada = Cinta[Cabezal].ToString();
        EntradaValida = true;
    }

    // Convierte la dirección de movimiento a un desplazamiento numérico del cabezal.
    public int DireccionANum(string dir)
    {
        switch (dir)
        {
            case "R":
                return 1;
            case "L":
                return -1;
            case "S":
                return 0;
            default:
                return 0;
        }
    }

    // Ejecuta el recorrido de la máquina hasta aceptar, rechazar o alcanzar el límite.
    public void Progresar()
    {
        if (!EntradaValida)
            return;

        HistorialPasos.Clear();
        TransicionesEjecutadas = 0;
        Aceptada = false;
        LimiteAlcanzado = false;

        // Registra la configuración inicial antes de la primera transición.
        HistorialPasos.Add($"Paso 0 | Estado: {transicionActual.EstadoActual} | Cinta: {FormatearCintaConCabezal()}");

        bool sigue;

        while (true)
        {
            sigue = false;
            transicionActual.SimboloEntrada = Cinta[Cabezal].ToString();

            foreach (TransicionMT transicionFormal in MaquinaTuringFormalizacion.Transiciones)
            {
                // Ignora transiciones que no coincidan con el estado o símbolo actual.
                if (transicionActual.EstadoActual != transicionFormal.EstadoActual)
                    continue;

                if (Cinta[Cabezal].ToString() != transicionFormal.SimboloEntrada)
                    continue;

                // Detiene el recorrido si ya se alcanzó el límite máximo de transiciones.
                if (TransicionesEjecutadas >= LimiteTransiciones)
                {
                    LimiteAlcanzado = true;
                    MensajeResultado = $"Se alcanzo el limite maximo de {LimiteTransiciones} transiciones sin finalizar.";
                    return;
                }

                sigue = true;
                TransicionesEjecutadas++;

                // Aplica la transición: cambia estado, escribe en la cinta y mueve el cabezal.
                transicionActual.EstadoActual = transicionFormal.EstadoSiguiente;
                EscribirCinta(Cabezal, transicionFormal.SimboloCinta);
                MoverCabezal(transicionFormal.MoverA);

                // Registra la cinta y el cabezal ya actualizados tras el paso.
                HistorialPasos.Add($"Paso {TransicionesEjecutadas} | Estado: {transicionActual.EstadoActual} | Cinta: {FormatearCintaConCabezal()}");

                break;
            }

            // Si no hay más transiciones aplicables, evalúa si quedó en un estado final.
            if (!sigue)
            {
                if (MaquinaTuringFormalizacion.F.Contains(transicionActual.EstadoActual))
                {
                    Aceptada = true;
                    MensajeResultado = $"Cadena aceptada en el estado '{transicionActual.EstadoActual}' tras {TransicionesEjecutadas} transiciones.";
                }
                else
                {
                    Aceptada = false;
                    MensajeResultado = $"Cadena rechazada o detenida sin transicion valida en el estado '{transicionActual.EstadoActual}'.";
                }

                return;
            }
        }
    }

    // Mueve el cabezal y agrega símbolos blancos si se llega a un extremo de la cinta.
    public void MoverCabezal(string dir)
    {
        Cabezal += DireccionANum(dir);

        if (Cabezal < 0)
        {
            Cabezal = 0;
            Cinta.Insert(0, simboloBlanco);
        }
        else if (Cabezal >= Cinta.Count)
        {
            Cinta.Add(simboloBlanco);
        }
    }

    // Sobrescribe el carácter de la cinta en la posición indicada.
    public void EscribirCinta(int pos, string caracter)
    {
        if (pos < 0 || pos >= Cinta.Count || string.IsNullOrEmpty(caracter))
            return;

        Cinta[pos] = caracter[0];
    }
    
    // Construye una representación de la cinta marcando la posición del cabezal con [X].
    private string FormatearCintaConCabezal()
    {
        var celdas = new List<string>(Cinta.Count);

        for (int i = 0; i < Cinta.Count; i++)
        {
            if (i == Cabezal)
            {
                celdas.Add($"[{Cinta[i]}]");
            }
            else
            {
                celdas.Add(Cinta[i].ToString());
            }
        }

        return string.Join(" ", celdas);
    }
}
