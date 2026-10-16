-- =========================================================
-- File: 势力地图脚本

-- Date: 2020118
-- =========================================================
Include("\\script\\三国势力\\addnpcandtrap.lua")

function shiliditu()--势力接引npc
	local npcIndexYg = CreateNpc("完颜洪图", "完颜洪图",604,1343,2900);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\shili_man.lua");
	local npcIndexYg = CreateNpc("完颜秋荻", "女真使者完颜秋荻",604,1346,2885);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\女真使者完颜秋荻.lua");
	local npcIndexYg = CreateNpc("赫连元安", "西夏使者赫连元安",604,1382,2844);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\西夏使者赫连元安.lua");
	local npcIndexYg = CreateNpc("李继星", "李继星",604,1390,2854);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\shili_man.lua");
	local npcIndexYg = CreateNpc("速达康真", "速达康真",604,1350,2836);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\shili_man.lua");
	local npcIndexYg = CreateNpc("彤云", "拜火教使者彤云",604,1358,2836);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\拜火教使者彤云.lua");
	local npcIndexYg = CreateNpc("车夫", "红莲跳转人",5077,1928,3568);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\红莲跳转人.lua");
	local npcIndexYg = CreateNpc("车夫", "红莲跳转人",5077,1859,3626);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\红莲跳转人.lua");
	local npcIndexYg = CreateNpc("车夫", "红莲跳转人",5077,1741,3690);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\红莲跳转人.lua");	
	local npcIndexYg = CreateNpc("车夫", "红莲跳转人",5077,1849,3226);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\红莲跳转人.lua");	
	local npcIndexYg = CreateNpc("车夫", "红莲跳转人",5077,1692,3123);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\红莲跳转人.lua");	
	local npcIndexYg = CreateNpc("车夫", "云中跳转人",5078, 1865 ,3266);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\云中跳转人.lua");		
	local npcIndexYg = CreateNpc("车夫", "云中跳转人",5078, 1887 ,3190);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\云中跳转人.lua");	
		local npcIndexYg = CreateNpc("车夫", "中原车夫",5077, 1668 ,3227);
	   SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\返回中原.lua");	
		local npcIndexYg = CreateNpc("车夫", "中原车夫",5077, 1835,3351);
	    SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\返回中原.lua");			
		local npcIndexYg = CreateNpc("车夫", "中原车夫",5077, 1602 ,3357);
	   SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\返回中原.lua");			
		local npcIndexYg = CreateNpc("车夫", "中原车夫",5077, 1531 ,3428);
	    SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\返回中原.lua");	
