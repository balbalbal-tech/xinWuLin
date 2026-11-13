"""Exact UTF-8 source contract only. Does not compile C# or run Godot/Main."""
from pathlib import Path
import argparse,hashlib,json
BASE='eb348e1f6f01f8fd6da81e22ab2ed1efc28cba20'
OLD='5d6a98a2002b43ddc170f81d9ddf825d65fcec2f5bfb48d7360ce1f7c36f251f'
NEW='b8ac1c1f6f5eaadee871f5f7221cd9920f835a91cea18c71a26ed4826b5a250c'
PATH='client/Business/ConfiguredWorld/NewConfiguredPortalFeedback.cs'
PAIRS=[('[已请求] 等待服务器切图','[处理中] 等待服务器切图，请勿重复操作'),('[等待] 已有传送请求处理中','[处理中] 已有传送请求；等待服务器切图，请勿重复操作')]
CONSUMERS={'client/Business/New_ConfiguredWorldMain.cs':'258768df79a2aee4ed5713107d0dda001cb6a07e3a5d3de2e91b4240a0dc2b71','client/Business/ConfiguredWorld/NewConfiguredPortalCarrier.cs':'b14367b81e7436566490a148c96ebaee4f571e385534ba5d024e6d801f1015b1','client/Business/ConfiguredWorld/NewConfiguredWorldPresentation.cs':'d7a56b1652b5f89cf66788319bef150972288d6db5b32399f341c9c6f864fbdd'}
sha=lambda b:hashlib.sha256(b).hexdigest()
def verify(data,baseline=None):
 text=data.decode('utf-8');assert len(data)==7457 and sha(data)==NEW,'exact candidate file'
 restored=text
 for old,new in PAIRS:
  assert restored.count(new)==1 and old not in restored,'unique known new literal'
  restored=restored.replace(new,old)
 original=restored.encode()
 assert len(original)==7397 and sha(original)==OLD,'exact fixed-base file restored'
 if baseline is not None:assert baseline==original,'supplied fixed-base UTF-8 bytes'
 rebuilt=original.decode()
 for old,new in PAIRS:assert rebuilt.count(old)==1;rebuilt=rebuilt.replace(old,new)
 assert rebuilt.encode()==data,'only two literal replacements'
 changes=[(a,b)for a,b in zip(original.decode().splitlines(),text.splitlines())if a!=b]
 assert len(original.decode().splitlines())==len(text.splitlines())and len(changes)==1,'one changed physical line'
 expected='        if (sent) return new(selected ? "'+PAIRS[0][1]+'" : "'+PAIRS[1][1]+'", "ffffff", false);'
 assert changes[0][1]==expected,'same sent/selected branches, color and confirmation value'
 read=text[text.index('    public static NewConfiguredPortalFeedbackView Read(bool current, bool available,'):]
 assert read.index('if (!current) return new("", "ffffff", false);')<read.index(expected.strip())<read.index('if (!available)'),'retired/sent/availability source priority'
 # Exact whole-file equality above preserves all other signatures, identifiers,
 # colors and code, including ReadGroup and CanCancelIntent. This is not C# execution.
 return dict(status='EXACT_TWO_LITERAL_SOURCE_CONTRACT',base=BASE,old_sha256=OLD,candidate_sha256=NEW,changed_lines=1,literal_replacements=2,CSharp_executed=False,Godot_executed=False,Main_runtime=False)
def verify_consumers(root):
 texts={}
 for path,digest in CONSUMERS.items():
  b=(Path(root)/path).read_bytes();assert sha(b)==digest,'fixed source consumer '+path;texts[path]=b.decode()
 main,carrier,presentation=(texts[x]for x in CONSUMERS)
 assert 'presentation?.RefreshPortalFeedback(pendingPortal,travelSent);'in main
 assert main.index('travelSent=true;CancelNpcApproach();')<main.index('_ =SendWarningFencedTravel(new NewConfiguredWorldTravelRequest(')
 assert 'group.Key.SetFeedback(current, NewConfiguredPortalFeedback.ReadGroup(current,'in presentation
 assert 'CanConfirm = current && feedback.CanConfirm;'in carrier and '_destination.Text = text;'in carrier
 assert 'label.GenerateTriangleMesh()'in carrier,'existing text-derived picking geometry'
 return dict(exact_source_consumers=3,presentation_chain_source_checked=True,visual_or_picking_geometry_unchanged_claimed=False)
def self_test(data,baseline):
 checks=[]
 mutations=[data+b'\n',data.replace('请勿重复操作'.encode(),'请重复操作'.encode(),1),data.replace(b'if (sent)',b'if (!sent)',1),data.replace(b'if (!current)',b'if (current)',1),data.replace(b'"ffffff", false);',b'"ffffff", true);',1),data.replace(b'"ffffff"',b'"000000"',1),data.replace(b'ReadGroup',b'ReadOther',1),data.replace(b'bool multiple)',b'bool other)',1),data.replace(b'public static class',b'internal static class',1),data+b'// retry\n',b'\xff'+data]
 for i,wrong in enumerate(mutations):
  assert wrong!=data
  try:verify(wrong,baseline)
  except (AssertionError,UnicodeDecodeError):checks.append(i)
  else:raise AssertionError('source mutation accepted '+str(i))
 try:verify(data,baseline+b'\n')
 except AssertionError:checks.append('wrong_baseline')
 else:raise AssertionError('wrong base accepted')
 assert len(checks)==12
 return dict(negative_source_contract_models=12,models_are_not_CSharp_tests=True)
if __name__=='__main__':
 a=argparse.ArgumentParser();a.add_argument('--feedback',type=Path,default=Path(__file__).resolve().parents[2]/PATH);a.add_argument('--base-feedback',type=Path);a.add_argument('--consumers',type=Path);a.add_argument('--self-test',action='store_true');args=a.parse_args()
 data=args.feedback.read_bytes();old=None if args.base_feedback is None else args.base_feedback.read_bytes();result=verify(data,old)
 if args.consumers:result.update(verify_consumers(args.consumers))
 if args.self_test:
  original=data.decode()
  for before,after in PAIRS:original=original.replace(after,before)
  result.update(self_test(data,original.encode()))
 print(json.dumps(result,ensure_ascii=False,indent=2))
