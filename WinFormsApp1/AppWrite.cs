using BOOSE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE Write command to output expressions (including arithmetic and variable references) to the canvas.
    /// This command evaluates expressions with variables and writes the result as text at the current pen position.
    /// Example user input: "write 42" or "write length * width"
    /// </summary>
    public class AppWrite : ICommand
    {
        /// <summary>
        /// The canvas instance on which the text will be written.
        /// </summary>
        private readonly ICanvas _canvas;

        /// <summary>
        /// The stored program context used to evaluate variable expressions.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// The expression string to evaluate and write (may contain variables and arithmetic operations).
        /// </summary>
        private string _expression;

        /// <summary>
        /// Initializes a new instance of the AppWrite class with a canvas reference.
        /// </summary>
        /// <param name="canvas">The canvas on which to write the text. Must not be null.</param>
        /// <exception cref="ArgumentNullException">Thrown when canvas is null.</exception>
        public AppWrite(ICanvas canvas)
        {
            _canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>
        /// Validates that the Write command receives at least one parameter (the expression).
        /// The expression can be a literal number, a variable name, or an arithmetic expression.
        /// </summary>
        /// <param name="parameters">The parameters array to validate.</param>
        /// <exception cref="CommandException">Thrown when no expression is provided.</exception>
        public void CheckParameters(string[] parameters)
        {
            // Must have at least one parameter (the expression)
            if (parameters == null || parameters.Length < 1)
            {
                throw new CommandException("Write command requires at least one parameter: the expression to write.");
            }

            // Store the parameter string for later evaluation
            _expression = string.Join(" ", parameters);
        }

        /// <summary>
        /// Evaluates an expression that may contain variables and arithmetic operators.
        /// Also supports string concatenation with the + operator (e.g., "prefix" + variable).
        /// Supports operators: +, -, *, /, % with standard precedence.
        /// </summary>
        /// <param name="expression">The expression to evaluate (e.g., "length * width", "10 + x", '"prefix"+y').</param>
        /// <returns>The result of the expression as a string.</returns>
        /// <exception cref="CommandException">Thrown when the expression cannot be evaluated.</exception>
        private string EvaluateExpression(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                return "0";

            try
            {
                // Check if this is a string concatenation (contains quoted strings)
                if (expression.Contains("\""))
                {
                    return EvaluateStringExpression(expression);
                }

                // First, try to parse as a literal number
                if (double.TryParse(expression, out double literalValue))
                {
                    // Format the output nicely (remove trailing zeros for decimals)
                    if (literalValue == (long)literalValue)
                    {
                        return ((long)literalValue).ToString();
                    }
                    return literalValue.ToString();
                }

                // Use DataTable.Compute for expression evaluation
                // This supports +, -, *, /, % and parentheses
                var dataTable = new DataTable();
                
                // Replace variable names with their values
                string evaluableExpression = expression;
                
                // Find all potential variable names and replace them
                var words = Regex.Matches(expression, @"[a-zA-Z_]\w*");
                foreach (Match match in words)
                {
                    string varName = match.Value;
                    // Check if this is a variable in the program
                    if (_program != null && _program.VariableExists(varName))
                    {
                        string varValue = null;
                        double varDoubleValue = 0.0;
                        
                        // 1. First check if it's a real variable using AppReal's static dictionary
                        if (AppReal.TryGetRealVariable(varName, out double realValue))
                        {
                            evaluableExpression = evaluableExpression.Replace(varName, realValue.ToString());
                            continue;
                        }
                        
                        // 2. Try EvaluateExpression which may preserve full precision
                        try
                        {
                            varValue = _program.EvaluateExpression(varName);
                            if (!string.IsNullOrEmpty(varValue) && double.TryParse(varValue, out varDoubleValue))
                            {
                                evaluableExpression = evaluableExpression.Replace(varName, varDoubleValue.ToString());
                                continue;
                            }
                        }
                        catch { }
                        
                        // 3. Fall back to GetVarValue
                        varValue = _program.GetVarValue(varName);
                        if (!string.IsNullOrEmpty(varValue))
                        {
                            // Try to parse as double (handles both int and double)
                            if (double.TryParse(varValue, out varDoubleValue))
                            {
                                evaluableExpression = evaluableExpression.Replace(varName, varDoubleValue.ToString());
                            }
                        }
                    }
                }
                
                // Now evaluate the expression with variable values replaced
                var result = dataTable.Compute(evaluableExpression, null);
                
                if (result != null)
                {
                    // Try to format the result nicely (remove trailing zeros for decimals)
                    if (double.TryParse(result.ToString(), out double doubleResult))
                    {
                        // If it's a whole number, display without decimals
                        if (doubleResult == (long)doubleResult)
                        {
                            return ((long)doubleResult).ToString();
                        }
                        return doubleResult.ToString();
                    }
                    return result.ToString();
                }
            }
            catch (Exception ex)
            {
                throw new CommandException($"Cannot evaluate expression '{expression}': {ex.Message}");
            }

            throw new CommandException($"Cannot evaluate expression '{expression}'.");
        }

        /// <summary>
        /// Evaluates string concatenation expressions with the + operator.
        /// Supports mixing string literals (in quotes) with variable references.
        /// Example: "prefix" + variable + "suffix"
        /// </summary>
        /// <param name="expression">The expression containing string literals and/or variables.</param>
        /// <returns>The concatenated result.</returns>
        private string EvaluateStringExpression(string expression)
        {
            StringBuilder result = new StringBuilder();
            int i = 0;

            while (i < expression.Length)
            {
                // Skip whitespace and + operators
                while (i < expression.Length && (char.IsWhiteSpace(expression[i]) || expression[i] == '+'))
                {
                    i++;
                }

                if (i >= expression.Length)
                    break;

                // Check if we're at the start of a string literal
                if (expression[i] == '"')
                {
                    // Find the closing quote
                    i++; // Skip opening quote
                    int start = i;
                    while (i < expression.Length && expression[i] != '"')
                    {
                        i++;
                    }
                    // Append the string content
                    result.Append(expression.Substring(start, i - start));
                    i++; // Skip closing quote
                }
                else
                {
                    // This is a variable reference - read until whitespace or +
                    int start = i;
                    while (i < expression.Length && !char.IsWhiteSpace(expression[i]) && expression[i] != '+')
                    {
                        i++;
                    }
                    string varName = expression.Substring(start, i - start);
                    
                    // Get the variable value
                    if (_program != null && _program.VariableExists(varName))
                    {
                        // Try AppReal first for full precision
                        if (AppReal.TryGetRealVariable(varName, out double realValue))
                        {
                            result.Append(realValue);
                            continue;
                        }
                        
                        // Then try program's methods
                        string varValue = _program.GetVarValue(varName);
                        if (!string.IsNullOrEmpty(varValue))
                        {
                            result.Append(varValue);
                        }
                    }
                    else
                    {
                        throw new CommandException($"Variable '{varName}' is not defined.");
                    }
                }
            }

            return result.ToString();
        }

        /// <summary>
        /// Compiles the Write command. No compilation is needed for write commands.
        /// </summary>
        public void Compile()
        {
            // Nothing to compile for a simple write
        }

        /// <summary>
        /// Executes the Write command by evaluating the expression and writing the result to the canvas.
        /// Evaluates expressions at execution time to support variable changes.
        /// </summary>
        public void Execute()
        {
            // Evaluate the expression
            string result = EvaluateExpression(_expression);
            
            // Write the result to the canvas at the current pen position
            _canvas.WriteText(result);
        }

        /// <summary>
        /// Sets up the Write command with the program context and parameters.
        /// Handles both literal values and expressions with variables.
        /// </summary>
        /// <param name="program">The stored program context for evaluating variable expressions.</param>
        /// <param name="Params">The parameter string to parse and validate (should contain the expression to write).</param>
        /// <exception cref="CommandException">Thrown when invalid parameters are provided.</exception>
        public void Set(StoredProgram program, string Params)
        {
            _program = program;
            
            // Parse the parameter string into an array
            string[] parameters = string.IsNullOrWhiteSpace(Params)
                ? System.Array.Empty<string>()
                : Params.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            // Validate the parameters
            CheckParameters(parameters);
        }
    }
}
