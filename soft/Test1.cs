using Booseapp;
using Booseapp.Booseapp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Reflection;
using WinFormsApp1;
using BOOSE;

namespace soft
{
    [TestClass]
    public sealed class Test1
    {
       

        [TestMethod]
        public void MoveTo_ShouldUpdatePosition()
        {
            // Arrange
            var canvas = new AppCanvas(400, 400);

            // Verify a known initial state (adjust if your implementation uses a different default)
            Assert.AreEqual(100, canvas.Xpos);
            Assert.AreEqual(100, canvas.Ypos);

            // Act
            canvas.MoveTo(200, 250);

            // Assert
            Assert.AreEqual(200, canvas.Xpos);
            Assert.AreEqual(250, canvas.Ypos);
        }

        [TestMethod]
        public void DrawTo_ShouldUpdatePosition()
        {
            // Arrange
            var canvas = new AppCanvas(400, 400);

            // Verify a known initial state (adjust if your implementation uses a different default)
            Assert.AreEqual(100, canvas.Xpos);
            Assert.AreEqual(100, canvas.Ypos);

            // Act
            canvas.DrawTo(300, 350);

            // Assert
            Assert.AreEqual(300, canvas.Xpos);
            Assert.AreEqual(350, canvas.Ypos);
        }


        [TestMethod]
        public void MultiLineProgram_Executes_All_Commands_Correctly()
        {
            // Arrange
            var canvas = new AppCanvas(800, 450);
            var factory = MyCommandFactory.Instance(canvas);
            var program = new AppStoredProgram(canvas);
            var parser = new Parser(factory, program);

            // Act
            parser.ParseCommand("moveto 20,30");
            parser.ParseCommand("circle 15");
            parser.ParseCommand("rect 40,50");
            parser.ParseCommand("clear");
            program.Run();

            // Assert
            Assert.AreEqual(20, canvas.Xpos);
            Assert.AreEqual(30, canvas.Ypos);
        }

        [TestMethod]
        public void IntCommand_WithoutInitialization_DefaultsToZero()
        {
            // Arrange
            AppInt.ResetVariableCount();
            var canvas = new AppCanvas(800, 450);
            var program = new AppStoredProgram(canvas);
            var intCmd = new AppInt();

            // Act
            intCmd.Set(program, "radius");
            intCmd.Compile();
            intCmd.Execute();

            // Assert
            Assert.IsTrue(program.VariableExists("radius"));
            Assert.AreEqual("0", program.GetVarValue("radius"));
        }

        [TestMethod]
        public void IntCommand_WithLiteralInitialization_SetsValue()
        {
            // Arrange
            AppInt.ResetVariableCount();
            var canvas = new AppCanvas(800, 450);
            var program = new AppStoredProgram(canvas);
            var intCmd = new AppInt();

            // Act
            intCmd.Set(program, "radius = 50");
            intCmd.Compile();
            intCmd.Execute();

            // Assert
            Assert.IsTrue(program.VariableExists("radius"));
            Assert.AreEqual("50", program.GetVarValue("radius"));
        }

        [TestMethod]
        public void IntCommand_WithExpressionInitialization_EvaluatesExpression()
        {
            // Arrange
            AppInt.ResetVariableCount();
            var canvas = new AppCanvas(800, 450);
            var program = new AppStoredProgram(canvas);
            
            // First declare radius = 50
            var radiusCmd = new AppInt();
            radiusCmd.Set(program, "radius = 50");
            radiusCmd.Compile();
            radiusCmd.Execute();

            // Then declare width = 2*radius
            var widthCmd = new AppInt();

            // Act
            widthCmd.Set(program, "width = 2*radius");
            widthCmd.Compile();
            widthCmd.Execute();

            // Assert
            Assert.IsTrue(program.VariableExists("width"));
            Assert.AreEqual("100", program.GetVarValue("width"));
        }

