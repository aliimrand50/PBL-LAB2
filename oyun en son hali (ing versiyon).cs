using System;
using System.Data;
using System.IO;
using System.Text;


namespace oyun_en_son_hali__ing_
{
     class Program
     {
        
        
            // =====================================================================
            //  VARIABLES
            // =====================================================================
            static int size = 5;   // side length of the board and puzzle (max 5)
            static int pieceCount = 7;   // number of pieces
            static int pieceSize = 3;   // side length of the pieces (3x3x3)

            // size of the game screen
            const int WIDTH = 125;
            const int HEIGHT = 56;

            // =====================================================================
            //  MENU
            // =====================================================================
            static void Main(string[] args)
            {
                Console.OutputEncoding = Encoding.UTF8;   // so the box characters display correctly

                bool gameOn = true;
                while (gameOn)
                {
                    string choice = ShowMainMenu();   // show the menu, get the choice

                    if (choice == "1")
                        StartGame();
                    else if (choice == "2")
                        ShowHowToPlay();
                    else if (choice == "3")
                    {
                        ShowExitScreen();
                        gameOn = false;   // ends the loop, the game exits
                    }
                    else
                        ShowInvalidInput();
                }
            }

            // draws the menu, returns the choice (function)
            static string ShowMainMenu()
            {
                Console.Clear();
                Console.ResetColor();
                Console.SetCursorPosition(3, 6);
                Console.WriteLine("                                 ╔═══════════════════════════════════════════════╗");
                Console.WriteLine("                                    ║                                               ║");
                Console.WriteLine("════════════════════════════════════╣                     CUBES                     ╠═══════════════════════════════════");
                Console.WriteLine("                                    ║                                               ║");
                Console.WriteLine("                                    ╚═══════════════════════════════════════════════╝");


                Console.SetCursorPosition(6, 12);
                Console.WriteLine("                                ──────                                ────── ");
                Console.WriteLine("                                     /     /│       1-Start Game           /     /│");
                Console.WriteLine("                                    ┌─────┐ │       2-How To Play         ┌─────┐ │");
                Console.WriteLine("                                    │     │ │       3-Exit                │     │ │");
                Console.WriteLine("                                    │     │/                              │     │/ ");
                Console.WriteLine("                                    └─────┘                               └─────┘");


                Console.SetCursorPosition(48, 20);
                Console.WriteLine("Your Choice:");
                Console.SetCursorPosition(48, 21);
                Console.WriteLine("────────────");


                Console.SetCursorPosition(62, 20);
                return Console.ReadLine();
            }

            // starts the game (procedure)
            static void StartGame()
            {
                try
                {
                    RunGame();
                }
                catch (FileNotFoundException)
                {
                    Console.ResetColor();
                    Console.CursorVisible = true;
                    Console.Clear();
                    Console.WriteLine("puzzle1.txt veya pieces1.txt bulunamadi!");
                    Console.WriteLine("Dosyalari projeye ekle ve 'Copy to Output Directory = Copy if newer' yap.");
                    Console.WriteLine("Press enter to return the main menu...");
                    Console.ReadLine();
                }
            }

            // how to play screen (procedure)
            static void ShowHowToPlay()
            {
                Console.Clear();
                Console.SetCursorPosition(41, 3);
                Console.WriteLine("┌───────────────────────────────────┐");
                Console.WriteLine("                                         │            HOW TO PLAY            │");
                Console.WriteLine("                                         └───────────────────────────────────┘");
                Console.SetCursorPosition(20, 7);
                Console.WriteLine("┌──────────────────────────────────────────────────────────────────────────────┐");
                Console.WriteLine("                    │  Game Purpose                                                                │");
                Console.WriteLine("                    │ ──────────────                                                               │");
                Console.WriteLine("                    │ The aim of the game is constructing the target puzzle by using cubic pieces. │");
                Console.WriteLine("                    │                                                                              │");
                Console.WriteLine("                    │  Game Screen                                                                 │");
                Console.WriteLine("                    │ ─────────────                                                                │");
                Console.WriteLine("                    │ Top left area is the game playing area: Board (B).                           │");
                Console.WriteLine("                    │ Bottom left area is the target puzzle: Puzzle (P).                           │");
                Console.WriteLine("                    │ Top right mini area is 3D cursor piece: Cursor (C).                          │");
                Console.WriteLine("                    │                                                                              │");
                Console.WriteLine("                    │ Game Explanation                                                             │");
                Console.WriteLine("                    │ ─────────────────                                                            │");
                Console.WriteLine("                    │ 1-First, you need to examine the shape in the target puzzle in 3D.           │");
                Console.WriteLine("                    │ 2-Then, look at the shape provided at the cursor in 3D as well.              │");
                Console.WriteLine("                    │ 3-Finally, place it onto the game board in a way that matches the shape in   │");
                Console.WriteLine("                    │ the target puzzle.                                                           │");
                Console.WriteLine("                    │                                                                              │");
                Console.WriteLine("                    │ Press enter to return the main menu...                                       │");
                Console.WriteLine("                    └──────────────────────────────────────────────────────────────────────────────┘");

                Console.ReadLine();
            }

