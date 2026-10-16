	itempart_head			= 0;	-- 头
	itempart_body			= 1;	-- 内衣
	itempart_weapon			= 2;	-- 兵器
	itempart_foot			= 3;	-- 脚部
	itempart_ring			= 4;	-- 装饰栏1
	itempart_ring2			= 5;	-- 装饰栏2
                                    --
	itempart_mask			= 6;	-- 面具
	itempart_cloth			= 7;	-- 外衣
	itempart_outfoot		= 8;	-- 下半身的外套
	itempart_great_book		= 9;	-- 副秘籍
	itempart_horse			= 10;	-- 马
	itempart_book			= 11;	-- 秘籍
                                    --
	itempart_weapon_extend	= 12;	-- 武器扩展(暗器,箭矢)
                                    --
	itempart_innerstone1	= 13;	-- 内丹1
	itempart_innerstone2	= 14;	-- 内丹2
	itempart_innerstone3	= 15;	-- 内丹3
	itempart_innerstone4	= 16;	-- 内丹4
                                    --
	itempart_armory_head	= 17;	-- 纹饰-冠
	itempart_armory_body	= 18;	-- 纹饰-衣
	itempart_armory_foot	= 19;	-- 纹饰-装
	itempart_armory_ring1	= 20;	-- 纹饰-戒指1
	itempart_armory_ring2	= 21;	-- 纹饰-戒指2
                                    --
	itempart_badge			= 22;	-- 徽章
	itempart_dress_smock	= 23;	-- 披风
                                    --
	itempart_ornament_cap	= 24;	-- 饰品-帽
	itempart_ornament_cloth	= 25;	-- 饰品-衣
	itempart_ornament_foot	= 26;	-- 饰品-鞋

ItemCreate = {}
function ItemCreate.giveCangJianGoldenCap()
	gf_AddItemEx({0,103,94+GetBody(),1,1,-1,-1,-1,-1,-1,-1}, "藏剑紫金帽");
end
function ItemCreate.giveCangJianGoldenCloth()
	gf_AddItemEx({0,100,94+GetBody(),1,1,-1,-1,-1,-1,-1,-1}, "藏剑金缕裳");
end
function ItemCreate.giveCangJianGoldenPants()
	gf_AddItemEx({0,101,94+GetBody(),1,1,-1,-1,-1,-1,-1,-1}, "藏剑乌金装");
end

ItemCreate.tRoute2ItmePart = {
	[2 ] = {8801,8802, {{3, 8801, "轩辕之碎宇刀"}}},
	[3 ] = {8803,8804, {{8, 8803, "轩辕之九如杖"}}},
	[4 ] = {8805,8806, {{0, 8804, "轩辕之浩然手"}}},
	[6 ] = {8807,8808, {{1, 8805, "轩辕之无形针"}}},
	[8 ] = {8809,8810, {{2, 8806, "轩辕之紫晶剑"}}},
	[9 ] = {8811,8812, {{10,8807, "轩辕之凤凰琴"}}},
	[11] = {8813,8814, {{0, 8808, "轩辕之五岳手"}}},
	[12] = {8815,8816, {{5, 8809, "轩辕之破天棍"}}},
	[14] = {8817,8818, {{2, 8810, "轩辕之鸿钧剑"}}},
	[15] = {8819,8820, {{9, 8811, "轩辕之生死笔"}}},
	[17] = {8821,8822, {{6, 8812, "轩辕之破军枪"}}},
	[18] = {8823,8824, {{4, 8813, "轩辕之开天弓"}}},
	[20] = {8825,8826, {{7, 8814, "轩辕之阴阳刃"}}},
	[21] = {8827,8828, {{11,8815, "轩辕之幽冥爪"}}},
	[23] = {8829,8830, {{2, 8816, "轩辕之雷鸣剑"}}},
	[25] = {8831,8832, {{3, 8817, "轩辕之斩炎刀"}}},
	[26] = {8833,8834, {{9, 8818, "轩辕之光明笔"}}},
	[27] = {8835,8836, {{11,8819, "轩辕之咒印爪"}}},
	[29] = {8837,8838, {{13,8820, "轩辕之凌霄扇"}}},
	[30] = {8839,8848, {{12,8821, "轩辕之繁花笛"}}},
}

