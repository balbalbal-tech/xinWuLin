using Recovered.GS.Configuration;
var owner=new Recovered_AntiPlugConfiguration();int checks=0;
void Check(bool x){if(!x)throw new Exception("check"+(checks+1));checks++;}
void Reject<T>(Action f)where T:Exception {try{f();}catch(T){checks++;return;}throw new Exception("expected "+typeof(T).Name);}
Check(owner.Inspect()==new New_AntiPlugBaseSnapshot(0,0,0,New_AntiPlugLoadState.Constructed));
Reject<InvalidOperationException>(()=>owner.ReadLoadedSwitch8fe8dc());
owner.LoadDisabledFile(Path.Combine(AppContext.BaseDirectory,"Resources/antiplugin_config.ini"));
Check(owner.ReadLoadedSwitch8fe8dc()==0);
Check(owner.Inspect()==new New_AntiPlugBaseSnapshot(1440,540,0,New_AntiPlugLoadState.DisabledLoaded));
owner.Initialize(new KIniFile("[base]\n"u8.ToArray()));
Check(owner.Inspect()==new New_AntiPlugBaseSnapshot(1440,540,0,New_AntiPlugLoadState.DisabledLoaded));
Reject<NotSupportedException>(()=>owner.Initialize(new KIniFile("[base]\nprisontimefactor=17\nsaytimeinterval=-1\nswitch=2\n"u8.ToArray())));
Check(owner.Inspect()==new New_AntiPlugBaseSnapshot(17,-18,2,New_AntiPlugLoadState.UnsupportedEnabled));
Reject<InvalidOperationException>(()=>owner.ReadLoadedSwitch8fe8dc());
owner.Initialize(new KIniFile("[base]\nsaytimeinterval=2147483647\nswitch=0\n"u8.ToArray()));
Check(owner.Inspect().SayIntervalFramesAt8ac==unchecked(int.MaxValue*18));
Reject<ArgumentException>(()=>owner.Initialize(new KIniFile("[base]\nprisontimefactor=23\nsaytimeinterval=2147483648\n"u8.ToArray())));
Check(owner.Inspect().PrisonTimeFactorAt8b8==23&&owner.Inspect().LoadState==New_AntiPlugLoadState.Failed);
Reject<InvalidOperationException>(()=>owner.ReadLoadedSwitch8fe8dc());
Reject<FileNotFoundException>(()=>owner.LoadDisabledFile(Path.Combine(AppContext.BaseDirectory,"missing-actual-ini")));
Reject<InvalidOperationException>(()=>owner.ReadLoadedSwitch8fe8dc());
Console.WriteLine($"PASS {checks} actual AntiPlug INI / qualified owner checks");