            // exit screen (procedure)
            static void ShowExitScreen()
            {
                Console.Clear();
                Console.SetCursorPosition(44, 10);
                Console.WriteLine("──────────────────────────────────────");
                Console.WriteLine("                                           /                                     /│");
                Console.WriteLine("                                          /       THANK YOU FOR PLAYING!        / │");
                Console.WriteLine("                                         /                                     /  │");
                Console.WriteLine("                                        ┌─────────────────────────────────────┐   │");
                Console.WriteLine("                                        │                                     │  /");
                Console.WriteLine("                                        │     Please, press enter to exit.    │ /");
                Console.WriteLine("                                        │                                     │/");
                Console.WriteLine("                                        └─────────────────────────────────────┘");

                Console.ReadLine();
            }

            // invalid input message (procedure)
            static void ShowInvalidInput()
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.SetCursorPosition(48, 22);
                Console.WriteLine("INVALID INPUT! Please enter 1, 2 or 3.");
                Console.SetCursorPosition(48, 23);
                Console.WriteLine("Please enter to try again.");
                Console.ReadLine();
            }

            // =====================================================================
            //  READING FROM FILE
            //  Arrays are in [z, row, x] order. A filled cube is 'x', an empty cube is '.'
            //  In the file, each line is a y level, each group separated by spaces is a z layer,
            //  and each letter in a group is an x. So the file and the array are in the same order.
            // =====================================================================
            static char[,,] LoadPuzzle(string fileName)
            {
                char[,,] puzzle = new char[size, size, size];
                string[] lines = File.ReadAllLines(fileName);

                for (int row = 0; row < size; row++)
                {
                    string[] layers = lines[row].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    for (int z = 0; z < size; z++)
                        for (int x = 0; x < size; x++)
                            puzzle[z, row, x] = (layers[z][x] == 'X') ? 'x' : '.';
                }
                return puzzle;
            }

            // reads all 7 pieces, pieces[p] = the p-th piece (3x3x3)
            static char[][,,] LoadPieces(string fileName)
            {
                char[][,,] pieces = new char[pieceCount][,,];
                string[] lines = File.ReadAllLines(fileName);

                for (int p = 0; p < pieceCount; p++)
                {
                    pieces[p] = new char[pieceSize, pieceSize, pieceSize];
                    int start = p * 5 + 1;   // each piece is 5 lines: number, 3 shape lines, empty line

                    for (int row = 0; row < pieceSize; row++)
                    {
                        string[] layers = lines[start + row].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                        for (int z = 0; z < pieceSize; z++)
                            for (int x = 0; x < pieceSize; x++)
                                pieces[p][z, row, x] = (layers[z][x] == 'X') ? 'x' : '.';
                    }
                }
                return pieces;
            }

            // creates an empty board (all '.')
            // '.' is empty, '1'..'7' is the number of the piece that placed the cube
            static char[,,] CreateBoard()
            {
                char[,,] board = new char[size, size, size];
                for (int i = 0; i < size; i++)
                    for (int j = 0; j < size; j++)
                        for (int k = 0; k < size; k++)
                            board[i, j, k] = '.';
                return board;
            }

            // ---------------- COLOR ----------------

            // 7-color table. Whatever the number is, it wraps around with % 7
            static ConsoleColor ColorSwatch(int n)
            {
                switch (n % 7)
                {
                    case 0: return ConsoleColor.White;
                    case 1: return ConsoleColor.Yellow;
                    case 2: return ConsoleColor.Green;
                    case 3: return ConsoleColor.Red;
                    case 4: return ConsoleColor.Magenta;
                    case 5: return ConsoleColor.Blue;
                    default: return ConsoleColor.DarkGray;
                }
            }

            // ---------------- DRAWING ----------------

            // writes a single cube to the screen (character and color)
            // '#' in the template is skipped, '@' is replaced with the text on top of the cube (piece number or X)
            static void drawCupe(char[,] table, ConsoleColor[,] color, string[] template, int row0, int column0, char label, ConsoleColor paint)
            {
                for (int i = 0; i < template.Length; i++)
                {
                    for (int j = 0; j < template[i].Length; j++)
                    {
                        int r = i + row0;
                        int c = j + column0;

                        // skip the places outside the array (so the program doesn't crash)
                        if (r < 0 || c < 0 || r >= table.GetLength(0) || c >= table.GetLength(1))
                            continue;

                        char ch = template[i][j];

                        if (ch == '#')
                            continue;

                        if (ch == '@')
                            ch = label;

                        table[r, c] = ch;
                        color[r, c] = paint;
                    }
                }
            }

