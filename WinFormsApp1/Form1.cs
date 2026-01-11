using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BOOSE;
using Booseapp;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private StoredProgram Program;
        private AppCanvas canvas;
        private MyCommandFactory Factory;

        public Form1()
        {
            InitializeComponent();
            SetupCanvas();
        }

        private void SetupCanvas()
        {
            canvas = new AppCanvas(pictureBoxCanvas.Width, pictureBoxCanvas.Height);
            pictureBoxCanvas.Image = (Bitmap)canvas.getBitmap();
            Factory = MyCommandFactory.Instance(canvas);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                ExecuteProgramWithLoops(rtbProgram.Text);
            }
            catch (Exception ex)
            {
                debug.AppendText($"Error: {ex.Message}\r\n");
            }
        }

        private void ExecuteProgramWithLoops(string programText)
        {
            debug.Clear();

            try
            {
                // Split the program into lines
                string[] programLines = programText.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

                debug.AppendText("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] === Starting Multi-line Program Execution ===\r\n");
                debug.AppendText("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] ---- Program Content ----\r\n");
                for (int    lineIdx = 0; lineIdx < programLines.Length; lineIdx++)
                {
                    debug.AppendText($"  {lineIdx + 1}: {programLines[lineIdx]}\r\n");
                }
                debug.AppendText("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] ---- End Program ----\r\n");

                // First, register all variable and method definitions
                Program = new StoredProgram(canvas);
                int commandCount = 0;
                List<ICommand> commandList = new List<ICommand>();

                debug.AppendText("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] Compiling commands...\r\n");

                // First pass: Create all command objects and compile them
                // IMPORTANT: Skip method bodies during compilation - they should only execute when called
                int i = 0;
                while (i < programLines.Length)
                {
                    string line = programLines[i];

                    // REMOVE BOM CHARACTER IF PRESENT
                    string cleanLine = line;
                    if (!string.IsNullOrEmpty(cleanLine) && cleanLine[0] == '\uFEFF')
                    {
                        cleanLine = cleanLine.Substring(1);
                    }
                    cleanLine = cleanLine.Trim();

                    // Skip empty lines
                    if (string.IsNullOrWhiteSpace(cleanLine))
                    {
                        i++;
                        continue;
                    }

                    try
                    {
                        // Check if this is a method definition
                        var parts = cleanLine.Split(new[] { ' ', '\t' }, 2, StringSplitOptions.RemoveEmptyEntries);
                        string cmdName = parts[0];

                        if (cmdName.Equals("method", StringComparison.OrdinalIgnoreCase))
                        {
                            // This is a method definition - add it to the list
                            string paramStr = parts.Length > 1 ? parts[1] : string.Empty;

                            ICommand cmd = Factory.MakeCommand(cmdName);
                            cmd.Set(Program, paramStr);
                            cmd.Compile();
                            commandList.Add(cmd);
                            commandCount++;

                            debug.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] Found method definition: {cleanLine}\r\n");

                            // Skip all lines until we find the matching "end method"
                            int methodStart = i;
                            int depth = 1;
                            i++;
                            while (i < programLines.Length && depth > 0)
                            {
                                string methodLine = programLines[i];
                                if (!string.IsNullOrEmpty(methodLine) && methodLine[0] == '\uFEFF')
                                {
                                    methodLine = methodLine.Substring(1);
                                }
                                methodLine = methodLine.Trim();

                                if (methodLine.Equals("method", StringComparison.OrdinalIgnoreCase) || 
                                    methodLine.StartsWith("method ", StringComparison.OrdinalIgnoreCase))
                                {
                                    depth++;
                                }
                                else if (methodLine.Equals("end method", StringComparison.OrdinalIgnoreCase) ||
                                         methodLine.Equals("endmethod", StringComparison.OrdinalIgnoreCase))
                                {
                                    depth--;
                                    if (depth == 0)
                                    {
                                        // Add the end method command
                                        ICommand endCmd = Factory.MakeCommand("end");
                                        endCmd.Set(Program, "method");
                                        endCmd.Compile();
                                        commandList.Add(endCmd);
                                        commandCount++;
                                        i++;
                                        break;
                                    }
                                }
                                else if (!string.IsNullOrWhiteSpace(methodLine))
                                {
                                    // Add method body lines to the command list
                                    var bodyParts = methodLine.Split(new[] { ' ', '\t' }, 2, StringSplitOptions.RemoveEmptyEntries);
                                    if (bodyParts.Length > 0)
                                    {
                                        string bodyCmd = bodyParts[0];
                                        string bodyParams = bodyParts.Length > 1 ? bodyParts[1] : string.Empty;
                                        
                                        try
                                        {
                                            ICommand bodyCommand = Factory.MakeCommand(bodyCmd);
                                            bodyCommand.Set(Program, bodyParams);
                                            bodyCommand.Compile();
                                            commandList.Add(bodyCommand);
                                            commandCount++;
                                        }
                                        catch (Exception ex)
                                        {
                                            debug.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] Compilation error in method body '{methodLine}': {ex.Message}\r\n");
                                        }
                                    }
                                }
                                i++;
                            }
                            continue;
                        }

                        // Not a method definition - process normally
                        string paramStr2 = parts.Length > 1 ? parts[1] : string.Empty;

                        ICommand cmd2 = Factory.MakeCommand(cmdName);
                        cmd2.Set(Program, paramStr2);
                        cmd2.Compile();
                        commandList.Add(cmd2);
                        commandCount++;
                    }
                    catch (Exception ex)
                    {
                        debug.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] Compilation error on line '{cleanLine}': {ex.Message}\r\n");
                    }

                    i++;
                }

                debug.AppendText("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] Executing commands...\r\n");

                // Second pass: Execute commands with proper control flow
                int i_cmd = 0;
                int iteration = 0;
                List<int> whileStack = new List<int>();

                while (i_cmd < commandList.Count)
                {
                    iteration++;
                    if (iteration > 10000)
                    {
                        throw new Exception("Program appears to be in infinite loop (exceeded 10000 iterations)");
                    }

                    try
                    {
                        ICommand cmd = commandList[i_cmd];
                        string cmdType = cmd.GetType().Name;

                        // Handle control flow
                        if (cmd is AppIf)
                        {
                            debug.AppendText($"  Line {i_cmd + 1}: Executing '{cmd.GetType().Name}' (iteration {iteration})\r\n");
                            cmd.Execute();
                            i_cmd++;
                        }
                        else if (cmd is AppElse)
                        {
                            debug.AppendText($"  Line {i_cmd + 1}: Executing '{cmd.GetType().Name}' (iteration {iteration})\r\n");
                            cmd.Execute();
                            i_cmd++;
                        }
                        else if (cmd is AppEndIF)
                        {
                            debug.AppendText($"  Line {i_cmd + 1}: Executing '{cmd.GetType().Name}' (iteration {iteration})\r\n");
                            ExecutionStateManager.PopContext();
                            i_cmd++;
                        }
                        else if (cmd is AppWhile)
                        {
                            whileStack.Add(i_cmd);
                            debug.AppendText($"  Line {i_cmd + 1}: Executing 'While' (iteration {iteration})\r\n");
                            cmd.Execute();
                            i_cmd++;
                        }
                        else if (cmd is AppEndWhile)
                        {
                            if (whileStack.Count == 0)
                                throw new Exception("EndWhile without matching While");

                            int whileIndex = whileStack[whileStack.Count - 1];
                            AppWhile whileCmd = (AppWhile)commandList[whileIndex];

                            debug.AppendText($"  Line {i_cmd + 1}: Executing 'EndWhile' (iteration {iteration})\r\n");

                            // Evaluate the while condition again
                            if (EvaluateWhileCondition(whileCmd))
                            {
                                i_cmd = whileIndex + 1; // Go back to after the while statement
                            }
                            else
                            {
                                whileStack.RemoveAt(whileStack.Count - 1);
                                i_cmd++;
                            }
                        }
                        else if (cmd is AppMethod)
                        {
                            // Skip method definitions during execution
                            debug.AppendText($"  Line {i_cmd + 1}: Skipping method definition\r\n");
                            int endMethodIndex = FindMatchingEndMethod(commandList, i_cmd);
                            if (endMethodIndex >= 0)
                            {
                                i_cmd = endMethodIndex + 1;
                            }
                            else
                            {
                                i_cmd++;
                            }
                        }
                        else if (cmd is AppEndMethod)
                        {
                            // Skip end method statements
                            i_cmd++;
                        }
                        else if (cmd is AppCall)
                        {
                            // Handle method call
                            debug.AppendText($"  Line {i_cmd + 1}: Executing 'Call' (iteration {iteration})\r\n");
                            ExecuteMethodCall((AppCall)cmd, commandList);
                            i_cmd++;
                        }
                        else
                        {
                            // Regular command (not control flow)
                            if (!ExecutionStateManager.ShouldSkipExecution())
                            {
                                debug.AppendText($"  Line {i_cmd + 1}: Executing '{cmdType}' (iteration {iteration})\r\n");
                                cmd.Execute();
                            }
                            i_cmd++;
                        }
                    }
                    catch (Exception ex)
                    {
                        debug.AppendText($"  ERROR executing line {i_cmd + 1}: {ex.Message}\r\n");
                        throw;
                    }
                }

                // Update the canvas display
                pictureBoxCanvas.Image = (Bitmap)canvas.getBitmap();

                debug.AppendText("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] === Program Execution Completed Successfully ===\r\n");
            }
            catch (Exception ex)
            {
                debug.AppendText("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] === Program Execution Failed ===\r\n");
                debug.AppendText("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] Error: " + ex.Message + "\r\n");
            }
        }

        private void ExecuteMethodCall(AppCall callCmd, List<ICommand> commandList)
        {
            string methodName = callCmd.GetMethodName();
            string[] arguments = callCmd.GetArguments();

            debug.AppendText($"    Calling method '{methodName}' with {arguments.Length} arguments\r\n");

            // Find the method definition
            int methodIndex = FindMethodDefinition(commandList, methodName);
            if (methodIndex < 0)
            {
                throw new Exception($"Method '{methodName}' is not defined.");
            }

            AppMethod methodDef = (AppMethod)commandList[methodIndex];
            MethodDefinition mDef = methodDef.GetMethodDefinition();

            // Check argument count
            if (arguments.Length != mDef.Parameters.Count)
            {
                throw new Exception($"Method '{methodName}' expects {mDef.Parameters.Count} arguments, but {arguments.Length} were provided.");
            }

            // Save current variable scope
            Dictionary<string, string> savedVariables = new Dictionary<string, string>();
            foreach (var param in mDef.Parameters.Keys)
            {
                try
                {
                    if (Program.VariableExists(param))
                    {
                        string val = Program.GetVarValue(param);
                        savedVariables[param] = val;
                    }
                }
                catch
                {
                    // Variable doesn't exist, that's fine
                }
            }

            // Register parameters as variables
            for (int i = 0; i < arguments.Length; i++)
            {
                string paramName = mDef.Parameters.Keys.ElementAt(i);
                string argValue = arguments[i];

                try
                {
                    // Evaluate argument expression
                    string evaluatedValue = Program.EvaluateExpression(argValue);

                    // Create variable for parameter using AppInt
                    AppInt paramVar = new AppInt();
                    paramVar.Set(Program, $"int {paramName} = {evaluatedValue}");
                    paramVar.Compile();
                    paramVar.Execute();

                    debug.AppendText($"    Parameter {paramName} = {evaluatedValue}\r\n");
                }
                catch (Exception ex)
                {
                    debug.AppendText($"    Error setting parameter {paramName}: {ex.Message}\r\n");
                    throw;
                }
            }

            // Execute method body (lines between method and end method)
            int methodStartIndex = methodIndex + 1;
            int methodEndIndex = FindMatchingEndMethod(commandList, methodIndex);

            debug.AppendText($"    Executing method body (lines {methodStartIndex + 1} to {methodEndIndex}):\r\n");

            for (int i = methodStartIndex; i < methodEndIndex; i++)
            {
                ICommand lineCmd = commandList[i];

                // Skip nested method definitions
                if (lineCmd is AppMethod)
                {
                    int nestedEnd = FindMatchingEndMethod(commandList, i);
                    i = nestedEnd;
                    continue;
                }

                // Execute the command (typically assignments that set the return value)
                try
                {
                    lineCmd.Execute();
                }
                catch (Exception ex)
                {
                    debug.AppendText($"    Error in method body at line {i + 1}: {ex.Message}\r\n");
                    throw;
                }
            }

            debug.AppendText($"    Method '{methodName}' completed\r\n");
        }

        private int FindMethodDefinition(List<ICommand> commandList, string methodName)
        {
            for (int i = 0; i < commandList.Count; i++)
            {
                if (commandList[i] is AppMethod)
                {
                    AppMethod method = (AppMethod)commandList[i];
                    MethodDefinition def = method.GetMethodDefinition();
                    if (def != null && def.MethodName.Equals(methodName, StringComparison.OrdinalIgnoreCase))
                    {
                        return i;
                    }
                }
            }
            return -1;
        }

        private bool EvaluateWhileCondition(AppWhile whileCmd)
        {
            // Use reflection to call the private EvaluateCondition method
            try
            {
                var method = typeof(AppWhile).GetMethod("EvaluateCondition",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
                    null,
                    new[] { typeof(string) },
                    null);

                if (method != null)
                {
                    return (bool)method.Invoke(whileCmd, new object[] { whileCmd.GetCondition() });
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        private int FindMatchingEndMethod(List<ICommand> commandList, int methodIndex)
        {
            int depth = 1;
            for (int i = methodIndex + 1; i < commandList.Count; i++)
            {
                if (commandList[i] is AppMethod)
                    depth++;
                else if (commandList[i] is AppEndMethod)
                {
                    depth--;
                    if (depth == 0)
                        return i;
                }
            }
            return -1;
        }

        private void singlelineKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    ExecuteProgramWithLoops(singleline.Text);
                    singleline.Clear();
                    e.Handled = true;
                }
                catch (Exception ex)
                {
                    debug.AppendText("Error: " + ex.Message + "\r\n");
                }
            }
        }

        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                rtbProgram.Text = System.IO.File.ReadAllText(openFileDialog.FileName);
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                System.IO.File.WriteAllText(saveFileDialog.FileName, rtbProgram.Text);
            }
        }
    }
}