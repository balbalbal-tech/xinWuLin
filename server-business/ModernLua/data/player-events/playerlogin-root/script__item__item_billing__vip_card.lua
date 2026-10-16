-- ====================== 文件信息 ======================
-- 剑侠情缘网络版2 - 虎纹卡
-- 文件名　　：vip_card.lua
-- 翻译修改　：李修魔 
-- 联系方式　：QQ: 807926961
-- 编译时间：2020-03-30 21:48
-- ==================================================
Include("\\script\\lib\\time.lua");
Include("\\script\\lib\\dailogsay.lua");
Include("\\script\\lib\\playerfunlib.lua")
Include("\\script\\lib\\awardtemplet.lua")

tbItem =
{
	[3451] = {nType = 0, nDay = 30, nCount = {0, "", 0, 0}, szName = "虎纹卡"},			-- 贵宾虎纹卡（未激活）
	[3452] = {nType = 1, nDay = 30, nCount = {50, 20, 1, 1}, szName = "虎纹卡"},		-- 贵宾虎纹卡（已激活）限次奖励数量
}

VIPCARD_TYPE = 1300;							-- 虎纹卡类型（1：贵宾虎纹卡；2：至尊虎纹卡；3：黄金贵宾卡）
VIPCARD_DTAT = 1301;							-- 虎纹卡有效期
VIPCARD_ONES = 1302;						-- 虎纹卡领取限次奖励标记BIT
VIPCARD_DAILY = 1303;						-- 虎纹卡领取日常奖励标记BIT
LJ_Time = 3014 --标记领取每日奖励的日期

--记录领取限次奖励信息
VIPCARD_ONES_INFO = {	-- Award 类型 1：道具 2：写入变量 3：称号
	[1] = {
		Task = VIPCARD_ONES,
		Byte = 1,
		OptFirst = "获得" ,
		OptUnit = "本" ,
		Options = "修真要诀" ,
		FailMsg = 0,
		Award = {1, "修真要诀", {2, 0, 554}, {1, 5}},
	},
	[2] = {
		Task = VIPCARD_ONES,
		Byte = 2,
		OptFirst = "获得" ,
		OptUnit = "个" ,
		Options = "千变梵天券" ,
		FailMsg = 0,
		Award = {1, "千变梵天券", {2, 95, 247}, {1, 5}},
	},		
	[3] = {
		Task = VIPCARD_ONES,
		Byte = 3,
		OptFirst = "获得" ,
		OptUnit = "个" ,
		Options = "虎卡称号" ,
		FailMsg = 0,
		Award = {1, "虎卡称号", {2,77,65}, {1, 10}},
	},		
	[4] = {
		Task = VIPCARD_ONES,
		Byte = 4,
		OptFirst = "获得" ,
		OptUnit = "颗" ,
		Options = "千年人生果" ,
		FailMsg = 0,
		Award = {1, "千年人生果", {2,0,796}, {1, 10}},
	},
}

--记录领取日常奖励信息
VIPCARD_DAILY_INFO = {
	[1] = {
		Task = VIPCARD_DAILY,
		Byte = 1,
		Options = "\n确  定" ,
		Say = 0,
		Award = "Daily_Award_Small_BoRe()",
	},	

}

function OnUse(nItemIndex)
	Time_rq = tonumber(date("%d"));--取今日日期
	if GetTask(LJ_Time) ~= Time_rq then vip_DailyClear() end--如果今天没领过每日奖励则恢复每日奖励为可领取
	local sItemName, G, D, P= get_item_info(nItemIndex)
	local selTab = {};
	local szTitle = ""

	if P == 3451 then
		szTitle = format("您确定激活<color=yellow>%s<color>吗？激活后再使用该卡可以领取各项奖励。激活后该卡开始计时，有效期%d天。", tbItem[P].szName, tbItem[P].nDay)
		tinsert(selTab,"\n激 活 卡 片/#do_activating("..nItemIndex..")");
		tinsert(selTab,"\n暂 不 激 活/cancel_dialog");
		Say(szTitle, getn(selTab), selTab);
	else
		szTitle = format("<color=green>%s<color>：感谢您的赞助，我们给大侠提供了以下奖励", tbItem[P].szName)
		tinsert(selTab,"\n每 日 奖 励/#receive_daily_award("..nItemIndex..")");