            // draws a cube at every place in the label array that is not '.'
            // etiket: the text on the cube, renkNo: color number (0-6)
            static void DrawVolume(char[,] screen, ConsoleColor[,] color, char[,,] label, int[,,] colorcode, string[] template, int shiftUp, int shiftLeft)
            {
                for (int i = label.GetLength(0) - 1; i >= 0; i--)
                {
                    for (int j = label.GetLength(1) - 1; j >= 0; j--)
                    {
                        for (int k = 0; k <= label.GetLength(2) - 1; k++)
                        {
                            int row = j * 3 + (label.GetLength(0) - 1 - i) * 2 + shiftUp;
                            int column = k * 6 + i * 2 + shiftLeft;

                            if (label[i, j, k] != '.')
                            {
                                drawCupe(screen, color, template, row, column, label[i, j, k], ColorSwatch(colorcode[i, j, k]));
                            }
                        }
                    }
                }
            }

            // draws the volume layer by layer in 2D (layers side by side, each cell is 2 characters) (procedure)
            // Filled cell: label character and layer color, empty cell: gray dot
            // In the puzzle the label is a space, so we write 'x' for filled cells
            static void Draw2D(char[,] screen, ConsoleColor[,] color, char[,,] label, int[,,] colorcode, int shiftUp, int shiftLeft)
            {
                int n = label.GetLength(0);

                for (int i = 0; i < n; i++)
                {
                    int left = shiftLeft + i * (label.GetLength(2) * 2 + 2);

                    // layer title: z0, z1, ...
                    string title = "z" + i;
                    for (int h = 0; h < title.Length; h++)
                        PutChar(screen, color, shiftUp, left + h, title[h], ConsoleColor.White);

                    for (int j = 0; j < label.GetLength(1); j++)
                    {
                        for (int k = 0; k < label.GetLength(2); k++)
                        {
                            char e = label[i, j, k];
                            char ch;
                            ConsoleColor paint;

                            if (e == '.')
                            {
                                ch = '.';
                                paint = ConsoleColor.DarkGray;
                            }
                            else
                            {
                                ch = (e == ' ') ? 'x' : e;
                                paint = ColorSwatch(colorcode[i, j, k]);
                            }

                            PutChar(screen, color, shiftUp + 1 + j, left + k * 2, ch, paint);
                        }
                    }
                }
            }

            // writes a single character to the screen array, skips it if it falls outside (procedure)
            static void PutChar(char[,] screen, ConsoleColor[,] color, int r, int c, char ch, ConsoleColor paint)
            {
                if (r >= 0 && c >= 0 && r < screen.GetLength(0) && c < screen.GetLength(1))
                {
                    screen[r, c] = ch;
                    color[r, c] = paint;
                }
            }

            // puts dots on the edges of the 3D area (background)
            // Called before the cubes; when the cubes are drawn on top, they cover the dots (procedure)
            static void DrawFrame(char[,] screen, ConsoleColor[,] color, char[,,] data, int shiftUp, int shiftLeft)
            {
                int nz = data.GetLength(0), ny = data.GetLength(1), nx = data.GetLength(2);
                int[] xs = { 0, nx };
                int[] ys = { 0, ny };
                int[] zs = { 0, nz };

                foreach (int y in ys)   // 4 edges in the x direction
                    foreach (int z in zs)
                        for (int x = 0; x <= nx; x++)
                            PutDot(screen, color, x, y, z, nx, ny, nz, shiftUp, shiftLeft);

                foreach (int x in xs)   // 4 edges in the y direction
                    foreach (int z in zs)
                        for (int y = 0; y <= ny; y++)
                            PutDot(screen, color, x, y, z, nx, ny, nz, shiftUp, shiftLeft);

                foreach (int x in xs)   // 4 edges in the z direction
                    foreach (int y in ys)
                        for (int z = 0; z <= nz; z++)
                            PutDot(screen, color, x, y, z, nx, ny, nz, shiftUp, shiftLeft);
            }

            // puts a '.' at the screen position of the corner point (procedure)
            static void PutDot(char[,] screen, ConsoleColor[,] color, int x, int y, int z, int nx, int ny, int nz, int shiftUp, int shiftLeft)
            {
                int r = shiftUp + (ny - 1) * 3 + (nz - 1) * 2 + 5 - y * 3 - z * 2;
                int c = shiftLeft + x * 6 + z * 2;
                if (r >= 0 && c >= 0 && r < screen.GetLength(0) && c < screen.GetLength(1))
                {
                    screen[r, c] = '.';
                    color[r, c] = ConsoleColor.DarkGray;
                }
            }

