--脚本名称：
--脚本功能：
--功能策划：盾盾
--功能开发：朱力
--开发时间：2011-05-27
--代码修改记录

Import("\\script\\lib\\define.lua")
Import("\\script\\lib\\globalfunctions.lua")
Include("\\script\\task\\huofengtask\\equip_shop_call_back.lua")
--  local nEquipPos = 10; --获取装备索引
-- local nId1,nId2,nId3 = GetPlayerEquipInfo(nEquipPos); --获取外装衣服id
--  local sItemName = GetItemName(nId1,nId2,nId3)
--  Msg2Player(""..nId2..""..sItemName.."");
-- 0  头部
-- 1  衣服
-- 2  武器
-- 3  裤子
-- 4  首饰1
-- 5  首饰2
-- 6  外装头部
-- 7  外装衣服
-- 8  外装下装
-- 9  副秘籍
-- 10  坐骑
-- 11  主秘籍
-- 12  暗器宠物
-- 17  披风
-- 18  令牌徽章
-- 19  五行天仪
-- 20  侠义令
-- 21  挂件头部
-- 22  挂件肩部
-- 23  挂件足部
-- 24  纹饰头部
-- 25  纹饰衣服
-- 26  纹饰裤子
-- 27  纹饰首饰1
-- 28  纹饰首饰2
g_tItemDetail2EquipPos = {
	[100]	= 1,
	[101]	= 3,
	[102]	= 4,
	[103]	= 0,
	[105]	= 10,
	[107]	= 11,
	[108]	= 6,
	[109]	= 7,
	[110]	= 8,
	[112]	= 9,
--	[113]	= 18,
--	[114]	= 19,
--	[115]	= 20,
--	[116]	= 17,
--	[117]	= 22,
--	[118]	= 23,
--	[119]	= 24,
--	[120]	= 25,
--	[121]	= 26,
	--三件套
	[152]	= 17,--披风
	[153]	= 18,--徽章
	[154]	= 19,--鞋
	[155]	= 20,--令牌
};

function get_gdp_id(nG, nD, nP)
	if not nG or 0 > nG or nG > 255		then return	0;	end
	if not nD or 0 > nD or nD > 255		then return	0;	end
	if not nP or 0 > nP or nP > 65535	then return	0;	end

	-- 65536	2^16
	-- 16777216	2^24
	return nG * 16777216 + nD * 65536 + nP;
end

g_tBaguaItem = {
	get_gdp_id(0, 103, 85),
	get_gdp_id(0, 0, 15),
	get_gdp_id(0, 2, 37),
	get_gdp_id(0, 5, 41),
	get_gdp_id(0, 1, 54),
	get_gdp_id(0, 3, 65),
	get_gdp_id(0, 10, 76),
	get_gdp_id(0, 9, 87),
	get_gdp_id(0, 8, 98),
	get_gdp_id(0, 6, 109),
	get_gdp_id(0, 4, 120),
	get_gdp_id(0, 11, 13),
	get_gdp_id(0, 7, 13),
	get_gdp_id(0, 12, 13),
	get_gdp_id(0, 13, 13),
	get_gdp_id(0, 103, 73),
	get_gdp_id(0, 103, 74),
	get_gdp_id(0, 103, 75),
	get_gdp_id(0, 103, 76),
	get_gdp_id(0, 103, 77),
	get_gdp_id(0, 103, 78),
	get_gdp_id(0, 103, 79),
	get_gdp_id(0, 103, 80),
	get_gdp_id(0, 100, 73),
	get_gdp_id(0, 100, 74),
	get_gdp_id(0, 100, 75),
	get_gdp_id(0, 100, 76),
	get_gdp_id(0, 100, 77),
	get_gdp_id(0, 100, 78),
	get_gdp_id(0, 100, 79),
	get_gdp_id(0, 100, 80),
	get_gdp_id(0, 101, 73),
	get_gdp_id(0, 101, 74),
	get_gdp_id(0, 101, 75),
	get_gdp_id(0, 101, 76),
	get_gdp_id(0, 101, 77),
	get_gdp_id(0, 101, 78),
	get_gdp_id(0, 101, 79),
	get_gdp_id(0, 101, 80),
	get_gdp_id(0, 103, 85),
	get_gdp_id(0, 103, 86),
	get_gdp_id(0, 103, 87),
	get_gdp_id(0, 103, 88),
	get_gdp_id(0, 100, 85),
	get_gdp_id(0, 100, 86),
	get_gdp_id(0, 100, 87),
	get_gdp_id(0, 100, 88),
	get_gdp_id(0, 101, 85),
	get_gdp_id(0, 101, 86),
	get_gdp_id(0, 101, 87),
	get_gdp_id(0, 101, 88),
	get_gdp_id(0, 0,   17),
	get_gdp_id(0, 2,   39),
	get_gdp_id(0, 5,   43),
	get_gdp_id(0, 1,   56),
	get_gdp_id(0, 3,   67),
	get_gdp_id(0, 10,  78),
	get_gdp_id(0, 9,   89),
	get_gdp_id(0, 8,   100),
	get_gdp_id(0, 6,   111),
	get_gdp_id(0, 4,   122),
	get_gdp_id(0, 11,  15),
	get_gdp_id(0, 7,   15),
	get_gdp_id(0, 12,  15),
	get_gdp_id(0, 13,  15),
}
g_tBagua100 = {
	get_gdp_id(0,103,18),
	get_gdp_id(0,103,17),
	get_gdp_id(0,103,36),
	get_gdp_id(0,103,35),
	get_gdp_id(0,103,54),
	get_gdp_id(0,103,53),
	get_gdp_id(0,103,72),
	get_gdp_id(0,103,71),
	get_gdp_id(0,100,17),
	get_gdp_id(0,100,18),
	get_gdp_id(0,100,35),
	get_gdp_id(0,100,36),
	get_gdp_id(0,100,53),
	get_gdp_id(0,100,54),
	get_gdp_id(0,100,71),
	get_gdp_id(0,100,72),
	get_gdp_id(0,101,17),
	get_gdp_id(0,101,18),
	get_gdp_id(0,101,35),
	get_gdp_id(0,101,36),
	get_gdp_id(0,101,53),
	get_gdp_id(0,101,54),
	get_gdp_id(0,101,71),
	get_gdp_id(0,101,72),
	get_gdp_id(0,3,64),
	get_gdp_id(0,8,97),
	get_gdp_id(0,0,14),
	get_gdp_id(0,1,53),
	get_gdp_id(0,2,36),
	get_gdp_id(0,0,14),
	get_gdp_id(0,5,40),
	get_gdp_id(0,2,36),
	get_gdp_id(0,9,86),
	get_gdp_id(0,6,108),
	get_gdp_id(0,4,119),
	get_gdp_id(0,7,12),
	get_gdp_id(0,2,36),
	get_gdp_id(0,13,12),
	get_gdp_id(0,12,12),
	get_gdp_id(0,3,63),
	get_gdp_id(0,8,96),
	get_gdp_id(0,0,13),
	get_gdp_id(0,1,52),
	get_gdp_id(0,2,26),
	get_gdp_id(0,0,13),
	get_gdp_id(0,5,39),
	get_gdp_id(0,2,26),
	get_gdp_id(0,9,85),
	get_gdp_id(0,6,107),
	get_gdp_id(0,4,118),
	get_gdp_id(0,7,11),
	get_gdp_id(0,2,26),
	get_gdp_id(0,13,11),
	get_gdp_id(0,12,11),
}

