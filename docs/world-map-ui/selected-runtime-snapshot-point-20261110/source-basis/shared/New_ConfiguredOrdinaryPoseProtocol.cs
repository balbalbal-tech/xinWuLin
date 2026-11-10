using System;
using System.IO;
using System.Linq;
namespace Jianxia2.Shared.ConfiguredWorld;

// NEW ordinary presentation only. The durable aggregate, never this wire DTO, owns hit geometry.
public static class NewConfiguredOrdinaryPoseProtocol
{
 public const ushort State=63057;
 public const string Mode="NEW-ordinary-durable-pose-v1";
 public const int RowsPerPage=32,MaximumPages=30,MaximumRows=RowsPerPage*MaximumPages;
 public static void Validate(NewOrdinaryMonsterPosePage p)
 {
  if(p is null)throw new InvalidDataException("ordinary_pose_null");
  if(p.Version!=1||p.Mode!=Mode||string.IsNullOrWhiteSpace(p.CharacterId)||p.CharacterId.Length>128||p.ConnectionGeneration<1||p.MapId is 0 or >65535||p.RuntimeMapId!=1_000_000+p.MapId||p.MapEpoch<1||p.WorldRevision<1||string.IsNullOrWhiteSpace(p.InstanceId)||p.InstanceId.Length>128||p.CombatRevision<0||string.IsNullOrWhiteSpace(p.Checkpoint)||p.Checkpoint.Length>128||p.PoseRevision<1||p.Total<0||p.Total>MaximumRows||p.Pages<1||p.Pages>MaximumPages||p.Page<0||p.Page>=p.Pages||p.Rows is null||p.Rows.Length>RowsPerPage)
   throw new InvalidDataException("ordinary_pose_frame");
  if(p.Full?(p.BasePoseRevision!=0||p.Pages!=Math.Max(1,(p.Total+RowsPerPage-1)/RowsPerPage)||p.Rows.Length!=Math.Min(RowsPerPage,p.Total-p.Page*RowsPerPage)):(p.BasePoseRevision<1||p.PoseRevision<=p.BasePoseRevision||p.Page!=0||p.Pages!=1||p.Rows.Length<1||p.Rows.Length>p.Total))
   throw new InvalidDataException("ordinary_pose_page");
  uint previous=0;
  foreach(var r in p.Rows)
  {
   if(r is null||r.EntityId<=previous||r.Generation<1||r.TargetRevision<1||r.LifeId!=$"{p.InstanceId}:{r.EntityId}:{r.Generation}"||!NewConfiguredWorldContract.Finite(r.X)||!NewConfiguredWorldContract.Finite(r.Y)||!NewConfiguredWorldContract.Finite(r.Z)||!double.IsFinite(r.Heading)||Math.Abs(r.Heading)>360)
    throw new InvalidDataException("ordinary_pose_row");
   previous=r.EntityId;
  }
 }
}
public sealed record NewOrdinaryMonsterPoseRow(uint EntityId,long Generation,string LifeId,long TargetRevision,double X,double Y,double Z,double Heading,bool Moving);
// Total always counts the entire candidate roster, also for a one-page delta. Full pages publish atomically.
public sealed record NewOrdinaryMonsterPosePage(int Version,string Mode,string CharacterId,long ConnectionGeneration,uint MapId,uint RuntimeMapId,long MapEpoch,long WorldRevision,string InstanceId,long CombatRevision,string Checkpoint,long PoseRevision,long BasePoseRevision,bool Full,int Page,int Pages,int Total,NewOrdinaryMonsterPoseRow[] Rows);
