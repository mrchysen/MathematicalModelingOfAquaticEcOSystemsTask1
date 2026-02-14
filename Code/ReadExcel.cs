using ClosedXML.Excel;

namespace Code;

public static class ReadExcelHelper
{
    public static IEnumerable<Data> ReadTemperature(string path)
    { 
        List<Data> data = []; 
        List<float> t = []; 
        List<float> d = [];

        using (var workbook = new XLWorkbook(path))
        {
            // Считываем первый лист
            var worksheet = workbook.Worksheet("1");

            Console.WriteLine("Температура");

            // Температура
            var rowT = worksheet.Range("F83914:AJ83914").Row(1);

            foreach (var cell in rowT.Cells())
            {
                Console.WriteLine(cell.Value);

                t.Add(cell.GetValue<float>());
            }

            Console.WriteLine("Глубина");

            // Глубина
            var rowD = worksheet.Range("F83915:AJ83915").Row(1);

            foreach (var cell in rowD.Cells())
            {
                Console.WriteLine(cell.Value);

                d.Add(cell.GetValue<float>());
            }
        }

        Console.WriteLine("d.Count=" + d.Count);
        Console.WriteLine("t.Count=" + t.Count);

        return d.Zip(t).Select(x => new Data()
        {
            Depth = x.First,
            Temperature = x.Second,
        });
    }

    public static IEnumerable<Data> ReadSalinity(string path)
    {
        List<Data> data = [];
        List<float> d = [];
        List<float> s = [];

        using (var workbook = new XLWorkbook(path))
        {
            var worksheet = workbook.Worksheet("1");

            Console.WriteLine("Глубина");

            // Глубина
            var columnD = worksheet.Range("D1039:D1132").Column(1);

            foreach (var cell in columnD.Cells())
            {
                Console.WriteLine(cell.Value);

                d.Add(cell.GetValue<float>());
            }

            Console.WriteLine("Солёность");

            // Солёность
            var columnS = worksheet.Range("P1039:P1132").Column(1);

            foreach (var cell in columnS.Cells())
            {
                Console.WriteLine(cell.Value);

                s.Add(cell.GetValue<float>());
            }
        }

        Console.WriteLine("d.Count=" + d.Count);
        Console.WriteLine("s.Count=" + s.Count);

        return d.Zip(s).Select(x => new Data()
        {
            Depth = x.First,
            Salinity = x.Second,
        });
    }
}
