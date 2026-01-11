using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE Array command to declare arrays of integers or reals.
    /// Extends BOOSE.Array to provide compatibility with BOOSE's Peek and Poke commands.
    /// Syntax: array [type] [name] [size] [optional dimensions]
    /// Example: array int myArray 10,2 (creates 10x2 array)
    ///          array real prices 10 (creates 1D array of size 10)
    /// </summary>
    public class AppArray : BOOSE.Array
    {
        /// <summary>
        /// A static variable to track the number of declared array variables.
        /// </summary>
        private static int arrayCount = 0;

        /// <summary>
        /// A static dictionary to store real array values with full precision.
        /// Stores 2D arrays as dictionary with key "varName[row,col]"
        /// </summary>
        private static Dictionary<string, double[,]> _realArrays = new Dictionary<string, double[,]>();

        /// <summary>
        /// A static dictionary to store integer array values.
        /// Stores 2D arrays as dictionary with key "varName"
        /// </summary>
        private static Dictionary<string, int[,]> _intArrays = new Dictionary<string, int[,]>();

        /// <summary>
        /// A static dictionary to track array types (int or real) for poke/peek commands.
        /// </summary>
        private static Dictionary<string, string> _arrayTypes = new Dictionary<string, string>();

        /// <summary>
        /// The stored program context where variables will be registered.
        /// </summary>
        private StoredProgram? _program;

        /// <summary>
        /// The array type: "int" or "real"
        /// </summary>
        private string? _type;

        /// <summary>
        /// The array variable name.
        /// </summary>
        private string? _arrayName;

        /// <summary>
        /// The first dimension (rows) of the array.
        /// </summary>
        private int _rows = 1;

        /// <summary>
        /// The second dimension (columns) of the array. Default is 1 for 1D arrays.
        /// </summary>
        private int _columns = 1;

        /// <summary>
        /// Row size parameter string (may contain expressions).
        /// </summary>
        private string? _rowsParam;

        /// <summary>
        /// Column size parameter string (may contain expressions).
        /// </summary>
        private string? _columnsParam;

        /// <summary>
        /// Initializes a new instance of the AppArray class.
        /// </summary>
        public AppArray()
        {
            // Constructor body empty - initialization happens in Set method
        }

        /// <summary>
        /// Validates that the Array command receives correct parameters.
        /// Expects: type, name, size [, optional dimension]
        /// </summary>
        /// <param name="parameters">The parameters array to validate.</param>
        /// <exception cref="CommandException">Thrown when parameters are invalid.</exception>
        public void CheckParameters(string[] parameters)
        {
            // Array command requires at least 3 parameters: type, name, size
            if (parameters == null || parameters.Length < 3)
            {
                throw new CommandException("Array command requires at least 3 parameters: type name size [optional_dimension].");
            }

            // First parameter is type (int or real)
            _type = parameters[0].ToLower();
            if (_type != "int" && _type != "real")
            {
                throw new CommandException($"Array type must be 'int' or 'real', got '{_type}'.");
            }

            // Second parameter is array name
            _arrayName = parameters[1];
            if (string.IsNullOrWhiteSpace(_arrayName))
            {
                throw new CommandException("Array name cannot be empty.");
            }

            // Third parameter is row size (first dimension)
            _rowsParam = parameters[2];

            // Optional fourth parameter is column size (second dimension)
            if (parameters.Length >= 4)
            {
                _columnsParam = parameters[3];
            }
        }

        /// <summary>
        /// Evaluates dimension parameters which may contain expressions or variable references.
        /// </summary>
        /// <param name="expression">The dimension expression to evaluate.</param>
        /// <returns>The integer result of the expression.</returns>
        /// <exception cref="CommandException">Thrown when the expression cannot be evaluated as a positive integer.</exception>
        private int EvaluateDimension(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                throw new CommandException("Array dimension cannot be empty.");

            // Try to parse as a literal integer first
            if (int.TryParse(expression, out int literalValue))
            {
                if (literalValue > 0)
                    return literalValue;
                else
                    throw new CommandException($"Array dimension must be positive, got {literalValue}.");
            }

            // Try to evaluate as an expression/variable
            if (_program != null)
            {
                try
                {
                    // Check if it's a real variable with full precision
                    if (AppReal.TryGetRealVariable(expression, out double realValue))
                    {
                        int intValue = (int)realValue;
                        if (intValue > 0)
                            return intValue;
                        else
                            throw new CommandException($"Array dimension must be positive, got {intValue}.");
                    }

                    // Fall back to EvaluateExpression
                    string result = _program.EvaluateExpression(expression);
                    if (!string.IsNullOrEmpty(result) && int.TryParse(result, out int dimValue) && dimValue > 0)
                    {
                        return dimValue;
                    }
                    else
                    {
                        throw new CommandException($"Array dimension '{expression}' must evaluate to a positive integer.");
                    }
                }
                catch (CommandException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new CommandException($"Error evaluating array dimension '{expression}': {ex.Message}");
                }
            }

            throw new CommandException($"Array dimension '{expression}' is not a valid positive integer or variable.");
        }

        /// <summary>
        /// Compiles the Array command by validating array dimensions.
        /// </summary>
        /// <exception cref="CommandException">Thrown when array dimensions are invalid.</exception>
        public override void Compile()
        {
            // Evaluate dimension parameters at compile time
            _rows = EvaluateDimension(_rowsParam);

            if (!string.IsNullOrEmpty(_columnsParam))
            {
                _columns = EvaluateDimension(_columnsParam);
            }
        }

        /// <summary>
        /// Executes the Array command by creating and registering the array.
        /// </summary>
        public override void Execute()
        {
            if (Program == null)
                return;

            // Store array dimensions in BOOSE.Array properties
            type = _type;
            rows = _rows;
            columns = _columns;
            VarName = _arrayName;

            // Create the array based on type and store in both our dictionary and BOOSE.Array properties
            if (_type == "int")
            {
                // Create the array
                int[,] intArray = new int[_rows, _columns];
                
                // Store in our static dictionary for direct access
                _intArrays[_arrayName] = intArray;
                _arrayTypes[_arrayName] = "int";
                
                // Also set the BOOSE.Array intArray field so Poke/Peek can find it
                // We need to use reflection since intArray is protected
                var intArrayField = typeof(BOOSE.Array).GetField("intArray", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (intArrayField != null)
                {
                    intArrayField.SetValue(this, intArray);
                }
            }
            else if (_type == "real")
            {
                // Create the array
                double[,] realArray = new double[_rows, _columns];
                
                // Store in our static dictionary for direct access
                _realArrays[_arrayName] = realArray;
                _arrayTypes[_arrayName] = "real";
                
                // Also set the BOOSE.Array realArray field so Poke/Peek can find it
                // We need to use reflection since realArray is protected
                var realArrayField = typeof(BOOSE.Array).GetField("realArray", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (realArrayField != null)
                {
                    realArrayField.SetValue(this, realArray);
                }
            }

            // Register this AppArray instance with the program so Poke/Peek can find it
            Program.AddVariable(this);

            arrayCount++;
        }

        /// <summary>
        /// Sets up the Array command with the program context and parameters.
        /// </summary>
        /// <param name="program">The stored program context.</param>
        /// <param name="Params">The parameter string containing type, name, size, [optional dimension].</param>
        /// <exception cref="CommandException">Thrown when invalid parameters are provided.</exception>
        public override void Set(StoredProgram program, string Params)
        {
            Program = program ?? throw new ArgumentNullException(nameof(program));
            _program = program;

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

            // Parse the parameter string into an array
            string[] parameters = string.IsNullOrWhiteSpace(cleanParams)
                ? System.Array.Empty<string>()
                : cleanParams.Split(new[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);

            // Validate the parameters
            CheckParameters(parameters);
        }

        /// <summary>
        /// Gets an integer value from an integer array.
        /// Overrides BOOSE.Array to use our static dictionary storage.
        /// </summary>
        /// <param name="row">The row index.</param>
        /// <param name="col">The column index.</param>
        /// <returns>The integer value at the specified position.</returns>
        public override int GetIntArray(int row, int col)
        {
            if (_intArrays.ContainsKey(VarName))
            {
                return _intArrays[VarName][row, col];
            }
            throw new CommandException($"Array '{VarName}' not found or is not an integer array.");
        }

        /// <summary>
        /// Gets a real value from a real array.
        /// Overrides BOOSE.Array to use our static dictionary storage.
        /// </summary>
        /// <param name="row">The row index.</param>
        /// <param name="col">The column index.</param>
        /// <returns>The double value at the specified position.</returns>
        public override double GetRealArray(int row, int col)
        {
            if (_realArrays.ContainsKey(VarName))
            {
                return _realArrays[VarName][row, col];
            }
            throw new CommandException($"Array '{VarName}' not found or is not a real array.");
        }

        /// <summary>
        /// Sets an integer value in an integer array.
        /// Overrides BOOSE.Array to use our static dictionary storage.
        /// </summary>
        /// <param name="value">The value to set.</param>
        /// <param name="row">The row index.</param>
        /// <param name="col">The column index.</param>
        public override void SetIntArray(int value, int row, int col)
        {
            if (_intArrays.ContainsKey(VarName))
            {
                _intArrays[VarName][row, col] = value;
            }
            else
            {
                throw new CommandException($"Array '{VarName}' not found or is not an integer array.");
            }
        }

        /// <summary>
        /// Sets a real value in a real array.
        /// Overrides BOOSE.Array to use our static dictionary storage.
        /// </summary>
        /// <param name="value">The value to set.</param>
        /// <param name="row">The row index.</param>
        /// <param name="col">The column index.</param>
        public override void SetRealArray(double value, int row, int col)
        {
            if (_realArrays.ContainsKey(VarName))
            {
                _realArrays[VarName][row, col] = value;
            }
            else
            {
                throw new CommandException($"Array '{VarName}' not found or is not a real array.");
            }
        }

        /// <summary>
        /// Gets an integer value from an integer array (static method version).
        /// </summary>
        /// <param name="arrayName">The name of the array.</param>
        /// <param name="row">The row index.</param>
        /// <param name="col">The column index.</param>
        /// <returns>The integer value at the specified position.</returns>
        public static int GetIntArray(string arrayName, int row, int col)
        {
            if (_intArrays.ContainsKey(arrayName))
            {
                return _intArrays[arrayName][row, col];
            }
            throw new CommandException($"Array '{arrayName}' not found or is not an integer array.");
        }

        /// <summary>
        /// Gets a real value from a real array (static method version).
        /// </summary>
        /// <param name="arrayName">The name of the array.</param>
        /// <param name="row">The row index.</param>
        /// <param name="col">The column index.</param>
        /// <returns>The double value at the specified position.</returns>
        public static double GetRealArray(string arrayName, int row, int col)
        {
            if (_realArrays.ContainsKey(arrayName))
            {
                return _realArrays[arrayName][row, col];
            }
            throw new CommandException($"Array '{arrayName}' not found or is not a real array.");
        }

        /// <summary>
        /// Sets an integer value in an integer array (static method version).
        /// </summary>
        /// <param name="arrayName">The name of the array.</param>
        /// <param name="value">The value to set.</param>
        /// <param name="row">The row index.</param>
        /// <param name="col">The column index.</param>
        public static void SetIntArray(string arrayName, int value, int row, int col)
        {
            if (_intArrays.ContainsKey(arrayName))
            {
                _intArrays[arrayName][row, col] = value;
            }
            else
            {
                throw new CommandException($"Array '{arrayName}' not found or is not an integer array.");
            }
        }

        /// <summary>
        /// Sets a real value in a real array (static method version).
        /// </summary>
        /// <param name="arrayName">The name of the array.</param>
        /// <param name="value">The value to set.</param>
        /// <param name="row">The row index.</param>
        /// <param name="col">The column index.</param>
        public static void SetRealArray(string arrayName, double value, int row, int col)
        {
            if (_realArrays.ContainsKey(arrayName))
            {
                _realArrays[arrayName][row, col] = value;
            }
            else
            {
                throw new CommandException($"Array '{arrayName}' not found or is not a real array.");
            }
        }

        /// <summary>
        /// Checks if an array exists.
        /// </summary>
        /// <param name="arrayName">The name of the array.</param>
        /// <param name="isReal">True if checking for a real array, false for integer array.</param>
        /// <returns>True if the array exists, false otherwise.</returns>
        public static bool ArrayExists(string arrayName, bool isReal)
        {
            if (isReal)
                return _realArrays.ContainsKey(arrayName);
            else
                return _intArrays.ContainsKey(arrayName);
        }

        /// <summary>
        /// Resets the array count. Useful for testing or restarting the program.
        /// </summary>
        public static void ResetArrayCount()
        {
            arrayCount = 0;
            _realArrays.Clear();
            _intArrays.Clear();
            _arrayTypes.Clear();
            
            // Also reset related variable counts
            AppInt.ResetVariableCount();
            AppReal.ResetVariableCount();
        }

        /// <summary>
        /// Determines the type of an array (int or real).
        /// </summary>
        /// <param name="arrayName">The name of the array.</param>
        /// <returns>The array type ("int" or "real"), or null if the array is not found.</returns>
        public static string? GetArrayType(string arrayName)
        {
            if (_arrayTypes.ContainsKey(arrayName))
                return _arrayTypes[arrayName];
            
            if (_intArrays.ContainsKey(arrayName))
                return "int";
            if (_realArrays.ContainsKey(arrayName))
                return "real";
            return null;
        }

        /// <summary>
        /// Gets the dimensions of an array.
        /// </summary>
        /// <param name="arrayName">The name of the array.</param>
        /// <param name="rows">The number of rows (output parameter).</param>
        /// <param name="cols">The number of columns (output parameter).</param>
        /// <returns>True if the array exists and dimensions were retrieved, false otherwise.</returns>
        public static bool GetArrayDimensions(string arrayName, out int rows, out int cols)
        {
            rows = 0;
            cols = 0;
            
            if (_intArrays.ContainsKey(arrayName))
            {
                rows = _intArrays[arrayName].GetLength(0);
                cols = _intArrays[arrayName].GetLength(1);
                return true;
            }
            
            if (_realArrays.ContainsKey(arrayName))
            {
                rows = _realArrays[arrayName].GetLength(0);
                cols = _realArrays[arrayName].GetLength(1);
                return true;
            }
            
            return false;
        }

        /// <summary>
        /// Gets a value from an array by index. Automatically handles both int and real arrays.
        /// This method is designed to be called by BOOSE's poke/peek commands.
        /// </summary>
        /// <param name="arrayName">The name of the array.</param>
        /// <param name="row">The row index (for 1D arrays, use 0 for col).</param>
        /// <param name="col">The column index (for 1D arrays, use 0).</param>
        /// <returns>The value as a string, or null if the array doesn't exist.</returns>
        public static string? GetArrayValue(string arrayName, int row, int col)
        {
            if (_intArrays.ContainsKey(arrayName))
            {
                return _intArrays[arrayName][row, col].ToString();
            }
            
            if (_realArrays.ContainsKey(arrayName))
            {
                return _realArrays[arrayName][row, col].ToString();
            }
            
            return null;
        }

        /// <summary>
        /// Sets a value in an array by index. Automatically handles both int and real arrays.
        /// This method is designed to be called by BOOSE's poke/peek commands.
        /// </summary>
        /// <param name="arrayName">The name of the array.</param>
        /// <param name="value">The value to set (as a string).</param>
        /// <param name="row">The row index (for 1D arrays, use 0 for col).</param>
        /// <param name="col">The column index (for 1D arrays, use 0).</param>
        /// <returns>True if the value was set successfully, false if the array doesn't exist.</returns>
        public static bool SetArrayValue(string arrayName, string value, int row, int col)
        {
            if (_intArrays.ContainsKey(arrayName))
            {
                if (int.TryParse(value, out int intValue))
                {
                    _intArrays[arrayName][row, col] = intValue;
                    return true;
                }
                return false;
            }
            
            if (_realArrays.ContainsKey(arrayName))
            {
                if (double.TryParse(value, out double doubleValue))
                {
                    _realArrays[arrayName][row, col] = doubleValue;
                    return true;
                }
                return false;
            }
            
            return false;
        }

        /// <summary>
        /// Gets the integer array by name. This allows BOOSE Peek/Poke commands to access the arrays.
        /// </summary>
        /// <param name="arrayName">The name of the array.</param>
        /// <returns>The 2D integer array, or null if not found.</returns>
        public static int[,] GetIntArrayDirect(string arrayName)
        {
            if (_intArrays.ContainsKey(arrayName))
            {
                return _intArrays[arrayName];
            }
            return null;
        }

        /// <summary>
        /// Gets the real array by name. This allows BOOSE Peek/Poke commands to access the arrays.
        /// </summary>
        /// <param name="arrayName">The name of the array.</param>
        /// <returns>The 2D real array, or null if not found.</returns>
        public static double[,] GetRealArrayDirect(string arrayName)
        {
            if (_realArrays.ContainsKey(arrayName))
            {
                return _realArrays[arrayName];
            }
            return null;
        }
    }
}