function get_equip_pos(nD)
	if not nD				then return		end
	if 0 <= nD and 15 >= nD	then return 2;	end
	return g_tItemDetail2EquipPos[nD];
end

--配置的时间单位转换为秒
function config_time_to_sec(nTime)
	local nRet = nTime or 0;
	nRet = nRet * 60 * 60;--配置的时间以小时为单位，转换成秒
	return nRet;
end
Pre_Click_Time1 = 3089; --宝箱A点击时间
Click_Space_time = 1; --2s--箱子点击间隔
function _DoOneExchange(tGoodInfo, tExchangeInfo, uShopId, uGoodID, uExchangeID)
	-- 检查兑换次数
	if GetTime() - GetTask(Pre_Click_Time1) < Click_Space_time then
		Msg2Player(format("服务器繁忙稍等%d秒",Click_Space_time));
		return 
	end
	if 0 < tGoodInfo.AwardTimes[1] then
		local nTaskValue	= GetTask(tGoodInfo.AwardTimes[1]);
		if nTaskValue >= tGoodInfo.AwardTimes[2] then
			Talk(1, "", format("你的兑换次数已满%d次，不能兑换[%s]。", tGoodInfo.AwardTimes[2], tGoodInfo.Name));
			return 0
		end
	end

	-- 检查变量限制
	local bCheckLimitVaild	= 1;
	for _, tLimitTask in tExchangeInfo.LimitTask do
		if 1 ~= bCheckLimitVaild then
			break;
		end

		if 0 < tLimitTask[1] then
			local nTaskValue	= GetTask(tLimitTask[1]);
			local bNeedProcess	= 1;

			------------------
			-- 特殊处理
			if 704 == tLimitTask[1] then
				if 0 < tLimitTask[2] and tLimitTask[2] > nTaskValue then
					bCheckLimitVaild = 0;
					break;
				end
				if 0 > tLimitTask[2] and tLimitTask[2] < nTaskValue then
					bCheckLimitVaild = 0;
					break;
				end
				bNeedProcess	= 0;
			end
			-- 特殊处理
			------------------

			if 1 == bNeedProcess then
				if 0 < tLimitTask[2] and tLimitTask[2] > nTaskValue then -- 最小值
					bCheckLimitVaild = 0;
					break;
				end
				if 0 < tLimitTask[3] and tLimitTask[3] < nTaskValue then -- 最大值
					bCheckLimitVaild = 0;
					break;
				end
			end
		end
	end

	for _, tCostTask in tExchangeInfo.CostTask do
		if 1 ~= bCheckLimitVaild then
			break;
		end
		if 0 < tCostTask[1] then
			local nTaskValue	= GetTask(tCostTask[1]);
			if tCostTask[2] > nTaskValue then
				bCheckLimitVaild = 0;
				break;
			end
		end
	end

	if 1 ~= bCheckLimitVaild then
		Talk(1, "", format("你不满足“%s”，不能兑换[%s]。", tExchangeInfo.LimitDesc, tGoodInfo.Name));
		return 0
	end

	-- 检查钱
	for _, tCostMoney in tExchangeInfo.CostMoney do
    	if tCostMoney[1] ~= 0 then
    		local nCoin = GetVMoney(tCostMoney[1]);
    		if tCostMoney[2] > nCoin then
    			Talk(1, "", format("你没有足够的银两，不能兑换[%s)]。", tGoodInfo.Name));
				return 0
    		end
    	end
    end

	-- 检查物品限制
	local tEquipInfo		= {};
	local nEquipPos			= 0;
	local nEquipIDX			= 0;
	local nEquipEnhance		= 0;
	local nEquipEnhanceFail = 0;
	local nEquipLingqi		= 0;
	local nEquipDing5		= 0;
	local nEquipDing7		= 0;
	local nEquipDing10		= 0;
	local tItemTemplate		= GetItemTemplateInfo(tGoodInfo.AwardItem[1], tGoodInfo.AwardItem[2], tGoodInfo.AwardItem[3]);
	local nFreeRoom			= GetFreeItemRoom();
	local nFreeWeight		= GetMaxItemWeight() - GetCurItemWeight();
	local nNeedRoom			= ((0 == tGoodInfo.AwardItem[1] or 0 >= tItemTemplate.StackCount) and tGoodInfo.AwardItem[4]) or ceil(tGoodInfo.AwardItem[4] / tItemTemplate.StackCount);
	local nNeedWeight		= ((nil and (1 == _JX2WZ)) and 0) or (((0 == tGoodInfo.AwardItem[1]) and tItemTemplate.Weight) or tItemTemplate.Weight * tGoodInfo.AwardItem[4]);
	nNeedWeight = nNeedWeight + tItemTemplate.Weight --多加一个道具的负重，不然additem可能失败
	-- 负重
	if nFreeWeight < nNeedWeight then
		Talk(1, "", format("你的背包没有足够的负重，不能兑换 [%s]，你需要预留%d负重", tGoodInfo.Name, nNeedWeight));
		return 0
	end

	-- 空间
	if nFreeRoom < nNeedRoom then -- 装备
		Talk(1, "", format("你的背包没有足够的空间，不能兑换[%s]，你需要预留%d空间", tGoodInfo.Name, nNeedRoom));
		return 0
	end

	local tAttrSave = nil
	local szSpecialOpStr =  tExchangeInfo.ExchangeFlag.SpecialOpStr or ""
	if 1 == tExchangeInfo.Type then -- 升级
		tEquipInfo						= tExchangeInfo.CostItem[1];
		nEquipPos						= get_equip_pos(tEquipInfo[2]);
		nEquipIDX						= GetPlayerEquipIndex(nEquipPos);
		local szItemName				= GetItemName(tEquipInfo[1], tEquipInfo[2], tEquipInfo[3]);
		local nEquipG, nEquipD, nEquipP	= GetPlayerEquipInfo(nEquipPos);
		if nEquipG ~= tEquipInfo[1] or nEquipD ~= tEquipInfo[2] or nEquipP ~= tEquipInfo[3] then
			Talk(1, "", format("你需要佩戴 [%s] 才能进行升级。", szItemName));
			return 0
		end
		if tEquipInfo[5] and tEquipInfo[5] > 0 and  GetItemLevel(nEquipIDX) < tEquipInfo[5] then
			Talk(1, "", format("需要有%d级[%s]", tEquipInfo[5], szItemName));
			return 0
		end
		
		
		if szSpecialOpStr ~= "" then
			if SpecialOp_AttrCheck(szSpecialOpStr, nEquipIDX) ~= 1 then
				return 0
			end
		end
		
		if szSpecialOpStr ~= "" then
			tAttrSave = SpecialOp_AttrSave(szSpecialOpStr, nEquipIDX)
			if not tAttrSave then
