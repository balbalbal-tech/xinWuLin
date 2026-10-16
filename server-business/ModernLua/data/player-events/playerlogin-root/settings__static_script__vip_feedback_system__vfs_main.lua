--消费积分反馈系统
Include("\\settings\\static_script\\vip_feedback_system\\vfs_define.lua")
Include("\\settings\\static_script\\vip_feedback_system\\combat_power_api.lua")
Import("\\script\\task_access_code_def.lua")
Include("\\script\\global\\ib_callback.lua")
Include("\\script\\equip_shop\\equip_shop_head.lua")
Import("\\script\\lib\\globalfunctions.lua")
Include("\\script\\function\\invite_code\\ic_head.lua")
Import("\\script\\ksgvn\\callback\\spend_coin_callback.lua")
Include("\\script\\misc\\huoyuedu\\huoyuedu_npc.lua")
g_szTitle = "<color=green>银券商店<color>：点开列表可打开相应商店。\n"

--御街消耗回调-----
--nCost消耗的Xu单价
--nExpValue经验值倍率
--nJinJuan金券数倍率
function vfs_main_callback(nCost, nExpValue, nJinJuan)
	if not nCost or not nExpValue or not nJinJuan then
		print("UDERROR:vfs_main_callback error");
		return 0;
	end
	-- 消费反馈 
	if tonumber(nCost) <= 0 then
		--等于零表示不反馈
		return 0;
	end
	
	if tonumber(nExpValue) > 0 and GetGoldCoin() - tonumber(nCost) > 0 then
		-- 记录月度消费
		ib_status_relay_ret(tonumber(nCost));
	end

--	if tonumber(nExpValue) > 0 then
--		_vfs_AddVipExpValue(tonumber(nCost) * tonumber(nExpValue) * VFS_XU_TO_EXP);
--	end
	-- 激活VIP卡才能获得消费经验 
	if tonumber(nExpValue) > 0 and IsActivatedVipCard() == 1 and GetGoldCoin() - tonumber(nCost) > 0 then
		_vfs_AddVipXuValue(tonumber(nCost)); 					-- 总消费额
		_vfs_AddVipExpValue(tonumber(nCost) * VFS_XU_TO_EXP);	-- 获得消费经验
	end
	if tonumber(nJinJuan) > 0 then
		_vfs_AddVipJinJuan(tonumber(nCost) * tonumber(nJinJuan) * VFS_XU_TO_JJ);
	end
	--邀请码活动
	_ic_IbCcost(tonumber(nCost));
end

function vfs_open_JJ_shop()
	local tSay = {
--		"◆【PVP商店】/#vfs_open_shop(48)",
		"\n◆ 结 束 对 话/do_nothing"
	}
	Say("该功能暂未开放，敬请期待！", getn(tSay), tSay);
end

function vfs_open_shop(nIndex)
	show_equip_shop(tonumber(nIndex));
end

function vfs_open_YJ_shop()
	local selTab = {};
	local szTitleValue = ""
	login_combat_power_info()
	local nLevelValue = api_combat_power_level()
	local nTitleValue, szTitleName = api_combat_power_title()
	local szPower = "<color=yellow>战力情况<color>：总战力：<color=green>"..GetTask(1310).."<color> 装备及强化战力：<color=white>"..GetTask(1309).."<color>  角色等级战力：<color=white>"..nLevelValue.."<color>"
	local nActivityVal = PlayerFunLib:GetTaskDailyCount(TSK_TotalHuoYueDu)
	local nSumActivityVal = GetTask(TSK_SumHuoYueDu)
	local szHuoYuedu = "<color=yellow>活跃度情况<color>：今日活跃度：<color=green>"..nActivityVal.."<color> 活动期间累计活跃度：<color=white>"..nSumActivityVal.."<color>"
    local nCurYinQuan = GetTask(3139)
	local nCurBangJin = GetTask(3138);
	local nCurTmz = GetTask(369);
	local nCurZgg = GetTask(652);
	local nCurCangJian = GetTask(1801);
	local nzDianKa = GetTask(VET_TSK_DIANKAJIFE_DAILY)  
	local nMin = floor(nzDianKa/60)
	local szDaiBai = "<color=yellow>代币情况<color>：侠义值：<color=white>"..nCurBangJin.."<color>  藏剑山庄：<color=white>"..nCurCangJian.."<color>  紫光阁：<color=white>"..nCurZgg.."<color>  天门阵积分：<color=white>"..nCurTmz.."<color>"
    local szDianKa = "<color=yellow>点卡剩余时间：<color=yellow> "..nMin.."分钟<color>!"
	local szTitle = "<color=green>战力/活跃度/代币指引<color>：\n"..szPower.."\n"..szHuoYuedu.."\n"..szDaiBai..""
	local tSay = {
--		"◆ 活跃度指引/activity_info",
--      "◆ 查看战力详情/vfs_combat_power_info",
--		"◆ 侠义令商店/#vfs_open_shop(2)",
--		"◆ 随身商店/#vfs_open_shop(1)",
--		"◆ 碎银商店/suishensd",
		"\n◆ 随 身 药 店/ask_yaodian",
		"\n◆ 关 闭 对 话/do_nothing"
	}
	Say(szTitle, getn(tSay), tSay);