--		tinsert(selTab,"\n虎 卡 传 送/#hukachuansong("..nItemIndex..")");
--		tinsert(selTab,"领取一次性奖励/#receive_ones_award("..nItemIndex..")");
--		tinsert(selTab,"领取神无限次使用行宝典/#do_shenxing("..nItemIndex..")");
		tinsert(selTab,"\n到 期 查 询/#look_consequent("..nItemIndex..")");
		tinsert(selTab,"\n结 束 对 话/cancel_dialog");
		Say(szTitle, getn(selTab), selTab);
	end
end

function do_clearbagallitem(bTag, nItemIndex)
	local sItemName, G, D, P= get_item_info(nItemIndex)
	if not bTag or tonumber(bTag) ~= 1 then
		Say("<color=green>虎纹卡<color>：请慎重执行此操作，清空之前建议您检查您背包里是否有贵重物品，清空后无法找回删除的物品和道具，您确定要清空你的背包吗？", 2, "是的，我检查过了，我要清空背包/#do_clearbagallitem(1)", "我再检查一下/cancel_dialog")
		return
	end
	ClearItemInPos();
	local nExpireState = check_vipcard();
	if nExpireState ~= 2 then
		local tbShenXing = {
			item = {
				{gdp = {2,95,3452,1,4}, nExpired = 3*24*60*60, name = "虎纹卡"},
				--{gdp = {0,200,40,1,4}, nExpired = 30*24*60*60, name = "神行宝典"},
			},
		}
		tbAwardTemplet:Give(tbShenXing, "重新获得虎纹卡")
	end
end

function do_openmedicineshop(nItemIndex)
	local _, _, _, P = get_item_info(nItemIndex)
	local tbMap = "100, 300, 200, 350, 150, 400, 500, 425, 426, 6000, 6100, 6200, 6300, 152, 204, 219, 305, 303, 312, 303, 404, 407, 509"
	local szName = tbItem[P].szName
	local szTalk = {"<color=green>"..szName.."<color>：随身药店只能在非野外地图的主城和门派地图等安全区以及势力地图（包含失落崖、天龙寺、琼结、兴庆以及各势力地图）中使用。",};
	if PlayerFunLib:CheckInMap(tbMap) == 1 and GetFightState() == 0 then
		Sale(30);
	else
		TalkEx("#OnUse("..nItemIndex..")", szTalk);
	end
end

function receive_ones_award(nItemIndex)
	local _, _, _, P = get_item_info(nItemIndex)
	local szName = tbItem[P].szName
	local nCount = tbItem[P].nCount
	if gf_CheckVipCard() == 0 then
		lib:ShowMessage(format("<color=green>%s<color>：您的虎纹卡已过期，不能再领取奖励了。", tbItem[P].szName))
		return 1
	end
	local selTab = {};
	local szTitle = ""
	local nYaoShi   = gf_GetTaskBit(VIPCARD_ONES_INFO[1].Task, VIPCARD_ONES_INFO[1].Byte)
	local nChenHao   = gf_GetTaskBit(VIPCARD_ONES_INFO[2].Task, VIPCARD_ONES_INFO[2].Byte)
	local nFanTianQuan   = gf_GetTaskBit(VIPCARD_ONES_INFO[3].Task, VIPCARD_ONES_INFO[3].Byte)
	local nXiashiBox   = gf_GetTaskBit(VIPCARD_ONES_INFO[4].Task, VIPCARD_ONES_INFO[4].Byte)
	if nYaoShi == 1 and nChenHao == 1 and nFanTianQuan == 1 and nXiashiBox == 1 then
		lib:ShowMessage(format("<color=green>%s<color>：本张虎纹卡的所有一次性奖励已经领取完了。", szName))
		return 1
	end
	szTitle = format("<color=green>%s<color>：感谢您的赞助", szName)
	for i = 1, getn(VIPCARD_ONES_INFO) do
		local tCell = VIPCARD_ONES_INFO[i];
		local nFinishTimes = gf_GetTaskBit(tCell.Task, tCell.Byte);
		if nCount[i] ~= 0 then
			if nFinishTimes == 0 then
				tinsert(selTab, format("%s%s%s%s/#do_receive_ones_award(%d, %d)", tCell.OptFirst, nCount[i], tCell.OptUnit, tCell.Options, nItemIndex, i));
			end
		end
	end
	tinsert(selTab,"\n退  出/cancel_dialog");
	Say(szTitle, getn(selTab), selTab)