--				VET_WriteEquipShopLog("[EquipShop:%d,%d,%d][Account:%s RoleName:%s SpecialOpStr:%s] attrsave fail",
--					uShopId, uGoodID, uExchangeID,GetAccount(), GetName(), szSpecialOpStr);
				return 0
			end
		end

--		if 1 == tExchangeInfo.ExchangeFlag.Baoliu then
--			nEquipEnhance				= GetEquipAttr(nEquipIDX, 2);
--			nEquipEnhanceFail			= GetEquipAttr(nEquipIDX, 3);
--
----			if 1 == _JX2WZ then
----				nEquipDing5				= GetItemSpecialAttr(nEquipIDX, "DING5");
--				nEquipDing10			= GetItemSpecialAttr(nEquipIDX, "DING10");
----			end
--
--			--if 1 == _JX2IB then
--				nEquipDing7				= GetItemSpecialAttr(nEquipIDX, "DING7");
--			--end
--		end

		if 1 == tExchangeInfo.ExchangeFlag.Bagua then
			nEquipLingqi				= GetItemMaxLingQi(nEquipIDX);
			if 0 >= nEquipLingqi then
				Talk(1, "", format("[%s] 没有灵气值。", szItemName));
				return 0
			end
			local nAttribute, _			= GetItemAttr(nEquipIDX, 1);
			if 0 ~= nAttribute then
				Talk(1, "", format("你的[%s]没有耐久了。", szItemName));
				return
			end
		end

		if 1 == GetItemSpecialAttr(nIndex, "LOCK") then
			Talk(1, "", format("为了您的财产安全，请先解锁您的 [%s]。", szItemName));
			return 0
		end

		tremove(tExchangeInfo.CostItem, 1);
		tExchangeInfo.CostItem.n = nil;
	end

	

	for _, tCostItem in tExchangeInfo.CostItem do
		if 0 < tCostItem[4] then
			local nCount	= GetItemCount(tCostItem[1], tCostItem[2], tCostItem[3], tCostItem[5] or 0);
			if tCostItem[4] > nCount then
				local szItemName = GetItemName(tCostItem[1], tCostItem[2], tCostItem[3]);
				Talk(1, "", format("你身上的[%s]不足%u个，不能兑换[%s]。", szItemName, tCostItem[4], tGoodInfo.Name));
				return 0
			end
		end
	end

	-- 扣除数据 -----------------------------------------------
	-- 扣除物品
	if 0 ~= nEquipIDX then
		local nRet 				= DelItemByIndex(nEquipIDX, -1);
		local tExchangeInfo2	= GetEquipShopExchangeData(uExchangeID);
		local tEquipInfo2						= tExchangeInfo2.CostItem[1];
		local szItemName2				= GetItemName(tEquipInfo2[1], tEquipInfo2[2], tEquipInfo2[3]);