            // colors the puzzle or cursor layer by layer: color = layer number
            static void layerPaint(char[,,] data, char labelCharacter, char[,,] label, int[,,] colorcode)
            {
                for (int i = 0; i < data.GetLength(0); i++)
                {
                    for (int j = 0; j < data.GetLength(1); j++)
                    {
                        for (int k = 0; k < data.GetLength(2); k++)
                        {
                            if (data[i, j, k] == 'x')
                            {
                                label[i, j, k] = labelCharacter;
                                colorcode[i, j, k] = i;
                            }
                            else
                            {
                                label[i, j, k] = '.';
                                colorcode[i, j, k] = 0;
                            }
                        }
                    }
                }
            }

            // Combines the Board and the moving cursor into one volume (so the drawing order is correct)
            // Cube on the Board: colored by piece number in piece mode, otherwise by layer
            // Cursor cube: colored by layer, the piece number is written on it
            // Colliding cube: turns red, X is written on it
            static void sceneSetup(char[,,] board, char[,,] cursor, int cx, int cy, int cz, int pieceNumber, bool pieceMode, char[,,] label, int[,,] colorcode)
            {
                for (int i = 0; i < board.GetLength(0); i++)
                {
                    for (int j = 0; j < board.GetLength(1); j++)
                    {
                        for (int k = 0; k < board.GetLength(2); k++)
                        {
                            if (board[i, j, k] != '.')
                            {
                                label[i, j, k] = board[i, j, k];
                                if (pieceMode)
                                    colorcode[i, j, k] = board[i, j, k] - '0';
                                else
                                    colorcode[i, j, k] = i;
                            }
                            else
                            {
                                label[i, j, k] = '.';
                                colorcode[i, j, k] = 0;
                            }
                        }
                    }
                }

                for (int a = 0; a < cursor.GetLength(0); a++)
                {
                    for (int b = 0; b < cursor.GetLength(1); b++)
                    {
                        for (int c = 0; c < cursor.GetLength(2); c++)
                        {
                            if (cursor[a, b, c] != 'x')
                                continue;

                            int z = cz + a;
                            int r = (size - pieceSize) + b - cy;
                            int x = cx + c;

                            // cubes outside the Board are not drawn
                            if (z < 0 || z >= board.GetLength(0) || r < 0 || r >= board.GetLength(1) || x < 0 || x >= board.GetLength(2))
                                continue;

                            if (board[z, r, x] != '.')
                            {
                                label[z, r, x] = 'X';
                                colorcode[z, r, x] = 3;   // 3 = red
                            }
                            else
                            {
                                label[z, r, x] = (char)('0' + pieceNumber);
                                colorcode[z, r, x] = z;
                            }
                        }
                    }
                }
            }

            static void clearScreen(char[,] table, ConsoleColor[,] color)
            {
                // fills the screen with spaces and sets the colors to white
                for (int i = 0; i < table.GetLength(0); i++)
                {
                    for (int j = 0; j < table.GetLength(1); j++)
                    {
                        table[i, j] = ' ';
                        color[i, j] = ConsoleColor.White;
                    }
                }
            }

            static void printScreen(char[,] table, ConsoleColor[,] color)
            {
                // splits each row into parts of the same color and writes them
                for (int i = 0; i < table.GetLength(0); i++)
                {
                    Console.SetCursorPosition(0, i);

                    ConsoleColor lastColor = color[i, 0];
                    Console.ForegroundColor = lastColor;
                    string piece = "";

                    for (int j = 0; j < table.GetLength(1); j++)
                    {
                        if (color[i, j] != lastColor)
                        {
                            Console.Write(piece);
                            piece = "";
                            lastColor = color[i, j];
                            Console.ForegroundColor = lastColor;
                        }
                        piece += table[i, j];
                    }
                    Console.Write(piece);
                }

                Console.ForegroundColor = ConsoleColor.White;

                // lines that separate the areas
                Console.SetCursorPosition(0, 27);
                for (int i = 0; i < WIDTH - 1; i++)
                    Console.Write("-");

                for (int i = 0; i < 27; i++)
                {
                    Console.SetCursorPosition(46, i);
                    Console.Write("|");
                }
            }

            // prepares the window, returns false if it is not big enough (function)
            static bool SetupConsole()
            {
                // Windows Terminal does not accept enlarging the window but reports that it was enlarged.
                // So we don't try at all there, we read the real size (in the old console we try)
                bool windowsTerminal = Environment.GetEnvironmentVariable("WT_SESSION") != null;
                if (!windowsTerminal)
                {
                    try
                    {
                        // doesn't shrink the window, enlarges it if needed (first the buffer, then the window)
                        int w = Math.Max(Console.WindowWidth, WIDTH);
                        int h = Math.Max(Console.WindowHeight, HEIGHT);
                        if (Console.BufferWidth < w || Console.BufferHeight < h)
                            Console.SetBufferSize(Math.Max(Console.BufferWidth, w), Math.Max(Console.BufferHeight, h));
                        Console.SetWindowSize(w, h);
                    }
                    catch (Exception)
                    {
                        // if it can't be enlarged, the check below gives a warning
                    }
                }

                while (Console.WindowWidth < WIDTH || Console.WindowHeight < HEIGHT)
                {
                    Console.Clear();
                    Console.WriteLine("Screen is too small: " + Console.WindowWidth + "x" + Console.WindowHeight + "  (required: " + WIDTH + "x" + HEIGHT + ")");
                    Console.WriteLine("Decrease the font size(Ctrl + mouse wheel) and press Enter.");
                    Console.WriteLine("Esc = Back to menu.");
                    if (Console.ReadKey(true).Key == ConsoleKey.Escape)
                        return false;
                }
                return true;
            }

