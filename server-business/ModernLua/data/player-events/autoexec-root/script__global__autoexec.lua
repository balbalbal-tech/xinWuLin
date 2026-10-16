--自动加载NPC脚本，服务器启动时调用
Include("\\script\\online\\春节活动\\newyear_head.lua")
Include("\\script\\online\\qingrenyuanxiao\\qryx_head.lua")
Include("\\script\\online\\zgc_public_fun.lua")                 --村长的公共函数
Include("\\script\\online\\viet_event\\longhu\\head.lua");
Include("\\script\\online\\viet_event\\200907\\eventopen.lua"); --越南09年7月活动开关头文件
Include("\\script\\lib\\missionfunctions.lua");
Include("\\script\\online\\viet_event\\vng_task_control.lua");
Include("\\script\\online\\viet_event\\nationality\\head.lua");
Include("\\script\\class\\ktabfile.lua"); --tab文件处理
Include("\\script\\system_switch_config.lua")
Include("\\script\\online\\liangshanboss\\lsb_head.lua")
Include("\\script\\online\\olympic\\oly_head.lua")
Include("\\script\\online\\qianhe_tower\\qht_head.lua")
Include("\\script\\vng\\config\\newserver.lua");
Include("\\settings\\static_script\\exchg_server\\exchange_server_func.lua")
Include("\\script\\missions\\kuafu_battle\\kf_head.lua")
Include("\\script\\equip_feed\\equip_feed_npc.lua")
Include("\\script\\online\\tong_feast\\tf_head.lua")
Include("\\script\\vng\\config\\vng_feature.lua")
Include("\\script\\online\\spring2014\\sp_head.lua")
Include("\\settings\\static_script\\gem\\imp_npc_gem.lua")
Include("\\script\\misc\\observer\\observer_head.lua")
Include("\\script\\三国势力\\shilijieyin.lua") --引入三国势力头文件
Include("\\script\\西南区\\玉融峰\\addnpcandtrap.lua")
Include("\\script\\missions\\tianmenzhen\\tmz_head.lua")
--Include("\\script\\misc\\observer\\observer_head.lua")

function handle_event(data, para)
	return main()
end

function main()
  addnpc_yanmenbattle_signup();
  init_xc_ls_sq()  --双倍经验
	AddNpcCd();                 --成都任务ADD的NPC
	AddNpcXy();                 --襄阳任务ADD的NPC
	AddNpcYz();                 --扬州任务ADD的NPC
	AddNpcWeekEnd();            --周末活动ADD的NPC
	AddNpcXl();                 --闭关修炼ADD的NPC
	Addxinan();                 --西南地图NPC
	AddNpcQz();                 --泉州新加NPC
	AddTl();                    --天牢地图添加的NPC
	Addsh();                    --商会添加的NPC
	Addtj();                    --通缉任务添加的NPC
	Addtaohuadao();             --进出桃花岛添加的NPC
	Addcangjian();              --藏剑使者
	Addyangmen();               --天波杨府添加的NPC
--	AddChristmas();             --圣诞节活动NPC（保留给以后外国节日用）
	AddCheFu();		            --采集地图车夫
--	AddDragonBoatDay()	        --端午节
	Addjiehun()	                --结婚
	Addtianshi()	            --天师秘境npc
	AddXiBei()	                --西北区Npc
	AddTxNpc()			        --太虚幻境NPC添加
	ZoneInit(1010)		        --太虚幻境初始化地图Trap
	ZoneInit(2010)              --暂时不清楚
	ZoneInit(3010)              --暂时不清楚
	ZoneInit(4010)              --暂时不清楚
	ZoneInit(5010)              --暂时不清楚
    AddNpcMz()                  --暂时不清楚
	Addfengdutrap()             --丰都to鬼门回廊trap
	Addmenpaibuchong()          --门派trap的补充,避免一些状态无法改变的情况
--	AddXinshou()                --新手指引的查询npc
	CreateGatherNpc()		    --替身采集托管人
	Addmenpai();                --门派bossNPC
	AddNewBattle();		        --新战场NPC
	ApplyRelayInitData()	    --取Gameser初始化时需要的Relay信息
	zgc_auto_fun_main()		    --村长的自动函数
--  AddSnowWarNpc()		        --雪仗NPC
	AddKillerHall()	            --杀手堂
	AddCaijiNpc()	            --采集地图物品保管人,成都东门加物品保管人
	AddGongYe();                --公冶世家
	AddTongMission();	        --帮会关卡
--	AddGongChengNpc();	        --攻城战相关NPC
	AddLiuTudi();               --刘铁匠徒弟NPC
--	AddTyTuzi();                --天涯海角兔小丫
	add_biwudahui();	        --比武大会
	add_faction_back_room();    --师门秘室
	add_weizhi_npc()            --暂时不清楚
	AddFirstTongNpc()	        --第一帮活动
	get_server_id()             --暂时不清楚
	VBonus_NPC()                --暂时不清楚
	Add_PetNpc()                --暂时不清楚
--	Add_GoldenCard_Manager();   --暂时不清楚
--	Add_XaPhu()                 --暂时不清楚
	Add_TianMenZhen();          --天门阵报名npc
	Liangshan_Entrance();	    --2011-2-23梁山传送NPC创建
--  Add_TuBaoThuongNhan()       --元宝商人 不知道干什么用的
	DragonBoat_2011_npc()       --201109海上龙舟战
	Ambassador_Acitivity();     --活动大使NPC添加
	new_ttd_npc_create();       --通天顶NPC创建
	shenghuotai_npc_create();   --圣火台创建
	Activity_Npc_Add_201209();  --9月活动NPC创建
	Qht_Activity_Event();       --激战千寻塔
	Bkl_baoruong()              --暂时不清楚	
	npcVanMay()                 --铁嘴神算
	meihuayingchun_npc_create();--梅花迎春npc创建
	Vip_NPC()                   --暂时不清楚
	dixuangong_join_npc();      --地玄宫接引人
--	biwu_3v3_init();            --3v3
	wuwang_task_createnpc();    --武王任务npc创建
--	tong_melee_npc_create();    --帮会大使
--	Plus123Pay();               --暂定NPC用
--	AddTYNpc();	                --太一关卡npc
	AddLifeSkillNpc();          --添加生活技能NPC
--	gem_OnServerStart()         --添加宝石系统Npc
--	AddYpNpc();                 --三方势力 
--	AddReborn3TaskNpc();        --复生3任务NPC
--  shiliditu()                 --刷云中NPC
--  AddyurongfengNpc()          --暂时不清楚
--  AddJDYYNpc();               --添加剑荡燕云NPC
--	AddYpNpc();                 --三方势力 
--	AddReborn3TaskNpc();        --复生3任务NPC
--  shiliditu()                 --刷云中NPC
--  AddyurongfengNpc()          --暂时不清楚
--  AddJDYYNpc();               --添加剑荡燕云NPC
end;

function ApplyRelayInitData()
	GetBattleData(0,7)			--取战场信息
	ApplyCityWarData(0,0)	    --取攻城战信息
	ApplyCityWarData(1,0)		--取攻城战信息
	ApplyBWRankInfo()
end

tbGAME_SIGNMAP = { 806, 808 } --记录各等级报名点的地图ID号 ，等级按低级向高级排布
function addnpc_yanmenbattle_signup()
  local npcindex7 = CreateNpc("中原马车船夫", "车夫", 806, 1754, 3040)
  SetNpcScript(npcindex7, "\\script\\global\\特殊用地\\宋辽报名点\\npc\\song_transport.lua")
  local npcindex8 = CreateNpc("吐蕃马车船夫", "车夫", 806, 1639, 3200)
  SetNpcScript(npcindex8, "\\script\\global\\特殊用地\\宋辽报名点\\npc\\jin_transport.lua")
  --local nNpcIdx = CreateNpc("杨排风", "天工巧手刘诗音", 100, 1425, 2937);
 -- SetNpcScript(nNpcIdx, "\\script\\function\\ornament\\npc_liushiying.lua");

  local nNpcIdx9 = CreateNpc("吐蕃马车船夫", "天涯车夫",117, 1577 ,3114);
  SetNpcScript(nNpcIdx9, "\\script\\江南区\\泉州\\npc\\天涯海角传送.lua");
 
  local nNpcIdx10 = CreateNpc("吐蕃马车船夫", "野外地图",100, 1428 ,2991);
  SetNpcScript(nNpcIdx10, "\\script\\NPC\\野外地图.lua");
  
--  local nNpcIdx11 = CreateNpc("紫清上人", "签到活动大使",100, 1418 ,2981);
--  SetNpcScript(nNpcIdx11, "\\script\\misc\\huoyuedu\\huoyuedu_npc.lua");
 
  local nNpcIdx11 = CreateNpc("老板娘", "虎卡贵宾地图",100, 1418 ,2980);
  SetNpcScript(nNpcIdx11, "\\script\\NPC\\虎卡贵宾地图.lua"); 

--  local nNpcIdx12 = CreateNpc("剑台对话", "无尽之塔",100, 1417 ,3018);
--  SetNpcScript(nNpcIdx12, "\\script\\无尽之塔\\无尽之塔.lua");
 

  
  
  local nNpcIdx13 = CreateNpc("花灯1", "凝气期",100, 1388 ,2980);
  SetNpcScript(nNpcIdx13,  "\\script\\NPC\\凝气期地图.lua");
  
  local nNpcIdx14 = CreateNpc("花灯1", "筑基期",100, 1395 ,2972);
  SetNpcScript(nNpcIdx14,  "\\script\\NPC\\筑基期地图.lua");
  
  local nNpcIdx15 = CreateNpc("花灯1", "结丹期",100, 1402 ,2964);
  SetNpcScript(nNpcIdx15,  "\\script\\NPC\\结丹期地图.lua");
  
  local nNpcIdx16 = CreateNpc("花灯1", "元婴期",100, 1408 ,2958);
  SetNpcScript(nNpcIdx16,  "\\script\\NPC\\元婴期地图.lua");
  
  local nNpcIdx17 = CreateNpc("花灯1", "化神期",100, 1414 ,2952);
  SetNpcScript(nNpcIdx17,  "\\script\\NPC\\化神期地图.lua");
  
 -- local nNpcIdx18 = CreateNpc("花灯1", "婴变期",100, 1420 ,2946);
 -- SetNpcScript(nNpcIdx18,  "\\script\\NPC\\婴变期地图.lua");  
  
  
  
  
  
  
  
  
  
--SetNpcScript(nNpcIdx9, "\\script\\global\\路人_签到活动大使.lua");

--local nNpcIndex10 = CreateNpc("STR_G_WOMAN_SEXY", "切磋助理专员", 100, 1421, 2990);
		--SetNpcScript(nNpcIndex10, "\\script\\江南区\\泉州\\npc\\城门卫兵.lua");

end

function CreatBattleSignNpc(mapid)
  if (SubWorldID2Idx(mapid) >= 0) then --初级
    local npcindex1 = CreateNpc("城门卫兵", "宋方战场报名官", mapid, 1728, 3083)
    local npcindex2 = CreateNpc("北方男人3", "辽方战场报名官", mapid, 1652, 3174)
    if mapid == 806 then
      SetNpcScript(npcindex1, "\\script\\newbattles\\song_primary_npc.lua")
      SetNpcScript(npcindex2, "\\script\\newbattles\\liao_primary_npc.lua")
    else
      SetNpcScript(npcindex1, "\\script\\battles\\battlejoin1.lua")
      SetNpcScript(npcindex2, "\\script\\battles\\battlejoin2.lua")
    end;

    local npcindex3 = CreateNpc("中年瘦官吏1", "车夫", mapid, 1728, 3065)
    SetNpcScript(npcindex3, "\\script\\global\\特殊用地\\宋辽报名点\\npc\\song_shop.lua")

    local npcindex4 = CreateNpc("北方男人2", "车夫", mapid, 1634, 3175)
    SetNpcScript(npcindex4, "\\script\\global\\特殊用地\\宋辽报名点\\npc\\jin_shop.lua")
    ------------------

    local npcindex7 = CreateNpc("中原马车船夫", "车夫", mapid, 1754, 3040)
    SetNpcScript(npcindex7, "\\script\\global\\特殊用地\\宋辽报名点\\npc\\song_transport.lua")

    local npcindex8 = CreateNpc("吐蕃马车船夫", "车夫 phe Liêu", mapid, 1639, 3200)
    SetNpcScript(npcindex8, "\\script\\global\\特殊用地\\宋辽报名点\\npc\\jin_transport.lua")
  end
end

function AddNpcCd()
  local npcIndexGbdz = CreateNpc("丐帮门人", "丐帮弟子", 209, 1701, 3111);
  SetNpcScript(npcIndexGbdz, "\\script\\中原一区\\丐帮\\npc\\丐帮弟子.lua");
  
  local nNpcIdx = CreateNpc("西南马车船夫", "兑换商店", 100, 1423, 2986);
  SetNpcScript(nNpcIdx,"\\script\\NPC\\装备升级.lua");
  
  local npcIndexBm = CreateNpc("素仙秋若水对话", "佛BUFF", 100,1433,2996);	--BJ
  SetNpcScript(npcIndexBm, "\\script\\auto9yin\\skill\\testbuff.lua");	
  
--  local npcIndexBm = CreateNpc("扛旗完颜宗翰", "神装兑换", 100,1426,3005);	--BJ
--  SetNpcScript(npcIndexBm, "\\script\\NPC\\神装兑换.lua");
  
end;

function AddNpcXy()
  local npcIndexDyx_1 = CreateNpc("能打开的箱子", "毒药箱", 309, 1382, 3186);
  local npcIndexDyx_2 = CreateNpc("能打开的箱子", "毒药箱", 309, 1299, 3193);
  local npcIndexDyx_3 = CreateNpc("能打开的箱子", "毒药箱", 309, 1358, 3016);
  local npcIndexDyx_4 = CreateNpc("能打开的箱子", "毒药箱", 309, 1426, 2916);

  local npcIndexDyx_5 = CreateNpc("能打开的箱子", "毒药箱", 309, 1143, 2931);
  local npcIndexDyx_6 = CreateNpc("能打开的箱子", "毒药箱", 309, 1219, 2910);
  local npcIndexDyx_7 = CreateNpc("能打开的箱子", "毒药箱", 309, 1271, 2974);
  local npcIndexDyx_8 = CreateNpc("能打开的箱子", "毒药箱", 309, 1222, 2985);
  local npcIndexDyx_9 = CreateNpc("能打开的箱子", "毒药箱", 309, 1116, 3020);
  local npcIndexDyx_10 = CreateNpc("能打开的箱子", "毒药箱", 309, 1269, 3092);
  local npcIndexDyx_11 = CreateNpc("能打开的箱子", "毒药箱", 309, 1236, 3147);
  local npcIndexDyx_12 = CreateNpc("能打开的箱子", "毒药箱", 309, 1356, 3149);
  local npcIndexDyx_13 = CreateNpc("能打开的箱子", "毒药箱", 309, 1352, 3087);
  local npcIndexDyx_14 = CreateNpc("能打开的箱子", "毒药箱", 309, 1307, 3079);
  local npcIndexDyx_15 = CreateNpc("能打开的箱子", "毒药箱", 309, 1404, 2968);
  local npcIndexDyx_16 = CreateNpc("能打开的箱子", "毒药箱", 309, 1326, 2949);
  local npcIndexDyx_17 = CreateNpc("能打开的箱子", "毒药箱", 309, 1386, 2926);
  local npcIndexDyx_18 = CreateNpc("能打开的箱子", "毒药箱", 309, 1428, 2966);
  local npcIndexDyx_19 = CreateNpc("能打开的箱子", "毒药箱", 309, 1501, 2915);
  local npcIndexDyx_20 = CreateNpc("能打开的箱子", "毒药箱", 309, 1525, 2935);
  local npcIndexDyx_21 = CreateNpc("能打开的箱子", "毒药箱", 309, 1573, 2979);
  local npcIndexDyx_22 = CreateNpc("能打开的箱子", "毒药箱", 309, 1552, 3028);
  local npcIndexDyx_23 = CreateNpc("能打开的箱子", "毒药箱", 309, 1539, 3110);
  local npcIndexDyx_24 = CreateNpc("能打开的箱子", "毒药箱", 309, 1571, 3166);
  local npcIndexDyx_25 = CreateNpc("能打开的箱子", "毒药箱", 309, 1540, 3198);
  local npcIndexDyx_26 = CreateNpc("能打开的箱子", "毒药箱", 309, 1501, 3174);
  local npcIndexJwyh = CreateNpc("九尾银狐", "九尾银狐", 324, 1822, 3005);
  SetNpcScript(npcIndexJwyh, "\\script\\中原二区\\七星洞一层\\npc\\九尾银狐.lua");

  local npcIndexYlby = CreateNpc("伏牛山大王", "伏牛山大王", 322, 1491, 3323);
  SetNpcScript(npcIndexYlby, "\\script\\中原二区\\龙虎洞一层\\npc\\伏牛山大王.lua");
  local npcIndexZh1 = CreateNpc("西夏咒师", "西夏咒师言不悔", 311, 1352, 3117);
  SetNpcScript(npcIndexZh1, "\\script\\中原二区\\伏牛山\\npc\\西夏咒师.lua");

  local npcIndexZh2 = CreateNpc("西夏咒师", "西夏咒师言不悔", 311, 1439, 3144);
  SetNpcScript(npcIndexZh2, "\\script\\中原二区\\伏牛山\\npc\\西夏咒师.lua");

  local npcIndexZh3 = CreateNpc("西夏咒师", "西夏咒师言不悔", 311, 1442, 3033);
  SetNpcScript(npcIndexZh3, "\\script\\中原二区\\伏牛山\\npc\\西夏咒师.lua");
end;

function AddNpcYz()
  local npcIndexLs = CreateNpc("雷胜尸体", "雷胜的尸体", 111, 1849, 2887);
  SetNpcScript(npcIndexLs, "\\script\\江南区\\清溪洞\\npc\\雷胜的尸体.lua");
  local npcIndexLshw1 = CreateNpc("雷胜尸体", "雷胜的尸体", 111, 1854, 2887);
  local npcIndexLshw2 = CreateNpc("雷胜尸体", "雷胜的尸体", 111, 1847, 2889);
  local npcIndexLshw3 = CreateNpc("雷胜尸体", "雷胜的尸体", 111, 1851, 2877);
  local npcIndexBg = CreateNpc("破袋子", "破袋子", 107, 1573, 2939);
  local npcIndexTn = CreateNpc("侠女", "唐宁", 107, 1417, 2946);
  SetNpcScript(npcIndexTn, "\\script\\江南区\\武夷山\\npc\\唐宁.lua");
  local npcIndexLjy = CreateNpc("游方相士", "李进勇", 150, 1767, 3111);
  SetNpcScript(npcIndexLjy, "\\script\\江南区\\扬州\\npc\\李进勇.lua");
  local npcIndexLxq = CreateNpc("云游道人", "刘玄清", 150, 1579, 3110);
  SetNpcScript(npcIndexLxq, "\\script\\江南区\\扬州\\npc\\刘玄清.lua");
  local npcIndexQr = CreateNpc("老板娘", "秋蓉", 150, 1678, 3028);
  SetNpcScript(npcIndexQr, "\\script\\江南区\\扬州\\npc\\秋蓉.lua");
  local npcIndexHql = CreateNpc("上古火麒麟", "上古火麒麟", 113, 1669, 3225);
  SetNpcScript(npcIndexHql, "\\script\\江南区\\两水洞二层\\npc\\火麒麟.lua");
  local npcIndexThj = CreateNpc("雷胜尸体", "雷胜尸体", 113, 1668, 3230);
  local npcIndexJt01 = CreateNpc("雷胜护卫尸体", "雷胜护卫尸体", 113, 1669, 3231);
  local npcIndexJt02 = CreateNpc("雷胜护卫尸体", "雷胜护卫尸体", 113, 1664, 3225);
  local npcIndexJt03 = CreateNpc("雷胜护卫尸体", "雷胜护卫尸体", 113, 1670, 3224);
  local npcIndexJt04 = CreateNpc("雷胜护卫尸体", "雷胜护卫尸体", 113, 1661, 3231);
  local npcIndexWyq = CreateNpc("普通贵妇", "邬远晴", 108, 1585, 3195);
  SetNpcScript(npcIndexWyq, "\\script\\江南区\\泉州府北\\npc\\邬远晴.lua");
  local npcIndexYg = CreateNpc("鱼怪头目", "鱼怪头目", 103, 1673, 3431);
  SetNpcScript(npcIndexYg, "\\script\\江南区\\东海海滨一\\npc\\鱼怪头目.lua");
end;


function init_xc_ls_sq()
	-- \script\item\xiancao.lua 注意：此表应该与该文件内的表保持一致！
	local tXclInfo =
	{
	{2, 1, 1012, 7200, 100, "蓬莱仙水",1},
	{2, 1, 1052, 7200, 120, "蓬莱露水",1.2},
	{2, 0, 109,  7200, 150, "蓬莱仙露",1.5},
	{2, 1, 1013, 7200, 200, "蓬莱仙丹",2},
	}
	for index, value in tXclInfo do
		InitXclSpeed(index, value[5])
	end

	-- \script\item\item_billing\shengwangwan.lua 注意：此表应该与该文件内的表保持一致！
	local tLsInfo =
	{
		{2, 1, 1064, 480, 1, "六神丸"},
		{2, 1, 1065, 480, 2, "强效六神丸"},
		{2, 1, 1066, 480, 3, "六神仙丹"},
	}
	for index, value in tLsInfo do
		InitLiushenSpeed(index, value[5])
	end
	InitLiushenInterval(6)

	-- \script\item\item_billing\sanqingwan.lua 注意：此表应该与该文件内的表保持一致！
	local tSqInfo =
	{
		{2, 1, 1097, 480, 1, "行气散"},
		{2, 1, 1098, 480, 2, "无常散"},
		{2, 1, 1099, 480, 3, "九转熊蛇丸"},
	}
	for index, value in tSqInfo do
		InitSanqinSpeed(index, value[5])
	end
	InitSanqinInterval(20)
