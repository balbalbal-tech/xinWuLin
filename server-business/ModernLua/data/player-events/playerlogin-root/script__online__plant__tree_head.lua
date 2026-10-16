Include("\\script\\lib\\globalfunctions.lua");
Include("\\script\\class\\clause3.lua");
Include("\\script\\lib\\itemfunctions.lua");

Include("\\script\\system_switch_config.lua")
Include("\\script\\lib\\lingshi_head.lua");
Include("\\script\\server_allaward.lua")
TREELIFETIME = 5*60;	--树的生命：5分钟
PLANT_SMALL_TREE_LIMIT = 16;	--每天种小树的数量限制 -- 20101122
PLANT_BIG_TREE_LIMIT = 9999;	--每天种大树的数量限制

TASK_GET_AWARD_DATE = 418;	--记录领取奖励的日期
TASK_GET_AWARD_COUNT = 419;	--记录当天领取奖励的次数
TASK_TREEINDEX = 420;	--记录玩家种的树的NPC索引
TASK_TREEGROW = 421;	--记录树的生成程度
TASK_PLANTTIME = 422;	--记录种下树的时间，单位为秒
TASK_GETSEEDCOUNT = 423;	--记录玩家当天得种子的次数
TASK_GETSEEDDATE = 424;	--记录玩家上次得种子的日期
TASK_GETSEEDHOUR = 425;	--记录玩家上次得种子的具体时间（小时）
TASK_TREEINDEX_SMALL = 426;	--记录玩家种的小树的NPC索引
TASK_TREEGROW_SMALL = 427;	--记录小树的生成程度
TASK_PLANTTIME_SMALL = 428;	--记录种下小树的时间，单位为秒
TASK_PLAN_SMALLTREE_COUNT = 429	--记录玩家当天种小树的次数
TASK_PLAN_SMALLTREE_DATE = 430	--记录玩家种下小树的日期
TASK_PLAN_BIGTREE_COUNT = 431	--记录玩家当天种大树的次数
TASK_PLAN_BIGTREE_DATE = 432	--记录玩家种下大树的日期

TREETYPE = {	--模板名，NPC名字，间隔时间，所需露水
		{"玫瑰花小苗","太虚般若树芽",6,1},
		{"玫瑰花小苗","太虚般若树苗",6,1},
		{"玫瑰花骨朵","太虚般若小树",6,1},
		{"多蜜花果树小","太虚般若大树",6,1},
		{"多蜜花果树中","太虚般若花树",6,2},
		{"多蜜花果树大","太虚般若果树",6,2}, 
};

SMALLTREETYPE = {	--模板名，NPC名字，间隔时间，所需露水
		{"玫瑰花小苗","小太虚般若树芽",6,1},
		{"玫瑰花小苗","小太虚般若树苗",6,1},
		{"玫瑰花骨朵","太虚般若小树",6,1},
}

TREEPLACE = {	
		[108] = "泉州府北",
		--[203] = "汴京府西",
		--[301] = "成都府西",
		--[504] = "凤翔府北",
};

function Create_Map_Trigger()
	local bCreateFailed = 0;	
	for i=1,5 do	
		Tid = 1107 + i
		Tidx = 3113 + i
		if GetTrigger(Tidx) == 0 then
			if CreateTrigger(2,Tid,Tidx) == 0 then	--创建进入离开种树地图触发器
				bCreateFailed = 1	--某一个触发器创建失败了
			end
		end;
	end;
	if bCreateFailed == 1 then
		WriteLog("[种植般若树种(失败)]:"..GetName().."连接 server (3113~3118) 失败。")
	end
end;

function checktime()
	local nTime = tonumber(date("%H%M"));
	if (not ((0001 <= nTime  and nTime < 2359) or (2359 <= nTime and nTime < 0001))) then	--只在13-15点和18-23点内开放
		return 0;
	else
		return 1;	--07年2月9日，IB服务器改为任何时间都可种
	end;
end;

function checkplace()	--是否在指定地点。成都府西
	local nMapID = GetWorldPos();
	if nMapID == 108 then
		return 1;
	else
		return 0;
	end;
end;

function checkplace_maincity()	--种小树。是否在指定地点：四大主城
	local nMapID = GetWorldPos();
	if nMapID == 100 or nMapID == 200 or nMapID == 300 then
		return 1;
	else
		return 0;
	end;
end;

function Get_Time_String(nSecond)
	local nDay = 0;
	local nHour = 0;
	local nMin = 0;
	local nSec = 0;
	local sTime = "";
	nDay = floor(nSecond/(60*60*24));
	if nDay > 0 then
		sTime = sTime..nDay.."天";
	end;
	nHour = floor(mod(nSecond/(60*60),24));
	if nHour > 0 then
		sTime = sTime..nHour.."时";
	end;
	nMin = floor(mod(nSecond/60,60));
	if nMin > 0 then
		sTime = sTime..nMin.."分";
	end;
	nSec = mod(nSecond,60);
	if nSec >= 0 then
		sTime = sTime..nSec.."秒";
	end;
	return sTime;