--		VET_WriteEquipShopLog(format("[EquipShop:%d,%d,%d][CostEquip:%d %s(%d,%d,%d,%d)][Ret:%d][Enhance:%d][Ding7:%d]",uShopId , uGoodID, uExchangeID
--			, nEquipPos, szItemName2, tEquipInfo2[1], tEquipInfo2[2], tEquipInfo2[3], tEquipInfo2[4]
--			, nRet, nEquipEnhance, nEquipDing7));
		if 1 ~= nRet then return 0 end
	end

	for _, tCostItem in tExchangeInfo.CostItem do
		if 0 < tCostItem[4] then
			local nRet = DelItem(tCostItem[1], tCostItem[2], tCostItem[3], tCostItem[4], tCostItem[5] or 0);
			local szItemName = GetItemName(tCostItem[1], tCostItem[2], tCostItem[3]);
--			VET_WriteEquipShopLog(format("[EquipShop:%d,%d,%d][CostItem:%s(%d,%d,%d,%d,%d)][Ret:%d]", uShopId, uGoodID, uExchangeID, szItemName, tCostItem[1], tCostItem[2], tCostItem[3], tCostItem[4], tCostItem[5] or 0, nRet));
			if 1 ~= nRet then return 0 end
			
--			local szCode = format("runtime_stat_equip_shop_consumme_item(%d, %d, %d, %d, %d)", PackItemId(tCostItem[1], tCostItem[2], tCostItem[3]), tCostItem[4], uShopId, uGoodID, uExchangeID)
--			SendScript2VM("\\settings\\static_script\\runtime_data_stat\\runtime_game_data_stat.lua", szCode)
			
		end
	end

	-- 扣除金钱
	for _, tCostMoney in tExchangeInfo.CostMoney do
    	if tCostMoney[1] ~= 0 then
    		local nRet = PayVMoney(tCostMoney[1], tCostMoney[2])
    		--local nRet = Pay(tExchangeInfo.CostCoin);
  --  		VET_WriteEquipShopLog(format("[EquipShop:%d,%d,%d][CostMoney:%d %d][Ret:%d]", uShopId, uGoodID, uExchangeID, tCostMoney[1], tCostMoney[2], nRet));
    		if 1 ~= nRet then return 0 end
    	end
	end

	-- 扣除变量
	for _, tCostTask in tExchangeInfo.CostTask do
		if 0 < tCostTask[1] then
			local nTaskValue	= GetTask(tCostTask[1]);
			if tCostTask[1] == TASKID_CHARM_CAN_USED_POINT then  --魅力值
				AddCharmUsedPoint(tCostTask[2]);
			else
				SetTask(tCostTask[1], nTaskValue - tCostTask[2]);
			end
			local nNewTaskValue	= GetTask(tCostTask[1]);