            // ---------------- GAME LOGIC ----------------

            // how many cubes of the cursor piece collide? (a filled place or outside the Board counts as a collision)
            static int collusionCount(char[,,] board, char[,,] cursor, int cx, int cy, int cz)
            {
                int counter = 0;
                for (int a = 0; a < cursor.GetLength(0); a++)
                {
                    for (int b = 0; b < cursor.GetLength(1); b++)
                    {
                        for (int c = 0; c < cursor.GetLength(2); c++)
                        {
                            if (cursor[a, b, c] == 'x')
                            {
                                int z = cz + a;
                                int r = (size - pieceSize) + b - cy;
                                int x = cx + c;

                                if (z < 0 || z >= board.GetLength(0) || r < 0 || r >= board.GetLength(1) || x < 0 || x >= board.GetLength(2))
                                    counter++;
                                else if (board[z, r, x] != '.')
                                    counter++;
                            }
                        }
                    }
                }
                return counter;
            }

            // writes the piece onto the Board, we write the piece number ('1'..'7')
            static void placement(char[,,] target, char[,,] pieces, int cx, int cy, int cz, int piecesNumber)
            {
                for (int a = 0; a < pieces.GetLength(0); a++)
                    for (int b = 0; b < pieces.GetLength(1); b++)
                        for (int c = 0; c < pieces.GetLength(2); c++)
                            if (pieces[a, b, c] == 'x')
                                target[cz + a, (size - pieceSize) + b - cy, cx + c] = (char)('0' + piecesNumber);
            }

            // Delete key: removes the selected piece from the Board
            static void delete(char[,,] board, int piecesNumber)
            {
                char label = (char)('0' + piecesNumber);
                for (int i = 0; i < board.GetLength(0); i++)
                    for (int j = 0; j < board.GetLength(1); j++)
                        for (int k = 0; k < board.GetLength(2); k++)
                            if (board[i, j, k] == label)
                                board[i, j, k] = '.';
            }

            // how many cubes with the given character (piece number) are on the Board? (function)
            static int boardCount(char[,,] board, int piecesNumber)
            {
                char label = (char)('0' + piecesNumber);
                int counter = 0;
                for (int i = 0; i < board.GetLength(0); i++)
                    for (int j = 0; j < board.GetLength(1); j++)
                        for (int k = 0; k < board.GetLength(2); k++)
                            if (board[i, j, k] == label)
                                counter++;
                return counter;
            }

            // how many cubes are there in the piece in total? (function)
            static int cubeCount(char[,,] pieces)
            {
                int counter = 0;
                foreach (char ch in pieces)
                    if (ch == 'x')
                        counter++;
                return counter;
            }

            // bottom right info area: Piece information and Pieces list (procedure)
            static void writeInfo(char[,,] board, char[,,] cursor, int cx, int cy, int cz, int piecesNumber, bool cursorVisible, int up, int left, int listLeft)
            {
                Console.ForegroundColor = ConsoleColor.White;

                int collusion = 0;
                if (cursorVisible)
                    collusion = collusionCount(board, cursor, cx, cy, cz);

                Console.SetCursorPosition(left, up + 0);
                Console.Write("Piece:" + piecesNumber + " ");
                Console.SetCursorPosition(left, up + 1);
                Console.Write("x:" + cx + " ");
                Console.SetCursorPosition(left, up + 2);
                Console.Write("y:" + cy + " ");
                Console.SetCursorPosition(left, up + 3);
                Console.Write("z:" + cz + " ");
                Console.SetCursorPosition(left, up + 4);
                Console.Write("coll:" + collusion + " ");
                Console.SetCursorPosition(left, up + 5);
                Console.Write("cube:" + boardCount(board, piecesNumber) + "/" + cubeCount(cursor) + "  ");

                Console.SetCursorPosition(left, up + 6);
                Console.Write(cursorVisible ? "cursor:on  " : "cursor:off ");

                Console.SetCursorPosition(listLeft, up);
                Console.Write("Pieces:");
                for (int p = 1; p <= pieceCount; p++)
                {
                    Console.SetCursorPosition(listLeft, up + p);
                    string row = p + ":" + (boardCount(board, p) > 0 ? 1 : 0);
                    if (p == piecesNumber)
                        row += " <-" + (cursorVisible ? "" : "H");
                    Console.Write(row.PadRight(10));
                }
            }