--	local npcIndexYg = CreateNpc("中原马车船夫", "车夫",5077,1622,3348);
--	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\车夫.lua");
	local npcIndexYg = CreateNpc("中原药店掌柜", "药店老板",5077,1606,3373);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\药店老板.lua");
	local npcIndexYg = CreateNpc("中原储物柜", "物品保管员",5077,1591,3344);
	SetNpcScript(npcIndexYg, "\\script\\三国势力\\npc\\物品保管员.lua");

	local npcIndexYg = CreateNpc("辽国斥候", "辽国斥候",5077,1648,3232);
	local npcIndexYg = CreateNpc("辽国斥候", "辽国斥候",5077,1664,3264);
	local npcIndexYg = CreateNpc("辽国斥候", "辽国斥候",5077,1688,3264);
	local npcIndexYg = CreateNpc("辽国斥候", "辽国斥候",5077,1704,3296);
	local npcIndexYg = CreateNpc("辽国斥候", "辽国斥候",5077,1664,3296);
	local npcIndexYg = CreateNpc("辽国密探", "辽国密探",5077,1736,3296);
	local npcIndexYg = CreateNpc("辽国密探", "辽国密探",5077,1760,3280);
	local npcIndexYg = CreateNpc("辽国密探", "辽国密探",5077,1744,3328);
	local npcIndexYg = CreateNpc("辽国密探", "辽国密探",5077,1784,3312);
	local npcIndexYg = CreateNpc("风堂武卫", "风堂武卫",5077,1840,3376);
	local npcIndexYg = CreateNpc("风堂武卫", "风堂武卫",5077,1824,3392);
	local npcIndexYg = CreateNpc("风堂武卫", "风堂武卫",5077,1840,3392);
	local npcIndexYg = CreateNpc("风堂武卫", "风堂武卫",5077,1840,3344);
	local npcIndexYg = CreateNpc("云州虎贲", "云州虎贲",5077,1784,3264);
	local npcIndexYg = CreateNpc("云州虎贲", "云州虎贲",5077,1800,3264);
	local npcIndexYg = CreateNpc("云州虎贲", "云州虎贲",5077,1784,3296);
	local npcIndexYg = CreateNpc("迷途百姓", "迷途百姓",5077,1752,3360);
	local npcIndexYg = CreateNpc("迷途百姓", "迷途百姓",5077,1744,3408);
	local npcIndexYg = CreateNpc("迷途百姓", "迷途百姓",5077,1720,3264);
	local npcIndexYg = CreateNpc("天阴西南守阵精英", "天阴西南守阵精英",5077,1640,3232);
	local npcIndexYg = CreateNpc("天阴西南守阵精英", "天阴西南守阵精英",5077,1712,3248);
	local npcIndexYg = CreateNpc("天阴西南守阵精英", "天阴西南守阵精英",5077,1672,3280);
	local npcIndexYg = CreateNpc("天阴西北守阵精英", "天阴西北守阵精英",5077,1792,3568);
	local npcIndexYg = CreateNpc("天阴西北守阵精英", "天阴西北守阵精英",5077,1816,3552);
	local npcIndexYg = CreateNpc("天阴西北守阵精英", "天阴西北守阵精英",5077,1848,3568);	
	local npcIndexYg = CreateNpc("假冒的凌烟弟子", "假冒的凌烟弟子",5078,1815,2883);
	local npcIndexYg = CreateNpc("假冒的凌烟弟子", "假冒的凌烟弟子",5078,1789,2808);
	local npcIndexYg = CreateNpc("假冒的凌烟弟子", "假冒的凌烟弟子",5078,1764,2819);
	local npcIndexYg = CreateNpc("假冒的凌烟弟子", "假冒的凌烟弟子",5078,1702,2828);
	local npcIndexYg = CreateNpc("假冒的凌烟弟子", "假冒的凌烟弟子",5078,1679,2794);
	local npcIndexYg = CreateNpc("假冒的凌烟弟子", "假冒的凌烟弟子",5078,1661,2818);
	local npcIndexYg = CreateNpc("秃鹫", "秃鹫",5078,1705,2993);
	local npcIndexYg = CreateNpc("秃鹫", "秃鹫",5078,1677,2983);
	local npcIndexYg = CreateNpc("秃鹫", "秃鹫",5078,1688,2957);
	local npcIndexYg = CreateNpc("秃鹫", "秃鹫",5078,1726,2922); 
	local npcIndexYg = CreateNpc("秃鹫", "秃鹫",5078,1836,2857);
	local npcIndexYg = CreateNpc("龙骧死士", "龙骧死士",5078,1825,3072);
	local npcIndexYg = CreateNpc("龙骧死士", "龙骧死士",5078,1840,3061);
	local npcIndexYg = CreateNpc("龙骧死士", "龙骧死士",5078,1856,3067);
	local npcIndexYg = CreateNpc("龙骧死士", "龙骧死士",5078,1748,3027);
	local npcIndexYg = CreateNpc("虎翼骁骑", "虎翼骁骑",5078,1771,3180);
	local npcIndexYg = CreateNpc("虎翼骁骑", "虎翼骁骑",5078,1734,3214);
	local npcIndexYg = CreateNpc("虎翼骁骑", "虎翼骁骑",5078,1714,3171);
	local npcIndexYg = CreateNpc("虎翼骁骑", "虎翼骁骑",5078,1694,3158);
	local npcIndexYg = CreateNpc("虎翼骁骑", "虎翼骁骑",5078,1783,3128);
	local npcIndexYg = CreateNpc("红莲山贼", "红莲山贼",5078,1867,3197);
	local npcIndexYg = CreateNpc("红莲山贼", "红莲山贼",5078,1838,3215);
	local npcIndexYg = CreateNpc("红莲山贼", "红莲山贼",5078,1821,3247);
	local npcIndexYg = CreateNpc("红莲山贼", "红莲山贼",5078,1820,3239);
	local npcIndexYg = CreateNpc("红莲山贼", "红莲山贼",5078,1820,3239);
	local npcIndexYg = CreateNpc("红莲强盗首领","红莲强盗首领",5078,1777,3185);
	local npcIndexYg = CreateNpc("红莲强盗首领","红莲强盗首领",5078,1748,3008);
	ypAddTrap()--安全区
end