function ItemCreate.giveXYWeapen()
	local tItemInfo = ItemCreate.tRoute2ItmePart[GetPlayerRoute()][3];
	if not tItemInfo then return end
	tItemInfo = tItemInfo[random(1, getn(tItemInfo))];
	if not tItemInfo then return end
	gf_AddItemEx({0, tItemInfo[1], tItemInfo[2], 1, 1, -1, -1, -1, -1, -1, -1}, tItemInfo[3]);
end
function ItemCreate.giveXYZhan()
	local tItemInfo = ItemCreate.tRoute2ItmePart[GetPlayerRoute()][1];
	if not tItemInfo then return end
	gf_AddItemEx({0, 102, tItemInfo, 1, 1, -1, -1, -1, -1, -1, -1}, "轩辕战");

end
function ItemCreate.giveXYDou()
	local tItemInfo = ItemCreate.tRoute2ItmePart[GetPlayerRoute()][2];
	if not tItemInfo then return end
	gf_AddItemEx({0, 102, tItemInfo, 1, 1, -1, -1, -1, -1, -1, -1}, "轩辕斗");

end

ItemCreate.TiandiCloth = {
	[1] = {
		{"天地玄黄盔",{0,103,85,1,1,0,0,0,0,0,0,0,0,120}},
		{"天地玄黄盔",{0,103,86,1,1,0,0,0,0,0,0,0,0,120}},
		{"天地玄黄盔",{0,103,87,1,1,0,0,0,0,0,0,0,0,120}},
		{"天地玄黄盔",{0,103,88,1,1,0,0,0,0,0,0,0,0,120}}},
	[2] = {
		{"天地玄黄甲",{0,100,85,1,1,0,0,0,0,0,0,0,0,120}},
		{"天地玄黄甲",{0,100,86,1,1,0,0,0,0,0,0,0,0,120}},
		{"天地玄黄甲",{0,100,87,1,1,0,0,0,0,0,0,0,0,120}},
		{"天地玄黄甲",{0,100,88,1,1,0,0,0,0,0,0,0,0,120}}},
	[3] = {
		{"天地玄黄装",{0,101,85,1,1,0,0,0,0,0,0,0,0,120}},
		{"天地玄黄装",{0,101,86,1,1,0,0,0,0,0,0,0,0,120}},
		{"天地玄黄装",{0,101,87,1,1,0,0,0,0,0,0,0,0,120}},
		{"天地玄黄装",{0,101,88,1,1,0,0,0,0,0,0,0,0,120}}},
};

ItemCreate.TiandiWp ={
	{"天地玄黄手",{0,0,17,1,1,0,0,0,0,0,0,0,0,120}},	--01
	{"天地玄黄剑",{0,2,39,1,1,0,0,0,0,0,0,0,0,120}},	--02
	{"天地玄黄棍",{0,5,43,1,1,0,0,0,0,0,0,0,0,120}},	--03
	{"天地玄黄器",{0,1,56,1,1,0,0,0,0,0,0,0,0,120}},	--04
	{"天地玄黄刀",{0,3,67,1,1,0,0,0,0,0,0,0,0,120}},	--05
	{"天地玄黄琴",{0,10,78,1,1,0,0,0,0,0,0,0,0,120}},	--06
	{"天地玄黄笔",{0,9,89,1,1,0,0,0,0,0,0,0,0,120}},	--07
	{"天地玄黄杖",{0,8,100,1,1,0,0,0,0,0,0,0,0,120}},	--08
	{"天地玄黄枪",{0,6,111,1,1,0,0,0,0,0,0,0,0,120}},	--09
	{"天地玄黄弓",{0,4,122,1,1,0,0,0,0,0,0,0,0,120}},	--10
	{"天地玄黄爪",{0,11,15,1,1,0,0,0,0,0,0,0,0,120}},	--11
	{"天地玄黄刃",{0,7,15,1,1,0,0,0,0,0,0,0,0,120}},	--12
	{"天地玄黄笛",{0,13,15,1,1,0,0,0,0,0,0,0,0,120}},	--13
	{"天地玄黄扇",{0,12,15,1,1,0,0,0,0,0,0,0,0,120}},	--14
};