--			VET_WriteEquipShopLog(format("[EquipShop:%d,%d,%d][CostTask:%d,%d,%d][Ret:%d]", uShopId, uGoodID, uExchangeID, tCostTask[1], nTaskValue, nNewTaskValue, 1));
		end
	end

	--------------------------------
	-- 八卦装备处理
	local nEquipG	= 0;
	if nEquipG == tGoodInfo.AwardItem[1] and 0 >= nEquipLingqi then
		local nID	= get_gdp_id(tGoodInfo.AwardItem[1], tGoodInfo.AwardItem[2], tGoodInfo.AwardItem[3]);
		local nKeyLingqi = tGoodInfo.StatKey or "";
		for _, id in g_tBaguaItem do
			if id == nID then
				nEquipLingqi						= 120;
				tExchangeInfo.ExchangeFlag.Bagua	= 1;
				break;
			end
		end
		for _, iid in g_tBagua100 do
			if iid == nID then
				if nKeyLingqi == "_100" then
					nEquipLingqi						= 100;
				elseif nKeyLingqi == "_110" then
					nEquipLingqi						= 110;
				end
				tExchangeInfo.ExchangeFlag.Bagua	= 1;
				break;
			end
		end
	end
	-- 八卦装备处理
	--------------------------------

	-- 给东西 -----------------------------------------------
	local nParam		= ((1 == tExchangeInfo.ExchangeFlag.Bangding)	and 4) or 1;
	local nAttribute	= ((1 == tExchangeInfo.ExchangeFlag.Bagua)		and 0) or -1;
	local nItemIDX		= 0;
	local bIBFlag		= 0;

	--------------------------------
	-- 外装处理 及 有耐久度的挫比道具【200】
	local nCoatG		= 0;
	local tCoatD		= {
		[108] = 1,
		[109] = 1,
		[110] = 1,
		[111] = 1,
		[200] = 1,
		[119] = 1,--外装挂件
		[120] = 1,
		[121] = 1,
	};
	if nCoatG == tGoodInfo.AwardItem[1] then
		if tCoatD[tGoodInfo.AwardItem[2]] then
			bIBFlag		= 1;	-- IB标识
			nAttribute	= 0;	-- 无属性
		end
	end
	-- 外装处理 及 有耐久度的挫比道具【200】
	--------------------------------
	for i = 1, tGoodInfo.AwardItem[4] do
    	if 0 == tGoodInfo.AwardItem[1] then
    		_, nItemIDX = AddItem(tGoodInfo.AwardItem[1], tGoodInfo.AwardItem[2], tGoodInfo.AwardItem[3], 1, nParam, nAttribute, nAttribute, nAttribute, nAttribute, nAttribute, nAttribute);
    	else
    		_, nItemIDX = AddItem(tGoodInfo.AwardItem[1], tGoodInfo.AwardItem[2], tGoodInfo.AwardItem[3], 1, nParam);
    	end
    --	WriteLog(format("[EquipShop:%d,%d][AwardItem:%d,%d,%d,%d,%d][ItemIDX:%d][Enhance:%d][EnhanceFail:%d][Ding5:%d][Ding7:%d][Ding10:%d][Lingqi:%d]",
    --	uGoodID, uExchangeID,
    --	tGoodInfo.AwardItem[1], tGoodInfo.AwardItem[2], tGoodInfo.AwardItem[3], tGoodInfo.AwardItem[4], nParam,
    --	nItemIDX, nEquipEnhance, nEquipEnhanceFail, nEquipDing5, nEquipDing7, nEquipDing10, nEquipLingqi));
    
    	if 0 >= nItemIDX then return 0 end
    	
    	--设置物品的过期时间
    	local nExpireTime = tGoodInfo.TimeLimitSec or 0;
    	if nExpireTime > 0 then
    		SetItemExpireTime(nItemIDX, nExpireTime);
    	end
    	
    	local szItemName = GetItemName(nItemIDX);
--    	VET_WriteEquipShopLog(format("[EquipShop:%d,%d,%d][AwardItem:%s(%d,%d,%d,%d/%d,%d)][ItemIDX:%d][Enhance:%d][Ding7:%d][Lingqi:%d][ItemExpireTimeSecond:%d]",
--    	uShopId, uGoodID, uExchangeID,
 --   	szItemName,tGoodInfo.AwardItem[1], tGoodInfo.AwardItem[2], tGoodInfo.AwardItem[3], i, tGoodInfo.AwardItem[4], nParam,
--    	nItemIDX, nEquipEnhance, nEquipDing7, nEquipLingqi, nExpireTime));

		if szSpecialOpStr ~= "" then
			local nR = SpecialOp_AttrRestore(szSpecialOpStr, nItemIDX, tAttrSave)
			if nR ~= 1 then
--				VET_WriteEquipShopLog("[EquipShop:%d,%d,%d][Account:%s RoleName:%s SpecialOpStr:%s] attrrestore fail",
--					uShopId, uGoodID, uExchangeID,GetAccount(), GetName(), szSpecialOpStr);
				return 0
			end
		end
--    	if 1 == tExchangeInfo.ExchangeFlag.Baoliu then
--    		if 0 < nEquipEnhance		then
--    			SetItemEnhance(nItemIDX, nEquipEnhance);
--    		end
--    
--    --		if 0 < nEquipEnhanceFail	then
--    --			SetItemEnhanceFailedNum(nItemIDX, nEquipEnhanceFail);
--    --		end
--    
--    --		if 1 == _JX2WZ then
--    --			if 0 < nEquipDing5			then
--    --				SetItemSpecialAttr(nItemIDX, "DING5", 1);
--    --			end
--    --
--   				if 0 < nEquipDing10			then
--    				SetItemSpecialAttr(nItemIDX, "DING10", 1);
--    			end
--    --		end
--    
--    		--if 1 == _JX2IB then
--    			if 0 < nEquipDing7			then
--    				SetItemSpecialAttr(nItemIDX, "DING7", 1);
--    			end
--    		--end
--    	end
    
    	if 1 == tExchangeInfo.ExchangeFlag.Bagua then
    		if 0 < nEquipLingqi			then
    			SetItemMaxLingQi(nItemIDX, nEquipLingqi);
    		end
    	end
    
    	if 1 == bIBFlag then
    		SetItemStatus(nItemIDX, 2, 1);
    	end
    
    	SyncItem2Client(nItemIDX);
  
	end
	
    if 0 < tGoodInfo.AwardTimes[1] then
		local nTaskValue	= GetTask(tGoodInfo.AwardTimes[1]);
		SetTask(tGoodInfo.AwardTimes[1], nTaskValue + 1);
		local nNewTaskValue	= GetTask(tGoodInfo.AwardTimes[1]);
