--消费积分反馈系统--------

--御街消费XU兑换为经验倍率
VFS_XU_TO_EXP = 1;

--御街消费XU兑换为金券倍率
VFS_XU_TO_JJ = 1;

--任务变量--------------------------
--总觉得这些值会爆表
VFS_TASK_VIP_LEVEL = 3135; 		--消费Vip等级
VFS_TASK_VIP_EXP = 3136; 			--Vip经验
VFS_TASK_VIP_COST = 3137; 		--总Vip消费
VFS_TASK_VIP_JINJUAN = 3138; 		--游侠值（原金券）
VFS_TASK_VIP_SHOP_LEVEL = 1320; 	--黑店VIP特权等级
------------------------------------

--VIP升级需求表
--关联\ui\第三版\IB_信息分页.ini[VipLevelToExp]
VFS_VIP_LEVEL_TABLE = {
	--VIP LEVEL = NEED EXP,
	[1] = 30000, 				-- 青铜vip 1320;1
	[2] = 300000, 				-- 白银vip 1320;2
	[3] = 3000000, 			-- 黄金vip 1320;3
	[4] = 30000000, 			-- 白金vip 1320;4
	[5] = 300000000, 			-- 钻石vip 1320;5	
}

VFS_VIP_SHOP_LEVEL_TABLE = {
	[1] = "青铜VIP", 			-- 青铜vip 1320;1
	[2] = "白银VIP", 			-- 白银vip 1320;2
	[3] = "黄金VIP", 			-- 黄金vip 1320;3
	[4] = "白金VIP", 			-- 白金vip 1320;4
	[5] = "钻石VIP", 			-- 钻石vip 1320;5	
}

VFS_VIP_EXP_MAX = 1000000;
VFS_VIP_JJ_MAX = 100000;