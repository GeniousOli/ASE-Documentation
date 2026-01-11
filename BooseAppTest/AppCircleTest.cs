using Microsoft.VisualStudio.TestTools.UnitTesting;
using Booseapp;
using BOOSE;

namespace BooseappTests
{
    [TestClass]
    public class AppCircleTests
    {
        private StoredProgram program;
        private TestCanvas canvas;

        [TestInitialize]
        public void Setup()
        {
            canvas = new TestCanvas();
            program = new StoredProgram(canvas);
        }

        // -----------------------------
        // SUCCESS CASES
        // -----------------------------

        [TestMethod]
        public void Circle_WithLiteralRadius_DrawsCircle()
        {
            var circle = new AppCircle(canvas);
            circle.Set(program, "50");
            circle.Compile();
            circle.Execute();

            Assert.IsTrue(canvas.CircleCalled);
            Assert.AreEqual(50, canvas.LastRadius);
            Assert.IsFalse(canvas.LastFilled);
        }

        [TestMethod]
        public void Circle_WithVariableRadius_DrawsCircle()
        {
            // Define variable
            var intCmd = new AppInt();
            intCmd.Set(program, "r = 30");
            intCmd.Execute();

            var circle = new AppCircle(canvas);
            circle.Set(program, "r");
            circle.Execute();

            Assert.IsTrue(canvas.CircleCalled);
            Assert.AreEqual(30, canvas.LastRadius);
        }

        // -----------------------------
        // ERROR HANDLING
        // -----------------------------

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Circle_MissingParameter_ThrowsException()
        {
            var circle = new AppCircle(canvas);
            circle.Set(program, "");
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Circle_TooManyParameters_ThrowsException()
        {
            var circle = new AppCircle(canvas);
            circle.Set(program, "10 20");
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Circle_NegativeRadius_ThrowsException()
        {
            var circle = new AppCircle(canvas);
            circle.Set(program, "-10");
            circle.Execute();
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Circle_ZeroRadius_ThrowsException()
        {
            var circle = new AppCircle(canvas);
            circle.Set(program, "0");
            circle.Execute();
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Circle_InvalidVariable_ThrowsException()
        {
            var circle = new AppCircle(canvas);
            circle.Set(program, "unknownVar");
            circle.Execute();
        }
    }
}
