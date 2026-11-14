using System;
using Jianxia2.Client.World;
var s=new NewConfirmedPositionSamples();
void Check(bool b){if(!b)throw new Exception("sample_assertion");}
Check(!s.Add(double.NaN,0)&&!s.Add(0,double.PositiveInfinity));
Check(s.Add(0,0));Check(!s.Add(.249,0));Check(s.Add(.25,0));
s.Clear();Check(s.Points.Count==0);
for(int i=0;i<200;i++)Check(s.Add(i,0));
Check(s.Points.Count==128&&s.Points[0].X==72&&s.Points[127].X==199);
Check(!s.Add(100001,0)&&s.Points.Count==128);
Console.WriteLine("7 sample-buffer boundary checks passed; no engine or navigation executed");