            // the smallest or largest index of the piece's filled cubes (axis: 0 z, 1 row, 2 x)
            static int pieceLimit(char[,,] pieces, int axis, bool largest)
            {
                int result = -1;
                for (int a = 0; a < pieces.GetLength(0); a++)
                {
                    for (int b = 0; b < pieces.GetLength(1); b++)
                    {
                        for (int c = 0; c < pieces.GetLength(2); c++)
                        {
                            if (pieces[a, b, c] == 'x')
                            {
                                int value;
                                if (axis == 0) value = a;
                                else if (axis == 1) value = b;
                                else value = c;

                                if (result == -1)
                                    result = value;
                                else if (largest && value > result)
                                    result= value;
                                else if (!largest && value < result)
                                    result = value;
                            }
                        }
                    }
                }
                return result;
            }

            // normalization: pushes the piece to the front (z=0), bottom (row=n-1), left (x=0) corner (the origin)
            static char[,,] Normalize(char[,,] capacity)
            {
                int n = capacity.GetLength(0);
                int minZ = n, maxRow = -1, minX = n;

                // we find the front, bottom and left limits of the filled cubes
                for (int z = 0; z < n; z++)
                {
                    for (int row = 0; row < n; row++)
                    {
                        for (int x = 0; x < n; x++)
                        {
                            if (capacity[z, row, x] != '.')
                            {
                                if (z < minZ)
                                    minZ = z;
                                if (row > maxRow)    // the bottom row has the largest index (for y)
                                    maxRow = row;
                                if (x < minX)
                                    minX = x;
                            }
                        }
                    }
                }

                // if the volume is completely empty, we return it as it is
                if (maxRow == -1)
                    return capacity;

                char[,,] newVolume = new char[n, n, n];
                for (int z = 0; z < n; z++)
                    for (int row = 0; row < n; row++)
                        for (int x = 0; x < n; x++)
                            newVolume[z, row, x] = '.';

                int rowShift = (n - 1) - maxRow;

                // we copy the filled cubes into the new array, shifting them to the origin
                for (int z = 0; z < n; z++)
                {
                    for (int row = 0; row < n; row++)
                    {
                        for (int x = 0; x < n; x++)
                        {
                            if (capacity[z, row, x] != '.')
                                newVolume[z - minZ, row + rowShift, x - minX] = capacity[z, row, x];
                        }
                    }
                }
                return newVolume;
            }


            static char[,,] Rotate(char[,,] piece, int axis)   // axis: 0=X, 1=Y, 2=Z - tells which axis to rotate around. For example, Rotate(cursors[0],2) means rotate the 1st piece around the z axis and give me the new piece.
            {
                int n = piece.GetLength(0); // length of the first dimension of the array
                char[,,] new1= new char[n, n, n]; // to create a new array where the rotated piece will be written

                // the cells of the array are empty characters right now, so there is a loop below to fill them with '.'
                for (int z = 0; z < n; z++)
                    for (int row = 0; row < n; row++)
                        for (int x = 0; x < n; x++)
                            new1[z, row, x] = '.';

                // goes through the old array to write the filled cubes to their new places
                for (int z = 0; z < n; z++) // since n=3, these loops visit all 27 cells
                {
                    for (int row = 0; row < n; row++)
                    {
                        for (int x = 0; x < n; x++)
                        {
                            if (piece[z, row, x] == '.')// this is the cell being looked at. If the cell is empty, there is no cube to move.
                                continue;               // skips the remaining lines for this turn and moves to the next cell. Everything after this line works only for filled cubes.

                            int y = (n - 1) - row;   // we wrote the rotation formulas with y increasing upward, but in the game it increases downward, so this line converts between the two.
                            int nx = 0, ny = 0, nz = 0; // the new x, y, z values of the cube after rotation. We start them from zero, then the if blocks below fill them.

                            if (axis == 0)          // rotates 90 degrees around the x axis. The x value stays the same, the others change.
                            {                         // the same logic applies to the other axes
                                nx = x;
                                ny = (n - 1) - z;
                                nz = y;
                            }
                            else if (axis == 1)     // y axis
                            {
                                nx = z;
                                ny = y;
                                nz = (n - 1) - x;
                            }
                            else                     // z axis
                            {
                                nx = (n - 1) - y;
                                ny = x;
                                nz = z;
                            }

                            int nrow = (n - 1) - ny;   // the formulas worked with y but the array works with row, so we convert ny back to row.
                            new1[nz, nrow, nx] = piece[z, row, x];
                        }
                    }
                }

                return Normalize(new1); // the pieces are rotated 90 degrees but shifted to the right (they are at x=1 and 2, x=0 is empty). That is why this line exists.
            }                           // rotation can move the piece away from the origin. Normalize pushes the piece back to the corner.





