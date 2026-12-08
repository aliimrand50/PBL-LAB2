using System;
using System.Data;
using System.IO;
using System.Text;

namespace Cubes
{
    class Program
    {
        // =====================================================================
        //  DEĞİŞKENLER
        // =====================================================================
        static int size = 5;   // board ve puzzle kenar uzunluğu (en fazla 5)
        static int pieceCount = 7;   // parça sayısı
        static int pieceSize = 3;   // parçaların kenar uzunluğu (3x3x3)

        // oyun ekranının boyutu
        const int GENISLIK = 125;
        const int YUKSEKLIK = 56;

        // =====================================================================
        //  MENÜ
        // =====================================================================
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;   // kutu karakterleri düzgün görünsün diye

            bool gameOn = true;
            while (gameOn)
            {
                string choice = ShowMainMenu();   // menüyü göster, seçimi al

                if (choice == "1")
                    StartGame();
                else if (choice == "2")
                    ShowHowToPlay();
                else if (choice == "3")
                {
                    ShowExitScreen();
                    gameOn = false;   // döngüyü bitirir, oyundan çıkılır
                }
                else
                    ShowInvalidInput();
            }
        }

        // menüyü çizer, seçimi döndürür (fonksiyon)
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

        // oyunu başlatır (prosedür)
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

        // nasıl oynanır ekranı (prosedür)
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

        // çıkış ekranı (prosedür)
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

        // hatalı giriş mesajı (prosedür)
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
        //  DOSYADAN OKUMA
        //  Diziler [z, satır, x] sırasında. Dolu küp 'x', boş küp '.'
        //  Dosyada her satır bir y seviyesi, boşlukla ayrılan her grup bir z katmanı,
        //  gruptaki her harf bir x. Yani dosya ile dizi aynı sırada.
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

