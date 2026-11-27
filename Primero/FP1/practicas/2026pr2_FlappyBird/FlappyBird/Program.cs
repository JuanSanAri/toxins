using System.Runtime.ExceptionServices;

namespace FlappyBird
{
    internal class Program
    {
        static Random rnd = new Random(); // generador de aleatorios para colocar los obstáculos verticales

        const bool DEBUG = true; // para sacar información de depuración en el Renderizado

        const int ANCHO = 8, ALTO = 9, // tamaño del área de juego
                  SEP_OBS = 6, // separación horizontal entre obstáculos
                  HUECO = 7, // hueco de los obstáculos (en vertical)
                  COL_BIRD = ANCHO / 3, // columna fija del pájaro
                  IMPULSO = 3, // unidades de ascenso por aleteo
                  DELTA = 300; // retardo entre frames (ms)

        static void Main()
        { // programa principal
            int[] suelo, // l.inferior, tamaño ANCHO, donde no hay obstáculo valor ALTO - 1
                  techo; // l.superior, tamaño ANCHO, donde no hay obstáculo valor 0
            int fil, // altura sobre el suelo del pollo
                ascenso, // unidad de ascenso/descenso del pollo, if ESPACIO, = IMPULSO
                frame, // contador de frames (vueltas del bucle principal)
                puntos; // contador de obstáculos superados
            bool colision; // determina si el pollo se la ha dao

            Inicializa(out suelo, out techo, out fil, out ascenso, out frame, out puntos, out colision);
            Render(suelo, techo, fil, frame, puntos, colision);
        }

        static void Inicializa(out int[] suelo, out int[] techo, out int fil, out int ascenso, out int frame, out int puntos, out bool colision)
        {
            // creación límites
            suelo = new int[ANCHO];
            suelo = [0, 1, 0, 0, 2, 0, 0, 3, 0];
            //for (int i = 0; i < suelo.Length; i++) suelo[i] = ALTO - 1;
            techo = new int[ANCHO];
            techo = [7, 5, 7, 7, 6, 7, 7, 7, 7];
            //for (int j = 0; j < techo.Length; j++) techo[j] = 0;

            fil = ALTO / 2;
            ascenso = -1;
            frame = 0;
            puntos = 0;
            colision = false;
        }

        static void Render(int[] suelo, int[] techo, int fil, int frame, int puntos, bool colision)
        {
            // Límites y obstáculos
            // TECHO
            for (int i = 0; i < techo.Length; i++)
            {
                Console.SetCursorPosition(i * 2, 0);
                Console.BackgroundColor = ConsoleColor.Blue;
                Console.Write("  ");
                if (techo[i] < ALTO - 2)
                {
                    for (int k = techo[i]; k < ALTO - 1; k++)
                    {
                        Console.SetCursorPosition(i * 2, ALTO - 2 - k);
                        Console.Write("  ");
                    }
                }
            }

            // SUELO
            for (int j = 0; j < suelo.Length; j++)
            {
                Console.SetCursorPosition(j * 2, ALTO - 1);
                Console.BackgroundColor = ConsoleColor.Blue;
                Console.Write("  ");
                if (suelo[j] > 0)
                {
                    for (int k = suelo[j]; k > 0; k--)
                    {
                        Console.SetCursorPosition(j * 2, ALTO - 1 - k);
                        Console.Write("  ");
                    }
                }
            }
            //Console.ResetColor();

            // Pollo
            Console.SetCursorPosition(COL_BIRD, fil);
            if (colision)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.Write("**");
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.Magenta;
                Console.Write("->");
            }
            Console.ResetColor();

            // Puntos
            Console.SetCursorPosition(0, ALTO + 1);
            Console.Write($"Puntos: {puntos}");

            // DEBUG
            if (DEBUG)
            {
                Console.WriteLine();
                for (int i = 0; i < techo.Length; i++) Console.Write(techo[i] + " ");
                Console.Write("    (techo)");
                Console.WriteLine();
                for (int i = 0; i < suelo.Length; i++) Console.Write(suelo[i] + " ");
                Console.Write("    (suelo)");
                Console.WriteLine();
                Console.Write($"Pos pollo: {fil}");
                Console.Write($"  Frame: {frame}");
            }
        }

    }
}