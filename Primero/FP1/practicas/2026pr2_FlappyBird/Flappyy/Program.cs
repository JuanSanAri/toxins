// Juan Sánchez Arias

namespace Flappyy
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
            int[] suelo, // l.inferior, tamaño ANCHO, donde no hay obstáculo valor ALTO - 1
                  techo; // l.superior, tamaño ANCHO, donde no hay obstáculo valor 0
            int fil, // altura sobre el suelo del pollo
                ascenso, // unidad de ascenso/descenso del pollo, if ESPACIO, = IMPULSO
                frame, // contador de frames (vueltas del bucle principal)
                puntos; // contador de obstáculos superados
            bool colision = false; // determina si el pollo se la ha dao

            // CONDICIONES MÍAS
            bool abortado = false;

            Inicializa(out suelo, out techo, out fil, out ascenso, out frame, out puntos, out colision);

            while (!colision && !abortado)
            {
                char c = LeeInput();
                if (c == 'q') abortado = true;
                else if (c == 'p') // pausa
                {
                    Console.SetCursorPosition(0, ALTO + 5);
                    Console.WriteLine("PAUSADO, PULSA CUALQUIER TECLA PARA REANUDAR.");
                    Console.ReadKey(true);
                    Console.SetCursorPosition(0, ALTO + 5);
                    Console.WriteLine("                                             ");
                }
                else
                {
                    Mueve(c, ref fil, ref ascenso);
                    colision = Colision(suelo, techo, fil);
                    if (!colision)
                    {
                        Avanza(suelo, techo, ref frame);
                        colision = Colision(suelo, techo, fil);
                        if (!colision) Puntua(suelo, techo, ref puntos);
                    }
                    Render(suelo, techo, fil, frame, puntos, colision);
                }

                System.Threading.Thread.Sleep(DELTA);
            }

            if (abortado)
            {
                Console.Clear();
                Console.Write("Has salido.");
            }
            if (colision)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Te has dado.");
                Console.ResetColor();
            }
        }

        static void Inicializa(out int[] suelo, out int[] techo, out int fil, out int ascenso, out int frame, out int puntos, out bool colision)
        {
            // creación límites
            suelo = new int[ANCHO];
            techo = new int[ANCHO];
            for (int i = 0; i < suelo.Length; i++)
            {
                suelo[i] = 0;
                techo[i] = ALTO - 1;
            }

            // resto
            fil = ALTO / 2;
            ascenso = -1;
            frame = 0;
            puntos = 0;
            colision = false;
        }

        static void Render(int[] suelo, int[] techo, int fil, int frame, int puntos, bool colision)
        {
            Console.Clear();
            // Límites y obstáculos
            // TECHO
            for (int i = 0; i < techo.Length; i++)
            {
                Console.SetCursorPosition(i * 2, 0);
                Console.BackgroundColor = ConsoleColor.Blue;
                Console.Write("  ");
                if (techo[i] < ALTO - 1)
                {
                    for (int k = techo[i]; k < ALTO - 1; k++)
                    {
                        Console.SetCursorPosition(i * 2, ALTO - 1 - k);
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

            // Pollo
            Console.SetCursorPosition(COL_BIRD * 2, fil);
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
                for (int i = 0; i < suelo.Length; i++) Console.Write(suelo[i] + "  ");
                Console.Write("    (suelo)");
                Console.WriteLine();
                Console.Write($"Pos pollo: {fil}");
                Console.Write($"  Frame: {frame}");
            }
        }
        // Nota corrección: un array solo es ref/out cuando estoy haciendo new/asignando tamaño
        static void Avanza(int[] suelo, int[] techo, ref int frame)
        {
            for (int i = 0; i < suelo.Length - 1; i++)
            {
                suelo[i] = suelo[i + 1];
                techo[i] = techo[i + 1];
            }
            if (frame % SEP_OBS == 0)
            {
                suelo[ANCHO - 1] = rnd.Next(0, ALTO / 3);
                techo[ANCHO - 1] = suelo[ANCHO - 1] + HUECO; // enunciado t = HUECO - 1 + s
            }
            else
            {
                suelo[ANCHO - 1] = 0;
                techo[ANCHO - 1] = ALTO - 1;
            }
            frame++;
        }

        static void Mueve(char ch, ref int fil, ref int ascenso)
        {
            if (ch == 'i') ascenso = IMPULSO;

            if (ascenso >= 0)
            {
                fil--;
                ascenso--;
            }
            else
            {
                fil++;
            }
        }

        static bool Colision(int[] suelo, int[] techo, int fil)
        {
            return fil >= ALTO - 1 - suelo[COL_BIRD] || fil <= ALTO - 1 - techo[COL_BIRD];
        }

        static void Puntua(int[] suelo, int[] techo, ref int puntos)
        {
            if (suelo[COL_BIRD] != 0 || techo[COL_BIRD] != ALTO - 1) puntos++;
        }

        static char LeeInput()
        {
            char d = ' ';

            if (Console.KeyAvailable)
            {
                string tecla = Console.ReadKey(true).Key.ToString();
                switch (tecla)
                {
                    case "Spacebar": d = 'i'; break; // impulso
                    case "P": d = 'p'; break; // pausa
                    case "Q": d = 'q'; break; // abortar

                    default: d = ' '; break;
                }
            }
            return d;
        }
    }
}