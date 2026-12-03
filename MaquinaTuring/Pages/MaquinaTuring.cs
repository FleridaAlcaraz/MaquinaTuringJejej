namespace Formalizacion;

 public class MaquinaTuring { // Clase que maneja la lógica del recorrido de toda la máquina de turing, con su cinta incluída.
    public TransicionMT transicionActual = new TransicionMT(); // Identifica las propiedades de la transición actual (para identificar qué debe hacer).
    public List<char> Cinta = new List<char>();
    public int Cabezal = 0;
    private string input = "10110001";

    public MaquinaTuring() { // Constructor de la clase. Se manda a llamar cuando la clase es instancia en un objeto, puede verse como un "inicializador".
        Console.WriteLine("-----> MÁQUINA DE TURING <-----");
        transicionActual.EstadoActual = MaquinaTuringFormalizacion.q0;
        Console.WriteLine("Caracteres de la cinta:");
        foreach (char c in input) {
            if (!MaquinaTuringFormalizacion.E.Contains(c.ToString())) {
                Console.WriteLine("ENTRADA CON CARACTERES INEXISTENTES EN LA MÁQUINA DE TURING");
                return;
            }
            Cinta.Add(c);

            Console.Write(c);
        }
        Console.WriteLine();
        transicionActual.SimboloEntrada = Cinta[0].ToString();
        Progresar();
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

    public void Progresar() {
        bool sigue;
        while (true) {
            sigue = false;
            foreach (TransicionMT transicionFormal in MaquinaTuringFormalizacion.Transiciones) {

                
                if (transicionActual.EstadoActual != transicionFormal.EstadoActual)
                    continue; // Si el estado actual no coincide, ignóralo.
                if (Cinta[Cabezal].ToString() != transicionFormal.SimboloEntrada)
                    continue; // Si el símbolo de entrada no es el esperado, ignóralo.
                Console.WriteLine("Cabezal: " + Cabezal);
                Console.WriteLine(Cinta[Cabezal].ToString());
                Console.WriteLine(transicionFormal.SimboloEntrada);
                sigue = true;
                // Este flujo se ejecuta cuando se da con la transición correcta
                // (por ejemplo, estar en q0 y recibir un 1 de entrada, se busca la transición que corresponda a eso).
                Console.WriteLine("Estado Actual: " + transicionActual.EstadoActual);
                transicionActual.EstadoActual = transicionFormal.EstadoSiguiente;
                Console.WriteLine("Estado Siguiente: " + transicionActual.EstadoActual);
                EscribirCinta(Cabezal, transicionFormal.SimboloCinta); // Se escribe en la cinta el símbolo indicado.
                MoverCabezal(transicionFormal.MoverA);
                
                break;
            }

            if (!sigue && MaquinaTuringFormalizacion.F.Contains(transicionActual.EstadoActual)) {
                Console.WriteLine("TODOBIEN!!!!!!!!!!!!!!");
                return;
            } else if (!sigue) {
                break;
            }
            
        }
        Console.WriteLine("¡¡¡¡¡¡¡¡¡¡¡¡¡TODOMAL");
        // error
    }
    
    public void MoverCabezal(string dir){
        Cabezal += DireccionANum(dir); // Se mueve el cabezal a la dirección que indica la transición.
        if (Cabezal < 0) {
            Cabezal = 0;
            Cinta.Insert(Cabezal, MaquinaTuringFormalizacion.B.ToCharArray()[0]);
            
        } else if (Cabezal >= Cinta.Count) {

            Cinta.Add(MaquinaTuringFormalizacion.B.ToCharArray()[0]);
        }
    }
    
    public void EscribirCinta(int pos, string caracter) {
        Cinta[pos] = caracter.ToCharArray()[0];
        
        Console.WriteLine("Caracteres de la cinta:");
        foreach (char c in Cinta) {
            Console.Write(c);
        }
        Console.WriteLine();
    }
}