namespace Formalizacion;

 public class MaquinaTuring { // Clase que maneja la lógica del recorrido de toda la máquina de turing, con su cinta incluída.
    public TransicionMT transicionActual = new TransicionMT(); // Transición actual para saber a dónde debe desplazarse.

    public List<char> Cinta = new List<char>();
    public int Cabezal = 0;
    private string input = "10110001"; // Reemplazar por el input en la caja de texto de la interfaz gráfica.

    // TODO: Instanciar la máquina de turing y ejecutar su lógica ( Progresar() ) cuando se pulse el botón en la sección de ingresar entrada.
    // TODO: Eliminar las líneas de código "etiquetadas" con <debug> y reemplazar por mensajes en alguna sección de la interfaz los "etiquetados" con <mensaje>
    // TODO: Agregar el seguimiento de la cinta y su cabezal en la interfaz gráfica (se puede apoyar del código que dejé yo (Milton) el cual funciona en ciclos, así se evita almacenar un "historial").
    public MaquinaTuring() { // Constructor de la clase. Se manda a llamar cuando la clase es instancia en un objeto, puede verse como un "inicializador".
        // <debug>
            Console.WriteLine("-----> MÁQUINA DE TURING <-----");
            Console.WriteLine("Caracteres de la cinta:");
        // </debug>
        transicionActual.EstadoActual = MaquinaTuringFormalizacion.q0;
        
        foreach (char c in input) {
            if (!MaquinaTuringFormalizacion.E.Contains(c.ToString())) {
                // <mensaje>
                    Console.WriteLine("ENTRADA CON CARACTERES INEXISTENTES EN LA MÁQUINA DE TURING");
                // </mensaje>
                return;
            }
            Cinta.Add(c);
            // <debug>
                Console.Write(c);
            // </debug>
        }
        Console.WriteLine();
        transicionActual.SimboloEntrada = Cinta[0].ToString();
    }

    public int DireccionANum(string dir) {
        switch (dir) {
            case "R":
                return 1;
            case "L":
                return -1;
            case "S":
                return 0;
        }
        return 0;
    }

    public async Task Progresar() {
        bool sigue; // Identifica que la última entrada tuviera una ruta válida.
        while (true) {
            sigue = false;
            foreach (TransicionMT transicionFormal in MaquinaTuringFormalizacion.Transiciones) {
                if (transicionActual.EstadoActual != transicionFormal.EstadoActual)
                    continue; // Si el estado actual no coincide, ignóralo.
                if (Cinta[Cabezal].ToString() != transicionFormal.SimboloEntrada)
                    continue; // Si el símbolo de entrada no es el esperado, ignóralo.
                
                // <debug>
                    Console.WriteLine("Cabezal: " + Cabezal);
                    Console.WriteLine(Cinta[Cabezal].ToString());
                    Console.WriteLine(transicionFormal.SimboloEntrada);
                // </debug>
           
                sigue = true;
                // Este flujo se ejecuta cuando se da con la transición correcta
                // (por ejemplo, estar en q0 y recibir un 1 de entrada, se busca la transición que corresponda a eso).
                
                // <debug>
                    Console.WriteLine("Estado Actual: " + transicionActual.EstadoActual);
                    Console.WriteLine("Estado Siguiente: " + transicionFormal.EstadoSiguiente);
                // </debug>
                
                transicionActual.EstadoActual = transicionFormal.EstadoSiguiente;
                
                EscribirCinta(Cabezal, transicionFormal.SimboloCinta); // Se escribe en la cinta el símbolo indicado.
                MoverCabezal(transicionFormal.MoverA);
                
                break;
            }

            if (!sigue && MaquinaTuringFormalizacion.F.Contains(transicionActual.EstadoActual)) {
                // <mensaje>
                    Console.WriteLine("TODOBIEN!!!!!!!!!!!!!!");
                // </mensaje>
                return;
            } else if (!sigue) {
                break;
            }
            
        }
        // <mensaje>
            Console.WriteLine("¡¡¡¡¡¡¡¡¡¡¡¡¡TODOMAL");
        // </mensaje>
    }
    
    public void MoverCabezal(string dir){
        Cabezal += DireccionANum(dir); // Se mueve el cabezal a la dirección que indica la transición.
        if (Cabezal < 0) {
            Cabezal = 0;
            Cinta.Insert(Cabezal, MaquinaTuringFormalizacion.B.ToCharArray()[0]); // Agrega el símbolo de cinta a la izquierda.
            
        } else if (Cabezal >= Cinta.Count) {

            Cinta.Add(MaquinaTuringFormalizacion.B.ToCharArray()[0]); // Agrega el símbolo de cinta a la derecha.
        }
    }
    
    public void EscribirCinta(int pos, string caracter) {
        Cinta[pos] = caracter.ToCharArray()[0]; // Sobreescribe el símbolo de cinta en la casilla marcada por el cabezal.
        
        // <debug>
            Console.WriteLine("Caracteres de la cinta:");
            foreach (char c in Cinta) {
                Console.Write(c);
            }
            Console.WriteLine();
        // </debug>
    }
}