end;

function do_receive_ones_award(nItemIndex, nIndex)
	local _, _, _, P = get_item_info(nItemIndex)
	local szName = tbItem[P].szName
	local nDay = tbItem[P].nDay
	local nCount = tbItem[P].nCount
	local strName = "<color=green>"..szName.."<color>："
	local tCell = VIPCARD_ONES_INFO[nIndex];
	if tCell.Award[1] == 1 then
		if gf_Judge_Room_Weight(tCell.Award[4][1], tCell.Award[4][2], "") ~= 1 then
			return 1
		end
		gf_AddItemEx(tCell.Award[3], tCell.Award[2], nCount[nIndex]);
	end
	if tCell.Award[1] == 2 then
		local nTaskValue = GetTask(tCell.Award[2][1])
		SetTask(tCell.Award[2][1], nTaskValue + tCell.Award[2][2] * nCount[nIndex])
	end
	if tCell.Award[1] == 3 then
		gf_AddTitle(tCell.Award[2][1], tCell.Award[2][2], 1, nDay)
	end
	gf_SetTaskBit(tCell.Task, tCell.Byte, 1, 0)  	-- 领取限次奖励标记
	if tCell.FailMsg ~= 0 then
		if (getn(tCell.FailMsg) == 1) then
			lib:ShowMessage(strName..tCell.FailMsg[1])
			return 1
		else
			if tCell.FailMsg[2][1] == 1 then
				local nTime = floor(GetTask(tCell.FailMsg[2][2]) / 18 / 60)
				local nHour = floor(nTime / 60)
				local nMin = floor(mod(nTime, 60))
				local strSplitMsg = "<color=yellow>"..nHour.."小时"..nMin.."分钟<color>。"
				lib:ShowMessage(strName..tCell.FailMsg[1]..strSplitMsg)
				return 1
			end
		end
	end
	return 1
end

function receive_daily_award(nItemIndex)
	local _, _, _, P = get_item_info(nItemIndex)
	if gf_CheckVipCard() == 0 then
		lib:ShowMessage(format("<color=green>%s<color>：您的虎纹卡已过期，不能再领取奖励了。", tbItem[P].szName))
		return 1
	end
	local selTab = {};
	local szTitle = ""

--	local nBigBoRe   = gf_GetTaskBit(VIPCARD_DAILY_INFO[1].Task, VIPCARD_DAILY_INFO[1].Byte)
	local nSmallBoRe   = gf_GetTaskBit(VIPCARD_DAILY_INFO[1].Task, VIPCARD_DAILY_INFO[1].Byte)
