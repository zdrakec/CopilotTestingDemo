using System;
using System.Collections.Generic;
using System.Text;

namespace CopilotTestingDemo
{
	public class Calculator
	{
		private readonly ILogger _logger;

		public Calculator(ILogger logger)
		{
			_logger = logger; 
		}
		public int Add(int a, int b)
		{
			int result = a + b;
			_logger.Log($"Adding {a} and {b} to get {result}");
			return result;
		}
		public int Subtract(int a, int b)
		{
			int result = a - b;
			_logger.Log($"Subtracting {b} from {a} to get {result}");
			return result;
		}
		public int Multiply(int a, int b)
		{
			int result = a * b;
			_logger.Log($"Multiplying {a} and {b} to get {result}");
			return result;
		}
		public double Divide(int a, double b)
		{
			double result = a / b;
			_logger.Log($"Dividing {a} by {b} to get {result}");
			return result;
		}
		public async Task<int> AddAsync(int a, int b)
		{
			int result = await Task.Run(() => a + b);
			_logger.Log($"Adding {a} and {b} asynchronously to get {result}");
			return result;
		}
	}
}
