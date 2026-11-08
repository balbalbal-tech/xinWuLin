namespace Jianxia2.SourceComponents;
public sealed partial class DamageCountedScaling
{
    public bool SeriesStarted {get;private set;}
    public bool ReachedTerminalGate {get;private set;}
    public void ContinueAt5cb2f0(int observedRow31C,int observedFlag318,ReadOnlySpan<byte> completeMatrix,
        Func<int,int> sourceAttribute,Func<int,int> targetAttribute)
    {
        if(!ReachedSeriesMatrix||Faulted||SeriesStarted)throw new InvalidOperationException("Series stage not reached or replayed.");
        if(completeMatrix.Length!=49)throw new ArgumentException("Complete observed7x7 byte matrix required.");
        byte[] matrix=completeMatrix.ToArray();
        SeriesStarted=true;
        byte Read(int row,int column)
        {
            if((uint)row>=7||(uint)column>=7)throw new NotSupportedException("Original unchecked matrix address outside recovered table.");
            return matrix[row*7+column];
        }
        long Wide(int value)=>unchecked(Amount*(long)value)/100;
        int Convert32(double value)=>double.IsNaN(value)||value>=2147483648.0||value< -2147483648.0?int.MinValue:(int)value;
        try
        {
            if(targetAttribute(0x9b)==6&&sourceAttribute(0x143)>0)
                Amount=Wide(sourceAttribute(0x143));
            else if(targetAttribute(0x9b)!=6 || (EffectId!=9&&sourceAttribute(0x102)==0))
            {
                if(observedFlag318!=0)
                    Amount=Wide(Read(observedRow31C,targetAttribute(0x9b)));
                else if(observedRow31C!=0)
                {
                    if(targetAttribute(0x9b)==observedRow31C)
                        Amount=Wide(Read(observedRow31C,targetAttribute(0x9b)));
                    else if(Read(observedRow31C,targetAttribute(0x9b))>100)
                    {
                        double savedAmount=Amount;
                        int coefficient=Read(observedRow31C,targetAttribute(0x9b));
                        double factor=(coefficient-100)*0.4;
                        factor+=100.0;
                        Amount=Convert32(factor*savedAmount/100.0);
                    }
                    else Amount=unchecked((int)Wide(Read(observedRow31C,targetAttribute(0x9b))));
                }
                else
                {
                    int row=sourceAttribute(0x9c);
                    int coefficient=Read(row,targetAttribute(0x9b));
                    if(coefficient>100)
                    {
                        double factor=(coefficient-100)*0.6;
                        factor+=100.0;
                        Amount=Convert32(factor*(double)Amount/100.0);
                    }
                    else Amount=unchecked((int)Wide(coefficient));
                }
            }
            ReachedTerminalGate=true; // 5cb7a6 leads directly to original5cf79c call
        }
        catch{Faulted=true;throw;}
    }
}
