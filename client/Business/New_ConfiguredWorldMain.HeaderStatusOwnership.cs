namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 // Managed writes through the concrete header type each get a fresh identity,
 // including identical text. Native/base-typed property writes are not covered.
 private partial class HeaderStatusLabel
 {
  private object textWrite=new();
  public new string Text {get=>base.Text;set=>WriteOwnedText(value);}
  internal object WriteOwnedText(string value)
  {
   object write=new();textWrite=write;base.Text=value;return write;
  }
  internal bool OwnsWrite(object write)=>ReferenceEquals(textWrite,write);
 }
}