            // =====================================================================
            //  GAME LOOP (reached from the menu with "1")
            // =====================================================================
            static void RunGame()
            {
                // read from the files (if a file is missing, StartGame shows a warning)
                char[,,] puzzle = LoadPuzzle("puzzle1.txt");
                char[][,,] cursors = LoadPieces("pieces1.txt");

                if (!SetupConsole())
                    return;
                Console.CursorVisible = false;
                Console.Clear();

                // standard cube template ('@' = the place of the text on top)
                string[] cupe =
                    {
                "##+-----+",
                "#/     /|",
                "+-----+ |",
                "| @ @ | +",
                "| @ @ |/",
                "+-----+"
                    };

                // we divide the screen into cells (fixed size)
                char[,] space = new char[HEIGHT - 1, WIDTH - 1];
                ConsoleColor[,] color = new ConsoleColor[HEIGHT - 1, WIDTH - 1];   // the color of each cell

                // the area where we will build the target puzzle
                // '.' is empty, '1'..'7' is the number of the piece that placed the cube
                char[,,] board = CreateBoard();

                int cx = 0, cy = 0, cz = 0;   // position of the cursor piece

                int cursorSelect = 1;   // goes +1 or -1 with the O and K keys
                char[,,] cursorPlacement = cursors[0];   // the selected piece (at first the 1st piece)

                bool pieceMod = false;   // Board color mode: false = Layer, true = Piece (key 5)
                bool cursorVisible = true;   // key 0: hides / shows the cursor
                char[,,] emptyCursor = new char[pieceSize, pieceSize, pieceSize];   // we give this to the Board when the cursor is hidden
                for (int a = 0; a < pieceSize; a++)
                    for (int b = 0; b < pieceSize; b++)
                        for (int c = 0; c < pieceSize; c++)
                            emptyCursor[a, b, c] = '.';

                // helper arrays for the text on the cube and the color number
                char[,,] puzzleLabel = new char[size, size, size];
                int[,,] puzzleColor = new int[size, size, size];
                layerPaint(puzzle, ' ', puzzleLabel, puzzleColor);   // the puzzle doesn't change, it is prepared once

                char[,,] panelLabel = new char[pieceSize, pieceSize, pieceSize];   // the fixed cursor on the right
                int[,,] panelColor = new int[pieceSize, pieceSize, pieceSize];

                char[,,] sceneLabel = new char[size, size, size];   // Board + moving cursor
                int[,,] sceneColor = new int[size, size, size];

                bool playing = true;
                while (playing)   // the main loop of the game
                {
                    // warn if the window got smaller (also works if zoomed during the game)
                    if (Console.WindowWidth < WIDTH || Console.WindowHeight < HEIGHT)
                    {
                        if (!SetupConsole())
                            break;
                        Console.CursorVisible = false;
                        Console.Clear();
                    }

                    // we need to clear the screen every turn
                    clearScreen(space, color);

                    // first the dots in the background
                    DrawFrame(space, color, board, 1, 1);
                    DrawFrame(space, color, puzzle, 28, 1);
                    DrawFrame(space, color, cursorPlacement, 9, 48);

                    // prepare the text and colors of the volumes to be drawn
                    layerPaint(cursorPlacement, (char)('0' + cursorSelect), panelLabel, panelColor);
                    sceneSetup(board, cursorVisible ? cursorPlacement : emptyCursor, cx, cy, cz, cursorSelect, pieceMod, sceneLabel, sceneColor);

                    // draw the puzzle and the cursor
                    DrawVolume(space, color, puzzleLabel, puzzleColor, cupe, 28, 1);   // puzzle, below the board
                    DrawVolume(space, color, panelLabel, panelColor, cupe, 9, 48);   // the fixed cursor on the right
                    DrawVolume(space, color, sceneLabel, sceneColor, cupe, 1, 1);   // board + moving cursor

                    // 2D layer views: Board (with the cursor), Cursor and Puzzle
                    Draw2D(space, color, sceneLabel, sceneColor, 1, 48);
                    Draw2D(space, color, panelLabel, panelColor, 9, 75);
                    Draw2D(space, color, puzzleLabel, puzzleColor, 28, 48);

                    // print the screen
                    printScreen(space, color);

                    // Piece information and Pieces list
                    writeInfo(board, cursorPlacement, cx, cy, cz, cursorSelect, cursorVisible, 15, 75, 100);

                    Console.SetCursorPosition(75, 22);
                    Console.Write("Color:" + (pieceMod ? "Piece" : "Layer") + " ");

                    ConsoleKeyInfo key1 = Console.ReadKey(true);   // wait for a key

                    // this part decides which piece is selected and how that piece is rotated when a key is pressed in the main loop.

                    if (key1.Key == ConsoleKey.O)   // changing the piece with the O and K keys
                        cursorSelect = cursorSelect % pieceCount + 1;  // cursorSelect is the number of the selected piece.
                    else if (key1.Key == ConsoleKey.K)
                        cursorSelect = (cursorSelect + pieceCount - 2) % pieceCount + 1;  // the reason why pieceCount is added here 
                    cursorPlacement = cursors[cursorSelect - 1];

                    if (key1.Key == ConsoleKey.Q)
                        cursors[cursorSelect - 1] = Rotate(cursors[cursorSelect - 1], 2);   // the left side of the equation is the selected piece's current state. The right side means rotate this piece 90 degrees around the z axis and give a new piece.
                    if (key1.Key == ConsoleKey.E)                                            // and we write the new piece in place of the old one.
                    {
                        for (int i = 0; i < 3; i++)
                            cursors[cursorSelect - 1] = Rotate(cursors[cursorSelect - 1], 2);  // no separate formula was written for E, D, S, the reverse rotation keys. Instead, we apply the same rotation 3 times. This is actually equal to 90 degrees in the opposite direction.
                    }
                    if (key1.Key == ConsoleKey.A)
                        cursors[cursorSelect - 1] = Rotate(cursors[cursorSelect - 1], 1);
                    if (key1.Key == ConsoleKey.D)
                    {
                        for (int i = 0; i < 3; i++)
                            cursors[cursorSelect - 1] = Rotate(cursors[cursorSelect - 1], 1);
                    }
                    if (key1.Key == ConsoleKey.W)
                        cursors[cursorSelect - 1] = Rotate(cursors[cursorSelect - 1], 0);
                    if (key1.Key == ConsoleKey.S)
                    {
                        for (int i = 0; i < 3; i++)
                            cursors[cursorSelect - 1] = Rotate(cursors[cursorSelect - 1], 0);
                    }

                    cursorPlacement = cursors[cursorSelect - 1];   // the rotations changed the cursors list but cursorYerlesen still points to the old piece. This line is here to update it.

                    if (key1.Key == ConsoleKey.D5 || key1.Key == ConsoleKey.NumPad5)   // key 5: color mode Layer / Piece
                        pieceMod = !pieceMod;

                    // Space: if there is no collision, place the piece
                    // (while the cursor is visible and this piece is not on the Board yet)
                    if (key1.Key == ConsoleKey.Spacebar && cursorVisible && boardCount(board, cursorSelect) == 0
                        && collusionCount(board, cursorPlacement, cx, cy, cz) == 0)
                        placement(board, cursorPlacement, cx, cy, cz, cursorSelect);

                    if (key1.Key == ConsoleKey.D0 || key1.Key == ConsoleKey.NumPad0)   // 0: hide / show the cursor
                        cursorVisible = !cursorVisible;

                    if (key1.Key == ConsoleKey.D8 || key1.Key == ConsoleKey.NumPad8)   // 8: normalize the board
                        board = Normalize(board);

                    if (key1.Key == ConsoleKey.D9 || key1.Key == ConsoleKey.NumPad9)   // 9: move the cursor to the starting point
                    {
                        cx = 0;
                        cy = 0;
                        cz = 0;
                    }

                    if (key1.Key == ConsoleKey.Delete)   // Delete: delete the selected piece
                        delete(board, cursorSelect);

                    if (key1.Key == ConsoleKey.RightArrow)   // move the cursor with the arrow keys
                        cx++;
                    if (key1.Key == ConsoleKey.LeftArrow)
                        cx--;
                    if (key1.Key == ConsoleKey.DownArrow)
                        cy--;
                    if (key1.Key == ConsoleKey.UpArrow)
                        cy++;
                    if (key1.Key == ConsoleKey.P)
                        cz++;
                    if (key1.Key == ConsoleKey.L)
                        cz--;

                    // so the piece doesn't go outside the Board
                    int rowOffset = size - pieceSize;
                    int cxMax = (size - 1) - pieceLimit(cursorPlacement, 2, true);
                    int czMax = (size - 1) - pieceLimit(cursorPlacement, 0, true);
                    int cyMin = Math.Max(0, pieceLimit(cursorPlacement, 1, true) - rowOffset);
                    int cyMax = rowOffset + pieceLimit(cursorPlacement, 1, false);

                    if (cx < 0) cx = 0;
                    if (cx > cxMax) cx = cxMax;
                    if (cy < cyMin) cy = cyMin;
                    if (cy > cyMax) cy = cyMax;
                    if (cz < 0) cz = 0;
                    if (cz > czMax) cz = czMax;

                    if (key1.Key == ConsoleKey.Escape)   // Esc: back to the menu
                        playing = false;
                }

                Console.CursorVisible = true;
                Console.ResetColor();
                Console.Clear();
            }
        
    }
}
    

