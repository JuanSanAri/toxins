namespace FlappyBird
{
    internal class Program
    {
        static Random rnd = new Random(); // generador de aleatorios para colocar los obstáculos verticales

        const bool DEBUG = true; // para sacar información de depuración en el Renderizado

        const int ANCHO = 22, ALTO = 14, // tamaño del área de juego
                  SEP_OBS = 6, // separación horizontal entre obstáculos
                  HUECO = 7, // hueco de los obstáculos (en vertical)
                  COL_BIRD = ANCHO / 3, // columna fija del pájaro
                  IMPULSO = 3, // unidades de ascenso por aleteo
                  DELTA = 300; // retardo entre frames (ms)

        static void Main()
        { // programa principal
            int[] suelo, techo;
            int fil, ascenso, frame, puntos;
            bool colision;

            System.Threading.Thread.Sleep(DELTA);
        }

        void Inicializa(int[] suelo, int[] techo, int fil, int ascenso, int frame, int puntos, bool colision)
        {

        }

        static char LeeInput()
        {
            char d = ' ';

            string tecla = Console.ReadKey(true).Key.ToString();
            switch (tecla)
            {
                case "Spacebar": d = 'i'; break; // impulso
                case "p": d = 'p'; break; // pausa
                case "q": d = 'q'; break; // abortar

                default: d = ' '; break;
            }
            return d;
        }
    }
}