end




function AddNpcWeekEnd()
  local npcIndexZzd = CreateNpc("宋将军", "周末活动大使", 200, 1380, 2872);
  SetNpcScript(npcIndexZzd, "\\script\\task\\WeekEnd\\甄子丹.lua");

  local npcXyZzd = CreateNpc("宋将军", "周末活动大使", 350, 1452, 2967);
  SetNpcScript(npcXyZzd, "\\script\\task\\WeekEnd\\甄子丹.lua");

  local npcXyBm1 = CreateNpc("城门卫兵", "兵马指挥使", 350, 1503, 3024);
  SetNpcScript(npcXyBm1, "\\script\\task\\WeekEnd\\兵马指挥使.lua");

  local npcYzZzd = CreateNpc("宋将军", "周末活动大使", 150, 1714, 3137);
  SetNpcScript(npcYzZzd, "\\script\\task\\WeekEnd\\甄子丹.lua");

  local npcYzBm1 = CreateNpc("城门卫兵", "兵马指挥使", 150, 1682, 3161);
  SetNpcScript(npcYzBm1, "\\script\\task\\WeekEnd\\兵马指挥使.lua");
  	
  local nNpcIdx = CreateNpc("宋将军", "大宋战场报名官",100,1393,3005);
  SetNpcScript(nNpcIdx,"\\script\\中原一区\\汴京\\npc\\赵延年.lua");
	
  local nNpcIdx = CreateNpc("豪华甄子丹", "大辽战场报名官",100,1401,3013);
  SetNpcScript(nNpcIdx,"\\script\\中原一区\\汴京\\npc\\萧远楼.lua");
  
  


  --local npcIndexBm = CreateNpc("城门卫兵", "兵马指挥使", 100, 1423, 2985)

  --倭寇地图的初始化NPC
  local npc1 = CreateNpc("城门卫兵", "前线将领", 951, 1333, 2844);
  SetNpcScript(npc1, "\\script\\task\\WeekEnd\\man_killwk.lua");
  local npc2 = CreateNpc("城门卫兵", "前线将领", 952, 1333, 2844);
  SetNpcScript(npc2, "\\script\\task\\WeekEnd\\man_killwk.lua");
  local npc3 = CreateNpc("城门卫兵", "前线将领", 953, 1333, 2844);
  SetNpcScript(npc3, "\\script\\task\\WeekEnd\\man_killwk.lua");
  local npc4 = CreateNpc("城门卫兵", "前线将领", 954, 1333, 2844);
  SetNpcScript(npc4, "\\script\\task\\WeekEnd\\man_killwk.lua");
  local npc5 = CreateNpc("城门卫兵", "前线将领", 955, 1333, 2844);
  SetNpcScript(npc5, "\\script\\task\\WeekEnd\\man_killwk.lua");
  local npc6 = CreateNpc("城门卫兵", "前线将领", 956, 1333, 2844);
  SetNpcScript(npc6, "\\script\\task\\WeekEnd\\man_killwk.lua");
  local npc7 = CreateNpc("城门卫兵", "前线将领", 957, 1333, 2844);
  SetNpcScript(npc7, "\\script\\task\\WeekEnd\\man_killwk.lua");
  local npc8 = CreateNpc("城门卫兵", "前线将领", 958, 1333, 2844);
  SetNpcScript(npc8, "\\script\\task\\WeekEnd\\man_killwk.lua");
  local npc9 = CreateNpc("城门卫兵", "前线将领", 959, 1333, 2844);
  SetNpcScript(npc9, "\\script\\task\\WeekEnd\\man_killwk.lua");
  local npc10 = CreateNpc("城门卫兵", "前线将领", 960, 1333, 2844);
  SetNpcScript(npc10, "\\script\\task\\WeekEnd\\man_killwk.lua");

--  local liguan1 = CreateNpc("紫清上人", "礼官", 100, 1512, 2990);
--  SetNpcScript(liguan1, "\\script\\中原一区\\汴京\\npc\\大内总管.lua");

--  local liguan2 = CreateNpc("紫清上人", "礼官", 300, 1787, 3497);
--  SetNpcScript(liguan2, "\\script\\中原一区\\汴京\\npc\\大内总管.lua")
  --AddWk(15, 10);
end;

function AddNpcXl()
  local npcIndexSl = CreateNpc("少林僧人", "出关传送人", 814, 1626, 3149); --修炼地图的少林传送人
  SetNpcScript(npcIndexSl, "\\script\\task\\practice\\出关传送人.lua");

  local npcIndexWd = CreateNpc("武当门人", "出关传送人", 812, 1622, 3093); --修炼地图的武当传送人
  SetNpcScript(npcIndexWd, "\\script\\task\\practice\\出关传送人.lua");

  local npcIndexEm = CreateNpc("峨嵋门人", "出关传送人", 816, 1626, 3149); --修炼地图的峨嵋传送人
  SetNpcScript(npcIndexEm, "\\script\\task\\practice\\出关传送人.lua");

  local npcIndexGb = CreateNpc("丐帮门人", "出关传送人", 815, 1373, 3118); --修炼地图的丐帮传送人
  SetNpcScript(npcIndexGb, "\\script\\task\\practice\\出关传送人.lua");

  local npcIndexTm = CreateNpc("唐门门人新", "出关传送人", 813, 1677, 2983); --修炼地图的唐门传送人
  SetNpcScript(npcIndexTm, "\\script\\task\\practice\\出关传送人.lua");

  local npcIndexYm = CreateNpc("城门卫兵", "v", 817, 1457, 2972); --修炼地图的杨门传送人
  SetNpcScript(npcIndexYm, "\\script\\task\\practice\\出关传送人.lua");

  local npcIndexWp = CreateNpc("五毒护法", "出关传送人", 422, 1628, 3508); --修炼地图五毒传送人
  SetNpcScript(npcIndexWp, "\\script\\task\\practice\\出关传送人.lua");
end;

function AddNpcQz()--泉州NPC
  local npcIndexLfs = CreateNpc("村中少年", "李丰收", 100, 1607, 2970);
  SetNpcScript(npcIndexLfs, "\\script\\中原二区\\成都\\npc\\收耕学习.lua");

  local npcIndexLys = CreateNpc("游方医生", "林药师", 100, 1558, 2958);
  SetNpcScript(npcIndexLys, "\\script\\中原一区\\汴京\\npc\\采药学习.lua");

  --local npcIndexLds = CreateNpc("老板娘", "雁门关传送使者", 100, 1444, 2945);
  --SetNpcScript(npcIndexLds, "\\script\\江南区\\泉州\\npc\\雁门关传送.lua");

 --local npcIndexLds = CreateNpc("STR_G_WOMAN_AMORETTO", "升阶喵", 100, 1416, 2938);
  --SetNpcScript(npcIndexLds, "\\script\\江南区\\泉州\\npc\\普通贵妇.lua");

 -- local npcIndexchurchman3 = CreateNpc("中原当铺老板", "店铺管理人", 100, 1434, 2971);
 -- SetNpcScript(npcIndexchurchman3, "\\script\\global\\路人_装备兑换使者.lua");

--local npcIndexchurchman4 = CreateNpc("战旗·火", "某帮会战旗", 100, 1544, 2883);
 -- SetNpcScript(npcIndexchurchman4, "\\script\\江南区\\泉州\\npc\\帮会火涯传送.lua");

--local npcIndexchurchman5 = CreateNpc("战旗·山", "某帮会战旗", 100, 1528, 2867);
  --SetNpcScript(npcIndexchurchman5, "\\script\\江南区\\泉州\\npc\\帮会山涯传送.lua");

end;

function AddXsTg()
  local npcIndexCd = CreateNpc("教书的", "新手推广员", 300, 1638, 3575);
  SetNpcScript(npcIndexCd, "\\script\\中原二区\\成都\\npc\\新手推广员.lua");

  local npcIndexQz = CreateNpc("教书的", "新手推广员", 100, 1451, 2821);
  SetNpcScript(npcIndexQz, "\\script\\江南区\\泉州\\npc\\新手推广员.lua");

  local npcIndexBj = CreateNpc("教书的", "新手推广员", 200, 1159, 2839);
  SetNpcScript(npcIndexBj, "\\script\\中原一区\\汴京\\npc\\新手推广员.lua");
end;

function AddTl()
  local npcIndex = CreateNpc("官府衙役", "官府衙役", 701, 1376, 3143);
  SetNpcScript(npcIndex, "\\script\\task\\prison\\jailer_npc.lua");
  npcIndex = CreateNpc("官府衙役", "捕快", 200, 1397, 2653);
  SetNpcScript(npcIndex, "\\script\\task\\prison\\gaoler_npc.lua");
end;

function AddWk(nDistanceX, nDistanceY)
  rect_table = {
    { 1294, 2854, 1501, 3119 },
    { 1294, 3119, 1482, 3169 },
    { 1508, 2973, 1534, 3034 },
    { 1534, 2842, 1578, 2894 },
    { 1554, 2901, 1580, 2908 },
    { 1519, 2913, 1538, 2926 }
  };
  local sp = { --??à???à??ê??ì???,à???ID,NPC?????ì?
    { 1294, 2854, 907, "倭寇1" },
    { 1294, 2854, 908, "倭寇士兵" },
    { 1294, 2854, 909, "倭寇水兵" },
    { 1294, 2854, 910, "倭寇陆兵" },
    { 1294, 2854, 911, "倭寇武士" }
  };
  for index, v in sp do
    local nCount = getn(rect_table);
    for i = 1, nCount do
      for nX = rect_table[i][1], rect_table[i][3], nDistanceX do
        for nY = rect_table[i][2], rect_table[i][4], nDistanceY do
          CreateNpc(v[4], v[4], v[3], nX, nY);
        end;
      end;
    end;
  end;
end;

function Addsh()
  local npcIndexshxjqz = CreateNpc("挑担的", "行脚商人", 100, 1462, 2922);
  SetNpcScript(npcIndexshxjqz, "\\script\\中原一区\\汴京\\npc\\行脚商人.lua");

  local npcIndexshxjyz = CreateNpc("挑担的", "行脚商人", 150, 1698, 3203);
  SetNpcScript(npcIndexshxjyz, "\\script\\中原一区\\汴京\\npc\\行脚商人.lua");

  local npcIndexshxy = CreateNpc("中原当铺老板", "商会老板", 350, 1456, 2925);
  SetNpcScript(npcIndexshxy, "\\script\\中原一区\\汴京\\npc\\商会老板.lua");

  local npcIndexshyz = CreateNpc("中原当铺老板", "商会老板", 150, 1636, 3139);
  SetNpcScript(npcIndexshyz, "\\script\\中原一区\\汴京\\npc\\商会老板.lua");

  local npcIndexsmsr = CreateNpc("瘦富家老头", "神秘商人", 200, 1488, 2826);
  SetNpcScript(npcIndexsmsr, "\\script\\中原一区\\汴京\\npc\\神秘商人.lua");
end;

function Addtj()
  local npcIndextjqz = CreateNpc("官府衙役", "捕头", 100, 1518, 2988);
  SetNpcScript(npcIndextjqz, "\\script\\中原二区\\成都\\npc\\捕头.lua");

  local npcIndextjyz = CreateNpc("官府衙役", "捕头", 150, 1739, 3158);
  SetNpcScript(npcIndextjyz, "\\script\\中原二区\\成都\\npc\\捕头.lua");

  local npcIndextjxy = CreateNpc("官府衙役", "捕头", 350, 1507, 2997);
  SetNpcScript(npcIndextjxy, "\\script\\中原二区\\成都\\npc\\捕头.lua");

  local npcIndextjztx = CreateNpc("老年男", "卓天行", 350, 1427, 3024);
  SetNpcScript(npcIndextjztx, "\\script\\中原二区\\襄阳\\npc\\卓天行.lua");
end;

function Addtaohuadao()
  local npcIndextaohuadao1 = CreateNpc("中原马车船夫", "海滨船夫", 104, 1568, 2975);
  SetNpcScript(npcIndextaohuadao1, "\\script\\江南区\\东海海滨二\\npc\\东海海滨2船夫.lua");

  local npcIndextaohuadao2 = CreateNpc("中原马车船夫", "桃花岛船夫", 102, 1459, 3163);
  SetNpcScript(npcIndextaohuadao2, "\\script\\江南区\\桃花岛\\npc\\桃花岛船夫.lua");
end;

function Addcangjian()
  CreateNpcList({
--    { "王安石", "藏剑使者", 300, 1776, 3703, "\\script\\missions\\cangjian_mission\\npc\\藏剑使者.lua" },
--    { "王安石", "藏剑使者", 200, 1229, 2762, "\\script\\missions\\cangjian_mission\\npc\\藏剑使者.lua" },
--    { "王安石", "藏剑使者", 100, 1410, 3011, "\\script\\藏剑山庄\\task_script\\泉州\\藏剑使者.lua" },
--    { "王安石", "藏剑使者", 350, 1395, 2851, "\\script\\missions\\cangjian_mission\\npc\\藏剑使者.lua" },
--    { "王安石", "藏剑使者", 150, 1745, 3119, "\\script\\missions\\cangjian_mission\\npc\\藏剑使者.lua" },
      { "王安石", "藏剑使者", 100, 1410, 3011, "\\script\\新藏剑山庄\\s1山门\\jt_npc.lua" },
--	  { "剑台对话", "无尽之塔", 100, 1417 ,3018, "\\script\\新藏剑山庄\\s0炼妖塔\\jt_npc.lua" },


  });
end

function Addyangmen()
  local npcIndexyangmen1 = CreateNpc("杨延昭", "杨延昭", 219, 1543, 2939);
  SetNpcScript(npcIndexyangmen1, "\\script\\中原一区\\天波杨府\\npc\\杨延昭.lua");

  local npcIndexyangmen2 = CreateNpc("杨排风", "杨排风", 219, 1454, 3107);
  SetNpcScript(npcIndexyangmen2, "\\script\\中原一区\\天波杨府\\npc\\杨排风.lua");

  local npcIndexyangmen3 = CreateNpc("杨宗保", "杨宗保", 219, 1559, 3084);
  SetNpcScript(npcIndexyangmen3, "\\script\\中原一区\\天波杨府\\npc\\杨宗保.lua");

  local npcIndexyangmen4 = CreateNpc("穆桂英", "穆桂英", 219, 1481, 3184);
  SetNpcScript(npcIndexyangmen4, "\\script\\中原一区\\天波杨府\\npc\\穆桂英.lua");

  local npcIndexyangmen5 = CreateNpc("管家", "杨洪", 219, 1634, 3278);
  SetNpcScript(npcIndexyangmen5, "\\script\\中原一区\\天波杨府\\npc\\杨洪.lua");

  local npcIndexyangmen6 = CreateNpc("健康的余太君", "佘太君", 219, 1529, 3137);
  SetNpcScript(npcIndexyangmen6, "\\script\\中原一区\\天波杨府\\npc\\佘太君.lua");

  local npcIndexyangmen7 = CreateNpc("中原储物柜", "中原储物柜", 219, 1599, 3140);
  SetNpcScript(npcIndexyangmen7, "\\script\\中原一区\\天波杨府\\npc\\中原储物柜.lua");
end;

function AddChristmas()
  local npcIndexWilson = CreateNpc("传教士", "威尔逊主教", 100, 1308, 2930); --泉州
  SetNpcScript(npcIndexWilson, "\\script\\online\\zgc_npc_dialog.lua");
  local npcIndexchurchman1 = CreateNpc("传教士", "西洋传教士", 200, 1333, 2811);
  --SetNpcScript(npcIndexchurchman1,"\\script\\online\\zgc_npc_dialog.lua");
  --SetNpcScript(npcIndexchurchman1,"\\script\\online_activites\\2011_11\\activity_02\\missionaries_npc.lua")
  SetNpcScript(npcIndexchurchman1, "\\script\\中原一区\\汴京\\npc\\西洋传教士.lua");
  local npcIndexchurchman2 = CreateNpc("传教士", "西洋传教士", 300, 1707, 3546);
  SetNpcScript(npcIndexchurchman2, "\\script\\中原一区\\汴京\\npc\\西洋传教士.lua");
  local npcIndexRosa = CreateNpc("西洋贵妇", "罗莎", 100, 1526, 2948);


  --local npcIndexchurchman3 = CreateNpc("中原当铺老板", "店铺管理人", 100, 1434, 2971);
 -- SetNpcScript(npcIndexchurchman3, "\\script\\global\\路人_装备兑换使者.lua");
  --SetNpcScript(npcIndexRosa,"\\script\\online\\viet_event\\binhchon_sangtac\\head.lua");
  --SetNpcScript(npcIndexRosa,"\\script\\online_activites\\2011_12\\qingrenjie\\sale_chocolate.lua");
  --SetNpcScript(npcIndexRosa,"\\script\\online_activites\\201202\\zengsongpifeng\\send_pifeng.lua");
  --SetNpcScript(npcIndexRosa,"\\script\\vng\\lasa\\la_sa.lua");
  --SetNpcScript(npcIndexRosa,"\\script\\online\\viet_event\\DuaTopBangHoiLienServer\\DuaTop.lua");
  SetNpcScript(npcIndexRosa, "\\script\\江南区\\泉州\\npc\\罗莎.lua");
end