--	local nYaoShi   = gf_GetTaskBit(VIPCARD_DAILY_INFO[3].Task, VIPCARD_DAILY_INFO[3].Byte)
--	local nXiuZhen   = gf_GetTaskBit(VIPCARD_DAILY_INFO[4].Task, VIPCARD_DAILY_INFO[4].Byte)
--	local nTongBaoXiang   = gf_GetTaskBit(VIPCARD_DAILY_INFO[5].Task, VIPCARD_DAILY_INFO[5].Byte)
--	local nExp   = gf_GetTaskBit(VIPCARD_DAILY_INFO[6].Task, VIPCARD_DAILY_INFO[6].Byte)
	--local nJingLi   = gf_GetTaskBit(VIPCARD_DAILY_INFO[7].Task, VIPCARD_DAILY_INFO[7].Byte)

	if nBigBoRe == 1 and nSmallBoRe == 1 and nYaoShi == 1 and nXiuZhen == 1 and nTongBaoXiang == 1 and nExp == 1 and nJingLi == 1 then
		lib:ShowMessage(format("<color=green>%s<color>：今天所有日常奖励您已经领完了，明天再来吧。", tbItem[P].szName))
		return 1
	end
	
	szTitle = format("<color=green>%s<color>：感谢您的赞助", tbItem[P].szName)
	for i = 1, getn(VIPCARD_DAILY_INFO) do
		local tCell = VIPCARD_DAILY_INFO[i];
		local nFinishTimes = gf_GetTaskBit(tCell.Task, tCell.Byte);
		if nFinishTimes == 0 then
			tinsert(selTab, format("%s/#do_receive_daily_award(%d, %d)", tCell.Options, nItemIndex, i));
		end
	end
	tinsert(selTab,"\n退  出/cancel_dialog");
	Say(szTitle, getn(selTab), selTab)
end;

function do_receive_daily_award(nItemIndex, nIndex)
	local _, _, _, P = get_item_info(nItemIndex)
	local szName = tbItem[P].szName
	local strName = "<color=green>"..szName.."<color>："
	local tCell = VIPCARD_DAILY_INFO[nIndex];
	if tCell.Say == 0 then
		gf_SetTaskBit(tCell.Task, tCell.Byte, 1, 0)  	-- 领取当日奖励标记
		dostring(tCell.Award);
		return 1
	else
		local strSay = tCell.Say;
		local strMsg,strSel = "","";
		local strNum = getn(tCell.Say);
		if strNum < 2 then
			return
		end;
		if strNum > 2 then
			for i=2,strNum - 1 do
				strSel = strSel..format("%q", strSay[i])..",";
			end;
			strSel = strSel..format("%q", strSay[strNum]);
			strMsg = "Say("..format("%q", SetSayName(nItemIndex, strSay[1]))..","..(strNum - 1)..","..strSel..");";
		elseif strNum == 2 then
			strSel = format("%q", strSay[strNum]);
			strMsg = "Say("..format("%q", SetSayName(nItemIndex, strSay[1]))..",1"..","..strSel..");";
		end;
		dostring(strMsg);
		return 1
	end
end

function Daily_Award_Small_BoRe()--日常奖励
	SetTask(LJ_Time,Time_rq)--标记今日领奖纪录
	gf_AddItemEx({2,0,109,3,1}); --1.5倍经验丹
	gf_Modify("Money",1000000);--金币100
--	gf_AddItemEx({2,80,49,1,1});--杀手堂BOSS召唤令
	gf_AddItemEx({2,80,50,1,1});--虎卡每日奖励
	gf_AddItemEx({2,80,189,30,4});--虎卡传送令
--	ModifyExp(500000) 
end

function Daily_Award_Big_BoRe()--日常奖励
	SetTask(LJ_Time,Time_rq)--标记今日领奖纪录
	gf_AddItemEx({2,0,398,20,4});--般若树种5个
end

function Daily_Award_YaoShi()--日常奖励
	SetTask(LJ_Time,Time_rq)--标记今日领奖纪录
	gf_AddItemEx({2,95,2084,10,4});--装备碎片10个
end

function Daily_Award_TongBaoXiang()--日常奖励
	SetTask(LJ_Time,Time_rq)--标记今日领奖纪录
	gf_AddItemEx({2,82,14,3,4});--洗炼石
end

function Daily_Award_XiuZhen()--日常奖励
	SetTask(LJ_Time,Time_rq)--标记今日领奖纪录
	gf_AddItemEx({2,0,141,20,4});--消劫散
end

