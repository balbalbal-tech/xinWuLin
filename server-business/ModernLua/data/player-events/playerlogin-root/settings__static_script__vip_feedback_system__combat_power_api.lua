Include("\\script\\lib\\globalfunctions.lua");
Include("\\settings\\static_script\\vip_feedback_system\\combat_power_list.lua")

function vfs_combat_power_info()
	local selTab = {};
	local szTitleValue = ""
	local nLevelValue = api_combat_power_level()
	local nTitleValue, szTitleName = api_combat_power_title()
	local nRankValue, szRank = api_combat_power_jungong(1)
	local nJungongValue, szJungong = api_combat_power_jungong(2)
	local nPermanentRankValue, szPermanentRank = api_combat_power_jungong(3)
	local nJunGong = nRankValue + nJungongValue + nPermanentRankValue
	if nTitleValue > 0 then
		szTitleValue = "  称号战力：[<color=yellow>"..szTitleName.."<color>]：<color=white>"..nTitleValue.."<color>"
	end
	local szTitle = "<color=green>战力详细内容<color>：总战力：<color=yellow>"..GetTask(1310).."<color>  "..szTitleValue.."\n装备及强化战力：<color=white>"..GetTask(1309).."<color>  角色等级战力：<color=white>"..nLevelValue.."<color>  军功军衔战力：<color=white>"..nJunGong.."<color>"

	local tEquipPos = {0,1,2,3,4,5,6,7,8,9,10,11,17,18,19};
	for i = 1, getn(tEquipPos) do
		nEquipIdx = GetPlayerEquipIndex(tEquipPos[i]);
		if nEquipIdx ~= 0 then
			local nValue, szItemName = api_combat_power(tEquipPos[i])
			szOptMsg = szItemName.."："..nValue
			tinsert(selTab, szOptMsg.."/vfs_combat_power_info");
		end
	end
	if nRankValue > 0 then
		tinsert(selTab,"军功军衔战力："..szRank.."："..nRankValue.."/vfs_combat_power_info");
	end
	if nJungongValue > 0 then
		tinsert(selTab,"军功军衔战力："..szJungong.."："..nJungongValue.."/vfs_combat_power_info");
	end
	if nPermanentRankValue > 0 then
		tinsert(selTab,"军功军衔战力："..szPermanentRank.."："..nPermanentRankValue.."/vfs_combat_power_info");
	end
	tinsert(selTab,"返回上一层/vfs_open_YJ_shop");
	tinsert(selTab,"我要离开/do_nothing");
	Say(szTitle, getn(selTab), selTab)
end

-- 获得战力表
--  1:Item; 装备
--  2:Item Enhance; 装备强化
--  3:Armory Quality; 纹饰
--  4:Armory Level; 纹饰等级
--  5:Armory Enhance; 纹饰强化
--  9:外装蕴灵; 
--  11:Level; 角色等级
--  12:Title; 称号
--  13:武魂斗破; 
--  15:侠客令，
--  16:首饰强化，
--  18：披风徽章强化 
--  19：灵能石 
--  20：文职品阶 
--  21:文职官职 
--  Type	Genre	Detail	Part	Value	Desc	Desc1
function api_combat_power_table(nType, nGenre, nDetail, nParticular)
	local nType = tonumber(nType)
	local nValue = 0;
	for i=1, getn(tbCombatPowerList[nType]) do
		local nIndex = tbCombatPowerList[nType][i]
		local G = nIndex[1]
		local D = nIndex[2]
		local P = nIndex[3]
		if nType == 1 then
			if G == nGenre and D == nDetail and P == nParticular then
				nValue = nIndex[4]
			end
		elseif nType == 12 then
			if G == nGenre and D == nDetail then
				nValue = nIndex[4]
			end
		else
			if G == nGenre then
				nValue = nIndex[4]
			end
		end
	end
	return nValue;
end

