using System;
using System.IO;
using System.Linq;
using System.Globalization;
using RTULogScope.ViewModels;
using OxyPlot.Series;
using System.Windows;

static class Program {
  static int fails;
  static void Assert(bool cond,string why) { if(!cond) throw new Exception(why); }
  static string Make(string name, string content) { string full=Path.Combine(AppContext.BaseDirectory,name);File.WriteAllText(full,content);return full; }
  static string Nd(string date,string key,double value) => "{\"timestamp\":\""+date+"\",\"values\":[{\"key\":\""+key+"\",\"value\":"+value.ToString(CultureInfo.InvariantCulture)+",\"unit\":\"V\"}]}\n";
  static void Check(string name,Action body) { int dialogs=MessageBox.Count;try { body(); Assert(MessageBox.Count==dialogs,"unexpected error dialog");Console.WriteLine("PASS "+name); } catch(Exception e) {fails++;Console.WriteLine("FAIL "+name+": "+e.Message);} }
  static void CheckReadFailure(string name,string path) { int dialogs=MessageBox.Count; try { var vm=new GraphViewModel();vm.LoadCsv(path);Assert(MessageBox.Count==dialogs+1,"expected one error dialog");Assert(vm.Measurements.Count==0,"unexpected measurements");Console.WriteLine("PASS "+name); } catch(Exception e) {fails++;Console.WriteLine("FAIL "+name+": "+e.Message);} }
  static void Expect(GraphViewModel vm,string channel,double[] expected) { var item=vm.Measurements.SingleOrDefault(x=>x.Value==channel); Assert(item!=null,"missing column "+channel); item.IsSelected=true;var series=vm.PlotModel.Series.OfType<LineSeries>().Single(x=>x.Title==channel);Assert(series.Points.Select(x=>x.Y).SequenceEqual(expected),"wrong points: "+string.Join(",",series.Points.Select(x=>x.Y))); }
  static int Main() {
    CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("sk-SK");
    string t1="2025-07-04 14:00:00", t2="2025-07-04 14:00:01";
    var csv=Make("plain.csv","timestamp,voltage\n"+t1+",231.5\n"+t2+",232.5\n");
    var nd1=Make("legacy1.csv",Nd(t1,"voltage",231.5));
    var nd2=Make("legacy2.csv",Nd(t2,"current",4.21));
    var ndlater=Make("legacyLater.csv",Nd(t2,"voltage",232.5));
    var ndmissing=Make("null-and-absent.csv",Nd(t1,"voltage",231.5)+"{\"timestamp\":\""+t2+"\",\"values\":[{\"key\":\"current\",\"value\":null}]}\n");
    var ndmixed=Make("evolving.csv","\n"+Nd(t1,"voltage",231.5)+Nd(t2,"current",4.21));
    Check("documented CSV single",()=>{var vm=new GraphViewModel();vm.LoadCsv(csv);Expect(vm,"voltage",new[]{231.5,232.5});});
    Check("NDJSON with CSV extension",()=>{var vm=new GraphViewModel();vm.LoadCsv(nd1);Expect(vm,"voltage",new[]{231.5});});
    Check("two files with distinct measurements",()=>{var vm=new GraphViewModel();vm.LoadMultipleCsvs(new[]{nd2,nd1});Expect(vm,"current",new[]{4.21});Expect(vm,"voltage",new[]{231.5});});
    Check("NDJSON with changing measurements and blank line",()=>{var vm=new GraphViewModel();vm.LoadCsv(ndmixed);Expect(vm,"voltage",new[]{231.5});Expect(vm,"current",new[]{4.21});});
    Check("reverse timestamp order across files",()=>{var vm=new GraphViewModel();vm.LoadMultipleCsvs(new[]{ndlater,nd1});Expect(vm,"voltage",new[]{231.5,232.5});var points=vm.PlotModel.Series.OfType<LineSeries>().Single().Points;Assert(points[0].X==OxyPlot.Axes.DateTimeAxis.ToDouble(DateTime.Parse(t1)) && points[1].X==OxyPlot.Axes.DateTimeAxis.ToDouble(DateTime.Parse(t2)),"timestamps changed");});
    Check("explicit null vs absent measurement",()=>{var vm=new GraphViewModel();vm.LoadCsv(ndmissing);Expect(vm,"voltage",new[]{231.5});Expect(vm,"current",new[]{0.0});});
    Check("mixed actual CSV and NDJSON",()=>{var vm=new GraphViewModel();vm.LoadMultipleCsvs(new[]{csv,nd1,nd2});Expect(vm,"voltage",new[]{231.5,231.5,232.5});Expect(vm,"current",new[]{4.21});});
    CheckReadFailure("missing log reports an error",Path.Combine(AppContext.BaseDirectory,Guid.NewGuid()+".csv"));
    CheckReadFailure("null log path reports an error",null);
    return fails==0?0:1;
  }
}
