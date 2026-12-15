using System;
using System.IO;

class Hitori
{
    static void Main()
    {
        int[,] tab;      // números del tablero
        bool[,] tachadas; // casillas tachadas
        int fil, col;     // posición del cursor

        fil = col = 0;

        tab = new int[,]{
            {4, 4, 1, 2},
            {3, 2, 3, 1},
            {1, 3, 2, 4},
            {2, 1, 4, 3}};

        tachadas = new bool[,]{
            {true, false, false, false},
            {false, false, false, false},
            {false, false, false, false},
            {false, false, false, false}};


        // LO MÍO
        Console.CursorVisible = false; // estilo

        bool abortado = false; // Booleana salir
        bool win = false; // Booleana ganar
        char c; // Input
        string r = ""; // Variable para las respuestas del guarda/lee
        do
        {
            Console.Write("Quieres tirar del tablero de ejemplo o archivo? [e/a]: ");
            r = Console.ReadLine();
        }
        while (r != "a" && r != "e");
        if (r == "a")
        {
            Console.WriteLine("Archivo (file.txt por defecto): ");
            string file = Console.ReadLine();
            LeeArchivo(file, out tab, out tachadas, out fil, out col);
        }
        Render(tab, tachadas, fil, col);

        while (!abortado && !win)
        {
            c = LeeInput();
            ProcesaInput(c, tachadas, ref fil, ref col);
            if (c == 'q') abortado = true;
            else
            {
                Render(tab, tachadas, fil, col);
                bool repes = RepetidosMatriz(tab, tachadas);
                if (!repes) win = true;
            }
        }

        if (abortado)
        {
            Console.Clear();
            do
            {
                Console.Write("Has salido!! Te gustaría guardar la partida? [s/n]");
                r = Console.ReadLine();
            } while (r != "s" && r != "n");

            if (r == "s")
            {
                SalvaArchivo("file.txt", tab, tachadas);
                Console.Clear();
                Console.WriteLine("Partida guardada en el archivo file.txt");
            }
        }
        if (win)
        {
            Console.Clear();
            Console.Write("Has ganado!!");
        }


    } // Main

    static void Render(int[,] tab, bool[,] tachadas, int fil, int col)
    {
        Console.Clear();

        int N = tab.GetLength(0);
        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N; j++)
            {
                if (tachadas[i, j]) Console.BackgroundColor = ConsoleColor.DarkRed;
                Console.Write(tab[i, j]);
                Console.ResetColor();
                Console.Write(" ");
            }
            Console.WriteLine();
        }

        Console.SetCursorPosition(2 * col, fil);
        Console.BackgroundColor = ConsoleColor.Gray;
        Console.ForegroundColor = ConsoleColor.Black;
        if (tachadas[fil, col]) Console.BackgroundColor = ConsoleColor.DarkRed;
        Console.Write(tab[fil, col]);
        Console.ResetColor();
    }

    static void ClickCasilla(bool[,] tachadas, int fil, int col)
    {
        int N = tachadas.GetLength(0);
        // Si está tachada puede destachar en cualquier momento
        if (tachadas[fil, col]) tachadas[fil, col] = false;

        // Si no está tachada
        else if ((fil == N - 1 || !tachadas[fil + 1, col])
            && (fil == 0 || !tachadas[fil - 1, col])
            && (col == N - 1 || !tachadas[fil, col + 1])
            && (col == 0 || !tachadas[fil, col - 1]))
            tachadas[fil, col] = true;
    }

    static char LeeInput()
    {
        char d = ' ';

        string tecla = Console.ReadKey(true).Key.ToString();
        switch (tecla)
        {
            /* INPUTS ELEMENTALES PARA EL JUEGO BÁSICO */

            // movimiento del cursor 	
            case "LeftArrow": d = 'l'; break;
            case "UpArrow": d = 'u'; break;
            case "RightArrow": d = 'r'; break;
            case "DownArrow": d = 'd'; break;

            // pulsacion de casilla (click)
            case "Spacebar": d = 'c'; break;

            // terminar juego
            case "Escape": case "q": d = 'q'; break;
            default: d = ' '; break;
        }
        return d;
    }

    static void ProcesaInput(char c, bool[,] tachadas, ref int fil, ref int col)
    {
        int N = tachadas.GetLength(0);

        if (c == 'u' && fil > 0) fil--;
        else if (c == 'd' && fil < N - 1) fil++;
        else if (c == 'l' && col > 0) col--;
        else if (c == 'r' && col < N - 1) col++;
        else if (c == 'c') ClickCasilla(tachadas, fil, col);
    }

    static int[] DameFil(int[,] tab, bool[,] tachadas, int i)
    {
        int N = tab.GetLength(0);
        int[] fila = new int[N];

        for (int j = 0; j < N; j++)
        {
            if (!tachadas[i, j]) fila[j] = tab[i, j];
            else fila[j] = -1;
        }
        return fila;
    }

    static int[] DameCol(int[,] tab, bool[,] tachadas, int i)
    {
        int N = tab.GetLength(0);
        int[] col = new int[N];

        for (int j = 0; j < N; j++)
        {
            if (!tachadas[j, i]) col[j] = tab[j, i];
            else col[j] = -1;
        }
        return col;
    }

    static bool RepetidosVector(int[] v)
    {
        int N = v.Length;
        bool repe = false;
        int i = 0;

        while (!repe && i < N - 1)
        {
            int j = i + 1;
            while (!repe && j < N)
            {
                if (v[i] == v[j] && v[i] != -1) repe = true;
                j++;
            }
            i++;
        }
        return repe;
    }

    static bool RepetidosMatriz(int[,] tab, bool[,] tachadas)
    {
        int N = tab.GetLength(0);
        bool repe = false;

        int i = 0;
        while (!repe && i < N)
        {
            int[] fila = DameFil(tab, tachadas, i);
            int[] col = DameCol(tab, tachadas, i);
            if (RepetidosVector(fila) || RepetidosVector(col)) repe = true;

            i++;
        }
        return repe;
    }

    static void SalvaArchivo(string file, int[,] tab, bool[,] tachadas)
    {
        StreamWriter sw = new StreamWriter(file);
        int N = tab.GetLength(0);
        sw.Write(N);
        sw.WriteLine();
        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N; j++)
            {
                sw.Write(tab[i, j] + " ");
            }
            sw.WriteLine();
        }
        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N; j++)
            {
                if (!tachadas[i, j]) sw.Write("f ");
                else sw.Write("t ");
            }
            sw.WriteLine();
        }

        sw.Close();
    }

    static void LeeArchivo(string file, out int[,] tab, out bool[,] tachadas, out int fil, out int col)
    {
        StreamReader sr = new StreamReader(file);

        // FIL/COL
        fil = col = 0;

        // TAB/TACHADAS
        int N = int.Parse(sr.ReadLine());
        tab = new int[N, N];
        tachadas = new bool[N, N];

        // TAB VALORES
        for (int i = 0; i < N; i++)
        {
            string[] nums = sr.ReadLine().Split(" ", StringSplitOptions.RemoveEmptyEntries);
            for (int j = 0; j < N; j++)
            {
                tab[i, j] = int.Parse(nums[j]);
            }
        }

        // TACHADAS VALORES
        for (int i = 0; i < N; i++)
        {
            string[] marcadas = sr.ReadLine().Split(" ", StringSplitOptions.RemoveEmptyEntries);
            for (int j = 0; j < N; j++)
            {
                tachadas[i, j] = marcadas[j] == "t";
                // Cuando marcada[j] es "t" tachadas es true, en otro caso es false
            }
        }

        sr.Close();
    }

}