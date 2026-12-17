# XamDataChart – ScatterPolygonSeries を利用した任意領域の塗りつぶし

XamDataChart の `ScatterPolygonSeries` で、チャート上の任意の領域を塗りつぶすサンプルです。
2 つの `ScatterPolygonSeries` で上下の領域を塗りつぶし、それぞれの境界線に `ScatterLineSeries` を重ねて、データポイントの位置を見えるようにしています。

詳しい解説は、KB 記事「[XamDataChart – ScatterPolygonSeries を利用した任意領域の塗りつぶし](https://kb.jp.infragistics.com/?p=9766)」を参照してください。

## ポイント

- [MainWindow.xaml](XamDataChart-ScatterPolygonSeries/MainWindow.xaml): 2 つの `ScatterPolygonSeries` と 2 つの `ScatterLineSeries` を、同じ `NumericXAxis` と `NumericYAxis` に載せています。
- [MainWindow.xaml.cs](XamDataChart-ScatterPolygonSeries/MainWindow.xaml.cs): `ChartData` クラスが、塗りつぶし領域を示す点のコレクションと、境界線のデータポイントを用意します。

## 実行方法

Visual Studio でソリューション `XamDataChart-ScatterPolygonSeries.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 で、Infragistics WPF 22.2 のアセンブリ (XamDataChart) を参照します。インストール先の `Program Files (x86)\Infragistics\2022.2\WPF\CLR4.0\Bin` にある DLL を使うため、参照パスは環境に合わせて直してください。作成時点の版のまま保存してあります。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