function Addxinan()
  local npcIndexxinan1 = CreateNpc("蚩火大护法", "蚩火大护法", 417, 1642, 3382);
  SetNpcScript(npcIndexxinan1, "\\script\\西南区\\白水洞二层\\npc\\蚩火大护法.lua");

  local npcIndexxinan2 = CreateNpc("夜叉鸦", "夜叉", 417, 1815, 3412);
  SetNpcScript(npcIndexxinan2, "\\script\\西南区\\白水洞二层\\npc\\夜叉.lua");

  local npcIndexxinan3 = CreateNpc("憎恶", "蚩火僧恶", 416, 1724, 2821);
  SetNpcScript(npcIndexxinan3, "\\script\\西南区\\白水洞一层\\npc\\蚩火僧恶.lua");

  local npcIndexxinan4 = CreateNpc("中年瘦官吏1", "高升泉", 400, 1537, 3050);
  SetNpcScript(npcIndexxinan4, "\\script\\西南区\\大理府\\npc\\高升泉.lua");

  local npcIndexxinan5 = CreateNpc("老板娘", "郑贯之", 400, 1593, 2928);
  SetNpcScript(npcIndexxinan5, "\\script\\西南区\\大理府\\npc\\郑贯之.lua");

  local npcIndexxinan6 = CreateNpc("老年男", "董迦罗", 400, 1522, 2848);
  SetNpcScript(npcIndexxinan6, "\\script\\西南区\\大理府\\npc\\董迦罗.lua");

  local npcIndexxinan7 = CreateNpc("管家", "陈立衡", 400, 1470, 2847);
  SetNpcScript(npcIndexxinan7, "\\script\\西南区\\大理府\\npc\\陈立衡.lua");

  local npcIndexxinan8 = CreateNpc("普通少年男1", "刘典", 400, 1443, 3018);
  SetNpcScript(npcIndexxinan8, "\\script\\西南区\\大理府\\npc\\刘典.lua");

  local npcIndexxinan9 = CreateNpc("狱火狂人", "狱火狂人", 401, 1568, 3085);
  SetNpcScript(npcIndexxinan9, "\\script\\西南区\\点苍山\\npc\\狱火狂人.lua");

  local npcIndexxinan10 = CreateNpc("蚩火教总坛主", "蚩火教总坛主", 413, 1697, 3192);
  SetNpcScript(npcIndexxinan10, "\\script\\西南区\\龙眼洞二层\\npc\\蚩火教总坛主.lua");

  local npcIndexxinan11 = CreateNpc("阿修罗", "阿修罗", 413, 1701, 3474);
  SetNpcScript(npcIndexxinan11, "\\script\\西南区\\龙眼洞二层\\npc\\阿修罗.lua");

  local npcIndexxinan12 = CreateNpc("蚩火大长老", "蚩火大长老", 412, 1553, 2976);
  SetNpcScript(npcIndexxinan12, "\\script\\西南区\\龙眼洞一层\\npc\\蚩火大长老.lua");

  local npcIndexxinan13 = CreateNpc("苗岭勇士", "苗岭勇士", 408, 1321, 3004);
  SetNpcScript(npcIndexxinan13, "\\script\\西南区\\苗岭\\npc\\苗岭勇士.lua");

  local npcIndexxinan14 = CreateNpc("西南男性", "苗岭族长", 408, 1300, 3140);
  SetNpcScript(npcIndexxinan14, "\\script\\西南区\\苗岭\\npc\\苗岭族长.lua");

  local npcIndexxinan15 = CreateNpc("护卫队长", "护卫队长", 409, 1820, 3518);
  SetNpcScript(npcIndexxinan15, "\\script\\西南区\\千寻塔一层\\npc\\护卫队长.lua");

  local npcIndexxinan16 = CreateNpc("乾达婆", "乾达婆", 409, 1849, 3598);
  SetNpcScript(npcIndexxinan16, "\\script\\西南区\\千寻塔一层\\npc\\乾达婆.lua");

  local npcIndexxinan17 = CreateNpc("千寻衲师", "千寻衲师", 410, 1694, 3134);
  SetNpcScript(npcIndexxinan17, "\\script\\西南区\\千寻塔二层\\npc\\千寻衲师.lua");

  local npcIndexxinan18 = CreateNpc("紧那罗", "紧那罗", 410, 1693, 3183);
  SetNpcScript(npcIndexxinan18, "\\script\\西南区\\千寻塔二层\\npc\\紧那罗.lua");

  local npcIndexxinan19 = CreateNpc("驭毒阴姬", "驭毒阴姬", 419, 1774, 3129);
  SetNpcScript(npcIndexxinan19, "\\script\\西南区\\入门迷宫二\\npc\\驭毒阴姬.lua");

  local npcIndexxinan20 = CreateNpc("腐骨毒人", "腐骨毒人", 418, 1512, 2825);
  SetNpcScript(npcIndexxinan20, "\\script\\西南区\\入门迷宫一\\npc\\腐骨毒人.lua");

  local npcIndexxinan21 = CreateNpc("狱火人", "狱火人", 406, 1404, 2770);
  SetNpcScript(npcIndexxinan21, "\\script\\西南区\\武陵山\\npc\\狱火人.lua");

  local npcIndexxinan22 = CreateNpc("半蝶人", "半蝶人", 405, 1555, 2959);
  SetNpcScript(npcIndexxinan22, "\\script\\西南区\\武陵山脚\\npc\\半蝶人.lua");

  local npcIndexxinan23 = CreateNpc("摩呼罗迦", "摩呼罗迦", 402, 1319, 2955);
  SetNpcScript(npcIndexxinan23, "\\script\\西南区\\西双版纳北部\\npc\\摩呼罗迦.lua");

  local npcIndexxinan24 = CreateNpc("大理二皇子", "二皇子段素顺", 403, 1458, 2842);
  SetNpcScript(npcIndexxinan24, "\\script\\西南区\\西双版纳南部\\npc\\大理二皇子.lua");

  local npcIndexxinan25 = CreateNpc("段承恩", "段承恩", 403, 1537, 2967);
  SetNpcScript(npcIndexxinan25, "\\script\\西南区\\西双版纳南部\\npc\\段承恩.lua");

  local npcIndexxinan26 = CreateNpc("苗岭首领", "苗岭首领", 421, 1576, 3469);
  SetNpcScript(npcIndexxinan26, "\\script\\西南区\\燕子洞二层\\npc\\苗岭首领.lua");

  local npcIndexxinan27 = CreateNpc("五毒掌门新", "白莹莹", 407, 1615, 3182);
  SetNpcScript(npcIndexxinan27, "\\script\\西南区\\五毒教\\npc\\白莹莹.lua");

  local npcIndexxinan28 = CreateNpc("蚩火妖妇", "蚩火妖妇", 404, 1346, 3144);
  SetNpcScript(npcIndexxinan28, "\\script\\西南区\\翠烟\\npc\\蚩火妖妇.lua");

  local npcIndexxinan29 = CreateNpc("西南苗人", "勾册", 407, 1572, 3159);
  SetNpcScript(npcIndexxinan29, "\\script\\西南区\\五毒教\\npc\\勾册.lua");

  local npcIndexxinan30 = CreateNpc("西南男性", "方猿", 407, 1549, 3184);
  SetNpcScript(npcIndexxinan30, "\\script\\西南区\\五毒教\\npc\\方猿.lua");

  local npcIndexxinan31 = CreateNpc("五毒教主", "尤榕", 407, 1643, 3233);
  SetNpcScript(npcIndexxinan31, "\\script\\西南区\\五毒教\\npc\\尤榕.lua");

  local npcIndexxinan32 = CreateNpc("五毒教徒", "西图", 407, 1606, 3279);
  SetNpcScript(npcIndexxinan32, "\\script\\西南区\\五毒教\\npc\\西图.lua");

  local npcIndexxinan33 = CreateNpc("西南绸缎庄老板", "柳新竹", 407, 1606, 3220);
  SetNpcScript(npcIndexxinan33, "\\script\\西南区\\五毒教\\npc\\柳新竹.lua");

  local npcIndexxinan34 = CreateNpc("五毒副教主", "吴言", 407, 1594, 3171);
  SetNpcScript(npcIndexxinan34, "\\script\\西南区\\五毒教\\npc\\吴言.lua");

  local npcIndexxinan35 = CreateNpc("五毒副教主", "熊立", 407, 1551, 3265);
  SetNpcScript(npcIndexxinan35, "\\script\\西南区\\五毒教\\npc\\熊立.lua");

  local npcIndexxinan36 = CreateNpc("五毒教徒", "泰光", 407, 1556, 3216);
  SetNpcScript(npcIndexxinan36, "\\script\\西南区\\五毒教\\npc\\泰光.lua");

  local npcIndexxinan37 = CreateNpc("柴凰儿", "柴凰儿", 404, 1570, 2725);
  SetNpcScript(npcIndexxinan37, "\\script\\西南区\\翠烟\\npc\\柴凰儿.lua");

  local npcIndexxinan38 = CreateNpc("扈敏", "扈敏", 404, 1599, 2760);
  SetNpcScript(npcIndexxinan38, "\\script\\西南区\\翠烟\\npc\\扈敏.lua");

  local npcIndexxinan39 = CreateNpc("刘青眉", "刘青眉", 404, 1543, 2693);
  SetNpcScript(npcIndexxinan39, "\\script\\西南区\\翠烟\\npc\\刘青眉.lua");

  local npcIndexxinan40 = CreateNpc("周子雯", "周子雯", 404, 1524, 2719);
  SetNpcScript(npcIndexxinan40, "\\script\\西南区\\翠烟\\npc\\周子雯.lua");

  local npcIndexxinan41 = CreateNpc("胡曼成", "胡曼成", 404, 1577, 2784);
  SetNpcScript(npcIndexxinan41, "\\script\\西南区\\翠烟\\npc\\胡曼成.lua");

  local npcIndexxinan42 = CreateNpc("何谐", "何谐", 404, 1493, 2746);
  SetNpcScript(npcIndexxinan42, "\\script\\西南区\\翠烟\\npc\\何谐.lua");

  local npcIndexxinan43 = CreateNpc("巧巧", "巧巧", 404, 1474, 2838);
  SetNpcScript(npcIndexxinan43, "\\script\\西南区\\翠烟\\npc\\巧巧.lua");

  local npcIndexxinan44 = CreateNpc("西南马车船夫", "大理车夫", 400, 1549, 2882);
  SetNpcScript(npcIndexxinan44, "\\script\\西南区\\大理府\\npc\\大理车夫.lua");

  local npcIndexxinan45 = CreateNpc("西南玉器老板", "饰品店老板", 400, 1497, 2940);
  SetNpcScript(npcIndexxinan45, "\\script\\西南区\\大理府\\npc\\饰品店老板.lua");

  local npcIndexxinan46 = CreateNpc("中原储物柜", "物品保管人", 400, 1553, 2914);
  SetNpcScript(npcIndexxinan46, "\\script\\西南区\\大理府\\npc\\物品保管人北.lua");

  local npcIndexxinan47 = CreateNpc("西南当铺老板", "酒楼老板", 400, 1524, 2894);
  SetNpcScript(npcIndexxinan47, "\\script\\西南区\\大理府\\npc\\酒楼老板.lua");

--  local npcIndexxinan48 = CreateNpc("紫清上人", "礼官", 400, 1506, 2847);
--  SetNpcScript(npcIndexxinan48, "\\script\\中原一区\\汴京\\npc\\大内总管.lua");

  local npcIndexxinan49 = CreateNpc("吐蕃药店掌柜", "杂货店老板", 400, 1511, 2955);
  SetNpcScript(npcIndexxinan49, "\\script\\西南区\\大理府\\npc\\杂货店老板.lua");

  local npcIndexxinan50 = CreateNpc("程颐", "商会老板", 400, 1486, 2924);
  SetNpcScript(npcIndexxinan50, "\\script\\西南区\\大理府\\npc\\商会老板.lua");

  local npcIndexxinan51 = CreateNpc("西南药店掌柜", "药店老板", 400, 1522, 3007);
  SetNpcScript(npcIndexxinan51, "\\script\\西南区\\大理府\\npc\\药店老板.lua");

  local npcIndexxinan52 = CreateNpc("职能武林盟主1", "门派接引人", 400, 1548, 2981);
  SetNpcScript(npcIndexxinan52, "\\script\\西南区\\大理府\\npc\\门派接引人.lua");

  local npcIndexxinan53 = CreateNpc("西南武器店老板", "男装店老板", 400, 1471, 2956);
  SetNpcScript(npcIndexxinan53, "\\script\\西南区\\大理府\\npc\\男装店老板.lua");

  local npcIndexxinan54 = CreateNpc("西南绸缎庄老板", "女装店老板", 400, 1498, 2969);
  SetNpcScript(npcIndexxinan54, "\\script\\西南区\\大理府\\npc\\女装店老板.lua");

  local npcIndexxinan55 = CreateNpc("西南马车船夫", "大理车夫", 400, 1574, 3110);
  SetNpcScript(npcIndexxinan55, "\\script\\西南区\\大理府\\npc\\大理车夫.lua");

  local npcIndexxinan56 = CreateNpc("中原储物柜", "物品保管人", 400, 1527, 3112);
  SetNpcScript(npcIndexxinan56, "\\script\\西南区\\大理府\\npc\\物品保管人东.lua");

  local npcIndexxinan57 = CreateNpc("西南马车船夫", "大理车夫", 400, 1465, 3110);
  SetNpcScript(npcIndexxinan57, "\\script\\西南区\\大理府\\npc\\大理车夫.lua");

  local npcIndexxinan58 = CreateNpc("中原储物柜", "物品保管人", 400, 1456, 3071);
  SetNpcScript(npcIndexxinan58, "\\script\\西南区\\大理府\\npc\\物品保管人南.lua");

  local npcIndexxinan59 = CreateNpc("中原储物柜", "物品保管人", 407, 1621, 3249);
  SetNpcScript(npcIndexxinan59, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua");

  local npcIndexxinan60 = CreateNpc("中原武器店老板", "武器店老板", 400, 1566, 3005);
  SetNpcScript(npcIndexxinan60, "\\script\\西南区\\大理府\\npc\\武器店老板.lua");

  local npcIndexxinan61 = CreateNpc("中原武器店老板", "制帽技能", 350, 1546, 2930);
  SetNpcScript(npcIndexxinan61, "\\script\\中原二区\\襄阳\\npc\\制帽技能.lua");

  local npcIndexxinan62 = CreateNpc("苗族少女", "紫娟姑娘", 400, 1409, 2980);
  SetNpcScript(npcIndexxinan62, "\\script\\西南区\\大理府\\npc\\制裤技能.lua");

  local npcIndexxinan63 = CreateNpc("云游道人", "莫君道长", 100, 1390, 2965);
  SetNpcScript(npcIndexxinan63, "\\script\\江南区\\泉州\\npc\\集灵技能.lua");

  local npcIndexxinan64 = CreateNpc("职能武林盟主1", "门派接引人", 350, 1434, 2963);
  SetNpcScript(npcIndexxinan64, "\\script\\西南区\\大理府\\npc\\门派接引人.lua");

  local npcIndexxinan65 = CreateNpc("职能武林盟主1", "门派接引人", 150, 1723, 3143);
  SetNpcScript(npcIndexxinan65, "\\script\\西南区\\大理府\\npc\\门派接引人.lua");
end;

function AddCheFu() --采集地图车夫
  local npcIndex = CreateNpc("中原马车船夫", "车夫", 714, 1425, 2847);
  SetNpcScript(npcIndex, "\\script\\世界地图\\南槐谷\\npc\\车夫.lua");
  npcIndex = CreateNpc("中原马车船夫", "车夫", 714, 1585, 3166);
  SetNpcScript(npcIndex, "\\script\\世界地图\\南槐谷\\npc\\车夫.lua");

  npcIndex = CreateNpc("中原马车船夫", "车夫", 719, 1624, 3269);
  SetNpcScript(npcIndex, "\\script\\世界地图\\含幽谷\\npc\\车夫.lua");
  npcIndex = CreateNpc("中原马车船夫", "Xa phu", 719, 1785, 3516);
  SetNpcScript(npcIndex, "\\script\\世界地图\\含幽谷\\npc\\车夫.lua");

  npcIndex = CreateNpc("中原马车船夫", "车夫", 724, 1656, 3554);
  SetNpcScript(npcIndex, "\\script\\世界地图\\轩辕谷\\npc\\车夫.lua");
  npcIndex = CreateNpc("中原马车船夫", "车夫", 724, 1814, 3554);
  SetNpcScript(npcIndex, "\\script\\世界地图\\轩辕谷\\npc\\车夫.lua");
end

function AddDragonBoatDay() -- 龙舟
  local npcIndex = CreateNpc("职能武林盟主1", "龙舟大使屈一舟", 100, 1465, 2794);
  SetNpcScript(npcIndex, "\\script\\online\\dragonboat06\\room_manager.lua");
  npcIndex = CreateNpc("职能武林盟主1", "龙舟大使屈一舟", 200, 1170, 2828);
  SetNpcScript(npcIndex, "\\script\\online\\dragonboat06\\room_manager.lua");
  npcIndex = CreateNpc("职能武林盟主1", "龙舟大使屈一舟", 300, 1640, 3526);
  SetNpcScript(npcIndex, "\\script\\online\\dragonboat06\\room_manager.lua");

  for i = 0, 7 do
    npcIndex = CreateNpc("职能武林盟主1", "龙舟大使屈一舟", 1070 + i, 2051, 3249);
    SetNpcScript(npcIndex, "\\script\\online\\dragonboat06\\room_worker.lua");
  end;
  for i = 0, 7 do
    npcIndex = CreateNpc("职能武林盟主1", "龙舟大使屈一舟", 2070 + i, 2051, 3249);
    SetNpcScript(npcIndex, "\\script\\online\\dragonboat06\\room_worker.lua");
  end;
  for i = 0, 7 do
    npcIndex = CreateNpc("职能武林盟主1", "龙舟大使屈一舟", 3070 + i, 2051, 3249);
    SetNpcScript(npcIndex, "\\script\\online\\dragonboat06\\room_worker.lua");
  end;
end;

function AddTxNpc()
  local npcIndex = CreateNpc("武当掌门", "神游真人", 200, 1151, 2850)
	SetNpcScript(npcIndex, "\\script\\missions\\taixu_mission\\空空和尚.lua")
    npcIndex = CreateNpc("武当掌门", "神游真人", 300, 1975, 3552)
    SetNpcScript(npcIndex, "\\script\\missions\\taixu_mission\\空空和尚.lua")
    npcIndex = CreateNpc("武当掌门", "神游真人", 100, 1396, 2996)
    SetNpcScript(npcIndex, "\\script\\missions\\taixu_mission\\空空和尚.lua")
--  SetNpcScript(npcIndex, "\\script\\太虚幻境\\神游真人.lua")
end

function ZoneInit(nMapid)
  --动态加上Trap
  for i = 1515, 1570 do
    AddMapTrap(nMapid, i * 32, 3235 * 32, "\\script\\太虚幻境\\trap_冰雪天地.lua")
  end

  for i = 1515, 1570 do
    AddMapTrap(nMapid, i * 32, 3330 * 32, "\\script\\太虚幻境\\trap_冰雪天地.lua")
  end

  for i = 3235, 3330 do
    AddMapTrap(nMapid, 1515 * 32, i * 32, "\\script\\太虚幻境\\trap_冰雪天地.lua")
  end

  for i = 3235, 3330 do
    AddMapTrap(nMapid, 1570 * 32, i * 32, "\\script\\太虚幻境\\trap_冰雪天地.lua")
  end

  -----------------------------------------------------------------------------------

  for i = 1600, 1650 do
    AddMapTrap(nMapid, i * 32, 3230 * 32, "\\script\\太虚幻境\\trap_江南春色.lua")
  end

  for i = 1600, 1650 do
    AddMapTrap(nMapid, i * 32, 3330 * 32, "\\script\\太虚幻境\\trap_江南春色.lua")
  end

  for i = 3230, 3330 do
    AddMapTrap(nMapid, 1600 * 32, i * 32, "\\script\\太虚幻境\\trap_江南春色.lua")
  end

  for i = 3230, 3330 do
    AddMapTrap(nMapid, 1650 * 32, i * 32, "\\script\\太虚幻境\\trap_江南春色.lua")
  end

  -----------------------------------------------------------------------------------

  for i = 1515, 1570 do
    AddMapTrap(nMapid, i * 32, 3395 * 32, "\\script\\太虚幻境\\trap_熔岩地狱.lua")
  end

  for i = 1515, 1570 do
    AddMapTrap(nMapid, i * 32, 3495 * 32, "\\script\\太虚幻境\\trap_熔岩地狱.lua")
  end

  for i = 3395, 3495 do
    AddMapTrap(nMapid, 1515 * 32, i * 32, "\\script\\太虚幻境\\trap_熔岩地狱.lua")
  end

  for i = 3395, 3495 do
    AddMapTrap(nMapid, 1570 * 32, i * 32, "\\script\\太虚幻境\\trap_熔岩地狱.lua")
  end

  -----------------------------------------------------------------------------------

  for i = 1600, 1650 do
    AddMapTrap(nMapid, i * 32, 3390 * 32, "\\script\\太虚幻境\\trap_瀚海黄沙.lua")
  end

  for i = 1600, 1650 do
    AddMapTrap(nMapid, i * 32, 3500 * 32, "\\script\\太虚幻境\\trap_瀚海黄沙.lua")
  end

  for i = 3390, 3500 do
    AddMapTrap(nMapid, 1600 * 32, i * 32, "\\script\\太虚幻境\\trap_瀚海黄沙.lua")
  end

  for i = 3390, 3500 do
    AddMapTrap(nMapid, 1650 * 32, i * 32, "\\script\\太虚幻境\\trap_瀚海黄沙.lua")
  end
end

function Addfengdutrap()
  for i = 1587, 1592 do
    AddMapTrap(307, i * 32, 2687 * 32, "\\script\\中原二区\\丰都\\trap\\丰都to十八层地狱.lua")
  end

  for i = 1587, 1592 do
    AddMapTrap(307, i * 32, 2686 * 32, "\\script\\中原二区\\丰都\\trap\\丰都to十八层地狱.lua")
  end
end

function Addmenpaibuchong()
  for i = 1625, 1630 do
    AddMapTrap(303, i * 32, 3180 * 32, "\\script\\中原二区\\峨嵋\\trap\\进峨嵋.lua")
  end

  for i = 1571, 1577 do
    AddMapTrap(209, i * 32, 3217 * 32, "\\script\\中原一区\\丐帮\\trap\\进丐帮.lua")
  end

  for i = 1585, 1591 do
    AddMapTrap(407, i * 32, 3287 * 32, "\\script\\西南区\\五毒教\\trap\\入五毒教.lua")
  end

  for i = 1891, 1896 do
    AddMapTrap(312, i * 32, 3422 * 32, "\\script\\中原二区\\武当\\trap\\进武当.lua")
  end
end

function AddXinshou()
  local npcIndex = CreateNpc("邵雍", "新手指引", 200, 1397, 2849)
  SetNpcScript(npcIndex, "\\script\\task\\teach\\新手指引npc.lua")
  npcIndex = CreateNpc("邵雍", "新手指引", 300, 1750, 3524)
  SetNpcScript(npcIndex, "\\script\\task\\teach\\新手指引npc.lua")
  npcIndex = CreateNpc("邵雍", "新手指引", 100, 1440, 2964)
  SetNpcScript(npcIndex, "\\script\\task\\teach\\新手指引npc.lua")
  npcIndex = CreateNpc("邵雍", "新手指引", 350, 1452, 2991)
  SetNpcScript(npcIndex, "\\script\\task\\teach\\新手指引npc.lua")
  npcIndex = CreateNpc("邵雍", "新手指引", 150, 1694, 3146)
  SetNpcScript(npcIndex, "\\script\\task\\teach\\新手指引npc.lua")
end

function CreateGatherNpc()
  local nIndex = 0
  nIndex = CreateNpc("游方医生", "游方医生", 724, 1737, 3377)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")

  nIndex = CreateNpc("游方医生", "游方医生", 714, 1500, 3018)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")

  nIndex = CreateNpc("游方医生", "游方医生", 719, 1708, 3376)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")

  nIndex = CreateNpc("中原马车船夫", "中原马车船夫", 710, 1711, 3395)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")

  nIndex = CreateNpc("中原马车船夫", "中原马车船夫", 715, 1500, 2992)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")

  nIndex = CreateNpc("中原马车船夫", "中原马车船夫", 720, 1727, 3346)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")

  nIndex = CreateNpc("村中少年", "李丰收", 713, 1481, 2944)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")

  nIndex = CreateNpc("村中少年", "李丰收", 718, 1703, 3410)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")

  nIndex = CreateNpc("村中少年", "李丰收", 723, 1701, 3456)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")

  nIndex = CreateNpc("中原武器店老板", "中原武器店老板", 711, 1721, 3373)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")

  nIndex = CreateNpc("中原武器店老板", "中原武器店老板", 716, 1707, 3038)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")

  nIndex = CreateNpc("中原武器店老板", "中原武器店老板", 721, 1682, 3336)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")

  nIndex = CreateNpc("驯兽师", "驯兽师", 712, 1480, 2919)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")

  nIndex = CreateNpc("妇女2", "妇女2", 717, 1744, 2957)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")

  nIndex = CreateNpc("驯兽师", "驯兽师", 722, 1755, 3430)
  SetNpcScript(nIndex, "\\script\\tishencaiji\\tishen_npc.lua")
end

--====================================村长的自动函数================================================
--*****************************村长自动执行函数主函数*************************
function zgc_auto_fun_main()
  ZgcNpcCreate()        --NPCì???????
  randomseed(GetTime()) --??????ì?è???
end

function ZgcNpcCreate()
  local npc_index = 0
  --******************************增加战场报名npc*************************
--  npc_index = CreateNpc("素还真", "战场接引人", 200, 1347, 2863);
--  SetNpcScript(npc_index, "\\script\\online\\viet_event\\Battle_TieuPhuong\\TieuPhuong.lua")
--  npc_index = CreateNpc("火器房主管", "战场接引人", 200, 1377, 2895);
--  SetNpcScript(npc_index, "\\script\\中原一区\\汴京\\npc\\萧远楼.lua")
  --*****************************NPC信息表*********************************
  local zgc_npc_inf = {
    --华山传出NPC
    --角色删除功能NPC
    { "谪臣", "武林隐士", 200, 1313, 2686, "\\script\\online\\zgc_npc_dialog.lua" },
    --结婚二期
    { "李师师", "巧女", 150, 1588, 3143, "\\script\\task\\marriage\\qiao_girl.lua" },
    --帮会攻城战资源保护相关NPC
    { "资源宝箱", "资源宝箱", 304, 1532, 2892, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 304, 1543, 2897, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 304, 1533, 2913, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 304, 1540, 2998, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 304, 1551, 2997, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 304, 1551, 3014, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 304, 1541, 3015, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 304, 1505, 2980, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 304, 1494, 2980, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 304, 1493, 2994, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 308, 1451, 3180, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 308, 1442, 3181, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 308, 1451, 3167, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 308, 1501, 3124, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 308, 1490, 3122, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 308, 1490, 3104, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 308, 1500, 3104, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 308, 1433, 3078, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 308, 1421, 3076, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    { "资源宝箱", "资源宝箱", 308, 1421, 3058, "\\script\\gongcheng\\npc\\conf_res_protect.lua" },
    --会试
--   { "武当掌门", "龙光真人", 500, 1633, 3185, "\\script\\online_activites\\reborn\\effect\\npc\\npc_add_effect.lua" },
    { "宋军都尉(玉门关)", "密探", 500, 1759, 3142, "\\script\\missions\\northwest_mission\\npc\\npc_log_in.lua" },
  }

  for i = 1, getn(zgc_npc_inf) do
    npc_index = CreateNpc(zgc_npc_inf[i][1], zgc_npc_inf[i][2], zgc_npc_inf[i][3], zgc_npc_inf[i][4], zgc_npc_inf[i][5])
    SetNpcScript(npc_index, zgc_npc_inf[i][6])
    --资源保护的时候需要把箱子索引的值初始设置为0
    if zgc_npc_inf[i][2] == "资源宝箱" then
      SetUnitCurStates(npc_index, 2, 1)
      SetUnitCurStates(npc_index, 4, 0)
      SetUnitCurStates(npc_index, 5, 0)
    end
  end

  CreateNpcList({
    --明教相关
    { "方腊", "方腊", 152, 1452, 3008, "\\script\\江南区\\明教\\npc\\方腊.lua" },
    { "侯盾", "侯盾", 152, 1508, 2956, "\\script\\江南区\\明教\\npc\\侯盾.lua" },
    { "王寅", "王寅", 152, 1560, 3025, "\\script\\江南区\\明教\\npc\\王寅.lua" },
    { "石宝", "石宝", 152, 1349, 2870, "\\script\\江南区\\明教\\npc\\石宝.lua" },
    { "司行方", "司行方", 152, 1455, 3132, "\\script\\江南区\\明教\\npc\\司行方.lua" },
    { "邓元觉", "邓元觉", 152, 1284, 2748, "\\script\\江南区\\明教\\npc\\邓元觉.lua" },
    { "厉天闰", "厉天闰", 152, 1397, 3059, "\\script\\江南区\\明教\\npc\\厉天闰.lua" },
    { "方七佛", "方七佛", 152, 1480, 3038, "\\script\\江南区\\明教\\npc\\方七佛.lua" },
    { "方百花", "方百花", 152, 1686, 3284, "\\script\\江南区\\明教\\npc\\方百花.lua" },
    { "明教弟子", "出关传送人", 153, 1779, 3452, "\\script\\task\\practice\\出关传送人.lua" },
    { "中原储物柜", "物品保管人", 152, 1508, 3074, "\\script\\江南区\\明教\\npc\\物品保管人.lua" },
    { "中原储物柜", "物品保管人", 152, 1508, 3074, "\\script\\西南区\\翠烟\\npc\\物品保管人.lua" },
    --翠烟相关
    { "桃花树", "桃花树", 404, 1462, 2835, "\\script\\西南区\\翠烟\\npc\\桃花树.lua" },
    { "柴风儿", "柴风儿", 404, 1552, 2815, "\\script\\西南区\\翠烟\\npc\\柴风儿.lua" },
    { "巧巧", "巧巧", 423, 1497, 2950, "\\script\\task\\practice\\出关传送人.lua" },
    { "少年女1", "物品保管人", 404, 1537, 2758, "\\script\\西南区\\翠烟\\npc\\物品保管人.lua" },
    --昆仑相关
    --		{"天元法阵石柱","天元法阵石柱,509,1577,3098,"\\script\\西北区\\昆仑\\npc\\石柱.lua"},
    { "天元法阵石柱", "天元法阵石柱", 509, 1587, 3099, "\\script\\西北区\\昆仑\\npc\\石柱.lua" },
    { "天元法阵石柱", "天元法阵石柱", 509, 1589, 3115, "\\script\\西北区\\昆仑\\npc\\石柱.lua" },
    { "天元法阵石柱", "天元法阵石柱", 509, 1580, 3120, "\\script\\西北区\\昆仑\\npc\\石柱.lua" },
    { "天元法阵石柱", "天元法阵石柱", 509, 1572, 3112, "\\script\\西北区\\昆仑\\npc\\石柱.lua" },
    { "狐妖", "妖狐", 509, 1581, 3109, "\\script\\西北区\\昆仑\\npc\\妖狐.lua" },
    --			{"B秓 r?琻g T礽 nguy猲","B秓 r?琻g T礽 nguy猲",108,1514,3073,"\\script\\gongcheng\\npc\\conf_res_protect.lua"},
    --			{"B秓 r?琻g T礽 nguy猲","B秓 r?琻g T礽 nguy猲",108,1522,3072,"\\script\\gongcheng\\npc\\conf_res_protect.lua"},
    --			{"B秓 r?琻g T礽 nguy猲","B秓 r?琻g T礽 nguy猲",108,1521,3058,"\\script\\gongcheng\\npc\\conf_res_protect.lua"},
    --			{"B秓 r?琻g T礽 nguy猲","B秓 r?琻g T礽 nguy猲",108,1485,3128,"\\script\\gongcheng\\npc\\conf_res_protect.lua"},
    --			{"B秓 r?琻g T礽 nguy猲","B秓 r?琻g T礽 nguy猲",108,1485,3146,"\\script\\gongcheng\\npc\\conf_res_protect.lua"},
    --			{"B秓 r?琻g T礽 nguy猲","B秓 r?琻g T礽 nguy猲",108,1473,3128,"\\script\\gongcheng\\npc\\conf_res_protect.lua"},
    --			{"B秓 r?琻g T礽 nguy猲","B秓 r?琻g T礽 nguy猲",108,1497,3128,"\\script\\gongcheng\\npc\\conf_res_protect.lua"},
    --			{"B秓 r?琻g T礽 nguy猲","B秓 r?琻g T礽 nguy猲",108,1538,3127,"\\script\\gongcheng\\npc\\conf_res_protect.lua"},
    --			{"B秓 r?琻g T礽 nguy猲","B秓 r?琻g T礽 nguy猲",108,1549,3126,"\\script\\gongcheng\\npc\\conf_res_protect.lua"},
    --			{"B秓 r?琻g T礽 nguy猲","B秓 r?琻g T礽 nguy猲",108,1549,3142,"\\script\\gongcheng\\npc\\conf_res_protect.lua"},
  });
end

--======================================结束================================
function Addmenpai()
  local nNpcIndex = 0;
  nNpcIndex = CreateNpc("职能武林盟主1", "武林盟特使", 150, 1705, 3173); --扬州 213, 198
  SetNpcScript(nNpcIndex, "\\script\\task\\faction_boss\\wulinmeng_teshi.lua");
end;

function AddNewBattle()
  local tChannel =
  { --?àà???ì???ID
    [1] = { "雁门关-村庄战役", 12 },
    [2] = { "雁门关-草谷战役", 13 },
    [3] = { "雁门关-堡垒战役", 14 },
    [4] = { "雁门关——主要战役", 15 },
    [5] = { "雁门关-宋军村庄战役", 16 },
    [6] = { "雁门拳——辽方村庄战役", 17 },
    [7] = { "雁门关-宋军草谷战役", 18 },
    [8] = { "雁门关-辽方草谷战役", 19 },
    [9] = { "雁门关-宋军要塞战役", 20 },
    [10] = { "雁门关——辽方要塞战役", 21 },
    [11] = { "雁门关——宋军的主要战役", 22 },
    [12] = { "雁门拳——辽方的主要战役", 23 },
    [13] = { "玉门关战场", 36 },
    [14] = { "玉门关-宋战场", 37 },
    [15] = { "玉门关战场——", 38 },
  }
  for i = 1, getn(tChannel) do
    CreateChannel(tChannel[i][1], tChannel[i][2], 180);
  end;
  SetGlbValue(31, 0) --开启新战场
  local nNpcIdx = 0;
end;

function Addjiehun()
  local nNpcIndex = CreateNpc("媒婆", "媒婆", 150, 1600, 3136)
  SetNpcScript(nNpcIndex, "\\script\\结婚\\npc\\媒婆.lua");
  nNpcIndex = CreateNpc("商人", "侠侣庆典使者", 150, 1711, 3046)
  SetNpcScript(nNpcIndex, "\\script\\结婚\\npc\\婚庆传送人.lua");
  nNpcIndex = CreateNpc("月老", "月老", 404, 1642, 2603)
  SetNpcScript(nNpcIndex, "\\script\\结婚\\npc\\月老.lua");
  --预览场地媒婆
  nNpcIndex = CreateNpc("媒婆", "媒婆", 855, 1554, 3232)
  SetNpcScript(nNpcIndex, "\\script\\结婚\\npc\\媒婆2.lua");
  nNpcIndex = CreateNpc("媒婆", "媒婆", 856, 1615, 3276)
  SetNpcScript(nNpcIndex, "\\script\\结婚\\npc\\媒婆2.lua");
  nNpcIndex = CreateNpc("媒婆", "媒婆", 857, 1550, 3217)
  SetNpcScript(nNpcIndex, "\\script\\结婚\\npc\\媒婆2.lua");
  nNpcIndex = CreateNpc("媒婆", "媒婆", 858, 1612, 3324)
  SetNpcScript(nNpcIndex, "\\script\\结婚\\npc\\媒婆2.lua");
  CreateChannel("结婚区域", 26);
end

function AddSnowWarNpc()
  if tonumber(date("%y%m%d")) >= 091218 and tonumber(date("%y%m%d")) < 100117 then
    --汴京雪仗传送人
    local npcIndex = CreateNpc("江湖豪杰", "江湖豪杰", 200, 1413, 3056)
    SetNpcScript(npcIndex, "\\script\\online\\春节活动\\汴京雪仗传送人in.lua")
    --成都雪仗传送人
    npcIndex = CreateNpc("江湖豪杰", "江湖豪杰", 300, 1831, 3577)
    SetNpcScript(npcIndex, "\\script\\online\\春节活动\\成都雪仗传送人in.lua")
    --泉州雪仗传送人
    npcIndex = CreateNpc("江湖豪杰", "江湖豪杰", 100, 1364, 2928)
    SetNpcScript(npcIndex, "\\script\\online\\春节活动\\泉州雪仗传送人in.lua")
  end
end;

function Addtianshi()
  local npcIndex = CreateNpc("昆仑门人新", "秘境传送人", 314, 1584, 2856)
  SetNpcScript(npcIndex, "\\script\\中原二区\\天师秘境\\npc\\秘境传送人.lua")
end

function AddKillerHall()
 -- local nNpcIdx = CreateNpc("江湖俊杰", "神秘的男子", 100, 1497, 2886);
  --SetNpcScript(nNpcIdx, "\\script\\task\\killer_hall\\entrance_npc.lua");
end;

function AddCaijiNpc()
  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 710, 1700, 3391);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua");

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 711, 1730, 3368);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua");

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 712, 1467, 2926);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua");

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 713, 1485, 2952);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua");

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 714, 1514, 3018);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua");

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 715, 1493, 2992);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua");

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 716, 1719, 3037);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua");

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 717, 1755, 2976);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua");

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 718, 1713, 3394);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua");

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 719, 1698, 3377);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua");

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 720, 1717, 3342);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua");

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 721, 1691, 3323);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua")

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 722, 1743, 3427);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua")

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 723, 1698, 3445);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua")

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 724, 1725, 3384);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua")

  local nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 300, 1913, 3615);
  SetNpcScript(nNpcIdx, "\\script\\西南区\\五毒教\\npc\\物品保管人.lua")
