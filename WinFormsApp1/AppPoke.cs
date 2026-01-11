using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Booseapp
{
    /// <summary>
    /// Custom implementation of the BOOSE Poke command to handle arrays created by AppArray.
    /// Syntax: poke arrayName row [col] = value
    /// Example: poke nums 5 = 99
    /// </summary>
    public class AppPoke : ICommand
    {
        /// <summary>
        /// The stored program context.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// The name of the array being written to.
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

        /// <summary>
        /// The value to store in the array.
        /// </summary>
        private string _valueParam;

        public AppPoke()
        {
        }

        /// <summary>
        /// Validates poke command parameters.
        /// Expected format: arrayName row [col] = value
        /// </summary>
        public void CheckParameters(string[] parameters)
        {
            if (parameters == null || parameters.Length < 4)
            {
                throw new CommandException("Poke command requires at least 4 parameters: arrayName row = value");
            }

            // First parameter is array name
            _arrayName = parameters[0];
            if (string.IsNullOrWhiteSpace(_arrayName))
            {
                throw new CommandException("Array name cannot be empty.");
            }

            // Find the = operator
            int equalsIndex = System.Array.IndexOf(parameters, "=");
            if (equalsIndex < 2)
            {
                throw new CommandException("Poke command requires '=' with indices before and value after.");
            }

            // Row index should be after array name
            _rowParam = parameters[1];

            // Check if there's a column index (for 2D arrays)
            if (equalsIndex == 3)
            {
                // Format: arrayName row col = value
                _colParam = parameters[2];
            }
            else if (equalsIndex != 2)
            {
                throw new CommandException("Poke command format: arrayName row = value  or  arrayName row col = value");
            }

            // Value should be after =
            if (equalsIndex >= parameters.Length - 1)
            {
                throw new CommandException("Poke command requires a value after '='.");
            }

            _valueParam = parameters[equalsIndex + 1];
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

        /// <summary>
        /// Evaluates an expression that may contain variable or real number references.
        /// </summary>
        private double EvaluateDoubleExpression(string expression)
        {
            // Try to parse as literal double
            if (double.TryParse(expression, out double value))
            {
                return value;
            }

            // Check if it's a real variable
            if (AppReal.TryGetRealVariable(expression, out double realValue))
            {
                return realValue;
            }

            // Try to evaluate as variable or expression
            if (_program != null)
            {
                try
                {
                    string result = _program.EvaluateExpression(expression);
                    if (!string.IsNullOrEmpty(result) && double.TryParse(result, out double evalResult))
                    {
                        return evalResult;
                    }
                }
                catch { }
            }

            throw new CommandException($"Cannot evaluate '{expression}' as a number.");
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

            // Set the array value based on type
            if (arrayType == "real")
            {
                // For real arrays, evaluate value as double
                double doubleValue = EvaluateDoubleExpression(_valueParam);
                AppArray.SetRealArray(_arrayName, doubleValue, row, col);
            }
            else
            {
                // For integer arrays, evaluate value as int
                int intValue = (int)EvaluateDoubleExpression(_valueParam);
                AppArray.SetIntArray(_arrayName, intValue, row, col);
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
