using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SICAR_DiagAddOn.Core;

namespace SICAR_DiagAddOn.Forms
{
    /// <summary>
    /// Custom GDI+ Siemens KOP / LAD Diagnostic Renderer (Screen 6: "LAD diagnosis").
    /// Renders green (#00FF00) energized rails and satisfied contacts (-||-, -|/|-),
    /// bright-red (#E52515) filled boxes around missing conditions, and right-aligned output coils -( )-.
    /// </summary>
    public sealed class LadNetworkCanvas : Control
    {
        private static readonly Color BgGray = Color.FromArgb(148, 148, 148);
        private static readonly Color EnergizedGreen = Color.FromArgb(0, 255, 0);
        private static readonly Color MissingRed = Color.FromArgb(229, 37, 21);
        private static readonly Color InactiveCoilBlue = Color.FromArgb(32, 60, 216);

        private List<EvaluatedConditionLine> _lines = new List<EvaluatedConditionLine>();
        private readonly List<(Rectangle Rect, EvaluatedConditionLine Line)> _hitBoxes = new List<(Rectangle, EvaluatedConditionLine)>();
        private int _selectedIndex = -1;

        public bool DisplaySymbolic { get; set; } = true;
        public bool DisplayWithoutDb { get; set; } = false;
        public event Action<EvaluatedConditionLine> ConditionSelected;
        public event Action<EvaluatedConditionLine> ConditionToggled;

        public LadNetworkCanvas()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = BgGray;
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        }