-- 获得当前装备及强化战力
-- 0=头盔；1=上衣；2=武器；3=下衣；4=配饰1；5=配饰1；6=外装头盔；7=外装上衣；8=外装下衣；9=副秘籍；10=坐骑；11=秘籍；12=副武器；17=披风；18=徽章；19=五行天仪
function api_combat_power(nEquipPos)
	local nIndex = GetPlayerEquipIndex(nEquipPos); --获取装备索引
	local nId1,nId2,nId3 = GetPlayerEquipInfo(nEquipPos); --获取装备id
	local nZhuangbeiLv = GetEquipLevel(nIndex); --获取当前装备等级
	local nBaseLv = GetEquipBaseLevel(nIndex); --获取装备基础等级
	local nQianghua = GetEquipAttr(nIndex,2);--获取物品强化等级
	local nLingqi = GetItemMaxLingQi(nIndex);   --获取灵气值
	local nMofa1,nLv1 = GetItemAttr(nIndex,1);--获取第一个镶嵌石头魔法属性id 等级
	local nMofa2,nLv2 = GetItemAttr(nIndex,2);--获取第二个镶嵌石头魔法属性id 等级
	local nMofa3,nLv3 = GetItemAttr(nIndex,3);--获取第三个镶嵌石头魔法属性id 等级
	local szItemName = GetItemName(nId1,nId2,nId3)
	local nValue = 0
	local nBaseValue = 0
	local nZhuangbeiValue = 0
	local nQianghuaValue = 0
	local nAttrValue1 = 0
	local nAttrValue2 = 0
	local nAttrValue3 = 0
	if nIndex == 0 then 
		return 0
	end
	if nEquipPos == 0 or nEquipPos == 1 or nEquipPos == 2 or nEquipPos == 3 then
		nBaseValue = api_combat_power_table(1, nId1,nId2,nId3)
		if nQianghua > 0 then
			nQianghuaValue = api_combat_power_table(2, nQianghua)
			szItemName = szItemName.."[+"..nQianghua.."]"
		end
		if nLingqi > 0 then
			if nLv1 > 0 then
				nAttrValue1 = api_combat_power_table(19, nLv1)
			end
			if nLv2 > 0 then
				nAttrValue2 = api_combat_power_table(19, nLv2)
			end
			if nLv3 > 0 then
				nAttrValue3 = api_combat_power_table(19, nLv3)
			end
		end
		nValue = nBaseValue + nQianghuaValue + nAttrValue1 + nAttrValue2 + nAttrValue3
		return nValue, szItemName
	elseif nEquipPos == 4 or nEquipPos == 5 then
		nBaseValue = api_combat_power_table(1, nId1,nId2,nId3)
		if nQianghua > 0 then
			nQianghuaValue = api_combat_power_table(16, nQianghua)
			szItemName = szItemName.."[+"..nQianghua.."]"
		end
		if nLingqi > 0 then
			if nLv1 > 0 then
				nAttrValue1 = api_combat_power_table(19, nLv1)
			end
			if nLv2 > 0 then
				nAttrValue2 = api_combat_power_table(19, nLv2)
			end
			if nLv3 > 0 then
				nAttrValue3 = api_combat_power_table(19, nLv3)
			end
		end
		nValue = nBaseValue + nQianghuaValue + nAttrValue1 + nAttrValue2 + nAttrValue3
		return nValue, szItemName
	elseif nEquipPos == 6 or nEquipPos == 7 or nEquipPos == 8 then
		if nLv1 > 0 then
			nAttrValue1 = api_combat_power_table(9, nLv1)
		end
		nValue = nAttrValue1
		return nValue, szItemName
	elseif nEquipPos == 10 then
		nBaseValue = api_combat_power_table(1, nId1,nId2,nId3)
		nValue = nBaseValue
		return nValue, szItemName
	elseif nEquipPos == 17 or nEquipPos == 18 or nEquipPos == 19 then
		nBaseValue = api_combat_power_table(1, nId1,nId2,nId3)
		if nZhuangbeiLv >= 1 then
			nZhuangbeiValue = api_combat_power_table(4, nZhuangbeiLv)
		end
		if nQianghua > 0 then
			nQianghuaValue = api_combat_power_table(18, nQianghua)
			szItemName = szItemName.."[+"..nQianghua.."]"
		end
		nValue = nBaseValue + nZhuangbeiValue + nQianghuaValue
		return nValue, szItemName
	elseif nEquipPos == 9 or nEquipPos == 11 then
		local BookAddendaCount = 0
		local BookSkill = 0
		local BookBaseValue = 0
		local BookSkillLevel = 0
		BookAddendaCount = get_addendar_info()
		BookSkill, BookBaseValue = get_book_info(nId1,nId2,nId3)
		if HaveLearnedSkill(BookSkill) == 1 then
			BookSkillLevel = GetSkillLevel(BookSkill)
		end;
		nValue = floor(BookBaseValue*max(BookAddendaCount-2,0)/2) + floor(BookBaseValue*max(BookSkillLevel-7,0)/1.5)
		return nValue, szItemName
	end
end