ItemCreate.Tiandi_Route2Weapon = {
	[2] = 5 ,
	[3] = 8 ,
	[4] = 1 ,
	[6] = 4 ,
	[8] = 2 ,
	[9] = 6 ,
	[11]= 1 ,
	[12]= 3 ,
	[14]= 2 ,
	[15]= 7 ,
	[17]= 9 ,
	[18]= 10,
	[20]= 12,
	[21]= 11,
	[23]= 2 ,
	[25]= 5 ,
	[26]= 7 ,
	[27]= 11,
	[29]= 13,
	[30]= 14,
}
function getWeapenByRoute(nRoute)
	return ItemCreate.Tiandi_Route2Weapon[nRoute];
end
function ItemCreate.giveTiandi(nType, nBody, nLingqi)
	if not nBody then
		nBody = random(1,4)
	end
	local tItem = ItemCreate.TiandiCloth[nType][nBody];
	if nLingqi and nLingqi ~= 120 then
		tItem = new(tItem);
		tItem[2][14] = nLingqi;
	end
	gf_AddItemEx(tItem[2], tItem[1]);
end
function ItemCreate.giveTiandi1(nBody, nLingqi)
	ItemCreate.giveTiandi(1, nBody, nLingqi)
end
function ItemCreate.giveTiandi2(nBody, nLingqi)
	ItemCreate.giveTiandi(2, nBody, nLingqi)
end
function ItemCreate.giveTiandi3(nBody, nLingqi)
	ItemCreate.giveTiandi(3, nBody, nLingqi)
end
function ItemCreate.giveTiandi4(nType, nLingqi)
	if not nType then
		nType = random(1, getn(ItemCreate.TiandiWp));
	end
	local tItem = ItemCreate.TiandiWp[nType];
	if not tItem then return end
	if nLingqi and nLingqi ~= 120 then
		tItem = new(tItem);
		tItem[2][14] = nLingqi;
	end
gf_AddItemEx(tItem[2], tItem[1]);
end

--------------------------------------------------------------------------
ItemCreate.tItemList = {
	["轩辕战"] = ItemCreate.giveXYZhan,
	["轩辕斗"] = ItemCreate.giveXYDou,
	["轩辕武器"] = ItemCreate.giveXYWeapen,
	["藏剑紫金帽"] = ItemCreate.giveCangJianGoldenCap,
	["藏剑金缕裳"] = ItemCreate.giveCangJianGoldenCloth,
	["藏剑乌金装"] = ItemCreate.giveCangJianGoldenPants,
	["天地玄黄盔"] = ItemCreate.giveTiandi1,
	["天地玄黄甲"] = ItemCreate.giveTiandi2,
	["天地玄黄装"] = ItemCreate.giveTiandi3,
	["天地玄黄武器"] = ItemCreate.giveTiandi4,

}
function ItemCreate:create(name, ...)
	if not name then
		print("[ItemCreate:create] [Error name] [name=nil]");
		return
	end
	local f = ItemCreate.tItemList[name];
	if not f then
		print(format("[ItemCreate:create] [Error name] [name=%s]", tostring(name)));
		return
	end
	f(gf_UnPack(arg));
end

------------------------------------------------------------------
function getItemGDP(nItemIdx)
	return GetItemGenre(nItemIdx), GetItemDetail(nItemIdx), GetItemParticular(nItemIdx);
end

--使用roll谨记必须由NPC触发，比如箱子！
SF_FILE = "\\settings\\static_script\\lib\\itemfunctions.lua";
function roll(tLootItem)
	if type(tLootItem) ~= "table" then return end
	SetNpcLifeTime(GetTargetNpc(),	0);
	SetNpcScript(GetTargetNpc(),	"");
	local diceId = ApplyItemDice(1, 100, 150, SF_FILE, "rollTimeOver", GetTeamSize());
	AddDiceItemInfo(diceId, gf_UnPack(tLootItem))
	local nPlayerOld = PlayerIndex
	for i=1, GetTeamSize() do
		PlayerIndex = GetTeamMember(i)
		if IsPlayerDeath() == 0 then
			RollItem(diceId)
		end
	end
	PlayerIndex = nPlayerOld