end;

function AddZGDaShi()
  local nNpcIdx = CreateNpc("老年男", "楚国遗族", 200, 1498, 2781); --粽子制作
  SetNpcScript(nNpcIdx, "\\script\\online\\dragon_boat_07\\qinghuaziguangshizhe_npc.lua");
end;

  function AddTongMission() --帮会关卡
  local nNpcIdx = CreateNpc("老年男", "紫光阁神秘人", 150, 1651, 3174);
  SetNpcScript(nNpcIdx, "\\script\\missions\\tong_mission\\npc\\npc_mission_entrance.lua");
  end;

function AddBaiHuaNpc()
  local npcIndex = CreateNpc("李师师", "李师师", 200, 1378, 2854)
  SetNpcScript(npcIndex, "\\script\\online\\qixi07\\baihua_npc.lua")
  local npcIndex = CreateNpc("李师师", "李师师", 300, 1735, 3523)
  SetNpcScript(npcIndex, "\\script\\online\\qixi07\\baihua_npc.lua")
  local npcIndex = CreateNpc("李师师", "李师师", 100, 1435, 2988)
  SetNpcScript(npcIndex, "\\script\\online\\qixi07\\baihua_npc.lua")
end;

function AddGongChengNpc()
  local tChannel =
  { --?àà???ì???ID
    [1] = { "泉州城", 27 },
    [2] = { "成都成", 28 },
    [3] = { "襄阳城", 29 },
    [4] = { "泉州攻方", 30 },
    [5] = { "泉州守方", 31 },
    [6] = { "成都攻方", 32 },
    [7] = { "成都守方", 33 },
    [8] = { "襄阳攻方", 34 },
    [9] = { "襄阳守方", 35 },
  }
  for i = 1, getn(tChannel) do
    CreateChannel(tChannel[i][1], tChannel[i][2]);
  end;
--  local nNpcIdx = CreateNpc("V？“林铭？”1", "成都大s？攻城", 300, 1742, 3548)
--  SetNpcScript(nNpcIdx, "\\script\\gongcheng\\npc\\gongchengdashi_npc.lua");
  -- 攻城战城市管理,牢房相关NPC

  -- 攻城战牢房
  local nNpcIdx = CreateNpc("官府衙役", "捕快", 730, 1376, 3143);
  SetNpcScript(nNpcIdx, "\\script\\gongcheng\\prison\\jailer_npc.lua")
  nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 730, 1378, 3139)
  SetNpcScript(nNpcIdx, "\\script\\battles\\openbox.lua")

  nNpcIdx = CreateNpc("官府衙役", "捕快", 731, 1376, 3143);
  SetNpcScript(nNpcIdx, "\\script\\gongcheng\\prison\\jailer_npc.lua")
  nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 731, 1378, 3139)
  SetNpcScript(nNpcIdx, "\\script\\battles\\openbox.lua")
  nNpcIdx = CreateNpc("官府衙役", "捕快", 300, 1792, 3489)
  SetNpcScript(nNpcIdx, "\\script\\gongcheng\\prison\\gaoler_npc.lua")

  nNpcIdx = CreateNpc("官府衙役", "捕快", 732, 1376, 3143);
  SetNpcScript(nNpcIdx, "\\script\\gongcheng\\prison\\jailer_npc.lua")
  nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 732, 1378, 3139)
  SetNpcScript(nNpcIdx, "\\script\\battles\\openbox.lua")

  nNpcIdx = CreateNpc("官府衙役", "捕快", 733, 1376, 3143);
  SetNpcScript(nNpcIdx, "\\script\\gongcheng\\prison\\jailer_npc.lua")
  nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 733, 1378, 3139)
  SetNpcScript(nNpcIdx, "\\script\\battles\\openbox.lua")

  nNpcIdx = CreateNpc("官府衙役", "捕快", 734, 1376, 3143);
  SetNpcScript(nNpcIdx, "\\script\\gongcheng\\prison\\jailer_npc.lua")
  nNpcIdx = CreateNpc("中原储物柜", "物品保管人", 734, 1378, 3139)
  SetNpcScript(nNpcIdx, "\\script\\battles\\openbox.lua")
  nNpcIdx = CreateNpc("老板娘", "城市管理人", 300, 1729, 3536)
  SetNpcScript(nNpcIdx, "\\script\\gongcheng\\city_manage\\manage_npc.lua")
  nNpcIdx = CreateNpc("城门卫兵", "城门卫兵", 889, 1762, 3805)
  SetNpcScript(nNpcIdx, "\\script\\gongcheng\\personal_task\\task_npc.lua")

  -- 加trap

  for i = 1805, 1821 do
    AddMapTrap(889, i * 32, 3591 * 32, "\\script\\gongcheng\\personal_task\\changefarm_trap.lua")
  end

  for i = 1800, 1815 do
    AddMapTrap(889, i * 32, 3584 * 32, "\\script\\gongcheng\\personal_task\\changepk_trap.lua")
  end

  for i = 1728, 1740 do
    AddMapTrap(889, i * 32, 3599 * 32, "\\script\\gongcheng\\personal_task\\changefarm_trap.lua")
  end

  for i = 1720, 1732 do
    AddMapTrap(889, i * 32, 3591 * 32, "\\script\\gongcheng\\personal_task\\changepk_trap.lua")
  end

  for i = 1605, 1624 do
    AddMapTrap(889, i * 32, 3774 * 32, "\\script\\gongcheng\\personal_task\\changefarm_trap.lua")
  end

  for i = 1598, 1610 do
    AddMapTrap(889, i * 32, 3765 * 32, "\\script\\gongcheng\\personal_task\\changepk_trap.lua")
  end
end;

