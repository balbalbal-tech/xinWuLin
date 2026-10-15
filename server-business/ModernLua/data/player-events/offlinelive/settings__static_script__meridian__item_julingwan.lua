--聚灵丸物品脚本实现

Import("\\script\\task_access_code_def.lua")

TASKVAL_JULING_LASTACTIVE_TIME = 3112		-- 记录最近一次获得聚灵经验的时间
TASKVAL_JULING_OFFLINE_TIME = 3111			-- 离线聚灵时间（累积）分钟

ZHENQIWAN_TYPE0 = 3	--聚灵丸
ZHENQIWAN_TYPE1 = 2 -- 大聚灵丸
ZHENQIWAN_TYPE2 = 1 -- 聚灵仙丹

ZHENQIWAN_ACCESS_CODE = TASK_ACCESS_CODE_OFFLINELIVE --变量ACCESS CODE
TASKVAL_ZHENQIWAN = 3105	-- 聚灵丸的时间(分钟)
TASKVAL_ZHENQIWAN1 = 3106	-- 大聚灵丸的时间(分钟)
TASKVAL_ZHENQIWAN2 = 3107	-- 聚灵仙丹的时间(分钟)
t_ZhenQiWanPara = 
{
	--time task, task access code, add zhenqi
	{TASKVAL_ZHENQIWAN2, ZHENQIWAN_ACCESS_CODE, 3, "消灭魔兽"},
	{TASKVAL_ZHENQIWAN1, ZHENQIWAN_ACCESS_CODE, 2, "击败魔王"},
	{TASKVAL_ZHENQIWAN, ZHENQIWAN_ACCESS_CODE, 1, "搜集魔王"},
}

t_ItemInfo =
{
	--[ItemParticular]=type, name, time add(min)
	[30458] = {ZHENQIWAN_TYPE0, "搜集魔王", 480},
	[30459] = {ZHENQIWAN_TYPE1, "击败魔王", 480},
	[30460] = {ZHENQIWAN_TYPE2, "消灭魔兽", 480},
}

function OnUse_Real(id)
	local g = GetItemGenre(id)
	local d = GetItemDetail(id)
	if g == 2 and d == 1 then
		local p = GetItemParticular(id)
		local t = t_ItemInfo[p]
		if t then
			--删除物品
			local nDelResult = DelItemByIndex(id, -1)
			if 1 == nDelResult then
				AddJuLingWanTime(t[1], t[3])
				local nNewTime = GetJuLingWanTime(t[1])
				local szMsg = format("成功使用 %s 延长时间至 %s %s，当前剩余时间为 %s", t[2], _GetTimeStr(t[3]), t[2], _GetTimeStr(nNewTime))
				Msg2Player(szMsg)
			end
		end
	end
	return 0
end

function _GetTimeStr(nTime)
	local nHour = floor(nTime / 60)
	local nMin	= mod(nTime, 60)
	local szTime = ""
	if nHour > 0 then
		szTime = format("%s%d 时", szTime, nHour)
	end
	if nMin > 0 or nHour <= 0 then
		szTime = format("%s%d 分", szTime, nMin)
	end
	return szTime
end

function GetJuLingWanTime(nType)
	local tPara = _GetJunLingWanPara(nType)
	if tPara then
		return GetTask(tPara[1])
	end
	assert(0)
	return 0;
end

function GetJuLingWanAllTime()
	local nTime = 0
	for i=1, getn(t_ZhenQiWanPara) do
		nTime = nTime + GetTask(t_ZhenQiWanPara[i][1])
	end
	return nTime
end

function AddJuLingWanTime(nType, nVal)
	local tPara = _GetJunLingWanPara(nType)
	if tPara then
		local nTaskVal = GetTask(tPara[1])
		nTaskVal = nTaskVal + nVal
		SetTask(tPara[1], nTaskVal, tPara[2])
		return 1
	end
	assert(0)
	return 0;
end

function SetJuLingWanTime(nType, nVal)
	local tPara = _GetJunLingWanPara(nType)
	if tPara then
		SetTask(tPara[1], nVal, tPara[2])
		return 1
	end
	assert(0)
	return 0;
end

function GetJuLingWanEffect(tPara)
	if tPara then
		return tPara[3] or 0
	end
	return 0
end