--		VET_WriteEquipShopLog(format("[EquipShop:%d,%d][AwardTimes:%d,%d,%d][Ret:%d]", uGoodID, uExchangeID, tGoodInfo.AwardTimes[1], nTaskValue, nNewTaskValue, 1));
	end
	
	return 1
end

function OnExchange(uShopId, uGoodID, uExchangeID, uBatchNum)
	-- 获取数据 -----------------------------------------------
	if not uGoodID			or 0 >= uGoodID		then return end
	if not uExchangeID		or 0 >= uExchangeID	then return end

	local tGoodInfo		= GetEquipShopGoodData(uGoodID);
	local tExchangeInfo	= GetEquipShopExchangeData(uExchangeID);
	if not tGoodInfo		or 'table' ~= type(tGoodInfo)		or uGoodID		~= tGoodInfo.ID		then return end
	if not tExchangeInfo	or 'table' ~= type(tExchangeInfo)	or uExchangeID	~= tExchangeInfo.ID	then return end

	local bCheckExchangeIDVaild		= 0;
	for _, uID in tGoodInfo.ExchangeData do
		if uID == uExchangeID then
			bCheckExchangeIDVaild	= 1;
			break;
		end
	end
	if 1 ~= bCheckExchangeIDVaild then return end

	-- 检查数据 -----------------------------------------------

	-- 检查箱子
	if 1 == IsBoxLocking() then
		Talk(1, "", format("为了您的财产安全，请先解锁储物箱。"));
		return
	end
	
	local nRealExchgCnt = 0;
	local bBreak = 0
	
--	VET_WriteEquipShopLog("[EquipShop:%d,%d,%d][Account:%s RoleName:%s] log begin",
--		uShopId, uGoodID, uExchangeID,GetAccount(), GetName());
	for i = 1, uBatchNum do
		local suc = _DoOneExchange(tGoodInfo, tExchangeInfo, uShopId, uGoodID, uExchangeID)
		if suc and 1 == suc  then
			nRealExchgCnt = nRealExchgCnt + 1
			
			--统计
			VET_EquipShopStatic(uShopId, uGoodID, uExchangeID);
		--	tGoodInfo.StatKey		= tGoodInfo.StatKey 	or "";
		--	tExchangeInfo.StatKey	= tExchangeInfo.StatKey	or "";
		--	if "" ~= tGoodInfo.StatKey or "" ~= tExchangeInfo.StatKey then
		--		--AddStatValue(format("%s%s", tGoodInfo.StatKey, tExchangeInfo.StatKey), 1);
		--	end
		else
			break
		end
	end --for nRealExchgCnt=0,uBatchNum
	
	if nRealExchgCnt >= 1 then
		if uBatchNum > 1 then
			Msg2Player(format("你使用 [%d/%d]成功兑换了 [%s]×%d", nRealExchgCnt, uBatchNum, tGoodInfo.Name, nRealExchgCnt*tGoodInfo.AwardItem[4]));
		else
			Msg2Player(format("你获得了[%s]×%d", tGoodInfo.Name, tGoodInfo.AwardItem[4]));
		end
		
		local szCode = format("runtime_stat_equip_shop_exchange(%d, %d, %d, %d)", uShopId, uGoodID, uExchangeID, nRealExchgCnt)
		SendScript2VM("\\settings\\static_script\\runtime_data_stat\\runtime_game_data_stat.lua", szCode)

		if 1 == tGoodInfo.GlobalMsg then
			Msg2Global(format("恭喜[%s]在商店中兑换了[%s]×%d ", GetName(), tGoodInfo.Name, nRealExchgCnt*tGoodInfo.AwardItem[4]));
		end
		SetTask(Pre_Click_Time1,GetTime());
	end
end

function VET_WriteEquipShopLog(strFormat, ...)
	local strLogPath = "logs/equip_shop/"
	local strLog = format(strFormat, unpack(arg));
	local strDate = date("%Y_%m_%d");
	local strLogFile = format("equipshoplog_%s.log", strDate);
	local strLogFilePath = format("%s%s",strLogPath, strLogFile);

	local hFile = openfile(strLogFilePath, "a+");
	if (hFile == nil) then
		execute(format("mkdir \"%s\"", strLogPath));
		hFile = openfile(strLogFilePath, "a+");
	end
	if (hFile ~= nil) then
		write (hFile, strLog .. "\n");
		closefile (hFile);
	end
end

--some special operation
--function Special_Op_Check(szOpStr, nItemIdx)
--end

--some condition check
function SpecialOp_AttrCheck(szOpStr, nOldItemIdx)
	if not szOpStr or not nOldItemIdx then
		return 1
	end
	
	local t = T_OPSTR_2_FUNC[szOpStr]
	if t then
		if t[1] then
			return t[1](nOldItemIdx)
		else
			return 1
		end
	end
	return 0
end

--save some attrs of old item
function SpecialOp_AttrSave(szOpStr, nOldItemIdx)
	if not szOpStr or not nOldItemIdx then
		return 1
	end
	
	local t = T_OPSTR_2_FUNC[szOpStr]
	if t then
		if t[2] then
			return t[2](nOldItemIdx)
		else
			return 1
		end
	end
end

