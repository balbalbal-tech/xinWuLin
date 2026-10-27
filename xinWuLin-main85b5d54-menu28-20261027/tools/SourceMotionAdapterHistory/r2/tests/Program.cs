using Jianxia2.Client.Business;
int n=0;void C(bool b){if(!b)throw new Exception("import contract failed "+n);n++;}
foreach(string clip in new[]{"hurt","death"})
{
 var good=NewWorldImportedMotionContract.Expected(clip).ToArray();var times=good.Select(_=>Enumerable.Range(0,31).Select(i=>(double)(float)(i/30d)).ToArray()).ToArray();
 C(NewWorldImportedMotionContract.Validate(clip,1,good,times));C(good.Length==(clip=="hurt"?22:25));
 C(!NewWorldImportedMotionContract.Validate(clip,1,good.Take(good.Length-1).ToArray(),times));C(!NewWorldImportedMotionContract.Validate(clip,1,good.Concat(good.Take(1)).ToArray(),times));
 foreach(var bad in new[]{good[0] with{Kind=3},good[0] with{Path="guessed/Bip001"},good[0] with{Keys=30}}){var a=good.ToArray();a[0]=bad;C(!NewWorldImportedMotionContract.Validate(clip,1,a,times));}
 foreach(double bad in new[]{0,1.01,double.NaN,double.PositiveInfinity})C(!NewWorldImportedMotionContract.Validate(clip,bad,good,times));
 foreach(double bad in new[]{double.NaN,double.PositiveInfinity,-1,.9}){var a=times.Select(t=>t.ToArray()).ToArray();a[0][1]=bad;C(!NewWorldImportedMotionContract.Validate(clip,1,good,a));}
 var reverse=good.Reverse().ToArray();C(!NewWorldImportedMotionContract.Validate(clip,1,reverse,times));
}
C(!NewWorldImportedMotionContract.Validate("attack",1,[],[]));Console.WriteLine($"PASS {n} exact imported motion contract checks");
