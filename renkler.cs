using System;

namespace Cubes
{
    internal class Program
    {
        // ---------------- RENK ----------------

        // dokumandaki 7 renkli tablo. Hangi sayi gelirse gelsin % 7 ile basa doner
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

        // ---------------- CIZIM ----------------

        // standart kubu ekrana (karakter + renk olarak) yazar
        // sablondaki '#' seffaf, '@' ise kubun on yuzundeki etiket (parca numarasi veya X)
        static void drawCupe(char[,] tablo, ConsoleColor[,] renk, string[] sablon, int satir0, int sutun0, char etiket, ConsoleColor boya)
        {
            for (int i = 0; i < sablon.Length; i++)
            {
                for (int j = 0; j < sablon[i].Length; j++)
                {
                    int r = i + satir0;
                    int c = j + sutun0;

                    // dizinin disina tasan yerleri atliyoruz (cokmesin diye)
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

        // etiket dizisinde '.' olmayan her hucre icin bir kup cizer
        // etiket: kubun yuzundeki karakter, renkNo: kubun rengi (0-6 arasi palet numarasi)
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

        // 'x' li bir hacmi (puzzle veya cursor) katman-bazli boyar: renk = katman numarasi (i)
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

        // Board + hareketli cursor'u TEK bir hacimde birlestirir (boylece arka/on sirasi dogru olur)
        // Board'daki kup  : parcaModu ise parca numarasina, degilse katmana gore boyanir
        // Cursor kupu     : katman-bazli (dunya katmani = cz + a), yuzunde parca numarasi
        // Cakisan kup     : kirmizi ve yuzunde X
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
                        int r = 2 + b - cy;
                        int x = cx + c;

                        // Board'in disinda kalan kup cizilemez
                        if (z < 0 || z >= board.GetLength(0) || r < 0 || r >= board.GetLength(1) || x < 0 || x >= board.GetLength(2))
                            continue;

                        if (board[z, r, x] != '.')
                        {
                            etiket[z, r, x] = 'X';
                            renkNo[z, r, x] = 3; // 3 = Red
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
            //tüm consol ekranını kare kare bölmüştük burda o kareleri boşluk yapıp siliyoruz (renkleri de beyaza ceviriyoruz)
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
            // her satiri, ayni renkteki parcalara bolup yaziyoruz (rengi sadece degisince ayarliyoruz)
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

            // bunlar cursor puzzle ve board alanını bölmek için çizgilerin yazımı
            Console.SetCursorPosition(0, 27);
            for (int i = 0; i < 79; i++)
                Console.Write("-");

            for (int i = 0; i < 27; i++)
            {
                Console.SetCursorPosition(46, i);
                Console.Write("|");
            }
        }

        // ---------------- OYUN MANTIGI ----------------

        // cursor parcasi simdiki konumda kac kupte cakisiyor? (Board'da dolu hucre veya Board disi = cakisma)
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
                            int r = 2 + b - cy;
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

        // parcayi Board'a yazar; Board'a parca numarasini ('1'..'7') yaziyoruz ki parca-bazli boyama yapabilelim
        static void Yerlestir(char[,,] hedef, char[,,] parca, int cx, int cy, int cz, int parcaNo)
        {
            for (int a = 0; a < parca.GetLength(0); a++)
                for (int b = 0; b < parca.GetLength(1); b++)
                    for (int c = 0; c < parca.GetLength(2); c++)
                        if (parca[a, b, c] == 'x')
                            hedef[cz + a, 2 + b - cy, cx + c] = (char)('0' + parcaNo);
        }

        // parcanin 'x' olan kuplerinin istenen eksendeki (0:a, 1:b, 2:c) en kucuk veya en buyuk indeksi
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

        static void Main(string[] args)
        {
            // konsolun olmasi gereken boyutu
            const int GENISLIK = 80;
            const int YUKSEKLIK = 50;

            // ekran bu boyutu desteklemiyorsa uyari verip kapaniyoruz
            if (Console.LargestWindowWidth < GENISLIK || Console.LargestWindowHeight < YUKSEKLIK)
            {
                Console.WriteLine("Ekran cok kucuk. Gereken: " + GENISLIK + "x" + YUKSEKLIK);
                Console.WriteLine("Yazi tipini kucultup (Ctrl + fare tekerlegi) tekrar calistirin.");
                Console.ReadKey();
                return;
            }

            // once buffer, sonra pencere boyutunu ayarliyoruz
            if (Console.BufferWidth < GENISLIK || Console.BufferHeight < YUKSEKLIK)
                Console.SetBufferSize(Math.Max(Console.BufferWidth, GENISLIK),
                                      Math.Max(Console.BufferHeight, YUKSEKLIK));
            Console.SetWindowSize(GENISLIK, YUKSEKLIK);
            Console.SetBufferSize(GENISLIK, YUKSEKLIK);
            Console.CursorVisible = false;

            //standart bir küp string olarak saklanıyor ('@' = on yuzdeki etiket yeri)
            string[] cupe =
                {
                "##+-----+",
                "#/     /|",
                "+-----+ |",
                "| @ @ | +",
                "| @ @ |/",
                "+-----+"
                    };

            //tüm ekranı dizi olarka karelere bölüyoruz (artik sabit boyut)
            char[,] space = new char[YUKSEKLIK - 1, GENISLIK - 1];
            ConsoleColor[,] renk = new ConsoleColor[YUKSEKLIK - 1, GENISLIK - 1]; // space'in her karesinin rengi

            //hedef puzzle'ı elde etmek için kullanacağımız alanın tanımlanması
            // '.' = bos, '1'..'7' = o kupu koyan parcanin numarasi
            char[,,] board = new char[5, 5, 5];
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    for (int k = 0; k < board.GetLength(2); k++)
                    {
                        board[i, j, k] = '.';
                    }
                }
            }


            //hedef puzzle için 3 boyutlu dizi
            char[,,] puzzle = {{{ '.', '.', '.', '.', '.' },
                                 { '.', '.', '.', '.', '.' },
                                 { '.', '.', '.', '.', '.' },
                                 { 'x', 'x', 'x', '.', '.' },
                                 { 'x', 'x', 'x', '.', '.' }},

                                {{ '.', '.', '.', '.', '.' },
                                 { '.', '.', '.', '.', '.' },
                                 { 'x', '.', '.', '.', '.' },
                                 { 'x', '.', '.', '.', '.' },
                                 { 'x', 'x', 'x', '.', '.' }},

                                {{ '.', '.', '.', '.', '.' },
                                 { '.', '.', '.', '.', '.' },
                                 { 'x', '.', '.', '.', '.' },
                                 { 'x', '.', '.', '.', '.' },
                                 { 'x', 'x', 'x', '.', '.' }},

                                {{ '.', '.', '.', '.', '.' },
                                 { '.', '.', '.', '.', '.' },
                                 { 'x', '.', '.', '.', '.' },
                                 { 'x', '.', '.', '.', '.' },
                                 { 'x', 'x', 'x', '.', '.' }},

                                {{ '.', '.', '.', '.', '.' },
                                 { '.', '.', '.', '.', '.' },
                                 { '.', '.', '.', '.', '.' },
                                 { 'x', 'x', 'x', '.', '.' },
                                 { 'x', 'x', 'x', '.', '.' }}};

            //cursor için 3 boyutlu diziler
            char[,,] cursor1 ={{{ '.', '.', '.'},
                                { 'x', '.', '.'},
                                { 'x', 'x', '.'}},

                               {{ '.', '.', '.'},
                                { '.', '.', '.'},
                                { '.', '.', '.'}},

                               {{ '.', '.', '.'},
                                { '.', '.', '.'},
                                { '.', '.', '.'}}};

            char[,,] cursor2 ={{{ '.', '.', '.'},
                                { 'x', '.', '.'},
                                { 'x', 'x', 'x'}},

                               {{ '.', '.', '.'},
                                { '.', '.', '.'},
                                { '.', '.', '.'}},

                               {{ '.', '.', '.'},
                                { '.', '.', '.'},
                                { '.', '.', '.'}}};

            char[,,] cursor3 ={{{ '.', '.', '.'},
                                { '.', 'x', '.'},
                                { 'x', 'x', 'x'}},

                               {{ '.', '.', '.'},
                                { '.', '.', '.'},
                                { '.', '.', '.'}},

                               {{ '.', '.', '.'},
                                { '.', '.', '.'},
                                { '.', '.', '.'}}};

            char[,,] cursor4 ={{{ '.', '.', '.'},
                                { '.', 'x', 'x'},
                                { 'x', 'x', '.'}},

                               {{ '.', '.', '.'},
                                { '.', '.', '.'},
                                { '.', '.', '.'}},

                               {{ '.', '.', '.'},
                                { '.', '.', '.'},
                                { '.', '.', '.'}}};

            char[,,] cursor5 ={{{ '.', '.', '.'},
                                { 'x', '.', '.'},
                                { 'x', '.', '.'}},

                               {{ '.', '.', '.'},
                                { '.', '.', '.'},
                                { 'x', 'x', '.'}},

                               {{ '.', '.', '.'},
                                { '.', '.', '.'},
                                { '.', '.', '.'}}};

            char[,,] cursor6 ={{{ '.', '.', '.'},
                                { '.', '.', '.'},
                                { 'x', 'x', '.'}},

                               {{ '.', '.', '.'},
                                { 'x', '.', '.'},
                                { 'x', '.', '.'}},

                               {{ '.', '.', '.'},
                                { '.', '.', '.'},
                                { '.', '.', '.'}}};

            char[,,] cursor7 ={{{ '.', '.', '.'},
                                { 'x', '.', '.'},
                                { 'x', 'x', '.'}},

                               {{ '.', '.', '.'},
                                { '.', '.', '.'},
                                { 'x', '.', '.'}},

                               {{ '.', '.', '.'},
                                { '.', '.', '.'},
                                { '.', '.', '.'}}};


            int cx = 0, cy = 0, cz = 0;// bu cursor parçamızın koordinatlarını tutuyor

            char[,,] cursorYerlesen = cursor1;// secili cursor parcasi, ilk basta cursor 1

            int cursorSelect = 1;// kullanıcı o ve k tuşlarına basarak cursor selecti +1 veya -1 yapabiliyor

            bool parcaModu = false;// Board renk modu: false = Layer, true = Piece (5 tusu ile degisir)

            // renk icin yardimci diziler: her kupun yuzundeki karakter ve renk numarasi
            char[,,] puzzleEtiket = new char[5, 5, 5];
            int[,,] puzzleRenk = new int[5, 5, 5];
            KatmanBoya(puzzle, ' ', puzzleEtiket, puzzleRenk); // puzzle degismiyor, bir kere hazirlaniyor

            char[,,] panelEtiket = new char[3, 3, 3];// sagdaki sabit cursor
            int[,,] panelRenk = new int[3, 3, 3];

            char[,,] sahneEtiket = new char[5, 5, 5];// Board + hareketli cursor
            int[,,] sahneRenk = new int[5, 5, 5];

            while (true)//oyunun ana dögüsü
            {
                //ekranı her ohyun dögüsünde silmemiz gerekiyor bunun için fonksiyon
                clearScreen(space, renk);

                // cizilecek hacimlerin etiket ve renklerini hazirla
                KatmanBoya(cursorYerlesen, (char)('0' + cursorSelect), panelEtiket, panelRenk);
                SahneHazirla(board, cursorYerlesen, cx, cy, cz, cursorSelect, parcaModu, sahneEtiket, sahneRenk);

                //fonksiyonları çağırarak puzzle ve cursoru yazdırmak
                DrawVolume(space, renk, puzzleEtiket, puzzleRenk, cupe, 23, 1);// puzzle board'un altinda
                DrawVolume(space, renk, panelEtiket, panelRenk, cupe, 1, 50);//bu cursorda sabit duran parça için
                DrawVolume(space, renk, sahneEtiket, sahneRenk, cupe, 1, 1);// board alanı + hareketli cursor

                //sildiğimizde yeni ekranı bastırmak içinde fonksiyon çağırıyoruz
                printScreen(space, renk);

                Console.ForegroundColor = ConsoleColor.White;
                Console.SetCursorPosition(50, 22);//parçanın koordinatlarını net görmek için yazdırıyoruz
                Console.Write("  x:" + cx + " y:" + cy + " z:" + cz + " ");

                Console.SetCursorPosition(50, 23);
                if (parcaModu)
                    Console.Write("Color:Piece ");
                else
                    Console.Write("Color:Layer ");

                Console.SetCursorPosition(50, 24);
                Console.Write("coll:" + CarpismaSay(board, cursorYerlesen, cx, cy, cz) + " ");

                ConsoleKeyInfo tus = Console.ReadKey(true);//tus işlemleri için kullanıcıdan tus bekliyoruz

                if (tus.Key == ConsoleKey.O && cursorSelect < 7)//o ve k tusları için yanı parcalar arası geçiş yapabilmek için
                    cursorSelect++;
                else if (tus.Key == ConsoleKey.K && cursorSelect > 1)
                    cursorSelect--;
                else if (tus.Key == ConsoleKey.O && cursorSelect == 7)//burası ise kullanıcı 7. parçaya gelince tekrar o ya basarsa 1 ye gitmesi için
                    cursorSelect = 1;
                else if (tus.Key == ConsoleKey.K && cursorSelect == 1)// 1 deykende k ye basarsa 7 ye geçiyor
                    cursorSelect = 7;

                if (tus.Key == ConsoleKey.D5 || tus.Key == ConsoleKey.NumPad5)// 5 tusu: renk modu Layer <-> Piece
                    parcaModu = !parcaModu;

                // space tusuna basinca parca sadece cakisma yoksa Board'a yerlesir
                if (tus.Key == ConsoleKey.Spacebar && CarpismaSay(board, cursorYerlesen, cx, cy, cz) == 0)
                    Yerlestir(board, cursorYerlesen, cx, cy, cz, cursorSelect);

                switch (cursorSelect)//parca gecişleri için 
                {
                    case 1:
                        cursorYerlesen = cursor1;
                        break;
                    case 2:
                        cursorYerlesen = cursor2;
                        break;
                    case 3:
                        cursorYerlesen = cursor3;
                        break;
                    case 4:
                        cursorYerlesen = cursor4;
                        break;
                    case 5:
                        cursorYerlesen = cursor5;
                        break;
                    case 6:
                        cursorYerlesen = cursor6;
                        break;
                    case 7:
                        cursorYerlesen = cursor7;
                        break;
                }



                if (tus.Key == ConsoleKey.RightArrow)//burası board üzerindeki parçayı ok tuslarıyla yönlendirmemiz için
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

                // sinirlar artik parcanin gercek buyuklugune gore: parca Board'dan tasmasin
                int cxMax = 4 - ParcaSinir(cursorYerlesen, 2, true);
                int czMax = 4 - ParcaSinir(cursorYerlesen, 0, true);
                int cyMin = Math.Max(0, ParcaSinir(cursorYerlesen, 1, true) - 2);
                int cyMax = 2 + ParcaSinir(cursorYerlesen, 1, false);

                if (cx < 0) cx = 0;
                if (cx > cxMax) cx = cxMax;
                if (cy < cyMin) cy = cyMin;
                if (cy > cyMax) cy = cyMax;
                if (cz < 0) cz = 0;
                if (cz > czMax) cz = czMax;

            }


        }
    }
}