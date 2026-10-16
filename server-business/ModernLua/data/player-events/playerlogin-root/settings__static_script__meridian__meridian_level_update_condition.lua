--经脉系统境界达成条件

t_meridian_level_condition =
{
	[1] = 
		{
			sz_name = "武者",
			t_require = 
				{
					trans_count = 0,
					level = 70,
				},
			t_ib_consume =
				{
					exp = 0,
					t_item =
						{
							{2, 97, 236, 1, "天骄令"},
						},
				},
		},
	[2] = 
		{
			sz_name = "武将",
			t_require = 
				{
					trans_count = 0,
					level = 70,
				},
			t_ib_consume =
				{
					exp = 0,
					t_item =
						{
                           {2, 97, 236, 1, "天骄令"},
						},
				},
		},
	[3] = 
		{
			sz_name = "武皇",
			t_require = 
				{
					trans_count = 0,
					level = 70,
				},
			t_ib_consume =
				{
					exp = 0, --20*10000*10000,
					t_item =
						{
                           {2, 97, 236, 1, "天骄令"},
						},
				},
		},
	[4] = 
		{
			sz_name = "武圣",
			t_require = 
				{
					trans_count = 0,
					level = 70,
				},
			t_ib_consume =
				{
					exp = 0,
					t_item =
						{
                           {2, 97, 236, 1, "天骄令"},
						},
				},
			global_msg = 1,
		},
	[5] = 
		{
			sz_name = "武皇",
			t_require = 
				{
					trans_count = 0,
					level = 70,
				},
			t_ib_consume =
				{
					exp = 0,
					t_item =
						{
                           {2, 97, 236, 1, "天骄令"},
						},
				},
			global_msg = 1,
		},
	[6] = 
		{
			sz_name = "武圣",
			t_require = 
				{
					trans_count = 0,
					level = 70,
				},
			t_ib_consume =
				{
					exp = 0,
					t_item =
						{
                           {2, 97, 236, 1, "天骄令"},
						},
				},
			global_msg = 1,
		},
}

function meridianlevel_check_all_ib(nNewLevel, bNotify)
	if meridianlevel_check_require(nNewLevel, bNotify) ~= 1 then
		return 0
	end
	if meridianlevel_check_consume(nNewLevel, 0, bNotify) ~= 1 then
		return 0
	end
	return 1
end

--获取境界名
function meridianlevel_getname(nNewLevel)
	local tCfg = t_meridian_level_condition[nNewLevel] or {sz_name="[缺失]"}
	local szName = tCfg.sz_name or "[缺失]"
	return szName
end

--基本修炼条件检查
--0 表示未达成
--1表示已达成
function meridianlevel_check_require(nNewLevel, bNotify)
	if nNewLevel < 0 or nNewLevel > 6 then
		return 0
	end
	local tCfg = t_meridian_level_condition[nNewLevel] or {sz_name=""}
	local tPreCfg = t_meridian_level_condition[nNewLevel - 1] or {sz_name=""}
	if MeridianGetLevel() >= nNewLevel then
		Talk(1,"",format("Ngi  k輈h ho箃 %s c秐h gi韎!", tCfg.sz_name))
		return 0
	end
	if MeridianGetLevel() ~= (nNewLevel - 1) then
		if 1 == bNotify then
			if nNewLevel > 1 then
    			Talk(1,"",format("当前您尚未达到%s级别，无法开启%s级别的穴位！", tPreCfg.sz_name, tCfg.sz_name))
			else
				Talk(1,"",format("高级穴位已解锁，无法开启%s级别的穴位！", t_meridian_level_condition[nNewLevel].sz_name))
			end
		end
		return 0
	end
	
	local t = _get_require_cfg(nNewLevel)
	if t then
		local playerLv = gf_GetTransCount()*100 + GetLevel()
		local limitLv = t.trans_count*100 + t.level
		if playerLv < limitLv then
			if 1 == bNotify then
        			Talk(1,"",format("您需要至少进行%d次转生才能开启%s级别的穴位！", t.trans_count, tCfg.sz_name))
    		end
    		return 0
		end
		-- if t.level and t.level > 0 then
		-- 	if GetLevel() < t.level then
		-- 		if 1 == bNotify then
  --       			Talk(1,"",format("等级未达到%d级不能激活%s境界!", t.level, tCfg.sz_name))
  --       		end
  --       		return 0
		-- 	end
		-- end
	else
		return 0
	end
	return 1