        // 7 parçayı da okur, pieces[p] = p. parça (3x3x3)
        static char[][,,] LoadPieces(string fileName)
        {
            char[][,,] pieces = new char[pieceCount][,,];
            string[] lines = File.ReadAllLines(fileName);

            for (int p = 0; p < pieceCount; p++)
            {
                pieces[p] = new char[pieceSize, pieceSize, pieceSize];
                int start = p * 5 + 1;   // her parça 5 satır: numara, 3 şekil satırı, boş satır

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

        // boş board oluşturur (hepsi '.')
        // '.' boş, '1'..'7' o küpü koyan parçanın numarası
        static char[,,] CreateBoard()
        {
            char[,,] board = new char[size, size, size];
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    for (int k = 0; k < size; k++)
                        board[i, j, k] = '.';
            return board;
        }

        // ---------------- RENK ----------------

        // 7 renkli tablo. Sayı kaç olursa olsun % 7 ile başa döner
        static ConsoleColor PaletRengi(int n)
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

        // ---------------- ÇİZİM ----------------

        // tek bir küpü ekrana yazar (karakter ve renk)
        // şablonda '#' boş geçilir, '@' yerine küpün üstündeki yazı (parça numarası veya X) gelir
        static void drawCupe(char[,] tablo, ConsoleColor[,] renk, string[] sablon, int satir0, int sutun0, char etiket, ConsoleColor boya)
        {
            for (int i = 0; i < sablon.Length; i++)
            {
                for (int j = 0; j < sablon[i].Length; j++)
                {
                    int r = i + satir0;
                    int c = j + sutun0;

                    // dizinin dışına taşan yerleri atla (program çökmesin)
                    if (r < 0 || c < 0 || r >= tablo.GetLength(0) || c >= tablo.GetLength(1))
                        continue;

                    char ch = sablon[i][j];

                    if (ch == '#')
                        continue;

                    if (ch == '@')
                        ch = etiket;

                    tablo[r, c] = ch;
                    renk[r, c] = boya;
                }
            }
        }

        // etiket dizisinde '.' olmayan her yere bir küp çizer
        // etiket: küpün üstündeki yazı, renkNo: renk numarası (0-6)
        static void DrawVolume(char[,] ekran, ConsoleColor[,] renk, char[,,] etiket, int[,,] renkNo, string[] sablon, int ustKayma, int solKayma)
        {
            for (int i = etiket.GetLength(0) - 1; i >= 0; i--)
            {
                for (int j = etiket.GetLength(1) - 1; j >= 0; j--)
                {
                    for (int k = 0; k <= etiket.GetLength(2) - 1; k++)
                    {
                        int satir = j * 3 + (etiket.GetLength(0) - 1 - i) * 2 + ustKayma;
                        int sutun = k * 6 + i * 2 + solKayma;

                        if (etiket[i, j, k] != '.')
                        {
                            drawCupe(ekran, renk, sablon, satir, sutun, etiket[i, j, k], PaletRengi(renkNo[i, j, k]));
                        }
                    }
                }
            }
        }

        // hacmi katman katman 2D olarak çizer (her katman yan yana, her hücre 2 karakter) (prosedür)
        // Dolu hücre: etiket karakteri ve katman rengi, boş hücre: gri nokta
        // Puzzle'da etiket boşluktur, o yüzden dolu hücreye 'x' yazarız
        static void Draw2D(char[,] ekran, ConsoleColor[,] renk, char[,,] etiket, int[,,] renkNo, int ustKayma, int solKayma)
        {
            int n = etiket.GetLength(0);

            for (int i = 0; i < n; i++)
            {
                int sol = solKayma + i * (etiket.GetLength(2) * 2 + 2);

                // katman başlığı: z0, z1, ...
                string baslik = "z" + i;
                for (int h = 0; h < baslik.Length; h++)
                    PutChar(ekran, renk, ustKayma, sol + h, baslik[h], ConsoleColor.White);

                for (int j = 0; j < etiket.GetLength(1); j++)
                {
                    for (int k = 0; k < etiket.GetLength(2); k++)
                    {
                        char e = etiket[i, j, k];
                        char ch;
                        ConsoleColor boya;

                        if (e == '.')
                        {
                            ch = '.';
                            boya = ConsoleColor.DarkGray;
                        }
                        else
                        {
                            ch = (e == ' ') ? 'x' : e;
                            boya = PaletRengi(renkNo[i, j, k]);
                        }

                        PutChar(ekran, renk, ustKayma + 1 + j, sol + k * 2, ch, boya);
                    }
                }
            }
        }

        // ekran dizisine tek bir karakter yazar, dışarı taşarsa atlar (prosedür)
        static void PutChar(char[,] ekran, ConsoleColor[,] renk, int r, int c, char ch, ConsoleColor boya)
        {
            if (r >= 0 && c >= 0 && r < ekran.GetLength(0) && c < ekran.GetLength(1))
            {
                ekran[r, c] = ch;
                renk[r, c] = boya;
            }
        }

        // 3D alanın kenarlarına nokta koyar (arka plan)
        // Küplerden önce çağrılır, küpler üstüne gelince noktaları kapatır (prosedür)
        static void DrawFrame(char[,] ekran, ConsoleColor[,] renk, char[,,] veri, int ustKayma, int solKayma)
        {
            int nz = veri.GetLength(0), ny = veri.GetLength(1), nx = veri.GetLength(2);
            int[] xs = { 0, nx };
            int[] ys = { 0, ny };
            int[] zs = { 0, nz };

            foreach (int y in ys)   // x yönündeki 4 kenar
                foreach (int z in zs)
                    for (int x = 0; x <= nx; x++)
                        PutDot(ekran, renk, x, y, z, nx, ny, nz, ustKayma, solKayma);

            foreach (int x in xs)   // y yönündeki 4 kenar
                foreach (int z in zs)
                    for (int y = 0; y <= ny; y++)
                        PutDot(ekran, renk, x, y, z, nx, ny, nz, ustKayma, solKayma);

            foreach (int x in xs)   // z yönündeki 4 kenar
                foreach (int y in ys)
                    for (int z = 0; z <= nz; z++)
                        PutDot(ekran, renk, x, y, z, nx, ny, nz, ustKayma, solKayma);
        }

        // köşe noktasının ekrandaki yerine '.' koyar (prosedür)
        static void PutDot(char[,] ekran, ConsoleColor[,] renk, int x, int y, int z, int nx, int ny, int nz, int ustKayma, int solKayma)
        {
            int r = ustKayma + (ny - 1) * 3 + (nz - 1) * 2 + 5 - y * 3 - z * 2;
            int c = solKayma + x * 6 + z * 2;
            if (r >= 0 && c >= 0 && r < ekran.GetLength(0) && c < ekran.GetLength(1))
            {
                ekran[r, c] = '.';
                renk[r, c] = ConsoleColor.DarkGray;
            }
        }

        // puzzle veya cursor'u katman katman boyar: renk = katman numarası
        static void KatmanBoya(char[,,] veri, char etiketKarakter, char[,,] etiket, int[,,] renkNo)
        {
            for (int i = 0; i < veri.GetLength(0); i++)
            {
                for (int j = 0; j < veri.GetLength(1); j++)
                {
                    for (int k = 0; k < veri.GetLength(2); k++)
                    {
                        if (veri[i, j, k] == 'x')
                        {
                            etiket[i, j, k] = etiketKarakter;
                            renkNo[i, j, k] = i;
                        }
                        else
                        {
                            etiket[i, j, k] = '.';
                            renkNo[i, j, k] = 0;
                        }
                    }
                }
            }
        }

        // Board ile hareketli cursor'u tek hacimde birleştirir (çizim sırası doğru olsun diye)
        // Board'daki küp: parça modunda parça numarasına, değilse katmana göre boyanır
        // Cursor küpü: katmana göre boyanır, üstünde parça numarası yazar
        // Çarpışan küp: kırmızı olur, üstünde X yazar
        static void SahneHazirla(char[,,] board, char[,,] cursor, int cx, int cy, int cz, int parcaNo, bool parcaModu, char[,,] etiket, int[,,] renkNo)
        {
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    for (int k = 0; k < board.GetLength(2); k++)
                    {
                        if (board[i, j, k] != '.')
                        {
                            etiket[i, j, k] = board[i, j, k];
                            if (parcaModu)
                                renkNo[i, j, k] = board[i, j, k] - '0';
                            else
                                renkNo[i, j, k] = i;
                        }
                        else
                        {
                            etiket[i, j, k] = '.';
                            renkNo[i, j, k] = 0;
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

                        // Board'un dışındaki küp çizilmez
                        if (z < 0 || z >= board.GetLength(0) || r < 0 || r >= board.GetLength(1) || x < 0 || x >= board.GetLength(2))
                            continue;

                        if (board[z, r, x] != '.')
                        {
                            etiket[z, r, x] = 'X';
                            renkNo[z, r, x] = 3;   // 3 = kırmızı
                        }
                        else
                        {
                            etiket[z, r, x] = (char)('0' + parcaNo);
                            renkNo[z, r, x] = z;
                        }
                    }
                }
            }
        }

        static void clearScreen(char[,] tablo, ConsoleColor[,] renk)
        {
            // ekranı boşluk yapar, renkleri beyaza çevirir
            for (int i = 0; i < tablo.GetLength(0); i++)
            {
                for (int j = 0; j < tablo.GetLength(1); j++)
                {
                    tablo[i, j] = ' ';
                    renk[i, j] = ConsoleColor.White;
                }
            }
        }

        static void printScreen(char[,] tablo, ConsoleColor[,] renk)
        {
            // her satırı aynı renkli parçalara bölüp yazar
            for (int i = 0; i < tablo.GetLength(0); i++)
            {
                Console.SetCursorPosition(0, i);

                ConsoleColor sonRenk = renk[i, 0];
                Console.ForegroundColor = sonRenk;
                string parca = "";

                for (int j = 0; j < tablo.GetLength(1); j++)
                {
                    if (renk[i, j] != sonRenk)
                    {
                        Console.Write(parca);
                        parca = "";
                        sonRenk = renk[i, j];
                        Console.ForegroundColor = sonRenk;
                    }
                    parca += tablo[i, j];
                }
                Console.Write(parca);
            }

            Console.ForegroundColor = ConsoleColor.White;

            // alanları ayıran çizgiler
            Console.SetCursorPosition(0, 27);
            for (int i = 0; i < GENISLIK - 1; i++)
                Console.Write("-");

            for (int i = 0; i < 27; i++)
            {
                Console.SetCursorPosition(46, i);
                Console.Write("|");
            }
        }

        // pencereyi hazırlar, yeterince büyük değilse false döndürür (fonksiyon)
        static bool SetupConsole()
        {
            // Windows Terminal pencereyi büyütmeyi kabul etmiyor ama "büyüdü" diye bildiriyor.
            // O yüzden orada hiç denemiyoruz, gerçek boyutu okuyoruz (eski konsolda denenir)
            bool windowsTerminal = Environment.GetEnvironmentVariable("WT_SESSION") != null;
            if (!windowsTerminal)
            {
                try
                {
                    // pencereyi küçültmez, gerekirse büyütür (önce buffer, sonra pencere)
                    int w = Math.Max(Console.WindowWidth, GENISLIK);
                    int h = Math.Max(Console.WindowHeight, YUKSEKLIK);
                    if (Console.BufferWidth < w || Console.BufferHeight < h)
                        Console.SetBufferSize(Math.Max(Console.BufferWidth, w), Math.Max(Console.BufferHeight, h));
                    Console.SetWindowSize(w, h);
                }
                catch (Exception)
                {
                    // büyütülemezse aşağıdaki kontrol uyarı verir
                }
            }

            while (Console.WindowWidth < GENISLIK || Console.WindowHeight < YUKSEKLIK)
            {
                Console.Clear();
                Console.WriteLine("Ekran cok kucuk: " + Console.WindowWidth + "x" + Console.WindowHeight + "  (gereken: " + GENISLIK + "x" + YUKSEKLIK + ")");
                Console.WriteLine("Yazi tipini kucult (Ctrl + fare tekerlegi) ve Enter'a bas.");
                Console.WriteLine("Esc = menuye don.");
                if (Console.ReadKey(true).Key == ConsoleKey.Escape)
                    return false;
            }
            return true;
        }

        // ---------------- OYUN MANTIĞI ----------------

        // cursor parçası kaç küpte çarpışıyor? (dolu yer veya Board dışı çarpışmadır)
        static int CarpismaSay(char[,,] board, char[,,] cursor, int cx, int cy, int cz)
        {
            int sayac = 0;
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
                                sayac++;
                            else if (board[z, r, x] != '.')
                                sayac++;
                        }
                    }
                }
            }
            return sayac;
        }

        // parçayı Board'a yazar, parça numarasını ('1'..'7') yazarız
        static void Yerlestir(char[,,] hedef, char[,,] parca, int cx, int cy, int cz, int parcaNo)
        {
            for (int a = 0; a < parca.GetLength(0); a++)
                for (int b = 0; b < parca.GetLength(1); b++)
                    for (int c = 0; c < parca.GetLength(2); c++)
                        if (parca[a, b, c] == 'x')
                            hedef[cz + a, (size - pieceSize) + b - cy, cx + c] = (char)('0' + parcaNo);
        }

        // Delete tuşu: seçili parçayı Board'dan siler
        static void Sil(char[,,] board, int parcaNo)
        {
            char etiket = (char)('0' + parcaNo);
            for (int i = 0; i < board.GetLength(0); i++)
                for (int j = 0; j < board.GetLength(1); j++)
                    for (int k = 0; k < board.GetLength(2); k++)
                        if (board[i, j, k] == etiket)
                            board[i, j, k] = '.';
        }

        // verilen karakterden (parça numarası) Board'da kaç küp var? (fonksiyon)
        static int BoardaSay(char[,,] board, int parcaNo)
        {
            char etiket = (char)('0' + parcaNo);
            int sayac = 0;
            for (int i = 0; i < board.GetLength(0); i++)
                for (int j = 0; j < board.GetLength(1); j++)
                    for (int k = 0; k < board.GetLength(2); k++)
                        if (board[i, j, k] == etiket)
                            sayac++;
            return sayac;
        }

        // parçada toplam kaç küp var? (fonksiyon)
        static int KupSay(char[,,] parca)
        {
            int sayac = 0;
            foreach (char ch in parca)
                if (ch == 'x')
                    sayac++;
            return sayac;
        }

        // sağ alttaki bilgi alanı: Piece information ve Pieces listesi (prosedür)
        static void BilgiYaz(char[,,] board, char[,,] cursor, int cx, int cy, int cz, int parcaNo, bool cursorGorunur, int ust, int sol, int listeSol)
        {
            Console.ForegroundColor = ConsoleColor.White;

            int carpisma = 0;
            if (cursorGorunur)
                carpisma = CarpismaSay(board, cursor, cx, cy, cz);

            Console.SetCursorPosition(sol, ust + 0);
            Console.Write("Piece:" + parcaNo + " ");
            Console.SetCursorPosition(sol, ust + 1);
            Console.Write("x:" + cx + " ");
            Console.SetCursorPosition(sol, ust + 2);
            Console.Write("y:" + cy + " ");
            Console.SetCursorPosition(sol, ust + 3);
            Console.Write("z:" + cz + " ");
            Console.SetCursorPosition(sol, ust + 4);
            Console.Write("coll:" + carpisma + " ");
            Console.SetCursorPosition(sol, ust + 5);
            Console.Write("cube:" + BoardaSay(board, parcaNo) + "/" + KupSay(cursor) + "  ");

            Console.SetCursorPosition(sol, ust + 6);
            Console.Write(cursorGorunur ? "cursor:on  " : "cursor:off ");

            Console.SetCursorPosition(listeSol, ust);
            Console.Write("Pieces:");
            for (int p = 1; p <= pieceCount; p++)
            {
                Console.SetCursorPosition(listeSol, ust + p);
                string satir = p + ":" + (BoardaSay(board, p) > 0 ? 1 : 0);
                if (p == parcaNo)
                    satir += " <-" + (cursorGorunur ? "" : "H");
                Console.Write(satir.PadRight(10));
            }
        }

        // parçanın dolu küplerinin en küçük veya en büyük indeksi (eksen: 0 z, 1 satır, 2 x)
        static int ParcaSinir(char[,,] parca, int eksen, bool enBuyuk)
        {
            int sonuc = -1;
            for (int a = 0; a < parca.GetLength(0); a++)
            {
                for (int b = 0; b < parca.GetLength(1); b++)
                {
                    for (int c = 0; c < parca.GetLength(2); c++)
                    {
                        if (parca[a, b, c] == 'x')
                        {
                            int deger;
                            if (eksen == 0) deger = a;
                            else if (eksen == 1) deger = b;
                            else deger = c;

                            if (sonuc == -1)
                                sonuc = deger;
                            else if (enBuyuk && deger > sonuc)
                                sonuc = deger;
                            else if (!enBuyuk && deger < sonuc)
                                sonuc = deger;
                        }
                    }
                }
            }
            return sonuc;
        }
        
        // normalization: parçayı en ön (z=0), en alt (row=n-1), en sol (x=0) köşeye (orjine) yaslama işlemi
        static char[,,] Normalize(char[,,] capacity)
        {
            int n = capacity.GetLength(0);
            int minZ = n, maxRow = -1, minX = n;

            // dolu küplerin en ön, en alt ve en sol sınırlarını buluruz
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
                            if (row > maxRow)    // en alt satır en büyük indekstir (y için)
                                maxRow = row;
                            if (x < minX)
                                minX = x;
                        }
                    }
                }
            }

            // hacim tamamen boşsa olduğu gibi döndürürüz
            if (maxRow == -1)
                return capacity;

            char[,,] newVolume = new char[n, n, n];
            for (int z = 0; z < n; z++)
                for (int row = 0; row < n; row++)
                    for (int x = 0; x < n; x++)
                        newVolume[z, row, x] = '.';

            int rowShift = (n - 1) - maxRow;

            // dolu küpleri orijine kaydırarak yeni diziye kopyalarız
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

       
        static char[,,] Rotate(char[,,] parca, int eksen)   // eksen: 0=X, 1=Y, 2=Z - hangi eksen etrafında döndürüleceğini söyler.mesela Rotate(cursors[0],2) demek 1. parçayı z ekseni etrafında döndür ve yeni parçayı ver demek.
        {
            int n = parca.GetLength(0); // dizinin ilk boyutunun uzunluğu
            char[,,] yeni = new char[n, n, n]; // döndürülmüş parçanın yazılacağı yeni bir dizi oluşturmak için

            // dizinin hücreleri şuan boş karakterdir o yüzden '.' ile doldurmak için bir döngü var altta
            for (int z = 0; z < n; z++)
                for (int row = 0; row < n; row++)
                    for (int x = 0; x < n; x++)
                        yeni[z, row, x] = '.';

            // eski diziyi gezer, dolu küpleri yeni yerine yazmak için
            for (int z = 0; z < n; z++) //bu döngüler n=3 olduğu için 27 hücrenin hepsini gezer
            {
                for (int row = 0; row < n; row++)
                {
                    for (int x = 0; x < n; x++)
                    {
                        if (parca[z, row, x] == '.')// o anda bakılan hücredir . hücre boşsa taşınacak bir küp yok demektir.
                            continue;               // o tur için kalan satırları atlayıp döngünün bir sonraki hücresine geçer. Bu satırdan sonraki her şey dolu küpler için çalışır.

                        int y = (n - 1) - row;   //   döndürme formüllerini yukarı doğru artan y şeklinde yazdık ama oyunda yukarıdan aşağıya doğru arttığı için y değerleri bu satır ikisi arasında çeviri yapar.
                        int nx = 0, ny = 0, nz = 0; //küpün döndükten sonraki yeni x,y,z değerleridir önce sıfırdan başlattık sonra altındaki if bloklarıyla dolacak.

                        if (eksen == 0)          // x ekseni etrafında 90 derece döndürme yapar . x ekseni değeri sabit kalır diğerleri değişir.
                        {                         // aynı mantık diğer eksenler için de geçerli
                            nx = x;
                            ny = (n - 1) - z;
                            nz = y;
                        }
                        else if (eksen == 1)     // y ekseni 
                        {
                            nx = z;
                            ny = y;
                            nz = (n - 1) - x;
                        }
                        else                     // z ekseni
                        {
                            nx = (n - 1) - y;
                            ny = x;
                            nz = z;
                        }

                        int nrow = (n - 1) - ny;   // formüller y ile çalıştı ama dizi row ile çalışıyor o yüzden ny'yi tekrar row'a çeviriyoruz.
                        yeni[nz, nrow, nx] = parca[z, row, x];
                    }
                }
            }

            return Normalize(yeni); // parçalar 90 derce dönmüş durumda ama sağa kaymış durumdalar ( x=1 ve 2'de duruyor,x=0 boş). Bu yüzden bu satır var .
        }                           // döndürme parçayı orijinden uzaklaştırabilir . Normalize parçayı tekrar en köşeye yaslar.





        // =====================================================================
        //  OYUN DÖNGÜSÜ (menüden "1" ile gelinir)
        // =====================================================================
        static void RunGame()
        {
            // dosyalardan oku (dosya yoksa StartGame uyarı verir)
            char[,,] puzzle = LoadPuzzle("puzzle1.txt");
            char[][,,] cursors = LoadPieces("pieces1.txt");

            if (!SetupConsole())
                return;
            Console.CursorVisible = false;
            Console.Clear();

            // standart küp şablonu ('@' = üstündeki yazının yeri)
            string[] cupe =
                {
                "##+-----+",
                "#/     /|",
                "+-----+ |",
                "| @ @ | +",
                "| @ @ |/",
                "+-----+"
                    };

            // ekranı karelere böleriz (sabit boyut)
            char[,] space = new char[YUKSEKLIK - 1, GENISLIK - 1];
            ConsoleColor[,] renk = new ConsoleColor[YUKSEKLIK - 1, GENISLIK - 1];   // her karenin rengi

            // hedef puzzle'ı oluşturacağımız alan
            // '.' boş, '1'..'7' o küpü koyan parçanın numarası
            char[,,] board = CreateBoard();

            int cx = 0, cy = 0, cz = 0;   // cursor parçasının konumu

            int cursorSelect = 1;   // O ve K tuşlarıyla +1 veya -1 olur
            char[,,] cursorYerlesen = cursors[0];   // seçili parça (ilk başta 1. parça)

            bool parcaModu = false;   // Board renk modu: false = Layer, true = Piece (5 tuşu)
            bool cursorGorunur = true;   // 0 tuşu: cursor'u gizler / gösterir
            char[,,] bosCursor = new char[pieceSize, pieceSize, pieceSize];   // gizliyken Board'a bunu veririz
            for (int a = 0; a < pieceSize; a++)
                for (int b = 0; b < pieceSize; b++)
                    for (int c = 0; c < pieceSize; c++)
                        bosCursor[a, b, c] = '.';

            // küpün üstündeki yazı ve renk numarası için yardımcı diziler
            char[,,] puzzleEtiket = new char[size, size, size];
            int[,,] puzzleRenk = new int[size, size, size];
            KatmanBoya(puzzle, ' ', puzzleEtiket, puzzleRenk);   // puzzle değişmez, bir kere hazırlanır

            char[,,] panelEtiket = new char[pieceSize, pieceSize, pieceSize];   // sağdaki sabit cursor
            int[,,] panelRenk = new int[pieceSize, pieceSize, pieceSize];

            char[,,] sahneEtiket = new char[size, size, size];   // Board + hareketli cursor
            int[,,] sahneRenk = new int[size, size, size];

            bool playing = true;
            while (playing)   // oyunun ana döngüsü
            {
                // pencere küçüldüyse uyar (oyun sırasında zoom yapılırsa da çalışır)
                if (Console.WindowWidth < GENISLIK || Console.WindowHeight < YUKSEKLIK)
                {
                    if (!SetupConsole())
                        break;
                    Console.CursorVisible = false;
                    Console.Clear();
                }

                // her turda ekranı silmemiz gerekiyor
                clearScreen(space, renk);

                // önce arka plandaki noktalar
                DrawFrame(space, renk, board, 1, 1);
                DrawFrame(space, renk, puzzle, 28, 1);
                DrawFrame(space, renk, cursorYerlesen, 9, 48);

                // çizilecek hacimlerin yazı ve renklerini hazırla
                KatmanBoya(cursorYerlesen, (char)('0' + cursorSelect), panelEtiket, panelRenk);
                SahneHazirla(board, cursorGorunur ? cursorYerlesen : bosCursor, cx, cy, cz, cursorSelect, parcaModu, sahneEtiket, sahneRenk);

                // puzzle ve cursor'u çiz
                DrawVolume(space, renk, puzzleEtiket, puzzleRenk, cupe, 28, 1);   // puzzle, board'un altında
                DrawVolume(space, renk, panelEtiket, panelRenk, cupe, 9, 48);   // sağdaki sabit cursor
                DrawVolume(space, renk, sahneEtiket, sahneRenk, cupe, 1, 1);   // board + hareketli cursor

                // 2D katman görünümleri: Board (cursor ile birlikte), Cursor ve Puzzle
                Draw2D(space, renk, sahneEtiket, sahneRenk, 1, 48);
                Draw2D(space, renk, panelEtiket, panelRenk, 9, 75);
                Draw2D(space, renk, puzzleEtiket, puzzleRenk, 28, 48);

                // ekranı bastır
                printScreen(space, renk);

                // Piece information ve Pieces listesi
                BilgiYaz(board, cursorYerlesen, cx, cy, cz, cursorSelect, cursorGorunur, 15, 75, 100);

                Console.SetCursorPosition(75, 22);
                Console.Write("Color:" + (parcaModu ? "Piece" : "Layer") + " ");

                ConsoleKeyInfo tus = Console.ReadKey(true);   // tuş bekle

                // burası ana döngüde bir tuşa basıldığında hangi parçanın seçileceğini ve o parçanın nasıl döndürüleceğini belirliyor.
                
                if (tus.Key == ConsoleKey.O)   // O ve K tuşları ile parça değiştirme
                    cursorSelect = cursorSelect % pieceCount + 1;  //cursorselect seçili parçanın numarasıdır.
                else if (tus.Key == ConsoleKey.K)
                    cursorSelect = (cursorSelect + pieceCount - 2) % pieceCount + 1;  // burada picecount eklenme nedeni 
                cursorYerlesen = cursors[cursorSelect - 1];

                if (tus.Key == ConsoleKey.Q)                                           
                    cursors[cursorSelect - 1] = Rotate(cursors[cursorSelect - 1], 2);   //eşitliğin sol tarafı seçili parçanın şuanki halidir. eşitliğin sağ tarafı ise bu parçayı z ekseninde 90 derece döndür yeni bir parça ver demek.
                if (tus.Key == ConsoleKey.E)                                            // ve yeni parçayı eskisinin yerine yazıyoruz.
                {
                    for (int i = 0; i < 3; i++)
                        cursors[cursorSelect - 1] = Rotate(cursors[cursorSelect - 1], 2);  // E,D,S yani ters yönde döndürme tuşları için ayrı bir formül yazılmadı onun yerine aynı döndürmeyi 3 kez uyguluyoruz.bu da aslında ters yönde 90 dereceye eşittir.
                }
                if (tus.Key == ConsoleKey.A)
                    cursors[cursorSelect - 1] = Rotate(cursors[cursorSelect - 1], 1);
                if (tus.Key == ConsoleKey.D)
                {
                    for (int i = 0; i < 3; i++)
                        cursors[cursorSelect - 1] = Rotate(cursors[cursorSelect - 1], 1);
                }
                if (tus.Key == ConsoleKey.W)
                    cursors[cursorSelect - 1] = Rotate(cursors[cursorSelect - 1], 0);
                if (tus.Key == ConsoleKey.S)
                {
                    for (int i = 0; i < 3; i++)
                        cursors[cursorSelect - 1] = Rotate(cursors[cursorSelect - 1], 0);
                }

                cursorYerlesen = cursors[cursorSelect - 1];   // döndürmeler cursors listesini değiştirdi ama cursors yerleşen hala eski parçayı gösteriyor . bu satır onu güncellemek için var.

                if (tus.Key == ConsoleKey.D5 || tus.Key == ConsoleKey.NumPad5)   // 5 tuşu: renk modu Layer / Piece
                    parcaModu = !parcaModu;

                // Space: çarpışma yoksa parçayı yerleştir
                // (cursor görünürken ve bu parça Board'da yokken)
                if (tus.Key == ConsoleKey.Spacebar && cursorGorunur && BoardaSay(board, cursorSelect) == 0
                    && CarpismaSay(board, cursorYerlesen, cx, cy, cz) == 0)
                    Yerlestir(board, cursorYerlesen, cx, cy, cz, cursorSelect);

                if (tus.Key == ConsoleKey.D0 || tus.Key == ConsoleKey.NumPad0)   // 0: cursor'u gizle / göster
                    cursorGorunur = !cursorGorunur;

                if (tus.Key == ConsoleKey.D8 || tus.Key == ConsoleKey.NumPad8)   // 8: board'u normalize et
                    board = Normalize(board);

                if (tus.Key == ConsoleKey.D9 || tus.Key == ConsoleKey.NumPad9)   // 9: cursor başlangıç noktasına
                {
                    cx = 0;
                    cy = 0;
                    cz = 0;
                }

                if (tus.Key == ConsoleKey.Delete)   // Delete: seçili parçayı sil
                    Sil(board, cursorSelect);

                if (tus.Key == ConsoleKey.RightArrow)   // ok tuşlarıyla cursor'u hareket ettir
                    cx++;
                if (tus.Key == ConsoleKey.LeftArrow)
                    cx--;
                if (tus.Key == ConsoleKey.DownArrow)
                    cy--;
                if (tus.Key == ConsoleKey.UpArrow)
                    cy++;
                if (tus.Key == ConsoleKey.P)
                    cz++;
                if (tus.Key == ConsoleKey.L)
                    cz--;

                // parça Board'dan taşmasın
                int rowOffset = size - pieceSize;
                int cxMax = (size - 1) - ParcaSinir(cursorYerlesen, 2, true);
                int czMax = (size - 1) - ParcaSinir(cursorYerlesen, 0, true);
                int cyMin = Math.Max(0, ParcaSinir(cursorYerlesen, 1, true) - rowOffset);
                int cyMax = rowOffset + ParcaSinir(cursorYerlesen, 1, false);

                if (cx < 0) cx = 0;
                if (cx > cxMax) cx = cxMax;
                if (cy < cyMin) cy = cyMin;
                if (cy > cyMax) cy = cyMax;
                if (cz < 0) cz = 0;
                if (cz > czMax) cz = czMax;

                if (tus.Key == ConsoleKey.Escape)   // Esc: menüye dön
                    playing = false;
            }

            Console.CursorVisible = true;
            Console.ResetColor();
            Console.Clear();
        }
    }
}