--set some attrs to new items
function SpecialOp_AttrRestore(szOpStr, nNewItemIdx, tSave)
	if not szOpStr or not nNewItemIdx or not tSave then
		return 1
	end
	
	local t = T_OPSTR_2_FUNC[szOpStr]
	if t then
		if t[3] then
			return t[3](nNewItemIdx, tSave)
		else
			return 1
		end
		
	end
end

function _specialop_attrcheck_reduce_enhance(nOldItemIdx)
	local nEquipEnhance = GetEquipAttr(nOldItemIdx, 2);
	if nEquipEnhance >= 13 then
		return 1
	else
		Msg2Player("你的装备强化度 +13，不需要强化升级！")
		return 0
	end
end

function _specialop_attrsave_reduce_enhance(nOldItemIdx)
	local t = {}
	t.nEquipEnhance			= GetEquipAttr(nOldItemIdx, 2);
	return t
end
function _specialop_attrrestore_reduce_enhance(nNewItemIdx, tSave)
	local nEnhance = tSave.nEquipEnhance
	local nNewEnhance = 0
	if nEnhance > 0 then
		if nEnhance >= 1 and nEnhance <=13 then
			nNewEnhance = 0
		elseif nEnhance >= 14 and nEnhance <=15 then
			nNewEnhance = 7
		end
		if nNewEnhance > 0 then
			SetItemEnhance(nNewItemIdx, nNewEnhance);
		end
    end
    return 1
end

function __check_enhance_n(nOldItemIdx,nEnhanceLv)
	local nEquipEnhance = GetEquipAttr(nOldItemIdx, 2);
	if nEquipEnhance >= nEnhanceLv then
		return 1
	else
		Msg2Player(format("你的装备当前强化度+%d，无需再次强化升级！", nEnhanceLv))
		return 0
	end
end
function _specialop_attrcheck_reduce_enhance1(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 1) end
function _specialop_attrcheck_reduce_enhance2(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 2) end
function _specialop_attrcheck_reduce_enhance3(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 3) end
function _specialop_attrcheck_reduce_enhance4(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 4) end
function _specialop_attrcheck_reduce_enhance5(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 5) end
function _specialop_attrcheck_reduce_enhance6(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 6) end
function _specialop_attrcheck_reduce_enhance7(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 7) end
function _specialop_attrcheck_reduce_enhance8(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 8) end
function _specialop_attrcheck_reduce_enhance9(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 9) end
function _specialop_attrcheck_reduce_enhance10(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 10) end
function _specialop_attrcheck_reduce_enhance11(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 11) end
function _specialop_attrcheck_reduce_enhance12(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 12) end
function _specialop_attrcheck_reduce_enhance13(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 13) end
function _specialop_attrcheck_reduce_enhance14(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 14) end
function _specialop_attrcheck_reduce_enhance15(nOldItemIdx)	return __check_enhance_n(nOldItemIdx, 15) end
function _specialop_attrsave_none(nOldItemIdx)	return 1 end
function _specialop_attrrestore_none(nNewItemIdx, tSave)	return 1 end

--function _specialop_attrsave_reduce_enhance14(nOldItemIdx)
--	return _specialop_attrsave_reduce_enhance(nOldItemIdx)
--end
--function _specialop_attrrestore_reduce_enhance14(nNewItemIdx, tSave)
--	--强化度变为0，不保留定魂效果
--    return 1
--end

function _specialop_attrsave_save_enhance(nOldItemIdx)
	local t = {}
	t.nEquipEnhance			= GetEquipAttr(nOldItemIdx, 2);
	t.nEquipEnhanceFail		= GetEquipAttr(nOldItemIdx, 3);
	t.nEquipDing10			= GetItemSpecialAttr(nOldItemIdx, "DING10");
	t.nEquipDing7			= GetItemSpecialAttr(nOldItemIdx, "DING7");
	return t
end
function _specialop_attrrestore_save_enhance(nNewItemIdx, tSave)
	if 0 < tSave.nEquipEnhance then
    	SetItemEnhance(nNewItemIdx, tSave.nEquipEnhance);
    end
    if 0 < tSave.nEquipDing10 then
    	SetItemSpecialAttr(nNewItemIdx, "DING10", 1);
    end
    if 0 < tSave.nEquipDing7 then
    	SetItemSpecialAttr(nNewItemIdx, "DING7", 1);
    end
    return 1
end

function _specialop_attrsave_half_enhance(nOldItemIdx)
	local t = {}
	t.nEquipEnhance			= GetEquipAttr(nOldItemIdx, 2);
	t.nEquipEnhanceFail		= GetEquipAttr(nOldItemIdx, 3);
	t.nEquipDing10			= GetItemSpecialAttr(nOldItemIdx, "DING10");
	t.nEquipDing7			= GetItemSpecialAttr(nOldItemIdx, "DING7");
	return t
end
function _specialop_attrrestore_half_enhance(nNewItemIdx, tSave)
	local nEnhance = floor(tSave.nEquipEnhance / 2)
	if nEnhance > 0 then
		SetItemEnhance(nNewItemIdx, nEnhance);
	end
end
function _specialop_attrsave_enhance_reduce_3(nOldItemIdx)
	local t = {}
	t.nEquipEnhance			= GetEquipAttr(nOldItemIdx, 2);
	t.nEquipEnhanceFail		= GetEquipAttr(nOldItemIdx, 3);
	t.nEquipDing10			= GetItemSpecialAttr(nOldItemIdx, "DING10");
	t.nEquipDing7			= GetItemSpecialAttr(nOldItemIdx, "DING7");
	return t
