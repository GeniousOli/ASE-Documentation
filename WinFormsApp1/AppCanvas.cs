using BOOSE;
using System;
using System.Drawing;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE canvas interface using GDI+ graphics for drawing operations.
    /// Provides methods for drawing shapes, managing pen and brush properties, and manipulating the drawing surface.
    /// </summary>
    public class AppCanvas : ICanvas
    {
        /// <summary>
        /// The underlying bitmap that stores the canvas drawing surface.
        /// </summary>
        private Bitmap CanvasBitmap;

        /// <summary>
        /// The graphics object used for all drawing operations on the canvas bitmap.
        /// </summary>
        private Graphics g;

        /// <summary>
        /// The current X position of the drawing pen.
        /// </summary>
        private int xPos;

        /// <summary>
        /// The current Y position of the drawing pen.
        /// </summary>
        private int yPos;

        /// <summary>
        /// The pen used for drawing outlines and lines.
        /// </summary>
        private Pen pen;

        /// <summary>
        /// The brush used for filling shapes.
        /// </summary>
        private Brush brush;

        /// <summary>
        /// Gets or sets a value indicating whether shapes should be filled or just outlined.
        /// This is a BOOSE global setting for fill mode.
        /// </summary>
        public bool Fill { get; set; } = false;

        /// <summary>
        /// Initializes a new instance of the AppCanvas class with the specified dimensions.
        /// </summary>
        /// <param name="width">The width of the canvas in pixels.</param>
        /// <param name="height">The height of the canvas in pixels.</param>
        public AppCanvas(int width, int height)
        {
            CanvasBitmap = new Bitmap(width, height);
            g = Graphics.FromImage(CanvasBitmap);
            g.Clear(Color.White);

            xPos = 100;
            yPos = 100;

            pen = new Pen(Color.Black, 2);
            brush = new SolidBrush(Color.Black);
            
        }

        /// <summary>
        /// Gets or sets the current X position of the pen.
        /// </summary>
        public int Xpos { get => xPos; set => xPos = value; }

        /// <summary>
        /// Gets or sets the current Y position of the pen.
        /// </summary>
        public int Ypos { get => yPos; set => yPos = value; }

        /// <summary>
        /// Gets or sets the pen color. Accepts both Color objects and string color names.
        /// BOOSE expects this property to handle both types of color specifications.
        /// </summary>
        public object PenColour
        {
            get => pen.Color;
            set
            {
                if (value is Color c)
                {
                    SetDrawingColor(c);
                }
                else if (value is string name)
                {
                    Color colorFromName = Color.FromName(name);
                    if (colorFromName.IsKnownColor || colorFromName.IsNamedColor)
                        SetDrawingColor(colorFromName);
                }
            }
        }

        /// <summary>
        /// Sets the drawing color for both pen and brush.
        /// </summary>
        /// <param name="c">The color to set.</param>
        private void SetDrawingColor(Color c)
        {
            pen.Color = c;
            brush.Dispose();
            brush = new SolidBrush(c);
        }

        /// <summary>
        /// Gets or sets the width of the pen in pixels.
        /// BOOSE supports the 'penwidth' command to modify this value.
        /// </summary>
        public int PenWidth
        {
            get => (int)pen.Width;
            set => pen.Width = value;
        }

        /// <summary>
        /// Draws or fills a circle at the current pen position with the specified radius.
        /// </summary>
        /// <param name="radius">The radius of the circle in pixels.</param>
        /// <param name="filled">Indicates whether the circle should be filled (true) or just outlined (false).</param>
        public void Circle(int radius, bool filled)
        {
            int d = radius * 2;
            Rectangle r = new Rectangle(xPos - radius, yPos - radius, d, d);

            if (filled || Fill)
                g.FillEllipse(brush, r);
            else
                g.DrawEllipse(pen, r);
        }

        /// <summary>
        /// Clears the canvas by filling it with white color.
        /// </summary>
        public void Clear()
        {
            g.Clear(Color.White);
        }

        /// <summary>
        /// Draws a line from the current pen position to the specified coordinates and updates the pen position.
        /// </summary>
        /// <param name="x">The X coordinate of the destination point.</param>
        /// <param name="y">The Y coordinate of the destination point.</param>
        public void DrawTo(int x, int y)
        {
            g.DrawLine(pen, xPos, yPos, x, y);
            xPos = x;
            yPos = y;
        }

        /// <summary>
        /// Moves the pen to the specified coordinates without drawing a line.
        /// </summary>
        /// <param name="x">The X coordinate to move to.</param>
        /// <param name="y">The Y coordinate to move to.</param>
        public void MoveTo(int x, int y)
        {
            xPos = x;
            yPos = y;
        }

        /// <summary>
        /// Draws or fills a rectangle at the current pen position with the specified dimensions.
        /// </summary>
        /// <param name="width">The width of the rectangle in pixels.</param>
        /// <param name="height">The height of the rectangle in pixels.</param>
        /// <param name="filled">Indicates whether the rectangle should be filled (true) or just outlined (false).</param>
        public void Rect(int width, int height, bool filled)
        {
            Rectangle r = new Rectangle(xPos, yPos, width, height);

            if (filled || Fill)
                g.FillRectangle(brush, r);
            else
                g.DrawRectangle(pen, r);
        }

        /// <summary>
        /// Draws or fills a triangle at the current pen position with the specified dimensions.
        /// The triangle's base is horizontal with the peak pointing upward.
        /// </summary>
        /// <param name="width">The width of the triangle base in pixels.</param>
        /// <param name="height">The height of the triangle in pixels.</param>
        public void Tri(int width, int height)
        {
            Point p1 = new Point(xPos, yPos);
            Point p2 = new Point(xPos + width, yPos);
            Point p3 = new Point(xPos + width / 2, yPos - height);

            Point[] points = { p1, p2, p3 };

            if (Fill)
                g.FillPolygon(brush, points);
            else
                g.DrawPolygon(pen, points);
        }

        /// <summary>
        /// Writes text on the canvas at the current pen position.
        /// </summary>
        /// <param name="text">The text to write on the canvas.</param>
        public void WriteText(string text)
        {
            g.DrawString(text, new Font("Arial", 12), brush, xPos, yPos);
        }

        /// <summary>
        /// Resets the canvas to its initial state.
        /// This moves the pen to the starting position (100, 100) and clears the drawing surface.
        /// BOOSE specification: reset clears the canvas and repositions the pen.
        /// </summary>
        public void Reset()
        {
            xPos = 100;
            yPos = 100;
            g.Clear(Color.White);
        }

        /// <summary>
        /// Resizes the canvas to the specified dimensions.
        /// </summary>
        /// <param name="width">The new width of the canvas in pixels.</param>
        /// <param name="height">The new height of the canvas in pixels.</param>
        public void Set(int width, int height)
        {
            CanvasBitmap = new Bitmap(width, height);
            g = Graphics.FromImage(CanvasBitmap);
            g.Clear(Color.White);
        }

        /// <summary>
        /// Sets the pen color using RGB values.
        /// BOOSE supports the 'colour r g b' command for this operation.
        /// </summary>
        /// <param name="red">The red component (0-255).</param>
        /// <param name="green">The green component (0-255).</param>
        /// <param name="blue">The blue component (0-255).</param>
        public void SetColour(int red, int green, int blue)
        {
            Color c = Color.FromArgb(red, green, blue);
            SetDrawingColor(c);
        }

        /// <summary>
        /// Sets the background color using RGB values.
        /// BOOSE supports the 'bgcolor r g b' command for this operation.
        /// </summary>
        /// <param name="red">The red component (0-255).</param>
        /// <param name="green">The green component (0-255).</param>
        /// <param name="blue">The blue component (0-255).</param>
        public void SetBgColour(int red, int green, int blue)
        {
            g.Clear(Color.FromArgb(red, green, blue));
        }

        /// <summary>
        /// Gets the canvas bitmap for display or export.
        /// </summary>
        /// <returns>The canvas bitmap as an object.</returns>
        public object getBitmap()
        {
            return CanvasBitmap;
        }
    }
}
