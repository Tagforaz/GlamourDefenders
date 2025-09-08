namespace Lab_05._09._2025.Helpers
{
    internal class Helper
    {
        #region Task8
        public static void Loji(int number)
        {
            int sum = 0;
            int current = number;
            while (current > 0)
            {
                sum += current % 10;
                current /= 10;
            }

            if (sum == 10)
                Console.WriteLine("bingo");
            else
                Console.WriteLine(sum);
        }

        // Qiymət: 10/10
        // Qeyd:
        // 1) Məntiq tam olaraq tapşırığa uyğundur: cəmi 10 olarsa "bingo", əks halda cəmi çap edir.
        // 2) Input = 1234 üçün nəticə "bingo" çıxır → testdən keçir.
        // 3) Kiçik qeyd: Mənfi ədədlər üçün dəstək yoxdur
        #endregion

        #region Task9
        public static void FizzBuzz()
        {
            int n = 15;
            for (int i = 1; i <= n; i++)
            {
                if (i % 3 == 0 && i % 5 == 0)
                    Console.Write("FizzBuzz ");
                else if (i % 3 == 0)
                    Console.Write("Fizz ");
                else if (i % 5 == 0)
                    Console.Write("Buzz ");
                else
                    Console.Write(i + " ");
            }
        }

        // Qiymət: 10/10
        // Qeyd:
        // 1) Klassik FizzBuzz problemi düzgün həll olunub.
        // 2) Şərtlərin ardıcıllığı düzgündür: əvvəlcə həm 3-ə, həm 5-ə bölünən yoxlanılır.
        // 3) Çap formatı tapşırığa uyğundur: ardıcıllıq boşluq ilə ayrılır.
        // 4) Kiçik qeyd: `n` parametr kimi göndərilsə daha çevik olardı, amma tapşırığın məğzini pozmur.
        #endregion

        #region Task10
        // Tələbə10
        public static void NoComment(int number)
        {
            string[] test = { "Even", "Odd" };
            Console.WriteLine(test[number % 2]);
        }

        // Qiymət: 15/25
        // Qeyd:
        // 1) Mənfi ədədlərdə `number % 2` mənfi indeks verə bilər → runtime error yarana bilər.
        #endregion

        #region Task11
        public static void OddEven(int number)
        {
            if (number % 2 == 0)
                Console.WriteLine("Even");
            else
                Console.WriteLine("Odd");
        }

        // Qiymət: 5/5
        // Qeyd: tapşırığa  uyğundu əgər istənilsə 0 da nəzərə alına bilərdi
        #endregion
        #region Task12
        public static void WithWhile(int[] arr)
        {
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            Console.WriteLine(sum);
        }

        // Qiymət: 5/5
        // Qeyd: ədədləri params kimi qəbul etmək daha yaxşı olardı
        #endregion

        #region Task13
        public static void Withoutwhile(int[] arr, int index, int sum)
        {
            if (index == arr.Length)
            {
                Console.WriteLine(sum);
                return;
            }

            Withoutwhile(arr, index + 1, sum + arr[index]);
        }

        // Qiymət: 15/20
        // Qeyd: Kaş index və sum parametrlərinə default dəyər verədiniz çağırışda verməyə ehtiyac qalmazdı.
        // Belə də çox gözəl işləyir amma methodu işlədən adamı çaşdırar və onsuz ehtiyacı da yoxdu əvvəldən təyin eləməyə.
        // Əksinə səhv göndərsəydi runtime error verərdi.

        #endregion


        #region Task21
        // Faktorial (rekursiv)
        public static int Task15(int n)
        {
            if (n == 0) return 1;
            return n * Task15(n - 1);
        }

        // Qiymət: 10/20
        // Qeyd:
        // 1) Kod ideyanı düzgün göstərir: rekursiv olaraq faktorialı hesablamaq üçün doğru yanaşmadır.
        // 2) Müsbət ədədlər üçün nəticə düzgündür (məsələn, input = 5 → 120).
        // 3) Mənfi ədədlər üçün yoxlama yoxdur, yəni input < 0 verilərsə kod **error atacaq** → bu böyük bir səhv sayılır.
        #endregion



        #region Task20
        // Faktorial (dövr ilə)
        public static void Task16(int n)
        {
            int result = 1;
            for (int i = 1; i <= n; i++) result *= i;
            Console.WriteLine(result);
        }

        // Qiymət: 5/5
        // Qeyd:
        // 1) Input = 5 üçün nəticə 120 çıxır, gözlənilən cavabla uyğun.
        // 2) Mənfi ədədlər üçün yoxlama yoxdur!!
        #endregion



        #region Task19
        // Verilmiş mətndə mötərizələrin düzgünlüyünü yoxlayan metod

        public static void Task17(string input)
        {
            int balance = 0;
            foreach (char c in input)
            {
                if (c == '(') balance++;
                if (c == ')') balance--;
                if (balance < 0) break;
            }
            Console.WriteLine(balance == 0 ? "Duzgun" : "Sehv");
        }

        // Qiymət: 20/20
        // Qeyd:
        // 1) Kod düzgün işləyir: həm balansı, həm də ardıcıllığı yoxlayır.
        // 2) "asd)(" kimi inputlarda səhv çıxış verir, düzgün olaraq "Sehv".
        #endregion



        #region Task18
        public static void Task18(string input, int shift)
        {
            string result = "";
            foreach (char c in input)
            {
                char shifted = (char)(c - shift);
                result += shifted;
            }
            Console.WriteLine(result);
        }

        // Qiymət: 15/30
        // Qeyd:
        // 1) Kod ideyanı göstərir: hər hərfi shift qədər geri hərəkət etdirir.
        // 2) Amma ASCII limitləri nəzərə alınmayıb(Tapşırıqda da qeyd edilmişdi) → məsələn, 'a' üçün shift 2 olarsa, nəticə səhv olacaq.
        // 3) Kod düzgün inputlarda işləyir, amma kənar hallarda səhv verə bilər → buna görə tam bal deyil.
        #endregion



        #region Task17
        public static void Task19(string input, int shift)
        {
            string result = "";
            foreach (char c in input)
            {
                char shifted = (char)(c + shift);
                result += shifted;
            }
            Console.WriteLine(result);
        }

        // Qiymət: 15/30
        // Qeyd:
        // 1) Kod ideyanı göstərir: hər hərfi shift qədər irəliyə hərəkət etdirir.
        // 2) ASCII limitləri nəzərə alınmayıb → məsələn, 'z' üçün səhv nəticə verə bilər.
        // 3) Input = "abc", shift=2 üçün nəticə düzgün: "cde", amma ümumi halda təhlükəli → yarım bal.
        #endregion


        #region Task16
        public static void Task20(int n)
        {
            string result = "";
            while (n > 0)
            {
                result = (n % 2) + result;
                n /= 2;
            }
            Console.WriteLine(result);
        }

        // Qiymət: 15/15
        // Qeyd:
        // 1) Amma n=0 üçün nəticə çıxarmır.
        #endregion

        #region Task15
        public static void Task21(string a, string b)
        {
            string sortedA = new string(a.OrderBy(c => c).ToArray());
            string sortedB = new string(b.OrderBy(c => c).ToArray());

            if (sortedA == sortedB) Console.WriteLine("Anaqramdır");
            else Console.WriteLine("Anaqram deyil");


        }

        // Qiymət: 10/20
        // Qeyd:
        // 1) Kod ideyanı göstərir: hərfləri sıralayaraq müqayisə edir.
        // 2) Hazır method (OrderBy) istifadə olunub → mənfi cəhət.

        #endregion



        #region Task1
        public static void ConstantsFirst(string word)
        {
            string input = "Glamour"; // Səhv: parametri istifadə etmir
            string vowels = "glmr";   // Səhv: saitlər düzgün deyil

            string consonantsPart = "";
            string vowelsPart = "";

            foreach (char c in input)
            {
                if (vowels.Contains(c))
                    vowelsPart += c;
                else
                    consonantsPart += c;
            }

            string result = consonantsPart + vowelsPart;
            Console.WriteLine(result);
        }

        // Qiymət: 0/10
        // Qeyd:
        // 1) Parametr olaraq verilən `word` istifadə olunmayıb → böyük səhv.
        // 2) Saitlər düzgün müəyyən edilməyib ("glmr" səhvdir).
        // 3) Hazır `Contains` metodu istifadə olunub → mənfi cəhət.
        #endregion


        #region Task2
        public static int FindMaxDifference(int[] arr)
        {
            int[] numbers = { 2, 5, 1, 9 };  // Səhv: funksiyanın parametrindən istifadə olunmayıb

            int result = FindMaxDifference(numbers); // Səhv: rekursiv çağırış sonsuz dövr yarada bilər
            Console.WriteLine(result);

            int maxDiff = 0;
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int diff = Math.Abs(arr[i + 1] - arr[i]); // Hazır Math.Abs istifadə olunub
                if (diff > maxDiff)
                    maxDiff = diff;
            }

            return maxDiff;
        }

        // Qiymət: 0/10
        // Qeyd:
        // 1) Funksiya parametri olan `arr` düzgün istifadə olunmayıb, əvəzinə sabit array çağırılıb → böyük səhv.
        // 2) `FindMaxDifference(numbers)` çağırışı rekursiv səhvdir, bu sonsuz dövrə səbəb ola bilər.
        // 3) Math.Abs hazır metod istifadə olunub → mənfi cəhət.
        // 4) Dövr ilə ardıcıl fərqi tapmaq ideyası var, amma kodun strukturu və nəticəsi səhv.
        #endregion



        #region Task4
        public static void FindTripletsSum15(int[] arr)
        {
            int[] numbers = new[] { 3, 4, 8, 9, 1, 2, 5, 7 };  // Səhv: parametri istifadə etməyib, sabit array çağırılıb
            FindTripletsSum15(numbers); // Səhv: rekursiv səhv, sonsuz dövrə səbəb ola bilər

            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    for (int k = j + 1; k < arr.Length; k++)
                    {
                        if (arr[i] + arr[j] + arr[k] == 15)
                        {
                            Console.WriteLine($"[{arr[i]},{arr[j]}, {arr[k]}");
                        }
                    }
                }
            }
        }

        // Qiymət: 5/20
        // Qeyd:
        // 1) Funksiya parametri istifadə olunmayıb, sabit array çağırılıb → böyük səhv.
        // 2) Rekursiv çağırış sonsuz dövr yarada bilər → təhlükəli.
        // 3) Dövr ideyası düzgündür, amma nəticə səhv formatda çap olunur (mötrizə bağlanmayıb).
        // 4) Hazır metodlardan istifadə yoxdur → yaxşı cəhət, amma implementasiya natamam.
        #endregion

        #region Task14
        public static void SquareMethod(int num, int n)
        {
            //Verilmis ededin n ci dereceden kokunu tapan method

            for (int i = 1; i <= num / 2; i++)
            {
                int product = 1;
                bool isSquare = false;
                for (int j = 0; j < n; j++)
                {
                    product *= i;
                }
                if (product != num)
                {
                    isSquare = true;
                }
                if (!isSquare)
                {
                    Console.WriteLine($"Koku {i}dir");
                }
            }
        }

        // Qiymət: 5/15
        // Qeyd:
        // 1) Kod yalnız müsbət tam ədədlər üçün işləyir; 0, 1 və ya mənfi ədədlər üçün səhv nəticə verə bilər.
        // 2) 'isSquare' dəyişəni əslində lazımsızdır; birbaşa product == num yoxlanması kifayətdir.
        // 3) Idea düzgün: n-ci dərəcədən kökü tapmaq üçün hasil hesablanır və yoxlanılır, amma implementasiya qismən səhvlidir.
        #endregion




        #region Task3
        public static void Polindrom(string[] arr)
        {
            // 3) Palindrom olub-olmaması
            for (int i = 0; i < arr.Length; i++)
            {
                bool isNotPolindrom = false;
                for (int j = 0; j < arr[i].Length; j++)
                {
                    if (arr[i][j] != arr[i][arr[i].Length - j - 1])
                    {
                        isNotPolindrom = true;
                    }
                }
                if (!isNotPolindrom)
                {
                    Console.WriteLine(arr[i]);
                }
            }
        }

        // Qiymət: 5/10
        // Qeyd:
        // 1) Nəticə doğrudur, amma input olaraq cümlə yox, string array tələb olunduğu üçün bal azaldılıb.
        // 2) optimizasiya: `isNotPolindrom` tapılan kimi `break` etmək olar ki, lazımsız dövr olmasın.
        // Ayrıca bool dəyişən adı verərkən `isPalindrom` kimi müsbət bir ad seçmək daha yaxşı olardı. Həmişə elə işlədirik ki ağlımız da qarışmasın.
        #endregion

        #region Task6
        public static void GetSubtraction(int[] arr)
        {
            int sum1 = 0;
            int sum2 = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 == 0)
                {
                    sum1++;
                }
                if (arr[i] % 2 != 0)
                {
                    sum2++;
                }
            }
            Console.WriteLine(sum1 - sum2);
        }

        // Qiymət: 10/10
        // Qeyd:
        // 1) Kod ideyanı düzgün göstərir: cüt və tək ədədlərin sayını ayırır və fərqi hesablayır.
        // 2) Hazır metod (Count, LINQ) istifadə olunmayıb → manual dövr tətbiq edilib.
        // 3) Input [2,3,4,7,8] üçün nəticə 1-dir (3 cüt, 2 tək).
        // 4) Kiçik optimizasiya: ikinci if else ilə əvəz oluna bilər.
        #endregion

    }
}




