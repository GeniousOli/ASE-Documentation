using System;
using System.Collections.Generic;

namespace Booseapp
{
    /// <summary>
    /// Represents a method definition with its signature and body.
    /// </summary>
    public class MethodDefinition
    {
        /// <summary>
        /// The name of the method.
        /// </summary>
        public string MethodName { get; set; }

        /// <summary>
        /// The return type of the method (e.g., "int", "real").
        /// </summary>
        public string ReturnType { get; set; }

        /// <summary>
        /// The parameters of the method (parameter name -> parameter type).
        /// </summary>
        public Dictionary<string, string> Parameters { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// The start line of the method body in the program.
        /// </summary>
        public int StartLine { get; set; }

        /// <summary>
        /// The end line of the method body in the program.
        /// </summary>
        public int EndLine { get; set; }

        /// <summary>
        /// The return value of the method.
        /// </summary>
        public string ReturnValue { get; set; }

        public MethodDefinition()
        {
        }

        public MethodDefinition(string methodName, string returnType)
        {
            MethodName = methodName;
            ReturnType = returnType;
        }
    }
}