function AddXiBei()
  CreateNpcList({
    --凤翔府府
    --主线任务&其他Npc
  --主线任务&其他Npc
  { "北方老头2", "叶老", 500, 1808, 3125, "\\script\\西北区\\凤翔府\\npc\\叶老.lua" },
  { "张择端", "欧阳画", 500, 1727, 3262, "\\script\\西北区\\凤翔府\\npc\\欧阳画.lua" },
  { "波斯商人", "波斯商人", 500, 1686, 3252, "\\script\\西北区\\凤翔府\\npc\\波斯商人.lua" },
  { "糖葫芦", "唐葫芦", 500, 1675, 3168, "\\script\\西北区\\凤翔府\\npc\\唐葫芦.lua" },
  { "明教教主", "司马鸣风", 500, 1600, 3157, "\\script\\西北区\\凤翔府\\npc\\司马鸣风.lua" },
  { "游方医生", "孙方仁", 500, 1807, 3045, "\\script\\西北区\\凤翔府\\npc\\孙方仁.lua" },
  { "唐门门人新", "柳纵云", 500, 1717, 2986, "\\script\\西北区\\凤翔府\\npc\\柳纵云.lua" },
  { "北方男性3", "拓拔弘", 500, 1808, 2994, "\\script\\西北区\\凤翔府\\npc\\拓拔弘.lua" },
  { "火器房主管", "唐芊芊", 500, 1768, 3256, "\\script\\西北区\\凤翔府\\npc\\唐芊芊.lua" },

  --职能Npc
  { "吐蕃铁匠师傅", "武器店老板", 500, 1747, 3092, "\\script\\西北区\\凤翔府\\npc\\武器店老板.lua" },
  { "吐蕃武器店老板", "男装店老板", 500, 1739, 3098, "\\script\\西北区\\凤翔府\\npc\\男装店老板.lua" },
  { "绸缎庄老板", "女装店老板", 500, 1701, 3114, "\\script\\西北区\\凤翔府\\npc\\女装店老板.lua" },
  { "吐蕃当铺老板", "杂货店老板", 500, 1730, 3109, "\\script\\西北区\\凤翔府\\npc\\杂货店老板.lua" },
  { "吐蕃玉器老板", "饰品店老板", 500, 1721, 3115, "\\script\\西北区\\凤翔府\\npc\\饰品店老板.lua" },
  { "吐蕃药店掌柜", "药店老板", 500, 1763, 3091, "\\script\\西北区\\凤翔府\\npc\\药店老板.lua" },
  { "吐蕃当铺老板", "酒楼老板", 500, 1700, 3176, "\\script\\西北区\\凤翔府\\npc\\酒楼老板.lua" },
  { "程颐", "商会老板", 500, 1772, 3186, "\\script\\西北区\\凤翔府\\npc\\商会老板.lua" },
  { "官员", "凤翔府太守", 500, 1886, 3102, "\\script\\西北区\\凤翔府\\npc\\凤翔府太守.lua" },
  { "六扇门高手1", "捕头", 500, 1893, 3114, "\\script\\西北区\\凤翔府\\npc\\捕头.lua" },
  { "职能武林盟主1", "门派接引人", 500, 1751, 3141, "\\script\\西北区\\凤翔府\\npc\\门派接引人.lua" },
  --府车夫
  { "吐蕃马车船夫", "凤翔车夫", 500, 1849, 3061, "\\script\\西北区\\凤翔府\\npc\\凤翔车夫.lua" },
  { "吐蕃马车船夫", "凤翔车夫", 500, 1803, 3220, "\\script\\西北区\\凤翔府\\npc\\凤翔车夫.lua" },
  { "吐蕃马车船夫", "凤翔车夫", 500, 1671, 3089, "\\script\\西北区\\凤翔府\\npc\\凤翔车夫.lua" },
  { "吐蕃马车船夫", "凤翔车夫", 500, 1671, 3202, "\\script\\西北区\\凤翔府\\npc\\凤翔车夫.lua" },
  { "吐蕃储物柜", "物品保管人", 500, 1798, 3216, "\\script\\西北区\\凤翔府\\npc\\物品保管人东.lua" },
  { "吐蕃储物柜", "物品保管人", 500, 1656, 3214, "\\script\\西北区\\凤翔府\\npc\\物品保管人南.lua" },
  { "吐蕃储物柜", "物品保管人", 500, 1678, 3095, "\\script\\西北区\\凤翔府\\npc\\物品保管人西.lua" },
  { "吐蕃储物柜", "物品保管人", 500, 1828, 3048, "\\script\\西北区\\凤翔府\\npc\\物品保管人北.lua" },
  --龙门镇
  { "吐蕃酒店小二", "店小二", 507, 1660, 3293, "\\script\\西北区\\龙门镇\\npc\\店小二.lua" },
  { "普通少年男1", "孙二琏", 507, 1649, 3293, "\\script\\西北区\\龙门镇\\npc\\孙二琏.lua" },
  { "车轮霸王", "车轮霸王", 507, 1791, 3173, "\\script\\西北区\\龙门镇\\npc\\车轮霸王.lua" },
  { "春十三娘", "春十三娘", 507, 1884, 3317, "\\script\\西北区\\龙门镇\\npc\\春十三娘.lua" },
  --昆仑
  { "昆仑掌门新", "周不惑", 509, 1592, 3200, "\\script\\西北区\\昆仑\\npc\\周不惑.lua" },
  { "秦不智", "秦不智", 509, 1578, 3194, "\\script\\西北区\\昆仑\\npc\\秦不智.lua" },
  { "陈不为", "陈不为", 509, 1536, 3228, "\\script\\西北区\\昆仑\\npc\\陈不为.lua" },
  { "马不前", "马不前", 509, 1581, 3249, "\\script\\西北区\\昆仑\\npc\\马不前.lua" },
  { "王不凡", "王不凡", 509, 1427, 3443, "\\script\\西北区\\昆仑\\npc\\王不凡.lua" },
  { "昆仑副掌门新", "梅不容", 509, 1561, 3270, "\\script\\西北区\\昆仑\\npc\\梅不容.lua" },
  { "昆仑长老新", "叶子秋", 509, 1551, 3214, "\\script\\西北区\\昆仑\\npc\\叶子秋.lua" },
  { "昆仑长老新", "赵子平", 509, 1432, 3305, "\\script\\西北区\\昆仑\\npc\\赵子平.lua" },
  { "云望舒", "云望舒", 509, 1618, 3160, "\\script\\西北区\\昆仑\\npc\\云望舒.lua" },
  { "云羲和", "云羲和", 509, 1615, 3213, "\\script\\西北区\\昆仑\\npc\\云羲和.lua" },
  { "西南储物柜", "物品保管人", 509, 1600, 3229, "\\script\\西北区\\昆仑\\npc\\物品保管人.lua" },

  --唐门任侠（路过）
  --		{"唐弄月", "唐弄月", 305,1538,2795, "\\script\\中原二区\\唐门\\npc\\唐弄月.lua"},
  --光明顶
  { "明教护法", "殷铭", 508, 1691, 2962, "\\script\\西北区\\光明顶\\npc\\殷铭.lua" },
  { "虬须客", "虬须大汉", 508, 1792, 3306, "\\script\\西北区\\光明顶\\npc\\虬须大汉.lua" },
  --古阳洞一层
  { "非常道人", "非常道人", 511, 1702, 3365, "\\script\\西北区\\古阳洞一层\\npc\\非常道人.lua" },
  { "昆仑男弟子", "昆仑弟子", 512, 2061, 3404, "\\script\\missions\\northwest_mission\\npc\\npc_log_in.lua" },
  --药王谷
  { "村中少年", "刘三", 511, 1702, 3365, "\\script\\西北区\\古阳洞一层\\npc\\非常道人.lua" },
  { "西夏法王", "西夏法王", 505, 1538, 3146, "\\script\\西北区\\药王谷\\npc\\西夏法王.lua" },
  --沙漠迷宫
  { "独行老驼", "独行老驼", 506, 1545, 2958, "\\script\\西北区\\沙漠迷宫\\npc\\独行老陀.lua" },
  { "五行阵使", "五行阵使", 506, 1325, 2715, "\\script\\missions\\northwest_mission\\npc\\npc_log_in.lua" },
  { "西北男性", "白天成", 506, 1554, 2658, "\\script\\missions\\northwest_mission\\npc\\npc_log_in.lua" },
  --药王谷
  { "药室看守人", "药室看守人", 510, 1575, 2853, "\\script\\missions\\northwest_mission\\npc\\npc_log_in.lua" },
  --秦始皇陵
  { "独臂", "断臂", 503, 1412, 2742, "\\script\\西北区\\秦始皇陵\\npc\\断臂.lua" },
  { "残腿", "残腿", 503, 1587, 2975, "\\script\\西北区\\秦始皇陵\\npc\\残腿.lua" },
  --皇陵一层
  { "爪王", "爪王", 513, 1464, 2998, "\\script\\西北区\\皇陵墓室一层\\npc\\爪王.lua" },
  { "守墓人", "守墓人", 513, 1591, 3178, "\\script\\missions\\northwest_mission\\npc\\npc_log_in.lua" },
  --皇陵二层
  { "镇墓领军", "东镇墓将军", 514, 1803, 2983, "\\script\\西北区\\皇陵墓室二层\\npc\\镇墓将军东.lua" },
  { "镇墓领军", "南镇墓将军", 514, 1629, 3169, "\\script\\西北区\\皇陵墓室二层\\npc\\镇墓将军南.lua" },
  { "镇墓领军", "西镇墓将军", 514, 1475, 2977, "\\script\\西北区\\皇陵墓室二层\\npc\\镇墓将军西.lua" },
  { "镇墓领军", "北镇墓将军", 514, 1624, 2822, "\\script\\西北区\\皇陵墓室二层\\npc\\镇墓将军北.lua" },
  --鬼门回廊
  { "昆仑男弟子", "昆仑弟子", 328, 1711, 3258, "\\script\\中原二区\\鬼门回廊\\npc\\昆仑弟子.lua" },
  --天师秘境
  { "昆仑男弟子", "昆仑弟子", 329, 1731, 3429, "\\script\\中原二区\\天师秘境\\npc\\昆仑弟子.lua" },
  { "骷髅王", "骷髅王", 329, 1620, 3354, "\\script\\中原二区\\天师秘境\\npc\\骷髅王.lua" },
  {"北方老头2","叶老",500,1808,3125,"\\script\\西北区\\凤翔府\\npc\\叶老.lua"},
  {"张择端","欧阳画",500,1727,3262,"\\script\\西北区\\凤翔府\\npc\\欧阳画.lua"},
  {"波斯商人","波斯商人",500,1686,3252,"\\script\\西北区\\凤翔府\\npc\\波斯商人.lua"},
  {"糖葫芦","唐葫芦",500,1675,3168,"\\script\\西北区\\凤翔府\\npc\\唐葫芦.lua"},
  {"明教教主","司马鸣风",500,1600,3157,"\\script\\西北区\\凤翔府\\npc\\司马鸣风.lua"},
  {"游方医生","孙方仁",500,1807,3045,"\\script\\西北区\\凤翔府\\npc\\孙方仁.lua"},
  {"唐门门人新","柳纵云",500,1717,2986,"\\script\\西北区\\凤翔府\\npc\\柳纵云.lua"},
  {"北方男性3","拓拔弘",500,1808,2994,"\\script\\西北区\\凤翔府\\npc\\拓拔弘.lua"},
  {"火器房主管","唐芊芊",500,1768,3256,"\\script\\西北区\\凤翔府\\npc\\唐芊芊.lua"},
  --凤翔府北
  {"袁飞云","袁飞云",504,1379,2839,"\\script\\西北区\\凤翔府\\npc\\袁飞云.lua"},
  {"鹰王","鹰王",504,1315,2977,"\\script\\西北区\\凤翔府北\\npc\\鹰王.lua"},
  {"雷胜尸体","寒星的尸体",504,1598,2906,"\\script\\西北区\\凤翔府北\\npc\\寒星的尸体.lua"},
  --龙门镇
  {"吐蕃酒店小二","店小二",507,1660,3293,"\\script\\西北区\\龙门镇\\npc\\店小二.lua"},
  {"普通少年男1","孙二琏",507,1649,3293,"\\script\\西北区\\龙门镇\\npc\\孙二琏.lua"},
  {"车轮霸王","车轮霸王",507,1791,3173,"\\script\\西北区\\龙门镇\\npc\\车轮霸王.lua"},
  {"春十三娘","春十三娘",507,1884,3317,"\\script\\西北区\\龙门镇\\npc\\春十三娘.lua"},
  --光明顶
  {"明教护法","殷铭",508,1691,2962,"\\script\\西北区\\光明顶\\npc\\殷铭.lua"},
  {"虬须客","虬须大汉",508,1792,3306,"\\script\\西北区\\光明顶\\npc\\虬须大汉.lua"},
  --古阳洞
  {"非常道人","非常道人",511,1702,3365,"\\script\\西北区\\古阳洞一层\\npc\\非常道人.lua"},
  --药王谷
  {"村中少年","刘三",511,1702,3365,"\\script\\西北区\\古阳洞一层\\npc\\非常道人.lua"},
  {"西夏法王","西夏法王",505,1538,3146,"\\script\\西北区\\药王谷\\npc\\西夏法王.lua"},
  --沙漠迷宫
  {"独行老驼","独行老驼",506,1545,2958,"\\script\\西北区\\沙漠迷宫\\npc\\独行老陀.lua"},
  --秦始皇陵
  {"独臂","断臂",503,1412,2742,"\\script\\西北区\\秦始皇陵\\npc\\断臂.lua"},
  {"残腿","残腿",503,1587,2975,"\\script\\西北区\\秦始皇陵\\npc\\残腿.lua"},
  {"镇墓人","镇墓人",503,1513,2865,"\\script\\西北区\\秦始皇陵\\npc\\镇墓人.lua"},
  {"东守墓将军","东守墓将军",503,1530,3022,"\\script\\西北区\\皇陵墓室二层\\npc\\东守墓将军.lua"},
  {"南守墓将军","南守墓将军",503,1370,3117,"\\script\\西北区\\皇陵墓室二层\\npc\\南守墓将军.lua"},
  {"西守墓将军","西守墓将军",503,1301,2749,"\\script\\西北区\\皇陵墓室二层\\npc\\西守墓将军.lua"},
  {"北守墓将军","北守墓将军",503,1490,2773,"\\script\\西北区\\皇陵墓室二层\\npc\\北守墓将军.lua"},
  {"爪王","爪王",513,1464,2998,"\\script\\西北区\\皇陵墓室一层\\npc\\爪王.lua"},
  {"镇墓领军","东镇墓将军",514,1803,2983,"\\script\\西北区\\皇陵墓室二层\\npc\\镇墓将军东.lua"},
  {"镇墓领军","南镇墓将军",514,1629,3169,"\\script\\西北区\\皇陵墓室二层\\npc\\镇墓将军南.lua"},
  {"镇墓领军","西镇墓将军",514,1475,2977,"\\script\\西北区\\皇陵墓室二层\\npc\\镇墓将军西.lua"},
  {"镇墓领军","北镇墓将军",514,1624,2822,"\\script\\西北区\\皇陵墓室二层\\npc\\镇墓将军北.lua"},
  --鬼门回廊
  {"昆仑男弟子","昆仑弟子",328,1711,3258,"\\script\\中原二区\\鬼门回廊\\npc\\昆仑弟子.lua"},
  --天师秘境
  {"昆仑男弟子","昆仑弟子",329,1731,3429,"\\script\\中原二区\\天师秘境\\npc\\昆仑弟子.lua"},
  {"骷髅王","骷髅王",329,1620,3354,"\\script\\中原二区\\天师秘境\\npc\\骷髅王.lua"},
  --丰都
  {"澄义对话","澄义",307,1538,2985,"\\script\\中原二区\\丰都\\npc\\澄义.lua"},
  {"吴越老祖尸体","吴越老祖尸体",307,1436,2716,"\\script\\中原二区\\丰都\\npc\\吴越老祖尸体.lua"},
  {"清溪对话","清溪",307,1436,2801,"\\script\\中原二区\\丰都\\npc\\清溪.lua"},
  {"薛虎","薛虎",302,1575,2930,"\\script\\中原二区\\青城山\\npc\\薛虎.lua"},
  {"梅若童","梅若童",303,1492,3230,"\\script\\中原二区\\峨嵋\\npc\\梅若童.lua"},
  {"水果树","果树",303,1840,3210,"\\script\\中原二区\\峨嵋\\npc\\果树.lua"},
  });
end

function AddGongYe()
  local npcIndex = CreateNpc("中原武器店老板", "公冶兵", 350, 1399, 2997)
  SetNpcScript(npcIndex, "\\script\\gongyeshijia.lua")
  local npcIndex = CreateNpc("中原武器店老板", "公冶器", 150, 1647, 3149)
  SetNpcScript(npcIndex, "\\script\\gongyeshijia.lua")
  local npcIndex = CreateNpc("中原武器店老板", "公冶具", 400, 1493, 3053)
  SetNpcScript(npcIndex, "\\script\\gongyeshijia.lua")
end

function AddLiuTudi()
  local npcIndex = CreateNpc("村中少年", "刘铁匠弟子", 350, 1410, 2925)
  SetNpcScript(npcIndex, "\\script\\中原二区\\襄阳\\npc\\liutiejiangdizi.lua")
  local npcIndex = CreateNpc("中原铁匠师傅", "刘铁匠", 100, 1382, 3009)
  SetNpcScript(npcIndex, "\\script\\江南区\\泉州\\npc\\武器强化.lua")

end

function Add3Festival()
  local npcIndex = CreateNpc("天王帮主", "天王帮主", 100, 1440, 2785)
  SetNpcScript(npcIndex, "\\script\\online\\3festival\\emissary_npc.lua")
  npcIndex = CreateNpc("天王帮主", "天王帮主", 200, 1179, 2845)
  SetNpcScript(npcIndex, "\\script\\online\\3festival\\emissary_npc.lua")
  npcIndex = CreateNpc("天王帮主", "天王帮主", 300, 1649, 3537)
  SetNpcScript(npcIndex, "\\script\\online\\3festival\\emissary_npc.lua")
  npcIndex = CreateNpc("职能武林盟主1", "武林盟特使", 200, 1167, 2847)
  SetNpcScript(npcIndex, "\\script\\online\\3festival\\wulinmeng_npc.lua")
  npcIndex = CreateNpc("职能武林盟主1", "武林盟特使", 300, 1653, 3565)
  SetNpcScript(npcIndex, "\\script\\online\\3festival\\wulinmeng_npc.lua")
  npcIndex = CreateNpc("职能武林盟主1", "武林盟特使", 100, 1439, 2807)
  SetNpcScript(npcIndex, "\\script\\online\\3festival\\wulinmeng_npc.lua")
end;

function AddTyTuzi()
  local npcIndex = CreateNpc("兔小丫", "兔小丫", 117, 1663, 3083)
  SetNpcScript(npcIndex, "\\script\\online\\abluemoon\\tianya_npc.lua")
end

function AddNewYearNpc()
  local npcIndex = CreateNpc("天王帮主", "新年活动", 200, 1167, 2858)
  SetNpcScript(npcIndex, "\\script\\online\\newyear08\\newyear08_npc.lua")
  npcIndex = CreateNpc("天王帮主", "新年活动", 100, 1440, 2808)
  SetNpcScript(npcIndex, "\\script\\online\\newyear08\\newyear08_npc.lua")
  npcIndex = CreateNpc("天王帮主", "新年活动", 300, 1649, 3560)
  SetNpcScript(npcIndex, "\\script\\online\\newyear08\\newyear08_npc.lua")
  npcIndex = CreateNpc("天王帮主", "新年活动", 350, 1462, 2974)
  SetNpcScript(npcIndex, "\\script\\online\\newyear08\\newyear08_npc.lua")
  npcIndex = CreateNpc("天王帮主", "新年活动", 150, 1679, 3143)
  SetNpcScript(npcIndex, "\\script\\online\\newyear08\\newyear08_npc.lua")
  npcIndex = CreateNpc("天王帮主", "新年活动", 400, 1560, 2963)
  SetNpcScript(npcIndex, "\\script\\online\\newyear08\\newyear08_npc.lua")
end

function add_biwudahui()
  ClearMapNpc(974)
  ClearMapNpc(975)
  ClearMapNpc(976)
  ClearMapNpc(7100)
  CreateNpcList({
--    {"豪华甄子丹","比武大会特使",100,1421,2970,"\\script\\biwudahui\\biwudashi.lua"},
	{"豪华甄子丹","比武大会特使",200,1388,2816,"\\script\\biwudahui\\biwudashi.lua"},
    { "王安石", "比武大会特使", 974, 1620, 3180, "\\script\\biwudahui\\tournament\\npc\\npc_field_keeper.lua" },
    { "王安石", "比武大会特使", 975, 1620, 3180, "\\script\\biwudahui\\tournament\\npc\\npc_field_keeper.lua" },
    { "王安石", "比武大会特使", 976, 1620, 3180, "\\script\\biwudahui\\tournament\\npc\\npc_field_keeper.lua" },
    { "王安石", "比武大会特使", 7100, 1404, 2858, "\\script\\biwudahui\\tournament\\npc\\npc_field_keeper.lua" },
  });
end;

function add_faction_back_room()
  local nNpcIdx = 0;
  nNpcIdx = CreateNpc("少林首座", "秘室指引人", 204, 1645, 3270); --少林
  SetNpcScript(nNpcIdx, "\\script\\task\\faction_back_room\\npc_master.lua");
  nNpcIdx = CreateNpc("唐门大徒弟", "秘室指引人", 305, 1674, 2936); --唐门
  SetNpcScript(nNpcIdx, "\\script\\task\\faction_back_room\\npc_master.lua");
  nNpcIdx = CreateNpc("峨嵋副掌门", "秘室指引人", 303, 1715, 3059); --峨嵋
  SetNpcScript(nNpcIdx, "\\script\\task\\faction_back_room\\npc_master.lua");
  nNpcIdx = CreateNpc("丐帮副掌门", "秘室指引人", 209, 1530, 3209); --丐帮
  SetNpcScript(nNpcIdx, "\\script\\task\\faction_back_room\\npc_master.lua");
  nNpcIdx = CreateNpc("武当门人", "秘室指引人", 312, 1871, 3276); --武当
  SetNpcScript(nNpcIdx, "\\script\\task\\faction_back_room\\npc_master.lua");
  nNpcIdx = CreateNpc("陈不为", "陈不为", 509, 1536, 3228); ---2020930--昆仑
  SetNpcScript(nNpcIdx, "\\script\\task\\faction_back_room\\npc_master.lua");
  nNpcIdx = CreateNpc("刘青眉", "刘青眉", 404, 1543, 2693); --2020930--翠烟
  SetNpcScript(nNpcIdx, "\\script\\task\\faction_back_room\\npc_master.lua");
end;

function Add_wuyi_npc()
  local nNpcIdx = 0;
  nNpcIdx = CreateNpc("江湖俊杰", "江湖俊杰", 200, 1176, 2825);
  SetNpcScript(nNpcIdx, "\\script\\online\\laborday08\\mah_jong_npc.lua");
  nNpcIdx = CreateNpc("江湖俊杰", "江湖俊杰", 300, 1649, 3538);
  SetNpcScript(nNpcIdx, "\\script\\online\\laborday08\\mah_jong_npc.lua");
  nNpcIdx = CreateNpc("江湖俊杰", "江湖俊杰", 100, 1436, 2791);
  SetNpcScript(nNpcIdx, "\\script\\online\\laborday08\\mah_jong_npc.lua");
end

function add_weizhi_npc()
  local n = CreateNpc("中年瘦官吏1", "中年瘦官吏", 200, 1463, 2758)
  SetNpcScript(n, "\\script\\master_prentice\\国子监学官.lua")
  n = CreateNpc("火器房主管", "火器房主管", 106, 1557, 3069);
  SetNpcScript(n, "\\script\\江南区\\龙泉村\\npc\\linxi_npc.lua");
end

function Add_aoyun_npc()
  local nNpcIdx = CreateNpc("谪臣", "谪臣", 200, 1412, 2807);
  SetNpcScript(nNpcIdx, "\\script\\online\\jiuzhuanxuangong\\jiuzhuan_head.lua");
end

function Add_AoYunQiXi08()
  local nNpcIdx = CreateNpc("王安石", "王安石", 100, 1435, 2973);
  SetNpcScript(nNpcIdx, "\\script\\online\\qixi08\\npc.lua");
  nNpcIdx = CreateNpc("王安石", "王安石", 200, 1394, 2874);
  SetNpcScript(nNpcIdx, "\\script\\online\\qixi08\\npc.lua");
  nNpcIdx = CreateNpc("王安石", "王安石", 300, 1752, 3541);
  SetNpcScript(nNpcIdx, "\\script\\online\\qixi08\\npc.lua");
  for i = 0, 2 do
    nNpcIdx = CreateNpc("李师师", "李师师", 966 + i, 1636, 3300);
    SetNpcScript(nNpcIdx, "\\script\\online\\qixi06\\qiaonv_npc.lua");
  end;
end;

function AddLaborDay()
  -- local npcIndex = CreateNpc("挑担的", "同伴宠物", 100, 1433, 2792); --泉州
  -- SetNpcScript(npcIndex, "\\script\\online\\laborday06\\collector_npc_BJ.lua");
  -- npcIndex = CreateNpc("挑担的", "同伴宠物", 200, 1176, 2827); --汴京
  -- SetNpcScript(npcIndex, "\\script\\online\\laborday06\\collector_npc_BJ.lua");
  -- npcIndex = CreateNpc("挑担的", "同伴宠物", 300, 1652, 3540); --成都
  -- SetNpcScript(npcIndex, "\\script\\online\\laborday06\\collector_npc_BJ.lua");

  --npcIndex = CreateNpc("中原当铺老板", "?ng ch?T?B秓 Trai", 350, 1578, 2965); --襄阳
  --SetNpcScript(npcIndex, "\\script\\online\\laborday06\\awardprize_npc_XY.lua");
  --npcIndex = CreateNpc("中原当铺老板", "?ng ch?T?B秓 Trai", 150, 1783, 3148); --扬州
  --SetNpcScript(npcIndex, "\\script\\online\\laborday06\\awardprize_npc_XY.lua");
end;

