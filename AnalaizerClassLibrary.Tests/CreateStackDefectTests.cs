using System;
using System.Collections;
using System.Text;
using AnalaizerClassLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AnalaizerClassLibrary.Tests
{
    /// <summary>
    /// ДЕМОНСТРАЦІЯ ВИЯВЛЕНИХ ДЕФЕКТІВ.
    ///
    /// УВАГА: усі тести цього класу НАВМИСНО ЗАВЕРШУЮТЬСЯ НЕВДАЛО.
    /// Це не помилка в тестах — це доказ того, що метод CreateStack()
    /// працює не так, як вимагає специфікація SpecCalc.PDF.
    ///
    /// Кожен тест перевіряє ПРАВИЛЬНУ (очікувану за специфікацією)
    /// поведінку. Оскільки метод її не забезпечує, тест червоний,
    /// а повідомлення про помилку описує суть дефекту.
    ///
    /// Для порівняння: клас CreateStackTests перевіряє ФАКТИЧНУ
    /// поведінку методу і повністю зелений. Разом ці два класи дають
    /// повну картину: що метод робить зараз і чим це відрізняється
    /// від того, що він мав би робити.
    ///
    /// Дефект Д7 (недосяжна гілка default у GetPriority) тестом
    /// продемонструвати неможливо — див. звіт, розділ 9.
    /// </summary>
    [TestClass]
    public class CreateStackDefectTests
    {
        private const char SEPARATOR = '|';

        [TestInitialize]
        public void SetUp()
        {
            AnalaizerClass.expression = string.Empty;
            AnalaizerClass.ShowMessage = false;
        }

        [TestCleanup]
        public void TearDown()
        {
            AnalaizerClass.expression = string.Empty;
        }

        private static string Join(ArrayList list)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < list.Count; i++)
            {
                if (i > 0) sb.Append(SEPARATOR);
                sb.Append(list[i]);
            }
            return sb.ToString();
        }

        /// <summary>
        /// ДЕФЕКТ Д1. Операції «*», «/» і «%» математично мають однаковий
        /// пріоритет і обчислюються зліва направо. У коді «%» має
        /// пріоритет 3, а «*» — 2, тому порядок обчислення спотворюється.
        /// </summary>
        [TestMethod]
        [TestCategory("DefectDemo")]
        public void CreateStack_ModAfterMult_ShouldUseEqualPriority_D1()
        {
            AnalaizerClass.expression = "6*4%5";

            string actual = Join(AnalaizerClass.CreateStack());

            Assert.AreEqual("6|4|*|5|%", actual,
                "ДЕФЕКТ Д1: операції '*' і '%' мають однаковий пріоритет і обчислюються " +
                "зліва направо, тобто (6*4)%5 = 4. Фактично GetPriority(\"%\") = 3 більше за " +
                "GetPriority(\"*\") = 2, тому вираз обчислюється як 6*(4%5) = 24.");
        }

        /// <summary>
        /// ДЕФЕКТ Д2. Якщо дужку не закрито, вона залишається у стеку
        /// й безумовно дописується у результат. Символ «(» не є ні
        /// числом, ні оператором і не має права бути у зворотному
        /// польському записі.
        /// </summary>
        [TestMethod]
        [TestCategory("DefectDemo")]
        public void CreateStack_UnclosedBracket_ShouldNotLeaveBracketInResult_D2()
        {
            AnalaizerClass.expression = "(2+3";

            ArrayList result = AnalaizerClass.CreateStack();

            CollectionAssert.DoesNotContain(result, "(",
                "ДЕФЕКТ Д2: незакрита дужка залишилась у стеку й потрапила у результуючий " +
                "масив ЗПЗ: [" + Join(result) + "]. Зворотний польський запис не може містити дужок.");
        }

        /// <summary>
        /// ДЕФЕКТ Д3. Символи, яких немає в алфавіті виразу (зокрема
        /// пробіли), стають окремими токенами результату. За п. 4.3.5
        /// специфікації між числами й операторами допускається будь-яка
        /// кількість пропусків.
        /// </summary>
        [TestMethod]
        [TestCategory("DefectDemo")]
        public void CreateStack_ExpressionWithSpaces_ShouldIgnoreSpaces_D3()
        {
            AnalaizerClass.expression = "2 + 3";

            string actual = Join(AnalaizerClass.CreateStack());

            Assert.AreEqual("2|3|+", actual,
                "ДЕФЕКТ Д3: пробіли стали окремими токенами зворотного польського запису. " +
                "За п. 4.3.5 специфікації між операторами й числами допускається будь-яка " +
                "кількість пропусків.");
        }

        /// <summary>
        /// ДЕФЕКТ Д4. Закрита дужка на початку виразу заноситься у стек
        /// як звичайний оператор і потрапляє у результат замість того,
        /// щоб бути визнаною помилкою структури дужок.
        /// </summary>
        [TestMethod]
        [TestCategory("DefectDemo")]
        public void CreateStack_LeadingClosingBracket_ShouldNotAppearInResult_D4()
        {
            AnalaizerClass.expression = ")2";

            ArrayList result = AnalaizerClass.CreateStack();

            CollectionAssert.DoesNotContain(result, ")",
                "ДЕФЕКТ Д4: закрита дужка без парної відкритої була занесена у стек як " +
                "звичайний оператор і потрапила у результат: [" + Join(result) + "].");
        }

        /// <summary>
        /// ДЕФЕКТ Д5. Зайва закрита дужка спричиняє необроблене
        /// InvalidOperationException з методу Stack.Pop(). За п. 2.2.3
        /// специфікації програма має повідомляти Error 01, а не
        /// завершуватись аварійно.
        /// </summary>
        [TestMethod]
        [TestCategory("DefectDemo")]
        public void CreateStack_ExtraClosingBracket_ShouldNotThrowSystemException_D5()
        {
            AnalaizerClass.expression = "2+3)";

            try
            {
                AnalaizerClass.CreateStack();
            }
            catch (InvalidOperationException)
            {
                Assert.Fail(
                    "ДЕФЕКТ Д5: метод завершився необробленим InvalidOperationException " +
                    "(Stack.Pop() на порожньому стеку). За п. 2.2.3 специфікації неправильна " +
                    "структура дужок має давати повідомлення Error 01, а не аварійне завершення.");
            }
        }

        /// <summary>
        /// ДЕФЕКТ Д6. Неініціалізоване поле expression призводить до
        /// NullReferenceException. Публічний метод має бути захищений
        /// від некоректного вхідного стану.
        /// </summary>
        [TestMethod]
        [TestCategory("DefectDemo")]
        public void CreateStack_NullExpression_ShouldNotThrowNullReference_D6()
        {
            AnalaizerClass.expression = null;

            try
            {
                AnalaizerClass.CreateStack();
            }
            catch (NullReferenceException)
            {
                Assert.Fail(
                    "ДЕФЕКТ Д6: значення expression = null спричинило NullReferenceException " +
                    "у методі Separate(). Публічний метод має бути захищений від некоректного " +
                    "вхідного стану або кидати змістовне виключення.");
            }
        }

        /// <summary>
        /// ДЕФЕКТ Д8. Розділ 3 специфікації прямо покладає на CreateStack()
        /// пошук «решти всіх помилок»: «На цьому ж етапі відшукується решта
        /// всіх помилок. По суті — це компіляція».
        ///
        /// Єдина помилка, яку можна виявити саме на цьому етапі, — Error 08
        /// (п. 2.2.3): сумарна кількість чисел і операторів перевищує 30
        /// (обмеження з п. 4.3.1). Метод її не виявляє: він мовчки повертає
        /// масив будь-якого розміру, а перевірка реалізована пізніше,
        /// у методі RunEstimate().
        /// </summary>
        [TestMethod]
        [TestCategory("DefectDemo")]
        public void CreateStack_MoreThanMaxOperands_ShouldReportError08_D8()
        {
            // 21 операнд + 20 операторів = 41 токен, тобто понад дозволені 30
            StringBuilder sb = new StringBuilder("1");
            for (int i = 2; i <= 21; i++)
                sb.Append("+").Append(i);

            AnalaizerClass.expression = sb.ToString();

            ArrayList result = AnalaizerClass.CreateStack();

            Assert.IsTrue(result.Count <= 30, string.Format(
                "ДЕФЕКТ Д8: згідно з розділом 3 специфікації саме на етапі CreateStack() " +
                "«відшукується решта всіх помилок», а п. 4.3.1 обмежує вираз 30 операторами " +
                "й числами (помилка Error 08, п. 2.2.3). Фактично метод мовчки повернув {0} " +
                "елементів. Більше того, сигнатура методу взагалі не має каналу для " +
                "повідомлення про помилку: він повертає ArrayList і, на відміну від Format(), " +
                "не може повернути рядок з кодом помилки. Перевірку Error 08 реалізовано " +
                "пізніше, у методі RunEstimate().",
                result.Count));
        }
    }
}