function GetJuLingWanEffectByType(nType)
	local tPara = _GetJunLingWanPara(nType)
	return GetJuLingWanEffect(tPara)
end

function _GetJunLingWanPara(nType)
	if nType >= 1 and nType <= getn(t_ZhenQiWanPara) then
		return t_ZhenQiWanPara[nType];
	end
	return nil
end

--更新获得聚灵经验的时间
function UpdateAwardJuLingExpTime()
	SetTask(TASKVAL_JULING_LASTACTIVE_TIME, GetTime(), ZHENQIWAN_ACCESS_CODE)
end

--获得某种离线时间
function UpdateOneOfflineTime(LogoutTime, LoginTime, nMaxTime, nLastAwardTimeTaskId, nOfflineTimeTaskId, nTaskAccessCode)
	if 0 == LogoutTime then
		return 0
	end
	local LastAwardTime = GetTask(nLastAwardTimeTaskId)
	if LastAwardTime == 0 then
		LastAwardTime = LogoutTime
	end
	LastAwardTime = max(LastAwardTime, LogoutTime)--取上次离线时间和上次获得经验时间的较大者
	-- 计算可以获得的聚灵时间
	local OfflineAddTime = max(0, LoginTime - LastAwardTime)
	if GetTask(nLastAwardTimeTaskId) < 0 then
		SetTask(nLastAwardTimeTaskId, 0, nTaskAccessCode)
	end
	
	local nCurTime = GetTask(nOfflineTimeTaskId)
	local nNewTime = nCurTime + floor(OfflineAddTime / 60)
	if nNewTime > nMaxTime then
		nNewTime = nMaxTime
	end
	SetTask(nOfflineTimeTaskId, nNewTime, nTaskAccessCode)
	return nNewTime
end

SYS_ONLINE_TIME = MkTime(2013, 1, 25, 0, 0, 0)
function UpdateJuLingOfflineTime(LogoutTime, LoginTime, MaxOfflineTime)
	--公平起见，所有人都从规定时间开始累计
	if LoginTime < SYS_ONLINE_TIME then
		return 0
	end
		
	local nCurOffLineTime = GetTask(TASKVAL_JULING_OFFLINE_TIME)--当前离线时间
	local nCalcLogOutTime = LogoutTime
	--为了公平起见离线时间都从系统上线时间开始计算
	if LogoutTime < SYS_ONLINE_TIME then
		nCalcLogOutTime = SYS_ONLINE_TIME
		local nY,nM,nD,nH,nMin,nS = GmTime(LogoutTime)
		local nY2,nM2,nD2,nH2,nMin2,nS2 = GmTime(SYS_ONLINE_TIME)
		local szMsg = format("Player:%s Last Logout at %d-%d-%d %d:%d:%d, offline time calculate from %d-%d-%d %d:%d:%d"
				, GetName(), nY,nM,nD,nH,nMin,nS, nY2,nM2,nD2,nH2,nMin2,nS2)
		WriteLog(szMsg)
	end
	local nNewTime = UpdateOneOfflineTime(nCalcLogOutTime, LoginTime, MaxOfflineTime
		, TASKVAL_JULING_LASTACTIVE_TIME, TASKVAL_JULING_OFFLINE_TIME, ZHENQIWAN_ACCESS_CODE)
	return nNewTime
end

--用离线时间换取聚灵丸托管经验
function get_offline_juling_talk()
	local OfflineTime = GetTask(TASKVAL_JULING_OFFLINE_TIME)
	if OfflineTime <= 0 then
		Say("需要时间来恢复灵魂值", 0)
		return
	end
	
	local tTime = {
		GetJuLingWanTime(ZHENQIWAN_TYPE0),
		GetJuLingWanTime(ZHENQIWAN_TYPE1),
		GetJuLingWanTime(ZHENQIWAN_TYPE2),
	}
	
	local tExchgTime = {
		min(tTime[1], OfflineTime),
		min(tTime[2], OfflineTime),
		min(tTime[3], OfflineTime),
	}
	
	local tZhenQi = {
		GetJuLingWanEffectByType(ZHENQIWAN_TYPE0) * tExchgTime[1],
		GetJuLingWanEffectByType(ZHENQIWAN_TYPE1) * tExchgTime[2],
		GetJuLingWanEffectByType(ZHENQIWAN_TYPE2) * tExchgTime[3],
	}
	
	local tZhenQiAll = {
		GetJuLingWanEffectByType(ZHENQIWAN_TYPE0) * OfflineTime,
		GetJuLingWanEffectByType(ZHENQIWAN_TYPE1) * OfflineTime,
		GetJuLingWanEffectByType(ZHENQIWAN_TYPE2) * OfflineTime,
	}