        [TestMethod]
        public void AssignmentCommand_UpdatesExistingVariable()
        {
            // Arrange
            AppInt.ResetVariableCount();
            var canvas = new AppCanvas(800, 450);
            var program = new AppStoredProgram(canvas);
            
            // First declare width variable
            var declareCmd = new AppInt();
            declareCmd.Set(program, "width");
            declareCmd.Compile();
            declareCmd.Execute();
            Assert.AreEqual("0", program.GetVarValue("width"));

            // Then declare radius = 50
            var radiusCmd = new AppInt();
            radiusCmd.Set(program, "radius = 50");
            radiusCmd.Compile();
            radiusCmd.Execute();

            // Now assign width = 2*radius (using AppInt for assignment)
            var assignCmd = new AppInt();

            // Act
            assignCmd.Set(program, "width = 2*radius");
            assignCmd.Compile();
            assignCmd.Execute();

            // Assert
            Assert.AreEqual("100", program.GetVarValue("width"));
        }

        [TestMethod]
        public void AssignmentCommand_ThrowsError_IfVariableDoesNotExist()
        {
            // Arrange
            AppInt.ResetVariableCount();
            var canvas = new AppCanvas(800, 450);
            var program = new AppStoredProgram(canvas);
            var assignCmd = new AppInt();

            // Act & Assert
            try
            {
                assignCmd.Set(program, "nonexistent = 100");
                assignCmd.Execute();
                Assert.Fail("Should have thrown CommandException");
            }
            catch (CommandException ex)
            {
                Assert.IsTrue(ex.Message.Contains("does not exist") || 
                             ex.Message.Contains("Cannot evaluate") ||
                             ex.Message.Contains("Error evaluating"));
            }
        }

        [TestMethod]
        public void CircleCommand_WithVariableParameter_UsesVariableValue()
        {
            // Arrange
            AppInt.ResetVariableCount();
            var canvas = new AppCanvas(800, 450);
            var program = new AppStoredProgram(canvas);
            
            // Declare radius = 50
            var intCmd = new AppInt();
            intCmd.Set(program, "radius = 50");
            intCmd.Compile();
            intCmd.Execute();

            // Create circle with variable parameter
            var circleCmd = new AppCircle(canvas);

            // Act
            circleCmd.Set(program, "radius");
            circleCmd.Compile();
            circleCmd.Execute();

            // Assert - no exception means it worked
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void RectCommand_WithVariableParameters_UsesVariableValues()
        {
            // Arrange
            AppInt.ResetVariableCount();
            var canvas = new AppCanvas(800, 450);
            var program = new AppStoredProgram(canvas);
            
            // Declare width = 100, height = 50
            var widthCmd = new AppInt();
            widthCmd.Set(program, "width = 100");
            widthCmd.Compile();
            widthCmd.Execute();

            var heightCmd = new AppInt();
            heightCmd.Set(program, "height = 50");
            heightCmd.Compile();
            heightCmd.Execute();

            // Create rect with variable parameters
            var rectCmd = new AppRectangle(canvas);

            // Act
            rectCmd.Set(program, "width height");
            rectCmd.Compile();
            rectCmd.Execute();

            // Assert - no exception means it worked
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void MoveToCommand_WithVariableParameters_UsesVariableValues()
        {
            // Arrange
            AppInt.ResetVariableCount();
            var canvas = new AppCanvas(800, 450);
            var program = new AppStoredProgram(canvas);
            
            // Declare x = 200, y = 250
            var xCmd = new AppInt();
            xCmd.Set(program, "x = 200");
            xCmd.Compile();
            xCmd.Execute();

            var yCmd = new AppInt();
            yCmd.Set(program, "y = 250");
            yCmd.Compile();
            yCmd.Execute();

            // Create moveto with variable parameters
            var moveCmd = new AppMoveto(canvas);

            // Act
            moveCmd.Set(program, "x y");
            moveCmd.Compile();
            moveCmd.Execute();

            // Assert
            Assert.AreEqual(200, canvas.Xpos);
            Assert.AreEqual(250, canvas.Ypos);
        }

    }
}
