using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE While command to mark the beginning of a loop block.
    /// Used to execute a block of commands repeatedly while a condition is true.
    /// Syntax: while condition
    /// Example: while x > 5 ... endwhile
    /// </summary>
    public class AppWhile : ICommand
    {
        /// <summary>
        /// The stored program context.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// The condition expression to evaluate (e.g., "x > 5", "y <= 10", "z == 0").
        /// </summary>
        private string _condition;

        /// <summary>
        /// The index of this while statement in the program.
        /// </summary>
        private int _whileIndex = -1;

        /// <summary>
        /// The index of the matching endwhile statement.
        /// </summary>
        private int _endWhileIndex = -1;

        /// <summary>
        /// Initializes a new instance of the AppWhile class.
        /// </summary>
        public AppWhile()
        {
        }

        /// <summary>
        /// Validates that the While command receives a condition parameter.
        /// </summary>
        /// <param name="parameters">The parameters array containing the condition.</param>
        /// <exception cref="CommandException">Thrown when no condition is provided.</exception>
        public void CheckParameters(string[] parameters)
        {
            if (parameters == null || parameters.Length < 1)
            {
                throw new CommandException("While command requires a condition (e.g., 'x > 5').");
            }

            // Store the entire condition string
            _condition = string.Join(" ", parameters).Trim();
            
            if (string.IsNullOrWhiteSpace(_condition))
            {
                throw new CommandException("Condition cannot be empty.");
            }
        }

        /// <summary>
        /// Compiles the While command to find matching endwhile.
        /// </summary>
        public void Compile()
        {
            // Find the matching endwhile by looking through the program commands
            if (_program == null)
                throw new CommandException("while: not initialized.");
        }

        /// <summary>
        /// Executes the While command by evaluating the condition.
        /// If true, continues to the next command (loop body).
        /// If false, jumps to the command after endwhile.
        /// Note: The actual loop control (jumping back/forward) is handled by Form1.ExecuteProgramWithLoops()
        /// </summary>
        public void Execute()
        {
            if (_program == null)
                return;

            // Evaluate the condition
            bool conditionResult = EvaluateCondition(_condition);

            // Note: The caller (Form1.ExecuteProgramWithLoops) uses the condition result
            // to determine whether to continue with the loop body or skip to after endwhile
        }

        /// <summary>
        /// Sets the while index in the program.
        /// </summary>
        public void SetWhileIndex(int index)
        {
            _whileIndex = index;
        }

        /// <summary>
        /// Sets the endwhile index.
        /// </summary>
        public void SetEndWhileIndex(int index)
        {
            _endWhileIndex = index;
        }

        /// <summary>
        /// Gets the condition for this while loop.
        /// </summary>
        public string GetCondition()
        {
            return _condition;
        }

        /// <summary>
        /// Evaluates a boolean condition that may contain variables and comparison operators.
        /// Supports operators: <, >, <=, >=, ==, !=
        /// </summary>
        /// <param name="condition">The condition to evaluate (e.g., "x > 5").</param>
        /// <returns>True if the condition is true, false otherwise.</returns>
        /// <exception cref="CommandException">Thrown when the condition cannot be evaluated.</exception>
        private bool EvaluateCondition(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition))
                return false;

            try
            {
                // Find comparison operators in order of precedence (longest first to avoid partial matches)
                string[] operators = { "<=", ">=", "==", "!=", "<", ">" };
                
                foreach (string op in operators)
                {
                    int opIndex = condition.IndexOf(op);
                    if (opIndex >= 0)
                    {
                        // Split by the operator
                        string leftSide = condition.Substring(0, opIndex).Trim();
                        string rightSide = condition.Substring(opIndex + op.Length).Trim();

                        // Evaluate both sides as expressions
                        double leftValue = EvaluateExpression(leftSide);
                        double rightValue = EvaluateExpression(rightSide);

                        // Perform the comparison
                        switch (op)
                        {
                            case "<":
                                return leftValue < rightValue;
                            case ">":
                                return leftValue > rightValue;
                            case "<=":
                                return leftValue <= rightValue;
                            case ">=":
                                return leftValue >= rightValue;
                            case "==":
                                return Math.Abs(leftValue - rightValue) < 0.0001; // Use epsilon for double comparison
                            case "!=":
                                return Math.Abs(leftValue - rightValue) >= 0.0001;
                        }
                    }
                }

                throw new CommandException($"No valid comparison operator found in condition '{condition}'.");
            }
            catch (CommandException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new CommandException($"Error evaluating condition '{condition}': {ex.Message}");
            }
        }

        /// <summary>
        /// Evaluates an expression that may contain variables and arithmetic operators.
        /// Supports operators: +, -, *, /, % with standard precedence.
        /// </summary>
        /// <param name="expression">The expression to evaluate.</param>
        /// <returns>The double result of the expression.</returns>
        /// <exception cref="CommandException">Thrown when the expression cannot be evaluated.</exception>
        private double EvaluateExpression(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                return 0;

            try
            {
                // Try to parse as a literal number first
                if (double.TryParse(expression, out double literalValue))
                {
                    return literalValue;
                }

                // Use DataTable.Compute for expression evaluation
                var dataTable = new System.Data.DataTable();
                string evaluableExpression = expression;

                // Replace variable names with their values
                var words = System.Text.RegularExpressions.Regex.Matches(expression, @"[a-zA-Z_]\w*");
                foreach (System.Text.RegularExpressions.Match match in words)
                {
                    string varName = match.Value;
                    if (_program != null && _program.VariableExists(varName))
                    {
                        double varDoubleValue = 0.0;

                        // 1. Check if it's a real variable using AppReal's dictionary
                        if (AppReal.TryGetRealVariable(varName, out double realValue))
                        {
                            evaluableExpression = evaluableExpression.Replace(varName, realValue.ToString());
                            continue;
                        }

                        // 2. Try GetVarValue
                        string varValue = _program.GetVarValue(varName);
                        if (!string.IsNullOrEmpty(varValue) && double.TryParse(varValue, out varDoubleValue))
                        {
                            evaluableExpression = evaluableExpression.Replace(varName, varDoubleValue.ToString());
                        }
                    }
                }

                // Evaluate the expression
                var result = dataTable.Compute(evaluableExpression, null);
                if (result != null && double.TryParse(result.ToString(), out double doubleResult))
                {
                    return doubleResult;
                }
            }
            catch (Exception ex)
            {
                throw new CommandException($"Cannot evaluate expression '{expression}': {ex.Message}");
            }

            throw new CommandException($"Cannot evaluate expression '{expression}'.");
        }

        /// <summary>
        /// Sets up the While command with the program context and parameters.
        /// </summary>
        /// <param name="program">The stored program context.</param>
        /// <param name="Params">The parameter string containing the condition.</param>
        /// <exception cref="CommandException">Thrown when invalid parameters are provided.</exception>
        public void Set(StoredProgram program, string Params)
        {
            _program = program ?? throw new ArgumentNullException(nameof(program));

            // Clean up the parameter string
            string cleanParams = Params;
            if (!string.IsNullOrEmpty(cleanParams))
            {
                // Remove BOM character if present
                if (cleanParams[0] == '\uFEFF')
                {
                    cleanParams = cleanParams.Substring(1);
                }
                cleanParams = cleanParams.Trim();
            }

            // Parse the parameters
            string[] parameters = string.IsNullOrWhiteSpace(cleanParams)
                ? System.Array.Empty<string>()
                : cleanParams.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            // Validate parameters
            CheckParameters(parameters);
        }

        /// <summary>
        /// Gets the endwhile index for this while loop.
        /// </summary>
        public int GetEndWhileIndex()
        {
            return _endWhileIndex;
        }
    }
}