local szMsg = ""
szMsg = format("%s 需要时间恢复灵魂值可以去 %d phút，速度灵魂/持续灵魂/体灵卡 都可以去 %d/%d/%d 甶觤持续卡，是否开启？", szMsg, OfflineTime, tZhenQiAll[1], tZhenQiAll[2], tZhenQiAll[3])
szMsg = format("%s\n 需要时间恢复灵魂值可以兑换 %d phút (持续卡 %d)", szMsg, tExchgTime[1], tZhenQi[1])
szMsg = format("%s\n 需要时间恢复持续灵魂可以兑换 %d phút (持续卡 %d)", szMsg, tExchgTime[2], tZhenQi[2])
szMsg = format("%s\n 需要时间恢复体灵卡可以兑换 %d phút (持续卡 %d)", szMsg, tExchgTime[3], tZhenQi[3])

	
local tSay = 
{
    format("是否等待时间恢复灵魂值？#confirm_use_juling_offline_time(%d)", ZHENQIWAN_TYPE0),
    format("是否等待时间恢复持续灵魂？#confirm_use_juling_offline_time(%d)", ZHENQIWAN_TYPE1),
    format("是否等待时间恢复体灵卡？#confirm_use_juling_offline_time(%d)", ZHENQIWAN_TYPE2),
    "回答/offline_exchange_talk_main",
    "离开/no",
}
Say(szMsg, getn(tSay), tSay)

end


function confirm_use_juling_offline_time(nType)
	local tPara = _GetJunLingWanPara(nType)
	if tPara then
		local szMsg = format("现在确认使用 <color=yellow>%s<color> 时间进行兑换吗？", tPara[4])
		local tSay = 
		{
			format("点击 #yes_get_offline_juling_zhenqi(%d) 确认", nType),
			"回答/get_offline_juling_talk",
			"离开/no",
		}
		Say(szMsg, getn(tSay), tSay)
	end
end

function yes_get_offline_juling_zhenqi(nType)
	local tPara = _GetJunLingWanPara(nType)
	if not tPara then
		return
	end
	local nTime = GetJuLingWanTime(nType)
	if nTime <= 0 then
		Say(format("当前没有足够的%s时间，无法兑换。", tPara[4]), 0)
		return
	end
	local OfflineTime = GetTask(TASKVAL_JULING_OFFLINE_TIME)
	local CalcTime = math.min(nTime, OfflineTime)
	
	local nEffect = GetJuLingWanEffectByType(nType)
	local nLeftCapacity = MeridianGetLeftGenuineQiCapcity()
	local nMaxExchgTime = math.floor(nLeftCapacity / nEffect)
	if nMaxExchgTime <= 0 then
		Say("当前可用于兑换的经脉活力已达上限，无法兑换。", 0)
		return
	end
	
	local ActualTime = math.min(CalcTime, nMaxExchgTime)
	local GiveZhenQi = ActualTime * nEffect
	
	SetJuLingWanTime(nType, nTime - ActualTime)
	SetTask(TASKVAL_JULING_OFFLINE_TIME, OfflineTime - ActualTime, ZHENQIWAN_ACCESS_CODE)
	AwardGenuineQi(GiveZhenQi)
	local szLog = format("离线修炼玩家：%s 使用 %d 分钟的%s时间获得 %d 真气", GetName(), ActualTime, tPara[4], GiveZhenQi)
	WriteLog(szLog)
	local LeftZhenQi = nEffect * OfflineTime - GiveZhenQi
	local szMsg = format("当前共使用了%s时间进行兑换，获得 <color=yellow>%d<color> 真气，剩余可兑换的时间为 %d 分钟。您还可以继续使用T? Linh H?n/Chi T? Linh/T? Linh Tiên Ki?m进行兑换。", tPara[4], GiveZhenQi, LeftZhenQi)
	Say(szMsg, 0)
	Msg2Player(format("您获得 %s 时间兑换了 %d 真气。", tPara[4], GiveZhenQi))
end

function no()
end

