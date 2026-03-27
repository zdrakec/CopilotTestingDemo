using Moq;

namespace CopilotTestingDemo.tests
{
	public class CalculatorTests
	{
		private readonly Mock<ILogger> _mockLogger;
		private readonly Calculator _calculator;

		public CalculatorTests()
		{
			_mockLogger = new Mock<ILogger>();
			_calculator = new Calculator(_mockLogger.Object);
		}

		[Fact]
		public void Add_TwoNumbers_ReturnsSum()
		{
			//Act
			var result = _calculator.Add(2, 3);
			//Assert
			Assert.Equal(5, result);
		}//end test Add_TwoNumbers_ReturnsSum
		[Fact]
		public void Subtract_TwoNumbers_ReturnsDifference()
		{
			//Act
			var result = _calculator.Subtract(5, 2);
			//Assert
			Assert.Equal(3, result);
		}//end test Subtract_TwoNumbers_ReturnsDifference
		[Fact]
		public void Multiply_TwoNumbers_ReturnsProduct()
		{
			//Act
			var result = _calculator.Multiply(4, 5);
			//Assert
			Assert.Equal(20, result);
		}//end test Multiply_TwoNumbers_ReturnsProduct
		[Theory]
		[InlineData(6,2,3)]
		[InlineData(5, 2, 2.5)]
		[InlineData(-6, 3, -2)]
		public void Divide_TwoNumbers_ReturnsQuotient(int a, int b, double expected)
		{
			//Act
			var result = _calculator.Divide(a, b);
			//Assert
			Assert.Equal(expected, result);
		}//end test Divide_TwoNumbers_ReturnsQuotient
		[Fact]
		public void Divide_DivisionByZero_ThrowsException()
		{
			//Act & Assert
			Assert.Throws<DivideByZeroException>(() => _calculator.Divide(5, 0));
		}//end test Divide_DivisionByZero_ThrowsException
		[Theory]
		[InlineData(0,0,0)]
		[InlineData(-1,1,0)]
		[InlineData(int.MaxValue, 1, int.MinValue)] //overflow case
		public void Add_EdgeCases_ReturnsExpectedResult(int a, int b, int expected)
		{
			//Act
			var result = _calculator.Add(a, b);
			//Assert
			Assert.Equal(expected, result);
		}//end test Add_EdgeCases_ReturnsExpectedResult
		[Theory]
		[InlineData(0, 0, 0)]
		[InlineData(-1, 1, 0)]
		[InlineData(int.MinValue, 1, int.MaxValue)] //underflow case
		public void Subtract_EdgeCases_ReturnsExpectedResult(int a, int b, int expected)
		{
			//Act
			var result = _calculator.Subtract(a, b);
			//Assert
			Assert.Equal(expected, result);
		}//end test Subtract_EdgeCases_ReturnsExpectedResult
		[Theory]
		[InlineData(0, 5, 0)]
		[InlineData(-2, 3, -6)]
		[InlineData(int.MaxValue, 2, -2)] //overflow case
		public void Multiply_EdgeCases_ReturnsExpectedResult(int a, int b, int expected)
		{
			//Act
			var result = _calculator.Multiply(a, b);
			//Assert
			Assert.Equal(expected, result);
		}//end test Multiply_EdgeCases_ReturnsExpectedResult
		[Fact]
		public async Task AddAsync_TwoNumbers_ReturnsSumAsync()
		{
			//Act
			var result = await _calculator.AddAsync(10, 20);
			//Assert
			Assert.Equal(30, result);
		}//end test AddAsync_TwoNumbers_ReturnsSumAsync
	}//end class
}//end namespace
