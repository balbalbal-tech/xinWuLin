Import("\\script\\lib\\globalfunctions.lua")
Include("\\settings\\static_script\\exchg_server\\exchange_server_func.lua")
Import("\\script\\task_access_code_def.lua")
Import("\\script\\lib\\define.lua")

_,AT_GGS = GetRealmType();
if 1==AT_GGS then
	Include("\\script\\paycoin_head.lua")
end	

--==========================================================================================
tAllowItemList = {
	{0,103,-1, "头部装备"},  --头部装备
	{0,108,-1, "头部外装"},	 --头部装备
	{0,100,-1, "衣服装备"},
	{0,109,-1, "衣服外装"},
	{0,101,-1, "裤子装备"},
	{0,110,-1, "裤子外装"},
	{0,102,-1, "首饰装备"},
	{0,{0,14},-1, "武器装备"}, --武器????
	{0,105,-1, "坐骑装备"},
	{0,107,-1, "主秘籍"},
	{0,112,-1, "副秘籍"},
	{2,15,10, "箭簇"},
	{2,3,7, "舍利金丹"}, --舍利金丹
	{2,3,6}, --机关
	{2,3,222, "精炼玄铁"},
	{2,97,6, "天香花"},
	{2,97,7, "清凉草"},
	{2,97,8, "朝天椒"},
	{2,97,9, "桂花鱼"},
	{2,97,10, "红山果"},
	{2,20,-1, "貂装备"},
	{2,0,1063, "神木山"},
	{2,3,4, "天佛珠"},
	{2,3,12, "破魔咒"},
--	{0,113,-1, "纹饰"},
--	{0,114,-1, "纹饰"},
--	{0,115,-1, "纹饰"},
--	{0,116,-1, "纹饰"},
	{2,11,-1, "竚 kh?"},
	{0,118,1},
	{0,118,2},
	{0,118,3},
	{0,117,1},
	{0,117,2},
	{0,117,3},
	{0,119,-1},
	{0,120,-1},
	{0,121,-1},
	{0,122,-1},
	
	{0,152,-1, "披风装备"},
	{0,153,-1, "令牌装备"},
	{0,154,-1, "五行天仪"},
	{2,97,236, "天骄令"},
	{0,155,-1, "侠义令"},
	{0,113,-1, "纹饰"},
	{0,114,-1, "纹饰"},
	{0,115,-1, "纹饰"},
	{0,116,-1, "纹饰"},
	{0,117,-1, "纹饰"},
	{2,1,50001, "Th? Tr秈 Nghi謒"},
	{2,1,50003, "Th? Admin"},
	{2,1,50004, "Th? GM"},
};

--给予物品清单
--根据流派给予，第3列为流派，0为所有流派
tGiveItemList = {
	{{1,0,125,999},"Ti猽 Dao B筩h V﹏ T竛",0},
	{{1,0,126,999},"Ti猽 Dao V﹏ C萴 T鬰",0},
	{{1,0,127,999},"Ti猽 Dao 筺 T鬰 Cao",0},
	{{1,0,128,999},"Ti猽 Dao Чi Ho祅 Кn",0},
	{{1,0,129,999},"Ti猽 Dao Ph鬰 Th駓 Кn",0},
	{{1,0,130,999},"Ti猽 Dao Quy Nguy猲 Кn",0},
	{{1,0,131,999},"Ti猽 Dao Ng鋍 Linh T竛",0},
	{{1,0,132,999},"Ti猽 Dao Ng鋍 L? Ho祅",0},
	{{1,0,133,999},"Ti猽 Dao T筼 H鉧 T竛",0},
	{{1,0,134,999},"Ti猽 Dao C鰑 Chuy觧 Кn",0},
	{{1,7,46,999},"Ti猽 Dao Ph? (H醓 K? L﹏)",20},
	{{1,7,154,999},"Ti猽 Dao Ph? (Li謙 Nham Li Long)",20},
	{{1,7,148,999},"Ti猽 Dao Ph? (Thng Th莕 Doanh Thi猲)",20},
	{{1,7,147,999},"Ti猽 Dao Ph? (B綾 L鬰 L﹎ Minh Ch?)",20},
	{{1,7,10000,999},"Ti猽 Dao Ph? (Ng蓇 nhi猲)",20},
	{{2,0,1063,1}, "Th莕 M閏 Vng жnh",21},
};

function exchgsvr_on_player_login()
	local nVersion,nCurGs = GetRealmType();
	--print("exchgsvr_on_player_login:",nVersion,nCurGs)
