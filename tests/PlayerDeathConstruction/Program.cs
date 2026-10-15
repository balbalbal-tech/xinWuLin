using Jianxia2.BusinessScripts;
var sources = new VerifiedPlayerDeathEntries(args[0]);
using var globals = new New_FreshTaskGlobalValues();
using var loader = new New_FixedLuaModuleLoader(sources.Read, globals);
int module = loader.Load(VerifiedPlayerDeathEntries.ModulePath);
var handler = loader.CaptureFunction(module, "handle_event");
loader.ValidateFunction(handler);
if (handler.ModulePath != VerifiedPlayerDeathEntries.ModulePath || handler.Function != "handle_event") throw new Exception("function identity");
Console.WriteLine($"PASS complete player_death_punish construction, modules={loader.ModuleCount}, actual handle_event reference; death handler not invoked");
