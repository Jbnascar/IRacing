using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace Overlay.Core.Tests;

public class CsvFormatTests
{
    [Fact]
    public void RosterCsv_WithBasePoints_Parses()
    {
        string csv = """CarNumber,Name,BasePoints
1,Driver One,2000
5,Driver Five,2000
9,Driver Nine,2010
11,Driver Eleven,1995
""";
        using var sr = new StringReader(csv);
        var rows = ParseRosterCsv(sr).ToList();
        Assert.Equal(4, rows.Count);
        Assert.Equal((1, "Driver One", 2000), rows[0]);
        Assert.Equal((9, "Driver Nine", 2010), rows[2]);
    }

    private static IEnumerable<(int CarNumber, string Name, int BasePoints)> ParseRosterCsv(TextReader reader)
    {
        string? line = reader.ReadLine(); // header
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = SplitCsv(line);
            if (parts.Length < 3) continue;
            int.TryParse(parts[0].Trim(), out var num);
            int.TryParse(parts[2].Trim(), out var basePts);
            yield return (num, parts[1].Trim(), basePts);
        }
    }

    private static string[] SplitCsv(string line)
    {
        var res = new List<string>();
        var cur = new System.Text.StringBuilder();
        bool q = false;
        for (int i=0;i<line.Length;i++)
        {
            char c = line[i];
            if (q)
            {
                if (c=='"')
                {
                    if (i+1<line.Length && line[i+1]=='"'){ cur.Append('"'); i++; }
                    else q=false;
                }
                else cur.Append(c);
            }
            else
            {
                if (c==','){ res.Add(cur.ToString()); cur.Clear(); }
                else if (c=='"') q=true;
                else cur.Append(c);
            }
        }
        res.Add(cur.ToString());
        return res.ToArray();
    }
}