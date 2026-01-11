using BOOSE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE For command to mark the beginning of a for loop block.
    /// Used to execute a block of commands repeatedly for a range of values.
    /// Syntax: for variable = start to end step increment
    /// Example: for i = 1 to 10 step 1 ... endfor
    /// </summary>
    public class AppFor : ICommand
    {
        /// <summary>
        /// The stored program context.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// The loop variable name (e.g., "i", "count").
        /// </summary>
        private string _loopVariable;

        /// <summary>
        /// The starting value expression (e.g., "1", "x").
        /// </summary>
        private string _startExpr;

        /// <summary>
        /// The ending value expression (e.g., "10", "y").
        /// </summary>
        private string _endExpr;

        /// <summary>
        /// The step/increment value expression (e.g., "1", "x + 1").
        /// </summary>
        private string _stepExpr;

        /// <summary>
        /// The current value of the loop variable.
        /// </summary>
        private int _currentValue;

        /// <summary>
        /// Initializes a new instance of the AppFor class.
        /// </summary>
        public AppFor()
        {
        }

        /// <summary>
        /// Validates that the For command receives proper parameters.
        /// Expected format: variable = start to end step increment
        /// </summary>
        /// <param name="parameters">The parameters array.</param>
        /// <exception cref="CommandException">Thrown when parameters are invalid.</exception>
        public void CheckParameters(string[] parameters)
        {
            if (parameters == null || parameters.Length < 1)
            {
                throw new CommandException("For command requires parameters: variable = start to end step increment");
            }

            // Join parameters back into a single string for parsing
            string paramStr = string.Join(" ", parameters).Trim();

            // Expected format: variable = start to end step increment
            // Find the equals sign
            int equalsIdx = paramStr.IndexOf("=");
            if (equalsIdx < 0)
                throw new CommandException("For command requires '=' operator (e.g., 'for i = 1 to 10 step 1')");

            _loopVariable = paramStr.Substring(0, equalsIdx).Trim();

            if (string.IsNullOrWhiteSpace(_loopVariable))
                throw new CommandException("Loop variable name cannot be empty");

            string rest = paramStr.Substring(equalsIdx + 1).Trim();

            // Find "to" keyword
            int toIdx = rest.IndexOf(" to ", StringComparison.OrdinalIgnoreCase);
            if (toIdx < 0)
                throw new CommandException("For command requires 'to' keyword (e.g., 'for i = 1 to 10 step 1')");

            _startExpr = rest.Substring(0, toIdx).Trim();

            if (string.IsNullOrWhiteSpace(_startExpr))
                throw new CommandException("Start value cannot be empty");

            rest = rest.Substring(toIdx + 4).Trim(); // Skip " to "

            // Find "step" keyword
            int stepIdx = rest.IndexOf(" step ", StringComparison.OrdinalIgnoreCase);
            if (stepIdx < 0)
                throw new CommandException("For command requires 'step' keyword (e.g., 'for i = 1 to 10 step 1')");

            _endExpr = rest.Substring(0, stepIdx).Trim();

            if (string.IsNullOrWhiteSpace(_endExpr))
                throw new CommandException("End value cannot be empty");

            _stepExpr = rest.Substring(stepIdx + 6).Trim(); // Skip " step "

            if (string.IsNullOrWhiteSpace(_stepExpr))
                throw new CommandException("Step value cannot be empty");
        }

        /// <summary>
        /// Compiles the For command.
        /// </summary>
        public void Compile()
        {
            if (_program == null)
                throw new CommandException("for: not initialized.");
        }

        /// <summary>
        /// Executes the For command by initializing the loop variable.
        /// </summary>
        public void Execute()
        {
            if (_program == null)
                return;

            // Evaluate start expression
            int startValue = EvaluateExpression(_startExpr);

            // Create or update the loop variable
            if (_program.VariableExists(_loopVariable))
            {
                _program.UpdateVariable(_loopVariable, startValue);
            }
            else
            {
                var eval = new Evaluation();
                eval.VarName = _loopVariable;
                eval.Value = startValue;
                _program.AddVariable(eval);
            }

            _currentValue = startValue;
        }

        /// <summary>
        /// Gets the loop variable name.
        /// </summary>
        public string GetLoopVariable()
        {
            return _loopVariable;
        }

        /// <summary>
        /// Gets the end value expression.
        /// </summary>
        public string GetEndExpr()
        {
            return _endExpr;
        }

        /// <summary>
        /// Gets the step value expression.
        /// </summary>
        public string GetStepExpr()
        {
            return _stepExpr;
        }

        /// <summary>
        /// Evaluates an expression that may contain variables and arithmetic operators.
        /// </summary>
        /// <param name="expression">The expression to evaluate.</param>
        /// <returns>The integer result of the expression.</returns>
        private int EvaluateExpression(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                return 0;

            try
            {
                // Try to parse as a literal number first
                if (int.TryParse(expression, out int literalValue))
                {
                    return literalValue;
                }

                // Use DataTable.Compute for expression evaluation
                var dataTable = new DataTable();
                string evaluableExpression = expression;

                // Replace variable names with their values
                var words = System.Text.RegularExpressions.Regex.Matches(expression, @"[a-zA-Z_]\w*");
                foreach (System.Text.RegularExpressions.Match match in words)
                {
                    string varName = match.Value;
                    if (_program != null && _program.VariableExists(varName))
                    {
                        string varValue = _program.GetVarValue(varName);
                        if (!string.IsNullOrEmpty(varValue) && int.TryParse(varValue, out int varIntValue))
                        {
                            evaluableExpression = evaluableExpression.Replace(varName, varIntValue.ToString());
                        }
                    }
                }

                // Evaluate the expression
                var result = dataTable.Compute(evaluableExpression, null);
                if (result != null && int.TryParse(result.ToString(), out int intResult))
                {
                    return intResult;
                }
            }
            catch (Exception ex)
            {
                throw new CommandException($"Cannot evaluate expression '{expression}': {ex.Message}");
            }

            throw new CommandException($"Cannot evaluate expression '{expression}' as an integer.");
        }

        /// <summary>
        /// Sets up the For command with the program context and parameters.
        /// </summary>
        /// <param name="program">The stored program context.</param>
        /// <param name="Params">The parameter string containing the loop specification.</param>
        public void Set(StoredProgram program, string Params)
        {
            _program = program ?? throw new ArgumentNullException(nameof(program));

            // Clean up the parameter string
            string cleanParams = Params;
            if (!string.IsNullOrEmpty(cleanParams))
            {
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
    }
}
