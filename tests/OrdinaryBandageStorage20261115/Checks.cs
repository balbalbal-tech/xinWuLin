using System;using System.IO;
internal static class Checks {
static void Check(bool ok,string code){if(!ok)throw new Exception(code);}
static void Reject(Action a,string code){try{a();}catch(InvalidDataException){return;}throw new Exception(code);}
static (StoredAdventurePlayer,StoredAdventureItem) Make(){var p=new StoredAdventurePlayer();var i=new StoredAdventureItem();p.Inventory.Items.Add(11,i);p.OrdinaryCrafting!.Receipts.Add(new());return(p,i);}
static void Main(){
var(p,i)=Make();Check(!StoragePolicyCuts.BeforeAdmitted(p,i)&&StoragePolicyCuts.Admitted(p,i),"old reject/new admit exact completed bandage");
StoragePolicyCuts.Timeline(p,new(11,1,10,20));
Reject(()=>StoragePolicyCuts.Timeline(p,new(11,1,9,20)),"cannot predate player craft");
Reject(()=>StoragePolicyCuts.Timeline(p,new(11,1,10,19)),"cannot predate actor craft");
i.Generation=2;Check(!StoragePolicyCuts.Admitted(p,i),"generation");i.Generation=1;i.Quantity=2;Check(!StoragePolicyCuts.Admitted(p,i),"quantity");i.Quantity=1;
p.OrdinaryCrafting!.Receipts[0].Status="pending";Check(!StoragePolicyCuts.Admitted(p,i),"unfinished");p.OrdinaryCrafting.Receipts[0].Status="completed";
p.OrdinaryCrafting.Receipts.Add(new());Check(!StoragePolicyCuts.Admitted(p,i),"duplicate receipt");p.OrdinaryCrafting.Receipts.RemoveAt(1);
i.SourceCatalogSha256="unowned";Check(!StoragePolicyCuts.Admitted(p,i),"source identity");i.SourceCatalogSha256=OrdinaryCraftingPolicy.SourceSha256;
i.Detail=1;i.Name="窝头";p.OrdinaryCrafting.Receipts[0].RecipeId=1;Check(StoragePolicyCuts.BeforeAdmitted(p,i)&&StoragePolicyCuts.Admitted(p,i),"loaf retained");StoragePolicyCuts.Timeline(p,new(11,1,10,1));
Console.WriteLine("PASS bounded storage admission and craft chronology; structural doubles, no Store execution");}}