end

function rollTimeOver(dwID)
	local t, nSize, szItem = GetItemDiceRollInfo(dwID)
	local bAllGiveUp = 1
	if type(t) ~= "table" then return end
	for index, value in t do
		local str = value[1].."投出了"..value[2].."点"
		if value[3] == 0 then
			str = value[1].."发射"
		elseif value[3] == 1 then
			str = str.."(贪婪)"
			if value[4] == 1 then
				str = str.." -- 拾取了"..szItem
			end
			bAllGiveUp = 0
		elseif value[3] == 2 then
			str = str.."(贪婪)"
			if value[4] == 1 then
				str = str.." -- 拾取了"..szItem
			end
			bAllGiveUp = 0
		end
		Msg2Player(str)
	end
	if bAllGiveUp == 1 then
		Msg2Player("所有玩家都放弃了")
	elseif nSize ~= getn(t) then
		Msg2Player("其他玩家由于超时，算着放弃")
	end
end

tShineSunEquipName = {
	[2] = {
		{"皓月之渡难尊者帽","皓月之渡难尊者袍","皓月之渡难尊者装","皓月之渡难尊者佛问刀",},
		{"耀阳之渡难尊者帽","耀阳之渡难尊者袍","耀阳之渡难尊者装","耀阳之渡难尊者佛问刀",},
	},
	[3] = {
		{"皓月之渡劫尊者帽","皓月之渡劫尊者袍","皓月之渡劫尊者装","皓月之渡劫尊者佛灯手",},
		{"耀阳之渡劫尊者帽","耀阳之渡劫尊者袍","耀阳之渡劫尊者装","耀阳之渡劫尊者佛灯手",},
	},
	[4] = {
		{"皓月之渡厄尊者帽","皓月之渡厄尊者袍","皓月之渡厄尊者装","皓月之渡厄尊者佛光杖",},
		{"耀阳之渡厄尊者帽","耀阳之渡厄尊者袍","耀阳之渡厄尊者装","耀阳之渡厄尊者佛光杖",},
	},	
	[6] = {
		{"皓月之万劫圣手冠","皓月之万劫圣手衣","皓月之万劫圣手装","皓月之万劫圣手无绝针",},
		{"耀阳之万劫圣手冠","耀阳之万劫圣手衣","耀阳之万劫圣手装","耀阳之万劫圣手无绝针",},
	},
	[8] = {
		{"皓月之佛云圣姑簪","皓月之佛云圣姑衣","皓月之佛云圣姑裙","皓月之佛云圣姑青莲剑",},
		{"耀阳之佛云圣姑簪","耀阳之佛云圣姑衣","耀阳之佛云圣姑裙","耀阳之佛云圣姑青莲剑",},
	},
	[9] = {
		{"皓月之佛尘圣姑簪","皓月之佛尘圣姑衣","皓月之佛尘圣姑裙","皓月之佛尘圣姑碧荷琴",},
		{"耀阳之佛尘圣姑簪","耀阳之佛尘圣姑衣","耀阳之佛尘圣姑裙","耀阳之佛尘圣姑碧荷琴",},
	},
	[11] = {
		{"皓月之逐凤天丐巾","皓月之逐凤天丐衣","皓月之逐凤天丐装","皓月之逐凤天丐自在手",},
		{"耀阳之逐凤天丐巾","耀阳之逐凤天丐衣","耀阳之逐凤天丐装","耀阳之逐凤天丐自在手",},
	},
	[12] = {
		{"皓月之游龙地乞巾","皓月之游龙地乞衣","皓月之游龙地乞装","皓月之游龙地乞逍遥棍",},
		{"耀阳之游龙地乞巾","耀阳之游龙地乞衣","耀阳之游龙地乞装","耀阳之游龙地乞逍遥棍",},
	},
	[14] = {
		{"皓月之无极天尊冠","皓月之无极天尊袍","皓月之无极天尊装","皓月之无极天尊舒云剑",},
		{"耀阳之无极天尊冠","耀阳之无极天尊袍","耀阳之无极天尊装","耀阳之无极天尊舒云剑",},
	},
	[15] = {
		{"皓月之碧落天尊冠","皓月之碧落天尊袍","皓月之碧落天尊装","皓月之碧落天尊卷霞笔",},
		{"耀阳之碧落天尊冠","耀阳之碧落天尊袍","耀阳之碧落天尊装","耀阳之碧落天尊卷霞笔",},
	},
	[17] = {
		{"皓月之撼天斗魂盔","皓月之撼天斗魂甲","皓月之撼天斗魂装","皓月之撼天斗魂碎月枪",},
		{"耀阳之撼天斗魂盔","耀阳之撼天斗魂甲","耀阳之撼天斗魂装","耀阳之撼天斗魂碎月枪",},
	},
	[18] = {
		{"皓月之定天神羿盔","皓月之定天神羿甲","皓月之定天神羿装","皓月之定天神羿落日弓",},
		{"耀阳之定天神羿盔","耀阳之定天神羿甲","耀阳之定天神羿装","耀阳之定天神羿落日弓",},
	},
	[20] = {
		{"皓月之鬼触邪神巾","皓月之鬼触邪神衣","皓月之鬼触邪神装","皓月之鬼触邪神噬骨刀",},
		{"耀阳之鬼触邪神巾","耀阳之鬼触邪神衣","耀阳之鬼触邪神装","耀阳之鬼触邪神噬骨刀",},
	},
	[21] = {
		{"皓月之噬骨毒王巾","皓月之噬骨毒王衣","皓月之噬骨毒王装","皓月之噬骨毒王困魂爪",},
		{"耀阳之噬骨毒王巾","耀阳之噬骨毒王衣","耀阳之噬骨毒王装","耀阳之噬骨毒王困魂爪",},
	},
	[23] = {
		{"皓月之不动真仙冠","皓月之不动真仙袍","皓月之不动真仙装","皓月之不动真仙罗星剑",},
		{"耀阳之不动真仙冠","耀阳之不动真仙袍","耀阳之不动真仙装","耀阳之不动真仙罗星剑",},
	},
	[25] = {
		{"皓月之浴血狂战巾","皓月之浴血狂战衣","皓月之浴血狂战装","皓月之浴血狂战腾炎刀",},
		{"耀阳之浴血狂战巾","耀阳之浴血狂战衣","耀阳之浴血狂战装","耀阳之浴血狂战腾炎刀",},
	},
	[26] = {
		{"皓月之九天鬼符冠","皓月之九天鬼符袍","皓月之九天鬼符装","皓月之九天鬼符判死笔",},
		{"耀阳之九天鬼符冠","耀阳之九天鬼符袍","耀阳之九天鬼符装","耀阳之九天鬼符判死笔",},
	},
	[27] = {
		{"皓月之魔影神踪冠","皓月之魔影神踪袍","皓月之魔影神踪装","皓月之魔影神踪血寒爪",},
		{"耀阳之魔影神踪冠","耀阳之魔影神踪袍","耀阳之魔影神踪装","耀阳之魔影神踪血寒爪",},
	},
	[29] = {
		{"皓月之栖云仙子簪","皓月之栖云仙子衣","皓月之栖云仙子裙","皓月之栖云仙子梦奴扇",},
		{"耀阳之栖云仙子簪","耀阳之栖云仙子衣","耀阳之栖云仙子裙","耀阳之栖云仙子梦奴扇",},
	},
	[30] = {
		{"皓月之披霞仙子簪","皓月之披霞仙子衣","皓月之披霞仙子裙","皓月之披霞仙子幽兰笛",},
		{"耀阳之披霞仙子簪","耀阳之披霞仙子衣","耀阳之披霞仙子裙","耀阳之披霞仙子幽兰笛",},
	},
}