function add_mail_carrier()
  local script_name = "\\script\\misc\\mail_carrier.lua"
  local nNpcIdx = CreateNpc("中原储物柜", "中原储物柜", 200, 1332, 2792);
  SetNpcScript(nNpcIdx, script_name);
  local nNpcIdx = CreateNpc("中原储物柜", "中原储物柜", 300, 1760, 3630);
  SetNpcScript(nNpcIdx, script_name);
  local nNpcIdx = CreateNpc("中原储物柜", "中原储物柜", 100, 1476, 2905);
  SetNpcScript(nNpcIdx, script_name);
  local nNpcIdx = CreateNpc("中原储物柜", "中原储物柜", 350, 1380, 3015);
  SetNpcScript(nNpcIdx, script_name);
  local nNpcIdx = CreateNpc("中原储物柜", "中原储物柜", 400, 1425, 3052);
  SetNpcScript(nNpcIdx, script_name);
end

--******************************第一帮活动*******************************
function AddFirstTongNpc()
  local nNpcIndex = 0;
  nNpcIndex = CreateNpc("职能武林盟主2", "武林特使", 106, 1305, 2989); --龙泉村163/186
  SetNpcScript(nNpcIndex, "\\script\\online\\jpz_event\\first_tong\\wulinteshi_npc.lua");

  nNpcIndex = CreateNpc("箱子钱", "宝箱", 969, 1597, 2981, -1, 1, 1, 100) --宝箱
  SetNpcScript(nNpcIndex, "\\script\\online\\jpz_event\\first_tong\\huashan_box_npc.lua")
  SetGlbValue(501, nNpcIndex)

  nNpcIndex = CreateNpc("职能武林盟主2", "华山npc", 969, 1643, 3225) --华山npc
  SetNpcScript(nNpcIndex, "\\script\\online\\jpz_event\\first_tong\\huashan_npc.lua")
end;

function AddVuPhuong()
  if tonumber(date("%y%m%d%h")) >= 09061900 and tonumber(date("%y%m%d%h")) <= 09113024 then
    --创建武芳将军NPC--NPC模板是？？
    local npcIndex = 0;
    npcIndex = CreateNpc("宋将军", "宋方将军", 200, 1412, 2864);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\6\\npc_wufangjiangjun.lua");
    npcIndex = CreateNpc("宋将军", "宋方将军", 300, 1770, 3560);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\6\\npc_wufangjiangjun.lua");
    npcIndex = CreateNpc("宋将军", "宋方将军", 100, 1455, 2979);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\6\\npc_wufangjiangjun.lua");
    npcIndex = CreateNpc("宋将军", "宋方将军", 350, 1467, 2987);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\6\\npc_wufangjiangjun.lua");
    npcIndex = CreateNpc("宋将军", "宋方将军", 150, 1709, 3161);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\6\\npc_wufangjiangjun.lua");
    npcIndex = CreateNpc("宋将军", "宋方将军", 400, 1479, 3031);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\6\\npc_wufangjiangjun.lua");
  end
end

function Add_0910_npc()
  if tonumber(date("%y%m%d%H")) >= 09092800 and tonumber(date("%y%m%d%H")) < 09102524 then
    local npcIndex = 0;
    npcIndex = CreateNpc("童女1", "童女", 350, 1424, 2973);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\8\\npc_xiao_quyen.lua");
    npcIndex = CreateNpc("童女2", "童女", 350, 1428, 2977);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\8\\npc_xiao_chau.lua");
    npcIndex = CreateNpc("童女3", "童女", 350, 1422, 2977);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\8\\npc_xiao_anh.lua");

    npcIndex = CreateNpc("童女1", "童女", 400, 1493, 3013);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\8\\npc_xiao_quyen.lua");
    npcIndex = CreateNpc("童女2", "童女", 400, 1498, 3018);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\8\\npc_xiao_chau.lua");
    npcIndex = CreateNpc("童女3", "童女", 400, 1492, 3021);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\8\\npc_xiao_anh.lua");

    npcIndex = CreateNpc("童女1", "童女", 100, 1447, 2990);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\8\\npc_xiao_quyen.lua");
    npcIndex = CreateNpc("童女2", "童女﹗", 100, 1450, 2997);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\8\\npc_xiao_chau.lua");
    npcIndex = CreateNpc("童女3", "童女", 100, 1444, 2996);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\8\\npc_xiao_anh.lua");
  end
end

----越南2009年6、7月份活动NPC添加
function Add67EventNpcs()
  if EventOpen0906() == 0 then
    return
  end
  if tonumber(date("%y%m%d%h")) >= 09061900 and tonumber(date("%y%m%d%h")) < 09071924 then
    local npcIndex = 0;
    --创建夜草NPC
    npcIndex = CreateNpc("中原绸缎庄老板", "夜草NPC", 200, 1392, 2844);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\2\\npc_yecao.lua");
    npcIndex = CreateNpc("中原绸缎庄老板", "夜草NPC", 300, 1745, 3540);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\2\\npc_yecao.lua");
    npcIndex = CreateNpc("中原绸缎庄老板", "夜草NPC", 100, 1435, 2959);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\2\\npc_yecao.lua");
    npcIndex = CreateNpc("中原绸缎庄老板", "夜草NPC", 350, 1447, 2987);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\2\\npc_yecao.lua");
    npcIndex = CreateNpc("中原绸缎庄老板", "夜草NPC", 150, 1689, 3141);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\2\\npc_yecao.lua");
    npcIndex = CreateNpc("中原绸缎庄老板", "夜草NPC", 400, 1486, 3011);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\2\\npc_yecao.lua");

    --创建夜草金库老板NPC
    npcIndex = CreateNpc("中原当铺老板", "夜草金库老板", 200, 1402, 2854);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\2\\npc_jinkulaoban.lua");
    npcIndex = CreateNpc("中原当铺老板", "夜草金库老板", 300, 1760, 3550);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\2\\npc_jinkulaoban.lua");
    npcIndex = CreateNpc("中原当铺老板", "夜草金库老板", 100, 1445, 2969);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\2\\npc_jinkulaoban.lua");
    npcIndex = CreateNpc("中原当铺老板", "夜草金库老板", 350, 1457, 2997);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\2\\npc_jinkulaoban.lua");
    npcIndex = CreateNpc("中原当铺老板", "夜草金库老板", 150, 1699, 3151);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\2\\npc_jinkulaoban.lua");
    npcIndex = CreateNpc("中原当铺老板", "夜草金库老板", 400, 1491, 3031);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\2\\npc_jinkulaoban.lua");

    --创建复原真人NPC
    npcIndex = CreateNpc("武当掌门", "复元真人", 200, 1402, 2864);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\1\\npc_fuyuanzheren.lua");
    npcIndex = CreateNpc("武当掌门", "复元真人", 300, 1758, 3529);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\1\\npc_fuyuanzheren.lua");
    npcIndex = CreateNpc("武当掌门", "复元真人", 100, 1440, 2976); --
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\1\\npc_fuyuanzheren.lua");
    npcIndex = CreateNpc("武当掌门", "复元真人", 350, 1442, 2997);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\1\\npc_fuyuanzheren.lua");
    npcIndex = CreateNpc("武当掌门", "复元真人", 150, 1699, 3161);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\1\\npc_fuyuanzheren.lua");
    npcIndex = CreateNpc("武当掌门", "复元真人", 400, 1494, 3016);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\1\\npc_fuyuanzheren.lua");
    --创建胖兔子NPC
    local nSets1 = { { 1558, 2754 }, { 1380, 2762 }, { 1397, 3095 }, { 1497, 3061 }, { 1457, 2876 } };
    local nSets2 = { { 1529, 3109 }, { 1584, 2917 }, { 1490, 2647 }, { 1388, 2694 }, { 1394, 2918 } };
    local nSets3 = { { 1664, 3427 }, { 1732, 3516 }, { 1874, 3275 }, { 2064, 3458 }, { 1783, 3699 } };
    local nSets4 = { { 1430, 2907 }, { 1499, 2903 }, { 1385, 3050 }, { 1441, 3078 }, { 1529, 3142 } };
    local nSets5 = { { 1688, 3086 }, { 1641, 3131 }, { 1686, 3189 }, { 1640, 3281 }, { 1721, 3274 } };
    for i = 1, 5 do
      CreateNpc("胖兔子", "胖兔子", 151, nSets1[i][1], nSets1[i][2]); --?????ú
      CreateNpc("胖兔子", "胖兔子", 102, nSets2[i][1], nSets2[i][2]); --è???à?
      CreateNpc("胖兔子", "胖兔子", 409, nSets3[i][1], nSets3[i][2]); --?????????ó
      CreateNpc("胖兔子", "胖兔子", 403, nSets4[i][1], nSets4[i][2]); --???????????
      CreateNpc("胖兔子", "胖兔子", 116, nSets5[i][1], nSets5[i][2]); --???á???y?ó
    end
  end

  if tonumber(date("%y%m%d%h")) >= 09061900 and tonumber(date("%y%m%d%h")) < 09080224 then
    --创建武芳将军NPC--NPC模板是？？
    local npcIndex = 0;
    npcIndex = CreateNpc("宋将军", "宋方将军", 200, 1412, 2864);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\6\\npc_wufangjiangjun.lua");
    npcIndex = CreateNpc("宋将军", "宋方将军", 300, 1770, 3560);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\6\\npc_wufangjiangjun.lua");
    npcIndex = CreateNpc("宋将军", "宋方将军", 100, 1455, 2979);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\6\\npc_wufangjiangjun.lua");
    npcIndex = CreateNpc("宋将军", "宋方将军", 350, 1467, 2987);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\6\\npc_wufangjiangjun.lua");
    npcIndex = CreateNpc("宋将军", "宋方将军", 150, 1709, 3161);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\6\\npc_wufangjiangjun.lua");
    npcIndex = CreateNpc("宋将军", "宋方将军", 400, 1479, 3031);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\6\\npc_wufangjiangjun.lua");
  end

  if tonumber(date("%y%m%d%h")) >= 09061900 and tonumber(date("%y%m%d%h")) < 09080524 then
    --创建逍遥使者NPC
    npcIndex = CreateNpc("职能武林盟主1", "逍遥使者", 200, 1422, 2874);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\7\\npc_xiaoyaoshizhe.lua");
    npcIndex = CreateNpc("职能武林盟主1", "逍遥使者", 300, 1750, 3570);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\7\\npc_xiaoyaoshizhe.lua");
    npcIndex = CreateNpc("职能武林盟主1", "逍遥使者", 100, 1465, 2989);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\7\\npc_xiaoyaoshizhe.lua");
    npcIndex = CreateNpc("职能武林盟主1", "逍遥使者", 350, 1447, 3007);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\7\\npc_xiaoyaoshizhe.lua");
    npcIndex = CreateNpc("职能武林盟主1", "逍遥使者", 150, 1689, 3171);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\7\\npc_xiaoyaoshizhe.lua");
    npcIndex = CreateNpc("职能武林盟主1", "逍遥使者", 400, 1501, 3005);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200907\\7\\npc_xiaoyaoshizhe.lua");
  end
end

function AddNpcYecao()
  local npcIndex = 0;
  npcIndex = CreateNpc("中原绸缎庄老板", "夜草NPC", 200, 1392, 2844);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200908\\yecao\\npc_yecao.lua");
  npcIndex = CreateNpc("中原绸缎庄老板", "夜草NPC", 300, 1745, 3540);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200908\\yecao\\npc_yecao.lua");
  npcIndex = CreateNpc("中原绸缎庄老板", "夜草NPC", 100, 1435, 2959);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200908\\yecao\\npc_yecao.lua");
  npcIndex = CreateNpc("中原绸缎庄老板", "夜草NPC", 350, 1447, 2987);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200908\\yecao\\npc_yecao.lua");
  npcIndex = CreateNpc("中原绸缎庄老板", "夜草NPC", 150, 1689, 3141);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200908\\yecao\\npc_yecao.lua");
  npcIndex = CreateNpc("中原绸缎庄老板", "夜草NPC", 400, 1486, 3011);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200908\\yecao\\npc_yecao.lua");
  npcIndex = CreateNpc("中原绸缎庄老板", "夜草NPC", 500, 1733, 3142);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200908\\yecao\\npc_yecao.lua");
end

--越南09年8月NPC添加
function add_0908_npc()
  local nDate = tonumber(date("%y%m%d"));
  local npcIndex = 0;
  if nDate >= 090807 and nDate < 090907 then
    npcIndex = CreateNpc("吐蕃当铺老板", "吐蕃当铺老板", 500, 1774, 3124);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200908\\6\\npc_mijishoucangjia.lua");
  end
  if nDate >= 090830 and nDate < 090907 then
    npcIndex = CreateNpc("媒婆", "媒婆", 350, 1412, 2928);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200908\\quockhanh\\npc_quockhanh.lua");
  end
end

--越南09年8月调整,离线托管种树NPC添加
function add_0908_tuoguan_plant_npc()
  local nNpcIndex = 0;
  nNpcIndex = CreateNpc("职能武林盟主1", "武林使者", 200, 1433, 2857);
  SetNpcScript(nNpcIndex, "\\script\\task\\plant_tuoguan\\npc_wulinshizhe.lua");
  nNpcIndex = CreateNpc("职能武林盟主1", "武林使者", 300, 1747, 3490);
  SetNpcScript(nNpcIndex, "\\script\\task\\plant_tuoguan\\npc_wulinshizhe.lua");
  nNpcIndex = CreateNpc("职能武林盟主1", "武林使者", 350, 1358, 2907);
  SetNpcScript(nNpcIndex, "\\script\\task\\plant_tuoguan\\npc_wulinshizhe.lua");
  nNpcIndex = CreateNpc("职能武林盟主1", "武林使者", 150, 1668, 3133);
  SetNpcScript(nNpcIndex, "\\script\\task\\plant_tuoguan\\npc_wulinshizhe.lua");
  nNpcIndex = CreateNpc("职能武林盟主1", "武林使者", 100, 1464, 2987);
  SetNpcScript(nNpcIndex, "\\script\\task\\plant_tuoguan\\npc_wulinshizhe.lua");
  nNpcIndex = CreateNpc("职能武林盟主1", "武林使者", 500, 1729, 3161);
  SetNpcScript(nNpcIndex, "\\script\\task\\plant_tuoguan\\npc_wulinshizhe.lua");
  nNpcIndex = CreateNpc("职能武林盟主1", "武林使者", 400, 1523, 2974);
  SetNpcScript(nNpcIndex, "\\script\\task\\plant_tuoguan\\npc_wulinshizhe.lua");
end

--越南09年9月中秋活动NPC添加
function add_0909_npc()
  local nDate = tonumber(date("%y%m%d"));
  local npcIndex = 0;
  if nDate >= 090918 and nDate < 091026 then
    --宝箱管理

    --中心灯笼
    npcIndex = CreateNpc("唐门影子护卫", "灯笼", 100, 1439, 2993);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\6\\npc_zhongxindenglong.lua");
    npcIndex = CreateNpc("唐门影子护卫", "灯笼", 300, 1728, 3516);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\6\\npc_zhongxindenglong.lua");
    npcIndex = CreateNpc("唐门影子护卫", "灯笼", 200, 1378, 2854);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\6\\npc_zhongxindenglong.lua");
    npcIndex = CreateNpc("唐门影子护卫", "灯笼", 400, 1486, 3025);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\6\\npc_zhongxindenglong.lua");
    npcIndex = CreateNpc("唐门影子护卫", "灯笼", 150, 1683, 3134);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\6\\npc_zhongxindenglong.lua");
    npcIndex = CreateNpc("唐门影子护卫", "灯笼", 350, 1419, 2981);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200909\\6\\npc_zhongxindenglong.lua");
  end
end

--越南09年11月NPC添加
function add_0911_npc()
  local nDate = tonumber(date("%y%m%d"));
  local npcIndex = 0;
  if nDate >= 091113 and nDate < 091130 then
    npcIndex = CreateNpc("吐蕃当铺老板", "秘籍收藏家", 500, 1774, 3124);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200911\\4\\npc_mijishoucangjia.lua");
    npcIndex = CreateNpc("吐蕃当铺老板", "秘籍收藏家", 200, 1376, 2862);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200911\\4\\npc_mijishoucangjia.lua");
    npcIndex = CreateNpc("吐蕃当铺老板", "秘籍收藏家", 300, 1731, 3511);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200911\\4\\npc_mijishoucangjia.lua");
    npcIndex = CreateNpc("吐蕃当铺老板", "秘籍收藏家", 100, 1420, 2975);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200911\\4\\npc_mijishoucangjia.lua");
    npcIndex = CreateNpc("吐蕃当铺老板", "秘籍收藏家", 150, 1693, 3137);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200911\\4\\npc_mijishoucangjia.lua");
    npcIndex = CreateNpc("吐蕃当铺老板", "秘籍收藏家", 350, 1441, 2959);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200911\\4\\npc_mijishoucangjia.lua");
    npcIndex = CreateNpc("吐蕃当铺老板", "秘籍收藏家", 400, 1507, 2982);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200911\\4\\npc_mijishoucangjia.lua");
  end
end

function Add_ip_npc()
  local npcIndex = 0;
  npcIndex = CreateNpc("普通贵妇", "奖励领取官员", 200, 1372, 2865);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\ip_bonus\\ip_manager_npc.lua");
  npcIndex = CreateNpc("中原当铺老板", "奖励领取官员", 300, 1732, 3517);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\ip_bonus\\ip_manager_npc.lua");
  npcIndex = CreateNpc("普通贵妇", "奖励领取官员", 100, 1432, 2994);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\ip_bonus\\ip_manager_npc.lua");
  npcIndex = CreateNpc("中原当铺老板", "奖励领取官员", 350, 1431, 2973);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\ip_bonus\\ip_manager_npc.lua");
  npcIndex = CreateNpc("普通贵妇", "奖励领取官员", 150, 1688, 3169);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\ip_bonus\\ip_manager_npc.lua");
  npcIndex = CreateNpc("中原当铺老板", "奖励领取官员", 400, 1547, 2991);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\ip_bonus\\ip_manager_npc.lua");
end

function Add_bachtiensinh()
  local npcIndex = 0
  npcIndex = CreateNpc("月老", "白先生", 200, 1372, 2851);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200911\\6\\npc_bachtiensinh.lua");
  npcIndex = CreateNpc("月老", "白先生", 300, 1726, 3522);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200911\\6\\npc_bachtiensinh.lua");
  npcIndex = CreateNpc("月老", "白先生", 350, 1426, 2982);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200911\\6\\npc_bachtiensinh.lua");
  npcIndex = CreateNpc("月老", "白先生", 150, 1694, 3161);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200911\\6\\npc_bachtiensinh.lua");
  npcIndex = CreateNpc("月老", "白先生", 100, 1441, 2983);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200911\\6\\npc_bachtiensinh.lua");
  npcIndex = CreateNpc("月老", "白先生", 400, 1531, 2964);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200911\\6\\npc_bachtiensinh.lua");
  npcIndex = CreateNpc("月老", "白先生", 500, 1743, 3152);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200911\\6\\npc_bachtiensinh.lua");
end

--越南09年12月NPC添加
function add_0912_npc()
  local nDate = tonumber(date("%y%m%d"));
  local npcIndex = 0;
  if nDate >= 091218 and nDate < 100117 then
    npcIndex = CreateNpc("月老", "万年家", 200, 1402, 2863);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200912\\2\\npc_wannianjia.lua");
    npcIndex = CreateNpc("月老", "万年家", 300, 1741, 3513);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200912\\2\\npc_wannianjia.lua");
    npcIndex = CreateNpc("月老", "万年家", 100, 1439, 2964);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200912\\2\\npc_wannianjia.lua");
    npcIndex = CreateNpc("月老", "万年家", 150, 1696, 3140);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200912\\2\\npc_wannianjia.lua");
    npcIndex = CreateNpc("月老", "万年家", 350, 1427, 2972);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200912\\2\\npc_wannianjia.lua");
    npcIndex = CreateNpc("月老", "万年家", 400, 1510, 2988);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200912\\2\\npc_wannianjia.lua");
    npcIndex = CreateNpc("月老", "万年家", 500, 1742, 3138);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\200912\\2\\npc_wannianjia.lua");
  end
end

function Add_TianMenZhen()
  local tNpcInfo = {
    "宋将军",
    "骠骑将军郭君鹏",
    {
      { 350, 1429, 2816 },
--    { 300, 1855, 3672 },
--    { 400, 1437, 2869 },
    },
    "\\script\\missions\\tianmenzhen\\tmz_npc.lua"
  }
  for i = 1, getn(tNpcInfo[3]) do
    local nNpcIndex = CreateNpc(tNpcInfo[1], tNpcInfo[2], tNpcInfo[3][i][1], tNpcInfo[3][i][2], tNpcInfo[3][i][3])
    SetNpcScript(nNpcIndex, tNpcInfo[4])
  end
  local nNpcIndex = CreateNpc("耶律保图", "廖君关", 604, 1554, 3125);
  SetNpcDeathScript(nNpcIndex, "\\script\\missions\\tianmenzhen\\tmz_task_npc.lua");
end

--梁山传送NPC创建
function Liangshan_Entrance()
  local tPoes = {
    { 200, 1161, 2862 },
    { 100, 1402, 3002 },
    { 300, 1967, 3537 },
  }
  for _, tPos in tPoes do
    local npcIndex = CreateNpc("神行太保戴宗", "神行太保戴宗", tPos[1], tPos[2], tPos[3])
    AddUnitStates(npcIndex, 7, 0);
    AddUnitStates(npcIndex, 8, -GetUnitCurStates(npcIndex, 8));
    SetNpcScript(npcIndex, "\\script\\missions\\liangshan\\npc\\entrynpc_.lua");
  end
end

function Add_TuBaoThuongNhan()
  local npcIndex111 = CreateNpc("吐蕃药店掌柜", "元宝商人", 200, 1449, 2911);
  SetNpcScript(npcIndex111, "\\script\\vng\\saleoff\\proday.lua");
end

