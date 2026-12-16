using AdventOfCode.Solvers;
using Microsoft.Z3;

namespace AdventOfCode.Years.Y2026;

public sealed class Day07 : StringSolver
{
    public override object Part1(List<string> input)
    {
        return Solve(input, "SHOVEL");
    }

    public override object Part2(List<string> input)
    {
        return Solve(input, "X");
    }

    private static string Solve(List<string> input, string start)
    {
        // setup Z3 solver
        using var ctx = new Context();
        var solver = ctx.MkSolver();

        foreach (var line in input)
        {
            // add Z3 rules based on the kind of operation
            var words = line.Split(" ");
            var p = words[0];

            var px = ctx.MkRealConst($"{p}_x");
            var py = ctx.MkRealConst($"{p}_y");

            if (words[2] == "at")   // HST is at 16475,15285
            {
                var q = words[3].Split(",");
                var (qx, qy) = (q[0], q[1]);

                solver.Add(ctx.MkEq(px, ctx.MkReal(qx)));
                solver.Add(ctx.MkEq(py, ctx.MkReal(qy)));
            } else if (words[3] == "from")  // GTSN is -314,+85 from NKHC
            {
                var offset = words[2].Split(",");
                var (dx, dy) = (offset[0], offset[1]);

                var q = words[4];
                var qx = ctx.MkRealConst($"{q}_x");
                var qy = ctx.MkRealConst($"{q}_y");

                solver.Add(ctx.MkEq(px, ctx.MkAdd(qx, ctx.MkReal(dx))));
                solver.Add(ctx.MkEq(py, ctx.MkAdd(qy, ctx.MkReal(dy))));
            } else    // TPFMPK is between TKGD and QBF
            {
                var q = words[3];
                var qx = ctx.MkRealConst($"{q}_x");
                var qy = ctx.MkRealConst($"{q}_y");

                var r = words[5];
                var rx = ctx.MkRealConst($"{r}_x");
                var ry = ctx.MkRealConst($"{r}_y");

                solver.Add(ctx.MkEq(
                    px,
                    ctx.MkDiv(
                        ctx.MkAdd(qx, rx),
                        ctx.MkReal(2))));
                
                solver.Add(ctx.MkEq(
                    py,
                    ctx.MkDiv(
                        ctx.MkAdd(qy, ry),
                        ctx.MkReal(2))));
            }
        }

        var startX = ctx.MkRealConst($"{start}_x");
        var startY = ctx.MkRealConst($"{start}_y");

        solver.Check();
        var model = solver.Model;

        var x = model.Evaluate(startX);
        var y = model.Evaluate(startY);

        return $"{x},{y}";
    }
}