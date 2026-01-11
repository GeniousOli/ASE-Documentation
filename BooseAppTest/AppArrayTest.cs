using Microsoft.VisualStudio.TestTools.UnitTesting;
using Booseapp;
using BOOSE;

namespace BooseappTests
{
    [TestClass]
    public class AppArrayTests
    {
        private StoredProgram program;

        [TestInitialize]
        public void Setup()
        {
            program = new StoredProgram(new Canvas());
            AppArray.ResetArrayCount();
        }

        // -----------------------------
        // INT ARRAY TESTS
        // -----------------------------

        [TestMethod]
        public void Create_IntArray_1D_Success()
        {
            var arrayCmd = new AppArray();
            arrayCmd.Set(program, "int myArray 5");
            arrayCmd.Compile();
            arrayCmd.Execute();

            Assert.IsTrue(AppArray.ArrayExists("myArray", false));

            AppArray.SetIntArray("myArray", 42, 0, 0);
            int value = AppArray.GetIntArray("myArray", 0, 0);

            Assert.AreEqual(42, value);
        }

        [TestMethod]
        public void Create_IntArray_2D_Success()
        {
            var arrayCmd = new AppArray();
            arrayCmd.Set(program, "int grid 3 4");
            arrayCmd.Compile();
            arrayCmd.Execute();

            Assert.IsTrue(AppArray.ArrayExists("grid", false));

            AppArray.SetIntArray("grid", 99, 2, 3);
            int value = AppArray.GetIntArray("grid", 2, 3);

            Assert.AreEqual(99, value);
        }

        // -----------------------------
        // REAL ARRAY TESTS
        // -----------------------------

        [TestMethod]
        public void Create_RealArray_1D_Success()
        {
            var arrayCmd = new AppArray();
            arrayCmd.Set(program, "real prices 4");
            arrayCmd.Compile();
            arrayCmd.Execute();

            Assert.IsTrue(AppArray.ArrayExists("prices", true));

            AppArray.SetRealArray("prices", 19.99, 0, 0);
            double value = AppArray.GetRealArray("prices", 0, 0);

            Assert.AreEqual(19.99, value, 0.0001);
        }

        [TestMethod]
        public void Create_RealArray_2D_Success()
        {
            var arrayCmd = new AppArray();
            arrayCmd.Set(program, "real matrix 2 2");
            arrayCmd.Compile();
            arrayCmd.Execute();

            AppArray.SetRealArray("matrix", 3.14, 1, 1);
            double value = AppArray.GetRealArray("matrix", 1, 1);

            Assert.AreEqual(3.14, value, 0.0001);
        }

        // -----------------------------
        // DIMENSION TESTS
        // -----------------------------

        [TestMethod]
        public void Array_Dimensions_Correct()
        {
            var arrayCmd = new AppArray();
            arrayCmd.Set(program, "int data 6 7");
            arrayCmd.Compile();
            arrayCmd.Execute();

            bool exists = AppArray.GetArrayDimensions("data", out int rows, out int cols);

            Assert.IsTrue(exists);
            Assert.AreEqual(6, rows);
            Assert.AreEqual(7, cols);
        }

        // -----------------------------
        // ERROR HANDLING TESTS
        // -----------------------------

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Invalid_ArrayType_ThrowsException()
        {
            var arrayCmd = new AppArray();
            arrayCmd.Set(program, "string badArray 5");
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Missing_Parameters_ThrowsException()
        {
            var arrayCmd = new AppArray();
            arrayCmd.Set(program, "int");
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Access_Nonexistent_Array_ThrowsException()
        {
            AppArray.GetIntArray("ghost", 0, 0);
        }
    }
}
