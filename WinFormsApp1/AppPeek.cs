using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Booseapp
{
    /// <summary>
    /// Custom implementation of the BOOSE Peek command to handle arrays created by AppArray.
    /// Syntax: peek varName = arrayName row [col]
    /// Example: peek x = nums 5
    /// </summary>
    public class AppPeek : ICommand
    {
        /// <summary>
        /// The stored program context.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// The variable to store the result.
        /// </summary>
        private string _varName;

        /// <summary>
        /// The name of the array being accessed.
        /// </summary>
        private string _arrayName;

        /// <summary>
        /// The row/first index of the array element.
        /// </summary>
        private string _rowParam;

        /// <summary>
        /// The column/second index of the array element (optional).
        /// </summary>
        private string _colParam;

        public AppPeek()
        {
        }

        /// <summary>
        /// Validates peek command parameters.
        /// Expected format: varName = arrayName row [col]
        /// </summary>
        public void CheckParameters(string[] parameters)
        {
            if (parameters == null || parameters.Length < 4)
            {
                throw new CommandException("Peek command requires at least 4 parameters: varName = arrayName row");
            }

            // First parameter is variable name
            _varName = parameters[0]?.Trim();
            if (string.IsNullOrWhiteSpace(_varName))
            {
                throw new CommandException("Variable name cannot be empty.");
            }

            // Find the = operator
            int equalsIndex = System.Array.IndexOf(parameters, "=");
            if (equalsIndex != 1)
            {
                throw new CommandException("Peek command requires '=' after variable name.");
            }

            // Array name should be after =
            if (equalsIndex >= parameters.Length - 2)
            {
                throw new CommandException("Peek command requires arrayName and index.");
            }

            _arrayName = parameters[2]?.Trim();
            _rowParam = parameters[3]?.Trim();

            // Check if there's a column index (for 2D arrays)
            if (parameters.Length > 4)
            {
                _colParam = parameters[4]?.Trim();
            }
        }

        /// <summary>
        /// Evaluates an expression that may contain variable references.
        /// </summary>
        private int EvaluateExpression(string expression)
        {
            // Try to parse as literal integer
            if (int.TryParse(expression, out int value))
            {
                return value;
            }

            // Try to evaluate as variable or expression
            if (_program != null)
            {
                try
                {
                    string result = _program.EvaluateExpression(expression);
                    if (!string.IsNullOrEmpty(result) && int.TryParse(result, out int evalResult))
                    {
                        return evalResult;
                    }
                }
                catch { }
            }

            throw new CommandException($"Cannot evaluate '{expression}' as an integer index.");
        }

        public void Compile()
        {
            // No compilation needed
        }

        public void Execute()
        {
            if (_program == null)
                return;

            // Check if array exists
            string arrayType = AppArray.GetArrayType(_arrayName);
            if (string.IsNullOrEmpty(arrayType))
            {
                throw new CommandException($"Array '{_arrayName}' not found.");
            }

            // Evaluate row index
            int row = EvaluateExpression(_rowParam);

            // Evaluate column index (default to 0 if not provided)
            int col = 0;
            if (!string.IsNullOrEmpty(_colParam))
            {
                col = EvaluateExpression(_colParam);
            }

            // Get the array value based on type and update the variable
            if (arrayType == "real")
            {
                // For real arrays, get double value
                double doubleValue = AppArray.GetRealArray(_arrayName, row, col);
                
                // Update the variable using AppReal (store full precision)
                AppReal.SetRealVariable(_varName, doubleValue);
                
                // Also try to update in the program's internal variable storage
                // Use reflection or direct assignment if possible
                try
                {
                    _program.UpdateVariable(_varName, (int)doubleValue);
                }
                catch
                {
                    // If direct update fails, that's okay - AppReal has the value
                }
            }
            else
            {
                // For integer arrays, get int value
                int intValue = AppArray.GetIntArray(_arrayName, row, col);
                
                // Try to update the variable
                // If the variable exists, UpdateVariable should work
                // If not, we'll get an exception
                try
                {
                    _program.UpdateVariable(_varName, intValue);
                }
                catch (Exception ex)
                {
                    // If UpdateVariable fails, try using EvaluateExpression to set it
                    // This is a workaround for variables that may not be in the expected store
                    try
                    {
                        // As a fallback, create an assignment command
                        // This will treat it like a variable assignment: varname = value
                        AppInt assignCmd = new AppInt();
                        assignCmd.SetVariableName(_varName);
                        assignCmd.Set(_program, intValue.ToString());
                        assignCmd.Compile();
                        assignCmd.Execute();
                    }
                    catch
                    {
                        // If all else fails, report the original error
                        throw new CommandException($"Variable '{_varName}' does not exist or cannot be updated. Declare it first with 'int {_varName}'.");
                    }
                }
            }
        }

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

            // Parse the parameter string
            string[] parameters = string.IsNullOrWhiteSpace(cleanParams)
                ? System.Array.Empty<string>()
                : cleanParams.Split(new[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);

            CheckParameters(parameters);
        }
    }
}
