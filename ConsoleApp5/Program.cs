
namespace towar
{
    class Towar
    {
        static void Main(string[] args)
        {
            // Запит та зчитування ціни одного товару
            Console.Write("Щоб знайти загальну вартість покупки спочатку введіть ціну одного товару : ");
            double x = double.Parse(Console.ReadLine());

            // Запит та зчитування кількості товару
            Console.Write("Потім введіть кількість товару : ");
            double y = double.Parse(Console.ReadLine());

            // Обчислення загальної вартості (ціна помножена на кількість)
            double c = x * y;

            // Виведення результату
            Console.Write($"Ціна одного товару {x} та кількість товару {y}. Отже загальна вартість покупки {c}");
        }
    }
}
