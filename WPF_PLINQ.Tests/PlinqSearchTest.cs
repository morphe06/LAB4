using WPF_PLINQ.Classes;

namespace WPF_PLINQ.Tests
{
    public class PlinqSearchTest
    {
        // Тест 3. PLINQ на том же маленьком массиве, что в тестах 1-4
        [Fact]
        public void Plinq_First_Last_Sum6_Return_Correct_Numbers()
        {
            //Arrange (Подготовка)
            int[] numbers = { 24, -3, 0, 15, 3, -7, 1666, 6666, 51, -1666, 606, 42, 9, 6066, 1005, -24, 660, 33, 7, 666 };
            int[] expectedResult = { -24, -3, 3, 15, 24, 33, 42, 51, 660, 1005 };

            //Act (Действия)
            PlinqSearch search = new PlinqSearch();
            int[] actualResult = search.FindFirstLastSum6(numbers);

            //Assert (Сравнение)
            Assert.Equal(expectedResult, actualResult);
        }

        

    }
}
