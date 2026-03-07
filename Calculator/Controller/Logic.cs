using System;
using System.Data;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Calculator
{
    public class Logic
    {
        public string CurrentExpression { get; private set; } = "";


        public string ProcessInput(string input)
        {
            if (input == "=")
            {
                CalculateResult();
            }
            else if (input == "⌫" || input == "Backspace") 
            {
                if (CurrentExpression.Length > 0)
                    CurrentExpression = CurrentExpression.Substring(0, CurrentExpression.Length - 1);
            }
            else if (input == "C") 
            {
                CurrentExpression = "";
            }
            else if (input == "sin" || input == "cos" || input == "tan" || input == "log" || input == "√")
            {
                CurrentExpression += input + "(";
            }
            else if (input == "x²")
            {
                CurrentExpression += "^2";
            }
            else if (input == "x³")
            {
                CurrentExpression += "^3";
            }
            else if (input == "x⁴")
            {
                CurrentExpression += "^4";
            }
            else if (input == "xʸ")
            {
                CurrentExpression += "^";
            }
            else
            {
                CurrentExpression += input;
            }

            return CurrentExpression;
        }

        public void SetExpression(string expression)
        {
            CurrentExpression = expression;
        }

        private void CalculateResult()
        {
            try
            {
                string formattedExpression = CurrentExpression
                    .Replace("×", "*")
                    .Replace("÷", "/");

                double result = Evaluate(formattedExpression);
                CurrentExpression = result.ToString(CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                CurrentExpression = "Error";
            }
        }

        public double Evaluate(string expression)
        {
            var tokens = Tokenize(expression);
            var rpn = ShuntingYard(tokens);
            return CalculateRPN(rpn);
        }

        private List<string> Tokenize(string input)
        {
            var tokens = new List<string>();
            var regex = new Regex(@"(\d+(\.\d*)?)|([a-zA-Z√]+)|([+\-*/^()])");
            foreach (Match match in regex.Matches(input))
            {
                tokens.Add(match.Value);
            }
            return tokens;
        }

        private List<string> ShuntingYard(List<string> tokens)
        {
            var output = new List<string>();
            var stack = new Stack<string>();
            var precedence = new Dictionary<string, int>
            {
                { "^", 4 },
                { "*", 3 }, { "/", 3 },
                { "+", 2 }, { "-", 2 }
            };

            bool expectingOperand = true;

            foreach (var token in tokens)
            {
                if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
                {
                    output.Add(token);
                    expectingOperand = false;
                }
                else if (IsFunction(token))
                {
                    stack.Push(token);
                    expectingOperand = true;
                }
                else if (token == "(")
                {
                    stack.Push(token);
                    expectingOperand = true;
                }
                else if (token == ")")
                {
                    while (stack.Count > 0 && stack.Peek() != "(")
                    {
                        output.Add(stack.Pop());
                    }
                    if (stack.Count > 0) stack.Pop();
                    if (stack.Count > 0 && IsFunction(stack.Peek()))
                    {
                        output.Add(stack.Pop());
                    }
                    expectingOperand = false;
                }
                else if (precedence.ContainsKey(token))
                {
                    if (token == "-" && expectingOperand)
                    {
                        stack.Push("neg"); 
                    }
                    else
                    {
                        while (stack.Count > 0 &&
                               ((precedence.ContainsKey(stack.Peek()) && precedence[token] <= precedence[stack.Peek()]) ||
                                stack.Peek() == "neg"))
                        {
                            if (token == "^" && stack.Peek() == "^") break;
                            output.Add(stack.Pop());
                        }
                        stack.Push(token);
                    }
                    expectingOperand = true;
                }
            }

            while (stack.Count > 0)
            {
                string op = stack.Pop();
                if (op != "(") output.Add(op);
            }
            return output;
        }

        private bool IsFunction(string token)
        {
            return token == "sin" || token == "cos" || token == "tan" || token == "log" || token == "sqrt" || token == "√";
        }

        private double CalculateRPN(List<string> rpn)
        {
            var stack = new Stack<double>();

            foreach (var token in rpn)
            {
                if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double num))
                {
                    stack.Push(num);
                }
                else if (token == "neg")
                {
                    if (stack.Count < 1) throw new ArgumentException("Invalid expression");
                    stack.Push(-stack.Pop());
                }
                else if (IsFunction(token))
                {
                    if (stack.Count < 1) throw new ArgumentException("Invalid expression");
                    double val = stack.Pop();
                    switch (token)
                    {
                        case "sin": stack.Push(Math.Sin(val)); break;
                        case "cos": stack.Push(Math.Cos(val)); break;
                        case "tan": stack.Push(Math.Tan(val)); break;
                        case "log": stack.Push(Math.Log10(val)); break; // Log base 10
                        case "sqrt":
                        case "√": stack.Push(Math.Sqrt(val)); break;
                    }
                }
                else
                {
                    if (stack.Count < 2) throw new ArgumentException("Invalid expression");
                    double val2 = stack.Pop();
                    double val1 = stack.Pop();
                    switch (token)
                    {
                        case "+": stack.Push(val1 + val2); break;
                        case "-": stack.Push(val1 - val2); break;
                        case "*": stack.Push(val1 * val2); break;
                        case "/": stack.Push(val1 / val2); break;
                        case "^": stack.Push(Math.Pow(val1, val2)); break;
                    }
                }
            }

            return stack.Count > 0 ? stack.Pop() : 0;
        }
    }
}