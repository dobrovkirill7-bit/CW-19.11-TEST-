namespace CW_19._11__TEST_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var logger = new CalculateLog("calc.log");

            try
            {
                Calculate menu = new Calculate(0, 0);
                menu.Print();
                Console.WriteLine("YOur choice?:");
                int ask2 = int.Parse(Console.ReadLine());

                Console.WriteLine("Input 1 num: ");
                int num1 = int.Parse(Console.ReadLine());

                Console.WriteLine("Input 2 num: ");
                int num2 = int.Parse(Console.ReadLine());

                Calculate calculate = new Calculate(num1, num2);

                switch (ask2)
                {
                    case 1: logger.Log($"Plus: {calculate.Plus}"); break; // я не понимаю почему не работает. По плану переданный в качестве параметра строка после log с результатом - должна записываться в файл, но не хочет
                    case 2: logger.Log($"Minus: {calculate.Minus}"); break;
                    case 3: logger.Log($"Multi: {calculate.Multi}"); break;
                    case 4: logger.Log($"Div: {calculate.Div}"); break;
                    case 5: logger.Log($"Procent: {calculate.Procent}"); break;
                    case 6: logger.Log($"Stepen: {calculate.Stepen}"); break;
                }
            }
            catch (Exception ex)
            {
                logger.LogError("Ошибка: ", ex);
            }
        }
    }
}