end

--IB修炼条件检查或操作
--0 表示未达成
--1表示已达成
function meridianlevel_check_consume(nNewLevel, bDelete, bNotify)
	if nNewLevel < 0 or nNewLevel > 10 then
		return 0
	end
	
	local tCfg = t_meridian_level_condition[nNewLevel] or {sz_name=""}
	local t = _get_ib_consume_cfg(nNewLevel) 
	if t then
		if t.exp then
			if GetExp() < t.exp then
				if 1 == bNotify then
					Talk(1,"",format("经验不足 %d，开启 %s 级别的穴位失败！", t.exp, tCfg.sz_name))
				end
				return 0
			end
		end
		if t.t_item then
			for i = 1, getn(t.t_item) do
        		local ti = t.t_item[i]
        		if GetItemCount(ti[1], ti[2], ti[3]) < ti[4] then
        			if 1 == bNotify then
        				Talk(1,"",format("%sx%d不足，开启 %s 级别的穴位失败！", ti[5], ti[4], tCfg.sz_name))
        			end
        			return 0
        		end
			end
		end
		
		if 1 == bDelete then --所有都检查通过了，执行删除
    		if t.exp then
            	local nCanModifyExpFlag = CanModifyExp(-1 * t.exp) or 0
            	if nCanModifyExpFlag ~= 1 then
            		return 0
            	end
            	ModifyExp(-1 * t.exp)
    		end
    		if t.t_item then
    			for i = 1, getn(t.t_item) do
                    local ti = t.t_item[i]
            		local nDelResult = DelItem(ti[1], ti[2], ti[3], ti[4])
            		if not nDelResult or nDelResult ~= 1  then
            			return 0
            		end
    			end
    		end
    		--删除完毕说明冲击成功了,判断是否需要广播
    		if tCfg.global_msg then
    			Msg2Global(format("[%s] 开启了 %s 级别的穴位，大家快来围观！", GetName(), meridianlevel_getname(nNewLevel)))
    		end
		end
	end
	return 1
end

--获取IB消耗详细内容描述
--返回szDesc
function meridianlevel_get_ib_consume_desc(nNewLevel)
	local szDesc = ""
	
	local t = _get_ib_consume_cfg(nNewLevel)
	if t then
		if t.exp then
			szDesc = format("消耗经验 %d", t.exp)
		end
		if t.t_item then
    		for i = 1, getn(t.t_item) do
        		local strTemp = szDesc
        		local strTemp2 = format("%sx%d", t.t_item[i][5], t.t_item[i][4])
        		szDesc = format("%s, %s", strTemp, strTemp2)
        	end
		end
	else
		szDesc = "[无]"
	end
	return szDesc
end

function meridianlevel_get_require_desc(nNewLevel)
	local szDesc = ""
	
	local t = _get_require_cfg(nNewLevel)
	if t then
		if t.trans_count and t.trans_count > 0 then
			szDesc = format("%s进行%d次转生", szDesc, t.trans_count)
		end
		if t.level and t.level > 0 then
			szDesc = format("%s达到%d级", szDesc, t.level)
		end
	else
		szDesc = "[无]"
	end
	return szDesc
end

function _get_ib_consume_cfg(nNewLevel)
	local t = t_meridian_level_condition[nNewLevel]
	if t then
		return t.t_ib_consume
	end
end

function _get_require_cfg(nNewLevel)
	local t = t_meridian_level_condition[nNewLevel]
	if t then
		return t.t_require
	end
end

--Include("\\script\\online\\chuyen_sinh\\translife_head.lua")--越南转生脚本
--VNG define begin
--直接把脚本引用过来，不要包含文件了
function vng_get_translife_count()
	local TRANSLIFE_TASK_ID = 1538
	local TRANSLIFE_BYTE_COUNT = 1
	return GetByte(GetTask(TRANSLIFE_TASK_ID), TRANSLIFE_BYTE_COUNT)
end
--VNG define end

function gf_GetTransCount()
	local nAddvanceTrans = GetPlayerRebornParam(0)
	if nAddvanceTrans > 0 then
		--越南转生变量最多进行5转，6转以上中方系统记录
		return nAddvanceTrans + 5
	end
	return vng_get_translife_count()
end