end;

--师门秘籍
function gl_aw_addFacBook(nType,nLock)
	nLock = nLock or 1;
	local tFaction45Book = {
		{"金刚伏魔心法", {0, 107, 2}},
		{"潜龙心法", {0, 107, 4}},
		{"无尘心法", {0, 107, 6}},
		{"天罗心法", {0, 107, 8}},
		{"如意心法", {0, 107, 10}},
		{"碧海心法", {0, 107, 12}},
		{"混沌心法", {0, 107, 14}},
		{"揆天心法", {0, 107, 16}},
		{"幻影心法", {0, 107, 18}},
		{"君子心法", {0, 107, 20}},
		{"镇军心法", {0, 107, 22}},
		{"穿云心法", {0, 107, 24}},
		{"幽冥心法", {0, 107, 26}},
		{"惊风心法", {0, 107, 181}},
		{"醉梦心法", {0, 107, 189}},
		{"繁花心法", {0, 107, 191}},
	};
	local tFaction45Xinfa = {
		{"金刚伏魔经", {0, 107, 1}},
		{"潜龙秘籍", {0, 107, 3}},
		{"无尘秘籍", {0, 107, 5}},
		{"天罗秘籍", {0, 107, 7}},
		{"如意秘籍", {0, 107, 9}},
		{"碧海谱", {0, 107, 11}},
		{"混沌秘籍", {0, 107, 13}},
		{"揆天秘籍", {0, 107, 15}},
		{"幻影秘籍", {0, 107, 17}},
		{"君子秘籍", {0, 107, 19}},
		{"镇军秘籍", {0, 107, 21}},
		{"穿云秘籍", {0, 107, 23}},
		{"惊风秘籍", {0, 107, 180}},
		{"醉梦秘籍", {0, 107, 188}},
		{"繁花秘籍", {0, 107, 190}},
	};
	local tFaction70Book = {
		{"金刚般若经", {0, 107, 166, 1}},
		{"潜龙寂灭经", {0, 107, 167, 1}},
		{"无尘菩提经", {0, 107, 168, 1}},
		{"天罗连珠录", {0, 107, 169, 1}},
		{"如意金顶秘籍", {0, 107, 170, 1}},
		{"碧海绝音谱", {0, 107, 171, 1}},
		{"混沌镇岳秘籍", {0, 107, 172, 1}},
		{"揆天游龙秘籍", {0, 107, 173, 1}},
		{"幻影迷踪秘籍", {0, 107, 174, 1}},
		{"君子截风秘籍", {0, 107, 175, 1}},
		{"镇军飞龙枪谱", {0, 107, 176, 1}},
		{"穿云落虹秘籍", {0, 107, 177, 1}},
		{"幽冥封魔录", {0, 107, 178, 1}},
		{"九天风雷诀", {0, 107, 198, 1}},
		{"红尘醉梦谱", {0, 107, 202, 1}},
		{"风花千叶谱", {0, 107, 203, 1}},
		{"回锋斩日秘籍", {0, 107, 199, 1}},
		{"负旗行阵秘籍", {0, 107, 200, 1}},
		{"凝血封魂秘籍", {0, 107, 201, 1}},
	};
	local tBookTemp = {};
	if nType == 1 then
		tBookTemp = tFaction45Book;
	elseif nType == 2 then
		tBookTemp = tFaction45Xinfa;
	elseif nType == 3 then
		tBookTemp = tFaction70Book;
	end
	local nRand = random(1,getn(tBookTemp));
	gf_AddItemEx({tBookTemp[nRand][2][1],tBookTemp[nRand][2][2],tBookTemp[nRand][2][3],1,nLock},tBookTemp[nRand][1]);
end

--世界秘籍
function gl_aw_addBook(nType,nLock)
	nLock = nLock or 1;
	local tWorldBook = {
		{"金蝉谱",{0,107,59,1}},
		{"修罗秘籍",{0,107,60,1}},
		{"天霞秘籍",{0,107,64,1}},
		{"紫霞秘籍",{0,107,65,1}},
		{"沾衣谱",{0,107,66,1}},
	};
	local tWorldBook2 = {
		{"四灵战意谱", {0,107,159,1}},
		{"四灵天衣谱", {0,107,160,1}},
		{"四灵紫衣谱", {0,107,161,1}},
	};
	local tBookTemp = {};
	if nType == 1 then
		tBookTemp = tWorldBook;
	else
		tBookTemp = tWorldBook2;
	end
	local nRand = random(1,getn(tBookTemp));
	gf_AddItemEx({tBookTemp[nRand][2][1],tBookTemp[nRand][2][2],tBookTemp[nRand][2][3],1,nLock},tBookTemp[nRand][1]);
