using System.IO.Compression;
using System.Xml;
using System.Xml.Linq;
namespace Comedores.Web;
public static class ReportExcel {
 public static byte[] Build(IEnumerable<Consumption> consumptions,bool summary,DateOnly? from=null,DateOnly? to=null)=>summary?ReportWorkbook.Build(consumptions,from,to):BuildDetail(consumptions,false);
 private static byte[] BuildDetail(IEnumerable<Consumption> consumptions,bool summary){
  var rows=ReportCsv.Rows(consumptions,summary);using var stream=new MemoryStream();
  using(var zip=new ZipArchive(stream,ZipArchiveMode.Create,true)){
   void Part(string path,XElement xml){using var file=zip.CreateEntry(path).Open();new XDocument(new XDeclaration("1.0","utf-8",null),xml).Save(file);}
   XNamespace ct="http://schemas.openxmlformats.org/package/2006/content-types",rel="http://schemas.openxmlformats.org/package/2006/relationships",sheet="http://schemas.openxmlformats.org/spreadsheetml/2006/main",r="http://schemas.openxmlformats.org/officeDocument/2006/relationships";
   Part("[Content_Types].xml",new XElement(ct+"Types",new XElement(ct+"Default",new XAttribute("Extension","rels"),new XAttribute("ContentType","application/vnd.openxmlformats-package.relationships+xml")),new XElement(ct+"Default",new XAttribute("Extension","xml"),new XAttribute("ContentType","application/xml")),new XElement(ct+"Override",new XAttribute("PartName","/xl/workbook.xml"),new XAttribute("ContentType","application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml")),new XElement(ct+"Override",new XAttribute("PartName","/xl/worksheets/sheet1.xml"),new XAttribute("ContentType","application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"))));
   XElement Relation(string id,string type,string target)=>new(rel+"Relationship",new XAttribute("Id",id),new XAttribute("Type",r.NamespaceName+"/"+type),new XAttribute("Target",target));
   Part("_rels/.rels",new XElement(rel+"Relationships",Relation("rId1","officeDocument","xl/workbook.xml")));
   Part("xl/workbook.xml",new XElement(sheet+"workbook",new XElement(sheet+"sheets",new XElement(sheet+"sheet",new XAttribute("name",summary?"Resumen":"Detalle"),new XAttribute("sheetId",1),new XAttribute(r+"id","rId1")))));
   Part("xl/_rels/workbook.xml.rels",new XElement(rel+"Relationships",Relation("rId1","worksheet","worksheets/sheet1.xml")));
   string Column(int index){var name="";for(var n=index+1;n>0;n=(n-1)/26)name=(char)('A'+(n-1)%26)+name;return name;}
   var numericHeaders=new[]{"Desayunos","Comidas","Cenas","Adicionales","Servicios para llevar","Número del día"};
   XElement Cell(int row,int col,string text){
    var cell=new XElement(sheet+"c",new XAttribute("r",Column(col)+(row+1)));
    if(row>0&&numericHeaders.Contains(rows[0][col])&&int.TryParse(text,out var number))cell.Add(new XElement(sheet+"v",number));
    else cell.Add(new XAttribute("t","inlineStr"),new XElement(sheet+"is",new XElement(sheet+"t",new XAttribute(XNamespace.Xml+"space","preserve"),new string(text.Where(XmlConvert.IsXmlChar).ToArray()))));
    return cell;
   }
   var data=new XElement(sheet+"sheetData",rows.Select((row,i)=>new XElement(sheet+"row",new XAttribute("r",i+1),row.Select((text,j)=>Cell(i,j,text)))));
   Part("xl/worksheets/sheet1.xml",new XElement(sheet+"worksheet",new XElement(sheet+"sheetViews",new XElement(sheet+"sheetView",new XAttribute("workbookViewId",0),new XElement(sheet+"pane",new XAttribute("ySplit",1),new XAttribute("topLeftCell","A2"),new XAttribute("activePane","bottomLeft"),new XAttribute("state","frozen")))),new XElement(sheet+"cols",rows[0].Select((header,i)=>new XElement(sheet+"col",new XAttribute("min",i+1),new XAttribute("max",i+1),new XAttribute("width",header.Contains("Nombre")||header=="Puesto"?36:24),new XAttribute("customWidth",1)))),data,new XElement(sheet+"autoFilter",new XAttribute("ref",$"A1:{Column(rows[0].Length-1)}{rows.Count}"))));
  }
  return stream.ToArray();
 }
}
