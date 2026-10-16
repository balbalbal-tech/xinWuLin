using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;
public sealed class VerifiedPlayerLoginEntries(string directory)
{
 public const string ModulePath=@"\script\global\playerloginin.lua";
 private static readonly Dictionary<string,(string File,int Size,string Sha)> Rows=new(StringComparer.Ordinal)
 {
  [@"\script\biwudahui\tournament\tournament_head.lua"]=("script__biwudahui__tournament__tournament_head.lua",29392,"1de15c0ad77c567fb3a5203cf25cd40fb8b40f2679690020d5888426f342c470"),
  [@"\script\function\zq_battles\zq_head.lua"]=("script__function__zq_battles__zq_head.lua",65812,"65ff4617d7f0dd5d5398b0c2685c63c731e83ecd7194ac67ba7605fea46c83bc"),
  [@"\script\global\attr_point_addon.lua"]=("script__global__attr_point_addon.lua",460,"14d51b6255a1ca3ac32133d13989ee04de5d04fe533c5cfe35498486b2399ca9"),
  [@"\script\global\c2s_execute_func.lua"]=("script__global__c2s_execute_func.lua",13792,"2d29b38501f55c9a55f2325fdd0eee61c6a7392678768470761b8a09af07d6b3"),
  [@"\script\global\gm\blackiplist.lua"]=("script__global__gm__blackiplist.lua",1567,"5ce71c440498d248f1024c209496255b1cb9e00057ec84cbb8a67be8f1ecaf37"),
  [@"\script\global\gm\gm_script.lua"]=("script__global__gm__gm_script.lua",79763,"bba527da6c15d3d4671043cf2929834594d9564c82a6dd989fbde1297c2f737d"),
  [@"\script\global\mate_head.lua"]=("script__global__mate_head.lua",1524,"f3df736dfccec1faecea61e4b4fc273704c8f77b2f466797220f791d4daf0580"),
  [@"\script\item\item_billing\vip_card.lua"]=("script__item__item_billing__vip_card.lua",16141,"875c81f58aae12c0775f9dfb476f0891eee196017bb4f01bc2c8bbcfa1ec1eb9"),
  [@"\script\lib\textdata.lua"]=("script__lib__textdata.lua",3320,"8d7ac42c2b89a030a6a7f108acb1b3ffc0662efeb1fc15e679ec28b362eac222"),
  [@"\script\lib\writelog.lua"]=("script__lib__writelog.lua",139,"7fcd7575cc512861f09250c46fcbcf965daefdb3c8e0fcfe6b37d9790d9c7cd1"),
  [@"\script\missions\bw\bwhead.lua"]=("script__missions__bw__bwhead.lua",43280,"fc94d7ab46be6a241f0b9291149485347f39d654342731d3ce9cb8348ed89f62"),
  [@"\script\missions\siling_trial\slt_head.lua"]=("script__missions__siling_trial__slt_head.lua",29706,"7b2de03dd295eabe9cce7a1f087ea1ced387126bf1e075dcb762985d716ffeec"),
  [@"\script\online\afterworldcup06\hand_in_hand_head.lua"]=("script__online__afterworldcup06__hand_in_hand_head.lua",3657,"f46f055c48a088bede5877166d37dfbca5d2599850f213a72cc315f70cfbc736"),
  [@"\script\online\chuyen_sinh\translife_head.lua"]=("script__online__chuyen_sinh__translife_head.lua",33099,"2899ab8e86315c8b25768971c23fb6bbe25b52887d27937c430c0b2761c623b4"),
  [@"\script\online\dazitie\dzt_head.lua"]=("script__online__dazitie__dzt_head.lua",13983,"4b036f27bcf355f7b3a9f71f717d94df66360463c7b562d7e0c810b7bbba73f9"),
  [@"\script\online\dragonboat06\dragonboat_head.lua"]=("script__online__dragonboat06__dragonboat_head.lua",6550,"f31ce6f13c00468df133c085f5c3748ebee9246999239345edf78c471d542eb4"),
  [@"\script\online\dragonboat06\mission_head.lua"]=("script__online__dragonboat06__mission_head.lua",12853,"fceb5359fc7b73561c4d48ab7a46cea85e3232bf11ebfe9c599ea70148982dd1"),
  [@"\script\online\laborday06\laborday_head.lua"]=("script__online__laborday06__laborday_head.lua",25213,"467559c314dce08c0abf56199fc0617cc09cffdae0307f7226a3d02cf2e54bac"),
  [@"\script\online\liangshanboss\lsb_head.lua"]=("script__online__liangshanboss__lsb_head.lua",20445,"9e00c6d64480412c71e141bf66f207cc73b303c44b93c8c9e3525b3a2cd5f261"),
  [@"\script\online\olympic\oly_head.lua"]=("script__online__olympic__oly_head.lua",26786,"f5d403ac06b44e523c972aee71452c72a4ccc353747a37bf6fbd671e01f136bb"),
  [@"\script\online\plant\tree_head.lua"]=("script__online__plant__tree_head.lua",9749,"e0bb4a6d87dfe7af2fc4dabadf2f48b3efcee2db4c89a140aa6fe43b77d98e24"),
  [@"\script\online\qingrenyuanxiao\qryx_head.lua"]=("script__online__qingrenyuanxiao__qryx_head.lua",6216,"68fa59c20ef9a91e5cf669bab2df4ddd86cb4c0340f72c5c9af7fe7e38551c5e"),
  [@"\script\online\qixi07\qixi07_head.lua"]=("script__online__qixi07__qixi07_head.lua",3091,"afa32e7ffd8cb219ff2ba1212becd83584a1db590fcb1f7e95f009816acc39d4"),
  [@"\script\online\spring2014\sp_head.lua"]=("script__online__spring2014__sp_head.lua",10440,"5e1540e176876dbb6b8e16101c3036144207c0781e47c9bee54b2846e9aa7d6c"),
  [@"\script\online\viet_event\200907\event_head.lua"]=("script__online__viet_event__200907__event_head.lua",22020,"2aa30d58139a4b9a4f523a55733d0a10da700de04a754e17cd198493c45e3de0"),
  [@"\script\online\viet_event\200907\eventopen.lua"]=("script__online__viet_event__200907__eventopen.lua",300,"2625cf825e4d4ab2051eaa6c2022be9fa85a849727bf42c436aa9e25520deb38"),
  [@"\script\online\viet_event\200909\event_head.lua"]=("script__online__viet_event__200909__event_head.lua",20769,"5403b718b7aa9d4721809ad0fecd2abc2583a28f3201a83ffca851b1f9762e8d"),
  [@"\script\online\viet_event\nationality\head.lua"]=("script__online__viet_event__nationality__head.lua",9871,"8f5127954cf336be62fcf4a7f5b8c11135359ffee9be12c48426cf8e0e45a159"),
  [@"\script\online\viet_event\new_year_09\new_year_head.lua"]=("script__online__viet_event__new_year_09__new_year_head.lua",1801,"ff32caadf15213fb972adb456d7cd47e4cf619afc32111b355a7f439ef4a0905"),
  [@"\script\online\viet_event\platinum_card\platinum_head.lua"]=("script__online__viet_event__platinum_card__platinum_head.lua",58037,"350ae4319e8021082cc642ba8c756c77e0d9a0bed4f4c4adb37c5970dc6733c0"),
  [@"\script\online_activites\2010_12\activity_06\head.lua"]=("script__online_activites__2010_12__activity_06__head.lua",21826,"fcf620fe76733eee4aa4adc251559e3063fb646a4c061827adf224963b9a736d"),
  [@"\script\online_activites\2014_04\wuxingfulongshu.lua"]=("script__online_activites__2014_04__wuxingfulongshu.lua",15368,"e9b19771e9ce08e75d57e25e608c22ea56bde6af145f18c55869927afcf800cd"),
  [@"\script\online_activites\daily_reset.lua"]=("script__online_activites__daily_reset.lua",2402,"efb68add0b9fa8adff378e0d56e3542494fd733c804f0b861759afd77283eafd"),
  [@"\script\online_activites\player_login_common.lua"]=("script__online_activites__player_login_common.lua",383,"5daf4fe6b84e25c0a20da3fc5f389b39c15f1d425a19cac9a7c312bbf56a83fc"),
  [@"\script\online_activites\player_login_today.lua"]=("script__online_activites__player_login_today.lua",838,"46fe7617136471858ef2ff92aad7bd3221371e788bcc73dadc91659f25c8295d"),
  [@"\script\shinynight_head.lua"]=("script__shinynight_head.lua",1283,"fe95e383cb8bcecf3b39cca93c205e7b44e79d497b18f5ba5e9c2974c62ef5d7"),
  [@"\script\task\global_task\trigger_login.lua"]=("script__task__global_task__trigger_login.lua",2320,"1972a5145aec70f1a6c417c63645a3966922361d8bb5220a71d035b556b47dd9"),
  [@"\script\task\lingshi_task.lua"]=("script__task__lingshi_task.lua",11116,"8a81b4a78bd2603a259e0160d946f7019cb89830a17c25f9f60d072da8f2e68b"),
  [@"\script\task\richangrenwu\init_task.lua"]=("script__task__richangrenwu__init_task.lua",2280,"bc385ec1f8c98036356dbd799bcb719532a955c8b7e2130e9c69b2d7c4b9fe50"),
  [@"\script\task\weekend\weekend_switch.lua"]=("script__task__weekend__weekend_switch.lua",33,"40f63f6ac9222a325ce1666ab278c5728dd8ff003a13166f6215fb638f4ffd74"),
  [@"\script\vng\vanmay_daohuu\vanmay_npc.lua"]=("script__vng__vanmay_daohuu__vanmay_npc.lua",11362,"c9691abcb5cd335ac81bf58b6e8434d3592d48c67c51b6db279fbec405eefc7a"),
  [@"\script\vng\vng_playerlogin.lua"]=("script__vng__vng_playerlogin.lua",12772,"3dae66cca03adee05eafab8d142245503b0d259445aec297750f3c3f07e240a7"),
  [@"\script\weaponeffect\item\qianbian_box.lua"]=("script__weaponeffect__item__qianbian_box.lua",1865,"c956c5d6a9e73f1469ba08ed5d6b4524175eaea47e5613d91faf7ed2df1b1414"),
  [@"\settings\static_script\exchg_server\exchgsvr_player_login.lua"]=("settings__static_script__exchg_server__exchgsvr_player_login.lua",5749,"2f58a4a4dcfeda388ab779e889af2b5f602ec3bae4d9fb05a08d3b84c6739f66"),
  [@"\settings\static_script\global\merit.lua"]=("settings__static_script__global__merit.lua",16466,"ef616db5ef0d81d4169735fbed6bde514da7df9b864b8ab3a32c80537fb6ce7f"),
  [@"\settings\static_script\vip_feedback_system\vfs_main.lua"]=("settings__static_script__vip_feedback_system__vfs_main.lua",7391,"cd49db05d3d8abcca4499720f4f07341a3594ce3d6591a46eec82b8143774261"),
  [@"\script\class\clause3.lua"]=("script__class__clause3.lua",2641,"8ee4ab88ba0cd1817ccb74098c38126eac03d3186198561c0042c615abeb4b26"),
  [@"\script\lib\itemfunctions.lua"]=("script__lib__itemfunctions.lua",59,"a2ad77c3888251e02fc372ac2bfd78fbae130cd8c312fdae4d988a81457eb960"),
  [@"\script\server_allaward.lua"]=("script__server_allaward.lua",16357,"5b7ec128d92c943611bcb5009129aef257b394a3aab57f7a3e06ac4c23f9642f"),
  [@"\script\lib\hash_callback.lua"]=("script__lib__hash_callback.lua",629,"10c2aadad367f0b4fce3d00805126874bd2bfd6c5af40840258384336ef1c628"),
  [@"\script\class\clause2.lua"]=("script__class__clause2.lua",6573,"5c72eb8aa871dd24a11d849ce4028de953c34323a93886c91e837c6c005ff9e6"),
  [@"\settings\static_script\lib\itemfunctions.lua"]=("settings__static_script__lib__itemfunctions.lua",15245,"15ae4c503807373109b191134142801420bb4fea94be4f264bcf105529fdac29"),
  [@"\script\task\killer\killer_head.lua"]=("script__task__killer__killer_head.lua",17305,"fe4a4f7f2e3e15bca14d22eb07eabaaf7d35beaa8f2b0b3d89879fd0940a032e"),
  [@"\script\task\killer\cangbaotu_head.lua"]=("script__task__killer__cangbaotu_head.lua",2921,"76672facf5b11bc72ddba756d76be959f35d1587fbe8adcb4262096fb821e021"),
  [@"\script\global\playerloginin.lua"]=("script__global__playerloginin.lua",53725,"332a18129b05a61ce8537882cddefffc6cb1d8341c29a6c99a98ac8ccb967349"),
  [@"\script\newbattles\head.lua"]=("script__newbattles__head.lua",18378,"51652ad96b3aafc21df99c85393b3464f7b15f38f456ccd1286e2f9adbf781ea"),
  [@"\script\lib\message.lua"]=("script__lib__message.lua",2578,"c0b8f37773be08ccb4772aee18838b22cee9d4226573b374f592dc318f37d690"),
  [@"\script\ksgvn\functions\phutu_functions.lua"]=("script__ksgvn__functions__phutu_functions.lua",14302,"29a10691093ba4bad1ddbd23be95e944f238c370a5fcadf533c9049f1ec73b88"),
  [@"\script\online_activites\2011_12\lilishishi\send_gift.lua"]=("script__online_activites__2011_12__lilishishi__send_gift.lua",4015,"2c3bfdbaa2f2bab3053e74fa78cb02a2fbce948971b4e57f87cc600e8d112fcb"),
  [@"\script\vng\config\vng_feature.lua"]=("script__vng__config__vng_feature.lua",1810,"eb20a3542dd06c48ceb7b6b9520a84ddbc8a4c9c6ce7c61d61a0d0ca06baf396"),
  [@"\settings\static_script\vip_feedback_system\combat_power_list.lua"]=("settings__static_script__vip_feedback_system__combat_power_list.lua",467133,"4c0c4b275a6373decb068a53ec1d4ecbc2532f1b286de049d3703188be21c7df"),
  [@"\script\online_activites\daily_taskids_reset.lua"]=("script__online_activites__daily_taskids_reset.lua",1080,"2752bb44ea73ceaf09c7672a3e9515c98edcbacc9a6eaaa4e65e74e843384a7b"),
  [@"\script\global\get_offline_point.lua"]=("script__global__get_offline_point.lua",22180,"71444d4041bb7f136bf2183b70cbd5900cc474753364dd5f499eab580bdb655f"),
  [@"\script\lib\npccmdhead.lua"]=("script__lib__npccmdhead.lua",3111,"82e5d6cf3b3e9aa79091f3eabc54b93751098454c345596b43e0ff2cfdb872f3"),
  [@"\script\online\viet_event\200911\6\head_bachtiensinh.lua"]=("script__online__viet_event__200911__6__head_bachtiensinh.lua",875,"193cad35c8f8ad29a3a062bc17c940dcd7e5483c6eb1d983eac90b39d0e9b607"),
  [@"\script\ksgvn\callback\spend_coin_callback.lua"]=("script__ksgvn__callback__spend_coin_callback.lua",419,"0d60362e004a8cd1c0a342635b31fca9bac6b8371eb24f997bd1ad75803d86b4"),
  [@"\script\global\gm\zhuangbei.lua"]=("script__global__gm__zhuangbei.lua",1963,"3d9b4c0a6cbd31102b75f8b278428f58ccfe38c33a81ba1dfb480ba4590af603"),
  [@"\script\missions\siling_trial\slt_define.lua"]=("script__missions__siling_trial__slt_define.lua",3759,"c566b112592a550df41cb2063903bcd9533cfd8bed039b0bdba9510d3265d40d"),
  [@"\script\online\viet_event\200911\event_head.lua"]=("script__online__viet_event__200911__event_head.lua",21987,"b48fa97e90b0467b91519088763a39d52124e82b39b2ea11ce2446a45574bfac"),
  [@"\script\ksgvn\functions\fair_functions.lua"]=("script__ksgvn__functions__fair_functions.lua",2652,"3aef7d37eac053da96573faca06d722756477c18b1b5caa448b53e1875b5b49c"),
  [@"\script\task\shimenguanka\trigger.lua"]=("script__task__shimenguanka__trigger.lua",23622,"015ddf7e21c7a203ae58d4bc83299b2a55b848407044defe5c623349f18c19bb"),
  [@"\script\vng\sinhtuvonga\sinhtuvonga.lua"]=("script__vng__sinhtuvonga__sinhtuvonga.lua",93322,"dfa362c26ff15914f4d99e8ff82eb6acde2f10ab1cd2e7661560b84fd359754f"),
  [@"\script\vng\chitonvuonglenh\chitonvuonglenh_newserver.lua"]=("script__vng__chitonvuonglenh__chitonvuonglenh_newserver.lua",62514,"0ed497ba73673aa2812415bd1696269efea307d0b8032f1da3809f073f8b0ff3"),
  [@"\script\global\gm\reloadfile.lua"]=("script__global__gm__reloadfile.lua",202213,"79a155db8121f4ecd2ae436de8205f861311e36f59b66d4b83d130fe860601ee"),
  [@"\settings\static_script\lib\item_define.lua"]=("settings__static_script__lib__item_define.lua",7288,"53d33660c8884d969239699dbaf77e1e184ecec8b24d7672d3041218cfe578ca"),
  [@"\settings\static_script\lib\normal_exchange.lua"]=("settings__static_script__lib__normal_exchange.lua",11202,"5a1634adaa3240818e309bc69b92871721d1f9ff3c1ee02abbc1e817fbee6cbe"),
  [@"\script\vng\taixuatgiangho.lua"]=("script__vng__taixuatgiangho.lua",10883,"917294a4efc9e939c560f4a983425b7f879767bd3c9d1961c8f38858e8369b0b"),
  [@"\script\online_activites\reborn\tongban\head.lua"]=("script__online_activites__reborn__tongban__head.lua",39444,"0eb620d7f1c0a23942ec2192b17fcc5a9bc95a8417498f61444d0ffd500baa50"),
  [@"\script\ksgvn\functions\battle_head.lua"]=("script__ksgvn__functions__battle_head.lua",21641,"53ee2954ef5cf620f0b22b8f8a2cbf9c751ea9ae52479c131d3366f12a6c64c7"),
  [@"\script\ksgvn\functions\gm.lua"]=("script__ksgvn__functions__gm.lua",24802,"4187bb03d3aaa54363f9c2c3ecd7ab695754c93fe6e3f9064cf4ef511fc7dafb"),
  [@"\script\ksgvn\functions\phutu_head.lua"]=("script__ksgvn__functions__phutu_head.lua",715,"abdb43c04077339361e4b94b577f8e76076eaf0ddcd506a34d862e3263053dda"),
  [@"\script\online_activites\2010_08\activites_01\strings.lua"]=("script__online_activites__2010_08__activites_01__strings.lua",4297,"f2d8672747d41c4c520b71d036bb30122355365b336722843bd55700dc88d608"),
  [@"\script\global\gm\changemodel.lua"]=("script__global__gm__changemodel.lua",585,"e82a1bcefcff4e767d3097243d95e0800e38deec248d718dd9f3598e34b1285f"),
  [@"\script\online_activites\head\activity_normal_head.lua"]=("script__online_activites__head__activity_normal_head.lua",95209,"902ecf410312fe4fdc49f8d68cd7b1a11ed081687ae8e5bafa51b56793c30460"),
  [@"\script\lib\offline_head.lua"]=("script__lib__offline_head.lua",1067,"06edd142327d3a9a5342b7e1599eb12d338ac0bece6a36ceb61599894fdeb2fd"),
  [@"\script\battles\battlehead.lua"]=("script__battles__battlehead.lua",22720,"e502ebc9bf81845ef51a800e322701e6fe753302236710b36e197298f7179d9e"),
  [@"\script\vng\nhiemvuphucsinh2\phucsinh2.lua"]=("script__vng__nhiemvuphucsinh2__phucsinh2.lua",6239,"60b5e8f5c48fba040ae091ea539db1044af9526beb0737d817bc87abbf69c645"),
  [@"\script\online_activites\2011_11\activity_01\yuandan_interface.lua"]=("script__online_activites__2011_11__activity_01__yuandan_interface.lua",2845,"228432c340dd6e6a503d9904dc7ea7726eeea0b76c972df18ccf9df71d702a0a"),
  [@"\script\task\collection\task_head.lua"]=("script__task__collection__task_head.lua",12095,"a9d3b024fa3ea2c692115cc21fd48a0a99c8f0175aa27947197c0574199a8ba0"),
  [@"\script\vng\nhiemvuphucsinh2\phucsinh2_head.lua"]=("script__vng__nhiemvuphucsinh2__phucsinh2_head.lua",10933,"37520a8166633094e347dcc09082ddb5278aa600b04781f45b50f7d053c3c862"),
  [@"\script\missions\siling_trial\slt_npc.lua"]=("script__missions__siling_trial__slt_npc.lua",3761,"7e7a93d5ff7d0bcf8ed87240a0e276f1c1c0c7377fc7c4e60b3eec915b2f6c05"),
  [@"\script\newbattles\functions.lua"]=("script__newbattles__functions.lua",43674,"2578cd0ea9024aeb976a6282bc1fc3ddba340c95085f8c4fcf2465c8b1fe1358"),
  [@"\settings\static_script\vip_feedback_system\vfs_define.lua"]=("settings__static_script__vip_feedback_system__vfs_define.lua",1059,"3e5be6f0bd6f8a388652ded9527016bb526c00994de9fa1d1f0615f9ed214491"),
  [@"\script\online_activites\201305\refine_dan.lua"]=("script__online_activites__201305__refine_dan.lua",6132,"7272593093f89834f747f8222935d1e5e49dfb79a9c248784cf4273b32c09c23"),
  [@"\settings\static_script\meridian\meridian_payer_login.lua"]=("settings__static_script__meridian__meridian_payer_login.lua",1261,"637fb563926670a517c4b899029176be95a663e5135e41f6c8dcc5577c36ce91"),
  [@"\script\online\chuyen_sinh\translife_npc.lua"]=("script__online__chuyen_sinh__translife_npc.lua",87146,"14824f1b34e91d82bcf20f401937d5563151a2c5287ad1836a13978c3f13af91"),
  [@"\settings\static_script\global\regular_clear_task.lua"]=("settings__static_script__global__regular_clear_task.lua",3640,"88e1d2a9ddfa41531e51953f7190f461465bd5839971a396b148730431bf471d"),
  [@"\script\gongcheng\gongcheng_function.lua"]=("script__gongcheng__gongcheng_function.lua",20691,"35e98c07b629d0977a40f2b62e4d24a1da6e394ce559d7b7ce6019ecaaa1e119"),
  [@"\script\vng\book15\book15_define.lua"]=("script__vng__book15__book15_define.lua",19375,"00b1621c6aba92a345feb674d726126d1bb250b6e578c732c68318370e4b5a98"),
  [@"\script\global\offlinelive_action.lua"]=("script__global__offlinelive_action.lua",5645,"0a1c31638ce891baa00edd915f5f0fb1594f7e7233c8c641fffd0aee12e8f43b"),
  [@"\script\function\invite_code\ic_define.lua"]=("script__function__invite_code__ic_define.lua",20985,"e01a624100c65f1ecafef45618dea0ffd13bb229230600ba5c502a0339e2699c"),
  [@"\script\ks2vng\function\vip_card\award_translife.lua"]=("script__ks2vng__function__vip_card__award_translife.lua",11738,"41ac92ef4cfd76369be0b6064d0126619441b7248e1005389868bbaae3c85a85"),
  [@"\script\function\vip_card\mission_task.lua"]=("script__function__vip_card__mission_task.lua",7368,"d2fe12623e1ee18c1df43dcee0cd1c750a93b29366cc3bd9e5c2f798eeb984f0"),
  [@"\script\ksgvn\functions\faction_support_functions.lua"]=("script__ksgvn__functions__faction_support_functions.lua",6801,"db8c6cd5c8444fe1de7fd189677b2dd7a5a4e955e20042093c90709873706048"),
  [@"\script\online\viet_event\200911\6\npc_bachtiensinh.lua"]=("script__online__viet_event__200911__6__npc_bachtiensinh.lua",30817,"d509b74940342a56ee17779a8eee72a3526dd23e549a8c863c3e66df7b3e3a52"),
  [@"\script\misc\fair\fair.lua"]=("script__misc__fair__fair.lua",11494,"564dc28b38975abf6fd36e5b3ecec7eed245d266d1207b237531c25c7bebda4c"),
  [@"\script\misc\huoyuedu\huoyuedu.lua"]=("script__misc__huoyuedu__huoyuedu.lua",5011,"096f06a4b47655b800ec6732344108d2b16d51f35b736115a216dbe2f101a9bf"),
  [@"\script\online_activites\2010_11\activity_02\head.lua"]=("script__online_activites__2010_11__activity_02__head.lua",14252,"04534d67096a97acfb06e071c24a43e6a0ef8109b0041c383aa12f276d4ee385"),
  [@"\script\newbattles\mainbattle\position.lua"]=("script__newbattles__mainbattle__position.lua",3115,"0834d2bef3b5448fbad1e0795aa3bd5e6e699e663d78cec56b4217b69fdc23bb"),
  [@"\script\battles\battlemain.lua"]=("script__battles__battlemain.lua",8085,"57ea30d8b3450f8ea1ada888090b415ac274091f7128973a79ec67d44a65750a"),
  [@"\script\battles\emulation_battle.lua"]=("script__battles__emulation_battle.lua",4078,"6af0661612e40ab40fb81e592e2060885d9930e909e50293ca64591baff73097"),
  [@"\script\gongcheng\gongcheng_head.lua"]=("script__gongcheng__gongcheng_head.lua",9806,"2daf9d4f3539f194539ca813c3c1c61e28b61e3e218a0d9746e2101bc28124f9"),
  [@"\script\newbattles\battleactivity_head.lua"]=("script__newbattles__battleactivity_head.lua",7211,"f24723ce961a61b16cdf63ba3233aedef271fe9d76a614396bcaa2cd9b634ba1"),
  [@"\script\online_activites\head\acitivity_additional_head.lua"]=("script__online_activites__head__acitivity_additional_head.lua",35981,"1d3c7ee41be753700c98380f39b7f5bff64cfb6ab21021dad046a2534db63ffa"),
  [@"\script\ksgvn\functions\battle_functions.lua"]=("script__ksgvn__functions__battle_functions.lua",14236,"16619706bc336afd4470985f6ef6339ef00f7203d956261b6c3be223270392f2"),
  [@"\script\online_activites\trigger_ids.lua"]=("script__online_activites__trigger_ids.lua",125,"851608ef27e615656298fd7b9d7b8d01ff826bde343c813b882ef02eae828eed"),
  [@"\script\newbattles\mainbattle\mainbattle_head.lua"]=("script__newbattles__mainbattle__mainbattle_head.lua",18304,"3efbdf4370962445a0c93ca1eed3df05add8f642913bba0fbb37ef68585de1b0"),
  [@"\script\function\vip_card\vc_head.lua"]=("script__function__vip_card__vc_head.lua",34759,"00038fa95b2df3aa0ee8570a5394ea7536c730ec1f7bd2d876ff92ce631a2a70"),
  [@"\script\battles\butcher\head.lua"]=("script__battles__butcher__head.lua",24192,"6c17a2f5d7990dc323bd930103dce176c5135736ae993ae432a9d1079f4fd7ac"),
  [@"\script\battles\butcher\mission.lua"]=("script__battles__butcher__mission.lua",2331,"e695f85330bfe4382dcb09b9a4d1cd1b055e36cafe2ad6c48fd371184660b06e"),
  [@"\script\online\spring2014\sp_define.lua"]=("script__online__spring2014__sp_define.lua",3906,"cadbc66bb93a8d997d374420bb9940fe53a056f0ccac03bdcc514dc0e58596e1"),
  [@"\script\function\invite_code\ic_head.lua"]=("script__function__invite_code__ic_head.lua",25566,"a2778bdcbf532886d19b9ceacee199291967a21cd97bdbe05383903c91e8c04b"),
  [@"\settings\static_script\vip_feedback_system\combat_power_api.lua"]=("settings__static_script__vip_feedback_system__combat_power_api.lua",11148,"0f969ad647b0a6585b7417c95f16635e845ad0e30be00e31b53a726a7239d0bd"),
  [@"\script\online_activites\reborn\tongban\npc\bacdaulaonhan.lua"]=("script__online_activites__reborn__tongban__npc__bacdaulaonhan.lua",112653,"b51d31d06f8dbadf1e55e21e6d98437859b68dc47048ba24018b2d1531c7de4a"),
  [@"\script\vng\award\feature_award.lua"]=("script__vng__award__feature_award.lua",45179,"a4e00ddaf8d75b4e0e2b45ffe35b3acd1378cc591df21267d78a538329878cfc"),
  [@"\script\ksgvn\functions\weapon_effect_functions.lua"]=("script__ksgvn__functions__weapon_effect_functions.lua",5167,"5973807b5059659e927af0045819f33e05fd83459b28468f4619c02c85727603"),
  [@"\script\global\gm\lingshizhiding.lua"]=("script__global__gm__lingshizhiding.lua",13702,"997d2517ea92fa86f438146bb8f526f47447f2c00942e0949a0cf61a3bd9f233"),
  [@"\script\function\ornament\ornament.lua"]=("script__function__ornament__ornament.lua",319,"9dbb8894ff97d4ce53e06e7d3d2de237b2b3a503700698e233644c59919b1343"),
  [@"\script\online_activites\2011_11\string.lua"]=("script__online_activites__2011_11__string.lua",2551,"0e0df967e613359711ec4d398bb0f0b652c9586464fcb4946861bca7503701d8"),
  [@"\script\ksgvn\functions\book_functions.lua"]=("script__ksgvn__functions__book_functions.lua",3496,"955d879528d962d6c0f24e504c47ded835a8ff416175686e6c91878647281188"),
  [@"\script\function\vip_card\vc_define.lua"]=("script__function__vip_card__vc_define.lua",21120,"3a6f58182dccc4a52486df79512f0f4b07d0c23ffa7aac0d40f55416fbe00fd8"),
  [@"\script\online\viet_event\200907\5\planttrees_head.lua"]=("script__online__viet_event__200907__5__planttrees_head.lua",10132,"adee2b0f9880e400515a52c4701eb9fac91a3da53e345afcf0cc5edae125667b"),
  [@"\script\meridian\meridian_exp_exchg_zhenqi.lua"]=("script__meridian__meridian_exp_exchg_zhenqi.lua",9775,"4aeeaa619db2be3589c5003975dcabd004ed5d664469bc146a3ea13ec9ab9b80"),
  [@"\settings\static_script\meridian\meridian_zhenqi_transmission.lua"]=("settings__static_script__meridian__meridian_zhenqi_transmission.lua",18081,"158ecbcd7ad46c105a02b1e7c6fa4811c5a68a339260a50c4bfbb84a2a1bf407"),
  [@"\script\vng\quyty_box\quyty2013_box_npc.lua"]=("script__vng__quyty_box__quyty2013_box_npc.lua",48207,"7113854c7e17e4378b6328928eb6c7760c614f02bdbe97044034f5ca2dbe0a55"),
  [@"\script\global\ib_callback.lua"]=("script__global__ib_callback.lua",857,"ee33520931e6c82e7359023819b8523c1a45ead5f942515c07a1cf5676cb07b2"),
  [@"\script\online_activites\2010_11\activity_01\head.lua"]=("script__online_activites__2010_11__activity_01__head.lua",3339,"8c59a19274fa188c25fc813001308d7277c7290a229bb6a8d24478ac4b54e446"),
  [@"\script\online\dazitie\dzt_define.lua"]=("script__online__dazitie__dzt_define.lua",8037,"56db6910b29ecb02c532461fcc69ba6c797d7fa27bbc4cacaf6b27b80aa20d2d"),
  [@"\script\online\zgc_temp_fun.lua"]=("script__online__zgc_temp_fun.lua",4179,"6d2aa8006f4bab8228bfd0ed7a8b7f3fbbfa70bcf3782ca739a80064ec910b86"),
  [@"\script\function\zq_battles\zq_define.lua"]=("script__function__zq_battles__zq_define.lua",13780,"3ea91e69045e26c8f286e44730f0a1a6f4d8027c94ed44cf4af2fe97a66f60e9"),
  [@"\script\item\item_phucsinhdon.lua"]=("script__item__item_phucsinhdon.lua",8772,"49a2c90ac553b0494fef95840f8a1e4ed37f27c533670b0fb144cc575735741d"),
  [@"\script\missions\bw\siege\siege_arena_mission_start.lua"]=("script__missions__bw__siege__siege_arena_mission_start.lua",2378,"ed327199dd11eb585cf2149f3cee5ee199dbd00e8c128acba4f7532c23ff0a4c"),
  [@"\script\vng\lib\vnglib_award.lua"]=("script__vng__lib__vnglib_award.lua",24992,"f394f3d221b42c6e004aa9b67a6bd3540815187cd43135e54147df135016588e"),
  [@"\script\online\abluemoon\abluemoon_init.lua"]=("script__online__abluemoon__abluemoon_init.lua",865,"2383f4e5aa011c93c0c918f240037f6a32683cacc38c77437290a167c0606264"),
  [@"\script\online\viet_event\ip_bonus\ip_manager_npc.lua"]=("script__online__viet_event__ip_bonus__ip_manager_npc.lua",21087,"2bac32be9cab274d53efc14f3d665bcf31982c1d17a504989938c81516fb52c0"),
  [@"\script\gmscript.lua"]=("script__gmscript.lua",17447,"cc2efacd9e1b99e3333c9f8be08183d8766cd8ce4b447fe890a24de7e7723f32"),
  [@"\script\online_activites\2010_01\activites_02\head.lua"]=("script__online_activites__2010_01__activites_02__head.lua",625,"d40621fbfe974990abe718c99419220a0eba77cd83ce780d6f8722c97551f532"),
  [@"\script\vng\lib\vnglib_textdata.lua"]=("script__vng__lib__vnglib_textdata.lua",3680,"0b51a1d32f10840db61b705bf9d3fad8b68b311f95e3fc6d8c99a00c2db5b206"),
  [@"\script\online_activites\2010_04\activities_01\strings.lua"]=("script__online_activites__2010_04__activities_01__strings.lua",8829,"a02962d7ccd3a8f83f1aa5bfce6d5d82b9dba9b891cedca933a61f15f234a211"),
  [@"\script\gongcheng\position.lua"]=("script__gongcheng__position.lua",1690,"89175a6c55e7ef7bb805fd6364fe497eed3f8c1bca7235b39ac5af2d76f36412"),
  [@"\script\task\killer_hall\killer_hall_head.lua"]=("script__task__killer_hall__killer_hall_head.lua",17787,"f1d0b21dad379b634538192bd85a1d0babfca3007afc01fc88aeb7c6178a33cf"),
  [@"\script\task\killer_hall\mission\mission_head.lua"]=("script__task__killer_hall__mission__mission_head.lua",11943,"87bf8bcb42437f1cfca6f2f6239cbe06369848eb3f2d16c69a713342efb66668"),
  [@"\script\function\correct_player_greate_skill.lua"]=("script__function__correct_player_greate_skill.lua",2976,"c10f9b367c3e9301b482ff15aae8c928d066d3252adb4d59849a2611fb9ed82a"),
  [@"\script\vng\weapon_upgrade\viemde2thienchiviemde.lua"]=("script__vng__weapon_upgrade__viemde2thienchiviemde.lua",3097,"70c5b9e31b2ba6517d36fdb53ed57c25046c75430e76c88a577e1899513aa2cf"),
  [@"\script\vng\chitonvuonglenh\chitonvuonglenh_head.lua"]=("script__vng__chitonvuonglenh__chitonvuonglenh_head.lua",19721,"524f4d78539d79a744d5b6ef35322c5dcb4394dd448dbf4284e0e7a42b287003"),
  [@"\script\online_activites\2010_11\activity_03\head.lua"]=("script__online_activites__2010_11__activity_03__head.lua",5370,"6f9732ca191481cbe150e629bacddab909d60c309463a7f52c025fbf8c65e2a7"),
  [@"\script\task\happiness_bag\happiness_bag.lua"]=("script__task__happiness_bag__happiness_bag.lua",6911,"b12823d039ffeaf7e197a21132a1f392185992ffc8b60947b6d676c7f4506ccf"),
  [@"\script\global\gm\changesound.lua"]=("script__global__gm__changesound.lua",626,"afe43ffa00c84fd9d6938cbe73108f13d84e004943c64c8e994e168cae2b0333"),
  [@"\script\vng\sinhtuvonga\sinhtuvonga_core.lua"]=("script__vng__sinhtuvonga__sinhtuvonga_core.lua",9049,"d302975fec8501b73acafc42c8530ec5f3ed153c43fe4df280c108b9c8e4a516"),
  [@"\script\newbattles\mainbattle\mission\mission_head.lua"]=("script__newbattles__mainbattle__mission__mission_head.lua",4358,"39aa7e1f2ffe16179c32332119a45e4df3332ec2805d4ac62b6b261036836414"),
  [@"\script\online_activites\2010_01\activites_02\strings.lua"]=("script__online_activites__2010_01__activites_02__strings.lua",4375,"397b8d8a1a324225f5225d15cc73901877f43a15993d19383b31f2f744478483"),
  [@"\script\ksgvn\functions\meridian_functions.lua"]=("script__ksgvn__functions__meridian_functions.lua",1051,"31b71258f26637d9f091b277f29dbcb607f86e248cd3df4fbda3c1e79ae1753d"),
  [@"\script\lib\talktmp.lua"]=("script__lib__talktmp.lua",2137,"7d8a47b77073fa4e5debbe8b30a7ba43aa91474204564797b3e738fe410ed37d"),
  [@"\script\newbattles\battlepoint_head.lua"]=("script__newbattles__battlepoint_head.lua",14198,"0e90a4ba11b829c36342f803c8c54074d54af2f6ff9cdc24f1c33f0ed67b3bed"),
  [@"\script\online_activites\treasure_box\head.lua"]=("script__online_activites__treasure_box__head.lua",429,"ee283e68f5c8a3c938f3204b918654369b22de4a0b8ff8f401b79454dfde87cc"),
  [@"\script\online\abluemoon\item\moon_furnace.lua"]=("script__online__abluemoon__item__moon_furnace.lua",6257,"f38754b25ee025190e4b532212745e5805d8267c7121b2a147853c7b0b06b8c4"),
  [@"\script\vng\nhiemvudonghanh\donghanh_head.lua"]=("script__vng__nhiemvudonghanh__donghanh_head.lua",6200,"35f04b41dd1b1840a99c64f45790bea3e682a809437ccfdf40aebab6d6e4673a"),
  [@"\script\misc\huoyuedu\huoyuedu_npc.lua"]=("script__misc__huoyuedu__huoyuedu_npc.lua",12717,"647ed367d9926237d763295df3be0ae45875e814e801b7a7add9ddb0bb2cc855"),
  [@"\script\ksgvn\functions\pet_functions.lua"]=("script__ksgvn__functions__pet_functions.lua",2245,"1fc6b1575bd94f028ddc6058c6ec686dc710c70abb3bd974adb56de5fe69b2b9"),
  [@"\script\online_activites\activity_head.lua"]=("script__online_activites__activity_head.lua",79051,"6d99dc5e14270f85d262195db6119d06ffb133070f0a33625cadd7c56bad5843"),
  [@"\script\online_activites\head\activity_normal_head_string.lua"]=("script__online_activites__head__activity_normal_head_string.lua",105861,"110b36aa16062430900d8d81d6b12f371a53bf6c5e64525079caae2d16307dc7"),
  [@"\script\online_activites\2011_12\chunjie\chunjie_interface.lua"]=("script__online_activites__2011_12__chunjie__chunjie_interface.lua",6707,"16826a6eafa011382338433ea6c7c5d370e92daaa05a498d0b1eaca4c0df154d"),
  [@"\script\vng\book15\book15_head.lua"]=("script__vng__book15__book15_head.lua",18301,"6259d5dbfad7b10abf13e663f2cf612931cb28c9337cf7861017a6be4abf34d1"),
  [@"\script\ksgvn\functions\guild_functions.lua"]=("script__ksgvn__functions__guild_functions.lua",3114,"4d7f8a6c02735da403e2128a516b8bab15575cb1af07a1a8954f50de0e63ee6d"),
  [@"\settings\static_script\meridian\meridian_level_update_condition.lua"]=("settings__static_script__meridian__meridian_level_update_condition.lua",6969,"5ae37ab9f1ea8f608a6e09f56a4ec18ceab0adfb1b483a05d24bcc39f3e4b9c5"),
  [@"\script\online_activites\2010_04\activities_01\npc\npc_mrbai.lua"]=("script__online_activites__2010_04__activities_01__npc__npc_mrbai.lua",1772,"867d61781afa1a392f4d33408e3eeab50b06b28a13506ee726d1847716053d7b"),
  [@"\script\task\boss\boss_pos.lua"]=("script__task__boss__boss_pos.lua",1515,"7b21f0cb2cdb8e6f90f4051088c05d24e0e14eb849cb20cb55122e77ca97359c"),
  [@"\script\missions\northwest_mission\mission\mission_head.lua"]=("script__missions__northwest_mission__mission__mission_head.lua",54901,"cb0e81806ebc6c27d4bf1cf390a73b891ec76c28838b3dc36a0b79b6719c0b4b"),
  [@"\script\online\liangshanboss\lsb_npc_table.lua"]=("script__online__liangshanboss__lsb_npc_table.lua",2580,"7e7b4ef3977ea916c52dea174249c8e464f03258d0fb4512508f410faa9292a4"),
  [@"\script\online\liangshanboss\lsb_define.lua"]=("script__online__liangshanboss__lsb_define.lua",2558,"e97f560fb2dd83724b7a75a9ecf48c9df825244a32c6a72d153a52c98630f967"),
  [@"\script\online\liangshanboss\lsb_award_table.lua"]=("script__online__liangshanboss__lsb_award_table.lua",11445,"2505fad5c7e12478a617991fd49b966d18a457bae7eb9ebcedaa0dbeb61fca3a"),
  [@"\settings\static_script\online\olympic\oly_define.lua"]=("settings__static_script__online__olympic__oly_define.lua",1903,"11d4a06f11df6f885906f6cd487ffa30c310d8ae433a6ab1630ca225e43bce91"),
  [@"\settings\static_script\online\olympic\oly_award_table.lua"]=("settings__static_script__online__olympic__oly_award_table.lua",12588,"34ce4b58ec0e85c7718e3f7b0f62c14cc9efc5859459203895c1ca0425fdc439"),
  [@"\settings\static_script\missions\base\mission_award_base.lua"]=("settings__static_script__missions__base__mission_award_base.lua",18982,"872905339c29c7770e206c8503a2eae6496ce5a93aeef490f5a94a03425ab096"),
  [@"\script\ksgvn\lib.lua"]=("script__ksgvn__lib.lua",1018,"397b60b80c95386dd6f63a8b3689f6239acb5beb2badcdfa7c1d640f3c334477"),
  [@"\script\paycoin_head.lua"]=("script__paycoin_head.lua",839,"ef27ded77bcbef5893d01393298d3908c9e80d8e1c68a1e09770d4f8f0f60ab3"),
  [@"\script\equip_shop\equip_shop_head.lua"]=("script__equip_shop__equip_shop_head.lua",2039,"b75e81dda16fd4cb235aa01122c8724ac8fd71a731304ebf6ac6c1a4ad07f336"),
  [@"\settings\static_script\misc\missionaward_head.lua"]=("settings__static_script__misc__missionaward_head.lua",3274,"762146f775f453711565e0a430f1b4de1eaa51a79dc7b3e29442510612f8f473"),
  [@"\settings\static_script\missions\base\missionaward_equip_tbl.lua"]=("settings__static_script__missions__base__missionaward_equip_tbl.lua",68645,"e6f3955fabaf4627731f39f8831f7946777c6e6341b5718446b048e8c16d2d17"),
  [@"\script\isolate\functions\tong_title\head.lua"]=("script__isolate__functions__tong_title__head.lua",4339,"05bc8521618e55dd067aa3daa1bd75ced6737c34fe5df063b8f7fcf473faf151"),
  [@"\script\ksgvn\constants.lua"]=("script__ksgvn__constants.lua",3084,"1b23fedfcbd33b649675148d19832dd1b0f902b4a15e1c23b0dd70110b1f1f0f"),
  [@"\script\ksgvn\define\define_head.lua"]=("script__ksgvn__define__define_head.lua",487,"3badb9a3bf7948abb45eb0f5a486b584ed5abb91f7d07c9252335400d9de9392"),
  [@"\script\ksgvn\libs\lib_core.lua"]=("script__ksgvn__libs__lib_core.lua",20641,"00e8ece42095bbf8a4558277a250603e4d6bdff755f2b20156ff2783fb489fcf"),
  [@"\script\ksgvn\libs\lib_date.lua"]=("script__ksgvn__libs__lib_date.lua",2600,"8ac038e4b34b7a2163ec341779abaddfb0c933e8f12c276854585dbdaa86249b"),
  [@"\script\ksgvn\libs\lib_task.lua"]=("script__ksgvn__libs__lib_task.lua",1567,"b509b3d2e733bf3d456be7a8895e851c718734cfdd7bfe73faaaa79bc1fa5634"),
  [@"\script\ksgvn\libs\lib_reborn.lua"]=("script__ksgvn__libs__lib_reborn.lua",10169,"865621252b6267a165064d006ba22e9d25780952275b5a185c9f3613547ef8d4"),
  [@"\script\ksgvn\libs\lib_player.lua"]=("script__ksgvn__libs__lib_player.lua",13084,"c0f65c6016882e7f0c4c713ed08fe70dcc7068044e9164e8eef190eb0fd16b23"),
  [@"\script\ksgvn\libs\lib_npc.lua"]=("script__ksgvn__libs__lib_npc.lua",2754,"6e08393560b6c2ee73226069d17f49b640f3a8ff72d2fc98fffbfaac869f6c22"),
  [@"\script\ksgvn\libs\lib_award.lua"]=("script__ksgvn__libs__lib_award.lua",11400,"2a27446eda4d2fe021a270a6270481f0f58c041783c9798772bc69bf783f4ae5"),
  [@"\script\ksgvn\libs\lib_item.lua"]=("script__ksgvn__libs__lib_item.lua",23828,"76f6468e06792a014ab89b72e0cf40c8949b7ee617385d6f8307a264ecde749e"),
  [@"\script\ksgvn\libs\lib_debug.lua"]=("script__ksgvn__libs__lib_debug.lua",199,"b42637c7129ed97e4cad4e7a150ab821424a15f89c6e546ff3131dfa3615f133"),
  [@"\script\online_activites\head\acitivity_additional_define.lua"]=("script__online_activites__head__acitivity_additional_define.lua",51633,"114093682338385b62c36e5dcd1e0cce6c89561e31ae91b17bf1fb0908d6faf2"),
  [@"\script\missions\bw\siege\siege_arena_head.lua"]=("script__missions__bw__siege__siege_arena_head.lua",2724,"87ec600e2de2754469752fb890e36806a4680e6475348e800a8d51bfd6e1b934"),
  [@"\script\missions\bw\siege\mission_room.lua"]=("script__missions__bw__siege__mission_room.lua",28634,"613323ea3c38a4827bff908af80eba58fad25530365137880013004321b01cdb"),
  [@"\script\ksgvn\define\define_server.lua"]=("script__ksgvn__define__define_server.lua",5382,"f7107a21dc2e652f1c4a86b9c3be0bdd1cc4d69d7442c7f13c74ddcbd1c6113f"),
  [@"\script\ksgvn\define\define_task.lua"]=("script__ksgvn__define__define_task.lua",4766,"288f499f1e2ab423223e78e11c6c7984d746184e30bbb94a39a5424cd2fd0c5b"),
  [@"\script\ksgvn\define\define_reborn.lua"]=("script__ksgvn__define__define_reborn.lua",33645,"2d5d3e2428cfa3821932d10f3f44126018350723c353331f467e352f385e9b93"),
  [@"\script\ksgvn\define\define_player.lua"]=("script__ksgvn__define__define_player.lua",10154,"0ee98fa729d400a9c3ad5368c3e9568f02e473a805417645d7f83d64db8b9215"),
  [@"\script\ksgvn\define\define_item.lua"]=("script__ksgvn__define__define_item.lua",21358,"38bf22a6a8693ab2031bb453e555bdbc3050167f28f1e1021ab0b04b0c0cc199"),
  [@"\script\ksgvn\define\define_battle.lua"]=("script__ksgvn__define__define_battle.lua",12403,"cbc599e40960671accb77c9d4b8b5d48cb8661ba5dc59a67575c9be47928a3f4"),
  [@"\script\ksgvn\define\define_award.lua"]=("script__ksgvn__define__define_award.lua",0,"e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855"),
  [@"\script\ksgvn\define\define_shop.lua"]=("script__ksgvn__define__define_shop.lua",4919,"d37b8eb133d53e46ca42ab8ab371ccd2bf74dd1bb3ff7412580bbc94b3b2e937"),
  [@"\script\ksgvn\define\define_event.lua"]=("script__ksgvn__define__define_event.lua",745,"bb329a4a9d5ae2339713ab0587b1ae7d99b24c23edfc6a53cdb9ec624c30b38b"),
  [@"\script\ksgvn\award_types\award_exp.lua"]=("script__ksgvn__award_types__award_exp.lua",663,"ab00f4ef449e47d3df9b19274dfe28959b771464f0209c9196b561df7a50e638"),
  [@"\script\ksgvn\award_types\award_gold.lua"]=("script__ksgvn__award_types__award_gold.lua",118,"3cb854a9056c11fde2c051a38ed436f4d50207c3392a9912c9314adb18b6ff60"),
  [@"\script\ksgvn\award_types\award_pet.lua"]=("script__ksgvn__award_types__award_pet.lua",117,"ee962d3109b79eba3cf705e0a0723aecf7c193aaec3e6eb76c1851f7a33acc88"),
  [@"\script\ksgvn\award_types\award_phonghoa.lua"]=("script__ksgvn__award_types__award_phonghoa.lua",191,"50188eb3153dd4306bc9a598a87d035b022cf31863117468892da0da078d7d87"),
  [@"\script\ksgvn\award_types\award_popur.lua"]=("script__ksgvn__award_types__award_popur.lua",184,"0fe6e76ab008760b3dabf8f8da8090f46f5973157415b6b9a12600008cdc4b47"),
  [@"\script\ksgvn\award_types\award_popur2.lua"]=("script__ksgvn__award_types__award_popur2.lua",177,"bce0bdd15e39323828d173f1ee81399bc1a22370ad397d2f0057ac64c27a5e00"),
  [@"\script\ksgvn\award_types\award_repute.lua"]=("script__ksgvn__award_types__award_repute.lua",230,"569c6dc5f201d9e010ab12da5572bbf8ca0bfde2332a7d3d989c1ff9e50b9220"),
  [@"\script\ksgvn\award_types\award_honor.lua"]=("script__ksgvn__award_types__award_honor.lua",175,"c02ea3ca205a3f8b010dac2eb20a0f0a64d5a56477f85c02e2f67c0b985b0d91"),
  [@"\script\ksgvn\award_types\award_energy.lua"]=("script__ksgvn__award_types__award_energy.lua",227,"966c889a96a55edec2b8fb039969c13512eaddb2d8e8a80a6acd5aead83897d6"),
  [@"\script\ksgvn\award_types\award_faction_point.lua"]=("script__ksgvn__award_types__award_faction_point.lua",201,"0f80ef3ca30662d37443ad46e16119c78d2ad18d6970013876350d5a72fdca3d"),
  [@"\script\ksgvn\award_types\award_battle_point.lua"]=("script__ksgvn__award_types__award_battle_point.lua",197,"9c1973e1f5ce1e9db1894451042bd1f70f15764174cabac32b1b084fd2c3256a"),
  [@"\script\ksgvn\award_types\award_chan_khi.lua"]=("script__ksgvn__award_types__award_chan_khi.lua",291,"a9afe7bf89ca174012bffc7443689ba3466882ec7622d854a948ee3471cf911e"),
  [@"\script\ksgvn\award_types\award_item.lua"]=("script__ksgvn__award_types__award_item.lua",7914,"62c5c52cdc9d35fb8738c6419e915234e4db1ea55046d140e327ff436b31f94a"),
  [@"\script\ksgvn\award_types\award_func.lua"]=("script__ksgvn__award_types__award_func.lua",93,"d8bc27a239f394957dcf7db579599016aae3a06b0704faea4f90a8eb7ffb6bdc"),
  [@"\script\ksgvn\award_types\award_custom.lua"]=("script__ksgvn__award_types__award_custom.lua",103,"7747a503d97da32f82d71150a8567577545fbe82801837a314cf23624ccef7fc"),
  [@"\script\ksgvn\award_types\award_collection_coin.lua"]=("script__ksgvn__award_types__award_collection_coin.lua",162,"6802313aa93f06094783947b9f20850e9fed6e6426d4036715c893ff315d15cb"),
  [@"\script\ksgvn\award_types\award_meridian_level.lua"]=("script__ksgvn__award_types__award_meridian_level.lua",201,"f121555213aa92b16acfe3cfd3848f1455f0b4fa337c7b29c76e3640d8a779ff"),
  [@"\script\ksgvn\award_types\award_reborn.lua"]=("script__ksgvn__award_types__award_reborn.lua",298,"97eac1af6dc7f7f5a03f8809b0b488bdd4125f040fa284617b91a0f3f4e2575f"),
  [@"\script\ksgvn\award_types\award_reborn_custom.lua"]=("script__ksgvn__award_types__award_reborn_custom.lua",363,"7825a576b011188131dae621e9646ffd00cb1125268d338f651732881496766c"),
  [@"\script\online_activites\2010_08\activites_01\head.lua"]=("script__online_activites__2010_08__activites_01__head.lua",7112,"190cdb3ef8cb970d38a38f70266c0b85870ba18a4c19fa39a42004af65f5a4c4"),
  [@"\script\ksgvn\award_types\simple_type.lua"]=("script__ksgvn__award_types__simple_type.lua",1787,"799b49e0a64d45a3d91ab258493ac6795bbb436bb93929cdd9f3f81df18f57b5"),
  [@"\script\online_activites\2010_04\activities_01\head.lua"]=("script__online_activites__2010_04__activities_01__head.lua",9253,"72f29f8b114752fc7997758d2b35dca4cff364934146aadeeaf9918ea9a4a66d"),
  [@"\script\function\vip_card\config.lua"]=("script__function__vip_card__config.lua",1281,"bae6bcff86590aac7ea53a7a835755b5cc0a95bedaa671319cd158a19156a6a4"),
  [@"\settings\static_script\global\bit_task_support.lua"]=("../bit_task_support.lua",1251,"7960fa643c8ea68c84cb0b548f715fc8ac8e6cedc78dbaecee0eafe785b89ceb"),
 };
 public bool Contains(string path)=>Rows.ContainsKey(path);
 public byte[] Read(string path)
 {
  if(!Rows.TryGetValue(path,out var row))throw new NotSupportedException("playerlogin_source_unlisted");
  byte[] bytes=File.ReadAllBytes(Path.Combine(directory,row.File));
  if(bytes.Length!=row.Size||!Convert.ToHexString(SHA256.HashData(bytes)).Equals(row.Sha,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("playerlogin_original_identity");
  if(path==ModulePath)return VerifiedPlayerLoginRootEntry.Adapt(bytes);
  if(path==@"\script\newbattles\functions.lua"||path==@"\script\gongcheng\gongcheng_function.lua")return VerifiedPlayerLoginNestedSyntax.Adapt(path,bytes);
  string s=Encoding.Latin1.GetString(bytes);
  if(path==@"\script\function\zq_battles\zq_head.lua") {
   s=Change(s,"666f72206e4368616e6e656c2c205f20696e205a515f424154544c455f4348414e4e454c20646f","666f72206e4368616e6e656c2c205f20696e207061697273285a515f424154544c455f4348414e4e454c2920646f",1);
  }
  if(path==@"\script\global\gm\blackiplist.lua") {
   s=Change(s,"666f7220692c207620696e2074426c61636b49704c69737420646f","666f7220692c207620696e2070616972732874426c61636b49704c6973742920646f",1);
  }
  if(path==@"\script\global\gm\gm_script.lua") {
   s=Change(s,"666f7220692c7620696e2074416c6c4974656d20646f","666f7220692c7620696e2070616972732874416c6c4974656d2920646f",1);
   s=Change(s,"225c5c5c696d6167655c5c4546464543545c5c7366785c5cbbeeb6afccd8d0a75c5cb9dbd5bdd5df2e336522","225c5c696d6167655c5c4546464543545c5c7366785c5cbbeeb6afccd8d0a75c5cb9dbd5bdd5df2e336522",1);
   s=Change(s,"225cbde1caf8b6d4bbb02f6e6f7468696e6722","22bde1caf8b6d4bbb02f6e6f7468696e6722",1);
   s=Change(s,"22d7dcb9b2d3d0203c636f6c6f723d79656c6c6f773e25643c636f6c6f723e20bcfeb5c0bedfbbf2d7b0b1b8a1a3cfd4cabed2b3c3e63c636f6c6f723d676f6c643e25643c636f6c6f723e5c2f25642e22","22d7dcb9b2d3d0203c636f6c6f723d79656c6c6f773e25643c636f6c6f723e20bcfeb5c0bedfbbf2d7b0b1b8a1a3cfd4cabed2b3c3e63c636f6c6f723d676f6c643e25643c636f6c6f723e2f25642e22",1);
  }
  if(path==@"\script\item\item_billing\vip_card.lua") {
   s=Change(s,"225d5c41637469766174696e67205649503a5c7422","225d41637469766174696e67205649503a5c7422",1);
  }
  if(path==@"\script\missions\siling_trial\slt_head.lua") {
   s=Change(s,"666f72206b2c207620696e2074417761726420646f","666f72206b2c207620696e207061697273287441776172642920646f",1);
   s=Change(s,"256e4d6170536571","6e4d6170536571",3);
   s=Change(s,"256e41657261536571","6e41657261536571",5);
   s=Change(s,"256e7063496e646578","6e7063496e646578",1);
   s=Change(s,"256e54797065","6e54797065",1);
  }
  if(path==@"\script\online\liangshanboss\lsb_head.lua") {
   s=Change(s,"666f7220696e6465782c2076616c756520696e207420646f","666f7220696e6465782c2076616c756520696e20706169727328742920646f",1);
   s=Change(s,"666f7220696e6465782c2076616c756520696e20746254656d7020646f","666f7220696e6465782c2076616c756520696e20706169727328746254656d702920646f",1);
   s=Change(s,"224552524f523a5c7363726970745c6f6e6c696e655c6c69616e677368616e626f73735c6c73625f686561642e6c7561204c53425f497341637469766974794f70656e204c53425f497341637469766974794f70656e206e537461727454696d65203e206e456e6454696d6522","224552524f523a7363726970746f6e6c696e656c69616e677368616e626f73736c73625f686561642e6c7561204c53425f497341637469766974794f70656e204c53425f497341637469766974794f70656e206e537461727454696d65203e206e456e6454696d6522",1);
  }
  if(path==@"\script\online\spring2014\sp_head.lua") {
   s=Change(s,"666f72206b2c207620696e20744e7063496e64657820646f","666f72206b2c207620696e20706169727328744e7063496e6465782920646f",3);
   s=Change(s,"666f72206b2c207620696e2074506f7320646f","666f72206b2c207620696e2070616972732874506f732920646f",6);
  }
  if(path==@"\settings\static_script\exchg_server\exchgsvr_player_login.lua") {
   s=Change(s,"666f7220692c7620696e2074416c6c4974656d20646f","666f7220692c7620696e2070616972732874416c6c4974656d2920646f",1);
  }
  if(path==@"\script\class\clause2.lua") {
   s=Change(s,"666f72205f2c7620696e2074437572436c617573652e737562636c617573657320646f","666f72205f2c7620696e2070616972732874437572436c617573652e737562636c61757365732920646f",1);
   s=Change(s,"66756e6374696f6e20436c61757365323a70726570726f63657373282e2e2e29","66756e6374696f6e20436c61757365323a70726570726f63657373282e2e2e290d0a096c6f63616c20617267203d207461626c652e7061636b282e2e2e29",1);
  }
  if(path==@"\settings\static_script\lib\itemfunctions.lua") {
   s=Change(s,"666f7220696e6465782c2076616c756520696e207420646f","666f7220696e6465782c2076616c756520696e20706169727328742920646f",1);
   s=Change(s,"66756e6374696f6e204974656d4372656174653a637265617465286e616d652c202e2e2e29","66756e6374696f6e204974656d4372656174653a637265617465286e616d652c202e2e2e290d0a096c6f63616c20617267203d207461626c652e7061636b282e2e2e29",1);
  }
  if(path==@"\script\lib\message.lua") {
   s=Change(s,"66756e6374696f6e20737553617928737a4d73672c206e2c202e2e2e29","66756e6374696f6e20737553617928737a4d73672c206e2c202e2e2e290d0a096c6f63616c20617267203d207461626c652e7061636b282e2e2e29",1);
  }
  if(path==@"\script\ksgvn\functions\phutu_functions.lua") {
   s=Change(s,"666f72206e526f7574654e756d2c20746243666720696e20675f7462506875547543666720646f","666f72206e526f7574654e756d2c20746243666720696e20706169727328675f746250687554754366672920646f",2);
   s=Change(s,"666f72205f2c206e46616374696f6e526f75746520696e20675f746246616374696f6e526f7574657320646f","666f72205f2c206e46616374696f6e526f75746520696e20706169727328675f746246616374696f6e526f757465732920646f",1);
   s=Change(s,"666f72205f2c206e536b696c6c496420696e207462536b696c6c4366672e746244656661756c7420646f","666f72205f2c206e536b696c6c496420696e207061697273287462536b696c6c4366672e746244656661756c742920646f",2);
   s=Change(s,"666f72205f2c206e536b696c6c496420696e207462536b696c6c4366672e74624d6f6e737465727320646f","666f72205f2c206e536b696c6c496420696e207061697273287462536b696c6c4366672e74624d6f6e73746572732920646f",2);
   s=Change(s,"666f72205f2c20746243666720696e20675f7462506875547543666720646f","666f72205f2c20746243666720696e20706169727328675f746250687554754366672920646f",2);
   s=Change(s,"666f72206e4571756970506f732c20737a4e616d6520696e20746250756e69736820646f","666f72206e4571756970506f732c20737a4e616d6520696e20706169727328746250756e6973682920646f",1);
  }
  if(path==@"\settings\static_script\vip_feedback_system\combat_power_list.lua") {
   s=Change(s,"22c9d9d1f4c0c5ab5cbda322","22c9d9d1f4c0c5abbda322",1);
  }
  if(path==@"\script\ksgvn\functions\gm.lua") {
   s=Change(s,"666f72205f2c206e46616374696f6e526f75746520696e20675f746246616374696f6e526f7574657320646f","666f72205f2c206e46616374696f6e526f75746520696e20706169727328675f746246616374696f6e526f757465732920646f",1);
   s=Change(s,"666f72205f2c206e536b696c6c496420696e207462536b696c6c4366672e746244656661756c7420646f","666f72205f2c206e536b696c6c496420696e207061697273287462536b696c6c4366672e746244656661756c742920646f",2);
   s=Change(s,"666f72205f2c206e536b696c6c496420696e207462536b696c6c4366672e74624d6f6e737465727320646f","666f72205f2c206e536b696c6c496420696e207061697273287462536b696c6c4366672e74624d6f6e73746572732920646f",2);
   s=Change(s,"666f72205f2c2063666720696e20675f74624c6f67696e43666720646f","666f72205f2c2063666720696e20706169727328675f74624c6f67696e4366672920646f",1);
   s=Change(s,"666f72206e526f7574652c20737a526f7574654e616d6520696e204b7367506c617965723a4765745265626f726e526f7574654e616d65282920646f","666f72206e526f7574652c20737a526f7574654e616d6520696e207061697273284b7367506c617965723a4765745265626f726e526f7574654e616d6528292920646f",1);
  }
  if(path==@"\script\online_activites\head\activity_normal_head.lua") {
   s=Change(s,"666f7220692c7620696e207420646f","666f7220692c7620696e20706169727328742920646f",1);
  }
  if(path==@"\script\online\viet_event\200911\6\npc_bachtiensinh.lua") {
   s=Change(s,"666f7220692c7420696e207462564945545f303931315f54414e4751554153555048555f3220646f","666f7220692c7420696e207061697273287462564945545f303931315f54414e4751554153555048555f322920646f",1);
  }
  if(path==@"\script\ksgvn\functions\battle_functions.lua") {
   s=Change(s,"666f72206e43616d702c20746243616d70457175697043666720696e20675f7462426174746c65457175697020646f","666f72206e43616d702c20746243616d70457175697043666720696e20706169727328675f7462426174746c6545717569702920646f",1);
   s=Change(s,"666f72206e496e6465782c207462457175697043666720696e20746243616d70457175697043666720646f","666f72206e496e6465782c207462457175697043666720696e20706169727328746243616d7045717569704366672920646f",1);
  }
  if(path==@"\script\function\invite_code\ic_head.lua") {
   s=Change(s,"666f72206b2c207620696e2049435f59414f51494e475f415741524420646f","666f72206b2c207620696e2070616972732849435f59414f51494e475f41574152442920646f",1);
   s=Change(s,"666f72206b2c7620696e2049435f59414f51494e475f415741524420646f","666f72206b2c7620696e2070616972732849435f59414f51494e475f41574152442920646f",2);
  }
  if(path==@"\script\online_activites\reborn\tongban\npc\bacdaulaonhan.lua") {
   s=Change(s,"666f72206e4964782c20746243666720696e205f675f7462537570706f72745265626f726e436f6e66696720646f","666f72206e4964782c20746243666720696e207061697273285f675f7462537570706f72745265626f726e436f6e6669672920646f",1);
  }
  if(path==@"\script\ksgvn\functions\weapon_effect_functions.lua") {
   s=Change(s,"666f72206e45666665637449642c20737a4566666563744e616d6520696e205f675f7462576561706f6e4566666563747320646f","666f72206e45666665637449642c20737a4566666563744e616d6520696e207061697273285f675f7462576561706f6e456666656374732920646f",1);
   s=Change(s,"666f72206e547970652c20746243666720696e2074625479706543666720646f","666f72206e547970652c20746243666720696e207061697273287462547970654366672920646f",1);
  }
  if(path==@"\script\missions\bw\siege\siege_arena_mission_start.lua") {
   s=Change(s,"666f7220696e6465782c2076616c756520696e20744172656e61494420646f","666f7220696e6465782c2076616c756520696e20706169727328744172656e6149442920646f",1);
  }
  if(path==@"\script\task\killer_hall\killer_hall_head.lua") {
   s=Change(s,"666f7220696e6465782c2076616c756520696e207420646f","666f7220696e6465782c2076616c756520696e20706169727328742920646f",1);
  }
  if(path==@"\script\online_activites\activity_head.lua") {
   s=Change(s,"666f72206b2c205f20696e207453756232417761726420646f","666f72206b2c205f20696e20706169727328745375623241776172642920646f",1);
  }
  if(path==@"\script\ksgvn\libs\lib_core.lua") {
   s=Change(s,"666f72205f2c207620696e20746220646f","666f72205f2c207620696e2070616972732874622920646f",1);
   s=Change(s,"666f72206b2c207620696e20746220646f","666f72206b2c207620696e2070616972732874622920646f",1);
   s=Change(s,"666f7220737a436f6e646974696f6e4e616d652c206d436f6e646974696f6e20696e207462526571756972656d656e747320646f","666f7220737a436f6e646974696f6e4e616d652c206d436f6e646974696f6e20696e207061697273287462526571756972656d656e74732920646f",3);
   s=Change(s,"666f72205f2c2074624974656d20696e206d436f6e646974696f6e20646f","666f72205f2c2074624974656d20696e207061697273286d436f6e646974696f6e2920646f",3);
  }
  if(path==@"\script\ksgvn\libs\lib_reborn.lua") {
   s=Change(s,"666f72205f2c206366675365616c20696e20675f74625265626f726e5365616c20646f","666f72205f2c206366675365616c20696e20706169727328675f74625265626f726e5365616c2920646f",1);
   s=Change(s,"666f72205f2c20636f617443666720696e2074625265626f726e436f617443666720646f","666f72205f2c20636f617443666720696e2070616972732874625265626f726e436f61744366672920646f",1);
   s=Change(s,"666f72207262436f756e742c206e44656c5020696e20746252656d6f7665436f61745020646f","666f72207262436f756e742c206e44656c5020696e20706169727328746252656d6f7665436f6174502920646f",1);
  }
  if(path==@"\script\ksgvn\libs\lib_player.lua") {
   s=Change(s,"666f72206e5265626f726e526f7574652c20737a526f7574654e616d6520696e20675f74625265626f726e526f7574654e616d657320646f","666f72206e5265626f726e526f7574652c20737a526f7574654e616d6520696e20706169727328675f74625265626f726e526f7574654e616d65732920646f",1);
   s=Change(s,"666f72206e496e6465782c206e526f75746520696e20675f746246616374696f6e526f7574657320646f","666f72206e496e6465782c206e526f75746520696e20706169727328675f746246616374696f6e526f757465732920646f",1);
  }
  if(path==@"\script\ksgvn\libs\lib_award.lua") {
   s=Change(s,"666f72206b2c207620696e2073656c662e545950455320646f","666f72206b2c207620696e2070616972732873656c662e54595045532920646f",1);
   s=Change(s,"666f72206e547970652c20737a4e616d6520696e20675f74624b696d58614366675b6e4c6576656c5d20646f","666f72206e547970652c20737a4e616d6520696e20706169727328675f74624b696d58614366675b6e4c6576656c5d2920646f",1);
  }
  if(path==@"\script\ksgvn\libs\lib_item.lua") {
   s=Change(s,"66756e6374696f6e204b73674974656d3a4765744e616d65282e2e2e29","66756e6374696f6e204b73674974656d3a4765744e616d65282e2e2e290d0a096c6f63616c20617267203d207461626c652e7061636b282e2e2e29",1);
   s=Change(s,"66756e6374696f6e204b73674974656d3a44656c657465282e2e2e29","66756e6374696f6e204b73674974656d3a44656c657465282e2e2e290d0a096c6f63616c20617267203d207461626c652e7061636b282e2e2e29",1);
   s=Change(s,"66756e6374696f6e204b73674974656d3a436f756e74282e2e2e29","66756e6374696f6e204b73674974656d3a436f756e74282e2e2e290d0a096c6f63616c20617267203d207461626c652e7061636b282e2e2e29",1);
   s=Change(s,"66756e6374696f6e204b73674974656d3a436f756e74416c6c282e2e2e29","66756e6374696f6e204b73674974656d3a436f756e74416c6c282e2e2e290d0a096c6f63616c20617267203d207461626c652e7061636b282e2e2e29",1);
   s=Change(s,"66756e6374696f6e204b73674974656d3a44656c657465416c6c282e2e2e29","66756e6374696f6e204b73674974656d3a44656c657465416c6c282e2e2e290d0a096c6f63616c20617267203d207461626c652e7061636b282e2e2e29",1);
  }
  if(path==@"\script\missions\bw\siege\mission_room.lua") {
   s=Change(s,"666f7220696e6465782c2076616c756520696e20744172656e61526f6f6d20646f","666f7220696e6465782c2076616c756520696e20706169727328744172656e61526f6f6d2920646f",5);
   s=Change(s,"666f7220696e6465782c2076616c756520696e2074506c6179657220646f","666f7220696e6465782c2076616c756520696e2070616972732874506c617965722920646f",2);
  }
  if(path==@"\script\ksgvn\award_types\award_item.lua") {
   s=Change(s,"666f7220692c207620696e2074624974656d2e7447656d20646f","666f7220692c207620696e2070616972732874624974656d2e7447656d2920646f",1);
  }
  if(path==@"\script\ksgvn\award_types\simple_type.lua") {
   s=Change(s,"666f72206b2c207620696e2053696d706c655479706520646f","666f72206b2c207620696e2070616972732853696d706c65547970652920646f",1);
  }
  return Encoding.Latin1.GetBytes(s);
 }
 private static string Change(string text,string fromHex,string toHex,int expected)
 {
  string from=Encoding.Latin1.GetString(Convert.FromHexString(fromHex)),to=Encoding.Latin1.GetString(Convert.FromHexString(toHex));
  int count=0,index=0;while((index=text.IndexOf(from,index,StringComparison.Ordinal))>=0){count++;index+=from.Length;}
  if(count!=expected)throw new InvalidDataException("playerlogin_fixed_transform");return text.Replace(from,to,StringComparison.Ordinal);
 }
}