function Daily_Award_EXP()--日常奖励
	SetTask(LJ_Time,Time_rq)--标记今日领奖纪录
	gf_AddItemEx({2,0,31,2,4});--藏剑英雄帖
--	gf_ModifyExp(50000000)--经验5000万
end

function Daily_Award_JingLi()--日常奖励
	SetTask(LJ_Time,Time_rq)--标记今日领奖纪录
	ModifyYinJuan(1000,1)--银券500
end

function Daily_Award_jinluobo()--日常奖励
	SetTask(LJ_Time,Time_rq)--标记今日领奖纪录
	gf_AddItemEx({2,95,2017,1,4});--1个经验造化丹
end




function look_consequent(nItemIndex)
	local _, _, _, P = get_item_info(nItemIndex)
	local nExpireTime = GetTask(VIPCARD_DTAT);
	local nYears,nMonths,nDays = GmTime(nExpireTime);
	local nNowTime = GetTime();
	local szExpireTime = "有效期至<color=yellow>"..nYears.."年"..nMonths.."月"..nDays.."日<color>";
	local szName = tbItem[P].szName
	local nCount = tbItem[P].nCount
	local szTalk = {
		--"<color=green>"..szName.."<color>："..szExpireTime.."，您可以获得的日常奖励有：\n　　{20颗般若树种}\n   {每日藏剑次数+5}\n   {每日杀手次数+80}\n   {每日种树次数+80}\n   {每日太虚次数+5，每次太虚物品奖励翻倍}}",
		--"<color=green>"..szName.."<color>："..szExpireTime.."，您可以获得的限次奖励有：\n　　{"..nCount[1].."个师门圣物（一次性领取）}\n　　{特殊称号“江湖豪供”（一次性领取）}\n　　{"..nCount[3].."张千变梵天券（一次性领取）}\n　　{"..nCount[4].."套藏剑首饰装备礼包（一次性领取）}",
		"<color=green>"..szName.."<color>："..szExpireTime.."，您可以获得的其他奖励有：\n　　{激活有效期内所有车夫免费}\n　}",
	};
	TalkEx("#OnUse("..nItemIndex..")", szTalk);
end;

function do_activating(nItemIndex)
	local sItemName, G, D, P = get_item_info(nItemIndex)
	local acP = P + 1
	local acType, acDay, acName = tbItem[acP].nType, tbItem[acP].nDay, tbItem[acP].szName
	local nExpireTime = GetTask(VIPCARD_DTAT);
	local nYear,nMonth,nDay = tf_GetOneDay(acDay)
	if nExpireTime > GetTime() then
		Talk(1,"", "大侠已经激活得有虎纹卡！")
		return 1
	end
	if DelItem(G, D, P, 1) == 1 then
		local tbAward = {
			item = {
				{gdp = {2,95,acP,1,1}, nExpired = acDay*24*60*60},
			},
		}
		local tbShenXing = {
			item = {
				{gdp = {2,80,190,1,4}, nExpired = acDay*24*60*60, name = "势如破竹"},
			},
		}
--		if GetItemCount(0,200,39) < 1 and GetItemCount(0,200,40) < 1 then
			tbAwardTemplet:Give(tbShenXing, "激活"..acName, "势如破竹")
--		end
		tbAwardTemplet:Give(tbAward, "激活"..acName, acName)
		add_vip_date(acType, acDay);
		Talk(1,"", "您激活了"..acName.."，卡的有效期至<color=yellow>"..nYear.."年"..nMonth.."月"..nDay.."日<color>。")
		SendScript2VM("\\script\\misc\\huoyuedu\\huoyuedu.lua", format("AddHuoYueDu(%d)",2) );
		WriteLog("["..strLog.."]\Activating VIP:\t"..GetName().."激活了"..acName.."，有效期至"..nYear.."年"..nMonth.."月"..nDay.."日");
	end
end