function ef_GetShineSunEquipName(nRoute,nGeneration,nType)
	local szName = tShineSunEquipName[nRoute][nGeneration][nType];
	return szName;
end

--获得皓月和耀阳装备
--nRoute：路线
--nBody：体型
--nGeneration：1为皓月，2为耀阳
--nType：1为头，2为衣服，3为裤子，4为武器
--nQianghua：强化等级
--tExpireTime：存在时间
function ef_AddShineSunEquip(nRoute,nBody,nGeneration,nType,nQianghua,tExpireTime)
	nQianghua = nQianghua or 0;
	local nRetCode,nItemIdx = 0,0;
	local nID1,nID2,nID3 = 0,0,0;
	local szName = ef_GetShineSunEquipName(nRoute,nGeneration,nType);
	local tbWeaponID2 = {nil,3,8,0,nil,1,nil,2,10,nil,0,5,nil,2,9,nil,6,4,nil,7,11,nil,2,nil,3,9,11,nil,13,12};
	local tbWeaponID3 = {{nil,8972,8974,8973,nil,8975,nil,8976,8977,nil,8978,8979,nil,8980,8981,nil,8982,8983,nil,8984,8985,nil,8986,nil,8987,8988,8989,nil,8990,8991},
											 {nil,8992,8994,8993,nil,8995,nil,8996,8997,nil,8998,8999,nil,9000,9001,nil,9002,9003,nil,9004,9005,nil,9006,nil,9007,9008,9009,nil,9010,9011}};
	local tbID3 = {
		[2] = {{3064,3065},{3128,3129}},
		[3] = {{3068,3069},{3132,3133}},
		[4] = {{3066,3067},{3130,3131}},
		[6] = {{3070,3071,3072,3073},{3134,3135,3136,3137}},
		[8] = {{nil,nil,3074,3075},{nil,nil,3138,3139}},
		[9] = {{nil,nil,3076,3077},{nil,nil,3140,3141}},
		[11] = {{3078,3079,3080,3081},{3142,3143,3144,3145}},
		[12] = {{3082,3083,3084,3085},{3146,3147,3148,3149}},
		[14] = {{3086,3087,3088,3089},{3150,3151,3152,3153}},
		[15] = {{3090,3091,3092,3093},{3154,3155,3156,3157}},
		[17] = {{3094,3095,3096,3097},{3158,3159,3160,3161}},
		[18] = {{3098,3099,3100,3101},{3162,3163,3164,3165}},
		[20] = {{3102,3103,3104,3105},{3166,3167,3168,3169}},
		[21] = {{3106,3107,3108,3109},{3170,3171,3172,3173}},
		[23] = {{3110,3111},{3174,3175}},
		[25] = {{3112,3113,3114,3115},{3176,3177,3178,3179}},
		[26] = {{3116,3117,3118,3119},{3180,3181,3182,3183}},
		[27] = {{3120,3121,3122,3123},{3184,3185,3186,3187}},
		[29] = {{nil,nil,3124,3125},{nil,nil,3188,3189}},
		[30] = {{nil,nil,3126,3127},{nil,nil,3190,3191}},	
	};
	if nType == 1 then
		nID2 = 103;
		nID3 = tbID3[nRoute][nGeneration][nBody];
	elseif nType == 2 then
		nID2 = 100;
		nID3 = tbID3[nRoute][nGeneration][nBody];
	elseif nType == 3 then
		nID2 = 101;
		nID3 = tbID3[nRoute][nGeneration][nBody];
	elseif nType == 4 then
		nID2 = tbWeaponID2[nRoute];
		nID3 = tbWeaponID3[nGeneration][nRoute];
	end
	
	gf_SetLogCaption("获得皓月和耀阳装备");
	nRetCode,nItemIdx = gf_AddItemEx({nID1,nID2,nID3,1,1,-1,-1,-1,-1,-1,-1,0,nQianghua},szName);
	if nRetCode == 1 and type(tExpireTime) == "table" then
		gf_SetItemExpireTime(nItemIdx, gf_UnPack(tExpireTime));
	end
	gf_SetLogCaption("");
	return nRetCode,nItemIdx;
end