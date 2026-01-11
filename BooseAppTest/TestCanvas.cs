using BOOSE;

namespace BooseappTests
{
    /// <summary>
    /// Fake canvas used for unit testing drawing commands.
    /// Records drawing calls without rendering anything.
    /// </summary>
    public class TestCanvas : Canvas
    {
        public bool CircleCalled { get; private set; }
        public int LastRadius { get; private set; }
        public bool LastFilled { get; private set; }

        public void Circle(int radius, bool filled)
        {
            CircleCalled = true;
            LastRadius = radius;
            LastFilled = filled;
        }

        // ---- No-op implementations for unused methods ----
        public void Clear() { }
        public void Reset() { }
        public void MoveTo(int x, int y) { }
        public void DrawTo(int x, int y) { }
        public void Rect(int width, int height, bool filled) { }
        public void SetColour(int r, int g, int b) { }
        public void SetPenSize(int size) { }
    }
}
