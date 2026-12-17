using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace XamDataChart_ScatterPolygonSeries
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            this.DataContext = new ChartData();
        }
    }

    public class ChartData 
    {
        public List<Node> Nodes1 { get; set; } = new List<Node>();
        public List<Node> Nodes2 { get; set; } = new List<Node>();
        public List<ScatterDataPoint> SolidLine1 { get; set; } = new List<ScatterDataPoint>();
        public List<ScatterDataPoint> SolidLine2 { get; set; } = new List<ScatterDataPoint>();

        public ChartData()
        {
            #region 塗りつぶし領域のデータ
            var pList1 = new List<List<Point>>();
            pList1.Add(new List<Point>()
            {
                // ScatterPolygonSeries の領域を示すポイントコレクション
                new Point(0, 0),
                new Point(0, 8),
                new Point(16, 8),
                new Point(12, 7),
                new Point(8, 6),
                new Point(4, 2),
            });
            this.Nodes1.Add(new Node() { Points = pList1});

            var pList2 = new List<List<Point>>();
            pList2.Add(new List<Point>()
            {
                // ScatterPolygonSeries の領域を示すポイントコレクション
                new Point(0, -4),
                new Point(4, -2),
                new Point(8, 1),
                new Point(12, 1),
                new Point(16, 2),
                new Point(16, -4),

            });
            this.Nodes2.Add(new Node() { Points = pList2 });
            #endregion

            #region 塗りつぶし領域の境界線のデータ
            this.SolidLine1.Add(new ScatterDataPoint() { X = 0, Y = 0 });
            this.SolidLine1.Add(new ScatterDataPoint() { X = 4, Y = 2 });
            this.SolidLine1.Add(new ScatterDataPoint() { X = 8, Y = 6 });
            this.SolidLine1.Add(new ScatterDataPoint() { X = 12, Y = 7 });
            this.SolidLine1.Add(new ScatterDataPoint() { X = 16, Y = 8 });

            this.SolidLine2.Add(new ScatterDataPoint() { X = 0, Y = -4 });
            this.SolidLine2.Add(new ScatterDataPoint() { X = 4, Y = -2 });
            this.SolidLine2.Add(new ScatterDataPoint() { X = 8, Y = 1 });
            this.SolidLine2.Add(new ScatterDataPoint() { X = 12, Y = 1 });
            this.SolidLine2.Add(new ScatterDataPoint() { X = 16, Y = 2 });
            #endregion
        }
    }

    public class Node
    {
        public List<List<Point>> Points { get; set; }
    }

    public class ScatterDataPoint
    {
        public double X { get; set; }
        public double Y { get; set; }
    }
}