--加载npc_list.txt配置的NPC
function LoadNpcList()
  --------------------------------------------------------------------
  do
    --暂时把代币商店NPC在这里创建吧
    local npcIndex111 = CreateNpc("吐蕃药店掌柜", "声望兑换商店", 200, 1449, 2911);
    SetNpcScript(npcIndex111, "\\script\\equip_shop\\bianjing_npc.lua");
    return
  end
  --------------------------------------------------------------------


  ---以下机制暂时先不开放吧以后再整理
  local SZ_NPC_LIST_FILE = "\\settings\\npc\\npc_list.txt"
  local tbNpcListFile = new(KTabFile, SZ_NPC_LIST_FILE);
  if tbNpcListFile then
    if tbNpcListFile.__bOpen ~= 0 then
      local nRowCnt = tbNpcListFile:getRow() or 0;
      local nCurDate = tonumber(date("%y%m%d"));

      local szTemplateName, szNpcName = "", "";
      local nCreateStartDate, nCreateEndDate = 0, 0;
      local nMapId, nPosX, nPosY = 0, 0, 0;
      local szScript = "";
      for i = 3, nRowNum do
        nCreateStartDate = tonumber(tbNpcListFile:getCell(i, "CreateStartDate")) or 0;
        nCreateEndDate = tonumber(tbNpcListFile:getCell(i, "CreateEndDate")) or 0;
        if _IsInCreateDate(nCurDate, nCreateStartDate, nCreateEndDate) == 1 then --???é???éé???à?NPC??????
          szTemplateName = tbNpcListFile:getCell(i, "TemplateName");
          szNpcName = tbNpcListFile:getCell(i, "NpcName");
          szScript = tbNpcListFile:getCell(i, "DialogScript");
          nMapId = tonumber(tbNpcListFile:getCell(i, "MapId")) or 0
          nPosX = tonumber(tbNpcListFile:getCell(i, "MapX")) or 0
          nPosY = tonumber(tbNpcListFile:getCell(i, "MapY")) or 0

          local nNpcIndex = CreateNpc(szTemplateName, szNpcName, nMapId, nPosX, nPosY);
          if szScript and szScript ~= "" and nNpcIndex > 0 then
            SetNpcScript(nNpcIndex, szScript);
          end
        end
      end
    end
    tbNpcListFile:close(); --????????
  end
end

--判断当前日期是否在有效期
function _IsInCreateDate(nCurDate, nStartDate, nFinishDate)
  if not nCurDate or nCurDate <= 0 then
    return 0;
  end
  if nStartDate and nStartDate > 0 and nCurDate < nStartDate then
    return 0;
  end
  if nFinishDate and nFinishDate > 0 and nCurDate >= nFinishDate then
    return 0;
  end
  return 1;
end

function DragonBoat_2011_npc()
  local tPos = {
    { 150, 1691, 3159 }, --{300,1648,3534} à????????é??à???
  }
  local tPosinfo
  for _, tPosinfo in tPos do
    local nNpcIndex = CreateNpc("天王帮徒", "海战接引人", tPosinfo[1], tPosinfo[2], tPosinfo[3])
    SetNpcScript(nNpcIndex, "\\script\\missions\\dragonboat2011\\npc_entrance.lua")
  end
end

function Init_newres()
  --	if SubWorldID2Idx(606) >= 0 then	
  if mf_GetMissionV(24, 1, 606) == 0 then
    mf_OpenMission(24, 606)
    AddGlobalNews("天门阵——资源战开始了。请你们？英雄尽快到襄阳找T？M？晋元来参加！")
    Msg2SubWorld("天门阵——资源战开始了。请你们？英雄尽快到襄阳找T？M？晋元来参加！")
  end
  --    	end
end

function Init_pet_fighting()
  if mf_GetMissionV(44, 1, 101) == 0 then
    mf_OpenMission(44, 101)
  end
end

function Init_golden_chest()
  local tPos = {
    { 513, 1645, 2983 }, { 513, 1649, 2979 }, { 513, 1636, 2993 }, { 513, 1642, 2972 }, { 513, 1666, 2772 }, { 513, 1666, 2780 }, { 513, 1666, 2786 }, { 513, 1665, 2790 }, { 513, 1558, 3090 }, { 513, 1567, 3084 }, { 513, 1573, 3093 }, { 513, 1567, 3108 }, { 513, 1627, 3160 }, { 513, 1621, 3172 }, { 513, 1632, 3177 }, { 513, 1604, 3158 },
    { 514, 1721, 3074 }, { 514, 1715, 3080 }, { 514, 1728, 3067 }, { 514, 1721, 3056 }, { 514, 1742, 2887 }, { 514, 1736, 2892 }, { 514, 1743, 2899 }, { 514, 1752, 2895 }, { 514, 1809, 2987 }, { 514, 1808, 2995 }, { 514, 1820, 2990 }, { 514, 1822, 2981 }, { 514, 1819, 2971 }, { 514, 1814, 2958 }, { 514, 1824, 2961 }, { 514, 1836, 2972 },
    { 108, 1422, 3187 }, { 108, 1425, 3180 }, { 108, 1434, 3187 }, { 108, 1471, 3004 },
    { 301, 1565, 3110 }, { 301, 1569, 3102 }, { 301, 1564, 3090 }, { 301, 1510, 2977 },
  }
  local nNpcIndex = 0;
  for i = 1, getn(tPos) do
    nNpcIndex = CreateNpc("烂箱子", "黄金箱", tPos[i][1], tPos[i][2], tPos[i][3]);
    SetNpcScript(nNpcIndex, "\\script\\online\\viet_event\\golden_card\\npc_golden_chest.lua");
    SetUnitCurStates(nNpcIndex, 2, i)
  end
end

function AddTuLinhNpc()
  local nNation = GetGlbValue(GLB_TSK_SERVER_ID)
  local szName = ""
  local nDate = tonumber(date("%y%m%d"))
  local nGroup = 2
  for i = 1, getn(tb_server_group) do
    for j = 1, getn(tb_server_group[i]) do
      if nNation == tb_server_group[i][j] then
        nGroup = i
        break
      end
    end
  end
  for i = 1, getn(TB_NATION_SERVERLIST) do
    if nNation == TB_NATION_SERVERLIST[i][1] then
      szName = TB_NATION_SERVERLIST[i][2]
      break
    end
  end

  npcIndex = CreateNpc(tb_npc_type[nGroup], szName, 100, 1416, 2965)
  AddUnitStates(npcIndex, 6, nGroup)
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\tulinhthu_npc\\head.lua")
  -- Add NPC dua top
  if tbNPC_TopServer[GetGlbValue(GLB_TSK_SERVER_ID)] ~= nil then
    if nDate <= tbNPC_TopServer[GetGlbValue(GLB_TSK_SERVER_ID)] then
      npcIndex = CreateNpc(tb_npc_type[nGroup], szName, 200, 1405, 2840)
      SetNpcScript(npcIndex, "\\script\\online\\viet_event\\top_server\\npc_top.lua")
    end
  end
end

function AddIdolNpc()
  local nNpcIndex = CreateNpc("昆仑副掌门新", "昆仑副掌门", 300, 1789, 3534)
  SetNpcScript(nNpcIndex, "\\script\\online\\viet_event\\karaoke\\head.lua")
end

function get_server_id()
  if GetGlbValue(GLB_TSK_SERVER_ID) == 0 then
    local fileName = ""
    if strlower(strsub(getenv("os") or "", 1, 3)) == 'win' then
      fileName = "Dataserverid.txt";
    else
      fileName = "数据/serverid.txt";
    end
    local pf = openfile(fileName, "r");
    if not pf then
      return
    end
    local str = read(pf, "*l");
    if not str then
      closefile(pf);
      return
    end
    local nsid = tonumber(str) or 1;
    closefile(pf);
    SetGlbValue(GLB_TSK_SERVER_ID, nsid)
  end
end

function Add_HoangHuynh()
  local nDate = tonumber(date("%y%m%d"))
  local npcIndex = 0
  if nDate >= 100716 then
    npcIndex = CreateNpc("陈不为", "怨魂之王", 200, 1407, 2857);
    SetNpcScript(npcIndex, "\\script\\online\\viet_event\\top_server\\npc_top.lua");
  end
end

function Add_GoldenCard_Manager()
  local nDate = tonumber(date("%y%m%d"))
  local npcIndex = 0
  --	if nDate >= 100928 and nDate <= 121231 then
  npcIndex = CreateNpc("大理二皇子", "武林盟主", 200, 1378, 2857);
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\golden_card\\npc_golden_saleman.lua");
  --	end
end

function Add_XaPhu()
  local npcIdx = CreateNpc("柴凰儿", "夜宵达人", 200, 1395, 2854);
  --SetNpcScript(npcIdx, "\\script\\online\\viet_event\\oversea\\oversea_npc.lua");
    SetNpcScript(npcIdx, "\\script\\中原一区\\汴京\\npc\\夜宵达人.lua");
  local tFighting_pos = {
    { 101, 1656, 3081 },
    { 101, 1638, 3146 },
    { 101, 1600, 3183 },
    { 101, 1573, 3176 },
    { 101, 1543, 3195 },
    { 101, 1516, 3309 },
    { 101, 1526, 3244 },
    { 101, 1547, 3272 },
    { 101, 1506, 3116 },
    { 101, 1544, 3131 },
  }

  for i = 1, getn(tFighting_pos) do
    npcIdx = CreateNpc("镖旗对话", "中原马车船夫", tFighting_pos[i][1], tFighting_pos[i][2], tFighting_pos[i][3]);
    SetNpcScript(npcIdx, "\\script\\online\\viet_event\\pet_fighting\\fighting_npc.lua");
    SetUnitCurStates(npcIdx, 2, i)
  end
end

function Add_PetNpc()
  local npcIndex = 0


end

function AddHangNga()
  local npcIndex = 0
  npcIndex = CreateNpc("丐帮影子护卫", "嫦娥仙子", 100, 1428, 2939)
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\nop_event\\hangnga.lua")
end

function Add_Pet_TaiXu()
  local npcIndex = CreateNpc("武当掌门", "云游真人", 200, 1387, 2879)
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\pet_instance\\reg_npc.lua")
  local npcIndex = CreateNpc("武当掌门", "云游真人", 300, 1749, 3535)
  SetNpcScript(npcIndex, "\\script\\online\\viet_event\\pet_instance\\reg_npc.lua")
end

--宝箱商人
function create_treasuer_chests()
  local tPos = {
    { 300, 1723, 3537 },
    { 350, 1453, 2974 },
    { 150, 1675, 3153 },
    { 200, 1379, 2852 },
    { 500, 1760, 3131 },
    { 100, 1413, 2975 },
    { 400, 1517, 2968 },
  }
  local tPosinfo
  for _, tPosinfo in tPos do
    local nNpcIndex = CreateNpc("西南当铺老板", "宝箱商人", tPosinfo[1], tPosinfo[2], tPosinfo[3])
    SetNpcScript(nNpcIndex, "\\script\\online_activites\\treasure_box\\npc_treasuer_chests.lua")
  end
end

function trap_npc_create()
  --地图传送NPC
  local nNpcIndex;
  local nNpcIndex;
  nNpcIndex = CreateNpc("小燕子信使", "岳灵珊", 502, 1645, 3224)
  SetNpcScript(nNpcIndex, "\\script\\西北区\\华山\\npc\\岳灵珊.lua")
  nNpcIndex = CreateNpc("童子3", "童子", 102, 1456, 3066)
  SetNpcScript(nNpcIndex, "\\script\\世界地图\\桃花小栈\\童子3.lua")
  nNpcIndex = CreateNpc("童女2", "童女", 6009, 1579, 3218)
  SetNpcScript(nNpcIndex, "\\script\\世界地图\\桃花小栈\\童女2.lua")
  nNpcIndex = CreateNpc("童女2", "M玭 уng", 6010, 1579, 3218)
  SetNpcScript(nNpcIndex, "\\script\\世界地图\\桃花小栈\\童女2.lua")
  nNpcIndex = CreateNpc("童女2", "M玭 уng", 6011, 1579, 3218)
  SetNpcScript(nNpcIndex, "\\script\\世界地图\\桃花小栈\\童女2.lua")
  nNpcIndex = CreateNpc("少林僧人", "净慈", 6012, 1579, 3218)
  SetNpcScript(nNpcIndex, "\\script\\世界地图\\少林议事厅\\净慈.lua")
  nNpcIndex = CreateNpc("江湖俊杰", "江湖俊杰", 504, 1343, 2840)
  SetNpcScript(nNpcIndex, "\\script\\西南区\\黑木崖\\神秘教徒.lua")
  nNpcIndex = CreateNpc("吐蕃马车船夫", "吐蕃马车船夫", 6015, 1632, 3242)
  SetNpcScript(nNpcIndex, "\\script\\西南区\\黑木崖\\神秘新教徒.lua")
  nNpcIndex = CreateNpc("吐蕃马车船夫", "吐蕃马车船夫", 6017, 1632, 3242)
  SetNpcScript(nNpcIndex, "\\script\\西南区\\黑木崖\\神秘新教徒.lua")
  nNpcIndex = CreateNpc("吐蕃马车船夫", "Th莕 吐蕃马车船夫 m韎", 6018, 1632, 3242)
  SetNpcScript(nNpcIndex, "\\script\\西南区\\黑木崖\\神秘新教徒.lua")
  nNpcIndex = CreateNpc("童子1", "梅庄书童2", 106, 1300, 3110)
  SetNpcScript(nNpcIndex, "\\script\\西南区\\梅庄\\梅庄书童1.lua")
  nNpcIndex = CreateNpc("童子2", "梅庄书童2", 6016, 1490, 3094)
  SetNpcScript(nNpcIndex, "\\script\\西南区\\梅庄\\梅庄书童2.lua")
  nNpcIndex = CreateNpc("天王帮徒", "看守", 6016, 1586, 3140)
  SetNpcScript(nNpcIndex, "\\script\\世界地图\\梅庄地牢\\看守1.lua")
  nNpcIndex = CreateNpc("天王帮徒", "看守", 6013, 1606, 3206)
  SetNpcScript(nNpcIndex, "\\script\\世界地图\\梅庄地牢\\看守2.lua")
  nNpcIndex = CreateNpc("吐蕃马车船夫", "船夫", 6014, 1536, 3291)
  SetNpcScript(nNpcIndex, "\\script\\世界地图\\西岛\\船夫.lua")
end

function Ambassador_Acitivity()
  local tPos = {
    { 300, 1734, 3523 },
    { 350, 1441, 2954 },
    { 100, 1427, 2958 },
    { 200, 1382, 2845 },
  }
  local tPosinfo
  for _, tPosinfo in tPos do
    -- local nNpcIndex = CreateNpc("职能武林盟主2", "天崖海角活动大使", tPosinfo[1], tPosinfo[2], tPosinfo[3])
    -- SetNpcScript(nNpcIndex, "\\script\\misc\\huoyuedu\\huoyuedu_npc.lua")
 --    local nNpcIndex = CreateNpc("职能武林盟主2", "天崖海角活动大使", tPosinfo[1], tPosinfo[2], tPosinfo[3])
  --   SetNpcScript(nNpcIndex, "\\script\\江南区\\泉州\\npc\\天涯海角传送.lua")
  end
end

function CreateNpcList(tNpcList)
  for _, tNpc in tNpcList do
    local npc = CreateNpc(tNpc[1], tNpc[2], tNpc[3], tNpc[4], tNpc[5]);
    SetNpcScript(npc, tNpc[6] or "");
    if npc > 0 then
    else
      local idx = SubWorldID2Idx(tNpc[3])
      if idx and idx > 0 then
        local szMsg = format("create[%s]npc%s%s】文件", tNpc[1], tNpc[2], tNpc[6] or "")
        WriteLogEx(szMsg)
        print(szMsg)
      end
    end
  end
end

function new_ttd_npc_create()
  --任盈盈
--  local nNpcIndex = CreateNpc("峨嵋俗家首席大弟子", "任盈盈", 150, 1664, 3165);
--  SetNpcScript(nNpcIndex, "\\script\\江南区\\扬州\\npc\\renyingying.lua");
  --任盈盈位置移动
  nNpcIndex = CreateNpc("峨嵋俗家首席大弟子", "任盈盈", 500, 1742, 3039);
  SetNpcScript(nNpcIndex, "\\script\\missions\\hunduantongtianding\\ttd_mission_entry_npc.lua");
end

function shenghuotai_npc_create()
  SendScript2VM("\\script\\online\\olympic\\oly_head.lua", "oly_CreateShenghuoTan()")
end

function Activity_Npc_Add_201209()
  --NPC create time,test modify
  if gf_CheckEventDateEx(71) == 1 then
    local npcIndex = CreateNpc("仙女1", "嫦娥", 400, 1480, 3024);
    SetNpcScript(npcIndex, "\\script\\online_activites\\201208\\change.lua");
  end
end

function Qht_Activity_Event()
  --NPC创建
  qht_create_npc_ds();
  --清理
  qht_gs_daily_clean();
  --创建mission
  qht_create_mission();
end

function Bkl_baoruong()
  local tbBKL_BaoRuong_Pos = {
    { 508, 1622, 3247 }, --Quang Minh ??nh
    { 508, 1622, 3238 },
    { 508, 1632, 3257 },
    { 508, 1641, 3259 },
    { 508, 1632, 3230 },
    { 508, 1640, 3229 },
    { 508, 1649, 3237 },
    { 508, 1650, 3247 },
    { 507, 1614, 3224 }, --Long M?n Tr?n
    { 507, 1609, 3230 },
    { 507, 1614, 3236 },
    { 507, 1618, 3230 },
    { 403, 1478, 2939 }, --Tay Song B?n N?p Nam
    { 403, 1473, 2947 },
    { 403, 1478, 2957 },
    { 403, 1482, 2947 },
    { 402, 1493, 2987 }, --Tay Song B?n N?p B?c
    { 402, 1475, 3024 },
    { 402, 1464, 3012 },
    { 513, 1472, 2989 }, --Hoàng L?ng 1
    { 513, 1477, 2983 },
    { 513, 1482, 2990 },
    { 514, 1478, 2984 }, --Hoàng L?ng 2
    { 514, 1485, 2975 },
    { 514, 1492, 2967 },
    { 514, 1471, 2990 },
    { 410, 1647, 3278 }, --Thiên T?m Th?p 2
    { 410, 1631, 3295 },
    { 410, 1647, 3310 },
    { 410, 1662, 3295 },
    { 411, 1619, 3269 }, --Thiên T?m Th?p 3
    { 411, 1611, 3276 },
    { 411, 1611, 3261 },
    { 411, 1603, 3284 },
    { 411, 1603, 3252 },
    { 411, 1603, 3269 },
    { 506, 1375, 2748 }, --M? Cung Sa M?c
    { 506, 1367, 2732 },
    { 506, 1382, 2763 },
    { 506, 1357, 2721 },
    { 510, 1506, 3025 }, --D??c V??ng ??ng
    { 510, 1506, 3037 },
    { 510, 1498, 3025 },
    { 510, 1514, 3025 },
  }
  for i = 1, getn(tbBKL_BaoRuong_Pos) do
    local npcIndex = CreateNpc("箱子钱", "箱子", tbBKL_BaoRuong_Pos[i][1], tbBKL_BaoRuong_Pos[i][2],
      tbBKL_BaoRuong_Pos[i][3]);
    --	local npcIndex = CreateNpc("R?琻g ti襫","B秓 r?琻g B筩h Kim L謓h",507,1614,3224)
    SetNpcScript(npcIndex, "\\script\\vng\\bkl_box\\bkl_box_npc.lua");
  end
end

function tuyetanh_baoruong() --QuyTy_baoruong
  local tbQT_BaoRuong_Pos = {
    { 100, 1289, 3105 },     --Tuy?t ?nh
    { 100, 1294, 3109 },
    { 100, 1302, 3115 },
    { 100, 1304, 3101 },
    { 500, 1810, 3014 },
    { 500, 1810, 2996 },
    { 500, 1803, 3007 },
    { 500, 1816, 3003 },
    { 400, 1400, 2934 },
  }
  for i = 1, getn(tbQT_BaoRuong_Pos) do
    local npcIndex = CreateNpc("钱箱", "箱子", tbQT_BaoRuong_Pos[i][1], tbQT_BaoRuong_Pos[i][2], tbQT_BaoRuong_Pos[i][3]);
    SetNpcScript(npcIndex, "\\script\\vng\\quyty_box\\quyty2013_box_npc.lua");
  end
end

function chieuda_baoruong()
  local tbQT_BaoRuong_Pos = {
    { 300, 1824, 3670 }, --Chi?u D?
    { 300, 1836, 3666 },
    { 300, 1829, 3660 },
    { 300, 1829, 3675 },
    { 350, 1603, 2935 },
    { 350, 1603, 2945 },
    { 350, 1613, 2948 },
    { 350, 1612, 2935 },
    { 400, 1406, 2925 },
  }
  for i = 1, getn(tbQT_BaoRuong_Pos) do
    local npcIndex = CreateNpc("钱箱", "箱子", tbQT_BaoRuong_Pos[i][1], tbQT_BaoRuong_Pos[i][2], tbQT_BaoRuong_Pos[i][3]);
    SetNpcScript(npcIndex, "\\script\\vng\\quyty_box\\quyty2013_box_npc.lua");
  end
end

function xichtho_baoruong()
  local tbQT_BaoRuong_Pos = {
    { 200, 1439, 2716 }, -- Xích Th?
    { 200, 1445, 2722 },
    { 200, 1438, 2728 },
    { 200, 1430, 2722 },
    { 150, 1772, 3118 },
    { 150, 1772, 3129 },
    { 150, 1784, 3129 },
    { 150, 1783, 3116 },
    { 400, 1412, 2915 },
  }
  for i = 1, getn(tbQT_BaoRuong_Pos) do
    local npcIndex = CreateNpc("钱箱", "箱子", tbQT_BaoRuong_Pos[i][1], tbQT_BaoRuong_Pos[i][2], tbQT_BaoRuong_Pos[i]
      [3]);
    SetNpcScript(npcIndex, "\\script\\vng\\quyty_box\\quyty2013_box_npc.lua");
  end
end

function npcVanMay()
  local npcIndexVanMay = CreateNpc("游方相士", "游方相士", 100, 1274, 2962);
  SetNpcScript(npcIndexVanMay, "\\script\\vng\\vanmay_daohuu\\vanmay_npc.lua");
end

