#!/usr/bin/env python3
"""Execute extracted production retirement methods with explicit non-rendering doubles.
No Godot/model/rendering acceptance is claimed. Pass --source to mutation-check baseline.
"""
import argparse, pathlib, subprocess, tempfile
parser = argparse.ArgumentParser()
parser.add_argument('--dotnet', required=True)
parser.add_argument('--source', type=pathlib.Path)
args = parser.parse_args()
root = pathlib.Path(__file__).resolve().parents[2]
source = (args.source or root / 'client/Business/OrdinaryObjectActorAdapter.cs').read_text()
def method(signature):
    start = source.index(signature)
    opening = source.index('{', start)
    depth = 0
    for i in range(opening, len(source)):
        if source[i] == '{': depth += 1
        elif source[i] == '}':
            depth -= 1
            if depth == 0: return source[start:i+1].replace('public override', 'public')
    raise RuntimeError(signature)
methods = '\n'.join(method(s) for s in ['public override void _Process(double delta)', 'internal void Retire()', 'private void DisposeSerialIfRetired()', 'private static void Release(Node actor)'])
current = source[source.index('private bool Current()'):source.index('private bool Current(Pending')]
harness = r'''
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
class Node {
 public Node? Parent; public bool Queued; public bool Valid=true;
 public Node? GetParent()=>Parent;
 public void RemoveChild(Node child)=>child.Parent=null;
 public void QueueFree()=>Queued=true;
}
static class GodotObject { public static bool IsInstanceValid(Node n)=>n.Valid; }
class Scope {
 public Scope Registry=>this; public bool Active=true; public int Advances, Retirements;
 public void AdvanceStopCorrections(float delta)=>Advances++;
 public void Retire(){Active=false;Retirements++;}
}
record Pending(CancellationTokenSource Stop);
record Shown(Node Actor);
class Adapter {
 bool active=true, serialDisposed; public bool InTree=true; public int ActiveLoads;
 public Scope scope=new(); public Func<bool> bindingCurrent=()=>true;
 readonly SemaphoreSlim serial=new(1,1);
 public Dictionary<int,Pending> pending=new(); public Dictionary<int,Shown> shown=new();
 readonly Dictionary<int,string> equipmentDiagnostics=new();
 public string? Failure; public int Reconciles;
 bool IsInsideTree()=>InTree;
 void Reconcile()=>Reconciles++;
 public bool Disposed=>serialDisposed;
 METHODS
}
class Program {
 static int checks;
 static void Check(bool value,string name){if(!value)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
 static Node Add(Adapter a,int uid){var n=new Node{Parent=new Node()};a.shown[uid]=new(n);return n;}
 static void Main(){
  var valid=new Adapter();var living=Add(valid,7);valid._Process(.1);
  Check(valid.scope.Advances==1&&valid.Reconciles==1&&!living.Queued,"valid owner still advances and reconciles");
  var revoked=new Adapter();var old=Add(revoked,7);revoked.scope.Retire();revoked._Process(0);
  Check(revoked.shown.Count==0&&old.Parent is null&&old.Queued,"revoked scope releases actor subtree without future packets");
  Check(revoked.scope.Advances==0&&revoked.Reconciles==0&&revoked.Disposed,"revoked scope cannot animate or reconcile");
  var replacement=new Adapter();var fresh=Add(replacement,7);revoked._Process(0);
  Check(revoked.scope.Retirements==2&&replacement.shown.Count==1&&!fresh.Queued,"repeat retirement does not touch same UID replacement");
  var ownerLost=new Adapter();var ownerActor=Add(ownerLost,8);var stop=new CancellationTokenSource();
  ownerLost.pending[8]=new(stop);ownerLost.ActiveLoads=1;ownerLost.bindingCurrent=()=>false;ownerLost._Process(0);
  Check(stop.IsCancellationRequested&&ownerLost.pending.Count==0&&ownerActor.Queued&&!ownerLost.scope.Active,"owner revocation cancels unpublished actor and releases old scene");
  Check(!ownerLost.Disposed,"in-flight load retains semaphore until existing finally drains");
  Check(ownerLost.Failure is null,"normal ownership revocation is not an asset failure");
  Console.WriteLine($"PASS {checks} source-bound retirement checks");
 }
}
'''.replace('METHODS', current + methods)
with tempfile.TemporaryDirectory(prefix='ordinary-retirement-') as d:
    p=pathlib.Path(d)
    (p/'Program.cs').write_text(harness)
    (p/'Probe.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><Nullable>enable</Nullable><ImplicitUsings>enable</ImplicitUsings><UseSharedCompilation>false</UseSharedCompilation></PropertyGroup></Project>')
    subprocess.run([args.dotnet,'run','--project',str(p/'Probe.csproj'),'--verbosity','quiet'],check=True)