--	_exchgsvr_reset_player_state(nCurGs)
--	_exchgsvr_item_filter(nCurGs)
--	exgsvr_func_on_player_login()--同步跨服数据
--	_exchgsvr_do_things()  --在同时数据完成之后做一些其他的事
end

function Del_Item_By_List()
	local tAllItem = GetAllItem(); --玩家身上所有物品（包括仓库）索引
	local nID1,nID2,nID3 = 0,0,0;
	local nCount = 0;
	for i,v in tAllItem do
		nID1,nID2,nID3 = GetItemInfoByIndex(v);
		nCount = BigGetItemCount(nID1,nID2,nID3);
		if nCount ~= 0 then
			local nCheckItem = Check_Item_By_List(nID1,nID2,nID3);
			if nCheckItem == 0 then
				BigDelItem(nID1,nID2,nID3,nCount);
			end
		end
		Check_SuohunEquip(v); --检查锁魂纹饰
	end
	for i = 0,16 do --穿着的锁魂
		local nEquipIdx = GetPlayerEquipIndex(i);
		Check_SuohunEquip(nEquipIdx);
	end
end

function Check_Item_By_List(nID1,nID2,nID3)
	local tID = {nID1,nID2,nID3};
	for i = 1,getn(tAllowItemList) do
		local nCheck = 0;
		for j = 1,3 do
			if tAllowItemList[i][j] ~= -1 then
				if type(tAllowItemList[i][j]) == "table" then
					if tAllowItemList[i][j][1] > tID[j] or tAllowItemList[i][j][2] < tID[j] then
						nCheck = 1;
						break;
					end
				elseif tAllowItemList[i][j] ~= tID[j] then
					nCheck = 1;
					break;
				end
			end
		end
		if nCheck == 0 then --匹配
			return 1;
		end
	end
	return 0;
end

function Add_Item_By_List()
	local nRoute = GetPlayerRoute();
	for i = 1,getn(tGiveItemList) do
		if gf_Judge_Room_Weight(1,100) == 1 and GetItemCount(tGiveItemList[i][1][1], tGiveItemList[i][1][2], tGiveItemList[i][1][3]) == 0 then
			if tGiveItemList[i][3] == 0 then
				gf_AddItemEx(tGiveItemList[i][1],tGiveItemList[i][2]);
			elseif nRoute == tGiveItemList[i][3] then
				gf_AddItemEx(tGiveItemList[i][1],tGiveItemList[i][2]);
			end
		end
	end
end

function _exchgsvr_reset_player_state(bAtExchgServer)
	if 1 == bAtExchgServer then
		SetFightState(0);
		--ForbidChangePK(1);
		ForbitTrade(1);	--禁止交易
		StallEnable(0);	--禁止摆摊
	else
		
	end
end

function _exchgsvr_item_filter(bAtExchgServer)
	if 1 == bAtExchgServer then
		Del_Item_By_List()
		Add_Item_By_List()
	else
		
	end
end

function Check_SuohunEquip(nEquipIdx)
	local nCheck = 0;
	local nOwnName = GetItemOwner(nEquipIdx);
	local nPlayerName = GetName();
	local nVersion,nCurGs = GetRealmType();
	if nCurGs == 1 then
		local strGbGroup,strName = _kf_GetRealmName(GetName());
		nPlayerName = strName;
	end
	if nOwnName ~= "" and nOwnName ~= nPlayerName then
		DelItemByIndex(nEquipIdx,-1);
		nCheck = nCheck+1;
	end
	if nCheck ~= 0 then
		Talk(1,"","不是精神装备不能带进竞技场!你的幽灵设备被取消了(回到以前的服务器将自行恢复).");
	end
end

function _exchgsvr_do_things()
	local nVersion,nCurGs = GetRealmType();
	--print("exchgsvr_on_player_login:",nVersion,nCurGs)
	if nCurGs == 0 and GetTask(TASKID_EXCHG_SVR_TAG) ~= 0 then
		SetTask(TASKID_EXCHG_SVR_TAG, 0, TASK_ACCESS_CODE_EXGSVR);
		SetTask(TASKID_EXCHG_SVR_TIME, GetTime(), TASK_ACCESS_CODE_EXGSVR);
	end
	if nCurGs == 1 and GetTask(TASKID_EXCHG_SVR_TAG) ~= 0 then
		pc_pay_addtask(1000, 1);
	end
end



