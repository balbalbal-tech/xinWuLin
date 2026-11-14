using Jianxia2.Client.UI;
var c=new object();var n=new WorldMapPlaceNotes();n.Bind(c,10,1);
void Check(bool value){if(!value)throw new Exception("place note check failed");}
Check(!n.TryAdd(c,10,1,1,"\n",1,2,out _));Check(!n.TryAdd(c,10,1,1,"a",double.NaN,2,out _));
Check(n.TryAdd(c,10,1,2,"place",1,2,out _));var first=n.Items[0];
Check(!n.TryAdd(c,10,1,2,"duplicate",1,2,out _));
Check(!n.Remove(new(first.Id,first.Map,first.Name,first.X,first.Z)));Check(n.Contains(first));
for(int i=1;i<8;i++)Check(n.TryAdd(c,10,1,2,"place"+i,i+1,2,out _));
Check(!n.TryAdd(c,10,1,3,"full",1,2,out _));Check(n.Remove(first));Check(n.TryAdd(c,10,1,3,"new",1,2,out _));
n.Bind(c,10,1);Check(n.Items.Count==8);n.Bind(c,11,1);Check(n.Items.Count==0);
Check(!n.TryAdd(c,10,1,3,"old owner",1,2,out _));Check(n.TryAdd(c,11,1,3,"new",1,2,out _));
n.Bind(new object(),11,1);Check(n.Items.Count==0);n.Bind(c,11,1);Check(n.TryAdd(c,11,1,3,"new",1,2,out _));n.Clear();Check(n.Items.Count==0);Check(!n.TryAdd(c,11,1,3,"closed",1,2,out _));
Console.WriteLine("PASS bounded window notes: validation, dedup, capacity, identity deletion, scope and clear; no Godot execution");