end
function _specialop_attrrestore_enhance_reduce_3(nNewItemIdx, tSave)
	local nEnhance = tSave.nEquipEnhance - 3
	if nEnhance > 0 then
		SetItemEnhance(nNewItemIdx, nEnhance);
	end
end
function _specialop_attrsave_enhance_reduce_s(nOldItemIdx)
	local t = {}
	t.nEquipEnhance			= GetEquipAttr(nOldItemIdx, 2);
	t.nEquipEnhanceFail		= GetEquipAttr(nOldItemIdx, 3);
	t.nEquipDing10			= GetItemSpecialAttr(nOldItemIdx, "DING10");
	t.nEquipDing7			= GetItemSpecialAttr(nOldItemIdx, "DING7");
	return t
end
function _specialop_attrrestore_enhance_reduce_s(nNewItemIdx, tSave)
	local nEnhance = 0;
	if tSave.nEquipEnhance > 12 then
		nEnhance = 7;
	else
		nEnhance = 0;
	end
	if nEnhance > 0 then
		SetItemEnhance(nNewItemIdx, nEnhance);
	end
	return 1;
end


--this table must at end of file
T_OPSTR_2_FUNC = {
	--{check_func, save_func, restore_func}
	["reduce_enhance"] = {_specialop_attrcheck_reduce_enhance, _specialop_attrsave_reduce_enhance, _specialop_attrrestore_reduce_enhance},
	["reduce_enhance1"] = {_specialop_attrcheck_reduce_enhance1, _specialop_attrsave_none, _specialop_attrrestore_none},
	["reduce_enhance2"] = {_specialop_attrcheck_reduce_enhance2, _specialop_attrsave_none, _specialop_attrrestore_none},
	["reduce_enhance3"] = {_specialop_attrcheck_reduce_enhance3, _specialop_attrsave_none, _specialop_attrrestore_none},
	["reduce_enhance4"] = {_specialop_attrcheck_reduce_enhance4, _specialop_attrsave_none, _specialop_attrrestore_none},
	["reduce_enhance5"] = {_specialop_attrcheck_reduce_enhance5, _specialop_attrsave_none, _specialop_attrrestore_none},
	["reduce_enhance6"] = {_specialop_attrcheck_reduce_enhance6, _specialop_attrsave_none, _specialop_attrrestore_none},
	["reduce_enhance7"] = {_specialop_attrcheck_reduce_enhance7, _specialop_attrsave_none, _specialop_attrrestore_none},
	["reduce_enhance8"] = {_specialop_attrcheck_reduce_enhance8, _specialop_attrsave_none, _specialop_attrrestore_none},
	["reduce_enhance9"] = {_specialop_attrcheck_reduce_enhance9, _specialop_attrsave_none, _specialop_attrrestore_none},
	["reduce_enhance10"] = {_specialop_attrcheck_reduce_enhance10, _specialop_attrsave_none, _specialop_attrrestore_none},
	["reduce_enhance11"] = {_specialop_attrcheck_reduce_enhance11, _specialop_attrsave_none, _specialop_attrrestore_none},
	["reduce_enhance12"] = {_specialop_attrcheck_reduce_enhance12, _specialop_attrsave_none, _specialop_attrrestore_none},
	["reduce_enhance13"] = {_specialop_attrcheck_reduce_enhance13, _specialop_attrsave_none, _specialop_attrrestore_none},
	["reduce_enhance14"] = {_specialop_attrcheck_reduce_enhance14, _specialop_attrsave_none, _specialop_attrrestore_none},
	["reduce_enhance15"] = {_specialop_attrcheck_reduce_enhance15, _specialop_attrsave_none, _specialop_attrrestore_none},
	["save_enhance"] = {nil, _specialop_attrsave_save_enhance, _specialop_attrrestore_save_enhance},
	["half_enhance"] = {nil, _specialop_attrsave_half_enhance, _specialop_attrrestore_half_enhance},
	["enhance_reduce_3"] = {nil, _specialop_attrsave_enhance_reduce_3, _specialop_attrrestore_enhance_reduce_3},
	["enhance_reduce_s"] = {nil, _specialop_attrsave_enhance_reduce_s, _specialop_attrrestore_enhance_reduce_s},
	["update_huofeng_lv2"] = {_specialop_attrcheck_update_huofeng_lv2, _specialop_attrsave_update_huofeng_lv2, _specialop_attrrestore_update_huofeng_lv2},
	["update_huofeng_lv3"] = {_specialop_attrcheck_update_huofeng_lv3, _specialop_attrsave_update_huofeng_lv3, _specialop_attrrestore_update_huofeng_lv3},
	["update_huofeng_equip"] = {_specialop_attrcheck_update_huofeng_equip, _specialop_attrsave_update_huofeng_equip, _specialop_attrrestore_update_huofeng_equip},
	
}

--商队兑换统计
function VET_EquipShopStatic(uShopId, uGoodID, uExchangeID)
end

--每周清理
function on_weekly_clear()
	for i = 3356,3363 do--声望商店每周兑换次数限制
		SetTask(i, 0)
	end
	SetTask(3383, 0) --银券商店每周兑换次数
	SetTask(3384, 0) --银券商店同济之愿每周兑换次数
end