function meihuayingchun_npc_create()
  if gf_CheckEventDateEx(81) ~= 1 then
    return 0;
  end
  local npcIdnex;
  npcIndex = CreateNpc("四灵树3_2", "金梅", 300, 1768, 3536);
  SetNpcScript(npcIndex, "\\script\\online_activites\\201212\\meihuashu.lua");
  npcIndex = CreateNpc("四灵树3_2", "金梅", 200, 1407, 2832);
  SetNpcScript(npcIndex, "\\script\\online_activites\\201212\\meihuashu.lua");
  npcIndex = CreateNpc("四灵树3_2", "金梅", 100, 1401, 2992);
  SetNpcScript(npcIndex, "\\script\\online_activites\\201212\\meihuashu.lua");
  npcIndex = CreateNpc("四灵树3_2", "金梅", 150, 1703, 3136);
  SetNpcScript(npcIndex, "\\script\\online_activites\\201212\\meihuashu.lua");
  npcIndex = CreateNpc("四灵树3_2", "金梅", 350, 1464, 2960);
  SetNpcScript(npcIndex, "\\script\\online_activites\\201212\\meihuashu.lua");
  npcIndex = CreateNpc("四灵树3_2", "金梅", 400, 1512, 2977);
  SetNpcScript(npcIndex, "\\script\\online_activites\\201212\\meihuashu.lua");
  npcIndex = CreateNpc("四灵树3_2", "金梅", 500, 1768, 3136);
  SetNpcScript(npcIndex, "\\script\\online_activites\\201212\\meihuashu.lua");
end

function zhenqi_battle_init()
  ZQ_NpcCreate();
  ZQ_CreateChannel();
end

--function kuafu_battle_init()
--	KF_Battle_BMR();
--end
function VBonus_NPC()
  local nVBONUS_STARTDATE = 13062000
  local nVBONUS_ENDDATE = 13080900
  local nDate = tonumber(date("%y%m%d%h"))
  if nDate >= nVBONUS_STARTDATE and nDate <= nVBONUS_ENDDATE then
    if GetGlbValue(1023) == 80 then
      npcIndex = CreateNpc("钱箱", "保护友好的机房", 200, 1433, 2866)
      SetNpcScript(npcIndex, "\\script\\vng\\vbonus\\top_chuyensinh.lua");
    end
  end
end

function Vip_NPC()
  if CFG_VipCare == 1 then
   -- local npcIndex = CreateNpc("大理二皇子", "扶摇子", 100, 1439, 2993);
    SetNpcScript(npcIndex, "\\script\\江南区\\泉州\\npc\\npchecheng.lua");
  end
end

function dixuangong_join_npc()
  local npcIndex = CreateNpc("昆仑首席标准男", "昆仑派云曦和", 500, 1778, 3097);
  SetNpcScript(npcIndex, "\\script\\missions\\dixuangong\\npc\\entrynpc.lua");
end

function biwu_3v3_init()
  if Is3v3SystemOpen() ~= 1 then
    return 0;
  end
  local nVersion, nCurGs = GetRealmType();
  if nCurGs == 1 then
    ClearMapNpc(8000)
    P3v3_Enable(1);
    local npcIndex = CreateNpc("昆仑首席标准男", "未知名称", 8000, 1404, 2858);
    SetNpcScript(npcIndex, "\\script\\missions\\nvn\\3v3npc.lua");
  end
end

--武王任务
function wuwang_task_createnpc()
  local npcIndex;
  npcIndex = CreateNpc("周不惑", "周不惑", 6073, 1589, 3213);
  SetNpcScript(npcIndex, "\\script\\世界地图\\镇妖室\\zhoubuhuo.lua");
  npcIndex = CreateNpc("柴凰儿", "柴凰儿", 6073, 1592, 3213)
  SetNpcScript(npcIndex, "\\script\\世界地图\\镇妖室\\caifenger.lua");
end

----帮会大使
function tong_melee_npc_create()
	local nVersion,nCurGs = GetRealmType();
	if SubWorldID2Idx(100) ~= -1 and nCurGs == 1 then
		local nNpcIndex = CreateNpc("STR_G_WOMAN_SEXY", "帮派特派专员", 100, 1421, 2990);
		SetNpcScript(nNpcIndex, "\\script\\世界地图\\跨服演武场\\npc\\tong_ambassagor.lua");
	end
end

----在成都创建跨服功能领奖人npc
--function kuafu_lingjiang_npc_create()
--	local nVersion,nCurGs = GetRealmType();
--	if SubWorldID2Idx(300) ~= -1 and nCurGs == 0 then
--			local nNpcIndex = CreateNpc("ZM_jieyingren", "跨服领奖人", 300, 1855, 3556);
--			SetNpcScript(nNpcIndex, "\\script\\中原二区\\成都\\npc\\kuafu_lingjiang_npc.lua");
--	end
--end

function AddTYNpc()
  --先锋杨宗保（200 1378 3063） （100 1430 2791）（300,1807,3349）（350,1407,2853）
  --先锋穆桂英（200 1372 3068）（100 1436 2784）（300,1803,3353）（350,1413,2856）
  local tNpcs = {
    { "先锋杨宗保", "先锋杨宗保", { 350, 1407, 2853 }, "\\script\\missions\\taiyi\\yangzongbao_npc.lua" },
    { "先锋杨宗保", "先锋杨宗保", { 300, 1807, 3349 }, "\\script\\missions\\taiyi\\yangzongbao_npc.lua" },
    { "先锋杨宗保", "先锋杨宗保", { 200, 1378, 3063 }, "\\script\\missions\\taiyi\\yangzongbao_npc.lua" },
    { "先锋杨宗保", "先锋杨宗保", { 100, 1430, 2791 }, "\\script\\missions\\taiyi\\yangzongbao_npc.lua" },
    { "先锋穆桂英", "先锋穆桂英", { 350, 1413, 2856 }, "\\script\\missions\\taiyi\\muguiying_npc.lua" },
    { "先锋穆桂英", "先锋穆桂英", { 300, 1803, 3353 }, "\\script\\missions\\taiyi\\muguiying_npc.lua" },
    { "先锋穆桂英", "先锋穆桂英", { 200, 1372, 3068 }, "\\script\\missions\\taiyi\\muguiying_npc.lua" },
    { "先锋穆桂英", "先锋穆桂英", { 100, 1436, 2784 }, "\\script\\missions\\taiyi\\muguiying_npc.lua" },
  };
  for i = 1, getn(tNpcs) do
    if SubWorldID2Idx(tNpcs[i][3][1]) ~= -1 then
      local nIndex = CreateNpc(tNpcs[i][1], tNpcs[i][2], tNpcs[i][3][1], tNpcs[i][3][2], tNpcs[i][3][3]);
      SetNpcScript(nIndex, tNpcs[i][4]);
    end
  end
end

function AddLifeSkillNpc()
  local npcIdx = CreateNpc("老板娘", "杜四娘", 350, 1441, 2914);
  SetNpcScript(npcIdx, "\\script\\中原二区\\成都\\npc\\杜四娘.lua");
end

function Plus123Pay()
  local npcIndexZzd = CreateNpc("老板娘", "雁门关传送", 100, 1460, 2967);
  SetNpcScript(npcIndexZzd, "\\script\\江南区\\泉州\\npc\\雁门关传送.lua");
end

function AddHeiYiZhuangShi()
  local tPos = {
    { 219, 1671, 3217 },
    { 219, 1666, 3222 },
    { 219, 1663, 3229 },
    { 219, 1656, 3235 },
    { 219, 1663, 3246 },
    { 219, 1671, 3258 },
    { 219, 1682, 3249 },
    { 219, 1690, 3239 },
    { 219, 1683, 3226 },
    { 219, 1675, 3219 },
  }
  for i = 1, getn(tPos) do
    CreateNpc("黑袍使者1", "黑袍使者", tPos[i][1], tPos[i][2], tPos[i][3]);
  end
  tPos = {
    { 413,  1863, 3269 },
    { 8010, 1601, 3222 },
  }
  for i = 1, getn(tPos) do
    local npcIndex = CreateNpc("天王帮徒", "蚩火教看守", tPos[i][1], tPos[i][2], tPos[i][3])
    SetNpcScript(npcIndex, "\\script\\西南区\\龙眼洞二层\\npc\\蚩火教看守.lua");
  end
  CreateNpc("苍鹰", "苍鹰", 8010, 1599, 3188, 6);
end

function AddActivtySnowMan()
  SendScript2VM("\\script\\online_activites\\201412\\tong_christmas_tree.lua", "tct_create_snowman()");
end

function AddSnowBattleNpc()
  SendScript2VM("\\script\\online\\snowbattle\\head.lua", "SB_SnowBattleNpcCreate()");
end

function AddDecorateNpc()
  SendScript2VM("\\script\\online_activites\\201502\\spring_decorate.lua", "sd_CreateDecorateNpc()");
end

function AddYpNpc()
  CreateNpcList({
    { "百晓生", "百晓生", 425, 1788, 3152, "\\script\\tong\\npc_talk.lua" },
    { "寒丹心", "寒丹心", 425, 1705, 3174, "\\script\\tong\\npc_talk.lua" },
    { "杨三宝", "杨三宝", 425, 1646, 3225, "\\script\\tong\\npc_talk.lua" },
    { "陈卓浩", "陈卓浩", 425, 1642, 3229, "\\script\\tong\\npc_talk.lua" },
    { "萧SS", "萧SS", 425, 1751, 3100, "\\script\\tong\\npc_talk.lua" },
    { "宝珠金刚", "宝珠金刚", 425, 1658, 3217, "\\script\\tong\\npc_talk.lua" },
    { "仲开荣", "仲开荣", 425, 1740, 3301, "\\script\\tong\\npc_talk.lua" },
    { "唐梦琳", "唐梦琳", 425, 1705, 3315, "\\script\\tong\\npc_talk.lua" },
    { "秦V命", "秦命", 425, 1721, 3300, "\\script\\tong\\npc_talk.lua" },
    { "吴？不维", "吴不维", 425, 1853, 3190, "\\script\\tong\\npc_talk.lua" },
    { "中原图箱", "什么？嗯？", 425, 1691, 3229, "\\script\\tong\\npc_talk.lua" },
    { "嘘？中原典当", "杂货店", 425, 1723, 3259, "\\script\\tong\\npc_talk.lua" },
    { "中原掌药", "杂货店", 425, 1734, 3274, "\\script\\tong\\npc_talk.lua" },
--    { "未知名称", "未知名称", 425, 1703, 3236, "\\script\\tong\\npc_talk.lua" },
 --   { "未知名称", "未知名称", 425, 1717, 3251, "\\script\\tong\\npc_talk.lua" },
 --   { "未知名称", "未知名称", 425, 1640, 3304, "\\script\\tong\\npc_talk.lua" },
 --   { "未知名称", "未知名称", 425, 1655, 3320, "\\script\\tong\\npc_talk.lua" },
 --   { "未知名称", "未知名称", 425, 1668, 3325, "\\script\\tong\\npc_talk.lua" },
 --   { "未知名称", "未知名称", 425, 1675, 3330, "\\script\\tong\\npc_talk.lua" },
  --  { "未知名称", "未知名称", 425, 1630, 3284, "\\script\\tong\\npc_talk.lua" },
  --  { "未知名称", "未知名称", 425, 1635, 3289, "\\script\\tong\\npc_talk.lua" },
  --  { "未知名称", "未知名称", 425, 1837, 3150, "\\script\\tong\\npc_talk.lua" },
  --  { "未知名称", "未知名称", 425, 1844, 3158, "\\script\\tong\\npc_talk.lua" },
  });

  CreateNpcList({
    --{"甑子丹", "六扇门声望使", 6300, 1408, 3274, "\\script\\pop\\npc_liushanmen.lua"},
    --{"镖局联盟声望使", "镖局联盟声望使", 6300, 1347, 3251, "\\script\\pop\\npc_biaojulianmeng.lua"},
    --{"商会联盟声望使", "商会联盟声望使", 6300, 1354, 3128, "\\script\\pop\\npc_shanghuilianmeng.lua"},
    --{"萨迦明甫", "武林盟声望使萨迦明甫", 6100, 1646, 3639, "\\script\\pop\\npc_sajiamingpu.lua"},
    --{"李傲天", "武林盟声望使李傲天", 6200, 1484, 2645, "\\script\\pop\\npc_liaotian.lua"},
    --{"段子杰", "武林盟声望使段子杰", 6000, 1585, 2756, "\\script\\pop\\npc_duanzijie.lua"},
    { "遗失包裹", "遗失包裹", 311, 1480, 2988 },
    { "少林执事尸体", "少林执事尸体", 311, 1365, 2966 },
    { "丐帮弟子尸体", "丐帮弟子尸体", 216, 1783, 3621 },
    { "峨嵋大师姐", "峨嵋大师姐", 302, 1593, 2805 },
    { "武当大师兄", "武当大师兄", 302, 1591, 2896 },
    { "峨嵋小师妹", "峨嵋小师妹", 302, 1533, 2895 },
    { "少林大弟子", "少林大弟子", 302, 1600, 2888 },
    { "云无崖", "云无崖", 302, 1589, 2872 },
    { "黑衣人1", "黑衣人1", 216, 1611, 3572 },
    { "黑衣人2", "黑衣人2", 216, 1672, 3677 },
    { "黑衣人3", "黑衣人3", 216, 1798, 3298 },
    { "黑衣人4", "黑衣人4", 216, 1848, 3575 },
    { "月亮婆婆", "月亮婆婆", 408, 1563, 3172 },
    { "禾卡甘", "禾卡甘", 420, 1721, 3587 },
    { "苗岭傀儡力士", "苗岭傀儡力士", 420, 1715, 3595 },
    { "苗岭傀儡勇士", "苗岭傀儡勇士", 420, 1725, 3596 },
    { "大理皇族统军", "大理皇族统军", 6000, 1476, 2437 },
  });

  --	local nNpcIdx = CreateNpc("灵犀剑亦可陵","灵犀剑亦可陵",6300,1475,3228)
  --	SetNpcScript(nNpcIdx,"\\script\\pop\\npc_yikelin.lua")
  --	SetNpcRemoveScript(nNpcIdx, "\\script\\pop\\npc_yikelin.lua");
  --	ChangeNpcToFight(nNpcIdx, 0, 6)
  --
  --	nNpcIdx = CreateNpc("破魂刀林峰", "破魂刀林峰", 6300, 1358, 3385);
  --	SetNpcScript(nNpcIdx, "\\script\\pop\\npc_linfeng.lua");
  --	SetNpcRemoveScript(nNpcIdx, "\\script\\pop\\npc_linfeng.lua");
  --	ChangeNpcToFight(nNpcIdx, 0, 6)
  --
  --	nNpcIdx = CreateNpc("鬼影笔李志杰", "鬼影笔李志杰", 6300, 1283, 3236)
  --	SetNpcScript(nNpcIdx, "\\script\\pop\\npc_lizhijie.lua")
  --	SetNpcRemoveScript(nNpcIdx, "\\script\\pop\\npc_lizhijie.lua");
  --	ChangeNpcToFight(nNpcIdx, 0, 6)
  --
  --	nNpcIdx = CreateNpc("无情爪萧晴", "无情爪萧晴", 6300, 1462, 3382)
  --	SetNpcScript(nNpcIdx, "\\script\\pop\\npc_xiaoqin.lua")
  --	SetNpcRemoveScript(nNpcIdx, "\\script\\pop\\npc_xiaoqin.lua");
  --	ChangeNpcToFight(nNpcIdx, 0, 6)
  --
  --	nNpcIdx = CreateNpc("镖局奸细李尘风", "镖局奸细李尘风", 6400, 1780, 3173)
  --	SetNpcScript(nNpcIdx, "\\script\\pop\\npc_lichenfeng.lua")
  --	SetNpcRemoveScript(nNpcIdx, "\\script\\pop\\npc_lichenfeng.lua");
  --	ChangeNpcToFight(nNpcIdx, 0, 6);

  CreateNpc("莫烟V？", "T？宝阁柳冰清", 425, 1795, 3187);
  --CreateNpc("zongbiaotou_yuntianqi", "天行镖局总镖头天启", 6300, 1363, 3244);
  CreateNpc("Jinrebiaoshi", "“标王联盟？”星柔？", 6300, 1369, 3228);
  CreateNpc("Jinrebiaoshi", "“标王联盟？”星柔？", 6300, 1360, 3239);
  CreateNpc("萧车萧局", "萧车萧局", 6300, 1365, 3234);
  CreateNpc("大k？城门", "C？萧局", 6300, 1371, 3224);
  CreateNpc("朝廷密探沈忠", "朝廷密探沈忠", 6400, 1722, 3275);
  CreateNpc("qianfuwren", "嘘？钱夫人万家钱庄", 6300, 1330, 3134);
  CreateNpc("小白？b？）", "Tr？小白", 6300, 1331, 3131);
  CreateNpc("linjiacheng", "林嘉诚——富人", 6300, 1342, 3121);
  CreateNpc("什么？嗯？商会", "什么？嗯？商会", 6300, 1350, 3116);
  CreateNpc("鲜花1", " ", 6300, 1342, 3115);
  CreateNpc("鲜花1", " ", 6300, 1352, 3115);
  CreateNpc("资源宝箱", "宝藏", 6300, 1347, 3111);
  CreateNpc("沙漠宝箱", " ", 6300, 1344, 3112);
  CreateNpc("沙漠宝箱", " ", 6300, 1348, 3113);
  CreateNpc("沙漠宝箱", " ", 6300, 1351, 3111);
  --CreateNpc("冰心", "六扇门风云二使之踏云", 6300, 1410, 3256);
  CreateNpc("糖花3", " ", 6300, 1409, 3248);
  CreateNpc("糖花3", " ", 6300, 1415, 3257);
  CreateNpc("六扇高？3", "六扇门精英", 6300, 1413, 3258);
  CreateNpc("六扇高？3", "六扇门精英", 6300, 1410, 3250);
  CreateNpc("六扇高？3", "六扇门精英", 6300, 1407, 3258);
  CreateNpc("道人流亡展翔", "道人流亡展翔", 6300, 1411, 3502);
end

function AddReborn3TaskNpc()
  CreateNpcList({
  {"峨嵋小师姐1","峨嵋小师姐",200, 1390, 2843},
  {"峨嵋小师姐2","峨嵋小师姐",200, 1390, 2843},
  {"峨嵋小师姐3","峨嵋小师姐",200, 1390, 2843},
  {"峨嵋小师姐4","峨嵋小师姐",200, 1390, 2843},	
  {"峨嵋小师姐5","峨嵋小师姐",200, 1390, 2843},
  
  {"峨嵋小师姐1","峨嵋小师姐",102, 1472, 3038},
  {"峨嵋小师姐2","峨嵋小师姐",102, 1473, 3039},
  {"峨嵋小师姐3","峨嵋小师姐",102, 1471, 3037},
  {"峨嵋小师姐4","峨嵋小师姐",102, 1470, 3036},
  {"峨嵋小师姐5","峨嵋小师姐",100, 1564, 2920},
  });
end

function AddJDYYNpc()
  tNpcs = {
    { "燕云华圣洛妃", "花圣洛妃", { 300, 1792, 3565 }, "\\script\\missions\\jiandangyanyun\\npcs\\luofei_npc.lua" },
  };
  for i = 1, getn(tNpcs) do
    if SubWorldID2Idx(tNpcs[i][3][1]) ~= -1 then
      local nIndex = CreateNpc(tNpcs[i][1], tNpcs[i][2], tNpcs[i][3][1], tNpcs[i][3][2], tNpcs[i][3][3]);
      SetNpcScript(nIndex, tNpcs[i][4]);

      AddUnitStates(nIndex, 7, 0);
      AddUnitStates(nIndex, 8, -GetUnitCurStates(nNpcIdx, 8)); --视野变0
      ChangeNpcToFight(nIndex, 0, 6);
    end
  end
end

function AddNpcMz()
  --    少林
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 204, 1513, 3240);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 204, 1517, 3244);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 204, 1513, 3248);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 204, 1510, 3243);
  -- 武当
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 312, 1936, 3419);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 312, 1942, 3426);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 312, 1937, 3434);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 312, 1931, 3427);
  --峨眉
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 303, 1602, 3230);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 303, 1596, 3236);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 303, 1601, 3244);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 303, 1606, 3237);
  --丐帮
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 209, 1590, 3240);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 209, 1595, 3246);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 209, 1590, 3251);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 209, 1585, 3242);
  --唐门
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 305, 1525, 2911);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 305, 1520, 2917);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 305, 1525, 2921);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 305, 1529, 2914);
  --杨门
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 219, 1633, 3286);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 219, 1640, 3281);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 219, 1645, 3287);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 219, 1638, 3294);
  --五毒
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 407, 1558, 3274);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 407, 1550, 3282);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 407, 1555, 3288);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 407, 1562, 3280);
  --翠烟
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 404, 1461, 2605);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 404, 1455, 2601);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 404, 1460, 2614);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 404, 1466, 2604);
  --昆仑
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 507, 1797, 3191);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 507, 1800, 3188);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 507, 1803, 3190);
  --明教
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 105, 1415, 3179);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 105, 1420, 3187);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 105, 1425, 3179);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "门派练功木桩", 105, 1420, 3170);



  --新手练功桩
  local npcIndexJt04 = CreateNpc("新手练功木桩", "新手练功木桩", 108, 1451, 3190);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "新手练功木桩", 108, 1444, 3190);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "新手练功木桩", 108, 1444, 3200);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "新手练功木桩", 108, 1451, 3200);


  local npcIndexJt04 = CreateNpc("新手练功木桩", "新手练功木桩", 203, 1534, 3116);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "新手练功木桩", 203, 1541, 3116);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "新手练功木桩", 203, 1541, 3125);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "新手练功木桩", 203, 1534, 3125);

  local npcIndexJt04 = CreateNpc("新手练功木桩", "新手练功木桩", 304, 1570, 2864);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "新手练功木桩", 304, 1578, 2864);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "新手练功木桩", 304, 1578, 2876);
  local npcIndexJt04 = CreateNpc("新手练功木桩", "新手练功木桩", 304, 1570, 2876);
end;