        public void SetEvaluatedLines(List<EvaluatedConditionLine> lines)
        {
            _lines = lines ?? new List<EvaluatedConditionLine>();
            _selectedIndex = _lines.FindIndex(l => !l.IsOutputAssignment && l.IsMissingCondition);
            if (_selectedIndex < 0 && _lines.Count > 0) _selectedIndex = 0;
            Invalidate();
            if (_selectedIndex >= 0 && _selectedIndex < _lines.Count)
                ConditionSelected?.Invoke(_lines[_selectedIndex]);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            for (int i = 0; i < _hitBoxes.Count; i++)
            {
                if (_hitBoxes[i].Rect.Contains(e.Location))
                {
                    _selectedIndex = _lines.IndexOf(_hitBoxes[i].Line);
                    Invalidate();
                    ConditionSelected?.Invoke(_hitBoxes[i].Line);
                    if (e.Clicks >= 2 && !_hitBoxes[i].Line.IsOutputAssignment)
                        ConditionToggled?.Invoke(_hitBoxes[i].Line);
                    break;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BgGray);
            _hitBoxes.Clear();

            if (_lines == null || _lines.Count == 0)
            {
                using (var br = new SolidBrush(Color.FromArgb(45, 45, 45)))
                    g.DrawString("No boolean LAD contacts in selected network.", Font, br, 24, 24);
                return;
            }

            // Partition condition lines into rungs ending at output assignments (=, S, R)
            var rungs = new List<(List<EvaluatedConditionLine> Contacts, List<EvaluatedConditionLine> Coils)>();
            var curContacts = new List<EvaluatedConditionLine>();
            var curCoils = new List<EvaluatedConditionLine>();

            foreach (var line in _lines)
            {
                if (line.IsOutputAssignment)
                {
                    curCoils.Add(line);
                }
                else
                {
                    if (curCoils.Count > 0)
                    {
                        rungs.Add((curContacts, curCoils));
                        curContacts = new List<EvaluatedConditionLine>();
                        curCoils = new List<EvaluatedConditionLine>();
                    }
                    curContacts.Add(line);
                }
            }
            if (curContacts.Count > 0 || curCoils.Count > 0)
                rungs.Add((curContacts, curCoils));

            int railX = 24;
            int rightCoilX = Math.Max(railX + 360, Width - 210);
            int curY = 44;

            using (var greenRailPen = new Pen(EnergizedGreen, 3f))
            using (var greenWirePen = new Pen(EnergizedGreen, 2f))
            using (var darkWirePen = new Pen(Color.FromArgb(55, 55, 55), 2f))
            using (var blueCoilPen = new Pen(InactiveCoilBlue, 2.2f))
            using (var whitePen = new Pen(Color.White, 2f))
            using (var selPen = new Pen(Color.Yellow, 2f) { DashStyle = DashStyle.Dash })
            using (var tagFont = new Font("Segoe UI", 8.2F, FontStyle.Bold))
            {
                int startRailY = 18;

                foreach (var rung in rungs)
                {
                    // Group contacts into series columns where OR ("O"/"ON") stacks vertically in the same column
                    var columns = new List<List<EvaluatedConditionLine>>();
                    foreach (var c in rung.Contacts)
                    {
                        if ((c.Operation == "O" || c.Operation == "ON") && columns.Count > 0 && columns[columns.Count - 1].Count < 4)
                        {
                            columns[columns.Count - 1].Add(c);
                        }
                        else
                        {
                            columns.Add(new List<EvaluatedConditionLine> { c });
                        }
                    }

                    // Wrap columns if more than 4 series contacts
                    int maxColsPerRow = Math.Max(2, (rightCoilX - railX - 40) / 172);
                    int colW = 168;
                    int rowSpacing = 74;

                    int maxParallel = columns.Count > 0 ? columns.Max(c => c.Count) : 1;
                    int wrappedRows = columns.Count > 0 ? ((columns.Count - 1) / maxColsPerRow) + 1 : 1;

                    bool upstreamEnergized = true;
                    for (int colIdx = 0; colIdx < columns.Count; colIdx++)
                    {
                        int wrapRow = colIdx / maxColsPerRow;
                        int colInRow = colIdx % maxColsPerRow;
                        int baseX = railX + 18 + colInRow * colW;
                        int baseY = curY + wrapRow * (maxParallel * rowSpacing);

                        var branchList = columns[colIdx];
                        bool anyBranchSatisfied = branchList.Any(b => b.LineSatisfied);

                        // Connect from power rail or previous contact
                        Pen inPen = upstreamEnergized ? greenWirePen : darkWirePen;
                        if (colInRow == 0)
                            g.DrawLine(inPen, railX, baseY, baseX, baseY);

                        if (branchList.Count > 1)
                        {
                            int lastBranchY = baseY + (branchList.Count - 1) * rowSpacing;
                            g.DrawLine(inPen, baseX, baseY, baseX, lastBranchY);
                            Pen mergePen = (upstreamEnergized && anyBranchSatisfied) ? greenWirePen : darkWirePen;
                            g.DrawLine(mergePen, baseX + colW - 14, baseY, baseX + colW - 14, lastBranchY);
                        }

                        for (int bIdx = 0; bIdx < branchList.Count; bIdx++)
                        {
                            var cond = branchList[bIdx];
                            int cy = baseY + bIdx * rowSpacing;
                            Rectangle boxRect = new Rectangle(baseX + 6, cy - 26, colW - 26, 44);
                            _hitBoxes.Add((boxRect, cond));

                            bool isNeg = cond.Operation == "AN" || cond.Operation == "UN" || cond.Operation == "ON";
                            string label = cond.FormatOperand(DisplaySymbolic, DisplayWithoutDb);
                            if (label.Length > 23) label = label.Substring(0, 22) + "…";

                            if (cond.IsMissingCondition)
                            {
                                using (var redBr = new SolidBrush(MissingRed))
                                    g.FillRectangle(redBr, boxRect);

                                // Contact graphic inside red box (white)
                                int midX = boxRect.Left + boxRect.Width / 2;
                                g.DrawLine(whitePen, boxRect.Left, cy, midX - 8, cy);
                                g.DrawLine(whitePen, midX + 8, cy, boxRect.Right, cy);
                                g.DrawLine(whitePen, midX - 8, cy - 9, midX - 8, cy + 9);
                                g.DrawLine(whitePen, midX + 8, cy - 9, midX + 8, cy + 9);
                                if (isNeg)
                                    g.DrawLine(whitePen, midX - 6, cy + 8, midX + 6, cy - 8);

                                g.DrawString(label, tagFont, Brushes.White, boxRect.Left + 4, boxRect.Top + 2);
                            }
                            else
                            {
                                Pen cPen = cond.LineSatisfied ? greenWirePen : darkWirePen;
                                int midX = boxRect.Left + boxRect.Width / 2;
                                g.DrawLine(cPen, baseX, cy, midX - 8, cy);
                                g.DrawLine(cPen, midX + 8, cy, baseX + colW - 14, cy);
                                g.DrawLine(cPen, midX - 8, cy - 10, midX - 8, cy + 10);
                                g.DrawLine(cPen, midX + 8, cy - 10, midX + 8, cy + 10);
                                if (isNeg)
                                    g.DrawLine(cPen, midX - 6, cy + 9, midX + 6, cy - 9);

                                using (var txtBr = new SolidBrush(Color.FromArgb(25, 25, 25)))
                                    g.DrawString(label, tagFont, txtBr, boxRect.Left + 2, boxRect.Top + 2);
                            }

                            if (_lines.IndexOf(cond) == _selectedIndex)
                                g.DrawRectangle(selPen, boxRect);

                            // Outgoing wire segment
                            Pen outSegPen = (upstreamEnergized && cond.LineSatisfied) ? greenWirePen : darkWirePen;
                            g.DrawLine(outSegPen, boxRect.Right, cy, baseX + colW, cy);
                        }

                        upstreamEnergized = upstreamEnergized && anyBranchSatisfied;
                    }

                    // Draw horizontal wire into coils on the right
                    int lastWrapRow = Math.Max(0, wrappedRows - 1);
                    int lastColInRow = columns.Count > 0 ? ((columns.Count - 1) % maxColsPerRow) + 1 : 0;
                    int wireStartX = railX + 18 + lastColInRow * colW;
                    int coilBaseY = curY + lastWrapRow * (maxParallel * rowSpacing);
                    Pen rungOutPen = upstreamEnergized ? greenWirePen : blueCoilPen;
                    if (wireStartX < rightCoilX)
                        g.DrawLine(rungOutPen, wireStartX - 14, coilBaseY, rightCoilX, coilBaseY);

                    // Draw output coils -( )-
                    for (int cIdx = 0; cIdx < rung.Coils.Count; cIdx++)
                    {
                        var coil = rung.Coils[cIdx];
                        int cy = coilBaseY + cIdx * 52;
                        if (cIdx > 0)
                        {
                            g.DrawLine(rungOutPen, rightCoilX - 16, coilBaseY, rightCoilX - 16, cy);
                            g.DrawLine(rungOutPen, rightCoilX - 16, cy, rightCoilX, cy);
                        }

                        Pen cp = coil.CurrentRlo ? greenWirePen : blueCoilPen;
                        Brush tb = coil.CurrentRlo ? Brushes.Lime : new SolidBrush(Color.FromArgb(20, 35, 130));
                        Rectangle coilRect = new Rectangle(rightCoilX, cy - 22, 185, 38);
                        _hitBoxes.Add((coilRect, coil));

                        g.DrawLine(cp, rightCoilX, cy, rightCoilX + 18, cy);
                        g.DrawArc(cp, rightCoilX + 18, cy - 10, 10, 20, 95, 170);
                        g.DrawArc(cp, rightCoilX + 34, cy - 10, 10, 20, 275, 170);
                        g.DrawLine(cp, rightCoilX + 44, cy, rightCoilX + 68, cy);

                        if (coil.Operation == "S" || coil.Operation == "R")
                            g.DrawString(coil.Operation, tagFont, tb, rightCoilX + 26, cy - 7);

                        string cLabel = coil.FormatOperand(DisplaySymbolic, DisplayWithoutDb);
                        g.DrawString(cLabel, tagFont, Brushes.Black, rightCoilX + 2, cy - 25);

                        if (_lines.IndexOf(coil) == _selectedIndex)
                            g.DrawRectangle(selPen, coilRect);
                    }

                    int rungHeight = Math.Max(wrappedRows * maxParallel * rowSpacing, Math.Max(1, rung.Coils.Count) * 56) + 22;
                    curY += rungHeight;
                }

                g.DrawLine(greenRailPen, railX, startRailY, railX, Math.Max(Height - 16, curY));
            }
        }
    }
}
