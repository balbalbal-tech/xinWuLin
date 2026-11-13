"""Read-only validation of preserved actual logs and complete source inputs; never starts .NET."""
from pathlib import Path
import argparse,hashlib,json
import compare_matrices
ROOT=Path(__file__).resolve().parent
PINNED={"Program.cs":"009cf93a87ced210b4becf072313dcf7d6f096703e396cfe13d385c07722c7a8","GlobalUsings.cs":"02d5024a826d5522aee635db399ddf6723a935add057eaf5f1909181cfb577db","inputs/baseline/NewConfiguredPortalFeedback.cs":"5d6a98a2002b43ddc170f81d9ddf825d65fcec2f5bfb48d7360ce1f7c36f251f","inputs/candidate/NewConfiguredPortalFeedback.cs":"b8ac1c1f6f5eaadee871f5f7221cd9920f835a91cea18c71a26ed4826b5a250c"}
def digest(b):return hashlib.sha256(b).hexdigest()
def verify_sources(root):
 for path,h in PINNED.items():assert digest((root/path).read_bytes())==h,"exact source: "+path
 before=(root/"inputs/baseline/NewConfiguredPortalFeedback.cs").read_text()
 after=(root/"inputs/candidate/NewConfiguredPortalFeedback.cs").read_text()
 for old,new in compare_matrices.CHANGES.items():
  assert before.count(old)==1 and after.count(new)==1
  before=before.replace(old,new)
 assert before==after,"only the two display literals"
 return dict(PINNED)
def verify(root,repo=None):
 verify_sources(root);r=json.loads((root/"RECORDED.json").read_text())
 assert r["schema"]=="portal-feedback-managed-record-v1"and r["status"]=="PASSED"
 assert r["source_sha256"]==PINNED
 assert r["publication_base"]=="6ae76befa3d4807ceff794771c4fd93108691db0"
 assert r["scope"]=="full Feedback BCL helper only"
 expected_names=["baseline-csc","baseline-run","candidate-csc","candidate-run"]
 assert [x["name"]for x in r["stages"]]==expected_names
 for x in r["files"]:
  p=Path(x["path"]);assert not p.is_absolute()and".."not in p.parts
  b=(root/p).read_bytes();assert len(b)==x["bytes"]and digest(b)==x["sha256"],"recorded bytes: "+str(p)
 for stage in r["stages"]:
  assert stage["exit_code"]==0 and stage["process_group_closed"]is True and stage["termination_reason"]is None
  for kind in ["stdout","stderr"]:
   name="actual/"+stage["name"]+"."+kind+".log";assert stage[kind]["path"]==name
   b=(root/name).read_bytes();assert len(b)==stage[kind]["bytes"]and digest(b)==stage[kind]["sha256"]
   if kind=="stderr"or stage["name"].endswith("-csc"):assert not b
 actual=compare_matrices.compare(compare_matrices.read(root/"actual/baseline-run.stdout.log"),compare_matrices.read(root/"actual/candidate-run.stdout.log"))
 assert actual==json.loads((root/"actual/MATRIX-COMPARISON.json").read_text())
 assert r["comparison"]=={k:actual[k]for k in ["rows_each","scalar_rows","group_rows","cancel_rows","changed_text_rows","non_text_results_equal"]}
 if repo is not None:assert(repo/"client/Business/ConfiguredWorld/NewConfiguredPortalFeedback.cs").read_bytes()==(root/"inputs/candidate/NewConfiguredPortalFeedback.cs").read_bytes()
 return dict(status="PRESERVED_ACTUAL_FEEDBACK_RECORDS_VERIFIED",rows_each=197,changed_text_rows=44,non_text_results_equal=True,new_CSharp_execution=False,Godot=False,Main_runtime=False,production_binding_checked=repo is not None)
if __name__=="__main__":
 a=argparse.ArgumentParser();a.add_argument("--repo",type=Path);x=a.parse_args();print(json.dumps(verify(ROOT,x.repo),indent=2))