function api_combat_power_jungong(nType)
	local nValue = 0
	local szDesc = ""
	if nType == 1 then
		local nCurRank = GetTask(704);
		local nPlayerCamp = ""
		local szRank = ""
		if nCurRank < 0 then
			nPlayerCamp ="大辽"
		elseif nCurRank > 0 then
			nPlayerCamp = "大宋"
		end
		nCurRank = abs(nCurRank)
		if nCurRank == 1 then
			szRank = nPlayerCamp.."士兵"
		elseif nCurRank == 2 then
			szRank = nPlayerCamp.."校尉"
		elseif nCurRank == 3 then
			szRank = nPlayerCamp.."都统"
		elseif nCurRank == 4 then
			szRank = nPlayerCamp.."先锋"
		elseif nCurRank == 5 then
			szRank = nPlayerCamp.."大将"
		elseif nCurRank == 6 then
			szRank = nPlayerCamp.."元帅"
		else
			szRank = ""
		end
		nValue = abs(nCurRank*nCurRank*nCurRank)*25
		szDesc = szRank
		return nValue, szDesc
	elseif nType == 2 then
		local szJungong = "军功"
		local nJungong = GetTask(701); 
		nValue = floor(abs(nJungong)/160)
		szDesc = szJungong
		return nValue, szDesc
	elseif nType == 3 then
		local szPermanentRank = ""
		local nYSChanceCount = GetTask(765)
		local nJJChanceCount = GetTask(766)
		local nXFChanceCount = GetTask(767)
		if nYSChanceCount >= 15 then
			szPermanentRank = "永久元帅"
			nValue = floor(min(abs(nYSChanceCount),15)/15)*2500
			szDesc = szPermanentRank
		elseif nJJChanceCount + nYSChanceCount >= 10 then
			szPermanentRank = "永久将军"
			nValue = floor(min(abs(nJJChanceCount+nYSChanceCount),10)/10)*1250
			szDesc = szPermanentRank
		elseif nXFChanceCount + nJJChanceCount + nYSChanceCount >= 10 then
			szPermanentRank = "永久先锋"
			nValue = floor(min(abs(nXFChanceCount+nJJChanceCount+nYSChanceCount),10)/10)*650
			szDesc = szPermanentRank
		end
		return nValue, szDesc
	end
end

function api_combat_power_level()
	local nValue = 0
	local szDesc = ""
	local nLevel = GetLevel();
	if nLevel > 1 then
		nValue = api_combat_power_table(11, nLevel)
	end
	szDesc = "角色等级"
	return nValue, szDesc
end

function api_combat_power_title()
	local nValue = 0
	local szDesc = ""
	local nTitleID1,nTitleID2 = GetCurTitle();
	if nTitleID1 > 0 and nTitleID2 > 0 then
		nValue = api_combat_power_table(12, nTitleID1, nTitleID2)
	end
	szDesc = gf_GetTitleName(nTitleID1,nTitleID2)
	return nValue, szDesc
end

function get_addendar_info()
	local tbAddendarName = {"", "", "", ""}
	local tbAddendarID = {-1, -1, -1, -1}
	local nAddendarCount = 0
	for i = 0, 3 do
		tbAddendarName[i + 1], tbAddendarID[i + 1] = GetBookAddendarName(i)
		if (tbAddendarID[i + 1] ~= -1) then
			nAddendarCount = nAddendarCount + 1
		end
	end
	if nAddendarCount == 0 then
		return 0;
	end;
	return nAddendarCount;
end;

-- 根据秘籍获得技能
function get_book_info(nGenre, nDetail, nParticular)
	local nSkillId = 0;
	local nBaseValue = 0;
	for i=1, getn(tbBookCombatPowerList) do
		local nIndex = tbBookCombatPowerList[i]
		local G = nIndex[1]
		local D = nIndex[2]
		local P = nIndex[3]
		if G == nGenre and D == nDetail and P == nParticular then
			nSkillId = nIndex[4]
			nBaseValue = nIndex[5]
		end
	end
	return nSkillId, nBaseValue;
end

function login_combat_power_info()
	local nLevelValue1 = api_combat_power(0)
	local nLevelValue2 = api_combat_power(1)
	local nLevelValue3 = api_combat_power(2)
	local nLevelValue4 = api_combat_power(3)
	local nLevelValue5 = api_combat_power(4)
	local nLevelValue6 = api_combat_power(5)
	local nLevelValue7 = api_combat_power(6)
	local nLevelValue8 = api_combat_power(7)
	local nLevelValue9 = api_combat_power(8)
	local nLevelValue10 = api_combat_power(9)
	local nLevelValue11 = api_combat_power(10)
	local nLevelValue12 = api_combat_power(11)
	local nLevelValue13 = api_combat_power(17)
	local nLevelValue14 = api_combat_power(18)
	local nLevelValue15 = api_combat_power(19)
	local nLevelValue = api_combat_power_level()
	local nTitleValue = api_combat_power_title()
	local nRankValue = api_combat_power_jungong(1)
	local nJungongValue = api_combat_power_jungong(2)
	local nPermanentRankValue = api_combat_power_jungong(3)
	local nItemValue = nLevelValue1 + nLevelValue2 + nLevelValue3 + nLevelValue4 + nLevelValue5 +nLevelValue6 + nLevelValue7 + nLevelValue8 + nLevelValue9 + nLevelValue10 + nLevelValue11 + nLevelValue12 + nLevelValue13 + nLevelValue14 + nLevelValue15
	if GetTask(1309) ~= nItemValue then
		SetTask(1309, nItemValue)
	end
	local nSumValue = nItemValue + nLevelValue + nRankValue + nJungongValue + nPermanentRankValue + nTitleValue
	if GetTask(1310) ~= nSumValue then
		SetTask(1310, nSumValue)
	end
end