end



function suishensd()
	OpenBox()
end
function ask_yaodian()
	Sale(30);
end



function vfs_open_YJ_shengwang_shop()
	local selTab = {};
	local szTitle = "<color=green>势力声望商店<color>：（点击下面列表可打开商店）："
	for i=0, getn(tbPop) do
		local nPopId, strShopName, nShopId = tbPop[i][1], tbPop[i][3], tbPop[i][4]
		if GetTask(nPopId) > 0 then
			local nCurPopValue, nNextPopValue, strPopTitle = PopTitle(i)
			if nCurPopValue >= 40001 then
				szOptMsg = "◆【"..strShopName.." ["..strPopTitle.."]["..nCurPopValue.."] 商店】"
			else
				szOptMsg = "◆【"..strShopName.." ["..strPopTitle.."]["..nCurPopValue.."/"..nNextPopValue.."] 商店】"
			end
			tinsert(selTab, szOptMsg.."/#vfs_open_shop("..nShopId..")");
		end
	end
	tinsert(selTab,"◆【返回上一层】/vfs_open_YJ_shop");
	tinsert(selTab,"◆【我要离开】/do_nothing");
	Say(szTitle, getn(selTab), selTab)
end

--------------------------------------------------------------------------------
--增加当前VIP等级经验值
function _vfs_AddVipExpValue(nValue)
	if not nValue or tonumber(nValue) < 0 then
		return 0;
	end
	local nCurrentLevel = GetVipLevel();
	if nCurrentLevel < 0 or nCurrentLevel >= getn(VFS_VIP_LEVEL_TABLE) then
		return 0;
	end
	--最大值检测
	if nValue > VFS_VIP_EXP_MAX then
		gf_WriteLogEx("[vip_feedback_system]", "_vfs_AddVipExpValue", tostring(nValue));
		print("UDERROR: [vip_feedback_system] _vfs_AddVipExpValue this value is too large, pls check!");
		nValue = VFS_VIP_EXP_MAX;
	end
	local nValueAfter = GetVipExp() + tonumber(nValue);
	if nValueAfter >= 2^31 - 1 then
		return 0;
	end
	local msg = format("您获得了%d点御街消费经验值", tonumber(nValue));
	Msg2Player(msg);
	
	--决定是否要升级VIP等级
	local bIsUpdate = 0;
	while VFS_VIP_LEVEL_TABLE[GetVipLevel() + 1] and nValueAfter >= VFS_VIP_LEVEL_TABLE[GetVipLevel() + 1] do
		if 1 == _vfs_AddVipLevel() then
			nValueAfter = nValueAfter - VFS_VIP_LEVEL_TABLE[GetVipLevel()];
			SetVipExp(VFS_VIP_LEVEL_TABLE[GetVipLevel()]);
		else
			break;
		end
		bIsUpdate = 1;
	end
	if GetVipLevel() < getn(VFS_VIP_LEVEL_TABLE) then
		SetVipExp(nValueAfter);
	end
	if 1 == bIsUpdate then
		local vipmsg = format("，成为%s会员。", VFS_VIP_SHOP_LEVEL_TABLE[GetVipLevel()]);
		local msg = format("恭喜您成功升级到消费VIP%d级%s", GetVipLevel(), vipmsg);
		Msg2Player(msg);
		Say(msg,0);
	end
	return 1;
end

--增加当前消耗XU总值
function _vfs_AddVipXuValue(nValue)
	if not nValue or tonumber(nValue) < 0 then
		return 0;
	end
	local nValueAfter = GetVipCost() + tonumber(nValue);
	if nValueAfter >= 2^31 - 1 then
		return 0;
	end
	
	SetTask(VFS_TASK_VIP_COST, nValueAfter, TASK_ACCESS_CODE_VIP_FEEDBACK_SYS);
	return 1;
end

--增加Vip等级+1 同步vip称号等级
function _vfs_AddVipLevel()
	local nVipLevel = GetVipLevel();
	if nVipLevel >= getn(VFS_VIP_LEVEL_TABLE) then
		return 0;
	end
	SetTask(VFS_TASK_VIP_LEVEL, nVipLevel + 1, TASK_ACCESS_CODE_VIP_FEEDBACK_SYS);
	SetTask(VFS_TASK_VIP_SHOP_LEVEL, nVipLevel + 1);
	return 1;
end

function _vfs_AddVipJinJuan(nValue)
	if not nValue or tonumber(nValue) < 0 then
		return 0;
	end
	local nValueAfter = GetVipJinJuan() + tonumber(nValue);
	if nValueAfter >= 2^31 - 1 then
		return 0;
	end
	--最大值检测
	if nValue > VFS_VIP_JJ_MAX then
		gf_WriteLogEx("[vip_feedback_system]", "_vfs_AddVipJinJuan", tostring(nValue));
		print("UDERROR: [vip_feedback_system] _vfs_AddVipJinJuan this value is too large, pls check!");
		nValue = VFS_VIP_JJ_MAX;
	end
	if -1 == ModifyJinJuan(nValue,1) then
		return 0;
	end
	--local msg = format("您获得%d点金券！", tonumber(nValue));
	--Say(msg,0);
	return 1;
end
function do_nothing()
end