end

--给经验
function gl_aw_addExp(nArg)
	local nLv = GetLevel();
	local nExp = floor(nLv*nLv*nArg);
	gf_Modify("Exp",nExp);
end

--给金钱
function gl_aw_addMoney(nArg)
	local nMoney = floor(nArg*500000);
	gf_Modify("Money",nMoney);
end

tAllAward = {
	[1] = { --小树奖励
		maxRand = 10000,
		subclauses = {
			{{"经验";giveClause =function() gl_aw_addExp(1) end,}, 7000},
			{{"陨铁碎片", {2,2,7,10,1},}, 100},
			{{"陨铁", {2,2,8,10,1},}, 100},
			{{"消劫散", {2,0,141,1,1},}, 100},
		},
		giveClause = ClauseRandom.giveClause,
	},
	[2] = {--大树奖励(ok)
		maxRand = 10000,
		subclauses = {
			{{"藏剑英雄帖", {2,0,31,1,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},200},			
			{{"地玄石碎片", {2,80,30,5,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i" },200},
			{{"洗炼石碎片", {2,80,31,5,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i" },200},
			{{"小定魂陨铁神石", {2,1,1067,1,1},},200},
			{{"迎宾宴", {1,1,32,1,1},},200},
			{{"金猪全宴", {1,1,39,1,1},},200},
			{{"蒙顶石花茶", {1,1,40,1,1},},200},
			{{"师门贡献丹", {2,80,24,1,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i" },200},
			{{"3级蕴灵礼包", {2,80,32,1,1},},200},
			{{"4级蕴灵礼包", {2,80,33,1,1},},200},
			{{"5级蕴灵礼包", {2,80,34,1,1},},200},
			{{"陨铁碎片", {2,2,7,30,1,1},},200},
			{{"陨铁", {2,2,8,30,1,1},},200},
     		{{"陨铁精石", {2,1,1009,30,1},},200},		
			{{"地玄石", {2,80,28,1,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},200},
			{{"千变梵天券", {2,95,247,1,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},200},
            {{"军功章", {2,1,9999,1,1},},200},				
			{{"大军功章", {2,1,9998,1},},200},	
			{{"神器", {2,95,55,10,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},200},
			{{"辉煌军功章", {2,1,9977,1,1}, },200},
			{{"太虚多蜜花果", {2,1,387,1,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},200},
			{{"大人参果", {2,0,553,1,1},},200},
			{{"声望丹", {2,80,22,1,1},},200},
			{{"修真要诀", {2,0,554,1,1},},200},
			{{"师门圣物", {2,95,205,1,1},},200},
			{{"随机发光包裹", {2,80,35,1,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},200},
			{{"地龙皮", {2,80,29,1,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},200},			
			{{"地龙须", {2,80,73,1,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},200},
			{{"极品真卷残卷", {2,80,51,1,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},200},
			{{"五行石", {2,80,37,1,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},200},
			{{"凝气期装备宝箱", {2,80,38,5,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},200},
			{{"凝气期首饰宝箱", {2,80,44,5,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},200},
			{{"凝气期武器宝箱", {2,80,45,5,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},200},			
			{{"珍品粽子", {1,0,287,1,1},},200},	
			{{"消劫散", {2,0,141,1,1},},200},	
			{{"大军功章", {2,1,9998,1}, },200},	
			{{"地龙甲", {2,80,75,1,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},200},
			{{"五行石碎片", {2,80,77,1,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},100},
			{{"凌波微步全本", {0,112,158,1,1},"恭喜[$n]在泉北种植<般若树种>时，意外获得$i"},100},

		},
		giveClause = ClauseRandom.giveClause,
	},
};

--小树奖励(ok)
function gl_aw_giveAward_1()
	if gf_Judge_Room_Weight(1,30,"") ~= 1 then
		return 0;
	end
	gf_Modify("Exp",100000);
	gf_Modify("Money",100000);
--	EventAddMaterial(1); -- Event
	tAllAward[1]:giveClause();
	return 1
end

--大树奖励
function gl_aw_giveAward_2()
	if gf_Judge_Room_Weight(2,10,"") ~= 1 then
		return 0;
	end
	gf_Modify("Exp",1000000);
	gf_Modify("Money",200000);
--  ModifyReputation(30,0)--增加声望
--  SetTask(336, 10);				--设置师门贡献度
--	AddItem(2,5,7,10,4)--必给7级鉴定符5个
--	EventAddMaterial(2); -- Event
	tAllAward[2]:giveClause();
	return 1
end

function nothing()

end;
