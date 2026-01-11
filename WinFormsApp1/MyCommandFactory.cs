using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Booseapp
{
    /// <summary>
    /// Factory class for creating BOOSE command instances.
    /// Implements the Factory design pattern by extending to provide
    /// creation of custom commands (Clear, Reset, Circle, MoveTo, Rectangle) while delegating other commands to the base factory.
    /// Uses the singleton pattern to ensure a single factory instance throughout the application.
    /// </summary>
    /// <remarks>
    /// This factory maintains a reference to an instance that is used to initialize
    /// all created commands. Custom commands are checked first before delegating to the base factory
    /// for built-in BOOSE commands.
    /// </remarks>
    public class MyCommandFactory : CommandFactory
    {
        /// <summary>
        /// Singleton instance of MyCommandFactory.
        /// Ensures only one factory instance exists per application lifetime.
        /// </summary>
        private static MyCommandFactory _instance;

        /// <summary>
        /// The canvas instance used by all created commands to perform drawing operations.
        /// </summary>
        private readonly ICanvas _canvas;

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="canvas">The canvas instance that will be used to initialize all created commands.</param>
        /// <remarks>
        /// This constructor is private to enforce the singleton pattern.
        /// Use the static method to obtain or create a factory instance.
        /// </remarks>
        private MyCommandFactory(ICanvas canvas)
        {
            _canvas = canvas;
        }

        /// <summary>
        /// Gets the singleton instance of MyCommandFactory.
        /// Creates a new instance on the first call; subsequent calls return the existing instance.
        /// </summary>
        /// <param name="canvas">The canvas instance to associate with the factory.
        /// This parameter is only used if the factory has not yet been instantiated.</param>
        /// <returns>The singleton instance of MyCommandFactory.</returns>
        /// <remarks>
        /// Once an instance has been created, providing a different canvas in subsequent calls
        /// will have no effect; the factory will continue to use the canvas from its initial creation.
        /// </remarks>
        public static MyCommandFactory Instance(ICanvas canvas)
        {
            // Create the singleton instance on first call
            if (_instance == null)
            {
                _instance = new MyCommandFactory(canvas);
            }
            else if (_instance._canvas != canvas)
            {
                // If canvas has changed, recreate the singleton with the new canvas
                _instance = new MyCommandFactory(canvas);
            }

            // Return the existing instance for all subsequent calls
            return _instance;
        }

        /// <summary>
        /// Creates and returns a command instance of the specified type.
        /// Attempts to create custom commands (Clear, Reset, Circle, MoveTo, Rectangle, Int, Real, Array, Write, Poke, Peek, If, Else, Endif, While, Endwhile, Method, EndMethod, Call) first, then delegates to the base factory
        /// for built-in BOOSE commands. Also handles variable assignments by treating them as Int commands.
        /// </summary>
        /// <param name="commandType">The type of command to create. Case-insensitive.
        /// Recognized custom types: "clear", "reset", "circle", "moveto", "rect", "int", "real", "array", "write", "poke", "peek", "if", "else", "endif", "while", "endwhile", "end", "method", "endmethod", "call".</param>
        /// <returns>An instance corresponding to the specified command type.</returns>
        /// <exception cref="CommandException">Thrown when:
        /// - The canvas is null for custom commands (Clear, Reset, Circle, MoveTo, Rectangle, Write).
        /// - An unknown command type is requested and the base factory returns null.
        /// </exception>
        /// <remarks>
        /// Command resolution order:
        /// 1. Check for custom "clear" command
        /// 2. Check for custom "reset" command
        /// 3. Check for custom "circle" command
        /// 4. Check for custom "moveto" command
        /// 5. Check for custom "rect" command
        /// 6. Check for custom "int" command
        /// 7. Check for custom "real" command
        /// 8. Check for custom "array" command
        /// 9. Check for custom "write" command
        /// 10. Check for custom "poke" command
        /// 11. Check for custom "peek" command
        /// 12. Check for custom "if" command
        /// 13. Check for custom "else" command
        /// 14. Check for custom "endif" or "end if" command
        /// 15. Check for custom "while" command
        /// 16. Check for custom "endwhile" or "end while" command
        /// 17. Check for custom "method" command
        /// 18. Check for custom "endmethod" command
        /// 19. Check for custom "call" command
        /// 20. Delegate to base factory for built-in commands
        /// 21. If no match, return an AppInt instance (handles both declarations and assignments)
        /// </remarks>
        public override ICommand MakeCommand(string commandType)
        {
            // Check for custom "clear" command
            if (commandType.Equals("clear", StringComparison.OrdinalIgnoreCase))
            {
                if (_canvas == null)
                    throw new CommandException("Canvas not initialized for Clear command");
                return new Clear(_canvas);
            }

            // Check for custom "reset" command
            if (commandType.Equals("reset", StringComparison.OrdinalIgnoreCase))
            {
                if (_canvas == null)
                    throw new CommandException("Canvas not initialized for Reset command");
                return new Reset(_canvas);
            }

            // Check for custom "circle" command
            if (commandType.Equals("circle", StringComparison.OrdinalIgnoreCase))
            {
                if (_canvas == null)
                    throw new CommandException("Canvas not initialized for Circle command");
                return new AppCircle(_canvas);
            }

            // Check for custom "moveto" command
            if (commandType.Equals("moveto", StringComparison.OrdinalIgnoreCase))
            {
                if (_canvas == null)
                    throw new CommandException("Canvas not initialized for MoveTo command");
                return new AppMoveto(_canvas);
            }

            // Check for custom "rect" command
            if (commandType.Equals("rect", StringComparison.OrdinalIgnoreCase))
            {
                if (_canvas == null)
                    throw new CommandException("Canvas not initialized for Rectangle command");
                return new AppRectangle(_canvas);
            }

            // Check for custom "int" command
            if (commandType.Equals("int", StringComparison.OrdinalIgnoreCase))
            {
                return new AppInt();
            }

            // Check for custom "real" command
            if (commandType.Equals("real", StringComparison.OrdinalIgnoreCase))
            {
                return new AppReal();
            }

            // Check for custom "array" command
            if (commandType.Equals("array", StringComparison.OrdinalIgnoreCase))
            {
                return new AppArray();
            }

            // Check for custom "write" command
            if (commandType.Equals("write", StringComparison.OrdinalIgnoreCase))
            {
                if (_canvas == null)
                    throw new CommandException("Canvas not initialized for Write command");
                return new AppWrite(_canvas);
            }

            // Check for custom "poke" command (for array operations)
            if (commandType.Equals("poke", StringComparison.OrdinalIgnoreCase))
            {
                return new AppPoke();
            }

            // Check for custom "peek" command (for array operations)
            if (commandType.Equals("peek", StringComparison.OrdinalIgnoreCase))
            {
                return new AppPeek();
            }

            // Check for custom "if" command (for conditional execution)
            // Use our custom implementation for proper execution flow control
            if (commandType.Equals("if", StringComparison.OrdinalIgnoreCase))
            {
                return new AppIf();
            }

            if (commandType.Equals("boolean", StringComparison.OrdinalIgnoreCase))
            {
                return new AppBoolean();
            }

            // Check for custom "else" command (for conditional execution)
            // Use our custom implementation
            if (commandType.Equals("else", StringComparison.OrdinalIgnoreCase))
            {
                return new AppElse();
            }

            // Check for custom "endif" or "end if" command (for conditional execution)
            // Use our custom implementation
            if (commandType.Equals("endif", StringComparison.OrdinalIgnoreCase))
            {
                return new AppEndIF();
            }

            // Handle "end" which could be "end if" or "end while" or "end method" when parser splits words
            if (commandType.Equals("end", StringComparison.OrdinalIgnoreCase))
            {
                // Return a special marker that will be resolved based on context
                // For now, default to AppEndIF; will need to check parameter in Set method
                return new AppEndIF();
            }

            // Check for custom "while" command (for loop execution)
            // Use our custom implementation for proper loop control
            if (commandType.Equals("while", StringComparison.OrdinalIgnoreCase))
            {
                return new AppWhile();
            }

            // Check for custom "endwhile" or "end while" command (for loop execution)
            // Use our custom implementation
            if (commandType.Equals("endwhile", StringComparison.OrdinalIgnoreCase))
            {
                return new AppEndWhile();
            }

            // Check for custom "method" command (for method definition)
            // Use our custom implementation
            if (commandType.Equals("method", StringComparison.OrdinalIgnoreCase))
            {
                return new AppMethod();
            }

            // Check for custom "endmethod" command (for ending method definition)
            // This handles both "endmethod" (one word) and when "end method" is split by the parser
            if (commandType.Equals("endmethod", StringComparison.OrdinalIgnoreCase))
            {
                return new AppEndMethod();
            }

            // Check for custom "call" command (for method invocation)
            // Use our custom implementation
            if (commandType.Equals("call", StringComparison.OrdinalIgnoreCase))
            {
                return new AppCall();
            }

            // For any other command, first try the base factory
            // But only if it looks like a valid BOOSE command (not a variable name)
            if (!IsLikelyVariableName(commandType))
            {
                try
                {
                    ICommand cmd = base.MakeCommand(commandType);
                    if (cmd != null)
                        return cmd;
                }
                catch (CommandException)
                {
                    // Base factory threw an exception for this command
                    // It's not a BOOSE command, so treat it as a variable operation
                }
            }

            // If no command found, assume this is a variable assignment or declaration
            // Return an AppInt instance which handles both "int varname" and "varname = value"
            AppInt appInt = new AppInt();
            // For assignments, the variable name is passed as the command type
            // SetVariableName will tell AppInt to treat the parameters as the value expression only
            appInt.SetVariableName(commandType);
            return appInt;
        }

        /// <summary>
        /// Determines if a command name looks like it could be a variable name rather than a BOOSE command.
        /// This helps avoid unnecessary calls to the base factory for likely variable references.
        /// </summary>
        /// <param name="name">The command name to check.</param>
        /// <returns>True if the name looks like a variable name; false if it looks like a BOOSE command.</returns>
        private bool IsLikelyVariableName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return false;

            // Check if this is a known BOOSE command name
            string lower = name.ToLower();

            // If, else, endif, while, endwhile, method, endmethod, call are handled by our custom implementations, so don't delegate to base factory
            if (lower == "if" || lower == "else" || lower == "endif" || lower == "end" ||
                lower == "while" || lower == "endwhile" || lower == "method" || lower == "endmethod" || lower == "call")
                return false; // Prevent these from being treated as variables

            // Known BOOSE commands (these should be handled by base factory)
            string[] knownCommands =
            {
                "forward", "back", "left", "right", "penup", "pendown",
                "home", "setpos", "setx", "sety",
                "repeat", "endrepeat", "while", "endwhile", "wait", "pen",
                "drawing", "filled", "unfilled", "draw", "drawto",
                "position", "xcor", "ycor", "towards", "distance",
                "heading", "stamp", "clearstamps"
            };

            foreach (var cmd in knownCommands)
            {
                if (lower == cmd)
                    return false; // This is a known BOOSE command
            }

            // If it doesn't match a known command, treat it as a variable name
            return true;
        }
    }
}