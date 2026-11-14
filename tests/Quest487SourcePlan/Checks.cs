global using System;
global using System.IO;
global using System.Linq;
using Jianxia2.Shared.ConfiguredWorld;
byte[] bytes=File.ReadAllBytes(args[0]);
var plan=NewQuest487SourcePlan.Compile(bytes);
if(plan.RuntimeAdmissionAllowed||!plan.NewSaveOnly||plan.Unresolved==NewQuest487Unresolved.None||plan.MinimumLevel!=10||plan.Cheques.Length!=2||plan.Items.Single().Count!=99||plan.ConditionArgs.Length!=2||plan.ConditionArgs.Any(x=>x!=0)||plan.Publisher.MapId!=2||plan.Verifier.MapId!=3)throw new Exception("source_plan_shape");
bytes[bytes.Length-1]^=1;
try{NewQuest487SourcePlan.Compile(bytes);throw new Exception("modified_catalog_accepted");}catch(InvalidDataException e)when(e.Message=="quest487_source_plan_catalog_identity"){}
try{NewQuest487SourcePlan.Compile(Array.Empty<byte>());throw new Exception("empty_catalog_accepted");}catch(InvalidDataException e)when(e.Message=="quest487_source_plan_catalog_budget"){}
if(plan.Items.Single().Count!=99||plan.SourceFieldsJson.Length==0)throw new Exception("caller_mutation_changed_plan");
Console.WriteLine("PASS fixed source plan preserves all reward legs, source args, non-execution/new-save boundary; changed/empty source rejected.");