function do_shenxing(nItemIndex)
	local _, _, _, P = get_item_info(nItemIndex)
	local nExpireTime = GetTask(VIPCARD_DTAT);
	local nYears,nMonths,nDays = GmTime(nExpireTime);
	local szExpireTime = "有效期至<color=yellow>"..nYears.."年"..nMonths.."月"..nDays.."日<color>";
	local szName = tbItem[P].szName
	local szTalk = {
		"<color=green>"..szName.."<color>："..szExpireTime.."，无限次神行宝典说明：\n　　激活"..szName.."时，如果侠士没有神行宝典，将赠送一个{限时神行宝典}，并激活{无限次使用}模式。\n　　如果侠士背包已有神行宝典或者神行秘本，直接激活{无限次使用}模式。\n　　"..szName.."有效期结束后，无限次使用模式自动取消。",
	};
	TalkEx("#OnUse("..nItemIndex..")", szTalk);
	if check_vipcardzg()==1 then
  --      AddItem(0,200,40,1,4)--给神行宝典
	end
end

--每日清理
function vip_DailyClear()
	SetTask(VIPCARD_DAILY, 0);
end

-- 增加VIP有效日期（单位为天）
function add_vip_date(nType, nDay)
	local nExpireTime = GetTask(VIPCARD_DTAT);
	local nNowTime = GetTime();
	if (nExpireTime < nNowTime) then
		nExpireTime = nNowTime + nDay * 24 * 60 * 60;
	else
		nExpireTime = nExpireTime + nDay * 24 * 60 * 60;
	end
	SetTask(VIPCARD_DTAT, nExpireTime);
	SetTask(VIPCARD_TYPE, nType);
	SetTask(VIPCARD_ONES, 0);
	SetTask(VIPCARD_DAILY, 0);
end

-- VIP卡定时检查
function check_vip_timer_login_message()
	local nExpireState = check_vipcard();
	local nExpireVipType = GetTask(VIPCARD_TYPE);
	if (nExpireState == 2) then
	  	-- 清除所有虎纹卡相关标记
		SetTask(VIPCARD_DTAT, 0);
		SetTask(VIPCARD_TYPE, 0);
		SetTask(VIPCARD_ONES, 0);
		SetTask(VIPCARD_DAILY, 0);
	elseif (nExpireState == 1) then
		if (random(1, 3) == 1) then
			Msg2Player("您的虎纹卡1天后将过期。");
		end
	end
	if nExpireState ~= 2 then
		SendScript2VM("\\script\\misc\\huoyuedu\\huoyuedu.lua", format("AddHuoYueDu(%d)",2) );
	end
end

-- 检查VIP卡是否已过有效日期
function check_vipcard()
	local nNowTime = GetTime();
	local nExpireTime = GetTask(VIPCARD_DTAT);
	if (nNowTime >= nExpireTime) then
		return 2;			-- 已过期
	else
		local nRemindTime = nExpireTime - 1 * 24 * 60 * 60;			-- 1天内提示即将过期
		if (nNowTime >= nRemindTime) then
			return 1;		-- 即将过期
		else
			return 0;		-- 正常
		end
	end
end

function get_item_info(nItemIndex)
	local nItemId1,nItemId2,nItemId3 = GetItemInfoByIndex(nItemIndex)
	local sItemName = GetItemName(nItemId1,nItemId2,nItemId3)
	return sItemName,nItemId1,nItemId2,nItemId3
end

function SetSayName(nItemIndex, str)
	local _, _, _, P = get_item_info(nItemIndex)
	local szName = tbItem[P].szName
	local strNameText = str;
	-- 处理人物名称颜色
	strNameText = "<color=green>"..szName.."<color>："..strNameText;
	str = strNameText;
	return str;
end;

function cancel_dialog()
end

-- 检查是不是会员
function check_vipcardzg()
	local nNowTime = GetTime();
	local nExpireTime = GetTask(VIPCARD_DTAT);
	if (nNowTime < nExpireTime) then
		return 1;		-- 是会员
	else
		return 0;		-- 不是会员
		
	end
end
